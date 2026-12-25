using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateRewardUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/HeroExpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_actorPool;

	[AutoBind("./Detail/Prestige/Text/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_prestigeText;

	[AutoBind("./Detail/Prestige/Text2/NumberText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_prestigeAddText;

	[AutoBind("./Detail/TitleText3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_prestigeRoot1;

	[AutoBind("./Detail/Prestige", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_prestigeRoot2;

	[AutoBind("./Detail/Prestige/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_prestigeNameText;

	private Action m_actionOnEnd;

	private bool m_isShowEnd;

	private List<ActorRewardBaseUIController> m_waitAnimActorCtrlList = new List<ActorRewardBaseUIController>();

	private List<BattleResultActorRewardUIController> m_actorCtrlList = new List<BattleResultActorRewardUIController>();

	public bool HaveSoulReward { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = AssetUtility.GetAsset(ConstDefine.m_bagItemResPath) as GameObject;
		m_itemPool.Init(p, OnItemInit);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_actorPool.Init(OnActorInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		PrefabControllerCreater.CreateAllControllers(p1.obj);
		p1.CollectComponents();
		p1.GetComponent<CommonItemIconUIController>().RegisterDefaultItemClick();
	}

	private void OnActorInit(GameObjectPool.PoolObjHolder p1)
	{
		BattleResultActorRewardUIController battleResultActorRewardUIController = GameObjectUtility.AddControllerToGameObject<BattleResultActorRewardUIController>(p1.obj);
		battleResultActorRewardUIController.actionOnEnd = (Action<ActorRewardBaseUIController>)Delegate.Combine(battleResultActorRewardUIController.actionOnEnd, new Action<ActorRewardBaseUIController>(OnActorAnimEnd));
		p1.AddComponent(battleResultActorRewardUIController);
	}

	private void OnReturnBtnClicked()
	{
		if (m_isShowEnd)
		{
			this.SetActiveSafely(p2: false);
			if (m_actionOnEnd != null)
			{
				m_actionOnEnd();
			}
			return;
		}
		m_mainStateCtrl.StopStateChanging(p1: false);
		for (int i = 0; i < m_actorCtrlList.Count; i++)
		{
			m_actorCtrlList.get_Item(i).ImmediateEnd();
		}
		m_actorCtrlList.Clear();
		m_isShowEnd = true;
	}

	public void Show(int p1, long p2, int p3, DelegateDistrictInfo p4, List<BagItem> p5, List<BagItem> p6, List<BattleResultDataCollection.ActorResultInfo> p7, Action p8, bool p9)
	{
		HaveSoulReward = false;
		m_isShowEnd = false;
		m_actionOnEnd = p8;
		m_itemPool.ReleaseAll();
		if (p5 == null)
		{
			p5 = new List<BagItem>();
		}
		if (p6 == null)
		{
			p6 = new List<BagItem>();
		}
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1) != null)
		{
			p5.RemoveAll(CheckShowItem);
			p6.RemoveAll(CheckShowItem);
			if (p2 > 0)
			{
				BagItem bagItem = new BagItem(ItemType.ItemType_Currency, 1);
				bagItem.m_count = (int)p2;
				p5.Insert(0, bagItem);
			}
		}
		foreach (BagItem item in p5)
		{
			m_itemPool.FetchComponent<CommonItemIconUIController>().SetItemInfo(item);
			if (item.m_type == ItemType.ItemType_Soul)
			{
				HaveSoulReward = true;
			}
		}
		foreach (BagItem item2 in p6)
		{
			m_itemPool.FetchComponent<CommonItemIconUIController>().SetItemInfo(item2);
			if (item2.m_type == ItemType.ItemType_Soul)
			{
				HaveSoulReward = true;
			}
		}
		this.SetActiveSafely(p2: true);
		UpdateActorView(p7);
		m_mainStateCtrl.SetToUIStateExtra(p9 ? "Show" : "ShowRepeat", p2: false, p3: true, (bool flag) =>
		{
			PlayActorResult();
		});
		m_prestigeRoot1.SetActiveSafely(p4.hasPrestige);
		m_prestigeRoot2.SetActiveSafely(p4.hasPrestige);
		int prestigeValue = p4.prestigeValue;
		int num = ((p4.prestigeInfo != null) ? p4.prestigeInfo.MaxValue : 0);
		m_prestigeText.text = $"{prestigeValue}/{num}";
		m_prestigeAddText.text = p3.ToString();
		m_prestigeNameText.text = ((p4.prestigeInfo != null) ? (p4.prestigeInfo.Name + "：") : string.Empty);
	}

	private void UpdateActorView(List<BattleResultDataCollection.ActorResultInfo> p1)
	{
		m_actorPool.ReleaseAll();
		m_actorCtrlList.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			BattleResultActorRewardUIController battleResultActorRewardUIController = m_actorPool.FetchComponent<BattleResultActorRewardUIController>();
			battleResultActorRewardUIController.SetInfo(p1.get_Item(i));
			m_actorCtrlList.Add(battleResultActorRewardUIController);
		}
	}

	private void PlayActorResult()
	{
		m_waitAnimActorCtrlList.Clear();
		if (m_actorCtrlList.Count > 0)
		{
			for (int i = 0; i < m_actorCtrlList.Count; i++)
			{
				m_waitAnimActorCtrlList.Add(m_actorCtrlList.get_Item(i));
				m_actorCtrlList.get_Item(i).Play();
			}
		}
	}

	private void OnActorAnimEnd(ActorRewardBaseUIController p1)
	{
		m_waitAnimActorCtrlList.Remove(p1);
		if (m_waitAnimActorCtrlList.Count == 0)
		{
			m_isShowEnd = true;
		}
	}

	private bool CheckShowItem(BagItem p1)
	{
		if (p1.m_type == ItemType.ItemType_Currency)
		{
			return p1.m_itemId == 1;
		}
		if (p1.ItemConfig.DirectUse)
		{
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId).FunType == ItemFunType.ItemFunType_TreasureBox;
		}
		return false;
	}
}
