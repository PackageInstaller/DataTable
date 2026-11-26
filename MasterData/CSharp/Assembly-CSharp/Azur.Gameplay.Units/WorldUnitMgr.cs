using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldElapse;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Tools.RuntimeDebug;
using UnityEngine;

namespace Azur.Gameplay.Units;

public class WorldUnitMgr : BasePlay, IAzurPlayPreUpdate, IAzurPlayLateUpdate
{
	private interface IUpdateBucketContainer
	{
		bool TryGetFrequencyFactor(Type updateTargetType, out float frequencyFactor);

		bool ChangeFrequencyFactor(Type updateTargetType, float frequencyFactor, bool clearFrequencyFactor);

		void Tick(float deltaTime);

		void Clear();
	}

	private sealed class UpdateBucketContainer<TUpdate> : IUpdateBucketContainer where TUpdate : class, IUnitBaseUpdate<TUpdate>
	{
		private readonly Dictionary<Type, IUpdateBucket<TUpdate>> m_UpdateMap;

		private readonly List<Type> m_BucketCreationOrder;

		private readonly List<IUpdateBucket<TUpdate>> m_OrderedBuckets;

		private readonly IReadOnlyList<Type> m_ExplicitUpdateOrder;

		public UpdateBucketContainer(int capacity, IReadOnlyList<Type> explicitUpdateOrder)
		{
			m_UpdateMap = new Dictionary<Type, IUpdateBucket<TUpdate>>(capacity);
			m_BucketCreationOrder = new List<Type>(capacity);
			m_OrderedBuckets = new List<IUpdateBucket<TUpdate>>(capacity);
			m_ExplicitUpdateOrder = explicitUpdateOrder;
		}

		public bool TryGetUpdateBucket(Type updateTargetType, out IUpdateBucket<TUpdate> updateBucket)
		{
			return m_UpdateMap.TryGetValue(updateTargetType, out updateBucket);
		}

		public void AddUpdateBucket(Type updateTargetType, IUpdateBucket<TUpdate> updateBucket)
		{
			m_UpdateMap.Add(updateTargetType, updateBucket);
			m_BucketCreationOrder.Add(updateTargetType);
			RebuildUpdateOrder();
		}

		public bool TryGetFrequencyFactor(Type updateTargetType, out float frequencyFactor)
		{
			if (m_UpdateMap.TryGetValue(updateTargetType, out var value))
			{
				frequencyFactor = value.frequencyFactor;
				return true;
			}
			frequencyFactor = 1f;
			return false;
		}

		public bool ChangeFrequencyFactor(Type updateTargetType, float frequencyFactor, bool clearFrequencyFactor)
		{
			if (!m_UpdateMap.TryGetValue(updateTargetType, out var value))
			{
				return false;
			}
			if (clearFrequencyFactor)
			{
				value.ClearFrequencyFactor();
			}
			else
			{
				value.SetFrequencyFactor(frequencyFactor);
			}
			return true;
		}

		public void Tick(float deltaTime)
		{
			for (int i = 0; i < m_OrderedBuckets.Count; i++)
			{
				m_OrderedBuckets.get_Item(i).Tick(deltaTime);
			}
		}

		public void Clear()
		{
			m_UpdateMap.Clear();
			m_BucketCreationOrder.Clear();
			m_OrderedBuckets.Clear();
		}

		private void RebuildUpdateOrder()
		{
			m_OrderedBuckets.Clear();
			HashSet<Type> hashSet = new HashSet<Type>(m_ExplicitUpdateOrder.Count);
			for (int i = 0; i < m_ExplicitUpdateOrder.Count; i++)
			{
				Type type = m_ExplicitUpdateOrder.get_Item(i);
				if (hashSet.Add(type) && m_UpdateMap.TryGetValue(type, out var value))
				{
					m_OrderedBuckets.Add(value);
				}
			}
			for (int j = 0; j < m_BucketCreationOrder.Count; j++)
			{
				Type type2 = m_BucketCreationOrder.get_Item(j);
				if (!hashSet.Contains(type2))
				{
					m_OrderedBuckets.Add(m_UpdateMap.get_Item(type2));
				}
			}
		}
	}

