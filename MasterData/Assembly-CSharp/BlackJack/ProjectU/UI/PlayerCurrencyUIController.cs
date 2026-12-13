using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerCurrencyUIController : UIControllerBase
{
	public class CurrencyShowInfo
	{
		public Text m_valueText;

		public Button m_addButton;

		public Image m_iconImage;
	}

	public UITaskBase m_belongTask;

	private Dictionary<ShowCurrencyType, CurrencyShowInfo> m_currencyDic = new Dictionary<ShowCurrencyType, CurrencyShowInfo>();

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

	public int LotterySpecialItemId { get; set; }

	public event Action EventOnAddGold;

	public event Action EventOnAddCrystal;

	public event Action EventOnEnergyTip;

	protected override void OnBindFiledsCompleted()
	{
		AddCurrecyClickComponents();
	}

	public void InitCurrencyInfo(params ShowCurrencyType[] _1)
	{
		foreach (ShowCurrencyType showCurrencyType in _1)
		{
			if (!m_currencyDic.ContainsKey(showCurrencyType))
			{
				CurrencyShowInfo value = CreateCurrencyByType(showCurrencyType);
				m_currencyDic.Add(showCurrencyType, value);
			}
		}
	}

	public void InitDefaultCurrencyInfo()
	{
		InitCurrencyInfo(ShowCurrencyType.Gold, ShowCurrencyType.Crystal, ShowCurrencyType.Energy);
	}

	public void UpdatePlayerResource()
	{
		foreach (KeyValuePair<ShowCurrencyType, CurrencyShowInfo> item in m_currencyDic)
		{
			CurrencyShowInfo value = item.Value;
			string currencyVaueByShowType = GetCurrencyVaueByShowType(item.Key);
			if (value.m_valueText != null)
			{
				value.m_valueText.text = currencyVaueByShowType;
			}
			UpdateCurrencyIconByShowType(item.Key, value);
		}
	}

	private void UpdateCurrencyIconByShowType(ShowCurrencyType _1, CurrencyShowInfo _1)
	{
		if (_1 != null && !(_1.m_iconImage == null) && _1 == ShowCurrencyType.LotterySpecialItem && LotterySpecialItemId > 0)
		{
			UIUtility.SetItemIcon(_1.m_iconImage, LotterySpecialItemId, ItemType.ItemType_Item);
		}
	}

	private void OpenGetPathUITask(int _1)
	{
		ItemGetApproachUITask.StartFromCurrency(ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).ItemType, _1, (m_belongTask != null) ? m_belongTask.CurrentIntent : null);
	}

	private void AddCurrecyClickComponents()
	{
		string[] array = new string[17]
		{
			"Gold", "Crystal", "Ticket", "SpecialTicket", "HeavenDust", "Honor", "Reputation", "StrangeMaze", "Essence", "SkinTicket",
			"PVPSkinTicket", "QiNianSkinTicket", "CatDice", "Home", "Travel", "Protect", "OldWorldCoin2"
		};
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		int[] currecyIds = new int[17]
		{
			1,
			2,
			400000001,
			400000008,
			7,
			4,
			6,
			11,
			9,
			10,
			27,
			28,
			RotaryTableUtils.ExchangeTicketId,
			18,
			19,
			configDataConfigableConstInt,
			34
		};
		for (int i = 0; i < array.Length; i++)
		{
			int j = i;
			Transform transform = base.transform.Find(array[i]);
			if (!(null != transform))
			{
				continue;
			}
			Button button = transform.GetComponent<Button>();
			if (button == null)
			{
				transform.gameObject.AddComponent<CanvasRenderer>();
				transform.gameObject.AddComponent<EmptyImage>();
				button = transform.gameObject.AddComponent<Button>();
			}
			button.onClick.AddListener(() =>
			{
				if (currecyIds[j] == 400000008)
				{
					OpenGetPathUITask(LotterySpecialItemId);
				}
				else
				{
					OpenGetPathUITask(currecyIds[j]);
				}
			});
		}
	}

	private CurrencyShowInfo CreateCurrencyByType(ShowCurrencyType _1)
	{
		CurrencyShowInfo currencyShowInfo = new CurrencyShowInfo();
		switch (_1)
		{
		case ShowCurrencyType.Gold:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Gold/Text", _1: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Gold/AddButton", _1: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Gold/CoinIcon", _1: false);
			currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Gold).ToString();
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddGoldButtonClick);
			}
			break;
		case ShowCurrencyType.Crystal:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.Crystal, CurrencyType.CurrencyType_Crystal, "Crystal");
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddCrystalButtonClick);
			}
			break;
		case ShowCurrencyType.Energy:
		{
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Energy/Text", _1: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Energy/AddButton", _1: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Energy/CoinIcon", _1: false);
			ButtonEx buttonEx = UIUtility.FindChildComponent<ButtonEx>(gameObject, "Energy/ClickAreaButton", _1: false);
			if (null != buttonEx)
			{
				buttonEx.OnClick.AddListener(OnEnergyTipButtonClick);
			}
			if ((bool)currencyShowInfo.m_valueText)
			{
				int num = m_playerContext.GamePlayer._0024aDD();
				int num2 = m_playerContext.GamePlayer._0024BDD();
				currencyShowInfo.m_valueText.text = num + "/" + num2;
			}
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddEnergyButtonClick);
			}
			break;
		}
		case ShowCurrencyType.Lottery:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Ticket/Text", _1: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Ticket/AddButton", _1: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Ticket/CoinIcon", _1: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024MOd(400000001, ItemType.ItemType_Item).ToString();
			}
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddTicketButtonClick);
			}
			break;
		case ShowCurrencyType.LotterySpecialItem:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "SpecialTicket/Text", _1: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "SpecialTicket/AddButton", _1: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "SpecialTicket/CoinIcon", _1: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024MOd(LotterySpecialItemId, ItemType.ItemType_Item).ToString();
			}
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddTicketButtonClick);
			}
			break;
		case ShowCurrencyType.HeavenDust:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.HeavenDust, CurrencyType.CurrencyType_HeavenDust, "HeavenDust");
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnHeavenDustButtonClick);
			}
			break;
		case ShowCurrencyType.Honor:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.Honor, CurrencyType.CurrencyType_Honor, "Honor");
			break;
		case ShowCurrencyType.Reputation:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.Reputation, CurrencyType.CurrencyType_Reputation, "Reputation");
			break;
		case ShowCurrencyType.StrangeMazeCoin:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.StrangeMazeCoin, CurrencyType.CurrencyType_StrangeMazeCoin, "StrangeMaze");
			break;
		case ShowCurrencyType.Essence:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.Essence, CurrencyType.CurrencyType_Essence, "Essence");
			break;
		case ShowCurrencyType.SkinTicket:
			InitCurrencyInfo(currencyShowInfo, _1, CurrencyType.CurrencyType_SkinTicket, "SkinTicket");
			break;
		case ShowCurrencyType.PVPSkinTicket:
			InitCurrencyInfo(currencyShowInfo, _1, CurrencyType.CurrencyType_PVPSkinTicket, "PVPSkinTicket");
			break;
		case ShowCurrencyType.QiNianSkinTicket:
			InitCurrencyInfo(currencyShowInfo, _1, CurrencyType.CurrencyType_QiNianSkinTicket, "QiNianSkinTicket");
			break;
		case ShowCurrencyType.Home:
			InitCurrencyInfo(currencyShowInfo, _1, CurrencyType.CurrencyType_HomeCoin, "Home", _1: true);
			break;
		case ShowCurrencyType.Travel:
			InitCurrencyInfo(currencyShowInfo, _1, CurrencyType.CurrencyType_JourneyCoin, "Travel");
			break;
		case ShowCurrencyType.CatDice:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "CatDice/Text", _1: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "CatDice/AddButton", _1: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "CatDice/CoinIcon", _1: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = GetCurrencyVaueByShowType(ShowCurrencyType.CatDice);
			}
			if ((bool)currencyShowInfo.m_iconImage)
			{
				currencyShowInfo.m_iconImage.sprite = AssetUtility.GetSprite(BagItemHelper._0024lKB(ItemType.ItemType_Item, RotaryTableUtils.ExchangeTicketId));
			}
			break;
		case ShowCurrencyType.RankProtect:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Protect/Text", _1: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = GameStaticVar.gamePlayer._0024GsD().ToString();
			}
			break;
		case ShowCurrencyType.OldWorldCoin2:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.OldWorldCoin2, CurrencyType.CurrencyType_OldWorldCoin2, "OldWorldCoin2");
			break;
		}
		return currencyShowInfo;
	}

	private void InitCurrencyInfo(CurrencyShowInfo _1, ShowCurrencyType _1, CurrencyType _1, string _1, bool _1 = false)
	{
		_1.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, _1 + "/Text", _1: false);
		_1.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, _1 + "/AddButton", _1: false);
		_1.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, _1 + "/CoinIcon", _1: false);
		if ((bool)_1.m_valueText)
		{
			_1.m_valueText.text = m_playerContext.GamePlayer._0024BeD(_1).ToString();
		}
		if ((bool)_1.m_iconImage)
		{
			UIUtility.SetItemIcon(_1.m_iconImage, (int)_1, ItemType.ItemType_Currency);
		}
		if ((_1.m_addButton != null) & _1)
		{
			_1.m_addButton.onClick.AddListener(() =>
			{
				OpenGetPathUITask((int)_1);
			});
		}
	}

	private void Awake()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024gJd(PlayerContext_OnCurrencyChange);
			m_playerContext.GamePlayer._0024iJd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd += UpdatePlayerResource;
		}
	}

	protected override void OnDestroy()
	{
		UnRegisterListner();
		base.OnDestroy();
	}

	public override void Clear()
	{
		UnRegisterListner();
		base.Clear();
	}

	protected void UnRegisterListner()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024GJd(PlayerContext_OnCurrencyChange);
			m_playerContext.GamePlayer._0024IJd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd -= UpdatePlayerResource;
		}
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType _1, long _1)
	{
		UpdatePlayerResource();
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		UpdatePlayerResource();
	}

	private string GetCurrencyVaueByShowType(ShowCurrencyType _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case ShowCurrencyType.Gold:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Gold).ToString();
			break;
		case ShowCurrencyType.Crystal:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Crystal).ToString();
			break;
		case ShowCurrencyType.Energy:
		{
			int num = m_playerContext.GamePlayer._0024aDD();
			int num2 = m_playerContext.GamePlayer._0024BDD();
			result = num + "/" + num2;
			break;
		}
		case ShowCurrencyType.Lottery:
			result = m_playerContext.GamePlayer._0024MOd(400000001, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.LotterySpecialItem:
			result = m_playerContext.GamePlayer._0024MOd(LotterySpecialItemId, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.HeavenDust:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_HeavenDust).ToString();
			break;
		case ShowCurrencyType.Honor:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Honor).ToString();
			break;
		case ShowCurrencyType.Reputation:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Reputation).ToString();
			break;
		case ShowCurrencyType.StrangeMazeCoin:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_StrangeMazeCoin).ToString();
			break;
		case ShowCurrencyType.Essence:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Essence).ToString();
			break;
		case ShowCurrencyType.SkinTicket:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_SkinTicket).ToString();
			break;
		case ShowCurrencyType.PVPSkinTicket:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_PVPSkinTicket).ToString();
			break;
		case ShowCurrencyType.QiNianSkinTicket:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_QiNianSkinTicket).ToString();
			break;
		case ShowCurrencyType.CatDice:
			result = m_playerContext.GamePlayer._0024MOd(RotaryTableUtils.ExchangeTicketId, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.Home:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_HomeCoin).ToString();
			break;
		case ShowCurrencyType.Travel:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_JourneyCoin).ToString();
			break;
		case ShowCurrencyType.RankProtect:
			result = GameStaticVar.gamePlayer._0024GsD().ToString();
			break;
		case ShowCurrencyType.OldWorldCoin2:
			result = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_OldWorldCoin2).ToString();
			break;
		}
		return result;
	}

	private void OnAddGoldButtonClick()
	{
		OpenGetPathUITask(1);
		if (EventOnAddGold != null)
		{
			EventOnAddGold();
		}
	}

	private void OnAddCrystalButtonClick()
	{
		OpenGetPathUITask(2);
		if (EventOnAddCrystal != null)
		{
			EventOnAddCrystal();
		}
	}

	private void OnAddEnergyButtonClick()
	{
		BuyEnergyUITask.StartUITask();
	}

	private void OnEnergyTipButtonClick()
	{
		Transform transform = base.transform.Find("Energy");
		Vector3[] array = new Vector3[4];
		transform.GetComponent<RectTransform>().GetWorldCorners(array);
		EnergyDescUITask.StartTask(array);
	}

	private void OnAddTicketButtonClick()
	{
	}

	private void OnHeavenDustButtonClick()
	{
	}

	private void OnHonorButtonClick()
	{
	}
}
