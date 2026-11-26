using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FillingCube;

public class PlayableFillingCubeModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		None,
		Idle,
		Playing,
		Victory
	}

	public enum EAssembleResult
	{
		Success,
		FailRotationMismatch,
		FailOverlap,
		FailPathBlocked,
		FailAlreadyAssembled,
		FailInvalidPiece
	}

	private const float ROTATION_ANGLE_THRESHOLD = 1f;

	private const float ROTATION_SPEED = 180f;

	private const float ROTATION_SNAP_THRESHOLD = 0.1f;

	private FillingCubeInitData m_InitData;

	private int m_CubeSize;

	private List<FillingCubePieceData> m_PieceConfigs;

	private bool[,,] m_OccupiedGrid;

	private int m_OccupiedCount;

	private int m_TotalVoxels;

	private HashSet<int> m_AssembledPieceIds = new HashSet<int>();

	private bool m_IsRotating;

	private Transform m_RotatingTransform;

	private Quaternion m_RotStartRot;

	private Quaternion m_RotTargetRot;

	private float m_RotProgress;

	private Action m_OnRotateComplete;

	public uint objIndex { get; set; }

	public int version { get; set; }

	bool IPlayableModule.isUnique => true;

	public PlayableUnit playableUnit => ((IPlayableModule)this).playableUnit;

	PlayableUnit IPlayableModule.playableUnit { get; set; }

	public EState curState { get; private set; }

	public bool IsRotating => m_IsRotating;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
		if (curState == EState.Playing)
		{
			StopInternal();
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (curState == EState.Playing)
		{
			UpdateRotation(deltaTime);
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void Init(FillingCubeInitData initData)
	{
		if (curState == EState.None)
		{
			if (initData.cubeSize < 2 || initData.cubeSize > 9)
			{
				MJLog.LogError("[魔方拼接] 初始化失败, cubeSize:{0} 不合法(2~9)", initData.cubeSize, ELogModule.Playable);
				return;
			}
			if (initData.pieces == null || initData.pieces.Count == 0)
			{
				MJLog.LogError("[魔方拼接] 初始化失败, pieces配置为空", ELogModule.Playable);
				return;
			}
			m_InitData = initData;
			m_CubeSize = initData.cubeSize;
			m_PieceConfigs = initData.pieces;
			m_TotalVoxels = m_CubeSize * m_CubeSize * m_CubeSize;
			InitOccupiedGrid();
			curState = EState.Idle;
		}
	}

	public void Start()
	{
		if (curState == EState.Idle)
		{
			curState = EState.Playing;
			m_OnStartEvent?.Invoke(this);
		}
	}

	public void RotatePiece(Transform pieceTransform, Vector3 axis, float direction, Action onComplete = null)
	{
		if (curState == EState.Playing && !m_IsRotating && !(pieceTransform == null))
		{
			m_RotatingTransform = pieceTransform;
			m_RotStartRot = pieceTransform.rotation;
			Quaternion quaternion = Quaternion.AngleAxis(90f * Mathf.Sign(direction), axis);
			m_RotTargetRot = m_RotStartRot * quaternion;
			m_RotProgress = 0f;
			m_OnRotateComplete = onComplete;
			m_IsRotating = true;
		}
	}

	public EAssembleResult TryAssemble(int pieceId, Quaternion currentRotation)
	{
		if (curState != EState.Playing)
		{
			return EAssembleResult.FailInvalidPiece;
		}
		FillingCubePieceData fillingCubePieceData = FindPieceData(pieceId);
		if (fillingCubePieceData == null)
		{
			MJLog.LogError("[魔方拼接] TryAssemble 找不到 pieceId:{0}", pieceId, ELogModule.Playable);
			return EAssembleResult.FailInvalidPiece;
		}
		if (m_AssembledPieceIds.Contains(pieceId))
		{
			return EAssembleResult.FailAlreadyAssembled;
		}
		if (Quaternion.Angle(currentRotation, fillingCubePieceData.targetRotation) >= 1f)
		{
			return EAssembleResult.FailRotationMismatch;
		}
		for (int i = 0; i < fillingCubePieceData.voxelIndices.Count; i++)
		{
			Vector3Int vector3Int = fillingCubePieceData.voxelIndices.get_Item(i);
			if (!IsValidVoxel(vector3Int))
			{
				MJLog.LogError("[魔方拼接] pieceId:{0} 包含无效体素索引:{1}", pieceId, vector3Int, ELogModule.Playable);
				return EAssembleResult.FailInvalidPiece;
			}
			if (m_OccupiedGrid[vector3Int.x, vector3Int.y, vector3Int.z])
			{
				return EAssembleResult.FailOverlap;
			}
		}
		for (int j = 0; j < fillingCubePieceData.voxelIndices.Count; j++)
		{
			Vector3Int blockPos = fillingCubePieceData.voxelIndices.get_Item(j);
			if (!CheckSlidePathClear(blockPos, fillingCubePieceData.assignedFace))
			{
				return EAssembleResult.FailPathBlocked;
			}
		}
		for (int k = 0; k < fillingCubePieceData.voxelIndices.Count; k++)
		{
			Vector3Int vector3Int2 = fillingCubePieceData.voxelIndices.get_Item(k);
			m_OccupiedGrid[vector3Int2.x, vector3Int2.y, vector3Int2.z] = true;
			m_OccupiedCount++;
		}
		m_AssembledPieceIds.Add(pieceId);
		if (CheckVictory())
		{
			OnVictory();
		}
		return EAssembleResult.Success;
	}

	public bool IsPieceAssembled(int pieceId)
	{
		return m_AssembledPieceIds.Contains(pieceId);
	}

	private void InitOccupiedGrid()
	{
		m_OccupiedGrid = new bool[m_CubeSize, m_CubeSize, m_CubeSize];
		m_OccupiedCount = 0;
		m_AssembledPieceIds.Clear();
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		for (int i = 0; i < m_PieceConfigs.Count; i++)
		{
			FillingCubePieceData fillingCubePieceData = m_PieceConfigs.get_Item(i);
			if (fillingCubePieceData.voxelIndices != null)
			{
				for (int j = 0; j < fillingCubePieceData.voxelIndices.Count; j++)
				{
					hashSet.Add(fillingCubePieceData.voxelIndices.get_Item(j));
				}
			}
		}
		for (int k = 0; k < m_CubeSize; k++)
		{
			for (int l = 0; l < m_CubeSize; l++)
			{
				for (int m = 0; m < m_CubeSize; m++)
				{
					Vector3Int item = new Vector3Int(k, l, m);
					if (!hashSet.Contains(item))
					{
						m_OccupiedGrid[k, l, m] = true;
						m_OccupiedCount++;
					}
				}
			}
		}
	}

	private bool CheckSlidePathClear(Vector3Int blockPos, CubeFace face)
	{
		Vector3Int inwardNormal = GetInwardNormal(face);
		for (Vector3Int faceEntryPoint = GetFaceEntryPoint(blockPos, face); faceEntryPoint != blockPos; faceEntryPoint += inwardNormal)
		{
			if (m_OccupiedGrid[faceEntryPoint.x, faceEntryPoint.y, faceEntryPoint.z])
			{
				return false;
			}
		}
		return true;
	}

	private static Vector3Int GetInwardNormal(CubeFace face)
	{
		return face switch
		{
			CubeFace.PosX => new Vector3Int(-1, 0, 0), 
			CubeFace.NegX => new Vector3Int(1, 0, 0), 
			CubeFace.PosY => new Vector3Int(0, -1, 0), 
			CubeFace.NegY => new Vector3Int(0, 1, 0), 
			CubeFace.PosZ => new Vector3Int(0, 0, -1), 
			CubeFace.NegZ => new Vector3Int(0, 0, 1), 
			_ => Vector3Int.zero, 
		};
	}

	private Vector3Int GetFaceEntryPoint(Vector3Int blockPos, CubeFace face)
	{
		int cubeSize = m_CubeSize;
		return face switch
		{
			CubeFace.PosX => new Vector3Int(cubeSize - 1, blockPos.y, blockPos.z), 
			CubeFace.NegX => new Vector3Int(0, blockPos.y, blockPos.z), 
			CubeFace.PosY => new Vector3Int(blockPos.x, cubeSize - 1, blockPos.z), 
			CubeFace.NegY => new Vector3Int(blockPos.x, 0, blockPos.z), 
			CubeFace.PosZ => new Vector3Int(blockPos.x, blockPos.y, cubeSize - 1), 
			CubeFace.NegZ => new Vector3Int(blockPos.x, blockPos.y, 0), 
			_ => blockPos, 
		};
	}

	private bool IsValidVoxel(Vector3Int pos)
	{
		if (pos.x >= 0 && pos.x < m_CubeSize && pos.y >= 0 && pos.y < m_CubeSize && pos.z >= 0)
		{
			return pos.z < m_CubeSize;
		}
		return false;
	}

	private void UpdateRotation(float deltaTime)
	{
		if (m_IsRotating && !(m_RotatingTransform == null))
		{
			m_RotProgress += 180f * deltaTime;
			float t = Mathf.Clamp01(m_RotProgress / 90f);
			Quaternion rotation = Quaternion.Slerp(m_RotStartRot, m_RotTargetRot, t);
			m_RotatingTransform.rotation = rotation;
			if (Quaternion.Angle(m_RotatingTransform.rotation, m_RotTargetRot) < 0.1f || m_RotProgress >= 90f)
			{
				m_RotatingTransform.rotation = m_RotTargetRot;
				m_IsRotating = false;
				m_RotProgress = 0f;
				m_RotatingTransform = null;
				Action onRotateComplete = m_OnRotateComplete;
				m_OnRotateComplete = null;
				onRotateComplete?.Invoke();
			}
		}
	}

	private bool CheckVictory()
	{
		return m_OccupiedCount >= m_TotalVoxels;
	}

	private void OnVictory()
	{
		curState = EState.Victory;
		m_InitData.onSuccess?.Invoke();
		m_OnStopEvent?.Invoke(this, arg2: true);
	}

	private void StopInternal()
	{
		m_InitData.onStop?.Invoke();
		m_OnStopEvent?.Invoke(this, arg2: false);
	}

	private void ResetAll()
	{
		m_OccupiedGrid = null;
		m_OccupiedCount = 0;
		m_TotalVoxels = 0;
		m_AssembledPieceIds.Clear();
		m_PieceConfigs = null;
		m_CubeSize = 0;
		m_InitData = default;
		m_IsRotating = false;
		m_RotatingTransform = null;
		m_RotProgress = 0f;
		m_OnRotateComplete = null;
		curState = EState.None;
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	private FillingCubePieceData FindPieceData(int pieceId)
	{
		if (m_PieceConfigs == null)
		{
			return null;
		}
		for (int i = 0; i < m_PieceConfigs.Count; i++)
		{
			if (m_PieceConfigs.get_Item(i).pieceId == pieceId)
			{
				return m_PieceConfigs.get_Item(i);
			}
		}
		return null;
	}
}
