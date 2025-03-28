using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UomaWeb;

namespace NultBolts
{
    public class NB_BuyItemPopUp : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] TextMeshProUGUI txt_ValueReward;
        [SerializeField] Button btn_Next;

        private void Start()
        {
            btn_Next.onClick.AddListener(Next);
        }

        void Next()
        {
            string itemName = "skip";
            StartCoroutine(UomaController.Instance.BuyGameItem(itemName, 1, (resultBuy)=>
            {
                if (resultBuy.successCode == 0)
                {
                    StartCoroutine(UomaController.Instance.UseGameItem(itemName, (resultUse) =>
                    {
                        if (resultUse.successCode == 0)
                        {
                            NultBoltsManager.Instance.ChangeGameState(TypeManager.GameState.Win);
                        }
                        gameObject.SetActive(false);
                    }));
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }));
            
        }
    }
}
