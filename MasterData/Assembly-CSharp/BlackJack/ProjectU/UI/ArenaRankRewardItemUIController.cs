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

public class ArenaRankRewardItemUIController : UIControllerBase
{
	public GameObject m_itemPrefab;

	public List<CommonItemIconUIController> m_itemCtrls = new List<CommonItemIconUIController>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numState;

	[AutoBind("./NumState/RankValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankValue;

	[AutoBind("./ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./ItemDummyGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./ItemDummyGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./ItemDummyGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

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
			itemCtrl.RegisterDefaultItemClick();
			itemCtrl.SetActiveSafely(_1: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl.Clear();
			UnityEngine.Object.Destroy(itemCtrl);
		}
		m_itemCtrls.Clear();
	}

	public void UpdateView(ConfigDataArenaRankRewardInfo _1, int _1)
	{
		m_switchState.SetToUIStateExtra((_1 % 2 == 1) ? "White" : "Normal");
		if (_1.HighRank == _1.LowRank)
		{
			m_numState.SetToUIStateExtra(ArenaHelper._0024fDb(_1.HighRank), true);
			m_rankValue.SetActiveSafely(_1: false);
		}
		else
		{
			m_numState.SetToUIStateExtra(ArenaHelper._0024fDb(_1.HighRank), true);
			m_rankValue.text = $"{_1.HighRank}-{_1.LowRank}";
			m_rankValue.SetActiveSafely(_1: true);
		}
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(_1.MailTemplateId);
		if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count > 0)
		{
			for (_1 = 0; _1 < configDataMailInfo.Attachments.Count; _1++)
			{
				m_itemCtrls.get_Item(_1).SetItemInfo(configDataMailInfo.Attachments.get_Item(_1));
				m_itemCtrls.get_Item(_1).RegisterDefaultItemClick();
				m_itemCtrls.get_Item(_1).SetActiveSafely(_1: true);
			}
			while (_1 < m_itemCtrls.Count)
			{
				m_itemCtrls.get_Item(_1++).SetActiveSafely(_1: false);
			}
		}
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}
}
