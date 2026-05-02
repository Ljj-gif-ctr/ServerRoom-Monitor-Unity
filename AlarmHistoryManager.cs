using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class AlarmHistoryManager : MonoBehaviour
{
    public GameObject logTemplate;  // 日志模板
    public Transform logContent;    // 内容容器
    public int maxLogs = 20;        // 最大记录数

    private Queue<GameObject> logQueue = new Queue<GameObject>();

    public void AddAlarmLog(int cabinetIndex, float cpuValue, string type)
    {
        // 1. 如果超过最大数量，移除最旧的
        if (logQueue.Count >= maxLogs)
        {
            GameObject oldLog = logQueue.Dequeue();
            Destroy(oldLog);
        }

        // 2. 创建新日志
        GameObject newLog = Instantiate(logTemplate, logContent);
        newLog.SetActive(true);

        // 【新增】修复重叠的关键代码
        // 立即设置新日志的RectTransform，确保高度固定
        RectTransform newLogRT = newLog.GetComponent<RectTransform>();
        if (newLogRT != null)
        {
            newLogRT.anchoredPosition = Vector2.zero;  // 重置位置
            newLogRT.sizeDelta = new Vector2(newLogRT.sizeDelta.x, 30f); // 固定高度30像素
        }

        // 3. 设置内容
        string timeStr = System.DateTime.Now.ToString("HH:mm:ss");
        string logText = $"[{timeStr}] 机柜{cabinetIndex + 1} {type} ({cpuValue:F1}%)";

        TextMeshProUGUI textComp = newLog.GetComponent<TextMeshProUGUI>();
        if (textComp != null)
        {
            textComp.text = logText;
            textComp.color = (type == "报警开始") ? Color.red : Color.green;
        }

        // 4. 加入队列
        logQueue.Enqueue(newLog);

        // 5. 滚动到底部
        Canvas.ForceUpdateCanvases();
        if (logContent.parent != null && logContent.parent.parent != null)
        {
            ScrollRect scrollRect = logContent.parent.parent.GetComponent<ScrollRect>();
            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 0;
            }
        }
    }
}