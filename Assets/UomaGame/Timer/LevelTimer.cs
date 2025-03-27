using System;
using NultBolts;
using UnityEngine;

namespace UomaGame
{
    public class LevelTimer : MonoBehaviour
    {
        private bool isRunning = false;
        private Action endCallback;
        [SerializeField] UITimer uiTimer;
        public float remainingTime { get; private set; }

        public void InitAndStart(Action callback, float time = 60f)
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
            if (isRunning && remainingTime > 0 && NultBoltsManager.Instance.gameState == TypeManager.GameState.Playing)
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
}

