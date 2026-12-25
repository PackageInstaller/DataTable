using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeRankCompleteTeamUICtrl : UIControllerBase
{
	public Action<int> ActionOnHeroHeadClick;

	private GameObjectPool<GDChallengeRankCompleteTeamHeroUICtrl> m_heroPool = new GameObjectPool<GDChallengeRankCompleteTeamHeroUICtrl>();

	[AutoBind("./HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamHeroRoot;

	[AutoBind("./HeroScrollView/Viewport/Content/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_teamHeroProto;

	[AutoBind("./Tittle/RoundGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundCountText;

	[AutoBind("./Tittle/TeamState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teamIndexState;

	[AutoBind("./Tittle/TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleDiffState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPool.Setup(m_teamHeroProto, m_teamHeroRoot);
	}

	public void UpdateView(GDTribulationBattleRecordInfo p1, int p2)
	{
		m_heroPool.Deactive();
		if (p1 != null)
		{
			for (int i = 0; i < p1.CharInfos.Count; i++)
			{
				CharSimpleInfo charSimpleInfo = p1.CharInfos.get_Item(i);
				GDChallengeRankCompleteTeamHeroUICtrl gDChallengeRankCompleteTeamHeroUICtrl = m_heroPool.Allocate();
				gDChallengeRankCompleteTeamHeroUICtrl.UpdateView(charSimpleInfo, p1.SPCharIds.ContainsKey(charSimpleInfo.CharId));
				gDChallengeRankCompleteTeamHeroUICtrl.ActionOnHeroHeadClick = OnHeroHeadClick;
			}
			m_teamIndexState.SetToUIStateExtra(p2.ToString());
			m_roundCountText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTurnCont.GetString(), p1.TurnCount));
			CommonUIStateController battleDiffState = m_battleDiffState;
			string p3;
			if (p1.Difficulty == 1)
			{
				p3 = "Normal";
			}
			else
			{
				p3 = ((p1.Difficulty == 2) ? "Hard" : "Challenge");
			}
			battleDiffState.SetToUIStateExtra(p3);
		}
	}

	private void OnHeroHeadClick(int p1)
	{
		ActionOnHeroHeadClick?.Invoke(p1);
	}
}
