using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class FreshActivityRewardItemUIController : UIControllerBase
{
	private NoviceStageStatus m_curState;

	private int m_curStage;

	private int m_curGrp;

	private ItemInfo m_curItemInfo;

	private CommonItemIconUIController mItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemRoot;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCanGet;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public ItemInfo curItemInfo => m_curItemInfo;

	public void Show(ConfigDataNoviceMissionRewardInfo p1, NoviceStageStatus p2, int p3, int p4)
	{
		m_curState = p2;
		m_curStage = p3;
		m_curGrp = p4;
		Transform transform = base.transform.Find("RedMark");
		if (transform != null)
		{
			transform.SetActiveSafely(p2: false);
		}
		m_uiStateCanGet.SetToUIStateExtra("Close");
		if (p2 == NoviceStageStatus.RewardReceived)
		{
			m_commonUIState.SetToUIStateExtra("Got");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Normal");
			if (p2 == NoviceStageStatus.Reached && transform != null)
			{
				transform.SetActiveSafely(p2: true);
			}
		}
		ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(p1.DropReward.get_Item(p3));
		if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards.Count > 0)
		{
			m_curItemInfo = configDataDropRewardInfo.DropRewards.get_Item(0);
			Transform transform2 = null;
			if (m_itemRoot.childCount > 0)
			{
				transform2 = m_itemRoot.GetChild(0);
			}
			if (transform2 == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				gameObject.transform.SetParent(m_itemRoot, worldPositionStays: false);
				mItemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
			}
			if (mItemCtrl != null)
			{
				mItemCtrl.SetItemInfo(m_curItemInfo);
				mItemCtrl.Init();
				mItemCtrl.RegisterItemClickEvent(OnGetReward);
			}
		}
	}

	public void ShowItemInfo(BagItem p1, bool p2, Action<UIControllerBase> p3 = null)
	{
		if (p1 != null)
		{
			m_curItemInfo = new ItemInfo();
			m_curItemInfo.ItemId = p1.m_itemId;
			m_curItemInfo.ItemType = p1.m_type;
			m_curItemInfo.Count = p1.m_count;
			Transform transform = base.transform.Find("RedMark");
			if (transform != null)
			{
				transform.SetActiveSafely(p2: false);
			}
			m_uiStateCanGet.SetToUIStateExtra("Close");
			if (p2)
			{
				m_commonUIState.SetToUIStateExtra("Got");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal");
			}
			Transform transform2 = null;
			if (m_itemRoot.childCount > 0)
			{
				transform2 = m_itemRoot.GetChild(0);
			}
			if (transform2 == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				gameObject.transform.SetParent(m_itemRoot, worldPositionStays: false);
				mItemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
				mItemCtrl.Init();
				mItemCtrl.RegisterItemClickEvent((p3 != null) ? p3 : new Action<UIControllerBase>(OnGetReward));
			}
			if (mItemCtrl != null)
			{
				mItemCtrl.SetItemInfo(m_curItemInfo);
			}
		}
	}

	public void ShowExtraReward(ItemInfo p1, int p2, int p3)
	{
		m_curItemInfo = p1;
		m_curStage = p2;
		m_curGrp = p3;
		int p4 = 0;
		bool flag = GameStaticVar.gamePlayer._0024Ezd(m_curGrp, m_curStage);
		bool flag2 = GameStaticVar.gamePlayer._0024tYD(m_curGrp, m_curStage, out p4);
		m_curState = NoviceStageStatus.Unreached;
		m_uiStateCanGet.SetToUIStateExtra("Close");
		Transform transform = base.transform.Find("RedMark");
		if (transform != null)
		{
			transform.SetActiveSafely(flag2);
		}
		if (flag)
		{
			m_curState = NoviceStageStatus.RewardReceived;
			m_commonUIState.SetToUIStateExtra("Got");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Normal");
			if (flag2)
			{
				m_curState = NoviceStageStatus.Reached;
			}
		}
		Transform transform2 = null;
		if (m_itemRoot.childCount > 0)
		{
			transform2 = m_itemRoot.GetChild(0);
		}
		if (transform2 == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemRoot, worldPositionStays: false);
			mItemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
			mItemCtrl.Init();
			mItemCtrl.RegisterItemClickEvent(OnGetExtraReward);
		}
		if (mItemCtrl != null)
		{
			mItemCtrl.SetItemInfo(m_curItemInfo);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void OnGetReward(UIControllerBase p1)
	{
		if (m_curState == NoviceStageStatus.Reached)
		{
			new FreshActivitySendGetRewardTask(m_curGrp, m_curStage).Start();
		}
		else if (m_curState == NoviceStageStatus.Unreached && m_curItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_curItemInfo.ItemType, m_curItemInfo.ItemId, gameObject);
		}
	}

	private void OnGetExtraReward(UIControllerBase p1)
	{
		if (m_curState == NoviceStageStatus.Reached)
		{
			new FreshActivityGetExtraScoreRewardTask(m_curGrp, m_curStage).Start();
		}
		else if (m_curState == NoviceStageStatus.Unreached && m_curItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_curItemInfo.ItemType, m_curItemInfo.ItemId, gameObject);
		}
	}
}
