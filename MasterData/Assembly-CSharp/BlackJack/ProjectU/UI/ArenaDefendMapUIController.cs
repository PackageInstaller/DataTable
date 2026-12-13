using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaDefendMapUIController : UIControllerBase
{
	private readonly List<ArenaDefendMapItemUIController> m_defendMapCtrlList = new List<ArenaDefendMapItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/SceneListScrollView/ViewPort/Contect", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_contect;

	[AutoBind("./Detail/ConfirmGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmtButton;

	[AutoBind("./Detail/ConfirmGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_confirmtButtonUIState;

	[AutoBind("./Detail/DefendMapItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_defendMapItem;

	public int CurrentSelectMapId { get; private set; }

	public bool IsEnable => m_commonUIState.gameObject.activeSelf;

	public event Action<int> EventOnDefendFormation;

	public event Action<int> EventOnClickDefendMapItem;

	public event Action<int, int> EventOnGetDefendAchievementRewardClickCallBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		m_commonUIState.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (ArenaDefendMapItemUIController defendMapCtrl in m_defendMapCtrlList)
		{
			defendMapCtrl.Clear();
		}
		m_defendMapCtrlList.Clear();
	}

	public void UpdateDefendMapItemList(ArenaPlayerInfo _1, bool _1)
	{
		m_commonUIState.SetToUIStateExtra("Show", !_1, false);
		CurrentSelectMapId = _1.CurDefensiveBattleMapId;
		int num = 0;
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item in _1.BattleMap2Defensive)
		{
			ArenaDefendMapItemUIController arenaDefendMapItemUIController;
			if (num >= m_defendMapCtrlList.Count)
			{
				arenaDefendMapItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaDefendMapItemUIController>(GameObjectInstanteUtil.Instantiate(m_defendMapItem, m_contect));
				arenaDefendMapItemUIController.EventOnDefendFormationClickCallBack += OnDefendFormation;
				arenaDefendMapItemUIController.EventOnGetDefendAchievementRewardClickCallBack += OnGetDefendAchievementRewardClickCallBack;
				arenaDefendMapItemUIController.EventOnDefendMapSelectCallBack += OnDefendMapSelectCallBack;
				arenaDefendMapItemUIController.EventOnClickDefendMapItem += OnClickDefendMapItem;
				m_defendMapCtrlList.Add(arenaDefendMapItemUIController);
			}
			else
			{
				arenaDefendMapItemUIController = m_defendMapCtrlList.get_Item(num);
			}
			arenaDefendMapItemUIController.UpdateInfo(_1, item.Value, item.Key == CurrentSelectMapId, _1);
			num++;
		}
		while (num < m_defendMapCtrlList.Count)
		{
			m_defendMapCtrlList.get_Item(num++).Hide();
		}
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_commonUIState.SetActiveSafely(_1: false);
		});
	}

	private void OnDefendFormation(int _1)
	{
		OnClickDefendMapItem(_1);
		if (EventOnDefendFormation != null)
		{
			EventOnDefendFormation(_1);
		}
	}

	private void OnDefendMapSelectCallBack(int _1)
	{
		CurrentSelectMapId = _1;
		OnClickDefendMapItem(_1);
	}

	private void OnClickDefendMapItem(int _1)
	{
		if (EventOnClickDefendMapItem != null)
		{
			EventOnClickDefendMapItem(_1);
		}
	}

	private void OnGetDefendAchievementRewardClickCallBack(int _1, int _1)
	{
		if (EventOnGetDefendAchievementRewardClickCallBack != null)
		{
			EventOnGetDefendAchievementRewardClickCallBack(_1, _1);
		}
	}
}
