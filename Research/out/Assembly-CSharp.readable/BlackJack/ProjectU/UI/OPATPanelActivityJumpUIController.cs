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

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 == null)
		{
			return;
		}
		if (null != m_timeText)
		{
			m_timeText.text = OperateActivityUIUtil.GetTimeStr(p1);
		}
		if (null != m_timeTextReward)
		{
			m_timeTextReward.text = OperateActivityUIUtil.GetRewardTimeStr(p1);
		}
		if (null != m_heroBtn)
		{
			Transform transform = m_heroBtn.transform.Find("Image");
			if (null != transform)
			{
				SetItemImage(transform, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
				return;
			}
			Transform p2 = m_heroBtn.transform.Find("ItemDummy");
			SetItem(p2, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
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
		int p = 0;
		ItemType p2 = ItemType.ItemType_Item;
		if (GetItemId(ref p, ref p2))
		{
			CommonUITask.Instance.ShowItemDescView(p2, p, m_heroBtn.gameObject);
		}
	}

	private void SetItemImage(Transform p1, Transform p2)
	{
		int p3 = 0;
		ItemType p4 = ItemType.ItemType_Item;
		if (GetItemId(ref p3, ref p4))
		{
			if (null != p1 && p1.GetComponent<Image>() != null)
			{
				p1.GetComponent<Image>().sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(p3, p4));
			}
			if (null != p2 && p2.GetComponent<Text>() != null)
			{
				p2.GetComponent<Text>().text = UIUtility.GetItemName(p3, p4);
			}
		}
	}

	private void SetItem(Transform p1, Transform p2)
	{
		int p3 = 0;
		ItemType p4 = ItemType.ItemType_Item;
		if (!GetItemId(ref p3, ref p4))
		{
			return;
		}
		if (null != p1 && p1.childCount < 1)
		{
			BagItem p5 = new BagItem(p4, p3, 1);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(p1, worldPositionStays: false);
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			commonItemIconUIController.SetActiveSafely(p2: true);
			commonItemIconUIController.SetItemInfo(p5, p2: false);
			commonItemIconUIController.RegisterDefaultItemClick();
			if (m_heroBtn != null)
			{
				m_heroBtn.interactable = false;
			}
		}
		if (null != p2 && p2.GetComponent<Text>() != null)
		{
			p2.GetComponent<Text>().text = UIUtility.GetItemName(p3, p4);
		}
	}

	private bool GetItemId(ref int p1, ref ItemType p2)
	{
		if (ActivityInfo == null || ActivityInfo._0024Fke() == null || ActivityInfo._0024Fke().OperationalActivityParms.Count < 1)
		{
			return false;
		}
		if (ActivityInfo._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_WindowJump)
		{
			p2 = ItemType.ItemType_Character;
			if (Enum.IsDefined(typeof(ItemType), ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P3))
			{
				p2 = (ItemType)ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P3;
			}
			p1 = ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2;
		}
		else
		{
			p2 = ItemType.ItemType_Character;
			if (Enum.IsDefined(typeof(ItemType), ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2))
			{
				p2 = (ItemType)ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2;
			}
			p1 = ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1;
		}
		return true;
	}
}
