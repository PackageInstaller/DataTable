using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidLotteryUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Box", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_boxStateCtrl;

	[AutoBind("./OptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemStateCtrl;

	[AutoBind("./OptionGroup/Confirm", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmBtn;

	[AutoBind("./OptionGroup/Cancel", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelBtn;

	[AutoBind("./OptionGroup/Confirm/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./OptionGroup/Confirm/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_confirmText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	public Action actionOnConfirmBtnClicked;

	public Action actionOnCancelBtnClicked;

	public Action actionOnReturnBtnClicked;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
		m_backButton.onClick.AddListener(OnReturnBtnClicked);
	}

	public void UpdateView(MountainEventInfo p1)
	{
		m_canClick = true;
		ConfigDataMountainLotteryEventInfo configDataMountainLotteryEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainLotteryEventInfo(p1.EventId);
		if (configDataMountainLotteryEventInfo != null && configDataMountainLotteryEventInfo.Price.Count > 0)
		{
			ItemInfo itemInfo = configDataMountainLotteryEventInfo.Price.get_Item(0);
			UIUtility.SetItemRarityIcon(m_iconImage, itemInfo.ItemId, itemInfo.ItemType);
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidLotteryText);
			m_confirmText.text = string.Format(format, UIUtility.GetItemName(itemInfo.ItemId, itemInfo.ItemType), itemInfo.Count);
		}
		PlayShow();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_boxStateCtrl.SetToUIStateExtra("Show");
		m_itemStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_canClick = false;
		m_boxStateCtrl.SetToUIStateExtra("Close");
		m_itemStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnConfirmBtnClicked()
	{
		if (m_canClick && actionOnConfirmBtnClicked != null)
		{
			actionOnConfirmBtnClicked();
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick && actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnCancelBtnClicked()
	{
		if (m_canClick && actionOnCancelBtnClicked != null)
		{
			actionOnCancelBtnClicked();
		}
	}
}
