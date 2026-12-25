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

internal class GamePlotDetailUIController : UIControllerBase
{
	private List<Transform> m_rewardItemsDummy = new List<Transform>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Panel", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panel;

	[AutoBind("./Panel/PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelTitle;

	[AutoBind("./Panel/PanelTitle/TitleText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTagText;

	[AutoBind("./Panel/PanelTitle/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Panel/PanelTitle/SmallTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_subTitleText;

	[AutoBind("./Panel/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descScrollView;

	[AutoBind("./Panel/DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Panel/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goButton;

	[AutoBind("./Panel/Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goButtonText;

	[AutoBind("./Panel/Button/GreyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goButtonGreyText;

	[AutoBind("./Panel/Reward/DummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardGroup;

	[AutoBind("./BG/ImgDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bg;

	public Action ActionOnCloseBtnClick { get; set; }

	public Action ActionOnGoButtonClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_goButton.AddClickListener(OnGoButtonClick);
		m_rewardItemsDummy.Clear();
		for (int num = 0; num < m_rewardGroup.childCount; num++)
		{
			Transform child = m_rewardGroup.GetChild(num);
			if (child.name.StartsWith("Dummy"))
			{
				m_rewardItemsDummy.Add(child);
			}
		}
	}

	public void ShowUI(int p1)
	{
		FillDetailInfo(p1);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	public void FillDetailInfo(int p1)
	{
		ConfigDataStorySumItemInfo configDataStorySumItemInfo = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(p1);
		if (configDataStorySumItemInfo == null)
		{
			return;
		}
		m_titleText.SetTextSafely(configDataStorySumItemInfo.Title);
		m_titleTagText.SetTextSafely(configDataStorySumItemInfo.TitleTag);
		m_subTitleText.SetTextSafely(configDataStorySumItemInfo.SubTitle);
		m_descText.SetTextSafely(configDataStorySumItemInfo.Desc);
		if (!string.IsNullOrEmpty(configDataStorySumItemInfo.BGImage))
		{
			m_bg.SetSpriteSafely(AssetUtility.GetSprite(configDataStorySumItemInfo.BGImage));
		}
		if (configDataStorySumItemInfo.AdjustPos != null && configDataStorySumItemInfo.AdjustPos.Count > 0)
		{
			m_bg.rectTransform.SetAnchoredPositionX(configDataStorySumItemInfo.AdjustPos.get_Item(0).posX);
			m_bg.rectTransform.SetAnchoredPositionY(configDataStorySumItemInfo.AdjustPos.get_Item(0).posY);
			m_bg.rectTransform.SetLocalScaleX(configDataStorySumItemInfo.AdjustPos.get_Item(0).scaleX);
			m_bg.rectTransform.SetLocalScaleY(configDataStorySumItemInfo.AdjustPos.get_Item(0).scaleY);
		}
		List<StorySummarySpecialItemInfo> list = GameStaticVar.gamePlayer._0024ydD(p1);
		for (int i = 0; i < m_rewardItemsDummy.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItemsDummy.get_Item(i).GetComponentInChildren<CommonItemIconUIController>();
			if (i >= list.Count)
			{
				if (commonItemIconUIController != null)
				{
					commonItemIconUIController.SetActiveSafely(p2: false);
				}
				continue;
			}
			StorySummarySpecialItemInfo storySummarySpecialItemInfo = list.get_Item(i);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(storySummarySpecialItemInfo.ItemId);
			if (commonItemIconUIController == null)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(m_rewardItemsDummy.get_Item(i), new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID));
			commonItemIconUIController.SetItemCountStr($"{storySummarySpecialItemInfo.GotNums}/{storySummarySpecialItemInfo.TotalNums}");
			commonItemIconUIController.SetActiveSafely(p2: true);
			if (storySummarySpecialItemInfo.GotNums >= storySummarySpecialItemInfo.TotalNums && storySummarySpecialItemInfo.TotalNums > 0)
			{
				commonItemIconUIController.ShowTakenState();
			}
		}
	}

	private void OnGoButtonClick()
	{
		ActionOnGoButtonClick?.Invoke();
	}
}
