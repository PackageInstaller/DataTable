using System;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class WorldDensityDebugPanel : MonoBehaviour, IPanelProvider
{
	public LButton m_WorldDensityChangeButton;

	public LTextMeshProUGUI m_WorldDensityLevelText;

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}

	private void Awake()
	{
		m_WorldDensityChangeButton.onClick.RemoveAllListeners();
		m_WorldDensityChangeButton.onClick.AddListener(OnClickChangeDensityButton);
		RefreshWorldDensityShow();
	}

	private void OnClickChangeDensityButton()
	{
	}

	private void RefreshWorldDensityShow()
	{
	}

	public int GetMaxLevel()
	{
		return Math.Max(Math.Max(EnemyDensityLevelMarkerDefine.LevelAmounts.Length, BreakItemDensityLevelMarkerDefine.LevelAmounts.Length), OtherItemDensityLevelMarkerDefine.LevelAmounts.Length);
	}
}
