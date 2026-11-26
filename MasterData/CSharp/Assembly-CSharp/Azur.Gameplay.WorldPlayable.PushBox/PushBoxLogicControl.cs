using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxLogicControl
{
	private enum EBoxMoveState
	{
		Idle,
		Moving,
		Completed
	}

	private class ObstacleData
	{
		public Vector2Int gridPos;

		public EObstacleAnimState state;

		public bool CanMove()
		{
			if (state != EObstacleAnimState.Down)
			{
				return state == EObstacleAnimState.HitDown;
			}
			return true;
		}
	}

	private class BoxMoveData
	{
		public EBoxMoveState moveState;

		public Vector2Int moveDirection;

		public Vector3 currentPosition;

		public Vector3 targetPosition;

		public float moveTime;

		public Vector2Int currentGridPos;

		public Vector2Int nextGridPos;

		public int destination;

		public void Reset()
		{
			moveState = EBoxMoveState.Idle;
			moveDirection = Vector2Int.zero;
			currentPosition = Vector3.zero;
			targetPosition = Vector3.zero;
			moveTime = 0f;
			currentGridPos = new Vector2Int(-1, -1);
			nextGridPos = new Vector2Int(-1, -1);
			destination = -1;
		}
	}

	private class InteractCallbackWrapper
	{
		private readonly int m_PoId;

		private readonly PushBoxLogicControl m_Owner;

		public readonly EntityHandle interactionObj;

		public readonly int interactionId;

		public InteractCallbackWrapper(int poId, PushBoxLogicControl owner, EntityHandle interactionObj, int interactionId)
		{
			m_PoId = poId;
			m_Owner = owner;
			this.interactionObj = interactionObj;
			this.interactionId = interactionId;
		}

		public void OnInteractTriggered()
		{
			m_Owner.OnInteractEvent(m_PoId);
		}
	}

	private IPushBoxController m_Controller;

	private PushBoxCfgData m_InitData;

	private PlayableObjectBase m_Root;

	private List<PlayableObjectBase> m_PoBox;

	private List<PlayableObjectBase> m_PoObstacle;

	private List<PlayableObjectBase> m_PoDestination;

	private readonly List<BoxMoveData> m_BoxMoveDataCache = new List<BoxMoveData>();

	private readonly List<ObstacleData> m_ObstacleDataCache = new List<ObstacleData>();

	private readonly Dictionary<int, InteractCallbackWrapper> m_InteractCache = new Dictionary<int, InteractCallbackWrapper>();

	private Vector2 m_ActualRowSize;

	private Vector2 m_ActualColumnSize;

	private Vector2 m_ChessboardForward;

	private Vector2 m_ChessboardRight;

	public Action<int, EPbObjectType, int> onAnimStateChange;

	private EntityHandle GetHeroEntity => EntityManager.ControllingEntity;

	public void Init(IPushBoxController controller, PushBoxCfgData initData, PlayableObjectBase root, List<PlayableObjectBase> poBox, List<PlayableObjectBase> poObstacle, List<PlayableObjectBase> poDestination)
	{
		m_Controller = controller;
		m_InitData = initData;
		m_Root = root;
		m_PoBox = poBox;
		m_PoObstacle = poObstacle;
		m_PoDestination = poDestination;
		m_Root.UnregisterInstanceCreateCallback(OnRootCreated);
		m_Root.RegisterInstanceCreateCallback(OnRootCreated, invokeCallbackIfCreated: true);
		foreach (PlayableObjectBase item in poBox)
		{
			item.UnregisterInstanceCreateCallback(OnBoxCreated);
			item.RegisterInstanceCreateCallback(OnBoxCreated, invokeCallbackIfCreated: true);
			item.UnregisterInstanceDestroyCallback(OnBoxDestroyed);
			item.RegisterInstanceDestroyCallback(OnBoxDestroyed, invokeCallbackIfDestroyed: true);
		}
		foreach (PlayableObjectBase item2 in m_PoObstacle)
		{
			item2.UnregisterInstanceCreateCallback(OnObstacleCreated);
			item2.RegisterInstanceCreateCallback(OnObstacleCreated, invokeCallbackIfCreated: true);
			item2.UnregisterInstanceDestroyCallback(OnObstacleDestroyed);
			item2.RegisterInstanceDestroyCallback(OnObstacleDestroyed, invokeCallbackIfDestroyed: true);
		}
		foreach (PlayableObjectBase item3 in m_PoDestination)
		{
			item3.UnregisterInstanceCreateCallback(OnDestinationCreated);
			item3.RegisterInstanceCreateCallback(OnDestinationCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnBoxDestroyed(AzurUnitInstanceComponentBase obj)
	{
		RemoveInteract(obj.belongObject.id);
	}

	private void OnObstacleDestroyed(AzurUnitInstanceComponentBase obj)
	{
		RemoveInteract(obj.belongObject.id);
	}

	private void OnBoxCreated(AzurUnitInstanceComponentBase obj)
	{
		if (m_Controller.CurState < EPbState.Start)
		{
			if (obj.belongObject.TryGetWorldEntity(out var entityHandle))
			{
				AddInteract(obj.belongObject.id, m_InitData.boxInitInteractId, m_InitData.boxInitBtnName, entityHandle, isBox: true);
			}
		}
		else if (m_Controller.CurState == EPbState.Start)
		{
			int boxIndexByPoId = GetBoxIndexByPoId(obj.belongObject.id);
			if (boxIndexByPoId < 0 || m_BoxMoveDataCache.get_Item(boxIndexByPoId).moveState != EBoxMoveState.Completed)
			{
				if (obj.belongObject.TryGetWorldEntity(out var entityHandle2))
				{
					entityHandle2.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Add(OnEntityTakenDamage);
				}
				if (boxIndexByPoId >= 0)
				{
					onAnimStateChange?.Invoke(boxIndexByPoId, EPbObjectType.Box, 2);
				}
			}
		}
		else if (m_Controller.CurState == EPbState.Finished)
		{
			int boxIndexByPoId2 = GetBoxIndexByPoId(obj.belongObject.id);
			if (boxIndexByPoId2 < 0 || m_BoxMoveDataCache.get_Item(boxIndexByPoId2).moveState != EBoxMoveState.Completed)
			{
				PlaceBoxesToDestinations();
			}
		}
	}

	private void OnObstacleCreated(AzurUnitInstanceComponentBase obj)
	{
		if (!obj.belongObject.TryGetWorldEntity(out var entityHandle) || m_Controller.CurState != EPbState.Start)
		{
			return;
		}
		entityHandle.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Add(OnObstacleTakenDamage);
		int obstacleIndexByPoId = GetObstacleIndexByPoId(obj.belongObject.id);
		if (obstacleIndexByPoId < 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_BoxMoveDataCache.Count; i++)
		{
			BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(i);
			if (boxMoveData != null && boxMoveData.currentGridPos == m_ObstacleDataCache.get_Item(obstacleIndexByPoId).gridPos)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			AddInteract(obj.belongObject.id, m_InitData.obstacleInteractId, m_InitData.obstacleBtnName, entityHandle, isBox: false);
		}
	}

	private void OnRootCreated(AzurUnitInstanceComponentBase obj)
	{
		InitRootDir();
		InitializeGridSize();
		InitDataStructures();
		if (m_Controller.CurState == EPbState.Finished)
		{
			PlaceBoxesToDestinations();
		}
	}

	private void OnDestinationCreated(AzurUnitInstanceComponentBase obj)
	{
		if (m_Controller.CurState != EPbState.Start)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_PoDestination.Count; i++)
		{
			if (m_PoDestination.get_Item(i).id == obj.belongObject.id)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			onAnimStateChange?.Invoke(num, EPbObjectType.Destination, 1);
		}
	}

	private void InitRootDir()
	{
		if (m_Root.TryGetWorldEntity(out var entityHandle))
		{
			Vector3 forward = entityHandle.entity.transform.GetRawTransform().forward;
			forward.y = 0f;
			m_ChessboardForward = new Vector2(forward.x, forward.z).normalized;
			m_ChessboardRight = new Vector2(forward.z, 0f - forward.x).normalized;
		}
		else
		{
			MJLog.LogError("【推箱子】初始化时 无法获取根对象的世界实体！ 子对象id： {0}", m_Root.id);
		}
	}

	public void ResetAll()
	{
		CleanUp();
	}

	private void CleanUp()
	{
		RemoveBoxHitEvent();
		RemoveObstacleHitEvent();
		m_Root.UnregisterInstanceCreateCallback(OnRootCreated);
		foreach (BoxMoveData item in m_BoxMoveDataCache)
		{
			item?.Reset();
		}
		foreach (int item2 in new List<int>(m_InteractCache.Keys))
		{
			RemoveInteract(item2);
		}
		if (m_Controller.CurState != EPbState.Finished)
		{
			for (int i = 0; i < m_PoBox.Count; i++)
			{
				Vector2Int startPosition = m_InitData.boxDataList.get_Item(i).startPosition;
				Vector3 gridWorldPosition = GetGridWorldPosition(startPosition);
				SetBoxPosition(i, gridWorldPosition);
			}
		}
	}

	private void InitDataStructures()
	{
		int count = m_PoBox.Count;
		int count2 = m_PoObstacle.Count;
		m_BoxMoveDataCache.Clear();
		m_ObstacleDataCache.Clear();
		for (int i = 0; i < count; i++)
		{
			Vector2Int startPosition = m_InitData.boxDataList.get_Item(i).startPosition;
			BoxMoveData item = new BoxMoveData
			{
				currentGridPos = startPosition,
				nextGridPos = startPosition
			};
			m_BoxMoveDataCache.Add(item);
		}
		for (int j = 0; j < count2; j++)
		{
			PushBoxCfgData.ObstacleData obstacleData = m_InitData.obstacleDataList.get_Item(j);
			EObstacleAnimState state = ((!obstacleData.initOpen) ? EObstacleAnimState.Up : EObstacleAnimState.Down);
			m_ObstacleDataCache.Add(new ObstacleData
			{
				gridPos = obstacleData.position,
				state = state
			});
		}
	}

	private Vector3 GetPlayObjWorldPos(PlayableObjectBase po)
	{
		if (po.TryGetWorldEntity(out var entityHandle))
		{
			return entityHandle.entity.transform.GetRawTransform().position;
		}
		return po.GetWorldPosition();
	}

	private void InitializeGridSize()
	{
		m_ActualRowSize = new Vector2(m_ChessboardForward.x * m_InitData.rowSize, m_ChessboardForward.y * m_InitData.rowSize);
		m_ActualColumnSize = new Vector2(m_ChessboardRight.x * m_InitData.columnSize, m_ChessboardRight.y * m_InitData.columnSize);
		float num = Mathf.Abs(m_ActualRowSize.magnitude - m_InitData.rowSize) / m_InitData.rowSize;
		float num2 = Mathf.Abs(m_ActualColumnSize.magnitude - m_InitData.columnSize) / m_InitData.columnSize;
		if (num > 0.1f || num2 > 0.1f)
		{
			MJLog.LogError("【推箱子】计算出的格子尺寸与配置值差距过大！计算值 rowSize:{0} columnSize:{1} 配置值 rowSize:{2} columnSize:{3} 差异 row:{4}% col:{5}%", m_ActualRowSize.magnitude, m_ActualColumnSize.magnitude, m_InitData.rowSize, m_InitData.columnSize, num * 100f, num2 * 100f, ELogModule.Playable);
		}
	}

	private void SetBoxPosition(int boxIndex, Vector3 newPosition)
	{
		if (boxIndex >= 0 && boxIndex < m_PoBox.Count)
		{
			PlayableObjectBase playableObjectBase = m_PoBox.get_Item(boxIndex);
			if (playableObjectBase.TryGetWorldEntity(out var entityHandle))
			{
				Vector3 playObjWorldPos = GetPlayObjWorldPos(playableObjectBase);
				playObjWorldPos.x = newPosition.x;
				playObjWorldPos.z = newPosition.z;
				entityHandle.entity.transform.GetRawTransform().position = playObjWorldPos;
			}
		}
	}

	private Vector3 GetGridWorldPosition(Vector2Int gridPos)
	{
		Vector3 playObjWorldPos = GetPlayObjWorldPos(m_Root);
		return new Vector3(playObjWorldPos.x + (float)gridPos.x * m_ActualRowSize.x + (float)gridPos.y * m_ActualColumnSize.x, playObjWorldPos.y, playObjWorldPos.z + (float)gridPos.x * m_ActualRowSize.y + (float)gridPos.y * m_ActualColumnSize.y);
	}

	private Vector2Int JudgeDirection(Vector3 boxPos)
	{
		Vector3 position = GetHeroEntity.GetEntity<AliveEntity>().transform.position;
		return CalculatePushDirection(boxPos, position);
	}

	private Vector2Int CalculatePushDirection(Vector3 boxPos, Vector3 heroPos)
	{
		Vector3 vector = boxPos - heroPos;
		vector.y = 0f;
		vector.Normalize();
		Vector2 lhs = new Vector2(vector.x, vector.z);
		float num = Vector2.Dot(lhs, m_ChessboardForward);
		float num2 = Vector2.Dot(lhs, m_ChessboardRight);
		float num3 = Mathf.Abs(num);
		float num4 = Mathf.Abs(num2);
		Vector2Int zero = Vector2Int.zero;
		if (num3 > num4)
		{
			zero.x = ((num > 0f) ? 1 : (-1));
			zero.y = 0;
		}
		else
		{
			zero.x = 0;
			zero.y = ((num2 > 0f) ? 1 : (-1));
		}
		return zero;
	}

	private bool IsDirectionMovable(int boxIndex, Vector2Int dir)
	{
		Vector2Int gridPos = GetBoxGridPosition(boxIndex) + dir;
		return IsGridEmpty(gridPos);
	}

	private void OnBoxMovable(int poId, int boxIndex, Vector2Int direction)
	{
		StartBoxMove(poId, boxIndex, direction);
		EBoxAnimState arg = DirectionToAnimState(direction);
		onAnimStateChange?.Invoke(boxIndex, EPbObjectType.Box, (int)arg);
	}

	private void OnBoxNotMovable(int poId, int boxIndex, Vector2Int direction)
	{
		onAnimStateChange?.Invoke(boxIndex, EPbObjectType.Box, 9);
	}

	private EBoxAnimState DirectionToAnimState(Vector2Int direction)
	{
		if (direction.x == 1)
		{
			return EBoxAnimState.MoveRight;
		}
		if (direction.x == -1)
		{
			return EBoxAnimState.MoveLeft;
		}
		if (direction.y == 1)
		{
			return EBoxAnimState.MoveBack;
		}
		if (direction.y == -1)
		{
			return EBoxAnimState.MoveForward;
		}
		return EBoxAnimState.Float;
	}

	private void StartBoxMove(int poId, int boxIndex, Vector2Int direction)
	{
		BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(boxIndex);
		if (boxMoveData == null || boxMoveData.moveState != EBoxMoveState.Moving)
		{
			Vector2Int boxGridPosition = GetBoxGridPosition(boxIndex);
			Vector2Int vector2Int = boxGridPosition + direction;
			if (!CanMoveToGrid(vector2Int, boxIndex))
			{
				OnBoxNotMovable(poId, boxIndex, direction);
				return;
			}
			boxMoveData.moveState = EBoxMoveState.Moving;
			boxMoveData.moveDirection = direction;
			boxMoveData.moveTime = 0f;
			boxMoveData.currentGridPos = boxGridPosition;
			boxMoveData.currentPosition = GetGridWorldPosition(boxGridPosition);
			boxMoveData.nextGridPos = vector2Int;
			boxMoveData.targetPosition = GetGridWorldPosition(vector2Int);
		}
	}

	public void UpdateMovingBoxes(float deltaTime)
	{
		for (int i = 0; i < m_BoxMoveDataCache.Count; i++)
		{
			BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(i);
			if (boxMoveData == null || boxMoveData.moveState != EBoxMoveState.Moving)
			{
				continue;
			}
			int id = m_PoBox.get_Item(i).id;
			boxMoveData.moveTime += deltaTime;
			float a = GetBoxMoveSpeed(boxMoveData.moveTime) * deltaTime;
			Vector3 vector = boxMoveData.targetPosition - boxMoveData.currentPosition;
			vector.y = 0f;
			if (vector.sqrMagnitude < 0.0001f)
			{
				OnReachTargetGrid(id, i, boxMoveData);
				continue;
			}
			Vector3 normalized = vector.normalized;
			float magnitude = vector.magnitude;
			float num = Mathf.Min(a, magnitude);
			Vector3 currentPosition = boxMoveData.currentPosition;
			currentPosition.x += normalized.x * num;
			currentPosition.z += normalized.z * num;
			boxMoveData.currentPosition = currentPosition;
			SetBoxPosition(i, currentPosition);
			if (num >= magnitude - 0.001f)
			{
				boxMoveData.currentPosition = boxMoveData.targetPosition;
				SetBoxPosition(i, boxMoveData.targetPosition);
				OnReachTargetGrid(id, i, boxMoveData);
			}
		}
	}

	private void OnReachTargetGrid(int poId, int boxIndex, BoxMoveData moveData)
	{
		moveData.currentGridPos = moveData.nextGridPos;
		UpdateObstacleInteractByBoxPosition();
		Vector2Int vector2Int = moveData.currentGridPos + moveData.moveDirection;
		if (CanMoveToGrid(vector2Int, boxIndex))
		{
			moveData.nextGridPos = vector2Int;
			moveData.targetPosition = GetGridWorldPosition(vector2Int);
		}
		else
		{
			StopBoxMove(poId, boxIndex);
		}
	}

	private void StopBoxMove(int poId, int boxIndex)
	{
		BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(boxIndex);
		if (boxMoveData != null)
		{
			boxMoveData.moveState = EBoxMoveState.Idle;
			UpdateObstacleInteractByBoxPosition();
			if (CheckStopOnDestination(poId, boxIndex, boxMoveData))
			{
				CheckWinCondition();
			}
			else
			{
				onAnimStateChange?.Invoke(boxIndex, EPbObjectType.Box, 7);
			}
		}
	}

	private float GetBoxMoveSpeed(float time)
	{
		if (m_InitData.boxMoveSpeedCurve == null)
		{
			return m_InitData.boxMoveSpeed;
		}
		return ((time >= m_InitData.boxMoveSpeedCurve.keys[m_InitData.boxMoveSpeedCurve.length - 1].time) ? m_InitData.boxMoveSpeedCurve.keys[m_InitData.boxMoveSpeedCurve.length - 1].value : m_InitData.boxMoveSpeedCurve.Evaluate(time)) * m_InitData.boxMoveSpeed;
	}

	private bool CheckStopOnDestination(int poId, int boxIndex, BoxMoveData moveData)
	{
		int gridObjectId = GetGridObjectId(moveData.currentGridPos);
		List<int> boxAvailableDestinations = GetBoxAvailableDestinations(boxIndex);
		bool flag = false;
		foreach (int item in boxAvailableDestinations)
		{
			if (item == gridObjectId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		moveData.destination = gridObjectId;
		moveData.moveState = EBoxMoveState.Completed;
		RemoveInteract(poId);
		onAnimStateChange?.Invoke(boxIndex, EPbObjectType.Box, 8);
		m_Controller.ArriveDestination();
		return true;
	}

	private int GetGridObjectId(Vector2Int grid)
	{
		foreach (PushBoxCfgData.DestinationData destinationData in m_InitData.destinationDataList)
		{
			if (destinationData.position == grid)
			{
				return destinationData.objId;
			}
		}
		return -1;
	}

	private List<int> GetBoxAvailableDestinations(int boxIndex)
	{
		if (boxIndex < 0 || boxIndex >= m_InitData.boxDataList.Count)
		{
			return null;
		}
		return m_InitData.boxDataList.get_Item(boxIndex).destinationId;
	}

	private int GetBoxIndexByPoId(int poId)
	{
		for (int i = 0; i < m_PoBox.Count; i++)
		{
			if (m_PoBox.get_Item(i).id == poId)
			{
				return i;
			}
		}
		return -1;
	}

	private void CheckWinCondition()
	{
		bool flag = true;
		foreach (BoxMoveData item in m_BoxMoveDataCache)
		{
			if (item.destination == 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			m_Controller.OnSuccess();
		}
	}

	public void OnGameSuccess()
	{
		foreach (PlayableObjectBase item in m_PoBox)
		{
			RemoveInteract(item.id);
		}
		foreach (PlayableObjectBase item2 in m_PoObstacle)
		{
			int id = item2.id;
			RemoveInteract(id);
		}
		RemoveBoxHitEvent();
		RemoveObstacleHitEvent();
	}

	public void PlaceBoxesToDestinations()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < m_BoxMoveDataCache.Count; i++)
		{
			List<int> destinationId = m_InitData.boxDataList.get_Item(i).destinationId;
			if (destinationId == null || destinationId.Count == 0)
			{
				continue;
			}
			Vector2Int vector2Int = Vector2Int.zero;
			int num = -1;
			bool flag = false;
			foreach (PushBoxCfgData.DestinationData destinationData in m_InitData.destinationDataList)
			{
				if (list.Contains(destinationData.objId))
				{
					continue;
				}
				foreach (int item in destinationId)
				{
					if (destinationData.objId == item)
					{
						vector2Int = destinationData.position;
						num = item;
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				list.Add(num);
				BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(i);
				boxMoveData.currentGridPos = vector2Int;
				boxMoveData.nextGridPos = vector2Int;
				boxMoveData.moveState = EBoxMoveState.Completed;
				boxMoveData.destination = num;
				SetBoxPosition(i, boxMoveData.targetPosition = (boxMoveData.currentPosition = GetGridWorldPosition(vector2Int)));
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void UpdateObstacleInteractByBoxPosition()
	{
		for (int i = 0; i < m_ObstacleDataCache.Count; i++)
		{
			ObstacleData obstacleData = m_ObstacleDataCache.get_Item(i);
			int id = m_PoObstacle.get_Item(i).id;
			bool flag = false;
			for (int j = 0; j < m_BoxMoveDataCache.Count; j++)
			{
				BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(j);
				if (boxMoveData != null && boxMoveData.currentGridPos == obstacleData.gridPos)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				RemoveInteract(id);
			}
			else
			{
				InitObstacleInteractForSingle(id);
			}
		}
	}

	private Vector2Int GetBoxGridPosition(int boxIndex)
	{
		if (boxIndex < 0 || boxIndex >= m_PoBox.Count)
		{
			return Vector2Int.zero;
		}
		return m_BoxMoveDataCache.get_Item(boxIndex)?.currentGridPos ?? Vector2Int.zero;
	}

	private bool CanMoveToGrid(Vector2Int gridPos, int boxIndex)
	{
		if (!IsGridValid(gridPos))
		{
			return false;
		}
		for (int i = 0; i < m_BoxMoveDataCache.Count; i++)
		{
			if (boxIndex != i)
			{
				BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(i);
				if (boxMoveData.currentGridPos == gridPos || boxMoveData.nextGridPos == gridPos)
				{
					return false;
				}
			}
		}
		foreach (ObstacleData item in m_ObstacleDataCache)
		{
			if (item.gridPos == gridPos && !item.CanMove())
			{
				return false;
			}
		}
		return true;
	}

	private bool IsGridEmpty(Vector2Int gridPos)
	{
		if (!IsGridValid(gridPos))
		{
			return false;
		}
		if (GridInvalid(gridPos))
		{
			return false;
		}
		return true;
	}

	private bool GridInvalid(Vector2Int gridPos)
	{
		foreach (BoxMoveData item in m_BoxMoveDataCache)
		{
			if (item.currentGridPos == gridPos || item.nextGridPos == gridPos)
			{
				return true;
			}
		}
		foreach (ObstacleData item2 in m_ObstacleDataCache)
		{
			if (item2.gridPos == gridPos && !item2.CanMove())
			{
				return true;
			}
		}
		return false;
	}

	private bool IsGridValid(Vector2Int gridPos)
	{
		if (gridPos.x < 0 || gridPos.x >= m_InitData.maxRowCount)
		{
			return false;
		}
		if (gridPos.y < 0 || gridPos.y >= m_InitData.maxColumnCount)
		{
			return false;
		}
		if (gridPos.x < m_InitData.chessboardGrid.Count && gridPos.y < m_InitData.chessboardGrid.get_Item(gridPos.x).Count)
		{
			return m_InitData.chessboardGrid.get_Item(gridPos.x).get_Item(gridPos.y);
		}
		return false;
	}

	private void OnEntityTakenDamage(DamageRecord record)
	{
		if (m_Controller.CurState >= EPbState.Finished || record.attacker.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		WorldItemEntity entity = record.TargetEntity.GetEntity<WorldItemEntity>();
		if (entity == null)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < m_PoBox.Count; i++)
		{
			if (m_PoBox.get_Item(i).TryGetWorldEntity(out var entityHandle) && entityHandle.GetEntity<WorldItemEntity>() == entity)
			{
				num = m_PoBox.get_Item(i).id;
				num2 = i;
				break;
			}
		}
		if (num < 0)
		{
			return;
		}
		BoxMoveData boxMoveData = m_BoxMoveDataCache.get_Item(num2);
		if (boxMoveData.moveState != EBoxMoveState.Completed && (boxMoveData == null || boxMoveData.moveState != EBoxMoveState.Moving))
		{
			Vector3 playObjWorldPos = GetPlayObjWorldPos(m_PoBox.get_Item(num2));
			Vector2Int vector2Int = JudgeDirection(playObjWorldPos);
			if (IsDirectionMovable(num2, vector2Int))
			{
				OnBoxMovable(num, num2, vector2Int);
			}
			else
			{
				OnBoxNotMovable(num, num2, vector2Int);
			}
		}
	}

	private void OnObstacleTakenDamage(DamageRecord record)
	{
		if (record.attacker.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		WorldItemEntity entity = record.TargetEntity.GetEntity<WorldItemEntity>();
		if (entity == null)
		{
			return;
		}
		for (int i = 0; i < m_PoObstacle.Count; i++)
		{
			if (m_PoObstacle.get_Item(i).TryGetWorldEntity(out var entityHandle) && entityHandle.GetEntity<WorldItemEntity>() == entity)
			{
				CheckObstacleAerialAttack(m_PoObstacle.get_Item(i).id, i, record);
				break;
			}
		}
	}

	private void CheckObstacleAerialAttack(int obstaclePoId, int obstacleIndex, DamageRecord record)
	{
		if (GetHeroEntity.GetEntity<AliveEntity>().data.skillProperty.GetSlotBySkillID(record.dmgSkillId) != 301 || m_ObstacleDataCache.get_Item(obstacleIndex).state != EObstacleAnimState.Up)
		{
			return;
		}
		Vector3 position = GetHeroEntity.GetEntity<AliveEntity>().transform.position;
		Vector3 playObjWorldPos = GetPlayObjWorldPos(m_PoObstacle.get_Item(obstacleIndex));
		if (!(position.y - playObjWorldPos.y <= 0f))
		{
			Vector3 vector = position - playObjWorldPos;
			vector.y = 0f;
			Vector2 lhs = new Vector2(vector.x, vector.z);
			float num = Mathf.Abs(Vector2.Dot(lhs, m_ChessboardRight));
			float num2 = Mathf.Abs(Vector2.Dot(lhs, m_ChessboardForward));
			if (!(num > m_ActualColumnSize.magnitude * 0.5f) && !(num2 > m_ActualRowSize.magnitude * 0.5f))
			{
				TriggerObstacleByAerialAttack(obstaclePoId, obstacleIndex);
			}
		}
	}

	private void TriggerObstacleByAerialAttack(int poId, int obstacleIndex)
	{
		RemoveInteract(poId);
		onAnimStateChange?.Invoke(obstacleIndex, EPbObjectType.Obstacle, 3);
	}

	private void InitBoxHitEvent()
	{
		foreach (PlayableObjectBase item in m_PoBox)
		{
			if (item.TryGetWorldEntity(out var entityHandle))
			{
				entityHandle.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Add(OnEntityTakenDamage);
			}
		}
	}

	private void RemoveBoxHitEvent()
	{
		foreach (PlayableObjectBase item in m_PoBox)
		{
			if (item.TryGetWorldEntity(out var entityHandle))
			{
				entityHandle.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Remove(OnEntityTakenDamage);
			}
		}
	}

	private void InitObstacleHitEvent()
	{
		foreach (PlayableObjectBase item in m_PoObstacle)
		{
			if (item.TryGetWorldEntity(out var entityHandle))
			{
				entityHandle.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Add(OnObstacleTakenDamage);
			}
		}
	}

	private void RemoveObstacleHitEvent()
	{
		foreach (PlayableObjectBase item in m_PoObstacle)
		{
			if (item.TryGetWorldEntity(out var entityHandle))
			{
				entityHandle.GetEntity<WorldItemEntity>().handler.onCommonDamageRecordHandler.Remove(OnObstacleTakenDamage);
			}
		}
	}

	private void OnInteractEvent(int poId)
	{
		if (IsBoxObject(poId))
		{
			if (m_Controller.CurState == EPbState.Idle)
			{
				OnBoxInteractIdle();
			}
			else if (m_Controller.CurState == EPbState.Start)
			{
				OnBoxInteractStart(poId);
			}
		}
		else if (IsObstacleObject(poId))
		{
			OnObstacleInteract(poId);
		}
	}

	private bool IsBoxObject(int poId)
	{
		foreach (PlayableObjectBase item in m_PoBox)
		{
			if (item.id == poId)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsObstacleObject(int poId)
	{
		foreach (PlayableObjectBase item in m_PoObstacle)
		{
			if (item.id == poId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnBoxInteractIdle()
	{
		PlayableUnit playableUnit = m_Controller?.playableUnit;
		if (playableUnit != null && !playableUnit.isRunning)
		{
			AzurWorld.PlayableUnitMgr.TryStartPlayableWithInterruptConfirm(playableUnit, null);
		}
	}

	public void OnStartPlay()
	{
		foreach (PlayableObjectBase item in m_PoBox)
		{
			int id = item.id;
			RemoveInteract(id);
		}
		InitBoxHitEvent();
		InitObstacleHitEvent();
		InitObstacleInteract();
		for (int i = 0; i < m_PoDestination.Count; i++)
		{
			onAnimStateChange?.Invoke(i, EPbObjectType.Destination, 1);
		}
		for (int j = 0; j < m_PoBox.Count; j++)
		{
			onAnimStateChange?.Invoke(j, EPbObjectType.Box, 2);
		}
	}

	private void OnBoxInteractStart(int poId)
	{
		int boxIndexByPoId = GetBoxIndexByPoId(poId);
		if (boxIndexByPoId >= 0)
		{
			Vector3 playObjWorldPos = GetPlayObjWorldPos(m_PoBox.get_Item(boxIndexByPoId));
			Vector2Int vector2Int = JudgeDirection(playObjWorldPos);
			if (IsDirectionMovable(boxIndexByPoId, vector2Int))
			{
				OnBoxMovable(poId, boxIndexByPoId, vector2Int);
			}
			else
			{
				OnBoxNotMovable(poId, boxIndexByPoId, vector2Int);
			}
		}
	}

	private void OnObstacleInteract(int poId)
	{
		int obstacleIndexByPoId = GetObstacleIndexByPoId(poId);
		if (obstacleIndexByPoId >= 0)
		{
			EObstacleAnimState arg;
			switch (m_ObstacleDataCache.get_Item(obstacleIndexByPoId).state)
			{
			case EObstacleAnimState.Down:
			case EObstacleAnimState.HitDown:
				arg = EObstacleAnimState.Up;
				break;
			case EObstacleAnimState.Up:
				arg = EObstacleAnimState.Down;
				break;
			default:
				return;
			}
			m_ObstacleDataCache.get_Item(obstacleIndexByPoId).state = EObstacleAnimState.None;
			RemoveInteract(poId);
			onAnimStateChange?.Invoke(obstacleIndexByPoId, EPbObjectType.Obstacle, (int)arg);
		}
	}

	private int GetObstacleIndexByPoId(int poId)
	{
		for (int i = 0; i < m_PoObstacle.Count; i++)
		{
			if (m_PoObstacle.get_Item(i).id == poId)
			{
				return i;
			}
		}
		return -1;
	}

	public void OnObstacleAnimStateChanged(int obstacleIndex, EObstacleAnimState state)
	{
		if (m_Controller.CurState == EPbState.Start)
		{
			int id = m_PoObstacle.get_Item(obstacleIndex).id;
			m_ObstacleDataCache.get_Item(obstacleIndex).state = state;
			InitObstacleInteractForSingle(id);
		}
	}

	private void InitObstacleInteractForSingle(int poId)
	{
		for (int i = 0; i < m_PoObstacle.Count; i++)
		{
			PlayableObjectBase playableObjectBase = m_PoObstacle.get_Item(i);
			if (playableObjectBase.id == poId && playableObjectBase.TryGetWorldEntity(out var entityHandle))
			{
				AddInteract(poId, m_InitData.obstacleInteractId, m_InitData.obstacleBtnName, entityHandle, isBox: false);
				break;
			}
		}
	}

	private void InitObstacleInteract()
	{
		for (int i = 0; i < m_PoObstacle.Count; i++)
		{
			PlayableObjectBase playableObjectBase = m_PoObstacle.get_Item(i);
			if (playableObjectBase.TryGetWorldEntity(out var entityHandle))
			{
				AddInteract(playableObjectBase.id, m_InitData.obstacleInteractId, m_InitData.obstacleBtnName, entityHandle, isBox: false);
			}
		}
	}

	private void AddInteract(int poId, int interactionId, string btnName, EntityHandle interactEntity, bool isBox)
	{
		if (m_InteractCache.ContainsKey(poId))
		{
			return;
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(interactEntity, interactionId);
		WorldInteractData data = worldInteractObject.GetData();
		if (!string.IsNullOrEmpty(btnName))
		{
			TDWords data2 = TDWordsTable.GetData(btnName);
			if (data2 != null)
			{
				data.SetLangString(data2.words);
			}
			else
			{
				data.SetCustomBtnName(btnName);
			}
		}
		if (!worldInteractObject.HasInteractionAction)
		{
			InteractCallbackWrapper interactCallbackWrapper = new InteractCallbackWrapper(poId, this, interactEntity, interactionId);
			worldInteractObject.SetInteractionAction(interactCallbackWrapper.OnInteractTriggered);
			m_InteractCache.set_Item(poId, interactCallbackWrapper);
		}
	}

	private void RemoveInteract(int poId)
	{
		if (m_InteractCache.TryGetValue(poId, out var value))
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(value.interactionObj, value.interactionId);
			m_InteractCache.Remove(poId);
		}
	}

	public void UpdateBoxMoveInteract()
	{
		for (int i = 0; i < m_PoBox.Count; i++)
		{
			if (m_BoxMoveDataCache.get_Item(i).moveState == EBoxMoveState.Completed)
			{
				continue;
			}
			Vector3 playObjWorldPos = GetPlayObjWorldPos(m_PoBox.get_Item(i));
			PlayableObjectBase playableObjectBase = m_PoBox.get_Item(i);
			Vector2Int dir = JudgeDirection(playObjWorldPos);
			if (IsDirectionMovable(i, dir))
			{
				if (playableObjectBase.TryGetWorldEntity(out var entityHandle))
				{
					AddInteract(playableObjectBase.id, m_InitData.boxMoveInteractId, m_InitData.boxMoveBtnName, entityHandle, isBox: false);
				}
			}
			else
			{
				RemoveInteract(playableObjectBase.id);
			}
		}
	}
}
