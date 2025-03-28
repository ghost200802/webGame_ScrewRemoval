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
        [SerializeField] Button btn_Cancle;
        [SerializeField] Button btn_Purchase;
        [SerializeField] private TMP_Text price;

        private bool isFirst = false;

        private void Start()
        {
            btn_Purchase.onClick.AddListener(Purchase);
            btn_Cancle.onClick.AddListener(Cancle);
        }

        private void OnEnable()
        {
            isFirst = true;
            price.text = $"x{GameHelper.GetItemPrice("skip")}";
        }

        void Cancle()
        {
            gameObject.SetActive(false);
        }

        void Purchase()
        {
            if (!isFirst)
            {
                return;
            }
            isFirst = false;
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
