using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class OPATCharacterSkinReClaimUIController : OPATPanelBaseUIController
{
	private OPATCharacterSkinReClaimUIController_AutoBind m_autoBindCtrl;

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int p2 = 0;
		ItemType p3 = ItemType.ItemType_Item;
		if (GetItemId(ref p2, ref p3))
		{
			bool flag = GameStaticVar.gamePlayer._0024BBe(p1._0024Eke(), out var _);
			m_autoBindCtrl.m_goBtn.SetActiveSafely(flag);
			m_autoBindCtrl.m_goBtnState.SetToUIStateExtra(flag ? "Normal" : "Gray");
			m_autoBindCtrl.m_timeText.SetTextSafely(OperateActivityUIUtil.GetTimeStr(p1));
			if (null != m_autoBindCtrl.m_rewardItemBtn)
			{
				Transform p5 = m_autoBindCtrl.m_rewardItemBtn.transform.Find("ItemDummy");
				SetItem(p5, (null != m_autoBindCtrl.m_dynamicObj) ? m_autoBindCtrl.m_dynamicObj.Find("ItemNameText") : null);
			}
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_autoBindCtrl = gameObject.AddPrefabController<OPATCharacterSkinReClaimUIController_AutoBind>();
		m_autoBindCtrl.m_goBtn.AddClickListener(OnGoBtnClick);
	}

	protected void OnGoBtnClick()
	{
		if (ActivityInfo == null)
		{
			TipWindowUITask.ShowTipWindow(6916, TipWindowUITask.TipType.Normal);
		}
		else if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0));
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
			if (m_autoBindCtrl.m_rewardItemBtn != null)
			{
				m_autoBindCtrl.m_rewardItemBtn.interactable = false;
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
		p1 = ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return false;
		}
		p2 = configDataItemInfo.ItemType;
		return true;
	}
}
