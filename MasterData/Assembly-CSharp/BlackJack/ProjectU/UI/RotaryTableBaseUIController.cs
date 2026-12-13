using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableBaseUIController : UIControllerBase
{
	public bool m_skipAnim;

	[SerializeField]
	protected bool m_isPlaying;

	private bool m_isRewardGroupShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/TenTimesButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tenBtn;

	[AutoBind("./Detail/OneTimeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oneBtn;

	[AutoBind("./Detail/RewardRecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordBtn;

	[AutoBind("./Detail/TreasureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exchangeBtn;

	[AutoBind("./Detail/TreasureButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exchangeBtnRedMark;

	[AutoBind("./Detail/OneTimeButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_oneBtnCostIcon;

	public Text m_oneBtnCostValueTxt;

	[AutoBind("./Detail/OneTimeButton/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnTitleObj;

	[AutoBind("./Detail/OneTimeButton/TitleOver", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnOverObj;

	[AutoBind("./Detail/OneTimeButton/Free", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnFreeObj;

	[AutoBind("./Detail/OneTimeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnRedPointObj;

	[AutoBind("./Detail/TenTimesButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tenBtnCostIcon;

	public Text m_tenBtnCostValueTxt;

	[AutoBind("./Detail/TenTimesButton/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnTitleObj;

	[AutoBind("./Detail/TenTimesButton/TitleOver", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnOverObj;

	[AutoBind("./Detail/TenTimesButton/Free", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnFreeObj;

	[AutoBind("./Detail/TenTimesButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnRedPointObj;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tableRoot;

	[AutoBind("./PlayerCurrency/Crystal/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costItemImage;

	[AutoBind("./PlayerCurrency/Crystal/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costItemNumText;

	[AutoBind("./PlayerCurrency/Crystal", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_costItemAddButton;

	[AutoBind("./PlayerCurrency/CatDice", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_catDiceButton;

	[AutoBind("./PlayerCurrency/CatDice/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_catDiceItemImage;

	[AutoBind("./PlayerCurrency/CatDice/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_catDiceItemNumText;

	public bool IsPlaying => m_isPlaying;

	public event Action<bool> EventOnRollButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_oneBtnCostValueTxt = UIUtility.FindChildComponent<Text>(gameObject, "Detail/OneTimeButton/IconImage/ValueText", _1: false);
		m_tenBtnCostValueTxt = UIUtility.FindChildComponent<Text>(gameObject, "Detail/TenTimesButton/IconImage/ValueText", _1: false);
		SetButtonClickListener("m_oneBtn", OnOneBtnClick);
		SetButtonClickListener("m_tenBtn", OnTenBtnClick);
		InitLuckyProgress();
		InitRewardProgressBar();
		CreateTable();
		InitCurrencyBar();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public virtual void SetRewardGroupShow(bool _1, bool _1 = false)
	{
	}

	public virtual void RefreshView()
	{
		UpdateRedPoint();
		RefreshActivityTime();
		RefreshRewardProgress();
		RefreshPlayBtn();
		RefreshLuckyProgress();
	}

	private void OnArrowBtnClick(UIControllerBase _1)
	{
		SetRewardGroupShow(!m_isRewardGroupShow);
	}

	private void OnOneBtnClick(UIControllerBase _1)
	{
		if (!m_isPlaying && EventOnRollButtonClick != null)
		{
			EventOnRollButtonClick(obj: false);
		}
	}

	private void OnTenBtnClick(UIControllerBase _1)
	{
		if (!m_isPlaying && EventOnRollButtonClick != null)
		{
			EventOnRollButtonClick(obj: true);
		}
	}

	public virtual void UpdateRedPoint()
	{
		m_exchangeBtnRedMark.SetActiveSafely(RotaryTableUtils.CanBuyExchangeItem());
	}

	public void UpdateCostItem()
	{
		ItemInfo curDiceConsumeItem = RotaryTableUtils.GetCurDiceConsumeItem();
		if (curDiceConsumeItem != null)
		{
			m_costItemNumText.SetTextSafely((curDiceConsumeItem.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024BeD((CurrencyType)curDiceConsumeItem.ItemId).ToString() : GameStaticVar.gamePlayer._0024MOd(curDiceConsumeItem.ItemId, curDiceConsumeItem.ItemType).ToString());
			m_catDiceItemNumText.text = GameStaticVar.gamePlayer._0024MOd(RotaryTableUtils.ExchangeTicketId, ItemType.ItemType_Item).ToString();
		}
	}

	protected virtual void RefreshActivityTime()
	{
	}

	protected virtual void InitRewardProgressBar()
	{
	}

	protected virtual void RefreshRewardProgress()
	{
	}

	protected virtual void InitCurrencyBar()
	{
		ItemInfo curDiceConsumeItem = RotaryTableUtils.GetCurDiceConsumeItem();
		if (curDiceConsumeItem != null)
		{
			UIUtility.SetItemIcon(m_costItemImage, curDiceConsumeItem.ItemId, curDiceConsumeItem.ItemType);
			m_catDiceItemImage.sprite = AssetUtility.GetSprite(BagItemHelper._0024lKB(ItemType.ItemType_Item, RotaryTableUtils.ExchangeTicketId));
		}
	}

	protected virtual void InitLuckyProgress()
	{
	}

	protected virtual void RefreshLuckyProgress()
	{
	}

	protected virtual void CreateTable()
	{
	}

	protected virtual void RefreshPlayBtn()
	{
		bool flag = RotaryTableUtils.IsFuncOpen(_1: false) && RotaryTableUtils.IsActivityInOperation(_1: false);
		bool flag2 = GameStaticVar.gamePlayer._0024llD() > 0;
		m_oneBtnCostValueTxt.text = RotaryTableUtils.GetOnePrice().ToString();
		m_oneBtnCostIcon.SetActiveSafely(flag && !flag2);
		m_oneBtnCostValueTxt.SetActiveSafely(flag && !flag2);
		m_oneBtnTitleObj.SetActiveSafely(flag);
		m_oneBtnOverObj.SetActiveSafely(!flag);
		m_oneBtnFreeObj.SetActiveSafely(flag & flag2);
		m_oneBtnRedPointObj.SetActiveSafely(_1: false);
		m_tenBtnCostValueTxt.text = RotaryTableUtils.GetTenPrice().ToString();
		m_tenBtnCostIcon.SetActiveSafely(flag);
		m_tenBtnCostValueTxt.SetActiveSafely(flag);
		m_tenBtnTitleObj.SetActiveSafely(flag);
		m_tenBtnOverObj.SetActiveSafely(!flag);
		m_tenBtnFreeObj.SetActiveSafely(_1: false);
		m_tenBtnRedPointObj.SetActiveSafely(_1: false);
	}

	public void Play(int _1, bool _1, int _1, int _1, bool _1, Action _1)
	{
		RefreshLuckyProgress();
		StopAllCoroutines();
		if (m_skipAnim)
		{
			_1?.Invoke();
		}
		else
		{
			StartCoroutine(PlayAnimCoroutine(_1, _1, _1, _1, _1, _1));
		}
	}

	protected virtual IEnumerator PlayAnimCoroutine(int _1, bool _1, int _1, int _1, bool _1, Action _1)
	{
		m_isPlaying = true;
		yield return null;
		m_isPlaying = false;
		_1?.Invoke();
	}

	protected int GetCurrentLuckyValue()
	{
		return GameStaticVar.gamePlayer._0024LlD();
	}

	protected int GetMaxLuckyValue()
	{
		return ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_DiceMaxLuckyValue);
	}
}
