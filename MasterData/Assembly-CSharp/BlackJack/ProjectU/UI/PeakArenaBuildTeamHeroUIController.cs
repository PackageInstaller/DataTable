using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamHeroUIController : ScrollItemBaseUIController
{
	public Action<PeakArenaBuildTeamHeroUIController> EventOnHeroClick;

	public Action<PeakArenaBuildTeamHeroUIController> EventOnHeroCheckClick;

	public Func<int, bool> FuncOnCheckCanThisHeroJoinCurrentTeam;

	public CharacterListItemUIController m_actorCtrl;

	private PeakArenaBuildTeamUIController.PoolHeroUIData m_data;

	private PeakArenaBuildTeamUIController.HeroTab m_source;

	protected int m_charId;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy;

	[AutoBind("./LackTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lackTipObj;

	public int CharId => m_charId;

	public PeakArenaBuildTeamUIController.PoolHeroUIData Data => m_data;

	public PeakArenaBuildTeamUIController.HeroTab HeroTabSource => m_source;

	public void Init(GameObject p1)
	{
		Init(this, p2: false);
		GameObject p2 = GameObjectInstanteUtil.Instantiate(p1, m_heroItemDummy);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p2);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHeroItemClick));
		CharacterListItemUIController actorCtrl2 = m_actorCtrl;
		actorCtrl2.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl2.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnHeroCheckBtnClick));
		m_actorCtrl.SetCheckBtnActive(p1: true);
	}

	public void UpdateView(PeakArenaBuildTeamUIController.PoolHeroUIData p1, PeakArenaBuildTeamUIController.HeroTab p2, PeakArenaBuildTeamUIController.TeamTab p3)
	{
		m_data = p1;
		m_source = p2;
		if (p1 == null || p1.sActor == null)
		{
			m_charId = 0;
			m_lackTipObj.SetActiveSafely(p2: false);
			return;
		}
		m_charId = p1.sActor._0024IJC();
		if (p1.showInfo != null)
		{
			m_actorCtrl.Initialize(p1.showInfo, ItemIndex, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		}
		UpdateUIState();
	}

	public void UpdateUIState()
	{
		EquipSeparatorType equipSeparatorType = Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType();
		m_lackTipObj.SetActiveSafely(m_source == PeakArenaBuildTeamUIController.HeroTab.MyHero && GameStaticVar.gamePlayer._0024sWd(equipSeparatorType, m_charId, out var _, out var _, out var _));
		SetUIState((m_data != null) ? m_data.team : PeakArenaBuildTeamUIController.TeamTab.None);
	}

	private void SetUIState(PeakArenaBuildTeamUIController.TeamTab p1)
	{
		switch (p1)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			m_actorCtrl.m_stateController.SetToUIStateExtra("PrepareSelected", p2: true, p3: false);
			return;
		case PeakArenaBuildTeamUIController.TeamTab.SpareTeam:
			m_actorCtrl.m_stateController.SetToUIStateExtra("PreparePrepared", p2: true, p3: false);
			return;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			m_actorCtrl.m_stateController.SetToUIStateExtra("Yuanxi", p2: true, p3: false);
			return;
		}
		if (FuncOnCheckCanThisHeroJoinCurrentTeam == null || FuncOnCheckCanThisHeroJoinCurrentTeam(m_charId))
		{
			m_actorCtrl.m_stateController.SetToUIStateExtra("Normal", p2: true, p3: false);
		}
		else
		{
			m_actorCtrl.m_stateController.SetToUIStateExtra("Unavailable", p2: true, p3: false);
		}
	}

	private void OnHeroItemClick(CharacterListItemUIController p1)
	{
		if (EventOnHeroClick != null)
		{
			EventOnHeroClick(this);
		}
	}

	private void OnHeroCheckBtnClick(CharacterListItemUIController p1)
	{
		if (EventOnHeroCheckClick != null)
		{
			EventOnHeroCheckClick(this);
		}
	}
}
