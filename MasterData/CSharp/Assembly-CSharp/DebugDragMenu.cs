using Lens.Framework.UI;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

public class DebugDragMenu : MonoBehaviour
{
	[SerializeField]
	private LButton button;

	private BaseDebugAction m_action;

	private void Awake()
	{
		button.onClick.AddListener(OnClick);
	}

	public void Init(BaseDebugAction action)
	{
		m_action = action;
	}

	private void OnClick()
	{
		m_action.ButtonOnclick = true;
	}
}
