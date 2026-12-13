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

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			bool flag = OperateActivityUIUtil.GetMissionStatus(_1, _1._0024ECe().OperationalActivityParms.get_Item(0)) == OperationalActivityMissionStatus.GetReward;
			m_goBtn.SetActiveSafely(!flag);
			m_gotObj.SetActiveSafely(flag);
			m_text.text = projectUPlayerContext.GamePlayer._0024VdD() + "/" + _1._0024ECe().OperationalActivityParms.get_Item(0).P1;
			if (null != m_heroBtn)
			{
				Transform transform = m_heroBtn.transform.Find("ItemDummy");
				SetItem(transform, (null != m_dynamicObj) ? m_dynamicObj.Find("ItemNameText") : null);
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
			if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, ActivityInfo._0024ECe().OperationalActivityParms.get_Item(0)) == OperationalActivityMissionStatus.UnCompleted)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OperationalActivityNotReachLevelHint);
			}
			else
			{
				m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024ECe().OperationalActivityParms.get_Item(0));
			}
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
		if (ActivityInfo == null || ActivityInfo._0024ECe() == null)
		{
			return false;
		}
		if (m_bgItems == null)
		{
			m_bgItems = new List<BagItem>();
		}
		m_bgItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(ActivityInfo._0024ECe().Reward.get_Item(0), m_bgItems);
		if (m_bgItems.Count > 0)
		{
			_1 = m_bgItems.get_Item(0).m_itemId;
			_1 = m_bgItems.get_Item(0).m_type;
			return true;
		}
		return false;
	}
}
