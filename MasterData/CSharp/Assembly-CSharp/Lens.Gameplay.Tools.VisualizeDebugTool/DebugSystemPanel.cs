using System.Collections.Generic;
using Gameplay.Tools.VisualizeDebugTool.Panel;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DebugSystemPanel : MonoBehaviour
{
	public DPSRecordPanel dpsRecordPanel;

	public MovieCapturePanel movieCapturePanel;

	public ExtraPanel extraPanelPrefab;

	public Transform extraPanelParent;

	public SubDebugPanel subPanelPrefab;

	public SubDebugPanel hiddenPanel;

	private Dictionary<string, SubDebugPanel> subPanelDict = new Dictionary<string, SubDebugPanel>();

	public Transform subPanelParent;

	public SubDebugPanel mainPanel;

	public SubDebugPanel PreviewPanel;

	public DebugDragMenu dragMenu;

	public WorldAOIDebugPanel aoiDebugPanel;

	public WorldAssetDebugPanel assetDebugPanel;

	public RogueDebugPanel rogueDebugPanel;

	public WorldAssetLoadInfoPanel assetLoadInfoPanel;

	public InfoInputDebugPanel infoInputDebugPanel;

	public void Init()
	{
		subPanelDict.set_Item("Main", mainPanel);
		subPanelDict.set_Item("Preview", PreviewPanel);
		subPanelDict.set_Item("Hidden", hiddenPanel);
	}

	public void SetHUDActive(bool _active)
	{
		subPanelParent.gameObject.SetActive(_active);
	}

	public bool IsHUDActive()
	{
		return subPanelParent.gameObject.activeSelf;
	}

	public void SwitchCategory(string category)
	{
	}

	public void RegisterFunction(BaseDebugAction action)
	{
		string key = (string.IsNullOrEmpty(action.Group) ? "DEFAULT" : action.Group);
		if (!subPanelDict.ContainsKey(key))
		{
			SubDebugPanel subDebugPanel = Object.Instantiate(subPanelPrefab, subPanelParent);
			subDebugPanel.Init();
			subDebugPanel.gameObject.SetActive(value: true);
			subPanelDict.Add(key, subDebugPanel);
		}
		subPanelDict.get_Item(key).RegisterFunction(action);
	}

	public DPSRecordPanel GetDPSRecordPanel()
	{
		return dpsRecordPanel;
	}

	public MovieCapturePanel GetMovieCapturePanel()
	{
		return movieCapturePanel;
	}

	public WorldAOIDebugPanel GetAOIPanel()
	{
		return aoiDebugPanel;
	}

	public WorldAssetDebugPanel GetAssetPanel()
	{
		return assetDebugPanel;
	}

	public InfoInputDebugPanel GetInputPanel()
	{
		return infoInputDebugPanel;
	}

	public WorldAssetLoadInfoPanel GetAssetLoadInfoPanel()
	{
		return assetLoadInfoPanel;
	}

	public RogueDebugPanel GetRogueDebugPanel()
	{
		return rogueDebugPanel;
	}

	public ExtraPanel GetExtraPanel()
	{
		return Object.Instantiate(extraPanelPrefab, extraPanelParent);
	}
}
