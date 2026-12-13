using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeBattleTeamUICtrl : UIControllerBase
{
	public Action<int> ActionOnReset;

	public Action ActionOnTeamClick;

	private GameObject m_heroPrefab;

	private List<GDChallengeBattleTeamHeroUICtrl> m_heroCtrls;

	private GDTribulationBattleRecordInfo m_recordInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamButton;

	[AutoBind("./ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./BgImages/Empty/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_emptyText;

	[AutoBind("./HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./EmptyGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleSceneLevelText;

	[AutoBind("./RoundText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_passCountText;

	[AutoBind("./EmptyGroup/RoundText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleIndexText;

	[AutoBind("./EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleDiffState;

	[AutoBind("./TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleDiffState2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroCtrls = new List<GDChallengeBattleTeamHeroUICtrl>(5) { null, null, null, null, null };
		m_resetButton.OnClick.AddListener(OnResetClick);
		m_teamButton.onClick.AddListener(OnTeamClick);
	}

	public void Init(GameObject _1)
	{
		m_heroPrefab = _1;
	}

	public void UpdateView(GDTribulationBattleRecordInfo _1, int _1, int _1, int _1)
	{
		foreach (GDChallengeBattleTeamHeroUICtrl heroCtrl in m_heroCtrls)
		{
			heroCtrl.SetActiveSafely(_1: false);
		}
		m_recordInfo = _1;
		string text = ((_1 == null) ? "Empty" : "Normal");
		m_mainStateCtrl.SetToUIStateExtra(text, false, false);
		if (_1 != null)
		{
			int count = _1.CharInfos.Count;
			int count2 = m_heroCtrls.Count;
			for (int i = 0; i < count; i++)
			{
				CharSimpleInfo charSimpleInfo = _1.CharInfos.get_Item(i);
				GDChallengeBattleTeamHeroUICtrl gDChallengeBattleTeamHeroUICtrl = m_heroCtrls.GetValueSafely(i);
				if (i >= count2 || gDChallengeBattleTeamHeroUICtrl == null)
				{
					gDChallengeBattleTeamHeroUICtrl = GameObjectInstanteUtil.Instantiate(m_heroPrefab, m_content.transform).AddPrefabController<GDChallengeBattleTeamHeroUICtrl>();
					if (i >= count2)
					{
						m_heroCtrls.Add(gDChallengeBattleTeamHeroUICtrl);
					}
					else
					{
						m_heroCtrls.set_Item(i, gDChallengeBattleTeamHeroUICtrl);
					}
				}
				gDChallengeBattleTeamHeroUICtrl.SetActiveSafely(_1: true);
				gDChallengeBattleTeamHeroUICtrl.UpdateView(charSimpleInfo, _1.SPCharIds.ContainsKey(charSimpleInfo.CharId));
			}
			m_passCountText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTurnCont.GetString(), _1.TurnCount));
			m_battleDiffState2.SetToUIStateExtra(_1 switch
			{
				2 => "Hard", 
				1 => "Normal", 
				_ => "Challenge", 
			});
		}
		else
		{
			string text2;
			if (_1 > 0)
			{
				text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_TeamName);
				StringTableId stringTableId = ((_1 == 1) ? StringTableId.StringTableId_PeakArenaReplayRound2 : StringTableId.StringTableId_PeakArenaReplayRound3);
				text2 += ConfigDataUtils._0024nGb(stringTableId);
			}
			else
			{
				text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GDTBattleTeamTip);
			}
			m_battleIndexText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTBattleIdx.GetString(), _1 + 1));
			m_battleSceneLevelText.SetTextSafely(_1);
			m_emptyText.SetTextSafely(text2);
			m_battleDiffState.SetToUIStateExtra(_1 switch
			{
				2 => "Hard", 
				1 => "Normal", 
				_ => "Challenge", 
			});
		}
	}

	private void OnResetClick()
	{
		if (ActionOnReset != null)
		{
			ActionOnReset(m_recordInfo.Difficulty);
		}
	}

	private void OnTeamClick()
	{
		if (m_recordInfo == null && ActionOnTeamClick != null)
		{
			ActionOnTeamClick();
		}
	}
}