	private readonly struct BucketUpdateDegradeBinding : IEquatable<BucketUpdateDegradeBinding>
	{
		internal readonly EUnitUpdateType updateType;

		internal readonly Type updateTargetType;

		internal BucketUpdateDegradeBinding(EUnitUpdateType updateType, Type updateTargetType)
		{
			this.updateType = updateType;
			this.updateTargetType = updateTargetType;
		}

		public bool Equals(BucketUpdateDegradeBinding other)
		{
			if (updateType == other.updateType)
			{
				return updateTargetType == other.updateTargetType;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is BucketUpdateDegradeBinding other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ((int)updateType * 397) ^ ((updateTargetType != null) ? updateTargetType.GetHashCode() : 0);
		}
	}

	private sealed class BucketUpdateDegradeItem : IWorldDegradeItem
	{
		private readonly WorldUnitMgr m_Owner;

		private readonly List<BucketUpdateDegradeBinding> m_Bindings = new List<BucketUpdateDegradeBinding>();

		private readonly Dictionary<BucketUpdateDegradeBinding, float> m_PreviousFrequencyFactors = new Dictionary<BucketUpdateDegradeBinding, float>();

		private float m_CurrentFrequencyFactor = 1f;

		public string name { get; }

		public Macro.EWorldDegradeSlot slot { get; }

		public EWorldDegradeTiming timing => EWorldDegradeTiming.EnterBattle;

		public bool isDegrading { get; private set; }

		internal BucketUpdateDegradeItem(WorldUnitMgr owner, Macro.EWorldDegradeSlot slot)
		{
			m_Owner = owner;
			this.slot = slot;
			name = "BucketUpdate." + slot;
		}

		internal void AddBinding(BucketUpdateDegradeBinding binding)
		{
			if (!m_Bindings.Contains(binding))
			{
				m_Bindings.Add(binding);
				if (isDegrading)
				{
					ApplyDegrade(in binding);
				}
			}
		}

		public void EnterDegrade(int degradeParam)
		{
			if (!isDegrading)
			{
				m_CurrentFrequencyFactor = (float)WorldDegradeParam.Clamp(degradeParam) * 0.01f;
				isDegrading = true;
				for (int i = 0; i < m_Bindings.Count; i++)
				{
					ApplyDegrade(m_Bindings.get_Item(i));
				}
			}
		}

		public void ExitDegrade()
		{
			if (!isDegrading)
			{
				return;
			}
			isDegrading = false;
			m_CurrentFrequencyFactor = 1f;
			foreach (KeyValuePair<BucketUpdateDegradeBinding, float> previousFrequencyFactor in m_PreviousFrequencyFactors)
			{
				BucketUpdateDegradeBinding key = previousFrequencyFactor.Key;
				m_Owner.ChangeBucketUpdateFrequencyFactor(key.updateType, key.updateTargetType, previousFrequencyFactor.Value, clearFrequencyFactor: false);
			}
			m_PreviousFrequencyFactors.Clear();
		}

		private void ApplyDegrade(in BucketUpdateDegradeBinding binding)
		{
			if (!m_Owner.TryGetBucketUpdateFrequencyFactor(binding.updateType, binding.updateTargetType, out var frequencyFactor))
			{
				MJLog.LogError("Bucket update degrade binding target was not found. UpdateType: {0}, TargetType: {1}", binding.updateType, binding.updateTargetType, ELogModule.World);
				return;
			}
			m_PreviousFrequencyFactors.set_Item(binding, frequencyFactor);
			if (!m_Owner.ChangeBucketUpdateFrequencyFactor(binding.updateType, binding.updateTargetType, m_CurrentFrequencyFactor, clearFrequencyFactor: false))
			{
				m_PreviousFrequencyFactors.Remove(binding);
				MJLog.LogError("Failed to apply Bucket update battle degrade. UpdateType: {0}, TargetType: {1}", binding.updateType, binding.updateTargetType, ELogModule.World);
			}
		}
	}

	private static bool s_UseBucketUpdate = true;

	private ulong m_IdRecord;

	private Dictionary<EWorldObjectType, List<int>> m_TypeDict;

	private Dictionary<ulong, WorldUnit> m_ValidUnitDict;

	private List<ulong> m_ValidUnitIds;

	private HashSet<WorldUnit> m_CheckValidUnits;

	private List<WorldUnit> m_UpdateWorldUnits;

	private List<WorldUnit> m_DestroyingUnits;

	private List<IWorldUnitPreUpdate> m_PreUpdateUnits;

	private List<IWorldUnitLateUpdate> m_LateUpdateUnits;

	private ManualUpdateHost m_WorldUnitManualUpdateHost;

	private bool m_UpdateHiZVisibility = true;

	private static OcclusionCullingManager<ulong> m_OccluisonManager;

	private static Dictionary<ulong, Bounds> s_BoundsHelper = new Dictionary<ulong, Bounds>();

	private Dictionary<ulong, WorldUnit> m_HiZUnits = new Dictionary<ulong, WorldUnit>(128);

	private Dictionary<Type, IWorldUnitTypeDegradeItem> m_worldUnitTypeDegradeItems;

	private UpdateBucketFactory m_UpdateBucketFactory;

	private IUpdateBucket<IWorldUnitUpdateLodCalculate> m_UpdateLodCalculateBucket;

	private Dictionary<EUnitUpdateType, IUpdateBucketContainer> m_UnitUpdateContainers;

	private Dictionary<EUnitUpdateType, IUpdateBucketContainer> m_ComponentUpdateContainers;

	private List<IUpdateBucket> m_ManagedUpdateBuckets;

	private Dictionary<int, IUpdateBucket> m_UpdateBucketIdMap;

	private Dictionary<int, EUnitUpdateType> m_UpdateBucketTypeMap;

	private int m_PreUpdateBucketRegistrationCount;

	private int m_LateUpdateBucketRegistrationCount;

	private bool m_IsPreUpdateRegistered;

	private bool m_IsLateUpdateRegistered;

	private const float BUCKET_DEGRADE_PARAM_FACTOR = 0.01f;

	private Dictionary<Macro.EWorldDegradeSlot, BucketUpdateDegradeItem> m_BucketUpdateDegradeItems;

	public static bool UseBucketUpdate => s_UseBucketUpdate;

	public IReadOnlyList<ulong> ValidUnitIds => m_ValidUnitIds;

	public ManualUpdateHost WorldUnitManualUpdateHost => m_WorldUnitManualUpdateHost;

	protected override void OnCreate()
	{
		RegisterWorldUnitTypeDegradeItems();
		Array values = Enum.GetValues(typeof(EWorldObjectType));
		int capacity = values.Length - 1;
		m_TypeDict = new Dictionary<EWorldObjectType, List<int>>(capacity);
		m_ValidUnitDict = new Dictionary<ulong, WorldUnit>();
		m_ValidUnitIds = new List<ulong>();
		m_DestroyingUnits = new List<WorldUnit>();
		m_UpdateWorldUnits = new List<WorldUnit>(512);
		m_CheckValidUnits = new HashSet<WorldUnit>(512);
		m_PreUpdateUnits = new List<IWorldUnitPreUpdate>(32);
		if (m_LateUpdateUnits == null)
		{
			m_LateUpdateUnits = new List<IWorldUnitLateUpdate>(32);
		}
		InitBucketUpdate();
		RegisterBucketUpdateDegradeItems();
		m_WorldUnitManualUpdateHost = ClassManager.Get<ManualUpdateHost>();
		m_WorldUnitManualUpdateHost.Name = "WorldUnitMgr_ManualUpdateHost_01";
		m_WorldUnitManualUpdateHost.Initialize(512);
		foreach (EWorldObjectType item in values)
		{
			if (item != EWorldObjectType.None)
			{
				m_TypeDict.Add(item, new List<int>());
			}
		}
		RuntimeDebugActionHelper.RegisterToggle("大世界", "HiZ(WorldUnit)", () => m_UpdateHiZVisibility, (bool _on) =>
		{
			m_UpdateHiZVisibility = _on;
			if (_on)
			{
				return;
			}
			foreach (WorldUnit value in m_HiZUnits.Values)
			{
				((IHiZVisibility)value).UpdateHiZVisibility(true, false);
			}
		});
	}

	protected override void OnDispose()
	{
		UnregisterBucketUpdateDegradeItems();
		UnregisterWorldUnitTypeDegradeItems();
		DisposeBucketUpdate();
		if (m_WorldUnitManualUpdateHost != null)
		{
			ClassManager.Free(m_WorldUnitManualUpdateHost);
			m_WorldUnitManualUpdateHost = null;
		}
		m_OccluisonManager?.Dispose();
		m_OccluisonManager = null;
	}

	public void ClearCurSceneUnits()
	{
		for (int num = m_UpdateWorldUnits.Count - 1; num >= 0; num--)
		{
			WorldUnit unit = m_UpdateWorldUnits.get_Item(num);
			DestroyWorldUnit(unit, immediately: true);
		}
		for (int num2 = m_DestroyingUnits.Count - 1; num2 >= 0; num2--)
		{
			WorldUnit unit2 = m_DestroyingUnits.get_Item(num2);
			m_DestroyingUnits.RemoveAt(num2);
			DispatchWorldUnitCreate(unit2, isCreated: false);
			AzurWorld.unitMatrix.RecycleWorldUnit(unit2);
		}
		m_ValidUnitDict.Clear();
		m_DestroyingUnits.Clear();
		m_UpdateWorldUnits.Clear();
		m_CheckValidUnits.Clear();
		m_PreUpdateUnits.Clear();
		m_LateUpdateUnits.Clear();
		RefreshPreUpdateRegistration();
		RefreshLateUpdateRegistration();
		m_HiZUnits.Clear();
		m_WorldUnitManualUpdateHost?.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (s_UseBucketUpdate)
		{
			BucketUpdate(deltaTime);
		}
		else if (Macro._OPEN_MANUALUPDATE)
		{
			m_WorldUnitManualUpdateHost?.Update();
		}
		else
		{
			for (int num = m_UpdateWorldUnits.Count - 1; num >= 0; num--)
			{
				m_UpdateWorldUnits.get_Item(num).Update(deltaTime);
			}
		}
		for (int num2 = m_DestroyingUnits.Count - 1; num2 >= 0; num2--)
		{
			WorldUnit worldUnit = m_DestroyingUnits.get_Item(num2);
			if (worldUnit.OnDelayDestroyUpdate(deltaTime))
			{
				m_DestroyingUnits.Remove(worldUnit);
				DispatchWorldUnitCreate(worldUnit, isCreated: false);
				AzurWorld.unitMatrix.RecycleWorldUnit(worldUnit);
			}
		}
		if (m_UpdateHiZVisibility)
		{
			UpdateHiZVisibility();
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (s_UseBucketUpdate)
		{
			BucketWorldUpdate(deltaTime);
		}
		else if (!Macro._OPEN_MANUALUPDATE)
		{
			for (int num = m_UpdateWorldUnits.Count - 1; num >= 0; num--)
			{
				m_UpdateWorldUnits.get_Item(num).WorldUpdate(deltaTime);
			}
		}
	}

	public WorldUnit CreateWorldUnit(WorldUnitCreateData createData)
	{
		int spawnerId = createData.spawnerId;
		if (spawnerId == 0)
		{
			return null;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return null;
		}
		EWorldObjectType objectType = (EWorldObjectType)data.objectType;
		FillSpawnerData(createData, data);
		ulong num = FetchId();
		WorldUnit worldUnit = AzurWorld.unitMatrix.ProduceWorldUnit((EWorldBasicType)data.basicType, objectType);
		worldUnit.PrepareCreateData(num, objectType, createData);
		worldUnit.InitializeBucketUpdateLod();
		worldUnit.OnRefresh = RefreshWorldUnitList;
		worldUnit.Create();
		if (!createData.manualGenAoiObjectData && worldUnit.AutoGenAOIObjectData())
		{
			worldUnit.GenAOIObjectData();
		}
		m_ValidUnitDict.Add(num, worldUnit);
		m_ValidUnitIds.Add(num);
		DispatchWorldUnitCreate(worldUnit, isCreated: true);
		return worldUnit;
	}

	public T CreateWorldUnit<T>(WorldUnitCreateData createData, EWorldObjectType objectType) where T : WorldUnit
	{
		int spawnerId = createData.spawnerId;
		if (spawnerId == 0)
		{
			return null;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return null;
		}
		FillSpawnerData(createData, data);
		ulong num = FetchId();
		T val = AzurWorld.unitMatrix.ProduceWorldUnit<T>((EWorldBasicType)data.basicType, objectType);
		val.PrepareCreateData(num, objectType, createData);
		val.InitializeBucketUpdateLod();
		val.OnRefresh = RefreshWorldUnitList;
		val.Create();
		if (val.AutoGenAOIObjectData())
		{
			val.GenAOIObjectData();
		}
		m_ValidUnitDict.Add(num, val);
		m_ValidUnitIds.Add(num);
		DispatchWorldUnitCreate(val, isCreated: true);
		return val;
	}

	private void RefreshWorldUnitList(WorldUnit unit)
	{
		if (!unit.isCanRef)
		{
			if (m_CheckValidUnits.Contains(unit))
			{
				m_CheckValidUnits.Remove(unit);
				m_UpdateWorldUnits.Remove(unit);
				UnregisterWorldUnitManualUpdate(unit);
			}
		}
		else if (!m_CheckValidUnits.Contains(unit))
		{
			m_CheckValidUnits.Add(unit);
			m_UpdateWorldUnits.Add(unit);
			RegisterWorldUnitManualUpdate(unit);
		}
	}

	public void DestroyWorldUnit(WorldUnit unit, bool immediately = false)
	{
		m_ValidUnitDict.Remove(unit.id);
		m_ValidUnitIds.Remove(unit.id);
		m_UpdateWorldUnits.Remove(unit);
		m_CheckValidUnits.Remove(unit);
		UnregisterWorldUnitManualUpdate(unit);
		DeregisterWorldUnitBucketUpdates(unit);
		if (!immediately && unit.DelayDestroy())
		{
			m_DestroyingUnits.Add(unit);
			unit.DestroyStart();
		}
		else
		{
			DispatchWorldUnitCreate(unit, isCreated: false);
			AzurWorld.unitMatrix.RecycleWorldUnit(unit);
		}
	}

	public void ImmediatelyRecycleDestroyingUnitByWorldmapID(int worldmapID)
	{
		for (int num = m_DestroyingUnits.Count - 1; num >= 0; num--)
		{
			WorldUnit worldUnit = m_DestroyingUnits.get_Item(num);
			if (worldUnit.WorldMapId == worldmapID)
			{
				DispatchWorldUnitCreate(worldUnit, isCreated: false);
				AzurWorld.unitMatrix.RecycleWorldUnit(worldUnit);
				m_DestroyingUnits.Remove(worldUnit);
			}
		}
	}

	public void ResetIdRule()
	{
		m_IdRecord = (uint)(AzurWorld.Instance.CurWorldId * 100000000);
	}

	private ulong FetchId()
	{
		return ++m_IdRecord;
	}

	private void FillSpawnerData(WorldUnitCreateData createData, TDWorldSpawner spawnerData)
	{
		if (createData.aiId == 0)
		{
			createData.aiId = spawnerData.aiTree;
		}
		if (createData.blueprintId == 0)
		{
			createData.blueprintId = spawnerData.blueprint;
		}
		if (createData.fsmId == 0)
		{
			createData.fsmId = spawnerData.fsm;
		}
		if (createData.scale == Vector3.zero && !WorldHelper.SingleEquals(spawnerData.scale, 0f))
		{
			createData.scale = spawnerData.scale * Vector3.one;
		}
	}

	public WorldUnit GetWorldUnit(ulong unitId)
	{
		if (m_ValidUnitDict.ContainsKey(unitId))
		{
			return m_ValidUnitDict.get_Item(unitId);
		}
		return null;
	}

	private void DispatchWorldUnitCreate(WorldUnit unit, bool isCreated)
	{
		if (isCreated)
		{
			UpdateWorldUnitBucketUpdateLodRegistration(unit, isCreated: true);
			RegisterWorldUnitBucketUpdates(unit);
		}
		else
		{
			DeregisterWorldUnitBucketUpdates(unit);
			UpdateWorldUnitBucketUpdateLodRegistration(unit, isCreated: false);
		}
		ulong id = unit.id;
		int worldMapId = unit.WorldMapId;
		SetupHiZUnit(unit, isCreated);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitCreate, VarList.Get() < id < worldMapId < isCreated);
	}

	public List<AzurUnit> GetAllUnits()
	{
		return m_ValidUnitDict.Values.Cast<AzurUnit>().ToList();
	}

	public void PreUpdate()
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (s_UseBucketUpdate)
		{
			BucketPreUpdate(deltaTime);
			return;
		}
		for (int num = m_PreUpdateUnits.Count - 1; num >= 0; num--)
		{
			m_PreUpdateUnits.get_Item(num).OnPreUpdate(deltaTime);
		}
	}

