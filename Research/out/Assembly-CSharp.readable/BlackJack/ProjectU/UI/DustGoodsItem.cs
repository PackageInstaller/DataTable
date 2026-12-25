using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DustGoodsItem : UIControllerBase
{
	public ConfigDataSelectTimesExchangeInfo m_cfg;

	public CommonItemIconUIController m_itemRwdCtrl;

	public Action onExchange;

	[AutoBind("./ShiZhiSha/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnState;

	[AutoBind("./TextExchange", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChangeTimes;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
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

	public void Show(ConfigDataSelectTimesExchangeInfo p1, int p2)
	{
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024ebD(p1.ID);
		m_txtChangeTimes.text = $"{num}/{p1.ExchangeTimes}";
		m_txtValue.text = p1.NeedSelectTimes.ToString();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.Reward, out var p3);
		if (p3.Count > 0)
		{
			m_itemRwdCtrl.SetItemInfo(p3.get_Item(0), p3.get_Item(0).m_count > 0);
			m_itemRwdCtrl.Init();
			m_itemRwdCtrl.RegisterDefaultItemClick();
		}
		else
		{
			m_itemRwdCtrl.SetNoItemInfo();
		}
		if (p1.ExchangeTimes > num && p1.NeedSelectTimes <= p2)
		{
			m_btnExchange.interactable = true;
			m_btnState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_btnExchange.interactable = false;
			m_btnState.SetToUIStateExtra("Gray");
		}
		m_cfg = p1;
	}

	private void OnExchange()
	{
		SelectCardGetAccRewardNetTask selectCardGetAccRewardNetTask = new SelectCardGetAccRewardNetTask(m_cfg.ID);
		selectCardGetAccRewardNetTask.onGetRwd = OnGetRwd;
		selectCardGetAccRewardNetTask.Start();
	}

	private void OnGetRwd(int p1, List<BagItem> p2)
	{
		if (p1 == 0)
		{
			ShowRewardUITask.StartUITask(p2);
			if (onExchange != null)
			{
				onExchange();
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}
}
