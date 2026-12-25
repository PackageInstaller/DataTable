using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsBetUIController : UIControllerBase
{
	public int m_currentBetCount = 1;

	public int m_matchUpId;

	public string m_userId;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CenterPanel/ButtonGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	[AutoBind("./Detail/CenterPanel/ButtonGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusButton;

	[AutoBind("./Detail/CenterPanel/ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addButton;

	[AutoBind("./Detail/CenterPanel/ButtonGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxButton;

	[AutoBind("./Detail/CenterPanel/TicketLeft/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalTicketNumText;

	[AutoBind("./Detail/CenterPanel/TodayLimitLeft/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_todayTicketNumText;

	[AutoBind("./Detail/DebtButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_betButton;

	public event Action<ArenaKnockoutsBetUIController> EventOnBetBtnClick;

	public event Action<ArenaKnockoutsBetUIController> EventOnMinusBtnClick;

	public event Action<ArenaKnockoutsBetUIController> EventOnAddBtnClick;

	public event Action<ArenaKnockoutsBetUIController> EventOnMaxBtnCLick;

	public event Action EventOnBGBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
		m_inputField.onEndEdit.AddListener((string p1) =>
		{
			int result = 1;
			if (int.TryParse(p1, out result))
			{
				int num = Mathf.Min(ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay() - ArenaKnockoutsHelper.GetUsedTicketCountToday(), ArenaKnockoutsHelper.GetPlayerTotalTicketCount());
				if (result <= 0)
				{
					result = 1;
				}
				else if (result > num)
				{
					result = num;
				}
			}
			m_currentBetCount = result;
			m_inputField.text = m_currentBetCount.ToString();
		});
	}

	public void SetInfoOnOpen(int p1, string p2)
	{
		m_matchUpId = p1;
		m_userId = p2;
	}

	public void RefreshUI()
	{
		int playerTotalTicketCount = ArenaKnockoutsHelper.GetPlayerTotalTicketCount();
		int usedTicketCountToday = ArenaKnockoutsHelper.GetUsedTicketCountToday();
		int maxBetTicketCountOneDay = ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay();
		SetTicketInfo(playerTotalTicketCount, maxBetTicketCountOneDay - usedTicketCountToday, maxBetTicketCountOneDay);
		m_inputField.text = m_currentBetCount.ToString();
	}

	private void SetTicketInfo(int p1, int p2, int p3)
	{
		m_totalTicketNumText.text = p1.ToString();
		m_todayTicketNumText.text = $"<color=#D8953FFF>{p2.ToString()}/</color>{p3.ToString()}";
	}

	private void Init()
	{
		m_betButton.OnClick.AddListener(() =>
		{
			if (EventOnBetBtnClick != null)
			{
				EventOnBetBtnClick(this);
			}
		});
		m_minusButton.OnClick.AddListener(() =>
		{
			if (EventOnMinusBtnClick != null)
			{
				EventOnMinusBtnClick(this);
			}
		});
		m_addButton.OnClick.AddListener(() =>
		{
			if (EventOnAddBtnClick != null)
			{
				EventOnAddBtnClick(this);
			}
		});
		m_maxButton.OnClick.AddListener(() =>
		{
			if (EventOnMaxBtnCLick != null)
			{
				EventOnMaxBtnCLick(this);
			}
		});
		m_blackBGButton.OnClick.AddListener(() =>
		{
			if (EventOnBGBtnClick != null)
			{
				EventOnBGBtnClick();
			}
		});
	}
}
