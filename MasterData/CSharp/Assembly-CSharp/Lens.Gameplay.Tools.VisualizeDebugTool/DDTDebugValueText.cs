using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DDTDebugValueText : MonoBehaviour
{
	private Text m_Text;

	private void Awake()
	{
		m_Text = transform.GetChild(0).GetComponent<Text>();
	}

	public void SetText(string InText)
	{
		m_Text.text = InText;
	}
}
