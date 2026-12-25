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

public class ArenaRewardItemUIController : UIControllerBase
{
	public enum GetAwardState : byte
	{
		Received,
		CanGetAward,
		CannotGetAward
	}

	private ConfigDataArenaSeasonLevelInfo m_seasonLevelInfo;

	public GameObject m_itemPrefab;

	public List<CommonItemIconUIController> m_itemCtrls = new List<CommonItemIconUIController>();

	public Action<ConfigDataArenaSeasonLevelInfo> EventOnGetReward;

	[AutoBind("./Detail/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Detail/ItemDummyGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./Detail/ItemDummyGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./Detail/ItemDummyGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./Detail/ItemDummyGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

	[AutoBind("./Detail/ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_receiveButton;

	[AutoBind("./Detail/ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_receivedState;

	public ScrollItemBaseUIController ScrollItemCtrl { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPrefab = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		PrefabControllerCreater.CreateAllControllers(m_itemPrefab);
		m_itemCtrls.Clear();
		m_itemCtrls.Add(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemDummy1).GetComponent<CommonItemIconUIController>());
		m_itemCtrls.Add(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemDummy2).GetComponent<CommonItemIconUIController>());
		m_itemCtrls.Add(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemDummy3).GetComponent<CommonItemIconUIController>());
		m_itemCtrls.Add(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemDummy4).GetComponent<CommonItemIconUIController>());
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl.SetActiveSafely(p2: false);
		}
	}

	public override void Clear()
	{
		m_seasonLevelInfo = null;
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl.Clear();
			UnityEngine.Object.Destroy(itemCtrl);
		}
		m_itemCtrls.Clear();
		base.Clear();
	}

	public void UpdateView(ConfigDataArenaSeasonLevelInfo p1, GetAwardState p2)
	{
		m_seasonLevelInfo = p1;
		m_title.text = p1.Title;
		m_mapImage.SetActiveSafely(p1.HasMapReward);
		switch (p2)
		{
		case GetAwardState.Received:
			m_receiveButton.interactable = false;
			m_receivedState.SetToUIStateExtra("Received");
			break;
		case GetAwardState.CanGetAward:
			m_receiveButton.interactable = true;
			m_receivedState.SetToUIStateExtra("Normal");
			break;
		default:
			m_receiveButton.interactable = false;
			m_receivedState.SetToUIStateExtra("Gray");
			break;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.RewardDrop, out var p3);
		if (p3 != null)
		{
			int i;
			for (i = 0; i < p3.Count && i < m_itemCtrls.Count; i++)
			{
				m_itemCtrls.get_Item(i).SetItemInfo(p3.get_Item(i), p3.get_Item(i).m_count != 0);
				m_itemCtrls.get_Item(i).SetActiveSafely(p2: true);
				m_itemCtrls.get_Item(i).RegisterDefaultItemClick();
			}
			while (i < m_itemCtrls.Count)
			{
				m_itemCtrls.get_Item(i++).SetActiveSafely(p2: false);
			}
		}
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
		m_receiveButton.onClick.RemoveListener(OnReceiveButtonClick);
		m_receiveButton.onClick.AddListener(OnReceiveButtonClick);
	}

	private void OnReceiveButtonClick()
	{
		EventOnGetReward?.Invoke(m_seasonLevelInfo);
	}
}
