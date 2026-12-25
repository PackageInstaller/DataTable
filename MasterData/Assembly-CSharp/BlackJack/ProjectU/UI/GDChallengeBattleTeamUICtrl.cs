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

	public void Init(GameObject p1)
	{
		m_heroPrefab = p1;
	}

	public void UpdateView(GDTribulationBattleRecordInfo p1, int p2, int p3, int p4)
	{
		foreach (GDChallengeBattleTeamHeroUICtrl heroCtrl in m_heroCtrls)
		{
			heroCtrl.SetActiveSafely(p2: false);
		}
		m_recordInfo = p1;
		string p5 = ((p1 == null) ? "Empty" : "Normal");
		m_mainStateCtrl.SetToUIStateExtra(p5, p2: false, p3: false);
		if (p1 != null)
		{
			int count = p1.CharInfos.Count;
			int count2 = m_heroCtrls.Count;
			for (int i = 0; i < count; i++)
			{
				CharSimpleInfo charSimpleInfo = p1.CharInfos.get_Item(i);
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
				gDChallengeBattleTeamHeroUICtrl.SetActiveSafely(p2: true);
				gDChallengeBattleTeamHeroUICtrl.UpdateView(charSimpleInfo, p1.SPCharIds.ContainsKey(charSimpleInfo.CharId));
			}
			m_passCountText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTurnCont.GetString(), p1.TurnCount));
			m_battleDiffState2.SetToUIStateExtra(p4 switch
			{
				2 => "Hard", 
				1 => "Normal", 
				_ => "Challenge", 
			});
		}
		else
		{
			string text;
			if (p2 > 0)
			{
				text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamName);
				StringTableId p6 = ((p2 == 1) ? StringTableId.StringTableId_PeakArenaReplayRound2 : StringTableId.StringTableId_PeakArenaReplayRound3);
				text += ConfigDataUtils._0024thb(p6);
			}
			else
			{
				text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTBattleTeamTip);
			}
			m_battleIndexText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTBattleIdx.GetString(), p2 + 1));
			m_battleSceneLevelText.SetTextSafely(p3);
			m_emptyText.SetTextSafely(text);
			m_battleDiffState.SetToUIStateExtra(p4 switch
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
