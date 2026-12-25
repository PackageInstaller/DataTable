using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AddTicketUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_typeStateCtrl;

	[AutoBind("./Detail/Button/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemIconImage;

	[AutoBind("./Detail/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_ticketCountText;

	[AutoBind("./Detail/Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_needItemCountText;

	[AutoBind("./Detail/SurplusGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leftItemCountText;

	public Action actionOnCloseBtnClicked;

	public Action actionOnAddBtnClicked;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_addBtn.onClick.AddListener(OnAddBtnClicked);
	}

	public void UpdateView(AddTicketContext p1)
	{
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_TimeTip);
		m_leftItemCountText.text = string.Format(format, p1.leftItemCount);
		m_needItemCountText.text = p1.needItemCount.ToString();
		m_ticketCountText.text = p1.changeTicketCount.ToString();
		string text = string.Empty;
		switch (p1.secretsType)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			text = "Monster";
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			text = "Lighthasm";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_typeStateCtrl.SetToUIStateExtra(text);
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.itemId);
		Sprite sprite = null;
		if (configDataItemInfo != null)
		{
			sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		if (sprite != null)
		{
			m_itemIconImage.sprite = sprite;
			m_itemIconImage.enabled = true;
		}
		else
		{
			m_itemIconImage.enabled = false;
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void ResetClickState()
	{
		m_canClick = true;
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnAddBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			if (actionOnAddBtnClicked != null)
			{
				actionOnAddBtnClicked();
			}
		}
	}
}
