using System;
using UnityEngine;
//电子邮件puhalskijsemen@gmail.com
//源码网站 开vpn全局模式打开 http://web3incubators.com/
//电报https://t.me/gamecode999
//网页客服 http://web3incubators.com/kefu.html
public class LevelTimer : MonoBehaviour
{
    private bool isRunning = false;
    private Action endCallback;
    [SerializeField] UITimer uiTimer;
    public float remainingTime { get; private set; }

    public void InitAndStart(Action callback, float time = 180f)
    {
        remainingTime = time;
        isRunning = true;
        endCallback = callback;
        uiTimer.UpdateText(time);
    }

    public void Stop()
    {
        isRunning = false;
    }

    void Update()
    {
        if (isRunning && remainingTime > 0)
        {
            float newTime = remainingTime - Time.deltaTime;
            if (newTime <= 0)
            {
                newTime = 0;
                isRunning = false;
                endCallback?.Invoke();
            }
            if (Mathf.CeilToInt(newTime) < remainingTime)
            {
                uiTimer.UpdateText(newTime);
            }
            remainingTime = newTime;
        }
    }

}
