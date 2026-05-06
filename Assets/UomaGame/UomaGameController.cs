using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UomaGameController : MonoBehaviour
{
    private string _playerToken = null;
    
    public string PlayerToken => _playerToken;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void ReceivePlayerToken(string playerToken)
    {
        this._playerToken = playerToken;
        //Debug.Log("Received PlayerToken: " + playerToken);
    }
}
