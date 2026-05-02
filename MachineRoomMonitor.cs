using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MachineRoomMonitor : MonoBehaviour
{
    [System.Serializable]
    public class ServerCabinetData
    {
        public GameObject cabinetModel;        // 3D 模型
        public TextMeshProUGUI displayText;    // CPU 文本
        public TMP_InputField thresholdInput;  // 输入框
        public TextMeshProUGUI thresholdText;  // 显示“阀值: XX%”的文本
        [HideInInspector] public float cpuUsage;
        [HideInInspector] public float threshold = 70; // 默认阈值
    }

    public ServerCabinetData[] Cabintets;
    public float interval = 2f;
    private float timer = 0f;

    // 【新增】报警器文本引用
    public TextMeshProUGUI warningText;

    // 【新增】报警历史管理器
    public AlarmHistoryManager alarmHistory;

    // 【新增】记录每个机柜的当前报警状态
    private bool[] cabinetAlarmStates;


    void Start()
    {

        // 【新增】初始化报警状态数组
        cabinetAlarmStates = new bool[Cabintets.Length];

        // 初始化每个机柜
        foreach (var cab in Cabintets)
        {
            if (cab.thresholdInput != null)
            {
                // 监听输入框变化
                cab.thresholdInput.onValueChanged.AddListener((inputStr) => {
                    if (int.TryParse(inputStr, out int newValue))
                    {
                        newValue = Mathf.Clamp(newValue, 0, 100);
                        cab.threshold = newValue;
                        UpdateThresholdText(cab);
                    }
                });

                cab.thresholdInput.text = cab.threshold.ToString();
                UpdateThresholdText(cab);
            }
        }

        // 【新增】初始化报警器
        if (warningText != null)
        {
            warningText.text = "系统状态正常";
            warningText.color = Color.green;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;

            bool hasAlarm = false;
            string alarmDetails = "";
            int alarmCount = 0;

            for (int i = 0; i < Cabintets.Length; i++)
            {
                var cab = Cabintets[i];

                // 模拟 CPU 变化
                cab.cpuUsage = Random.Range(0, 101);
                cab.displayText.text = "CPU: " + cab.cpuUsage + "%";

                // 判断当前是否超过阈值
                bool isOverThreshold = cab.cpuUsage > cab.threshold;

                // 更新 3D 模型颜色
                Renderer renderer = cab.cabinetModel.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = isOverThreshold ? Color.red : Color.green;
                }

                // 【核心修改】报警状态变化检测
                if (isOverThreshold && !cabinetAlarmStates[i])
                {
                    // 情况1：从正常变为报警（开始报警）
                    hasAlarm = true;
                    alarmCount++;
                    alarmDetails += $"机柜{i + 1}({cab.cpuUsage}%)\n ";
                    cabinetAlarmStates[i] = true;

                    // 【新增】记录到报警历史
                    if (alarmHistory != null)
                        alarmHistory.AddAlarmLog(i, cab.cpuUsage, "报警开始");
                }
                else if (!isOverThreshold && cabinetAlarmStates[i])
                {
                    // 情况2：从报警变为正常（恢复正常）
                    cabinetAlarmStates[i] = false;

                    // 【新增】记录到报警历史
                    if (alarmHistory != null)
                        alarmHistory.AddAlarmLog(i, cab.cpuUsage, "恢复正常");
                }
                else if (isOverThreshold)
                {
                    // 情况3：持续报警中
                    hasAlarm = true;
                    alarmCount++;
                    alarmDetails += $"机柜{i + 1}({cab.cpuUsage}%)\n ";
                }
                // 情况4：持续正常中，什么都不做
            }

            // 更新报警器状态
            if (warningText != null)
            {
                if (hasAlarm)
                {
                    // 【核心修改】显示具体的报警信息
                    warningText.text = $" !!!报警({alarmCount}个):\n {alarmDetails}\n";
                    warningText.color = Color.red;
                }
                else
                {
                    warningText.text = "系统状态正常";
                    warningText.color = Color.green;
                }
            }
        }
    }
    // 更新“阀值: XX%”文本
    void UpdateThresholdText(ServerCabinetData cab)
    {
        if (cab.thresholdText != null)
        {
            cab.thresholdText.text = "阀值: " + cab.threshold + "%";
        }
    }
}