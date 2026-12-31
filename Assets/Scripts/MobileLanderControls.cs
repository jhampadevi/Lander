using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

/// <summary>
/// Adds touch buttons at runtime. They act like W, A and D keys,
/// so the lander keeps one set of movement code for PC and Android.
/// </summary>
public class MobileLanderControls : MonoBehaviour
{
    private void Start()
    {
        if (!Application.isMobilePlatform)
        {
            return;
        }

        CreateButton("LEFT", "<Keyboard>/a", new Vector2(0.12f, 0.12f));
        CreateButton("RIGHT", "<Keyboard>/d", new Vector2(0.29f, 0.12f));
        CreateButton("THRUST", "<Keyboard>/w", new Vector2(0.86f, 0.14f));
    }

    private void CreateButton(string label, string keyPath, Vector2 anchor)
    {
        GameObject buttonObject = new GameObject(label + " Touch Button", typeof(RectTransform), typeof(Image));
        buttonObject.transform.SetParent(transform, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = anchor;
        buttonRect.anchorMax = anchor;
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(145f, 145f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.08f, 0.16f, 0.24f, 0.72f);
        OnScreenButton onScreenButton = buttonObject.AddComponent<OnScreenButton>();
        onScreenButton.controlPath = keyPath;

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text buttonText = textObject.GetComponent<Text>();
        buttonText.text = label;
        buttonText.alignment = TextAnchor.MiddleCenter;
        buttonText.color = Color.white;
        buttonText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        buttonText.fontSize = 23;
        buttonText.fontStyle = FontStyle.Bold;
        buttonText.raycastTarget = false;
    }
}
