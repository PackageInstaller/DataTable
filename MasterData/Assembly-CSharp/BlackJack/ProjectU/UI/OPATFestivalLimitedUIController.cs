using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATFestivalLimitedUIController : OPATPanelBaseUIController
{
	public List<GameObject> m_dummyObjGroup3 = new List<GameObject>();

	public List<GameObject> m_dummyObjGroup4 = new List<GameObject>();

	public List<GameObject> m_dummyObjGroup5 = new List<GameObject>();

	public readonly List<E_Discount_Pos> m_discountPositions = new List<E_Discount_Pos>
	{
		E_Discount_Pos.Left,
		E_Discount_Pos.Right,
		E_Discount_Pos.Right,
		E_Discount_Pos.Left,
		E_Discount_Pos.Right
	};

	public readonly List<E_Discount_Color> m_discountBoardColors = new List<E_Discount_Color>
	{
		E_Discount_Color.Red,
		E_Discount_Color.Red,
		E_Discount_Color.Red,
		E_Discount_Color.White,
		E_Discount_Color.White
	};

	private GiftWareItemData m_curGiftData;

	private List<CommonUIStateController> m_fireWorkList = new List<CommonUIStateController>();

	private Text m_dateDurationText;

	private CommonUIStateController m_fireWork1;

	private CommonUIStateController m_fireWork2;

	private CommonUIStateController m_fireWork3;

	private CommonUIStateController m_fireWork4;

	private CommonUIStateController m_fireWork5;

	private GameObject m_giftPackageTemplate;

	protected override void OnInit()
	{
		base.OnInit();
		m_dateDurationText = transform.Find("Detail/TitleText/TimeText/TextNum").GetComponent<Text>();
		GameObject item = transform.Find("Detail/ItemDummyGroup3/ItemDummy1").gameObject;
		GameObject item2 = transform.Find("Detail/ItemDummyGroup3/ItemDummy2").gameObject;
		GameObject item3 = transform.Find("Detail/ItemDummyGroup3/ItemDummy3").gameObject;
		m_dummyObjGroup3.Add(item);
		m_dummyObjGroup3.Add(item2);
		m_dummyObjGroup3.Add(item3);
		GameObject item4 = transform.Find("Detail/ItemDummyGroup4/ItemDummy1").gameObject;
		GameObject item5 = transform.Find("Detail/ItemDummyGroup4/ItemDummy2").gameObject;
		GameObject item6 = transform.Find("Detail/ItemDummyGroup4/ItemDummy3").gameObject;
		GameObject item7 = transform.Find("Detail/ItemDummyGroup4/ItemDummy4").gameObject;
		m_dummyObjGroup4.Add(item4);
		m_dummyObjGroup4.Add(item5);
		m_dummyObjGroup4.Add(item6);
		m_dummyObjGroup4.Add(item7);
		GameObject item8 = transform.Find("Detail/ItemDummyGroup5/ItemDummy1").gameObject;
		GameObject item9 = transform.Find("Detail/ItemDummyGroup5/ItemDummy2").gameObject;
		GameObject item10 = transform.Find("Detail/ItemDummyGroup5/ItemDummy3").gameObject;
		GameObject item11 = transform.Find("Detail/ItemDummyGroup5/ItemDummy4").gameObject;
		GameObject item12 = transform.Find("Detail/ItemDummyGroup5/ItemDummy5").gameObject;
		m_dummyObjGroup5.Add(item8);
		m_dummyObjGroup5.Add(item9);
		m_dummyObjGroup5.Add(item10);
		m_dummyObjGroup5.Add(item11);
		m_dummyObjGroup5.Add(item12);
		m_fireWork1 = transform.Find("Detail/Fireworks/Itembanner1").GetComponent<CommonUIStateController>();
		m_fireWork2 = transform.Find("Detail/Fireworks/Itembanner2").GetComponent<CommonUIStateController>();
		m_fireWork3 = transform.Find("Detail/Fireworks/Itembanner3").GetComponent<CommonUIStateController>();
		m_fireWork4 = transform.Find("Detail/Fireworks/Itembanner4").GetComponent<CommonUIStateController>();
		m_fireWork5 = transform.Find("Detail/Fireworks/Itembanner5").GetComponent<CommonUIStateController>();
		m_giftPackageTemplate = transform.Find("Detail/Item").gameObject;
		GameObjectUtility.AddControllerToGameObject<FestivalGiftBoxUIController>(m_giftPackageTemplate);
		m_giftPackageTemplate.SetActiveSafely(_1: false);
		m_fireWorkList.Add(m_fireWork1);
		m_fireWorkList.Add(m_fireWork2);
		m_fireWorkList.Add(m_fireWork3);
		m_fireWorkList.Add(m_fireWork4);
		m_fireWorkList.Add(m_fireWork5);
	}

	public override void OpenInfo(ILBOperationalActivityBase _1)
	{
		base.OpenInfo(_1);
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf += OnPlayerBoughtGift;
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf -= OnPlayerBoughtGift;
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024QIe();
		m_dateDurationText.text = OperateActivityUIUtil.GetActivityTimeDurationWithoutPrefix(_1);
		StartCoroutine(FireWorkCoroutine());
		int count = configDataOperationalActivityInfo.OperationalActivityParms.Count;
		List<GameObject> list;
		switch (count)
		{
		case 3:
			list = m_dummyObjGroup3;
			break;
		case 4:
			list = m_dummyObjGroup4;
			break;
		case 5:
			list = m_dummyObjGroup5;
			break;
		default:
			Debug.LogErrorFormat("OPATFestivalLimitedUIController :: UpdateInfo: operationalActivityParams count is {0}", count);
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(i).P1;
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p);
			DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
			if (!(configDataGiftStoreItemInfo.ShowStartDateTime > dateTime) && !(configDataGiftStoreItemInfo.ShowEndDateTime <= dateTime) && configDataGiftStoreItemInfo.PlayerBuyMinLevel <= GameStaticVar.gamePlayer._0024uiD() && i < list.Count)
			{
				FestivalGiftBoxUIController festivalGiftBoxUIController = LoadTemplateOntoParent(list.get_Item(i), out var _2);
				ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo2 = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(i).P1);
				festivalGiftBoxUIController.UpdateView(configDataGiftStoreItemInfo2, m_discountPositions.get_Item(i), m_discountBoardColors.get_Item(i), GameStaticVar.gamePlayer._0024vYD(ActivityInstanceId));
				if (_2)
				{
					festivalGiftBoxUIController.EventOnBoxClicked += OnBoxClicked;
				}
			}
		}
		for (int j = configDataOperationalActivityInfo.OperationalActivityParms.Count; j < list.Count; j++)
		{
			list.get_Item(j).SetActiveSafely(_1: false);
		}
	}

	private void OnBoxClicked(int _1)
	{
		GiftWareItemData giftWareItemData = new GiftWareItemData
		{
			ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1),
			StoreItem = GameStaticVar.gamePlayer._0024lzD(_1)
		};
		if (giftWareItemData.CanBuy)
		{
			m_curGiftData = giftWareItemData;
			if (m_curGiftData.ItemCfg.GiftType == GiftType.GiftType_Collection)
			{
				StoreCusGiftBuyUITask.StartTask(giftWareItemData, null, OnBuyCollectionCallBack);
			}
			else
			{
				StoreItemBuyUITask.StartTask(giftWareItemData, null, OnBuyCallBack);
			}
		}
	}

	private bool OnBuyCallBack(int _1)
	{
		bool result = GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, _1);
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024vYD(ActivityInstanceId);
			ActivityParam arg = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Find((ActivityParam activityParam) => activityParam.P1 == m_curGiftData.ItemCfg.ID);
			m_onPanelItemClickCb(iLBOperationalActivityBase, arg);
		}
		return result;
	}

	private bool OnBuyCollectionCallBack(int[] _1, bool _1, string _1)
	{
		bool result = false;
		if (!_1)
		{
			return result;
		}
		int[] array = (from result2 in _1
			where result2 >= 0
			select (result2)).ToArray();
		GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
		int[] array2 = array;
		foreach (int item in array2)
		{
			giftStoreCollectionItemCustomParams.SelectIndexes.Add(item);
		}
		giftStoreCollectionItemCustomParams.chargeId = _1;
		string text = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
		result = GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, 1, text);
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024vYD(ActivityInstanceId);
			ActivityParam arg = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Find((ActivityParam activityParam) => activityParam.P1 == m_curGiftData.ItemCfg.ID);
			m_onPanelItemClickCb(iLBOperationalActivityBase, arg);
		}
		return result;
	}

	private void OnPlayerBoughtGift(string _1)
	{
		GameDoPay.CheckOrderReward();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024vYD(ActivityInstanceId);
		UpdateInfo(iLBOperationalActivityBase);
	}

	private FestivalGiftBoxUIController LoadTemplateOntoParent(GameObject _1, out bool _1)
	{
		_1 = false;
		if (_1.transform.childCount != 0)
		{
			return _1.GetComponentInChildren<FestivalGiftBoxUIController>();
		}
		_1 = true;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_giftPackageTemplate);
		gameObject.SetParent(_1);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		FestivalGiftBoxUIController component = gameObject.GetComponent<FestivalGiftBoxUIController>();
		component.Initlize(typeof(FestivalGiftBoxUIController).Name, _1: true);
		return component;
	}

	private IEnumerator FireWorkCoroutine()
	{
		foreach (CommonUIStateController fireWork in m_fireWorkList)
		{
			fireWork.SetToUIStateExtra("FireWork");
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2f));
		}
		yield return null;
	}
}
