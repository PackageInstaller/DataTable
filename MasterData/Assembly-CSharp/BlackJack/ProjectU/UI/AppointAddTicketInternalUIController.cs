using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointAddTicketInternalUIController : UIControllerBase
{
	public Action<AddTicketContext> actionOnAddBtnClicked;

	private bool m_canClick;

	private AddTicketContext m_addTicketContext;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./Button/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIconImage;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ticketCountText;

	[AutoBind("./Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_needItemCountText;

	[AutoBind("./SurplusGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftItemCountText;

	[AutoBind("./Minus", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minus;

	[AutoBind("./Add", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_add;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addBtn.onClick.AddListener(OnAddBtnClicked);
		m_minus.onClick.AddListener(() =>
		{
			OnChgItem(-1);
		});
		m_add.onClick.AddListener(() =>
		{
			OnChgItem(1);
		});
	}

	private void OnChgItem(int _1)
	{
		int needItemCount = m_addTicketContext.needItemCount;
		needItemCount += _1;
		needItemCount = ((needItemCount > m_addTicketContext.leftItemCount) ? m_addTicketContext.leftItemCount : needItemCount);
		needItemCount = ((needItemCount <= 1) ? 1 : needItemCount);
		m_addTicketContext.needItemCount = needItemCount;
		ShowInternal();
	}

	public void UpdateView(AddTicketContext _1)
	{
		m_addTicketContext = _1;
		ShowInternal();
	}

	private void ShowInternal()
	{
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_TimeTip);
		m_leftItemCountText.text = string.Format(format, m_addTicketContext.leftItemCount);
		m_needItemCountText.text = m_addTicketContext.needItemCount.ToString();
		m_ticketCountText.text = (m_addTicketContext.changeTicketCount * m_addTicketContext.needItemCount).ToString();
		string text = string.Empty;
		switch (m_addTicketContext.secretsType)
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
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_addTicketContext.itemId);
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

	public void ResetClickState()
	{
		m_canClick = true;
	}

	private void OnAddBtnClicked()
	{
		if (actionOnAddBtnClicked != null)
		{
			actionOnAddBtnClicked(m_addTicketContext);
		}
	}
}
