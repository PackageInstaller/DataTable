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

public class BotGameRankRewardItemUICtrl : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	private List<CommonItemIconUIController> m_items;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_numState;

	[AutoBind("./NumState/RankValue", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankValue;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemDummyGroup;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_items = new List<CommonItemIconUIController>(5);
		for (int i = 0; i < 5; i++)
		{
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemDummyGroup));
			commonItemIconUIController.SetActiveSafely(p2: false);
			m_items.Add(commonItemIconUIController);
		}
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this, p2: false);
		}
	}

	public void UpdateView(int p1, ConfigDataBotGameRankRewardInfo p2)
	{
		m_switchState.SetToUIStateExtra((p1 % 2 == 0) ? "White" : "Normal");
		m_numState.SetToUIStateExtra(p1 switch
		{
			2 => "Third", 
			1 => "Second", 
			0 => "First", 
			_ => "Other", 
		});
		m_rankValue.SetTextSafely(p2.Desc);
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p2.RewardMailTemplateId);
		if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count > 0)
		{
			int num = 0;
			for (num = 0; num < configDataMailInfo.Attachments.Count && num < 5; num++)
			{
				m_items.get_Item(num).SetItemInfo(configDataMailInfo.Attachments.get_Item(num));
				m_items.get_Item(num).RegisterDefaultItemClick();
				m_items.get_Item(num).SetActiveSafely(p2: true);
			}
			while (num < m_items.Count)
			{
				m_items.get_Item(num++).SetActiveSafely(p2: false);
			}
		}
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}
}
