using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BuildDeckWindowController : AWindowController
{
	private const int MaxGroovyNum = 8;

	private MonoBuildDeckWindowController monoData;

	private World m_world;

	private PlayerBDDataComponent m_bdDataComponent;

	private PlayerOldBDDataRepComponent oldBDComp;

	private HashSet<int> BDNewGetList;

	private List<int> BDGrooveList;

	private List<int> BDWarehouseList;

	private DragGrid ScrollBDBagDragGrid;

	private int BDTimes;

	private static bool isSwitchOn;

	public static Transform dragItemParentTrans;

	private string path = "Assets/GameRes/UI/Battle/Atlas/main/buildcard_txt_";

	protected override void OnOpen()
	{
		base.OnOpen();
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		bool flag = GameModeUtils.IsPVEMode(m_world);
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		m_bdDataComponent = ((entity != null) ? entity.GetComponent<PlayerBDDataComponent>() : null);
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDGrooveList.AddOnRepListener(onBDGrooveListRefresh);
		}
		Signals.Get<OnBeginDragBDSignal>().AddListener(OnBeginDrag);
		Signals.Get<OnEndDragBDSignal>().AddListener(OnEndDrag);
		InitBDGrooveListView();
		InitBDWarehouseListView();
		if (!flag)
		{
			monoData.btnLeft.gameObject.SetActive(value: false);
			monoData.btnRight.gameObject.SetActive(value: false);
			transform.FindDeepChildByName("bottom").gameObject.SetActive(value: false);
		}
		MonoSingleton<UIViewManager>.Instance.HideScreen("InGameWindowController");
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_bdDataComponent.RoleBDGrooveList.Count; i++)
		{
			stringBuilder.Append(m_bdDataComponent.RoleBDGrooveList.get_Item(i) + " ");
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		GameModeUtils.IsPVEMode(m_world);
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDGrooveList.RemoveOnRepListener(onBDGrooveListRefresh);
		}
		Signals.Get<OnBeginDragBDSignal>().RemoveListener(OnBeginDrag);
		Signals.Get<OnEndDragBDSignal>().RemoveListener(OnEndDrag);
		if (BDNewGetList != null)
		{
			BDNewGetList.Clear();
			CollectionPool<HashSet<int>, int>.Release(BDNewGetList);
			BDNewGetList = null;
		}
		if (BDGrooveList != null)
		{
			BDGrooveList.Clear();
			CollectionPool<List<int>, int>.Release(BDGrooveList);
			BDGrooveList = null;
		}
		if (BDWarehouseList != null)
		{
			BDWarehouseList.Clear();
			CollectionPool<List<int>, int>.Release(BDWarehouseList);
			BDWarehouseList = null;
		}
		MonoSingleton<UIViewManager>.Instance.ShowScreen("InGameWindowController");
	}

	protected override void OnClear()
	{
		base.OnClear();
	}

	protected override void OnShow()
	{
		BDGrooveList.Clear();
		BDGrooveList.AddRange(m_bdDataComponent.BDGrooveList);
		DrawBDGrooveListView();
		DrawBDWarehouseListView();
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	public void InitBDGrooveListView()
	{
		BDGrooveList = CollectionPool<List<int>, int>.Get();
		monoData.scrollBDList.Clear();
		monoData.scrollBDList.SetUpdateFunc(RefreshGrooveItem);
	}

	public void DrawBDGrooveListView()
	{
		if (BDGrooveList.Count < 8)
		{
			for (int i = BDGrooveList.Count; i < 8; i++)
			{
				BDGrooveList.Add(-1);
			}
		}
		monoData.scrollBDList.UpdateScrollView(BDGrooveList);
	}

	private void RefreshGrooveItem(int index, AUILoopCell cell)
	{
		HUDBuildDeckCardItem component = cell.gameObject.GetComponent<HUDBuildDeckCardItem>();
		component.currentDragItemId = BDGrooveList.get_Item(index);
		component.currentIndex = index;
		component.ShowItemView(BDGrooveList.get_Item(index), m_bdDataComponent.BDGrooveList.Count > index, isSwitchOn, isUsed: true, BDNewGetList.Contains(BDGrooveList.get_Item(index)));
	}

	public void InitBDWarehouseListView()
	{
		BDNewGetList = CollectionPool<HashSet<int>, int>.Get();
		BDWarehouseList = CollectionPool<List<int>, int>.Get();
		if (monoData.btnLeft.IsActive())
		{
			monoData.btnLeft.gameObject.SetActive(value: false);
		}
		if (monoData.btnRight.IsActive())
		{
			monoData.btnRight.gameObject.SetActive(value: false);
		}
		monoData.scrollBDBagList.Clear();
		monoData.scrollBDBagList.SetRecycleMode(needRecycle: false);
		monoData.scrollBDBagList.SetUpdateFunc(RefreshWarehouseItem);
	}

	public void DrawBDWarehouseListView()
	{
		monoData.scrollBDBagList.UpdateScrollView(BDWarehouseList);
	}

	private void RefreshWarehouseItem(int index, AUILoopCell cell)
	{
		HUDBuildDeckCardItem component = cell.gameObject.GetComponent<HUDBuildDeckCardItem>();
		component.currentDragItemId = 0;
		component.ShowItemView(BDWarehouseList.get_Item(index), unLock: false, isSwitchOn, isUsed: false, BDNewGetList.Contains(BDWarehouseList.get_Item(index)));
	}

	private void OnBeginDrag(int bdId, bool isGroovy)
	{
		UIUtils.SetActive(monoData.grpShowUninstall.gameObject, isGroovy);
	}

	private void OnEndDrag()
	{
		UIUtils.SetActive(monoData.grpShowUninstall.gameObject, flag: false);
	}

	private void onBDGrooveListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		BDGrooveList.Clear();
		BDGrooveList.AddRange(m_bdDataComponent.BDGrooveList);
		DrawBDGrooveListView();
	}

	private void onBDWarehouseListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		DrawBDWarehouseListView();
	}

	private void OnBtnCloseClick()
	{
	}

	private void ToggleSwitchOn(bool isOn)
	{
		isSwitchOn = isOn;
		Animation component = monoData.btnSwitchOn.GetComponent<Animation>();
		DrawBDGrooveListView();
		DrawBDWarehouseListView();
		if (isSwitchOn)
		{
			component.clip = component.GetClip("Ani_BDDetialOn");
		}
		else
		{
			component.clip = component.GetClip("Ani_BDDetialOff");
		}
		component.Play();
	}

	private void OnBtnLeftClick()
	{
		monoData.scrollBDBagList.ScrollToNext(isForward: false, playAni: true);
	}

	private void OnBtnRightClick()
	{
		monoData.scrollBDBagList.ScrollToNext(isForward: true, playAni: true);
	}

	public static void SetDB(List<int> BDGrooveList, List<int> BDWarehouseList, int currentDragItemId)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SetBDReliableMsg>.Index) is SetBDReliableMsg setBDReliableMsg)
		{
			setBDReliableMsg.RequestFrame = world.CommandFrame;
			setBDReliableMsg.playerEntityId = entity.ID;
			if (entity2 != null)
			{
				setBDReliableMsg.roleEntityId = entity2.ID;
			}
			setBDReliableMsg.currentDragItemId = currentDragItemId;
			setBDReliableMsg.BDGrooveList = BDGrooveList;
			setBDReliableMsg.BDWarehouseList = BDWarehouseList;
			ReliableEventUtil.ClientSendReliableEvent(world, setBDReliableMsg);
		}
	}

	private void OnDragInto(GameObject go)
	{
		HUDBuildDeckCardItem component = go.GetComponent<HUDBuildDeckCardItem>();
		List<int> list = CollectionPool<List<int>, int>.Get();
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		list.AddRange(m_bdDataComponent.BDGrooveList);
		if (!list2.Contains(component.currentDragItemId))
		{
			component.success = true;
			int index = list.IndexOf(component.currentDragItemId);
			list.set_Item(index, 0);
			list2.Add(component.currentDragItemId);
			SetDB(list, list2, component.currentDragItemId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBuildDeckWindowController>();
			ScrollBDBagDragGrid = monoData.scrollBDBagList.transform.parent.FindDeepChildByName("dragBg").GetComponent<DragGrid>();
			dragItemParentTrans = transform.GetChild(0);
		}
	}

	protected override void AddListeners()
	{
		monoData.btnLeft.onClick.AddListener(OnBtnLeftClick);
		monoData.btnRight.onClick.AddListener(OnBtnRightClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnSwitchOn.GetComponent<Toggle>().onValueChanged.AddListener(ToggleSwitchOn);
		ScrollBDBagDragGrid.OnDragInto.AddListener(OnDragInto);
	}

	protected override void RemoveListeners()
	{
		monoData.btnLeft.onClick.RemoveListener(OnBtnLeftClick);
		monoData.btnRight.onClick.RemoveListener(OnBtnRightClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnSwitchOn.GetComponent<Toggle>().onValueChanged.RemoveListener(ToggleSwitchOn);
		ScrollBDBagDragGrid.OnDragInto.RemoveListener(OnDragInto);
	}
}
