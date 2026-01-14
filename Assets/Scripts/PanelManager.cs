using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PanelManager : MonoBehaviour
{
    public TMP_Text levelNoText;
    public int levelNoIndex = 0;
    public GameObject panel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        levelNoText.text = "Level: " + levelNoIndex;
        panel.SetActive(true);
        
    }
}
