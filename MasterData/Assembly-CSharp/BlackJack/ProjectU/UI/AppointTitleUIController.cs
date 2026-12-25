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

public class AppointTitleUIController : UIControllerBase
{
	public PlayerCurrencyUIController m_currencyUICtrl;

	[AutoBind("./CountsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countsGroup;

	[AutoBind("./CountsGroup/High", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_high;

	[AutoBind("./CountsGroup/High/Text (1)", AutoBindAttribute.InitState.Active, true)]
	public Text m_highText;

	[AutoBind("./CountsGroup/High/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_highAreaButton;

	[AutoBind("./CountsGroup/High/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_highAddButton;

	[AutoBind("./CountsGroup/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energy;

	[AutoBind("./FishGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fishGroup;

	[AutoBind("./FishGroup/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fishCountTxt;

	protected ProjectUPlayerContext m_playerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	public void ShowTitle()
	{
		int p = 0;
		AppointUtils.GetAppointTotalCount(out var p2, out p);
		if (m_highText != null)
		{
			m_highText.text = p2 + "/" + p;
		}
		if (m_fishCountTxt != null)
		{
			m_fishCountTxt.text = m_playerContext.GamePlayer._0024dud().ToString();
		}
		m_currencyUICtrl.UpdatePlayerResource();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_countsGroup);
		m_currencyUICtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		if (m_fishGroup != null)
		{
			m_fishGroup.onClick.AddListener(OnFishCb);
		}
		if (m_highAreaButton != null)
		{
			m_highAreaButton.onClick.AddListener(OnAppointRewardCb);
		}
		if (m_highAddButton != null)
		{
			m_highAddButton.onClick.AddListener(OnAppointRewardCb);
		}
	}

	private void OnAppointRewardCb()
	{
		List<AddTicketContext> list = new List<AddTicketContext>();
		List<int> exchangeTicketItemList = ConfigDataLoader.Instance.GetExchangeTicketItemList();
		for (int i = 0; i < exchangeTicketItemList.Count; i++)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(exchangeTicketItemList.get_Item(i));
			if (configDataItemInfo != null)
			{
				if (configDataItemInfo.FunParams.GetValueSafely(0, 0) != 100)
				{
					configDataItemInfo.FunParams.GetValueSafely(0, 0);
					_ = 101;
				}
				int num = exchangeTicketItemList.get_Item(i);
				int valueSafely = configDataItemInfo.FunParams.GetValueSafely(1, 0);
				BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_Item, num);
				AddTicketContext item = new AddTicketContext
				{
					secretsType = (SecretsCopyType)configDataItemInfo.FunParams.GetValueSafely(0, 0),
					changeTicketCount = valueSafely,
					needItemCount = 1,
					leftItemCount = (bagItem?.m_count ?? 0),
					itemId = num
				};
				list.Add(item);
			}
		}
		AppointAddTicketUITask.StartTask(list);
	}

	private void Awake()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
			Singleton<EventManager>.Instance._0024wob(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
			Singleton<EventManager>.Instance._0024wob(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
		}
	}

	protected override void OnDestroy()
	{
		UnRegisterListner();
		base.OnDestroy();
	}

	protected void UnRegisterListner()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		m_currencyUICtrl.UpdatePlayerResource();
	}

	private void PlayerContext_OnFishChange()
	{
		ShowTitle();
	}

	public void OnFishCb()
	{
		AppointBorrowUITask.StartUITask(null);
	}
}
