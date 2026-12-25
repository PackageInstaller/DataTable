using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsBuyTicketsUIController : UIControllerBase
{
	public string m_ticketLimittextTmplate;

	[AutoBind("./Detail/ScoreResult/ConsumeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_consumeButton;

	[AutoBind("./Detail/ScoreResult/TimeLimitedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ticketLimitText;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBG;

	[AutoBind("./Detail/ScoreResult/BGGroup/TitleText5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_butTicketNumText;

	[AutoBind("./Detail/ScoreResult/ConsumeButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyCoinText;

	public event Action EventOnBuyTicketBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	private void Start()
	{
		RefreshUI();
	}

	public void RefreshUI()
	{
		int alreadyBuyTicketToday = ArenaKnockoutsHelper.GetAlreadyBuyTicketToday();
		int maxBuyTicketCountOneDay = ArenaKnockoutsHelper.GetMaxBuyTicketCountOneDay();
		m_ticketLimitText.text = string.Format(m_ticketLimittextTmplate, maxBuyTicketCountOneDay.ToString(), alreadyBuyTicketToday.ToString(), maxBuyTicketCountOneDay.ToString());
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold);
		m_butTicketNumText.text = configDataConfigableConstInt.ToString();
		m_buyCoinText.text = (configDataConfigableConstInt * configDataConfigableConstInt2).ToString();
	}

	private void Init()
	{
		m_consumeButton.OnClick.AddListener(() =>
		{
			if (EventOnBuyTicketBtnClick != null)
			{
				EventOnBuyTicketBtnClick();
			}
		});
		m_ticketLimittextTmplate = m_ticketLimitText.text;
	}
}
