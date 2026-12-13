using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelActivityJumpUIController : OPATPanelBaseUIController
{
	public Transform m_dynamicObj;

	public ButtonEx m_goBtn;

	public ButtonEx m_heroBtn;

	public Text m_timeText;

	public Text m_timeTextReward;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 == null)
		{
			return;
		}
		if (null != m_timeText)
		{
			m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
		}
		if (null != m_timeTextReward)
		{
			m_timeTextReward.text = OperateActivityUIUtil.GetRewardTimeStr(_1);
		}
		if (null != m_heroBtn)
		{
			Transform transform = m_heroBtn.transform.Find("Image");
			if (null != transform)
			{
				SetItemImage(transform, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
				return;
			}
			Transform transform2 = m_heroBtn.transform.Find("ItemDummy");
			SetItem(transform2, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		Transform transform = base.transform.Find("GotoButton");
		if (null != transform)
		{
			m_goBtn = transform.GetComponent<ButtonEx>();
			m_goBtn.onClick.AddListener(OnGoBtnClick);
		}
		Transform transform2 = base.transform.Find("HeroButton");
		if (null != transform2)
		{
			m_heroBtn = transform2.GetComponent<ButtonEx>();
			m_heroBtn.onClick.AddListener(OnItemBtnClick);
		}
		m_dynamicObj = base.transform.Find("InfoGroup");
		if (null != m_dynamicObj)
		{
			Transform transform3 = m_dynamicObj.Find("HeroButton");
			if (null == transform3)
			{
				transform3 = m_dynamicObj.Find("RewardItemButton");
			}
			if (null != transform3)
			{
				m_heroBtn = transform3.GetComponent<ButtonEx>();
				m_heroBtn.onClick.AddListener(OnItemBtnClick);
			}
		}
		Transform transform4 = base.transform.Find("TextGroup/TimeText");
		if (null == transform4)
		{
			transform4 = base.transform.Find("TimeText");
		}
		if (null != transform4)
		{
			m_timeText = transform4.GetComponent<Text>();
		}
		Transform transform5 = base.transform.Find("TextGroup/TimeTextReward");
		if (null == transform5)
		{
			transform5 = base.transform.Find("TimeTextReward");
		}
		if (null != transform5)
		{
			m_timeTextReward = transform5.GetComponent<Text>();
		}
	}

	protected void OnGoBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	protected void OnItemBtnClick()
	{
		int  = 0;
		ItemType _2 = ItemType.ItemType_Item;
		if (GetItemId(ref , ref _2))
		{
			CommonUITask.Instance.ShowItemDescView(_2, , m_heroBtn.gameObject);
		}
	}

	private void SetItemImage(Transform _1, Transform _1)
	{
		int _2 = 0;
		ItemType _3 = ItemType.ItemType_Item;
		if (GetItemId(ref _2, ref _3))
		{
			if (null != _1 && _1.GetComponent<Image>() != null)
			{
				_1.GetComponent<Image>().sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(_2, _3));
			}
			if (null != _1 && _1.GetComponent<Text>() != null)
			{
				_1.GetComponent<Text>().text = UIUtility.GetItemName(_2, _3);
			}
		}
	}

	private void SetItem(Transform _1, Transform _1)
	{
		int _2 = 0;
		ItemType _3 = ItemType.ItemType_Item;
		if (!GetItemId(ref _2, ref _3))
		{
			return;
		}
		if (null != _1 && _1.childCount < 1)
		{
			BagItem bagItem = new BagItem(_3, _2, 1);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(_1, worldPositionStays: false);
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			commonItemIconUIController.SetActiveSafely(_1: true);
			commonItemIconUIController.SetItemInfo(bagItem, _1: false, CharacterDetailDataType.Normal);
			commonItemIconUIController.RegisterDefaultItemClick();
			if (m_heroBtn != null)
			{
				m_heroBtn.interactable = false;
			}
		}
		if (null != _1 && _1.GetComponent<Text>() != null)
		{
			_1.GetComponent<Text>().text = UIUtility.GetItemName(_2, _3);
		}
	}

	private bool GetItemId(ref int _1, ref ItemType _1)
	{
		if (ActivityInfo == null || ActivityInfo._0024QIe() == null || ActivityInfo._0024QIe().OperationalActivityParms.Count < 1)
		{
			return false;
		}
		if (ActivityInfo._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_WindowJump)
		{
			_1 = ItemType.ItemType_Character;
			if (Enum.IsDefined(typeof(ItemType), ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P3))
			{
				_1 = (ItemType)ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P3;
			}
			_1 = ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2;
		}
		else
		{
			_1 = ItemType.ItemType_Character;
			if (Enum.IsDefined(typeof(ItemType), ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2))
			{
				_1 = (ItemType)ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2;
			}
			_1 = ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P1;
		}
		return true;
	}
}
