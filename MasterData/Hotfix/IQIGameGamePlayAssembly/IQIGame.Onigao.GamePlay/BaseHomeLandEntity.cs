using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BaseHomeLandEntity : THomeLandReusableEntity
{
	protected HomeLandPresentationEntity _presentationEntity;

	public bool isDirty;

	public CfgHomeLandEntity cfgHomeLandEntity;

	private bool _ownsMeshOccupancy;

	public override uint MaxStore => 20u;

	public override int Height { get; }

	public override int Floor => homeLandEntityData.floor;

	public override HomeLandEntityDirection Direction => entityDirection;

	public HomeLandPresentationEntity PresentationEntity
	{
		get
		{
			return _presentationEntity;
		}
		protected set
		{
			_presentationEntity = value;
		}
	}

	public override HomeLandTransformAgent transform => null;

	public virtual bool isSuccessfullyLoaded => _presentationEntity?.IsLoaded ?? false;

	public override int id => homeLandEntityData?.id ?? 0;

	public override int mcid { get; }

	public override string name { get; }

	public override Vector3 unityPosOfData
	{
		get
		{
			if (homeLandEntityData != null)
			{
				return GetCenterPos();
			}
			return Vector3.zero;
		}
	}

	public Vector2Int meshPosOfData => homeLandEntityData.position;

	public Vector2Int entitySize => homeLandEntityData.size;

	public int OccupancyLayer => homeLandEntityData?.occupancyLayer ?? 0;

	public Vector2Int entityMeshPos { get; protected set; }

	public HomeLandEntityDirection entityDirection { get; protected set; }

	public Vector2 centerMeshPos => new Vector2((float)entityMeshPos.x + (float)entitySize.x / 2f, (float)entityMeshPos.y + (float)entitySize.y / 2f);

	public HomeLandEntityData homeLandEntityData { get; protected set; }

	public bool posValid { get; protected set; }

	public bool inScene { get; protected set; }

	public bool canInteract { get; protected set; }

	public virtual bool canEdit => true;

	public override EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.HomeLandEntity;
	}

	protected virtual void Init(HomeLandEntityData homeLandEntityData)
	{
		this.homeLandEntityData = homeLandEntityData;
		this.homeLandEntityData.occupancyLayer = TestHomeLandData.GetOccupancyLayer(this.homeLandEntityData.type);
		canInteract = false;
	}

	protected virtual void OnEntityCreate()
	{
		EntityAddComponents();
		_presentationEntity = ClassPool.Get<HomeLandPresentationEntity>();
		_presentationEntity.Init(this);
		entityMeshPos = homeLandEntityData.position;
		entityDirection = homeLandEntityData.direction;
	}

	public virtual async UniTask LoadAndInstantiate()
	{
		if (_presentationEntity == null)
		{
			_presentationEntity = ClassPool.Get<HomeLandPresentationEntity>();
			_presentationEntity.Init(this);
		}
		await _presentationEntity.LoadAndInstantiate();
	}

	protected virtual void ClearPosState()
	{
		if (homeLandEntityData != null && _ownsMeshOccupancy)
		{
			SetMeshPosState(MeshUnitState.Empty);
		}
	}

	protected void TryHideEntity()
	{
		if (_presentationEntity != null)
		{
			ClassPool.PutAutoType(_presentationEntity);
			_presentationEntity = null;
		}
	}

	public override void OnPoolReset()
	{
		TryHideEntity();
		entityMeshPos = Vector2Int.zero;
		entityDirection = HomeLandEntityDirection.Up;
		if (homeLandEntityData != null)
		{
			ClearPosState();
			ClassPool.PutAutoType(homeLandEntityData);
			homeLandEntityData = null;
		}
		isDirty = false;
		posValid = false;
		inScene = false;
		canInteract = false;
		_ownsMeshOccupancy = false;
	}

	protected override void OnDispose()
	{
	}

	public virtual void EntityAddComponents()
	{
		if (canInteract)
		{
			AddComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
		}
	}

	public override void Free()
	{
		TryHideEntity();
		base.Free();
	}

	public virtual void MoveTarget(Vector3 targetPos)
	{
		if (!(targetPos == unityPosOfData) && HomeLandUtils.CheckWorldPosValid(targetPos))
		{
			Vector2Int meshPos = new Vector2Int(Mathf.RoundToInt((targetPos.x - unityPosOfData.x) / HomelandConstant.UnitSize), Mathf.RoundToInt((targetPos.z - unityPosOfData.z) / HomelandConstant.UnitSize));
			LogicMove(meshPos);
			CheckTempPosValid();
		}
	}

	public virtual void LogicMove(Vector2Int meshPos)
	{
		if (!(meshPos == Vector2Int.zero))
		{
			entityMeshPos += meshPos;
			entityMeshPos = DealPosBound(entityMeshPos);
			isDirty = true;
			_presentationEntity?.UpdatePosition();
		}
	}

	public void RotateTarget()
	{
		Rotate(centerMeshPos);
	}

	public virtual void Rotate(Vector2 pivotPoint)
	{
		entityDirection = (HomeLandEntityDirection)((int)(entityDirection + 1) % 4);
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(entitySize.x, entitySize.y, entityDirection);
		Vector2Int vector2Int = HomeLandUtils.RotatePointAroundPivot(entityMeshPos, pivotPoint);
		entityMeshPos = new Vector2Int(vector2Int.x, vector2Int.y - rotatedEntitySize.Item2);
		entityMeshPos = DealPosBound(entityMeshPos);
		isDirty = true;
		CheckTempPosValid();
		_presentationEntity?.UpdatePosition();
	}

	public virtual bool CheckTempPosValid()
	{
		if (homeLandEntityData == null)
		{
			SetEntityPosState(valid: false);
			return false;
		}
		if (OccupancyLayer < 0 || OccupancyLayer >= 5)
		{
			SetEntityPosState(valid: false);
			return false;
		}
		if (Floor <= 0 || Floor > 3 || entitySize.x <= 0 || entitySize.y <= 0)
		{
			SetEntityPosState(valid: false);
			return false;
		}
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(entitySize.x, entitySize.y, entityDirection);
		for (int i = entityMeshPos.x; i < entityMeshPos.x + rotatedEntitySize.Item1; i++)
		{
			for (int j = entityMeshPos.y; j < entityMeshPos.y + rotatedEntitySize.Item2; j++)
			{
				if (Singleton<HomeLandModule>.Instance.mapCtrl.CheckCellOccupied(Floor, OccupancyLayer, i, j, id))
				{
					SetEntityPosState(valid: false);
					return false;
				}
			}
		}
		SetEntityPosState(valid: true);
		return true;
	}

	protected void RefreshMeshPosAndState()
	{
		if (homeLandEntityData != null)
		{
			Vector2Int position = homeLandEntityData.position;
			HomeLandEntityDirection direction = homeLandEntityData.direction;
			SetMeshPosState(position, direction, MeshUnitState.Empty);
			RefreshMeshPos();
			SetMeshPosState(homeLandEntityData.position, homeLandEntityData.direction, MeshUnitState.Occupied);
		}
	}

	protected virtual Vector2Int DealPosBound(Vector2Int pos)
	{
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(entitySize.x, entitySize.y, entityDirection);
		pos.x = Math.Clamp(pos.x, 0, HomelandConstant.RowCount - rotatedEntitySize.Item1);
		pos.y = Math.Clamp(pos.y, 0, HomelandConstant.ColumnCount - rotatedEntitySize.Item2);
		return pos;
	}

	public override Vector3 GetCenterPos()
	{
		float unitSize = HomelandConstant.UnitSize;
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(homeLandEntityData.size.x, homeLandEntityData.size.y, entityDirection);
		return new Vector3(((float)rotatedEntitySize.Item1 / 2f + (float)entityMeshPos.x) * unitSize, (float)Height / 2f * unitSize, ((float)rotatedEntitySize.Item2 / 2f + (float)entityMeshPos.y) * unitSize);
	}

	public void RestoreCommittedPlacementState()
	{
		if (posValid)
		{
			inScene = true;
			isDirty = false;
		}
	}

	public void RefreshMeshPos()
	{
		homeLandEntityData.position = entityMeshPos;
		homeLandEntityData.direction = entityDirection;
	}

	public virtual void EditStart()
	{
		SetEntitySelect(selected: true);
	}

	public virtual bool EditEnd(bool save)
	{
		if (!posValid)
		{
			LogGame.LogError($"实体{id} 位置无效");
			return false;
		}
		inScene = true;
		if (save)
		{
			RefreshMeshPosAndState();
		}
		else
		{
			entityMeshPos = homeLandEntityData.position;
			entityDirection = homeLandEntityData.direction;
			_presentationEntity?.UpdatePosition();
		}
		isDirty = false;
		return true;
	}

	public virtual void SetEntitySelect(bool selected)
	{
		_presentationEntity?.SetEntitySelect(selected);
	}

	public virtual void SetEntityPosState(bool valid)
	{
		_presentationEntity?.SetEntityPosState(valid);
		posValid = valid;
	}

	public virtual void SetMeshPosState(MeshUnitState meshUnitState)
	{
		if (homeLandEntityData != null)
		{
			SetMeshPosState(homeLandEntityData.position, homeLandEntityData.direction, meshUnitState);
		}
	}

	protected virtual void SetMeshPosState(Vector2Int position, HomeLandEntityDirection direction, MeshUnitState meshUnitState)
	{
		if (homeLandEntityData == null)
		{
			return;
		}
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(entitySize.x, entitySize.y, direction);
		int num = position.x + rotatedEntitySize.Item1;
		int num2 = position.y + rotatedEntitySize.Item2;
		for (int i = position.x; i < num; i++)
		{
			for (int j = position.y; j < num2; j++)
			{
				Singleton<HomeLandModule>.Instance.mapCtrl.SetCellState(Floor, OccupancyLayer, i, j, meshUnitState, id);
			}
		}
		_ownsMeshOccupancy = meshUnitState == MeshUnitState.Occupied;
	}

	public virtual bool OnEntityCreated(HomeLandEntityCtrl entityCtrl)
	{
		return entityCtrl.RegisterEntity(this);
	}

	public virtual void OnEntityDestroyed(HomeLandEntityCtrl entityCtrl)
	{
		entityCtrl.UnregisterEntity(this);
	}

	public virtual void HideEntity()
	{
		TryHideEntity();
	}

	public virtual async UniTask ShowEntity()
	{
		if (!isSuccessfullyLoaded)
		{
			await LoadAndInstantiate();
		}
	}
}
