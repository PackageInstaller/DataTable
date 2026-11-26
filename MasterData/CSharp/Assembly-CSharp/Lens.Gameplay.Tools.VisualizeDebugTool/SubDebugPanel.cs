using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class SubDebugPanel : MonoBehaviour
{
	private List<BaseDebugAction> m_debugActions = new List<BaseDebugAction>();

	private Dictionary<KeyCode, string> m_keyCodeToName = new Dictionary<KeyCode, string>
	{
		{
			KeyCode.LeftControl,
			"Ctrl"
		},
		{
			KeyCode.LeftAlt,
			"Alt"
		}
	};

	public ButtonItem buttonItem;

	public void Init()
	{
	}

	public void RegisterFunction(BaseDebugAction action)
	{
		if ((bool)this.buttonItem)
		{
			ButtonItem buttonItem = Object.Instantiate(this.buttonItem, transform);
			buttonItem.gameObject.SetActive(value: true);
			buttonItem.Init(action);
		}
	}
}
