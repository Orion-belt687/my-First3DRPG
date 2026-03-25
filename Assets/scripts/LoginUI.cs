// LoginUI.cs
using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    public InputField nicknameInput;
    public Button loginButton;

    void Start()
    {
        loginButton.onClick.AddListener(OnLogin);
    }

    void OnLogin()
    {
        string nickname = nicknameInput.text;
        // 连接服务器并发送昵称
        // 连接成功后切换到游戏场景
    }
}
