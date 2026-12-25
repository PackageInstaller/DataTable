using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulChangeUIController : UIControllerBase
{
	private FaBaoActor m_faBaoActor;

	private FaBaoSoulSlotInfo m_soulSlotInfo;

	private FaBaoSoulChangeGridUICtrl m_originGridCtrl;

	private FaBaoSoulChangeGridUICtrl m_nextGridCtrl;

	private List<FaBaoLinbaoHandBookInfo> m_bagItems = new List<FaBaoLinbaoHandBookInfo>();

	public FaBaoLinbaoHandBookInfo m_curBagItem;

	private List<FaBaoSlotIconUIController> m_itemCtrlList = new List<FaBaoSlotIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/Detail/LeftPart", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPart;

	[AutoBind("./Root/Detail/RightPart", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPart;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/Detail/LeftPart/OrginalItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_orginalItemGroup;

	[AutoBind("./Root/Detail/LeftPart/ChangedItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_changedItemGroup;

	[AutoBind("./Root/Detail/LeftPart/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeButton;

	[AutoBind("./Root/Detail/RightPart/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Root/Detail/RightPart/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Root/Detail/RightPart/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/Detail/LeftPart/TakeOffButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_takeOffButton;

	[AutoBind("./Root/Detail/LeftPart/StateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateChange;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<FaBaoLinbaoHandBookInfo> p1, FaBaoActor p2, FaBaoSoulSlotInfo p3)
	{
		m_bagItems.Clear();
		m_bagItems.AddRange(p1);
		m_faBaoActor = p2;
		m_soulSlotInfo = p3;
		ShowList();
		UpdateLeftInfo();
	}

	public void CleanCache()
	{
		m_curBagItem = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		m_originGridCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoSoulChangeGridUICtrl>(m_orginalItemGroup);
		m_nextGridCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoSoulChangeGridUICtrl>(m_changedItemGroup);
		InitLoopScrollViewRect();
		base.OnBindFiledsCompleted();
	}

	private void ShowList(bool p1 = false)
	{
		if (m_bagItems.Count > 0 && m_curBagItem == null)
		{
			m_curBagItem = m_bagItems.get_Item(0);
		}
		int count = m_bagItems.Count;
		m_loopScrollView.totalCount = count;
		if (m_curBagItem != null && m_curBagItem != m_bagItems.get_Item(0) && m_bagItems.Count != 0)
		{
			_ = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells((!p1) ? m_loopScrollView.StartItemIndex : 0, p1);
		}
		else
		{
			m_loopScrollView.RefillCells();
		}
		if ((m_curBagItem == null) | p1)
		{
			ResetScrollViewToTop();
		}
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("bagItem");
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = GameObjectUtility.AddControllerToGameObject<FaBaoSlotIconUIController>(p2);
		faBaoSlotIconUIController.Init();
		faBaoSlotIconUIController.RegisterItemClickEvent(OnBagItemClick);
		faBaoSlotIconUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(faBaoSlotIconUIController);
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = p1 as FaBaoSlotIconUIController;
		if (!(faBaoSlotIconUIController == null))
		{
			int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_bagItems.Count)
			{
				FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_bagItems.get_Item(itemIndex);
				ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(faBaoLinbaoHandBookInfo.LinbaoId);
				faBaoSlotIconUIController.ShowItem(faBaoLinbaoHandBookInfo, configDataFaBaoLinbaoInfo);
				faBaoSlotIconUIController.SetActiveSafely(p2: true);
				faBaoSlotIconUIController.ShowFrame(m_curBagItem == m_bagItems.get_Item(itemIndex));
			}
			else
			{
				faBaoSlotIconUIController.ShowNorState();
			}
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = p1 as FaBaoSlotIconUIController;
		if (faBaoSlotIconUIController == null)
		{
			return;
		}
		foreach (FaBaoSlotIconUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.ShowFrame(p1: false);
		}
		int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
		if (m_bagItems.get_Item(itemIndex).Equals(m_curBagItem))
		{
			m_curBagItem = null;
		}
		else
		{
			m_curBagItem = m_bagItems.get_Item(itemIndex);
			faBaoSlotIconUIController.ShowFrame(p1: true);
		}
		UpdateLeftInfo();
	}

	private void UpdateLeftInfo()
	{
		FaBaoLinbaoHandBookInfo bookInfoBySlotInfo = FaBaoUtility.GetBookInfoBySlotInfo(m_soulSlotInfo);
		if (bookInfoBySlotInfo != null)
		{
			m_originGridCtrl.ShowItem(bookInfoBySlotInfo);
		}
		else
		{
			m_originGridCtrl.ShowNoneState();
		}
		if (m_curBagItem != null)
		{
			m_nextGridCtrl.ShowItem(m_curBagItem);
		}
		else
		{
			m_nextGridCtrl.ShowNoneState();
		}
		if (bookInfoBySlotInfo != null && m_curBagItem == null)
		{
			m_stateChange.SetToUIStateExtra("TakeOff");
		}
		else
		{
			m_stateChange.SetToUIStateExtra("Normal");
		}
	}
}
