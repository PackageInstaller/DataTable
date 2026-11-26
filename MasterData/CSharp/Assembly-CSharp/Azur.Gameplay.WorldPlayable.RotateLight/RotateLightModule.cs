using System;
using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Graph.Blueprint.RotateLight;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable.RotateLight;

public class RotateLightModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private PlayableUnit _playableUnit;

	private Dictionary<int, EPointState> m_PointStates;

	private Dictionary<int, EBaseState> m_BaseStates;

	private Dictionary<int, EBallState> m_BallStates;

	private Dictionary<int, RotateLightBaseItem> m_BaseItems;

	private List<List<int>> m_CorrectIdLists;

	private List<bool> m_CorrectResultMarks;

	private List<int> m_DisableInteractObjIds = new List<int>();

	private Dictionary<int, RotateLightBaseItem> m_RotatingItems;

	private InteractData m_HoldBallInteractData;

	private InteractData m_ActiveBaseInteractData;

	private InteractData m_DisableBaseInteractData;

	private InteractData m_RotateLeftInteractData;

	private InteractData m_RotateRightInteractData;

	public bool isUnique { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return _playableUnit;
		}
		set
		{
			_playableUnit = value;
		}
	}

	public bool IsRotating
	{
		get
		{
			if (m_RotatingItems != null)
			{
				return m_RotatingItems.Count > 0;
			}
			return false;
		}
	}

	public event Action<RotateLightOpResult> OnHoldBall;

	public event Action<RotateLightOpResult> OnActiveBase;

	public event Action<RotateLightOpResult> OnInactiveBase;

	public event Action<RotateLightOpResult> OnRotateStart;

	public event Action<RotateLightOpResult> OnRotateFinished;

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
		TickRotation(deltaTime);
	}

	public void OnCreate()
	{
		m_BallStates = new Dictionary<int, EBallState>();
		m_PointStates = new Dictionary<int, EPointState>();
		m_BaseStates = new Dictionary<int, EBaseState>();
		m_BaseItems = new Dictionary<int, RotateLightBaseItem>();
		m_CorrectResultMarks = new List<bool>();
		m_RotatingItems = new Dictionary<int, RotateLightBaseItem>();
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void OnReset()
	{
		m_BallStates = null;
		m_PointStates = null;
		m_BaseStates = null;
		m_CorrectIdLists = null;
		m_CorrectResultMarks = null;
		m_RotatingItems = null;
		OnHoldBall = null;
		OnActiveBase = null;
		OnInactiveBase = null;
		OnRotateStart = null;
		OnRotateFinished = null;
		m_HoldBallInteractData = null;
		m_ActiveBaseInteractData = null;
		m_DisableBaseInteractData = null;
		m_RotateLeftInteractData = null;
		m_RotateRightInteractData = null;
		m_DisableInteractObjIds.Clear();
		if (m_BaseItems == null)
		{
			return;
		}
		foreach (KeyValuePair<int, RotateLightBaseItem> baseItem in m_BaseItems)
		{
			ClassManager.Free(baseItem.Value);
		}
	}

	public EBaseDirFlag GetBaseRotateDir(int baseId)
	{
		if (!m_BaseItems.TryGetValue(baseId, out var value))
		{
			return EBaseDirFlag.None;
		}
		return value.GetBaseDirFlag();
	}

	public EBaseState GetBaseState(int baseId)
	{
		if (!m_BaseStates.TryGetValue(baseId, out var value))
		{
			return EBaseState.None;
		}
		return value;
	}

	public void InitArgs(List<RotateLightBaseNodeArg> baseArgs, List<List<int>> correctIdLists)
	{
		InitBaseItems(baseArgs);
		InitCorrectIDLists(correctIdLists);
		InitState();
	}

	public void InitOtherParams(List<int> disableInteractObjIds)
	{
		m_DisableInteractObjIds = disableInteractObjIds ?? new List<int>();
	}

	public void RefreshDisableObjs(List<int> disableInteractObjIds)
	{
		if (disableInteractObjIds != null)
		{
			m_DisableInteractObjIds = disableInteractObjIds;
			RefreshAllInteracts();
		}
	}

	private void InitCorrectIDLists(List<List<int>> correctIdLists)
	{
		m_CorrectIdLists = correctIdLists;
		m_CorrectResultMarks = new List<bool>(correctIdLists.Count);
		for (int i = 0; i < correctIdLists.Count; i++)
		{
			m_CorrectResultMarks.Add(item: false);
		}
	}

	private void InitBaseItems(List<RotateLightBaseNodeArg> baseArgs)
	{
		foreach (RotateLightBaseNodeArg baseArg in baseArgs)
		{
			int value = baseArg.baseId.value;
			if (!_playableUnit.TryGetPlayableObject(value, out var target))
			{
				MJLog.LogError("未获取到对应节点对象，baseId: {0}", value, ELogModule.Playable);
			}
			else if (!(target is PlayableObjectSpawner baseSpawner) || !(target.tag == "dz"))
			{
				PlayableObjectSpawner playableObjectSpawner = null;
				MJLog.LogError("光线机关获取对象Tag错误，baseId: {0}，tag: {1}", value, target.tag, ELogModule.Playable);
			}
			else
			{
				RotateLightBaseItem rotateLightBaseItem = ClassManager.Get<RotateLightBaseItem>().Init(baseArg, baseSpawner);
				m_BaseItems.Add(rotateLightBaseItem.baseId, rotateLightBaseItem);
			}
		}
	}

	private void InitState()
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			switch (item.Value.tag)
			{
			case "dz":
				m_BaseStates.Add(item.Key, EBaseState.None);
				break;
			case "qiu":
				m_BallStates.Add(item.Key, EBallState.OutBase);
				break;
			case "sj":
				m_PointStates.Add(item.Key, EPointState.None);
				break;
			}
		}
		ApplyStartActiveBases();
		RefreshItemRotateIndexes();
		RegisterAllObjectInstanceCallbacks();
	}

	private void ApplyStartActiveBases()
	{
		foreach (KeyValuePair<int, RotateLightBaseItem> baseItem in m_BaseItems)
		{
			ApplyStartActiveBase(baseItem.Key);
		}
	}

	private void ApplyStartActiveBase(int baseId)
	{
		if (!m_BaseItems.TryGetValue(baseId, out var value))
		{
			MJLog.LogError("光线机关获取底座错误，baseId: {0}", baseId, ELogModule.Playable);
		}
		else
		{
			if (!value.startActive)
			{
				return;
			}
			m_BaseStates.set_Item(baseId, EBaseState.Active);
			if (!value.notOutBall && value.initBallId > 0)
			{
				if (m_BallStates.ContainsKey(value.initBallId))
				{
					SetBallState(value.initBallId, EBallState.InBase);
				}
				else
				{
					MJLog.LogError("旋转光线机关：初始激活底座{0}关联的球ID{1}不存在", baseId, value.initBallId, ELogModule.Playable);
				}
			}
			if (m_PointStates.ContainsKey(value.currentTargetId))
			{
				m_PointStates.get_Item(value.currentTargetId) |= EPointState.Light;
				if (TryGetEntity(value.currentTargetId, out var entity))
				{
					value.SetLightActive(active: true, entity);
				}
			}
			UpdateRelatedBaseLights(baseId, isActive: true);
		}
	}

	private void RefreshItemRotateIndexes()
	{
		foreach (KeyValuePair<int, RotateLightBaseItem> baseItem in m_BaseItems)
		{
			baseItem.Value.RefreshRotateTargetIndex(m_CorrectIdLists, m_CorrectResultMarks);
		}
	}

	public bool AnyBallHold()
	{
		foreach (KeyValuePair<int, EBallState> ballState in m_BallStates)
		{
			if (ballState.Value == EBallState.Hold)
			{
				return true;
			}
		}
		return false;
	}

	public EPointState GetPointState(int value)
	{
		if (!m_PointStates.TryGetValue(value, out var value2))
		{
			return EPointState.None;
		}
		return value2;
	}

	public bool AllPointIsActive(List<int> pointIds)
	{
		for (int i = 0; i < pointIds.Count; i++)
		{
			if (!m_PointStates.TryGetValue(pointIds.get_Item(i), out var value) || value == EPointState.None)
			{
				return false;
			}
		}
		return true;
	}

	public void ActiveAllPoint(List<int> pointIds)
	{
		pointIds.ForEach((int id) =>
		{
			m_PointStates.set_Item(id, EPointState.Active);
		});
	}

	public EBallState GetBallState(int ballId)
	{
		if (!m_BallStates.TryGetValue(ballId, out var value))
		{
			return EBallState.OutBase;
		}
		return value;
	}

	public void SetBaseRotate(int baseId, int offset)
	{
		if (m_BaseItems.TryGetValue(baseId, out var value))
		{
			value.RotateOffset(offset);
		}
	}

	public void SetBallState(int ballId, EBallState state)
	{
		m_BallStates.set_Item(ballId, state);
		if (TryGetEntity(ballId, out var entity))
		{
			entity.entity.SetVisible(state == EBallState.OutBase || state == EBallState.Hold);
		}
	}

	public int SetBaseState(int baseId, EBaseState state)
	{
		if (!m_BaseItems.TryGetValue(baseId, out var value))
		{
			MJLog.LogError("光线机关获取底座错误，baseId: {0}", baseId, ELogModule.Playable);
			return 0;
		}
		float num = -1f;
		int num2 = 0;
		EBallState eBallState = ((state != EBaseState.Active) ? EBallState.InBase : EBallState.Hold);
		foreach (KeyValuePair<int, EBallState> ballState in m_BallStates)
		{
			if (ballState.Value != eBallState)
			{
				continue;
			}
			if (!_playableUnit.TryGetPlayableObject(ballState.Key, out var target))
			{
				MJLog.LogError("光线机关获取球错误，ballId: {0}", ballState.Key, ELogModule.Playable);
				continue;
			}
			float num3 = Vector3.Distance(value.spawner.Pos, target.Pos);
			if (!(num > 0f) || !(num3 > num))
			{
				num2 = ballState.Key;
				num = num3;
			}
		}
		if (num2 == 0)
		{
			return value.currentTargetId;
		}
		m_BaseStates.set_Item(baseId, state);
		SetBallState(num2, (state == EBaseState.Active) ? EBallState.InBase : EBallState.Hold);
		if (state == EBaseState.Active)
		{
			ResetHoldBallFollowTarget(num2);
			m_PointStates.get_Item(value.currentTargetId) |= EPointState.Light;
		}
		else
		{
			SetHoldBallFollowTarget(num2);
			m_PointStates.get_Item(value.currentTargetId) &= ~EPointState.Light;
		}
		if (TryGetEntity(value.currentTargetId, out var entity))
		{
			value.SetLightActive(state == EBaseState.Active, entity);
		}
		UpdateRelatedBaseLights(baseId, state == EBaseState.Active);
		return value.currentTargetId;
	}

	public void SetBaseStateExternal(int baseId, EBaseState state)
	{
		if (!m_BaseItems.TryGetValue(baseId, out var value))
		{
			MJLog.LogError("光线机关获取底座错误，baseId: {0}", baseId, ELogModule.Playable);
			return;
		}
		m_BaseStates.set_Item(baseId, state);
		if (state == EBaseState.Active)
		{
			m_PointStates.get_Item(value.currentTargetId) |= EPointState.Light;
		}
		else
		{
			m_PointStates.get_Item(value.currentTargetId) &= ~EPointState.Light;
		}
		if (TryGetEntity(value.currentTargetId, out var entity))
		{
			value.SetLightActive(state == EBaseState.Active, entity);
		}
		UpdateRelatedBaseLights(baseId, state == EBaseState.Active);
	}

	private void RefreshPointStates()
	{
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		foreach (KeyValuePair<int, RotateLightBaseItem> baseItem in m_BaseItems)
		{
			if (m_BaseStates.get_Item(baseItem.Key) == EBaseState.Active)
			{
				hashSet.Add(baseItem.Value.currentTargetId);
			}
		}
		foreach (int key in m_PointStates.Keys)
		{
			if (hashSet.Contains(key))
			{
				m_PointStates.get_Item(key) |= EPointState.Light;
			}
			else
			{
				m_PointStates.get_Item(key) &= ~EPointState.Light;
			}
		}
		CollectionPool<HashSet<int>, int>.Release(hashSet);
	}

	public bool TryGetEntity(int objId, out EntityHandle entity)
	{
		if (!_playableUnit.TryGetPlayableObject(objId, out var target))
		{
			entity = null;
			MJLog.LogError("光线机关获取对象错误，objId: {0}", objId, ELogModule.Playable);
			return false;
		}
		return target.TryGetWorldEntity(out entity);
	}

	public RotateLightBaseItem GetBaseItem(int baseId)
	{
		if (!m_BaseItems.TryGetValue(baseId, out var value))
		{
			MJLog.LogError("光线机关获取底座对象错误，objId: {0}", baseId, ELogModule.Playable);
		}
		return value;
	}

	private void UpdateRelatedBaseLights(int changedBaseId, bool isActive)
	{
		foreach (KeyValuePair<int, RotateLightBaseItem> baseItem in m_BaseItems)
		{
			RotateLightBaseItem value = baseItem.Value;
			if (value.relatedBaseId != changedBaseId || value.relatedBaseId <= 0)
			{
				continue;
			}
			if (isActive)
			{
				if (m_BaseItems.TryGetValue(changedBaseId, out var value2))
				{
					Vector3 lineStartPos = value2.GetLineStartPos();
					value.SetLightTargetToRelatedBase(lineStartPos);
				}
				continue;
			}
			EntityHandle entity = null;
			if (value.currentTargetId > 0)
			{
				TryGetEntity(value.currentTargetId, out entity);
			}
			value.RevertLightFromRelatedBase(entity);
		}
	}

	public bool CheckNewResult(out int resultId)
	{
		for (int i = 0; i < m_CorrectResultMarks.Count; i++)
		{
			if (m_CorrectResultMarks.get_Item(i))
			{
				continue;
			}
			List<int> list = m_CorrectIdLists.get_Item(i);
			bool flag = true;
			foreach (int item in list)
			{
				if (m_PointStates.get_Item(item) == EPointState.None)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_CorrectResultMarks.set_Item(i, true);
				resultId = i;
				RefreshItemRotateIndexes();
				return true;
			}
		}
		resultId = -1;
		return false;
	}

	public void AddPointState(int rotateItemCurrentTargetId, EPointState state)
	{
		if (!m_PointStates.ContainsKey(rotateItemCurrentTargetId))
		{
			MJLog.LogError("光线机关获取接收点错误，objId: {0}", rotateItemCurrentTargetId, ELogModule.Playable);
		}
		else
		{
			m_PointStates.get_Item(rotateItemCurrentTargetId) |= state;
		}
	}

	public void RemovePointState(int rotateItemCurrentTargetId, EPointState state)
	{
		if (!m_PointStates.ContainsKey(rotateItemCurrentTargetId))
		{
			MJLog.LogError("光线机关获取接收点错误，objId: {0}", rotateItemCurrentTargetId, ELogModule.Playable);
		}
		else
		{
			m_PointStates.get_Item(rotateItemCurrentTargetId) &= ~state;
		}
	}

	public void RegisterAllObjectInstanceCallbacks()
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			item.Value.RegisterInstanceCreateCallback(OnObjectInstanceCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnObjectInstanceCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		PlayableObjectSpawner belongObject = instanceComp.belongObject;
		if (belongObject == null || (belongObject.tag != "qiu" && belongObject.tag != "dz" && belongObject.tag != "sj"))
		{
			return;
		}
		int id = belongObject.id;
		if (!belongObject.TryGetWorldEntity(out var entityHandle))
		{
			MJLog.LogError("光线机关实体创建错误，找不到对应entity，objId: {0}", id, ELogModule.Playable);
			return;
		}
		if (belongObject.tag == "qiu" || belongObject.tag == "dz")
		{
			RefreshInteract(id);
			if (belongObject.tag == "dz")
			{
				ApplyStartActiveBase(id);
			}
		}
		if (belongObject.tag == "qiu")
		{
			AzurWorld.AOI.SetNeedRefreshPos(belongObject.GetAoiItemSid(), needRefreshPos: true);
		}
		if (!(belongObject.tag == "sj") || !m_PointStates.TryGetValue(id, out var value) || value != EPointState.Light)
		{
			return;
		}
		foreach (KeyValuePair<int, EBaseState> baseState in m_BaseStates)
		{
			if (baseState.Value == EBaseState.Active)
			{
				RotateLightBaseItem baseItem = GetBaseItem(baseState.Key);
				if (baseItem.currentTargetId == id && !m_RotatingItems.ContainsKey(baseState.Key))
				{
					baseItem.SetLightActive(active: true, entityHandle);
				}
			}
		}
	}

	public void ExecHoldBall(int ballId)
	{
		SetBallState(ballId, EBallState.Hold);
		RefreshAllInteracts();
		if (TryGetEntity(ballId, out var entity))
		{
			RotateLightOpResult obj = new RotateLightOpResult
			{
				entityId = entity.GetData<AliveData>().entityId,
				ballId = ballId,
				baseId = 0,
				pointId = 0,
				newResultIndex = -1
			};
			OnHoldBall?.Invoke(obj);
			SetHoldBallFollowTarget(ballId);
		}
	}

	public void SetHoldBallFollowTarget(int ballId)
	{
		if (TryGetEntity(ballId, out var entity))
		{
			entity.entity.data.transform.gameObject.GetOrAddComponent<FollowTargetObject>()?.InitFollowTargetObject(EntityManager.ControllingEntity, "", useDoTweenFloat: true, new Vector3(0.6f, 1.1f, 0.5f), Vector3.zero, 0f, usingMainControlEntity: true);
		}
	}

	public void ResetHoldBallFollowTarget(int ballId)
	{
		if (TryGetEntity(ballId, out var entity))
		{
			entity.entity.data.transform.gameObject.GetOrAddComponent<FollowTargetObject>()?.Reset();
		}
	}

	public void ExecActiveBase(int baseId)
	{
		SetBaseState(baseId, EBaseState.Active);
		RotateLightBaseItem baseItem = GetBaseItem(baseId);
		if (baseItem != null)
		{
			int newResultIndex = -1;
			if (CheckNewResult(out var resultId))
			{
				newResultIndex = resultId;
			}
			RefreshAllInteracts();
			if (TryGetEntity(baseId, out var entity))
			{
				RotateLightOpResult obj = new RotateLightOpResult
				{
					entityId = entity.GetData<AliveData>().entityId,
					ballId = 0,
					baseId = baseId,
					pointId = baseItem.currentTargetId,
					newResultIndex = newResultIndex
				};
				OnActiveBase?.Invoke(obj);
			}
		}
	}

	public void ExecDisableBase(int baseId)
	{
		SetBaseState(baseId, EBaseState.None);
		RotateLightBaseItem baseItem = GetBaseItem(baseId);
		if (baseItem != null)
		{
			RefreshAllInteracts();
			if (TryGetEntity(baseId, out var entity))
			{
				RotateLightOpResult obj = new RotateLightOpResult
				{
					entityId = entity.GetData<AliveData>().entityId,
					ballId = 0,
					baseId = baseId,
					pointId = baseItem.currentTargetId,
					newResultIndex = -1
				};
				OnInactiveBase?.Invoke(obj);
			}
		}
	}

	public bool ExecStartRotate(int baseId, int dir)
	{
		RotateLightBaseItem baseItem = GetBaseItem(baseId);
		if (baseItem == null)
		{
			return false;
		}
		int currentTargetId = baseItem.currentTargetId;
		RemovePointState(baseItem.currentTargetId, EPointState.Light);
		baseItem.RotateOffset(dir);
		if (!TryGetEntity(baseItem.currentTargetId, out var entity))
		{
			return false;
		}
		if (!baseItem.ExecRotate(entity))
		{
			return false;
		}
		m_RotatingItems.set_Item(baseItem.baseId, baseItem);
		RefreshAllInteracts();
		if (!TryGetEntity(baseId, out var entity2))
		{
			return false;
		}
		RotateLightOpResult obj = new RotateLightOpResult
		{
			entityId = entity2.GetData<AliveData>().entityId,
			baseId = baseId,
			pointId = currentTargetId,
			newResultIndex = -1
		};
		OnRotateStart?.Invoke(obj);
		return true;
	}

	public void TickRotation(float deltaTime)
	{
		if (m_RotatingItems.Count < 1)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, RotateLightBaseItem> rotatingItem in m_RotatingItems)
		{
			if (rotatingItem.Value.RotateTick(deltaTime))
			{
				list.Add(rotatingItem.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			RotateLightBaseItem rotateItem = m_RotatingItems.get_Item(num);
			m_RotatingItems.Remove(num);
			OnRotateCompleteInternal(num, rotateItem);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private void OnRotateCompleteInternal(int baseId, RotateLightBaseItem rotateItem)
	{
		int entityId = -1;
		if (rotateItem.spawner.TryGetWorldEntity(out var entityHandle))
		{
			entityId = entityHandle.entity.data.entityId;
		}
		AddPointState(rotateItem.currentTargetId, EPointState.Light);
		int newResultIndex = -1;
		if (CheckNewResult(out var resultId))
		{
			newResultIndex = resultId;
		}
		RefreshAllInteracts();
		RotateLightOpResult obj = new RotateLightOpResult
		{
			entityId = entityId,
			ballId = 0,
			baseId = baseId,
			pointId = rotateItem.currentTargetId,
			newResultIndex = newResultIndex
		};
		OnRotateFinished?.Invoke(obj);
	}

	public void InitInteractData(InteractData holdBall, InteractData activeBase, InteractData disableBase, InteractData rotateLeft, InteractData rotateRight)
	{
		m_HoldBallInteractData = holdBall;
		m_ActiveBaseInteractData = activeBase;
		m_DisableBaseInteractData = disableBase;
		m_RotateLeftInteractData = rotateLeft;
		m_RotateRightInteractData = rotateRight;
		RefreshAllInteracts();
	}

	public void RefreshInteract(int objId)
	{
		if (!_playableUnit.TryGetPlayableObject(objId, out var target) || target == null)
		{
			return;
		}
		RemoveObjInteracts(objId, target);
		if (m_DisableInteractObjIds.Contains(objId))
		{
			return;
		}
		string tag = target.tag;
		if (!(tag == "qiu"))
		{
			if (tag == "dz")
			{
				RefreshBaseInteract(objId, target);
			}
		}
		else
		{
			RefreshBallInteract(objId, target);
		}
	}

	public void RefreshAllInteracts()
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			if (item.Value.tag == "qiu" || item.Value.tag == "dz")
			{
				RefreshInteract(item.Key);
			}
		}
	}

	private void RemoveObjInteracts(int objId, PlayableObjectBase obj)
	{
		if (obj.TryGetWorldEntity(out var entityHandle))
		{
			_ = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
			if (obj.tag == "qiu")
			{
				TryRemoveInteractByData(entityHandle, m_HoldBallInteractData);
			}
			else if (obj.tag == "dz")
			{
				TryRemoveInteractByData(entityHandle, m_ActiveBaseInteractData);
				TryRemoveInteractByData(entityHandle, m_DisableBaseInteractData);
				TryRemoveInteractByData(entityHandle, m_RotateLeftInteractData);
				TryRemoveInteractByData(entityHandle, m_RotateRightInteractData);
			}
		}
	}

	private void TryRemoveInteractByData(EntityHandle entityHandle, InteractData data)
	{
		if (data != null && data.id.value > 0)
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(entityHandle, data.id.value);
		}
	}

	private void RefreshBallInteract(int objId, PlayableObjectBase obj)
	{
		if (m_HoldBallInteractData != null && GetBallState(objId) == EBallState.OutBase && obj.TryGetWorldEntity(out var entityHandle))
		{
			_ = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
			AddInteractByData(entityHandle, m_HoldBallInteractData)?.SetInteractionAction(() =>
			{
				ExecHoldBall(objId);
			});
		}
	}

	private void RefreshBaseInteract(int objId, PlayableObjectBase obj)
	{
		if (!obj.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		_ = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
		bool flag = GetBaseState(objId) == EBaseState.Active;
		RotateLightBaseItem baseItem = GetBaseItem(objId);
		if (baseItem == null)
		{
			return;
		}
		if (!flag && !baseItem.notInBall)
		{
			if (AnyBallHold())
			{
				AddInteractByData(entityHandle, m_ActiveBaseInteractData)?.SetInteractionAction(() =>
				{
					ExecActiveBase(objId);
				});
			}
		}
		else
		{
			if (m_RotatingItems.ContainsKey(objId) || (baseItem.disableOnCompleted && baseItem.IsCompleted()))
			{
				return;
			}
			EBaseDirFlag baseRotateDir = GetBaseRotateDir(objId);
			if (baseRotateDir.HasFlag(EBaseDirFlag.Left))
			{
				AddInteractByData(entityHandle, m_RotateLeftInteractData)?.SetInteractionAction(() =>
				{
					ExecStartRotate(objId, -1);
				});
			}
			if (baseRotateDir.HasFlag(EBaseDirFlag.Right))
			{
				AddInteractByData(entityHandle, m_RotateRightInteractData)?.SetInteractionAction(() =>
				{
					ExecStartRotate(objId, 1);
				});
			}
			if (!baseItem.notOutBall)
			{
				AddInteractByData(entityHandle, m_DisableBaseInteractData)?.SetInteractionAction(() =>
				{
					ExecDisableBase(objId);
				});
			}
		}
	}

	private WorldInteractObject AddInteractByData(EntityHandle entityHandle, InteractData data)
	{
		if (data == null)
		{
			return null;
		}
		int value = data.id.value;
		if (value <= 0)
		{
			return null;
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, value);
		if (worldInteractObject == null)
		{
			return null;
		}
		WorldInteractData data2 = worldInteractObject.GetData();
		if (!string.IsNullOrEmpty(data.btnName.value))
		{
			TDWords data3 = TDWordsTable.GetData(data.btnName.value);
			if (data3 != null)
			{
				data2.SetLangString(data3.words);
			}
			else
			{
				data2.SetCustomBtnName(data.btnName.value);
			}
		}
		if (!string.IsNullOrEmpty(data.btnIcon.value))
		{
			data2.OverrideBtnIcon = data.btnIcon.value;
		}
		data2.playAnimation = data.playAnim.value;
		if (data.range.value > 0.01f)
		{
			worldInteractObject.UpdateCheckRange(data.range.value);
		}
		return worldInteractObject;
	}
}
