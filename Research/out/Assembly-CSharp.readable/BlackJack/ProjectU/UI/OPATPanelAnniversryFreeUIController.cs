using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelAnniversryFreeUIController : OPATPanelBaseUIController
{
	public Transform m_dynamicObj;

	public ButtonEx m_goBtn;

	public ButtonEx m_heroBtn;

	public Text m_text;

	public Transform m_gotObj;

	private List<BagItem> m_bgItems;

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			bool flag = OperateActivityUIUtil.GetMissionStatus(p1, p1._0024Fke().OperationalActivityParms.get_Item(0)) == OperationalActivityMissionStatus.GetReward;
			m_goBtn.SetActiveSafely(!flag);
			m_gotObj.SetActiveSafely(flag);
			m_text.text = projectUPlayerContext.GamePlayer._0024wjD() + "/" + p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
			if (null != m_heroBtn)
			{
				Transform p2 = m_heroBtn.transform.Find("ItemDummy");
				SetItem(p2, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
			}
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
		m_dynamicObj = base.transform.Find("InfoGroup");
		if (null != m_dynamicObj)
		{
			Transform transform2 = m_dynamicObj.Find("RewardItemButton");
			if (null != transform2)
			{
				m_heroBtn = transform2.GetComponent<ButtonEx>();
				m_heroBtn.onClick.AddListener(OnItemBtnClick);
			}
		}
		m_text = base.transform.Find("TextGroup/TimeText").GetComponent<Text>();
		m_gotObj = base.transform.Find("InfoGroup/RewardItemButton/GotImage");
	}

	protected void OnGoBtnClick()
	{
		if (m_onPanelItemClickCb != null && ActivityInfo != null)
		{
			if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0)) == OperationalActivityMissionStatus.UnCompleted)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OperationalActivityNotReachLevelHint);
			}
			else
			{
				m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0));
			}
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
		if (ActivityInfo == null || ActivityInfo._0024Fke() == null)
		{
			return false;
		}
		if (m_bgItems == null)
		{
			m_bgItems = new List<BagItem>();
		}
		m_bgItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(ActivityInfo._0024Fke().Reward.get_Item(0), m_bgItems);
		if (m_bgItems.Count > 0)
		{
			p1 = m_bgItems.get_Item(0).m_itemId;
			p2 = m_bgItems.get_Item(0).m_type;
			return true;
		}
		return false;
	}
}
