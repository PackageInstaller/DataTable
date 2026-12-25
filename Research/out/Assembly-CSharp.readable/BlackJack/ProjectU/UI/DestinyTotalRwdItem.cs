using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyTotalRwdItem : UIControllerBase
{
	public StargazingLevelRewardInfo m_cfg;

	public IStaticActor m_staticActor;

	public CommonItemIconUIController m_itemRwdCtrl;

	public Action onExchange;

	public bool m_bCanGet;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	protected override void OnBindFiledsCompleted()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_itemRwdCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_btnExchange.onClick.AddListener(OnExchange);
		base.OnBindFiledsCompleted();
	}

	public void Show(StargazingLevelRewardInfo p1, IStaticActor p2)
	{
		m_cfg = p1;
		m_staticActor = p2;
		Refresh();
	}

	public void Refresh()
	{
		m_bCanGet = false;
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		m_btnExchange.interactable = false;
		m_txtValue.text = m_cfg.TotalLevel.ToString();
		if (!m_staticActor._0024zLd(m_cfg.TotalLevel))
		{
			if (m_cfg.TotalLevel > m_staticActor._0024yLd())
			{
				m_btnState.SetToUIStateExtra("Grey");
			}
			else
			{
				m_btnExchange.interactable = true;
				m_btnState.SetToUIStateExtra("Normal");
				m_bCanGet = true;
			}
		}
		else
		{
			m_btnState.SetToUIStateExtra("Got");
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_cfg.RewardDropId, out var p);
		if (p.Count > 0)
		{
			m_itemRwdCtrl.SetItemInfo(p.get_Item(0), p.get_Item(0).m_count > 0);
			m_itemRwdCtrl.Init();
			m_itemRwdCtrl.RegisterDefaultItemClick();
		}
		else
		{
			m_itemRwdCtrl.SetNoItemInfo();
		}
	}

	private void OnExchange()
	{
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (!m_staticActor._0024zLd(m_cfg.TotalLevel) && m_cfg.TotalLevel <= m_staticActor._0024yLd())
		{
			DestinyCharacterGetTotalRwdNetTask destinyCharacterGetTotalRwdNetTask = new DestinyCharacterGetTotalRwdNetTask(m_staticActor._0024IJC(), m_cfg.TotalLevel);
			destinyCharacterGetTotalRwdNetTask.EventOnGetCharacterRwdTotalLvRewardAck = OnCharacterTotalLevelRewardAck;
			destinyCharacterGetTotalRwdNetTask.Start();
		}
	}

	private void OnCharacterTotalLevelRewardAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			return;
		}
		if (p4 != null)
		{
			ShowRewardUITask.StartUITask(p4);
		}
		if (onExchange != null)
		{
			onExchange();
		}
	}
}
