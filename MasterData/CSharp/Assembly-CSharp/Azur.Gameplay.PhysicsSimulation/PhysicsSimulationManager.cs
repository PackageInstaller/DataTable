using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class PhysicsSimulationManager : Singleton<PhysicsSimulationManager>
{
	public const string PHYSICS_SIMULATION_MODE_PREFS_KEY = "PhysicsSimulationMode";

	public const string SAVE_PHYSICS_SIMULATION_MODE_PREFS_KEY = "SavePhysicsSimulationMode";

	private readonly Dictionary<ERangeType, Type> m_ItemTypeDic = new Dictionary<ERangeType, Type>
	{
		{
			ERangeType.Box,
			typeof(BoxRange)
		},
		{
			ERangeType.Sphere,
			typeof(SphereRange)
		},
		{
			ERangeType.Capsule,
			typeof(CapsuleRange)
		}
	};

	public const int MAX_CHECK_FRAME_INTERVAL = 10;

	public const int DEFAULT_CHECK_FRAME_INTERVAL = 5;

	public const int DEFAULT_CELL_REFRESH_FRAME_INTERVAL = 10;

	public const int SMALL_GRID_PARTITION_SIZE = 10;

	public const int LARGE_GRID_PARTITION_SIZE = 50;

	public const float HERO_DETECTOR_CHECK_INTERVAL = 0.5f;

	public const float DEFAULT_CHECK_RADIUS = 0.3f;

	private bool m_RangeDetectionActive;

	private int m_CurCheckIndex;

	private int m_ItemSidCounter;

	private int m_DetectorSidCounter;

	private int m_ItemContainerCounter;

	private Queue<LinkedListNode<int>> m_LinkedListNodeCache = new Queue<LinkedListNode<int>>();

	private Queue<LinkedList<int>> m_LinkedListCache = new Queue<LinkedList<int>>();

	private Dictionary<int, IRangeItem> m_RangeItemSidDic = new Dictionary<int, IRangeItem>();

	private RangeItemGridPartition m_SmallSizeItemPartition;

	private RangeItemGridPartition m_LargeItemItemPartition;

	private LinkedList<int> m_AlwaysCheckItems = new LinkedList<int>();

	private Dictionary<int, LinkedListNode<int>> m_AlwaysCheckItemNodeDic = new Dictionary<int, LinkedListNode<int>>();

	private HashSet<int> m_InActiveItemSids = new HashSet<int>();

	private Dictionary<int, RangeItemContainerBase> m_ItemContainerSidDic = new Dictionary<int, RangeItemContainerBase>();

	private Dictionary<int, RangeDetectorBase> m_DetectorSidDic = new Dictionary<int, RangeDetectorBase>();

	private int m_ActiveHeroDetectorSid;

	private float m_ActiveHeroDetectorCheckTimer;

	private HashSet<int> m_HeroDetectorSids = new HashSet<int>();

	private LinkedList<int> m_OtherActiveDetectorSids = new LinkedList<int>();

	private HashSet<int> m_InActiveDetectorSids = new HashSet<int>();

	private Dictionary<int, LinkedListNode<int>> m_ActiveDetectorSidNodeDic = new Dictionary<int, LinkedListNode<int>>();

	private List<IRangeItem> m_CheckedInRangeItems = new List<IRangeItem>();

	private List<IRangeItem> m_CheckedOutRangeItems = new List<IRangeItem>();

	private EntityHandle m_TriggerHandle;

	public ESimulationMode simulationMode { get; private set; }

	public bool rangeDetectionActive => m_RangeDetectionActive;

	public void SetSimulationMode(ESimulationMode mode)
	{
		if (simulationMode != mode)
		{
			simulationMode = mode;
			switch (simulationMode)
			{
			case ESimulationMode.None:
				Physics.simulationMode = SimulationMode.Script;
				break;
			case ESimulationMode.SimpleRangeDetection:
				Physics.simulationMode = SimulationMode.Script;
				break;
			case ESimulationMode.UnityFixedUpdate:
				Physics.simulationMode = SimulationMode.FixedUpdate;
				break;
			}
		}
	}

	public override void Ctor()
	{
		base.Ctor();
	}

	public override void Initialize(Options options = null)
	{
	}

	public override void EnterGame()
	{
		ESimulationMode eSimulationMode = ESimulationMode.SimpleRangeDetection;
		SetSimulationMode(eSimulationMode);
	}

	public override void ExitGame()
	{
	}

	public void SetEntityHandle(EntityHandle triggerHandle)
	{
		m_TriggerHandle = triggerHandle;
	}

	public EntityHandle GetTriggerHandle()
	{
		return m_TriggerHandle;
	}

	public int RegisterRangeDetector(EntityHandle entityHandle, EDetectorType detectorType, bool active = true, int checkInterval = 0, Action<IRangeItem> onEnterRange = null, Action<IRangeItem> onExitRange = null, Action<IRangeItem> onStayInRange = null, AliveEntityRangeDetector.EntityActiveCheckCallback entityActiveCheckCallback = null, float checkRadius = 0f)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return 0;
		}
		EntityDetectorInitData entityDetectorInitData = ClassManager.Get<EntityDetectorInitData>();
		entityDetectorInitData.active = active;
		entityDetectorInitData.entityHandle = entityHandle;
		entityDetectorInitData.detectorType = detectorType;
		entityDetectorInitData.onEnterRange = onEnterRange;
		entityDetectorInitData.onExitRange = onExitRange;
		entityDetectorInitData.onStayInRange = onStayInRange;
		entityDetectorInitData.checkFrameInterval = checkInterval;
		entityDetectorInitData.activeCheckCallback = entityActiveCheckCallback;
		entityDetectorInitData.checkRadius = checkRadius;
		AliveEntityRangeDetector aliveEntityRangeDetector = ClassManager.Get<AliveEntityRangeDetector>();
		if (!aliveEntityRangeDetector.Init(entityDetectorInitData, OnRangeDetectorActiveChanged))
		{
			ClassManager.Free(aliveEntityRangeDetector);
			ClassManager.Free(entityDetectorInitData);
			return 0;
		}
		int sid = aliveEntityRangeDetector.sid;
		m_DetectorSidDic.Add(sid, aliveEntityRangeDetector);
		if (detectorType == EDetectorType.Hero)
		{
			m_HeroDetectorSids.Add(sid);
		}
		if (aliveEntityRangeDetector.isActive)
		{
			MarkRangeDetectorActive(aliveEntityRangeDetector);
		}
		ClassManager.Free(entityDetectorInitData);
		return aliveEntityRangeDetector.sid;
	}

	public int RegisterRangeDetector(VATInstance instance, EDetectorType detectorType, bool active = true, int checkInterval = 0, Action<IRangeItem> onEnterRange = null, Action<IRangeItem> onExitRange = null, Action<IRangeItem> onStayInRange = null, float checkRadius = 0f)
	{
		if (!instance)
		{
			return 0;
		}
		VATInstanceDetectorInitData vATInstanceDetectorInitData = ClassManager.Get<VATInstanceDetectorInitData>();
		vATInstanceDetectorInitData.active = active;
		vATInstanceDetectorInitData.instance = instance;
		vATInstanceDetectorInitData.detectorType = detectorType;
		vATInstanceDetectorInitData.onEnterRange = onEnterRange;
		vATInstanceDetectorInitData.onExitRange = onExitRange;
		vATInstanceDetectorInitData.onStayInRange = onStayInRange;
		vATInstanceDetectorInitData.checkFrameInterval = checkInterval;
		vATInstanceDetectorInitData.checkRadius = checkRadius;
		VATInstanceRangeDetector vATInstanceRangeDetector = ClassManager.Get<VATInstanceRangeDetector>();
		if (!vATInstanceRangeDetector.Init(vATInstanceDetectorInitData, OnRangeDetectorActiveChanged))
		{
			ClassManager.Free(vATInstanceRangeDetector);
			ClassManager.Free(vATInstanceDetectorInitData);
			return 0;
		}
		int sid = vATInstanceRangeDetector.sid;
		m_DetectorSidDic.Add(sid, vATInstanceRangeDetector);
		if (detectorType == EDetectorType.Hero)
		{
			m_HeroDetectorSids.Add(sid);
		}
		if (vATInstanceRangeDetector.isActive)
		{
			MarkRangeDetectorActive(vATInstanceRangeDetector);
		}
		ClassManager.Free(vATInstanceDetectorInitData);
		return vATInstanceRangeDetector.sid;
	}

	public void UnregisterRangeDetector(int sid)
	{
		if (m_DetectorSidDic.TryGetValue(sid, out var value))
		{
			MarkRangeDetectorInactive(value);
			m_DetectorSidDic.Remove(sid);
			m_HeroDetectorSids.Remove(sid);
			m_InActiveDetectorSids.Remove(sid);
			if (m_ActiveDetectorSidNodeDic.TryGetValue(sid, out var value2))
			{
				ReleaseLinkedListNode(value2);
				m_ActiveDetectorSidNodeDic.Remove(sid);
			}
			ClassManager.Free(value);
		}
	}

	public void SetRangeDetectorActive(int sid, bool active)
	{
		if (sid != 0 && m_DetectorSidDic.TryGetValue(sid, out var value))
		{
			value.SetActive(active);
		}
	}

	public void SetRangeDetectorRadius(int sid, float radius)
	{
		if (sid != 0 && m_DetectorSidDic.TryGetValue(sid, out var value))
		{
			value.SetCheckRadius(radius);
		}
	}

	public void ResetRangeDetectorRadius(int sid)
	{
		if (sid != 0 && m_DetectorSidDic.TryGetValue(sid, out var value) && value.HasSetCheckRadius())
		{
			value.ResetCheckRadius();
		}
	}

	public RangeDetectorBase GetRegisteredRangeDetector(int sid)
	{
		return m_DetectorSidDic.GetValueOrDefault(sid);
	}

	internal int GetDetectorSid()
	{
		return ++m_DetectorSidCounter;
	}

	private void OnRangeDetectorActiveChanged(RangeDetectorBase detector, bool active)
	{
		if (m_DetectorSidDic.ContainsKey(detector.sid))
		{
			if (active)
			{
				MarkRangeDetectorActive(detector);
			}
			else
			{
				MarkRangeDetectorInactive(detector);
			}
		}
	}

	private void MarkRangeDetectorActive(RangeDetectorBase detector)
	{
		int sid = detector.sid;
		m_InActiveDetectorSids.Remove(sid);
		if (detector.detectorType == EDetectorType.Hero)
		{
			if (m_ActiveHeroDetectorSid == 0)
			{
				m_ActiveHeroDetectorSid = detector.sid;
			}
		}
		else
		{
			LinkedListNode<int> linkedListNode = GetLinkedListNode(sid);
			if (m_ActiveDetectorSidNodeDic.TryAdd(sid, linkedListNode))
			{
				m_OtherActiveDetectorSids.AddLast(linkedListNode);
			}
			else
			{
				ReleaseLinkedListNode(linkedListNode);
			}
		}
		if (m_RangeDetectionActive)
		{
			DoDetectorRangeCheck(detector);
		}
	}

	private void MarkRangeDetectorInactive(RangeDetectorBase detector)
	{
		int sid = detector.sid;
		if (!m_InActiveDetectorSids.Add(sid))
		{
			return;
		}
		List<IRangeItem> list = AzurCollectionPool<List<IRangeItem>, IRangeItem>.Get();
		foreach (int inRangeItemSid in detector.inRangeItemSids)
		{
			if (m_RangeItemSidDic.TryGetValue(inRangeItemSid, out var value))
			{
				list.Add(value);
				value.MarkOutOfRange(detector, m_RangeDetectionActive);
			}
		}
		foreach (IRangeItem item in list)
		{
			detector.MarkOutOfRange(item, m_RangeDetectionActive);
		}
		list.Clear();
		AzurCollectionPool<List<IRangeItem>, IRangeItem>.Release(list);
		LinkedListNode<int> value2;
		if (detector.detectorType == EDetectorType.Hero)
		{
			if (m_ActiveHeroDetectorSid == detector.sid)
			{
				m_ActiveHeroDetectorSid = 0;
			}
		}
		else if (m_ActiveDetectorSidNodeDic.Remove(sid, out value2))
		{
			m_OtherActiveDetectorSids.Remove(value2);
			ReleaseLinkedListNode(value2);
		}
	}

	public int RegisterRangeItemContainer(GameObject gameObject, RangeItemInitDataBase itemData, Action<RangeDetectorBase> onDetectorEnter = null, Action<RangeDetectorBase> onDetectorExit = null, Action<RangeDetectorBase> onDetectorStay = null)
	{
		GameObjectItemContainerInitData gameObjectItemContainerInitData = ClassManager.Get<GameObjectItemContainerInitData>();
		gameObjectItemContainerInitData.gameObject = gameObject;
		gameObjectItemContainerInitData.onDetectorEnter = onDetectorEnter;
		gameObjectItemContainerInitData.onDetectorExit = onDetectorExit;
		gameObjectItemContainerInitData.onDetectorStay = onDetectorStay;
		gameObjectItemContainerInitData.itemDatas.Add(itemData);
		GameObjectItemContainer gameObjectItemContainer = ClassManager.Get<GameObjectItemContainer>();
		if (!gameObjectItemContainer.Init(gameObjectItemContainerInitData))
		{
			ClassManager.Free(gameObjectItemContainer);
			ClassManager.Free(gameObjectItemContainerInitData);
			return 0;
		}
		m_ItemContainerSidDic.Add(gameObjectItemContainer.sid, gameObjectItemContainer);
		foreach (IRangeItem item in gameObjectItemContainer.items)
		{
			m_RangeItemSidDic.Add(item.GetSid(), item);
			if (item.isActive)
			{
				MarkRangeItemActive(item);
			}
		}
		ClassManager.Free(gameObjectItemContainerInitData);
		return gameObjectItemContainer.sid;
	}

	public void UnregisterRangeItemContainer(int sid)
	{
		if (!m_ItemContainerSidDic.TryGetValue(sid, out var value))
		{
			return;
		}
		foreach (IRangeItem item in value.items)
		{
			RemoveRangeItem(item);
		}
		m_ItemContainerSidDic.Remove(sid);
		ClassManager.Free(value);
	}

	public void SetRangeItemContainerActive(int sid, bool isActive)
	{
		if (sid != 0 && m_ItemContainerSidDic.TryGetValue(sid, out var value))
		{
			value.SetActive(isActive);
		}
	}

	public RangeItemContainerBase GetRegisteredRangeItemContainer(int sid)
	{
		return m_ItemContainerSidDic.GetValueOrDefault(sid);
	}

	internal IRangeItem GetRangeItem(RangeItemContainerBase container, RangeItemInitDataBase initData)
	{
		if (container == null || initData == null || initData.availableDetectors == EDetectorType.None || !m_ItemTypeDic.TryGetValue(initData.rangeType, out var value))
		{
			return null;
		}
		IRangeItem rangeItem = ClassManager.Get(value) as IRangeItem;
		if (rangeItem == null)
		{
			return null;
		}
		if (rangeItem is RangeItemBase rangeItemBase && !rangeItemBase.Init(container, initData, OnRangeItemActiveChanged))
		{
			ClassManager.Free(rangeItemBase);
			rangeItem = null;
		}
		return rangeItem;
	}

	internal bool TryGetRangeItem(int sid, out IRangeItem item)
	{
		return m_RangeItemSidDic.TryGetValue(sid, out item);
	}

	private void OnRangeItemActiveChanged(IRangeItem item, bool isActive)
	{
		if (m_RangeItemSidDic.ContainsKey(item.GetSid()))
		{
			if (isActive)
			{
				MarkRangeItemActive(item);
			}
			else
			{
				MarkRangeItemInactive(item);
			}
		}
	}

	private void MarkRangeItemActive(IRangeItem item)
	{
		int sid = item.GetSid();
		m_InActiveItemSids.Remove(sid);
		AllocateItemByGridSize(item);
	}

	private void MarkRangeItemInactive(IRangeItem item)
	{
		if (!m_InActiveItemSids.Add(item.GetSid()))
		{
			return;
		}
		List<RangeDetectorBase> list = AzurCollectionPool<List<RangeDetectorBase>, RangeDetectorBase>.Get();
		foreach (int inRangeDetectorSid in item.inRangeDetectorSids)
		{
			if (m_DetectorSidDic.TryGetValue(inRangeDetectorSid, out var value))
			{
				value.MarkOutOfRange(item, m_RangeDetectionActive);
				list.Add(value);
			}
		}
		foreach (RangeDetectorBase item2 in list)
		{
			item.MarkOutOfRange(item2, m_RangeDetectionActive);
		}
		list.Clear();
		AzurCollectionPool<List<RangeDetectorBase>, RangeDetectorBase>.Release(list);
		if (!m_SmallSizeItemPartition.UnregisterRangeItem(item) && !m_LargeItemItemPartition.UnregisterRangeItem(item) && m_AlwaysCheckItemNodeDic.Remove(item.GetSid(), out var value2))
		{
			m_AlwaysCheckItems.Remove(value2);
			ReleaseLinkedListNode(value2);
		}
	}

	private void AllocateItemByGridSize(IRangeItem item)
	{
		int sid = item.GetSid();
		if (item.gridSize <= 5f)
		{
			m_SmallSizeItemPartition.RegisterRangeItem(item);
			return;
		}
		if (item.gridSize <= 25f)
		{
			m_LargeItemItemPartition.RegisterRangeItem(item);
			return;
		}
		LinkedListNode<int> linkedListNode = GetLinkedListNode(sid);
		m_AlwaysCheckItemNodeDic.Add(sid, linkedListNode);
		m_AlwaysCheckItems.AddLast(linkedListNode);
	}

	private void OnItemOverSize(RangeItemGridPartition partition, int sid)
	{
		if (partition != null && TryGetRangeItem(sid, out var item))
		{
			partition.UnregisterRangeItem(item);
			AllocateItemByGridSize(item);
		}
	}

	private void RemoveRangeItem(IRangeItem item)
	{
		int sid = item.GetSid();
		if (!m_RangeItemSidDic.ContainsKey(sid))
		{
			ClassManager.Free(item);
			return;
		}
		MarkRangeItemInactive(item);
		m_InActiveItemSids.Remove(sid);
		m_RangeItemSidDic.Remove(sid);
		ClassManager.Free(item);
	}

	internal int GetRangeItemSid()
	{
		return ++m_ItemSidCounter;
	}

	internal int GetItemContainerSid()
	{
		return ++m_ItemContainerCounter;
	}

	private void SetRangeDetectionActive(bool active)
	{
		if (m_RangeDetectionActive != active)
		{
			m_RangeDetectionActive = active;
			if (active)
			{
				DoRangeCheck(ignoreInterval: true);
			}
		}
	}

	internal LinkedListNode<int> GetLinkedListNode(int sid)
	{
		LinkedListNode<int> linkedListNode = default;
		if (m_LinkedListNodeCache.TryDequeue(ref linkedListNode))
		{
			linkedListNode.Value = sid;
			return linkedListNode;
		}
		return new LinkedListNode<int>(sid);
	}

	internal void ReleaseLinkedListNode(LinkedListNode<int> node)
	{
		if (node != null)
		{
			m_LinkedListNodeCache.Enqueue(node);
		}
	}

	internal LinkedList<int> GetLinkedList()
	{
		LinkedList<int> result = default;
		if (!m_LinkedListCache.TryDequeue(ref result))
		{
			return new LinkedList<int>();
		}
		return result;
	}

	internal void ReleaseLinkedList(LinkedList<int> list)
	{
		list.Clear();
		m_LinkedListCache.Enqueue(list);
	}

	private void CheckActiveHeroRangeDetector(float deltaTime)
	{
		m_ActiveHeroDetectorCheckTimer += deltaTime;
		if (m_ActiveHeroDetectorCheckTimer <= 0.5f)
		{
			return;
		}
		m_ActiveHeroDetectorCheckTimer = 0f;
		AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid() || !aliveEntity.data.active || (m_DetectorSidDic.TryGetValue(m_ActiveHeroDetectorSid, out var value) && value is AliveEntityRangeDetector { entityHandle: not null } aliveEntityRangeDetector && aliveEntity == aliveEntityRangeDetector.entityHandle.entity))
		{
			return;
		}
		RangeDetectorBase rangeDetectorBase = null;
		foreach (int heroDetectorSid in m_HeroDetectorSids)
		{
			if (heroDetectorSid != m_ActiveHeroDetectorSid && m_DetectorSidDic.TryGetValue(heroDetectorSid, out var value2) && value2 is AliveEntityRangeDetector { entityHandle: not null } aliveEntityRangeDetector2 && aliveEntity == aliveEntityRangeDetector2.entityHandle.entity)
			{
				rangeDetectorBase = value2;
				break;
			}
		}
		if (rangeDetectorBase != null)
		{
			if (value != null)
			{
				SetRangeDetectorActive(m_ActiveHeroDetectorSid, active: false);
			}
			SetRangeDetectorActive(rangeDetectorBase.sid, active: true);
		}
	}

	private void DoRangeCheck(bool ignoreInterval = false)
	{
		if (!m_RangeDetectionActive)
		{
			return;
		}
		m_CurCheckIndex++;
		if (m_CurCheckIndex >= 10)
		{
			m_CurCheckIndex = 0;
		}
		RefreshPartitionItemCell(ignoreInterval);
		if (m_ActiveHeroDetectorSid != 0 && m_DetectorSidDic.TryGetValue(m_ActiveHeroDetectorSid, out var value) && value.isActive && (ignoreInterval || IsDetectorNeedCheckThisFrame(value)) && value.isValid)
		{
			DoDetectorRangeCheck(value);
		}
		foreach (int otherActiveDetectorSid in m_OtherActiveDetectorSids)
		{
			if (m_DetectorSidDic.TryGetValue(otherActiveDetectorSid, out var value2) && value2.isActive && (ignoreInterval || IsDetectorNeedCheckThisFrame(value2)) && value2.isValid)
			{
				DoDetectorRangeCheck(value2);
			}
		}
	}

	private void DoDetectorRangeCheck(RangeDetectorBase detector)
	{
		m_CheckedInRangeItems.Clear();
		m_CheckedOutRangeItems.Clear();
		foreach (int inRangeItemSid in detector.inRangeItemSids)
		{
			IRangeItem item = m_RangeItemSidDic.get_Item(inRangeItemSid);
			DoDetectorRangeCheck(detector, item, in m_CheckedInRangeItems, in m_CheckedOutRangeItems);
		}
		IEnumerator<int> nearbyItems = m_LargeItemItemPartition.GetNearbyItems(detector.transform.position);
		while (nearbyItems.MoveNext())
		{
			IRangeItem item2 = m_RangeItemSidDic.get_Item(nearbyItems.Current);
			DoDetectorRangeCheck(detector, item2, in m_CheckedInRangeItems, in m_CheckedOutRangeItems);
		}
		nearbyItems = m_SmallSizeItemPartition.GetNearbyItems(detector.transform.position);
		while (nearbyItems.MoveNext())
		{
			IRangeItem item3 = m_RangeItemSidDic.get_Item(nearbyItems.Current);
			DoDetectorRangeCheck(detector, item3, in m_CheckedInRangeItems, in m_CheckedOutRangeItems);
		}
		foreach (int alwaysCheckItem in m_AlwaysCheckItems)
		{
			IRangeItem item4 = m_RangeItemSidDic.get_Item(alwaysCheckItem);
			DoDetectorRangeCheck(detector, item4, in m_CheckedInRangeItems, in m_CheckedOutRangeItems);
		}
		foreach (IRangeItem checkedInRangeItem in m_CheckedInRangeItems)
		{
			if (!detector.MarkInRange(checkedInRangeItem))
			{
				try
				{
					detector.onStayInRange?.Invoke(checkedInRangeItem);
				}
				catch (Exception ex)
				{
					MJLog.LogException(ex, ELogModule.RangeCheck);
				}
			}
			if (!checkedInRangeItem.MarkInRange(detector))
			{
				checkedInRangeItem.MarkStayInRange(detector);
			}
		}
		foreach (IRangeItem checkedOutRangeItem in m_CheckedOutRangeItems)
		{
			detector.MarkOutOfRange(checkedOutRangeItem);
			checkedOutRangeItem.MarkOutOfRange(detector);
		}
	}

	private void DoDetectorRangeCheck(RangeDetectorBase detector, IRangeItem item, in List<IRangeItem> markInRangeItems, in List<IRangeItem> markOutRangeItems)
	{
		if ((item.availableDetectors & detector.detectorType) != EDetectorType.None)
		{
			Vector3 position = detector.transform.position;
			position += new Vector3(0f, detector.initialRadius, 0f);
			if (item.CheckInRange(position, detector.checkRadius))
			{
				markInRangeItems.Add(item);
			}
			else
			{
				markOutRangeItems.Add(item);
			}
		}
	}

	private void RefreshPartitionItemCell(bool ignoreInterval = false)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		list.AddRange(m_LargeItemItemPartition.itemSids);
		foreach (int item in list)
		{
			IRangeItem rangeItem = m_RangeItemSidDic.get_Item(item);
			if (ignoreInterval || !rangeItem.isStatic || item % 10 == m_CurCheckIndex % 10)
			{
				m_LargeItemItemPartition.RefreshItemCell(rangeItem);
			}
		}
		list.Clear();
		list.AddRange(m_SmallSizeItemPartition.itemSids);
		foreach (int item2 in list)
		{
			IRangeItem rangeItem2 = m_RangeItemSidDic.get_Item(item2);
			if (ignoreInterval || !rangeItem2.isStatic || item2 % 10 == m_CurCheckIndex % 10)
			{
				m_SmallSizeItemPartition.RefreshItemCell(rangeItem2);
			}
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void InitRangeDetection()
	{
		ResetData();
		m_SmallSizeItemPartition = ClassManager.Get<RangeItemGridPartition>();
		m_SmallSizeItemPartition.Init(10f, 2f, OnItemOverSize);
		m_LargeItemItemPartition = ClassManager.Get<RangeItemGridPartition>();
		m_LargeItemItemPartition.Init(50f, 10f, OnItemOverSize);
	}

	private void DisposeRangeDetection()
	{
		ResetData();
		m_LinkedListNodeCache.Clear();
		m_LinkedListCache.Clear();
	}

	[MethodImpl((MethodImplOptions)256)]
	private bool IsDetectorNeedCheckThisFrame(RangeDetectorBase detector)
	{
		if (detector.checkFrameInterval == 1)
		{
			return true;
		}
		return m_CurCheckIndex % detector.checkFrameInterval == detector.sid % detector.checkFrameInterval;
	}

	private void ResetData()
	{
		m_CurCheckIndex = 0;
		m_RangeDetectionActive = false;
		m_ItemSidCounter = 0;
		m_DetectorSidCounter = 0;
		m_ItemContainerCounter = 0;
		m_AlwaysCheckItems.Clear();
		m_AlwaysCheckItemNodeDic.Clear();
		m_InActiveItemSids.Clear();
		foreach (KeyValuePair<int, IRangeItem> item in m_RangeItemSidDic)
		{
			ClassManager.Free(item.Value);
		}
		m_RangeItemSidDic.Clear();
		ClassManager.Free(m_SmallSizeItemPartition);
		ClassManager.Free(m_LargeItemItemPartition);
		m_SmallSizeItemPartition = null;
		m_LargeItemItemPartition = null;
		foreach (KeyValuePair<int, RangeItemContainerBase> item2 in m_ItemContainerSidDic)
		{
			ClassManager.Free(item2.Value);
		}
		m_ItemContainerSidDic.Clear();
		m_HeroDetectorSids.Clear();
		m_ActiveHeroDetectorSid = 0;
		m_ActiveHeroDetectorCheckTimer = 0f;
		m_OtherActiveDetectorSids.Clear();
		m_InActiveDetectorSids.Clear();
		m_ActiveDetectorSidNodeDic.Clear();
		foreach (KeyValuePair<int, RangeDetectorBase> item3 in m_DetectorSidDic)
		{
			ClassManager.Free(item3.Value);
		}
		m_DetectorSidDic.Clear();
		m_CheckedInRangeItems.Clear();
		m_CheckedOutRangeItems.Clear();
	}
}
