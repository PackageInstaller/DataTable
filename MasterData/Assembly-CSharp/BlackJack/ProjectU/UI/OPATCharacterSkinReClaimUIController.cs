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

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int _2 = 0;
		ItemType _3 = ItemType.ItemType_Item;
		if (GetItemId(ref _2, ref _3))
		{
			bool flag = GameStaticVar.gamePlayer._0024Zae(_1._0024PIe(), out var _);
			m_autoBindCtrl.m_goBtn.SetActiveSafely(flag);
			m_autoBindCtrl.m_goBtnState.SetToUIStateExtra(flag ? "Normal" : "Gray");
			m_autoBindCtrl.m_timeText.SetTextSafely(OperateActivityUIUtil.GetTimeStr(_1));
			if (null != m_autoBindCtrl.m_rewardItemBtn)
			{
				Transform transform = m_autoBindCtrl.m_rewardItemBtn.transform.Find("ItemDummy");
				SetItem(transform, (null != m_autoBindCtrl.m_dynamicObj) ? m_autoBindCtrl.m_dynamicObj.Find("ItemNameText") : null);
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
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0));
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
			if (m_autoBindCtrl.m_rewardItemBtn != null)
			{
				m_autoBindCtrl.m_rewardItemBtn.interactable = false;
			}
		}
		if (null != _1 && _1.GetComponent<Text>() != null)
		{
			_1.GetComponent<Text>().text = UIUtility.GetItemName(_2, _3);
		}
	}

	private bool GetItemId(ref int _1, ref ItemType _1)
	{
		if (ActivityInfo == null || ActivityInfo._0024QIe() == null)
		{
			return false;
		}
		_1 = ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return false;
		}
		_1 = configDataItemInfo.ItemType;
		return true;
	}
}
