using UnityEngine;

namespace SuperScrollView;

public class FPSDisplay : MonoBehaviour
{
	private float PHLIBECGKMO;

	private GUIStyle HLKNIHBAMFE;

	private void Awake()
	{
		HLKNIHBAMFE = new GUIStyle();
		HLKNIHBAMFE.alignment = TextAnchor.UpperLeft;
		HLKNIHBAMFE.normal.background = null;
		HLKNIHBAMFE.fontSize = 25;
		HLKNIHBAMFE.normal.textColor = new Color(0f, 1f, 0f, 1f);
	}

	private void Update()
	{
		PHLIBECGKMO += (Time.deltaTime - PHLIBECGKMO) * 0.1f;
	}

	private void OnGUI()
	{
		int width = Screen.width;
		int height = Screen.height;
		Rect position = new Rect(0f, 0f, width, height * 2 / 100);
		float num = 1f / PHLIBECGKMO;
		string text = $"   {num:0.} FPS";
		GUI.Label(position, text, HLKNIHBAMFE);
	}
}
