using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.EditorTool;

public class UISceneControl : MonoBehaviour
{
	private static List<UISceneControl> m_map = new List<UISceneControl>();

	public UniversalRenderPipeline.EUISceneType uiSceneType = UniversalRenderPipeline.EUISceneType.UniversalUI;

	public void OnEnable()
	{
		m_map.Add(this);
		UniversalRenderPipeline.SwitchUiSceneType(uiSceneType);
	}

	public void OnDisable()
	{
		m_map.Remove(this);
		int type;
		if (m_map.Count != 0)
		{
			List<UISceneControl> map = m_map;
			type = (int)map.get_Item(map.Count - 1).uiSceneType;
		}
		else
		{
			type = 0;
		}
		UniversalRenderPipeline.SwitchUiSceneType((UniversalRenderPipeline.EUISceneType)type);
	}
}
