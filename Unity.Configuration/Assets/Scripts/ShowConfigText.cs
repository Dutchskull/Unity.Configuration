using ConfigToJson;
using TMPro;
using UnityEngine;

public class ShowConfigText : MonoBehaviour
{
    private void Start()
    {
        if (TryGetComponent(out TMP_Text text))
        {
            text.text = ConfigProvider.Configuration.ToJsonString();
        }
    }
}
