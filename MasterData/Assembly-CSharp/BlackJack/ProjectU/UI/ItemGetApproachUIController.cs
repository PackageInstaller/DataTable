using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ItemGetApproachUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private GameObjectPool<GetPathItemUIController> m_itemPool;

	private List<GetPathData> m_getPathList = new List<GetPathData>();

	private ItemGetApproachData m_itemGetApproachData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIStateController;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/ItemDescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnImgButton;

	[AutoBind("./Detail/ApproachListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./Detail/ApproachListScrollView/Viewport/ApproachGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./Detail/Tips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipsText;

	[AutoBind("./Detail/ApproachListScrollView/Viewport/ApproachGroup/ApproachItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	public event Action EventOnClose;

	public event Action<GetPathData> EventOnGotoButtonClick;

	public event Action<GetPathData> EventOnSweepButtonClick;

	public event Action<BagItem> EventOnUseButtonClick;

	public event Action<GetPathData> EventOnUseCommonMatClick;

	public void OpenUI()
	{
		m_commonUIStateController.SetToUIStateExtra("Show");
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateInfoView(ItemGetApproachData p1, List<BagItem> p2 = null, bool p3 = false)
	{
		m_itemGetApproachData = p1;
		ItemType needItemType = p1.NeedItemType;
		int needItemId = p1.NeedItemId;
		m_itemCtrl.SetItemInfo(needItemType, needItemId, "", p4: false);
		m_nameText.text = UIUtility.GetItemName(needItemId, needItemType);
		m_descText.text = UnderscoreLinkText.ReplaceLink(UIUtility.GetItemDesc(needItemId, needItemType));
		m_descText.transform.parent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		CreatePathList(needItemType, needItemId, p2, p3, p1.NeedCount);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnImgButton.onClick.AddListener(OnReturnImgCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
		m_itemPool = new GameObjectPool<GetPathItemUIController>();
		m_itemPool.Setup(m_itemPrefab, m_contentObj);
	}

	private void CreatePathList(ItemType p1, int p2, List<BagItem> p3, bool p4 = false, int p5 = 1)
	{
		m_getPathList.Clear();
		List<GetPathData> itemPathDataList = UIUtility.GetItemPathDataList(p2, p1);
		if (itemPathDataList != null)
		{
			foreach (GetPathData item in itemPathDataList)
			{
				GetPathData getPathData = ItemApproachExtension.ProcessGetPathData(item, p2);
				if (getPathData != null && ItemApproachExtension.IsApproachShow(getPathData))
				{
					m_getPathList.Add(getPathData);
				}
			}
		}
		m_itemPrefab.SetActive(value: false);
		m_tipsText.SetActiveSafely(p2: false);
		m_itemPool.Deactive();
		float verticalNormalizedPosition = m_scroll.verticalNormalizedPosition;
		if (p4)
		{
			m_scroll.verticalNormalizedPosition = 1f;
		}
		else
		{
			m_scroll.verticalNormalizedPosition = verticalNormalizedPosition;
		}
		if (p3 != null && p3.Count != 0)
		{
			foreach (BagItem item2 in p3)
			{
				GetPathItemUIController getPathItemUIController = m_itemPool.Allocate(out var p6);
				getPathItemUIController.SetGetPathForTreasureBox(item2);
				if (p6)
				{
					getPathItemUIController.EventOnGotoButtonClick += OnGetPathItemCb;
					getPathItemUIController.EventOnSweepBtnClick += OnSweepButtonCb;
					getPathItemUIController.EventOnUseBtnClick += OnUseButtonCb;
					getPathItemUIController.EventOnUseCommonMatClick += OnUseCommonMatCb;
				}
			}
		}
		if ((m_getPathList == null || m_getPathList.Count == 0) && (p3 == null || p3.Count == 0))
		{
			m_tipsText.SetActiveSafely(p2: true);
			return;
		}
		m_getPathList.Sort(SortGetPathList);
		foreach (GetPathData getPath in m_getPathList)
		{
			GetPathItemUIController getPathItemUIController2 = m_itemPool.Allocate(out var p7);
			if (getPath.PathType == GetPathType.GetPathType_CommonMaterial)
			{
				getPathItemUIController2.SetCommonMat(getPath, p5, p1, p2);
			}
			else if (getPath.PathType == GetPathType.GetPathType_ActivityStore)
			{
				getPathItemUIController2.SetActivityStorePath(getPath);
			}
			else
			{
				getPathItemUIController2.SetGetPath(getPath, m_itemGetApproachData);
			}
			if (p7)
			{
				getPathItemUIController2.EventOnGotoButtonClick += OnGetPathItemCb;
				getPathItemUIController2.EventOnSweepBtnClick += OnSweepButtonCb;
				getPathItemUIController2.EventOnUseBtnClick += OnUseButtonCb;
				getPathItemUIController2.EventOnUseCommonMatClick += OnUseCommonMatCb;
			}
		}
	}

	private int SortGetPathList(GetPathData p1, GetPathData p2)
	{
		if (p1.Equals(p2))
		{
			return 0;
		}
		List<GetPathData> itemPathDataList = UIUtility.GetItemPathDataList(m_itemGetApproachData.NeedItemId, m_itemGetApproachData.NeedItemType);
		int num = ((!ItemApproachExtension.IsJumpFunctionUnlock(p1, p2: false)) ? 1 : (-1));
		int num2 = ((!ItemApproachExtension.IsJumpFunctionUnlock(p2, p2: false)) ? 1 : (-1));
		if (num != num2)
		{
			return num;
		}
		if (p1.PathType == GetPathType.GetPathType_CommonMaterial || p2.PathType == GetPathType.GetPathType_CommonMaterial)
		{
			if (p1.PathType != GetPathType.GetPathType_CommonMaterial)
			{
				return 1;
			}
			return -1;
		}
		if (p1.PathType == GetPathType.GetPathType_Appoint || p2.PathType == GetPathType.GetPathType_Appoint)
		{
			if (p1.PathType == GetPathType.GetPathType_Appoint)
			{
				if (num != -1)
				{
					return 1;
				}
				return -1;
			}
			if (num2 != -1)
			{
				return -1;
			}
			return 1;
		}
		if (itemPathDataList == null || itemPathDataList.Count <= 1)
		{
			return num;
		}
		return itemPathDataList.IndexOf(p1) - itemPathDataList.IndexOf(p2);
	}

	private void OnReturnImgCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnGetPathItemCb(GetPathData p1)
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick(p1);
		}
	}

	private void OnSweepButtonCb(GetPathData p1)
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(p1);
		}
	}

	private void OnUseButtonCb(BagItem p1)
	{
		if (EventOnUseButtonClick != null)
		{
			EventOnUseButtonClick(p1);
		}
	}

	private void OnUseCommonMatCb(GetPathData p1)
	{
		if (EventOnUseCommonMatClick != null)
		{
			EventOnUseCommonMatClick(p1);
		}
	}
}
