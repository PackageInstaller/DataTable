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

	public void InitCurrencyInfo(params ShowCurrencyType[] p1)
	{
		foreach (ShowCurrencyType showCurrencyType in p1)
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

	private void UpdateCurrencyIconByShowType(ShowCurrencyType p1, CurrencyShowInfo p2)
	{
		if (p2 != null && !(p2.m_iconImage == null) && p1 == ShowCurrencyType.LotterySpecialItem && LotterySpecialItemId > 0)
		{
			UIUtility.SetItemIcon(p2.m_iconImage, LotterySpecialItemId, ItemType.ItemType_Item);
		}
	}

	private void OpenGetPathUITask(int p1)
	{
		ItemGetApproachUITask.StartFromCurrency(ConfigDataLoader.Instance.GetConfigDataItemInfo(p1).ItemType, p1, (m_belongTask != null) ? m_belongTask.CurrentIntent : null);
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

	private CurrencyShowInfo CreateCurrencyByType(ShowCurrencyType p1)
	{
		CurrencyShowInfo currencyShowInfo = new CurrencyShowInfo();
		switch (p1)
		{
		case ShowCurrencyType.Gold:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Gold/Text", p3: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Gold/AddButton", p3: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Gold/CoinIcon", p3: false);
			currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Gold).ToString();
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
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Energy/Text", p3: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Energy/AddButton", p3: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Energy/CoinIcon", p3: false);
			ButtonEx buttonEx = UIUtility.FindChildComponent<ButtonEx>(gameObject, "Energy/ClickAreaButton", p3: false);
			if (null != buttonEx)
			{
				buttonEx.OnClick.AddListener(OnEnergyTipButtonClick);
			}
			if ((bool)currencyShowInfo.m_valueText)
			{
				int num = m_playerContext.GamePlayer._0024AJD();
				int num2 = m_playerContext.GamePlayer._0024cJD();
				currencyShowInfo.m_valueText.text = num + "/" + num2;
			}
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddEnergyButtonClick);
			}
			break;
		}
		case ShowCurrencyType.Lottery:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Ticket/Text", p3: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "Ticket/AddButton", p3: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "Ticket/CoinIcon", p3: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024Sud(400000001, ItemType.ItemType_Item).ToString();
			}
			if (currencyShowInfo.m_addButton != null)
			{
				currencyShowInfo.m_addButton.onClick.AddListener(OnAddTicketButtonClick);
			}
			break;
		case ShowCurrencyType.LotterySpecialItem:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "SpecialTicket/Text", p3: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "SpecialTicket/AddButton", p3: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "SpecialTicket/CoinIcon", p3: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = m_playerContext.GamePlayer._0024Sud(LotterySpecialItemId, ItemType.ItemType_Item).ToString();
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
			InitCurrencyInfo(currencyShowInfo, p1, CurrencyType.CurrencyType_SkinTicket, "SkinTicket");
			break;
		case ShowCurrencyType.PVPSkinTicket:
			InitCurrencyInfo(currencyShowInfo, p1, CurrencyType.CurrencyType_PVPSkinTicket, "PVPSkinTicket");
			break;
		case ShowCurrencyType.QiNianSkinTicket:
			InitCurrencyInfo(currencyShowInfo, p1, CurrencyType.CurrencyType_QiNianSkinTicket, "QiNianSkinTicket");
			break;
		case ShowCurrencyType.Home:
			InitCurrencyInfo(currencyShowInfo, p1, CurrencyType.CurrencyType_HomeCoin, "Home", p5: true);
			break;
		case ShowCurrencyType.Travel:
			InitCurrencyInfo(currencyShowInfo, p1, CurrencyType.CurrencyType_JourneyCoin, "Travel");
			break;
		case ShowCurrencyType.CatDice:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "CatDice/Text", p3: false);
			currencyShowInfo.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, "CatDice/AddButton", p3: false);
			currencyShowInfo.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, "CatDice/CoinIcon", p3: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = GetCurrencyVaueByShowType(ShowCurrencyType.CatDice);
			}
			if ((bool)currencyShowInfo.m_iconImage)
			{
				currencyShowInfo.m_iconImage.sprite = AssetUtility.GetSprite(BagItemHelper._0024SmB(ItemType.ItemType_Item, RotaryTableUtils.ExchangeTicketId));
			}
			break;
		case ShowCurrencyType.RankProtect:
			currencyShowInfo.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, "Protect/Text", p3: false);
			if ((bool)currencyShowInfo.m_valueText)
			{
				currencyShowInfo.m_valueText.text = GameStaticVar.gamePlayer._0024aYD().ToString();
			}
			break;
		case ShowCurrencyType.OldWorldCoin2:
			InitCurrencyInfo(currencyShowInfo, ShowCurrencyType.OldWorldCoin2, CurrencyType.CurrencyType_OldWorldCoin2, "OldWorldCoin2");
			break;
		}
		return currencyShowInfo;
	}

	private void InitCurrencyInfo(CurrencyShowInfo p1, ShowCurrencyType p2, CurrencyType p3, string p4, bool p5 = false)
	{
		p1.m_valueText = UIUtility.FindChildComponent<Text>(gameObject, p4 + "/Text", p3: false);
		p1.m_addButton = UIUtility.FindChildComponent<Button>(gameObject, p4 + "/AddButton", p3: false);
		p1.m_iconImage = UIUtility.FindChildComponent<Image>(gameObject, p4 + "/CoinIcon", p3: false);
		if ((bool)p1.m_valueText)
		{
			p1.m_valueText.text = m_playerContext.GamePlayer._0024ckD(p3).ToString();
		}
		if ((bool)p1.m_iconImage)
		{
			UIUtility.SetItemIcon(p1.m_iconImage, (int)p3, ItemType.ItemType_Currency);
		}
		if ((p1.m_addButton != null) & p5)
		{
			p1.m_addButton.onClick.AddListener(() =>
			{
				OpenGetPathUITask((int)p3);
			});
		}
	}

	private void Awake()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024lpd(PlayerContext_OnCurrencyChange);
			m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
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
			m_playerContext.GamePlayer._0024Lpd(PlayerContext_OnCurrencyChange);
			m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd -= UpdatePlayerResource;
		}
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType p1, long p2)
	{
		UpdatePlayerResource();
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		UpdatePlayerResource();
	}

	private string GetCurrencyVaueByShowType(ShowCurrencyType p1)
	{
		string result = string.Empty;
		switch (p1)
		{
		case ShowCurrencyType.Gold:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Gold).ToString();
			break;
		case ShowCurrencyType.Crystal:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal).ToString();
			break;
		case ShowCurrencyType.Energy:
		{
			int num = m_playerContext.GamePlayer._0024AJD();
			int num2 = m_playerContext.GamePlayer._0024cJD();
			result = num + "/" + num2;
			break;
		}
		case ShowCurrencyType.Lottery:
			result = m_playerContext.GamePlayer._0024Sud(400000001, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.LotterySpecialItem:
			result = m_playerContext.GamePlayer._0024Sud(LotterySpecialItemId, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.HeavenDust:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_HeavenDust).ToString();
			break;
		case ShowCurrencyType.Honor:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Honor).ToString();
			break;
		case ShowCurrencyType.Reputation:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Reputation).ToString();
			break;
		case ShowCurrencyType.StrangeMazeCoin:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_StrangeMazeCoin).ToString();
			break;
		case ShowCurrencyType.Essence:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Essence).ToString();
			break;
		case ShowCurrencyType.SkinTicket:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_SkinTicket).ToString();
			break;
		case ShowCurrencyType.PVPSkinTicket:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_PVPSkinTicket).ToString();
			break;
		case ShowCurrencyType.QiNianSkinTicket:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_QiNianSkinTicket).ToString();
			break;
		case ShowCurrencyType.CatDice:
			result = m_playerContext.GamePlayer._0024Sud(RotaryTableUtils.ExchangeTicketId, ItemType.ItemType_Item).ToString();
			break;
		case ShowCurrencyType.Home:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_HomeCoin).ToString();
			break;
		case ShowCurrencyType.Travel:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_JourneyCoin).ToString();
			break;
		case ShowCurrencyType.RankProtect:
			result = GameStaticVar.gamePlayer._0024aYD().ToString();
			break;
		case ShowCurrencyType.OldWorldCoin2:
			result = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_OldWorldCoin2).ToString();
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
