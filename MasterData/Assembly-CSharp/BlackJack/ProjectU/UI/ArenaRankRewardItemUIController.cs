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
			itemCtrl.SetActiveSafely(p2: false);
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

	public void UpdateView(ConfigDataArenaRankRewardInfo p1, int p2)
	{
		m_switchState.SetToUIStateExtra((p2 % 2 == 1) ? "White" : "Normal");
		if (p1.HighRank == p1.LowRank)
		{
			m_numState.SetToUIStateExtra(ArenaHelper._0024meb(p1.HighRank), p2: true);
			m_rankValue.SetActiveSafely(p2: false);
		}
		else
		{
			m_numState.SetToUIStateExtra(ArenaHelper._0024meb(p1.HighRank), p2: true);
			m_rankValue.text = $"{p1.HighRank}-{p1.LowRank}";
			m_rankValue.SetActiveSafely(p2: true);
		}
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1.MailTemplateId);
		if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count > 0)
		{
			for (p2 = 0; p2 < configDataMailInfo.Attachments.Count; p2++)
			{
				m_itemCtrls.get_Item(p2).SetItemInfo(configDataMailInfo.Attachments.get_Item(p2));
				m_itemCtrls.get_Item(p2).RegisterDefaultItemClick();
				m_itemCtrls.get_Item(p2).SetActiveSafely(p2: true);
			}
			while (p2 < m_itemCtrls.Count)
			{
				m_itemCtrls.get_Item(p2++).SetActiveSafely(p2: false);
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
	}
}
