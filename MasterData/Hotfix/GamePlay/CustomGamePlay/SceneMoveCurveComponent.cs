using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class SceneMoveCurveComponent : BaseComponent
{
	public bool Active;

	public float3 StartPos;

	public float3 TargetPos;

	[DontSerialize]
	public SceneMoveCurveConfig CurveConfig;

	[DontSerialize]
	public ESceneObjMoveCurveType CurveType;

	[DontSerialize]
	public float SampleInterval = 0.033f;

	[DontSerialize]
	public float MoveStartTime = float.MaxValue;

	[DontSerialize]
	public int SampleCount;

	[DontSerialize]
	public int NextSampleCount;

	[DontSerialize]
	public float CurSpd;

	[DontSerialize]
	public float RetainedTime;

	[DontSerialize]
	public float3 MoveDir = float3.zero;

	public void DoActive(World _world, float3 _startPos, float3 _targetPos, SceneMoveCurveConfig _curveConfig)
	{
		StartPos = _startPos;
		TargetPos = _targetPos;
		MoveDir = math.normalize(_targetPos - _startPos);
		CurveConfig = _curveConfig;
		MoveStartTime = _world.CommandFrameTime;
		CurSpd = 0f;
		RetainedTime = 0f;
		NextSampleCount = 0;
	}

	public void DoDeActive()
	{
	}

	public override void OnReset()
	{
		SampleInterval = 0.033f;
		SampleCount = 0;
		CurSpd = 0f;
		RetainedTime = 0f;
		MoveStartTime = float.MaxValue;
		StartPos = float3.zero;
		TargetPos = float3.zero;
		MoveDir = float3.zero;
		CurveConfig = null;
		Active = false;
	}
}
