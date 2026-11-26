using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyGroupMoveData : EcologyDataBase, IEcologyMoveData, IMemberOrderedGraphData, IEcologyGraphData, IEcologyData
{
	private Vector3 m_TargetPos;

	private float m_Precision;

	private List<Vector3> m_PathList = new List<Vector3>();

	private bool m_IsAvoidGround;

	private bool m_IsAvoidWaterSurface;

	private int m_GroupId;

	private bool m_IsAirMove;

	private bool m_IsHeightConsideredInFormation;

	private List<int> m_OrderedMemberIndices = new List<int>();

	private EGroupMoveType m_GroupMoveType;

	private EWorldMoveSpeedType m_SpeedType;

	private float m_Speed;

	private float m_Acceleration;

	private ESteeringTureMode m_TurnMode;

	private float m_AngularVelocity;

	private float m_DirChangeSlerpTime;

	private Dictionary<int, List<Vector3>> m_movePointDict = new Dictionary<int, List<Vector3>>();

	private Action<bool, Dictionary<int, List<Vector3>>> m_FinishCallback;

	private string m_waitAnimName;

	protected override EcologyActionType OnGetEcologyActionType()
	{
		return EcologyActionType.GroupMove;
	}

	public Action<bool, Dictionary<int, List<Vector3>>> GetFinishCallback()
	{
		return m_FinishCallback;
	}

	public IReadOnlyDictionary<int, List<Vector3>> GetMovePosDict()
	{
		return m_movePointDict;
	}

	public Vector3 GetTargetPos()
	{
		return m_TargetPos;
	}

	public int GetGroupId()
	{
		return m_GroupId;
	}

	public float GetPrecision()
	{
		return m_Precision;
	}

	public IReadOnlyList<int> GetOrderedMemberIndices()
	{
		return m_OrderedMemberIndices;
	}

	public bool IsAirMove()
	{
		return m_IsAirMove;
	}

	public bool IsHeightConsideredInFormation()
	{
		return m_IsHeightConsideredInFormation;
	}

	public bool IsAvoidGround()
	{
		return m_IsAvoidGround;
	}

	public bool IsAvoidWaterSurface()
	{
		return m_IsAvoidWaterSurface;
	}

	public EWorldMoveSpeedType GetMoveSpeedType()
	{
		return m_SpeedType;
	}

	public float GetMoveSpeed()
	{
		return m_Speed;
	}

	public float GetAcceleration()
	{
		return m_Acceleration;
	}

	public ESteeringTureMode GetTurnMode()
	{
		return m_TurnMode;
	}

	public float GetAngularVelocity()
	{
		return m_AngularVelocity;
	}

	public float GetDirChangeSlerpTime()
	{
		return m_DirChangeSlerpTime;
	}

	public IReadOnlyList<Vector3> GetPathList()
	{
		return m_PathList;
	}

	public EGroupMoveType GetMoveType()
	{
		return m_GroupMoveType;
	}

	public void SetTargetPos(Vector3 targetPos)
	{
		m_TargetPos = targetPos;
	}

	public void SetPrecision(float precision)
	{
		m_Precision = precision;
	}

	public void SetMoveSpeed(EWorldMoveSpeedType speedType, float speed, float acceleration)
	{
		m_SpeedType = speedType;
		m_Speed = speed;
		m_Acceleration = acceleration;
	}

	public void SetGroupId(int id)
	{
		m_GroupId = id;
	}

	public void SetOrderedMemberIndices(List<int> memberOrder)
	{
		m_OrderedMemberIndices.AddRange(memberOrder);
	}

	public void SetAirMoveParams(bool isAirMove, bool isHeightConsideredInFormation)
	{
		m_IsAirMove = isAirMove;
		m_IsHeightConsideredInFormation = isHeightConsideredInFormation;
	}

	public void SetGroundWaterConstraints(bool isAvoidGround, bool isAvoidWaterSurface)
	{
		m_IsAvoidGround = isAvoidGround;
		m_IsAvoidWaterSurface = isAvoidWaterSurface;
	}

	public void SetTurnParams(ESteeringTureMode turnMode, float angularVelocity, float dirChangeSlerpTime)
	{
		m_TurnMode = turnMode;
		m_AngularVelocity = angularVelocity;
		m_DirChangeSlerpTime = dirChangeSlerpTime;
	}

	public void SetMovePointDataDict(int entity, List<Vector3> pos)
	{
		if (!m_movePointDict.TryGetValue(entity, out var value))
		{
			value = new List<Vector3>();
			m_movePointDict.Add(entity, value);
		}
		value.Clear();
		value.AddRange(pos);
	}

	public void SetWaitAnimName(string name)
	{
		m_waitAnimName = name;
	}

	public string GetWaitAnimName()
	{
		return m_waitAnimName;
	}

	public IReadOnlyList<Vector3> GetMovePointToEntityID(int entityId)
	{
		return m_movePointDict.get_Item(entityId);
	}

	public void SetPathList(List<Vector3> pathList)
	{
		m_PathList.AddRange(pathList);
	}

	public void SetFinishCallback(Action<bool, Dictionary<int, List<Vector3>>> callback)
	{
		m_FinishCallback = callback;
	}

	public void SetMoveType(EGroupMoveType type)
	{
		m_GroupMoveType = type;
	}

	protected override void OnRelease()
	{
		m_OrderedMemberIndices.Clear();
		m_movePointDict.Clear();
		m_PathList.Clear();
		m_GroupId = 0;
	}
}
