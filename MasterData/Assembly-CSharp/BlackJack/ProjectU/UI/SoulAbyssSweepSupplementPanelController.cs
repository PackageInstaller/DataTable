using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssSweepSupplementPanelController : UIControllerBase
{
	private int m_inputCount;

	private int m_ticketCount;

	private int m_maxSupplementSweepTimes;

	private string m_sweepTicketName;

	public Action<int> ActionOnBuyOperation;

	public Action ActionOnItemImgClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Detail/BG/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./Detail/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./Detail/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemImgBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuy;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnBuyState;

	[AutoBind("./Detail/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputText;

	[AutoBind("./Detail/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSub;

	[AutoBind("./Detail/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAdd;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCancel;

	private int InputCount
	{
		get
		{
			return m_inputCount;
		}
		set
		{
			m_inputCount = value;
			UpdateBuyBtnState();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnCancel.AddClickListener(OnClose);
		m_btnBuy.AddClickListener(OnConfirm);
		m_btnSub.AddClickListener(OnSub);
		m_btnAdd.AddClickListener(OnAdd);
		m_itemImgBtn.AddClickListener(OnItemImgClick);
		m_inputText.onEndEdit.AddListener(OnInputEnd);
	}

	public void Show(int _1, ItemType _1, int _1)
	{
		m_state.SetToUIStateExtra("Show");
		m_maxSupplementSweepTimes = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_ticketCount = GameStaticVar.gamePlayer._0024MOd(_1, _1);
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AlreadyHaveCountTip);
		m_itemCount.SetTextSafely(string.Format(format, ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey), m_ticketCount));
		Sprite sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_itemImg.SetSpriteSafely(sprite);
		m_sweepTicketName = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
		InputCount = GetValidCount(1);
		m_inputText.text = InputCount.ToString();
	}

	public void OnClose()
	{
		m_state.SetToUIStateExtra("Close");
	}

	private void OnItemImgClick()
	{
		if (ActionOnItemImgClick != null)
		{
			ActionOnItemImgClick();
		}
	}

	private void OnConfirm()
	{
		if (ActionOnBuyOperation != null)
		{
			ActionOnBuyOperation(InputCount);
		}
	}

	private void OnInputEnd(string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			InputCount = ((result >= 0) ? GetValidCount(result) : 0);
			m_inputText.text = InputCount.ToString();
			if (InputCount < result)
			{
				ShowOverflowTip();
			}
		}
	}

	private void OnAdd()
	{
		int num = InputCount + 1;
		InputCount = GetValidCount(num);
		m_inputText.text = InputCount.ToString();
		if (InputCount < num)
		{
			ShowOverflowTip();
		}
	}

	private void OnSub()
	{
		if (InputCount > 1)
		{
			InputCount--;
			m_inputText.text = InputCount.ToString();
		}
	}

	private int GetValidCount(int _1)
	{
		return Math.Max(0, Math.Min(_1, Math.Min(m_ticketCount, m_maxSupplementSweepTimes)));
	}

	private void UpdateBuyBtnState()
	{
		m_btnBuyState.SetToUIStateExtra((InputCount <= 0 || InputCount > m_maxSupplementSweepTimes) ? "Gray" : "Normal");
	}

	private void ShowOverflowTip()
	{
		if (m_ticketCount < m_maxSupplementSweepTimes)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ItemNotEnough), m_sweepTicketName));
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_EnoughAddToLimit);
		}
	}
}