	public Action GetPreUpdateAction()
	{
		return PreUpdate;
	}

	public void AddPreUpdateUnit(IWorldUnitPreUpdate unit)
	{
		m_PreUpdateUnits.Add(unit);
		RefreshPreUpdateRegistration();
	}

	public void RemovePreUpdateUnit(IWorldUnitPreUpdate unit)
	{
		m_PreUpdateUnits.Remove(unit);
		RefreshPreUpdateRegistration();
	}

	public void LateUpdate()
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (s_UseBucketUpdate)
		{
			BucketLateUpdate(deltaTime);
			return;
		}
		for (int num = m_LateUpdateUnits.Count - 1; num >= 0; num--)
		{
			m_LateUpdateUnits.get_Item(num).OnLateUpdate(deltaTime);
		}
	}

	public Action GetLateUpdateAction()
	{
		return LateUpdate;
	}

	public void AddLateUpdateUnit(IWorldUnitLateUpdate unit)
	{
		m_LateUpdateUnits.Add(unit);
		RefreshLateUpdateRegistration();
	}

	public void RemoveLateUpdateUnit(IWorldUnitLateUpdate unit)
	{
		m_LateUpdateUnits.Remove(unit);
		RefreshLateUpdateRegistration();
	}

	private void RegisterWorldUnitManualUpdate(WorldUnit unit)
	{
		if (m_WorldUnitManualUpdateHost != null && unit.ManagedIndex == -1)
		{
			AddWorldUnitTypeDegradeItem(unit);
			m_WorldUnitManualUpdateHost.RegisterManualUpdate(unit);
		}
	}

	public void UnregisterWorldUnitManualUpdate(WorldUnit unit)
	{
		if (unit != null)
		{
			if (m_WorldUnitManualUpdateHost != null && unit.ManagedIndex != -1)
			{
				m_WorldUnitManualUpdateHost.UnregisterManualUpdate(unit.ManagedIndex);
				unit.ManagedIndex = -1;
			}
			RemoveWorldUnitTypeDegradeItem(unit);
		}
	}

	public void SetupHiZUnit(WorldUnit unit, bool _create)
	{
		if (unit.DoHiZ)
		{
			if (_create)
			{
				m_HiZUnits.Add(unit.id, unit);
				return;
			}
			((IHiZVisibility)unit).UpdateHiZVisibility(true, false);
			m_HiZUnits.Remove(unit.id);
		}
	}

	private void UpdateHiZVisibility()
	{
		if (m_OccluisonManager == null)
		{
			m_OccluisonManager = new OcclusionCullingManager<ulong>();
			m_OccluisonManager.Initialize(256);
		}
		s_BoundsHelper.Clear();
		foreach (WorldUnit value2 in m_HiZUnits.Values)
		{
			Bounds boundsWS = value2.GetBoundsWS();
			s_BoundsHelper.Add(value2.id, boundsWS);
		}
		m_OccluisonManager.Update(s_BoundsHelper);
		if (!m_OccluisonManager.GetCullResults(out var entityIDs, out var cullResults, out var count))
		{
			return;
		}
		Dictionary<ulong, WorldUnit> validUnitDict = m_ValidUnitDict;
		for (int i = 0; i < count; i++)
		{
			ulong key = entityIDs.get_Item(i);
			if (validUnitDict.TryGetValue(key, out var value))
			{
				((IHiZVisibility)value).UpdateHiZVisibility(cullResults.get_Item(i), false);
			}
		}
	}

	private void RegisterWorldUnitTypeDegradeItems()
	{
		m_worldUnitTypeDegradeItems = new Dictionary<Type, IWorldUnitTypeDegradeItem>();
		RegisterWorldUnitTypeDegradeItem(new WorldUnitTypeDegradeItem<CommonAirWall>("WorldUnit.CommonAirWall", Macro.EWorldDegradeSlot.CommonAirWall));
		RegisterWorldUnitTypeDegradeItem(new WorldUnitTypeDegradeItem<Azur.Gameplay.Units.World.WorldItem>("WorldUnit.WorldItem", Macro.EWorldDegradeSlot.WorldItem));
		RegisterWorldUnitTypeDegradeItem(new WorldUnitTypeDegradeItem<BreakableItem>("WorldUnit.BreakableItem", Macro.EWorldDegradeSlot.BreakableItem));
		RegisterWorldUnitTypeDegradeItem(new WorldUnitTypeDegradeItem<RepairItem>("WorldUnit.RepairItem", Macro.EWorldDegradeSlot.RepairItem));
		RegisterWorldUnitTypeDegradeItem(new WorldUnitTypeDegradeItem<StochasticTaskArea>("WorldUnit.StochasticTaskArea", Macro.EWorldDegradeSlot.StochasticTaskArea));
	}

	private void RegisterWorldUnitTypeDegradeItem(IWorldUnitTypeDegradeItem item)
	{
		if (item != null && !m_worldUnitTypeDegradeItems.ContainsKey(item.worldUnitType))
		{
			m_worldUnitTypeDegradeItems.Add(item.worldUnitType, item);
			Singleton<WorldBattleDegradeManager>.GetInstance().RegisterItem(item);
		}
	}

	private void UnregisterWorldUnitTypeDegradeItems()
	{
		if (m_worldUnitTypeDegradeItems == null)
		{
			return;
		}
		foreach (IWorldUnitTypeDegradeItem value in m_worldUnitTypeDegradeItems.Values)
		{
			value.Clear();
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				Singleton<WorldBattleDegradeManager>.Instance.UnregisterItem(value);
			}
			else
			{
				value.ExitDegrade();
			}
		}
		m_worldUnitTypeDegradeItems.Clear();
		m_worldUnitTypeDegradeItems = null;
	}

	private void AddWorldUnitTypeDegradeItem(WorldUnit unit)
	{
		if (unit != null && m_worldUnitTypeDegradeItems != null && m_worldUnitTypeDegradeItems.TryGetValue(unit.GetType(), out var value))
		{
			value.Add(unit);
		}
	}

	private void RemoveWorldUnitTypeDegradeItem(WorldUnit unit)
	{
		if (unit != null && m_worldUnitTypeDegradeItems != null && m_worldUnitTypeDegradeItems.TryGetValue(unit.GetType(), out var value))
		{
			value.Remove(unit);
		}
	}

	public void SetUseBucketUpdate(bool useBucketUpdate)
	{
		if (s_UseBucketUpdate != useBucketUpdate)
		{
			if (useBucketUpdate)
			{
				RefreshAllWorldUnitBucketUpdateLod();
			}
			s_UseBucketUpdate = useBucketUpdate;
		}
	}

	private void RefreshAllWorldUnitBucketUpdateLod()
	{
		if (m_ValidUnitDict == null || m_ValidUnitDict.Count == 0)
		{
			return;
		}
		foreach (WorldUnit value in m_ValidUnitDict.Values)
		{
			value?.RefreshBucketUpdateLod();
		}
	}

	private void InitBucketUpdate()
	{
		if (m_UpdateBucketFactory == null)
		{
			m_UpdateBucketFactory = new UpdateBucketFactory();
			m_UnitUpdateContainers = new Dictionary<EUnitUpdateType, IUpdateBucketContainer>(4)
			{
				{
					EUnitUpdateType.UnitPreUpdate,
					new UpdateBucketContainer<IUnitPreUpdate>(32, UpdateBucketDefine.UnitBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitUpdate,
					new UpdateBucketContainer<IUnitUpdate>(32, UpdateBucketDefine.UnitBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitLateUpdate,
					new UpdateBucketContainer<IUnitLateUpdate>(32, UpdateBucketDefine.UnitBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitWorldUpdate,
					new UpdateBucketContainer<IUnitWorldUpdate>(32, UpdateBucketDefine.UnitBucketUpdateOrder)
				}
			};
			m_ComponentUpdateContainers = new Dictionary<EUnitUpdateType, IUpdateBucketContainer>(4)
			{
				{
					EUnitUpdateType.UnitComponentPreUpdate,
					new UpdateBucketContainer<IUnitPreUpdate>(64, UpdateBucketDefine.ComponentBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitComponentUpdate,
					new UpdateBucketContainer<IUnitComponentUpdate>(64, UpdateBucketDefine.ComponentBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitComponentLateUpdate,
					new UpdateBucketContainer<IUnitLateUpdate>(64, UpdateBucketDefine.ComponentBucketUpdateOrder)
				},
				{
					EUnitUpdateType.UnitComponentWorldUpdate,
					new UpdateBucketContainer<IUnitComponentWorldUpdate>(64, UpdateBucketDefine.ComponentBucketUpdateOrder)
				}
			};
			m_ManagedUpdateBuckets = new List<IUpdateBucket>(128);
			m_UpdateBucketIdMap = new Dictionary<int, IUpdateBucket>(128);
			m_UpdateBucketTypeMap = new Dictionary<int, EUnitUpdateType>(128);
			InitUpdateLodCalculateBucket();
			m_PreUpdateBucketRegistrationCount = 0;
			m_LateUpdateBucketRegistrationCount = 0;
			m_IsPreUpdateRegistered = false;
			m_IsLateUpdateRegistered = false;
		}
	}

	private void DisposeBucketUpdate()
	{
		DeregisterUpdatePhaseCallbacks();
		if (m_ManagedUpdateBuckets != null)
		{
			for (int i = 0; i < m_ManagedUpdateBuckets.Count; i++)
			{
				m_ManagedUpdateBuckets.get_Item(i).Dispose();
			}
			m_ManagedUpdateBuckets.Clear();
		}
		ClearUpdateBucketContainers(m_UnitUpdateContainers);
		ClearUpdateBucketContainers(m_ComponentUpdateContainers);
		m_UpdateBucketIdMap?.Clear();
		m_UpdateBucketTypeMap?.Clear();
		m_UpdateBucketFactory = null;
		m_UpdateLodCalculateBucket = null;
		m_UnitUpdateContainers = null;
		m_ComponentUpdateContainers = null;
		m_ManagedUpdateBuckets = null;
		m_UpdateBucketIdMap = null;
		m_UpdateBucketTypeMap = null;
		m_PreUpdateBucketRegistrationCount = 0;
		m_LateUpdateBucketRegistrationCount = 0;
	}

	private void InitUpdateLodCalculateBucket()
	{
		UnitUpdateBucketConfig config = UpdateBucketDefine.UpdateLodCalculateBucketConfig;
		m_UpdateLodCalculateBucket = m_UpdateBucketFactory.Create<IWorldUnitUpdateLodCalculate>(in config);
		if (m_UpdateLodCalculateBucket != null)
		{
			m_UpdateLodCalculateBucket.Init(512);
			m_ManagedUpdateBuckets.Add(m_UpdateLodCalculateBucket);
		}
	}

	private void UpdateWorldUnitBucketUpdateLodRegistration(WorldUnit unit, bool isCreated)
	{
		if (unit == null)
		{
			return;
		}
		UpdateHandle handle = unit.TakeUpdateLodCalculateHandle();
		if (handle.isValid && m_UpdateLodCalculateBucket != null)
		{
			m_UpdateLodCalculateBucket.Deregister(in handle);
		}
		if (!isCreated)
		{
			return;
		}
		unit.RefreshBucketUpdateLod();
		if (m_UpdateLodCalculateBucket == null)
		{
			MJLog.LogError("WorldUnit update LOD calculate Bucket has not been initialized.", ELogModule.World);
			return;
		}
		UpdateHandle handle2 = m_UpdateLodCalculateBucket.Register(unit);
		if (!handle2.isValid)
		{
			MJLog.LogError("Failed to register WorldUnit update LOD calculation. Type: {0}", unit.GetType(), ELogModule.World);
		}
		else
		{
			unit.SetUpdateLodCalculateHandle(in handle2);
		}
	}

	private void RegisterWorldUnitBucketUpdates(WorldUnit unit)
	{
		if (unit == null)
		{
			return;
		}
		if (unit.hasBucketUpdateHandle)
		{
			MJLog.LogError("WorldUnit already has Bucket update handles. Type: {0}", unit.GetType(), ELogModule.World);
			return;
		}
		bool flag = true;
		EUnitUpdateType arg = EUnitUpdateType.UnitPreUpdate;
		if (unit is IUnitPreUpdate updateTarget)
		{
			flag = TryStoreWorldUnitBucketUpdateHandle(unit, EUnitUpdateType.UnitPreUpdate, RegisterUnitPreUpdate(updateTarget));
			arg = EUnitUpdateType.UnitPreUpdate;
		}
		if (flag && unit is IUnitUpdate updateTarget2)
		{
			flag = TryStoreWorldUnitBucketUpdateHandle(unit, EUnitUpdateType.UnitUpdate, RegisterUnitUpdate(updateTarget2));
			arg = EUnitUpdateType.UnitUpdate;
		}
		if (flag && unit is IUnitLateUpdate updateTarget3)
		{
			flag = TryStoreWorldUnitBucketUpdateHandle(unit, EUnitUpdateType.UnitLateUpdate, RegisterUnitLateUpdate(updateTarget3));
			arg = EUnitUpdateType.UnitLateUpdate;
		}
		if (flag && unit is IUnitWorldUpdate updateTarget4)
		{
			flag = TryStoreWorldUnitBucketUpdateHandle(unit, EUnitUpdateType.UnitWorldUpdate, RegisterUnitWorldUpdate(updateTarget4));
			arg = EUnitUpdateType.UnitWorldUpdate;
		}
		if (!flag)
		{
			DeregisterWorldUnitBucketUpdates(unit);
			MJLog.LogError("Failed to register WorldUnit Bucket updates atomically. Type: {0}, UpdateType: {1}", unit.GetType(), arg, ELogModule.World);
		}
	}

	private bool TryStoreWorldUnitBucketUpdateHandle(WorldUnit unit, EUnitUpdateType updateType, in UpdateHandle handle)
	{
		if (unit.TrySetBucketUpdateHandle(updateType, in handle))
		{
			return true;
		}
		if (handle.isValid)
		{
			DeregisterBucketUpdate(in handle);
		}
		return false;
	}

	private void DeregisterWorldUnitBucketUpdates(WorldUnit unit)
	{
		if (unit != null && unit.hasBucketUpdateHandle)
		{
			DeregisterWorldUnitBucketUpdate(unit, EUnitUpdateType.UnitPreUpdate);
			DeregisterWorldUnitBucketUpdate(unit, EUnitUpdateType.UnitUpdate);
			DeregisterWorldUnitBucketUpdate(unit, EUnitUpdateType.UnitLateUpdate);
			DeregisterWorldUnitBucketUpdate(unit, EUnitUpdateType.UnitWorldUpdate);
		}
	}

	private void DeregisterWorldUnitBucketUpdate(WorldUnit unit, EUnitUpdateType updateType)
	{
		UpdateHandle handle = unit.TakeBucketUpdateHandle(updateType);
		if (handle.isValid && !DeregisterBucketUpdate(in handle))
		{
			MJLog.LogError("Failed to deregister WorldUnit Bucket update. Type: {0}, UpdateType: {1}, BucketId: {2}", unit.GetType(), updateType, handle.bucketId, ELogModule.World);
		}
	}

	public UpdateHandle RegisterUnitPreUpdate(IUnitPreUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitPreUpdate, updateTarget);
	}

	public UpdateHandle RegisterUnitUpdate(IUnitUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitUpdate, updateTarget);
	}

	public UpdateHandle RegisterUnitLateUpdate(IUnitLateUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitLateUpdate, updateTarget);
	}

	public UpdateHandle RegisterUnitWorldUpdate(IUnitWorldUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitWorldUpdate, updateTarget);
	}

	public UpdateHandle RegisterComponentPreUpdate(IUnitPreUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitComponentPreUpdate, updateTarget);
	}

	public UpdateHandle RegisterComponentUpdate(IUnitComponentUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitComponentUpdate, updateTarget);
	}

	public UpdateHandle RegisterComponentLateUpdate(IUnitLateUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitComponentLateUpdate, updateTarget);
	}

	public UpdateHandle RegisterComponentWorldUpdate(IUnitComponentWorldUpdate updateTarget)
	{
		return RegisterBucketUpdate(EUnitUpdateType.UnitComponentWorldUpdate, updateTarget);
	}

	public bool DeregisterBucketUpdate(in UpdateHandle handle)
	{
		if (!handle.isValid || m_UpdateBucketIdMap == null || m_UpdateBucketTypeMap == null)
		{
			return false;
		}
		if (!m_UpdateBucketIdMap.TryGetValue(handle.bucketId, out var value))
		{
			return false;
		}
		if (!value.Deregister(in handle))
		{
			return false;
		}
		if (m_UpdateBucketTypeMap.TryGetValue(handle.bucketId, out var value2))
		{
			OnBucketUpdateDeregistered(value2);
		}
		else
		{
			MJLog.LogError("Bucket update type was not found when deregistering. Bucket ID: {0}", handle.bucketId, ELogModule.World);
		}
		return true;
	}

	public bool SetBucketUpdateFrequencyFactor(EUnitUpdateType updateType, Type updateTargetType, float frequencyFactor)
	{
		return ChangeBucketUpdateFrequencyFactor(updateType, updateTargetType, frequencyFactor, clearFrequencyFactor: false);
	}

	public bool ClearBucketUpdateFrequencyFactor(EUnitUpdateType updateType, Type updateTargetType)
	{
		return ChangeBucketUpdateFrequencyFactor(updateType, updateTargetType, 1f, clearFrequencyFactor: true);
	}

	private void BucketPreUpdate(float deltaTime)
	{
		if (m_PreUpdateBucketRegistrationCount != 0)
		{
			TickUpdateBucketContainer(EUnitUpdateType.UnitComponentPreUpdate, deltaTime);
			TickUpdateBucketContainer(EUnitUpdateType.UnitPreUpdate, deltaTime);
		}
	}

	private void BucketUpdate(float deltaTime)
	{
		m_UpdateLodCalculateBucket?.Tick(deltaTime);
		TickUpdateBucketContainer(EUnitUpdateType.UnitComponentUpdate, deltaTime);
		TickUpdateBucketContainer(EUnitUpdateType.UnitUpdate, deltaTime);
	}

	private void BucketLateUpdate(float deltaTime)
	{
		if (m_LateUpdateBucketRegistrationCount != 0)
		{
			TickUpdateBucketContainer(EUnitUpdateType.UnitComponentLateUpdate, deltaTime);
			TickUpdateBucketContainer(EUnitUpdateType.UnitLateUpdate, deltaTime);
		}
	}

	private void BucketWorldUpdate(float deltaTime)
	{
		TickUpdateBucketContainer(EUnitUpdateType.UnitComponentWorldUpdate, deltaTime);
		TickUpdateBucketContainer(EUnitUpdateType.UnitWorldUpdate, deltaTime);
	}

	private UpdateHandle RegisterBucketUpdate<TUpdate>(EUnitUpdateType updateType, TUpdate updateTarget) where TUpdate : class, IUnitBaseUpdate<TUpdate>
	{
		if (updateTarget == null)
		{
			MJLog.LogError("Bucket update target cannot be null.", ELogModule.World);
			return default;
		}
		if (m_UpdateBucketFactory == null || m_ManagedUpdateBuckets == null || m_UpdateBucketIdMap == null || m_UpdateBucketTypeMap == null)
		{
			MJLog.LogError("WorldUnitMgr Bucket update system has not been initialized.", ELogModule.World);
			return default;
		}
		if (!TryGetUpdateBucketContainer(updateType, out var updateContainer))
		{
			return default;
		}
		if (!(updateContainer is UpdateBucketContainer<TUpdate> updateBucketContainer))
		{
			MJLog.LogError("Bucket update type {0} does not match update interface {1}.", updateType, typeof(TUpdate), ELogModule.World);
			return default;
		}
		Type type = updateTarget.GetType();
		if (!updateBucketContainer.TryGetUpdateBucket(type, out var updateBucket))
		{
			UnitUpdateBucketConfig config = updateTarget.GetUpdateBucketConfig();
			updateBucket = m_UpdateBucketFactory.Create<TUpdate>(in config, updateType);
			if (updateBucket == null)
			{
				return default;
			}
			updateBucket.Init();
			updateBucketContainer.AddUpdateBucket(type, updateBucket);
			m_ManagedUpdateBuckets.Add(updateBucket);
			m_UpdateBucketIdMap.Add(updateBucket.bucketId, updateBucket);
			m_UpdateBucketTypeMap.Add(updateBucket.bucketId, updateType);
			BindBucketUpdateDegrade(updateType, type);
		}
		UpdateHandle result = updateBucket.Register(updateTarget);
		if (result.isValid)
		{
			OnBucketUpdateRegistered(updateType);
		}
		return result;
	}

	private void OnBucketUpdateRegistered(EUnitUpdateType updateType)
	{
		switch (updateType)
		{
		case EUnitUpdateType.UnitPreUpdate:
		case EUnitUpdateType.UnitComponentPreUpdate:
			m_PreUpdateBucketRegistrationCount++;
			RefreshPreUpdateRegistration();
			break;
		case EUnitUpdateType.UnitLateUpdate:
		case EUnitUpdateType.UnitComponentLateUpdate:
			m_LateUpdateBucketRegistrationCount++;
			RefreshLateUpdateRegistration();
			break;
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitWorldUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
			break;
		}
	}

	private void OnBucketUpdateDeregistered(EUnitUpdateType updateType)
	{
		switch (updateType)
		{
		case EUnitUpdateType.UnitPreUpdate:
		case EUnitUpdateType.UnitComponentPreUpdate:
			if (m_PreUpdateBucketRegistrationCount <= 0)
			{
				MJLog.LogError("PreUpdate Bucket registration count is already zero.", ELogModule.World);
				break;
			}
			m_PreUpdateBucketRegistrationCount--;
			RefreshPreUpdateRegistration();
			break;
		case EUnitUpdateType.UnitLateUpdate:
		case EUnitUpdateType.UnitComponentLateUpdate:
			if (m_LateUpdateBucketRegistrationCount <= 0)
			{
				MJLog.LogError("LateUpdate Bucket registration count is already zero.", ELogModule.World);
				break;
			}
			m_LateUpdateBucketRegistrationCount--;
			RefreshLateUpdateRegistration();
			break;
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitWorldUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
			break;
		}
	}

	private void RefreshPreUpdateRegistration()
	{
		bool flag = (m_PreUpdateUnits?.Count ?? 0) > 0 || m_PreUpdateBucketRegistrationCount > 0;
		if (flag != m_IsPreUpdateRegistered)
		{
			if (flag)
			{
				RegisterPreUpdate();
			}
			else
			{
				DeregisterPreUpdate();
			}
			m_IsPreUpdateRegistered = flag;
		}
	}

	private void RefreshLateUpdateRegistration()
	{
		bool flag = (m_LateUpdateUnits?.Count ?? 0) > 0 || m_LateUpdateBucketRegistrationCount > 0;
		if (flag != m_IsLateUpdateRegistered)
		{
			if (flag)
			{
				RegisterLateUpdate();
			}
			else
			{
				DeregisterLateUpdate();
			}
			m_IsLateUpdateRegistered = flag;
		}
	}

	private void DeregisterUpdatePhaseCallbacks()
	{
		if (m_IsPreUpdateRegistered)
		{
			DeregisterPreUpdate();
			m_IsPreUpdateRegistered = false;
		}
		if (m_IsLateUpdateRegistered)
		{
			DeregisterLateUpdate();
			m_IsLateUpdateRegistered = false;
		}
	}

	private bool ChangeBucketUpdateFrequencyFactor(EUnitUpdateType updateType, Type updateTargetType, float frequencyFactor, bool clearFrequencyFactor)
	{
		if (updateTargetType == null)
		{
			MJLog.LogError("Bucket update target type cannot be null.", ELogModule.World);
			return false;
		}
		if (TryGetUpdateBucketContainer(updateType, out var updateContainer))
		{
			return updateContainer.ChangeFrequencyFactor(updateTargetType, frequencyFactor, clearFrequencyFactor);
		}
		return false;
	}

	private bool TryGetBucketUpdateFrequencyFactor(EUnitUpdateType updateType, Type updateTargetType, out float frequencyFactor)
	{
		frequencyFactor = 1f;
		if (updateTargetType != null && TryGetUpdateBucketContainer(updateType, out var updateContainer))
		{
			return updateContainer.TryGetFrequencyFactor(updateTargetType, out frequencyFactor);
		}
		return false;
	}

	private bool TryGetUpdateBucketContainer(EUnitUpdateType updateType, out IUpdateBucketContainer updateContainer)
	{
		updateContainer = null;
		Dictionary<EUnitUpdateType, IUpdateBucketContainer> dictionary;
		switch (updateType)
		{
		case EUnitUpdateType.UnitPreUpdate:
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitLateUpdate:
		case EUnitUpdateType.UnitWorldUpdate:
			dictionary = m_UnitUpdateContainers;
			break;
		case EUnitUpdateType.UnitComponentPreUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
		case EUnitUpdateType.UnitComponentLateUpdate:
		case EUnitUpdateType.UnitComponentWorldUpdate:
			dictionary = m_ComponentUpdateContainers;
			break;
		default:
			MJLog.LogError("Unsupported Bucket update type: {0}.", updateType, ELogModule.World);
			return false;
		}
		if (dictionary == null)
		{
			MJLog.LogError("WorldUnitMgr Bucket update system has not been initialized.", ELogModule.World);
			return false;
		}
		if (dictionary.TryGetValue(updateType, out updateContainer))
		{
			return true;
		}
		MJLog.LogError("Bucket update container was not found. Update type: {0}.", updateType, ELogModule.World);
		return false;
	}

	private void TickUpdateBucketContainer(EUnitUpdateType updateType, float deltaTime)
	{
		if (TryGetUpdateBucketContainer(updateType, out var updateContainer))
		{
			updateContainer.Tick(deltaTime);
		}
	}

	private static void ClearUpdateBucketContainers(Dictionary<EUnitUpdateType, IUpdateBucketContainer> updateContainers)
	{
		if (updateContainers == null)
		{
			return;
		}
		foreach (IUpdateBucketContainer value in updateContainers.Values)
		{
			value.Clear();
		}
		updateContainers.Clear();
	}

	private void RegisterBucketUpdateDegradeItems()
	{
		if (m_BucketUpdateDegradeItems != null)
		{
			return;
		}
		m_BucketUpdateDegradeItems = new Dictionary<Macro.EWorldDegradeSlot, BucketUpdateDegradeItem>();
		RegisterBucketUpdateDegradeItem(Macro.EWorldDegradeSlot.WorldUnitBucketCommon);
		RegisterBucketUpdateDegradeItem(Macro.EWorldDegradeSlot.ComponentBucketCommon);
		foreach (Macro.EWorldDegradeSlot value in BucketUpdateDegradeDefine.UnitSpecificSlotMap.Values)
		{
			RegisterBucketUpdateDegradeItem(value);
		}
		foreach (Macro.EWorldDegradeSlot value2 in BucketUpdateDegradeDefine.ComponentSpecificSlotMap.Values)
		{
			RegisterBucketUpdateDegradeItem(value2);
		}
	}

	private void UnregisterBucketUpdateDegradeItems()
	{
		if (m_BucketUpdateDegradeItems == null)
		{
			return;
		}
		foreach (BucketUpdateDegradeItem value in m_BucketUpdateDegradeItems.Values)
		{
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				Singleton<WorldBattleDegradeManager>.Instance.UnregisterItem(value);
			}
			else
			{
				value.ExitDegrade();
			}
		}
		m_BucketUpdateDegradeItems.Clear();
		m_BucketUpdateDegradeItems = null;
	}

	private void RegisterBucketUpdateDegradeItem(Macro.EWorldDegradeSlot slot)
	{
		if (m_BucketUpdateDegradeItems != null && !m_BucketUpdateDegradeItems.ContainsKey(slot))
		{
			if (!WorldBattleDegradeManager.WorldDegradeSwitches.IsDeclared(slot))
			{
				MJLog.LogError("Bucket update degrade slot is not declared. Slot: {0}", slot, ELogModule.World);
				return;
			}
			BucketUpdateDegradeItem bucketUpdateDegradeItem = new BucketUpdateDegradeItem(this, slot);
			m_BucketUpdateDegradeItems.Add(slot, bucketUpdateDegradeItem);
			Singleton<WorldBattleDegradeManager>.GetInstance().RegisterItem(bucketUpdateDegradeItem);
		}
	}

	private void BindBucketUpdateDegrade(EUnitUpdateType updateType, Type updateTargetType)
	{
		if (m_BucketUpdateDegradeItems == null)
		{
			MJLog.LogError("Bucket update degrade items have not been initialized.", ELogModule.World);
		}
		else
		{
			if (!BucketUpdateDegradeDefine.TryGetSlot(updateType, updateTargetType, out var slot))
			{
				return;
			}
			if (!m_BucketUpdateDegradeItems.TryGetValue(slot, out var value))
			{
				RegisterBucketUpdateDegradeItem(slot);
				if (!m_BucketUpdateDegradeItems.TryGetValue(slot, out value))
				{
					return;
				}
			}
			value.AddBinding(new BucketUpdateDegradeBinding(updateType, updateTargetType));
		}
	}
}
