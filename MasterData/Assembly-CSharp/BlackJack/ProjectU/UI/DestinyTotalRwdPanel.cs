using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyTotalRwdPanel : UIControllerBase
{
	public IStaticActor m_curActor;

	public Action onClose;

	public UIItemList<DestinyTotalRwdItem> m_goodsItems = new UIItemList<DestinyTotalRwdItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/BGImages/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./Detail/ScrollRect/ViewPort/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ScrollRect/ViewPort/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_itemScroll;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBack.onClick.AddListener(OnClose);
		m_btnClose.onClick.AddListener(OnClose);
		m_goodsItems.Create(m_itemRoot, m_itemRoot.transform, m_itemProtype, 5);
	}

	public void Show(IStaticActor _1)
	{
		m_uiState.SetToUIStateExtra("Show");
		m_curActor = _1;
		UpdateView();
		m_itemScroll.verticalNormalizedPosition = 1f;
	}

	public void OnClose()
	{
		m_uiState.SetToUIStateExtra("Close");
		if (onClose != null)
		{
			onClose();
		}
	}

	public void UpdateView()
	{
		m_goodsItems.ClearItem();
		m_txtValue.text = m_curActor._0024wKd().ToString();
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_curActor._0024MIC());
		if (configDataCharacterStargazingLevelRewardInfo == null)
		{
			return;
		}
		List<StargazingLevelRewardInfo> list = configDataCharacterStargazingLevelRewardInfo.RewardInfo.ToList();
		list.Sort((StargazingLevelRewardInfo stargazingLevelRewardInfo, StargazingLevelRewardInfo stargazingLevelRewardInfo2) =>
		{
			bool flag = m_curActor._0024xKd(stargazingLevelRewardInfo.TotalLevel);
			bool flag2 = m_curActor._0024xKd(stargazingLevelRewardInfo2.TotalLevel);
			if (flag == flag2)
			{
				return stargazingLevelRewardInfo.TotalLevel - stargazingLevelRewardInfo2.TotalLevel;
			}
			return flag ? 1 : (-1);
		});
		for (int num = 0; num < list.Count; num++)
		{
			DestinyTotalRwdItem destinyTotalRwdItem = m_goodsItems.CreateItem();
			destinyTotalRwdItem.Show(list.get_Item(num), m_curActor);
			destinyTotalRwdItem.onExchange = OnExchangeAck;
		}
	}

	public void OnExchangeAck()
	{
		UpdateView();
	}
}
