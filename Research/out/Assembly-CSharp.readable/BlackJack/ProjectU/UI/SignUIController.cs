using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SignUIController : UIControllerBase
{
	private List<SignRewardItemUIController> m_allSignList = new List<SignRewardItemUIController>();

	private GameObjectPool<SignRewardItemUIController> m_itemPool = new GameObjectPool<SignRewardItemUIController>();

	private SignRewardItemUIController m_lastSingRewardCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signUIStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/DateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dateGroup;

	[AutoBind("./Detail/DateGroup/SignItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signBoxItemPrefab;

	[AutoBind("./Detail/LastSignItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lastSignItem;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnSignTodayListClick;

	public event Action<ItemType, int, int> EventOnSignTodayBoxListClick;

	public event Action EventOnSignCloseButtonClick;

	public void EnableCloseButton(bool p1)
	{
		m_bgButton.enabled = p1;
		m_closeButton.enabled = p1;
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_signUIStateCtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnCloseButtonClick);
		m_bgButton.onClick.AddListener(OnCloseButtonClick);
		m_signBoxItemPrefab.SetActiveSafely(p2: false);
		m_itemPool.Setup(m_signBoxItemPrefab, m_dateGroup);
		for (int i = 0; i < 20; i++)
		{
			SignRewardItemUIController signRewardItemUIController = m_itemPool.Allocate(out var p);
			if (p)
			{
				signRewardItemUIController.EventOnSignTodayBoxOpenClick += OnSignBoxClick;
				signRewardItemUIController.EventOnSignTodayItemClick += OnSignItemClick;
			}
			m_allSignList.Add(signRewardItemUIController);
		}
		m_lastSingRewardCtrl = GameObjectUtility.AddControllerToGameObject<SignRewardItemUIController>(m_lastSignItem);
		m_lastSingRewardCtrl.EventOnSignTodayBoxOpenClick += OnSignBoxClick;
		m_lastSingRewardCtrl.EventOnSignTodayItemClick += OnSignItemClick;
		m_allSignList.Add(m_lastSingRewardCtrl);
		for (int j = 21; j < 31; j++)
		{
			SignRewardItemUIController signRewardItemUIController2 = m_itemPool.Allocate(out var p2);
			if (p2)
			{
				signRewardItemUIController2.EventOnSignTodayBoxOpenClick += OnSignBoxClick;
				signRewardItemUIController2.EventOnSignTodayItemClick += OnSignItemClick;
			}
			m_allSignList.Add(signRewardItemUIController2);
		}
	}

	public void UpdateView()
	{
		InitSignRewardItem();
		SetSignDays();
	}

	public void SetSignDays()
	{
		m_titleText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SignTip1), m_playerContext.GetCurrServerTime().Month.ToString());
	}

	public void InitSignRewardItem()
	{
		List<ItemInfo> signRewardMonthList = SignUtils.GetSignRewardMonthList(m_playerContext.GetCurrServerTime().Month);
		int count = signRewardMonthList.Count;
		for (int i = 0; i < 20; i++)
		{
			SignRewardItemUIController signRewardItemUIController = m_itemPool.GetList().get_Item(i);
			if (i < count)
			{
				signRewardItemUIController.SetRewardInfo(signRewardMonthList.get_Item(i), i + 1);
			}
			else
			{
				signRewardItemUIController.SetNoInfo(i + 1);
			}
		}
		m_lastSingRewardCtrl.SetRewardInfo(signRewardMonthList.get_Item(20), 21);
		for (int j = 21; j < 31; j++)
		{
			SignRewardItemUIController signRewardItemUIController2 = m_itemPool.GetList().get_Item(j - 1);
			if (j < count)
			{
				signRewardItemUIController2.SetRewardInfo(signRewardMonthList.get_Item(j), j + 1);
			}
			else
			{
				signRewardItemUIController2.SetNoInfo(j + 1);
			}
		}
	}

	public void AutoSign()
	{
		if (m_playerContext.GamePlayer._0024utD())
		{
			StartCoroutine(Co_AutoSign());
		}
	}

	private IEnumerator Co_AutoSign()
	{
		yield return new WaitForSeconds(0.2f);
		EnableCloseButton(p1: false);
		m_allSignList.get_Item(Math.Min(m_allSignList.Count - 1, m_playerContext.GamePlayer._0024TtD())).TodayAutoSign();
	}

	public void PlaySignAnimation(Action p1)
	{
		m_allSignList.get_Item(m_playerContext.GamePlayer._0024TtD() - 1).PlaySignAnimation(p1);
	}

	private void OnCloseButtonClick()
	{
		m_signUIStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (EventOnSignCloseButtonClick != null)
			{
				EventOnSignCloseButtonClick();
			}
		});
	}

	private void OnSignItemClick()
	{
		if (EventOnSignTodayListClick != null)
		{
			EventOnSignTodayListClick();
		}
	}

	private void OnSignBoxClick(ItemType p1, int p2, int p3)
	{
		if (EventOnSignTodayBoxListClick != null)
		{
			EventOnSignTodayBoxListClick(p1, p2, p3);
		}
	}
}
