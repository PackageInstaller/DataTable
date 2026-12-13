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
		GameObject gameObject = AssetUtility.GetAsset(ConstDefine.m_bagItemResPath) as GameObject;
		m_itemPool.Init(gameObject, OnItemInit);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_actorPool.Init(OnActorInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		PrefabControllerCreater.CreateAllControllers(_1.obj);
		_1.CollectComponents();
		_1.GetComponent<CommonItemIconUIController>().RegisterDefaultItemClick();
	}

	private void OnActorInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleResultActorRewardUIController battleResultActorRewardUIController = GameObjectUtility.AddControllerToGameObject<BattleResultActorRewardUIController>(_1.obj);
		battleResultActorRewardUIController.actionOnEnd = (Action<ActorRewardBaseUIController>)Delegate.Combine(battleResultActorRewardUIController.actionOnEnd, new Action<ActorRewardBaseUIController>(OnActorAnimEnd));
		_1.AddComponent(battleResultActorRewardUIController);
	}

	private void OnReturnBtnClicked()
	{
		if (m_isShowEnd)
		{
			this.SetActiveSafely(_1: false);
			if (m_actionOnEnd != null)
			{
				m_actionOnEnd();
			}
			return;
		}
		m_mainStateCtrl.StopStateChanging(false, true);
		for (int i = 0; i < m_actorCtrlList.Count; i++)
		{
			m_actorCtrlList.get_Item(i).ImmediateEnd();
		}
		m_actorCtrlList.Clear();
		m_isShowEnd = true;
	}

	public void Show(int _1, long _1, int _1, DelegateDistrictInfo _1, List<BagItem> _1, List<BagItem> _1, List<BattleResultDataCollection.ActorResultInfo> _1, Action _1, bool _1)
	{
		HaveSoulReward = false;
		m_isShowEnd = false;
		m_actionOnEnd = _1;
		m_itemPool.ReleaseAll();
		if (_1 == null)
		{
			_1 = new List<BagItem>();
		}
		if (_1 == null)
		{
			_1 = new List<BagItem>();
		}
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) != null)
		{
			_1.RemoveAll(CheckShowItem);
			_1.RemoveAll(CheckShowItem);
			if (_1 > 0)
			{
				BagItem bagItem = new BagItem(ItemType.ItemType_Currency, 1);
				bagItem.m_count = (int)_1;
				_1.Insert(0, bagItem);
			}
		}
		foreach (BagItem item in _1)
		{
			m_itemPool.FetchComponent<CommonItemIconUIController>().SetItemInfo(item);
			if (item.m_type == ItemType.ItemType_Soul)
			{
				HaveSoulReward = true;
			}
		}
		foreach (BagItem item2 in _1)
		{
			m_itemPool.FetchComponent<CommonItemIconUIController>().SetItemInfo(item2);
			if (item2.m_type == ItemType.ItemType_Soul)
			{
				HaveSoulReward = true;
			}
		}
		this.SetActiveSafely(_1: true);
		UpdateActorView(_1);
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "ShowRepeat", _1: false, _1: true, delegate
		{
			PlayActorResult();
		});
		m_prestigeRoot1.SetActiveSafely(_1.hasPrestige);
		m_prestigeRoot2.SetActiveSafely(_1.hasPrestige);
		int prestigeValue = _1.prestigeValue;
		int num = ((_1.prestigeInfo != null) ? _1.prestigeInfo.MaxValue : 0);
		m_prestigeText.text = $"{prestigeValue}/{num}";
		m_prestigeAddText.text = _1.ToString();
		m_prestigeNameText.text = ((_1.prestigeInfo != null) ? (_1.prestigeInfo.Name + "：") : string.Empty);
	}

	private void UpdateActorView(List<BattleResultDataCollection.ActorResultInfo> _1)
	{
		m_actorPool.ReleaseAll();
		m_actorCtrlList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			BattleResultActorRewardUIController battleResultActorRewardUIController = m_actorPool.FetchComponent<BattleResultActorRewardUIController>();
			battleResultActorRewardUIController.SetInfo(_1.get_Item(i));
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

	private void OnActorAnimEnd(ActorRewardBaseUIController _1)
	{
		m_waitAnimActorCtrlList.Remove(_1);
		if (m_waitAnimActorCtrlList.Count == 0)
		{
			m_isShowEnd = true;
		}
	}

	private bool CheckShowItem(BagItem _1)
	{
		if (_1.m_type == ItemType.ItemType_Currency)
		{
			return _1.m_itemId == 1;
		}
		if (_1.ItemConfig.DirectUse)
		{
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId).FunType == ItemFunType.ItemFunType_TreasureBox;
		}
		return false;
	}
}
