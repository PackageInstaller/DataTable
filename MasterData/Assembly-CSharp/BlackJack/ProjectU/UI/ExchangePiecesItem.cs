using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ExchangePiecesItem : UIControllerBase
{
	public ConfigDataCardPoolExchangeNewInfo m_newCfg;

	public ConfigDataCardPoolExchangeInfo m_oldCfg;

	private (List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew) m_exchangeItem;

	public CommonItemIconUIController m_itemRwdCtrl;

	public CommonItemIconUIController[] m_itemConsumeCtrl = new CommonItemIconUIController[2];

	public Action onExchange;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnState;

	[AutoBind("./ExchangValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChangeTimes;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGetDummy;

	[AutoBind("./ExchangIconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemConsumeDummy;

	[AutoBind("./ExchangIconGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemConsumeDummy1;

	[AutoBind("./Notice/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTip;

	protected override void OnBindFiledsCompleted()
	{
		m_btnExchange.onClick.AddListener(OnExchange);
		base.OnBindFiledsCompleted();
	}

	public void Show((List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew) _1)
	{
		StopAllCoroutines();
		m_exchangeItem = _1;
		int num = 0;
		int num2 = 0;
		if (_1.isNew)
		{
			ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(_1.cfgId);
			num2 = configDataCardPoolExchangeNewInfo.ExchangeTimes;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.before.get_Item(0).ItemId);
			int num3 = ((configDataItemInfo.ItemType == ItemType.ItemType_CharacterFragment) ? configDataItemInfo.ID : 0);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.after.get_Item(0).ItemId);
			int num4 = ((configDataItemInfo2.ItemType == ItemType.ItemType_CharacterFragment) ? configDataItemInfo2.ID : 0);
			num = GameStaticVar.gamePlayer._0024kRD(configDataCardPoolExchangeNewInfo.ID, num3, num4);
			m_newCfg = configDataCardPoolExchangeNewInfo;
		}
		else
		{
			ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(_1.cfgId);
			num2 = configDataCardPoolExchangeInfo.ExchangeTimes;
			num = GameStaticVar.gamePlayer._0024JRD(configDataCardPoolExchangeInfo.ID);
			m_oldCfg = configDataCardPoolExchangeInfo;
		}
		m_txtChangeTimes.text = $"{num}/{num2}";
		bool flag = true;
		m_itemConsumeDummy.SetActiveSafely(_1: false);
		m_itemConsumeDummy1.SetActiveSafely(_1: false);
		for (int i = 0; i < _1.before.Count && i < 2; i++)
		{
			if (m_itemConsumeCtrl[i] == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				if (i == 0)
				{
					gameObject.transform.SetParent(m_itemConsumeDummy.transform, worldPositionStays: false);
				}
				else
				{
					gameObject.transform.SetParent(m_itemConsumeDummy1.transform, worldPositionStays: false);
				}
				m_itemConsumeCtrl[i] = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
				m_itemConsumeCtrl[i].Init();
				m_itemConsumeCtrl[i].RegisterDefaultItemClick();
			}
			if (i == 0)
			{
				m_itemConsumeDummy.SetActiveSafely(_1: true);
			}
			else
			{
				m_itemConsumeDummy1.SetActiveSafely(_1: true);
			}
			int num5 = GameStaticVar.gamePlayer._0024MOd(_1.before.get_Item(i).ItemId, _1.before.get_Item(i).ItemType);
			string text = num5.ToString();
			if (num5 < _1.before.get_Item(i).Count)
			{
				flag = false;
				text = UIUtility.AddColorTag(text, Color.red);
			}
			if (m_itemConsumeCtrl[i] != null)
			{
				m_itemConsumeCtrl[i].SetItemInfo(_1.before.get_Item(i));
				m_itemConsumeCtrl[i].SetItemCountStr($"{text}/{_1.before.get_Item(i).Count}");
			}
		}
		for (int j = 0; j < _1.after.Count && j < 1; j++)
		{
			if (m_itemRwdCtrl == null)
			{
				GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject2);
				gameObject2.transform.SetParent(m_itemGetDummy.transform, worldPositionStays: false);
				m_itemRwdCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject2);
				m_itemRwdCtrl.Init();
				m_itemRwdCtrl.RegisterDefaultItemClick();
			}
			m_itemRwdCtrl.SetItemInfo(_1.after.get_Item(j));
		}
		if ((num2 > num) & flag)
		{
			m_btnExchange.interactable = true;
			m_btnState.SetToUIStateExtra("Normal");
		}
		else if (num2 > num)
		{
			m_btnExchange.interactable = false;
			m_btnState.SetToUIStateExtra("Grey");
		}
		else
		{
			m_btnExchange.interactable = false;
			m_btnState.SetToUIStateExtra("Received");
		}
		bool flag2 = true;
		ConfigDataCardPoolExchangeNewInfo newCfg = m_newCfg;
		if (newCfg == null || !newCfg.IsStarFull)
		{
			ConfigDataCardPoolExchangeInfo oldCfg = m_oldCfg;
			if (oldCfg == null || !oldCfg.ExchangeCondList.Any())
			{
				goto IL_04c3;
			}
		}
		ItemInfo fragmentItemInfo = _1.before.Find((ItemInfo itemInfo) => itemInfo.ItemType == ItemType.ItemType_CharacterFragment);
		int iD = ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo().FirstOrDefault((KeyValuePair<int, ConfigDataCharacterBaseInfo> keyValuePair) => keyValuePair.Value.FragmentItem_ID == fragmentItemInfo.ItemId).Value.ID;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(iD);
		if (staticActor != null)
		{
			flag2 = staticActor._0024dGd();
		}
		if (!flag2 && iD > 0)
		{
			string itemName = UIUtility.GetItemName(iD, ItemType.ItemType_Character);
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(iD);
			m_unlockTip.SetTextSafely(string.Format(StringTableId.StringTableId_HeroPieceExchangeStarTip.GetString(), itemName, configDataCharacterStarGrowInfo.FullStarCount));
		}
		goto IL_04c3;
		IL_04c3:
		m_lockState.SetToUIStateExtra(flag2 ? "Normal" : "Lock");
	}

	private void OnExchange()
	{
		if (m_exchangeItem.after.Count <= 0)
		{
			return;
		}
		if (m_exchangeItem.after.get_Item(0).ItemType == ItemType.ItemType_CharacterFragment)
		{
			int num = CharacterUtil.FragmentToCharId(m_exchangeItem.after.get_Item(0).ItemId);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num);
			if (staticActor != null && staticActor._0024dGd())
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShiZhiShaExchangeTip), () =>
				{
					StopAllCoroutines();
					StartCoroutine(ExchangeDelay());
				}, () =>
				{
				});
				return;
			}
		}
		ExchangeReq();
	}

	public IEnumerator ExchangeDelay()
	{
		yield return 0;
		ExchangeReq();
	}

	public void ExchangeReq()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_exchangeItem.before.get_Item(0).ItemId);
		int fromId = ((m_exchangeItem.isNew && configDataItemInfo.ItemType == ItemType.ItemType_CharacterFragment) ? configDataItemInfo.ID : 0);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_exchangeItem.after.get_Item(0).ItemId);
		int toId = ((m_exchangeItem.isNew && configDataItemInfo2.ItemType == ItemType.ItemType_CharacterFragment) ? configDataItemInfo2.ID : 0);
		ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_exchangeItem.after.get_Item(0).ItemId);
		MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DustExchangeWarning), ConfigDataUtils._0024kGb(configDataItemInfo3.ItemNameStrKey), m_exchangeItem.after.get_Item(0).Count), () =>
		{
			SelectCardGetAccRewardNetTask selectCardGetAccRewardNetTask = new SelectCardGetAccRewardNetTask(m_exchangeItem.cfgId, m_exchangeItem.isNew, fromId, toId);
			selectCardGetAccRewardNetTask.onGetRwd = OnGetRwd;
			selectCardGetAccRewardNetTask.Start();
		}, () =>
		{
		});
	}

	private void OnGetRwd(int _1, List<BagItem> _1)
	{
		if (_1 == 0)
		{
			ShowRewardUITask.StartUITask(_1);
			if (onExchange != null)
			{
				onExchange();
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}
}
