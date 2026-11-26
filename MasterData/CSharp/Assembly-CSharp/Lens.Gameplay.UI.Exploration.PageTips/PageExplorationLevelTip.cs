using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.worldExplore.ServerData;
using UnityEngine;

namespace Lens.Gameplay.UI.Exploration.PageTips;

public class PageExplorationLevelTip : FlymsgModule
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string M_PROCESS = "m_process";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LImageBinderWrapFloat m_mProcess;

	private const float CloseDelay = 5f;

	private const float LevelUpDelay = 0.7f;

	private const string SfxPopup = "Play_SFX_System_UI_General_Parchment_Switch_L3";

	private int m_mapId;

	private int m_level = 1;

	private int m_exp;

	private int m_closeTimer = -1;

	private int m_levelUpTimer = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_mProcess = new LImageBinderWrapFloat("m_process", bind);
	}

	protected override void SetData(object data)
	{
		m_mapId = 0;
		m_level = 0;
		m_exp = 0;
		if (data is ExplorationMapInfoData explorationMapInfoData)
		{
			m_mapId = explorationMapInfoData.mapId;
			m_level = Mathf.Max(0, explorationMapInfoData.lv);
			m_exp = Mathf.Max(0, explorationMapInfoData.exp);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Switch_L3");
		RefreshView();
		ResetLevelUpTimer();
		ResetCloseTimer();
	}

	public override void OnHide()
	{
		ClearLevelUpTimer();
		ClearCloseTimer();
		base.OnHide();
	}

	public override bool OnPause()
	{
		bool result = base.OnPause();
		ClearLevelUpTimer();
		ClearCloseTimer();
		return result;
	}

	private void RefreshView()
	{
		m_txtLevel.Value = (m_level - 1).ToString();
		m_mProcess.Value = CalculateProgress();
	}

	private float CalculateProgress()
	{
		if (m_mapId <= 0)
		{
			return 0f;
		}
		List<TDExploreLevel> exploreRewardTplByMapId = TDExploreLevelTable.GetExploreRewardTplByMapId(m_mapId);
		if (exploreRewardTplByMapId == null || exploreRewardTplByMapId.Count == 0)
		{
			return 0f;
		}
		if (m_level >= exploreRewardTplByMapId.Count)
		{
			return 1f;
		}
		TDExploreLevel? exploreRewardByMapIdAndLevel = TDExploreLevelTable.GetExploreRewardByMapIdAndLevel(m_mapId, m_level + 1);
		if (!exploreRewardByMapIdAndLevel.HasValue || exploreRewardByMapIdAndLevel.Value.exp <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp01((float)m_exp / (float)exploreRewardByMapIdAndLevel.Value.exp);
	}

	private void ResetLevelUpTimer()
	{
		ClearLevelUpTimer();
		m_levelUpTimer = TimerMgr.instance.Once(OnLevelUpTimer, 0.7f);
	}

	private void ClearLevelUpTimer()
	{
		if (m_levelUpTimer != -1)
		{
			TimerMgr.instance.Stop(m_levelUpTimer);
			m_levelUpTimer = -1;
		}
	}

	private void OnLevelUpTimer(float t)
	{
		ClearLevelUpTimer();
		m_txtLevel.Value = m_level.ToString();
	}

	private void ResetCloseTimer()
	{
		ClearCloseTimer();
		m_closeTimer = TimerMgr.instance.Once(OnCloseTimer, 5f);
	}

	private void ClearCloseTimer()
	{
		if (m_closeTimer != -1)
		{
			TimerMgr.instance.Stop(m_closeTimer);
			m_closeTimer = -1;
		}
	}

	private void OnCloseTimer(float t)
	{
		ClearCloseTimer();
		CloseFlymsg();
	}
}
