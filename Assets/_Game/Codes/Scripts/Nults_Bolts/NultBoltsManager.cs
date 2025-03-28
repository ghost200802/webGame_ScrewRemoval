using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UomaGame;
using UomaWeb;
using UomaWeb.Models;

namespace NultBolts
{
    public class NultBoltsManager : SingletonMonoBehaviour<NultBoltsManager>
    {
        [Header("Setup")]
        [SerializeField] NB_LevelController levelController;

        [Header("Popups")]
        [SerializeField] GameObject popupVictory;
        [SerializeField] GameObject popupLose;
        [SerializeField] GameObject popupBuyItem;

        public TypeManager.GameState gameState;

        public Action actionLoadLevel;

        private void Start()
        {
            Application.targetFrameRate = 60;
            gameState = TypeManager.GameState.Ready;

            StartCoroutine(UomaController.Instance.GetVirtualCurrency(null));
            StartCoroutine(UomaController.Instance.GetCompleteLevel(LoadLevel));
        }


        void LoadLevel(int completeLevel)
        {
            DataManager.indexLevel_NB = completeLevel;
            levelController.LoadLevel(DataManager.currLevel_NB);
            actionLoadLevel?.Invoke();
        }

        public void ReloadLevel()
        {
            levelController.LoadLevel(DataManager.currLevel_NB);
            actionLoadLevel?.Invoke();
        }

        public void TrySkipLevel()
        {
            popupBuyItem?.SetActive(true);
        }

        public void ChangeGameState(TypeManager.GameState _state)
        {
            if (_state != gameState)
            {
                SetGameState(_state);
                if (_state == TypeManager.GameState.Win)
                {
                    Debug.Log($"StartCoroutine -- Win level {DataManager.currLevel_NB}");
                    StartCoroutine(UomaController.Instance.CompleteLevel(DataManager.currLevel_NB, 3, (result) =>
                    {
                        Debug.Log("CompleteLevel Reply -- Win");
                        if (result.successCode == 0)
                        {
                            DataManager.indexLevel_NB = result.currLevel-1;
                            if (DataManager.levelUnlock_NB < DataManager.indexLevel_NB)
                            {
                                DataManager.levelUnlock_NB = DataManager.indexLevel_NB;
                            }
                            popupVictory.gameObject.SetActive(true);
                        }
                        else
                        {
                            popupLose.gameObject.SetActive(true);
                        }
                    }));
                }
            }
        }

        void SetGameState(TypeManager.GameState _state)
        {
            gameState = _state;
            switch (gameState)
            {
                case TypeManager.GameState.Ready:
                    break;
                case TypeManager.GameState.Playing:
                    break;
                case TypeManager.GameState.Win:
                    break;
                case TypeManager.GameState.Lose:
                    popupLose.gameObject.SetActive(true);
                    break;
            }
        }
    }
}
