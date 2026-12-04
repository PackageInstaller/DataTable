using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class MonsterRotationDataComponent : MonsterBaseComponent
{
	[DontSerialize]
	private MonsterRotationDataComponent_RotationMode_OnRepNotify _OnRep_RotationMode;

	[DontSerialize]
	private MonsterRotationDataComponent_FocalPoint_OnRepNotify _OnRep_FocalPoint;

	[ValueChangeNotify]
	public AIRotationMode RotationMode;

	[DontSerialize]
	public float NotMovingRotationSpeed;

	public float RotationSpeed;

	[ValueChangeNotify]
	public float3 FocalPoint;

	public bool bEnableUpperBodyAim;

	public bool bEnableHitAnimation;

	public float UpperBodyAimSpeed;

	public bool ForceLerp;

	public MonsterRotationDataComponent_RotationMode_OnRepNotify OnRep_RotationMode
	{
		get
		{
			if (_OnRep_RotationMode == null)
			{
				_OnRep_RotationMode = new MonsterRotationDataComponent_RotationMode_OnRepNotify();
			}
			return _OnRep_RotationMode;
		}
	}

	public bool Has_OnRep_RotationMode => _OnRep_RotationMode != null;

	public MonsterRotationDataComponent_FocalPoint_OnRepNotify OnRep_FocalPoint
	{
		get
		{
			if (_OnRep_FocalPoint == null)
			{
				_OnRep_FocalPoint = new MonsterRotationDataComponent_FocalPoint_OnRepNotify();
			}
			return _OnRep_FocalPoint;
		}
	}

	public bool Has_OnRep_FocalPoint => _OnRep_FocalPoint != null;

	public void SetAndSimulateOnRepRotationMode(World world, AIRotationMode newValue)
	{
		OnRep_RotationMode.SaveOldValueParam(RotationMode);
		OnRep_RotationMode.SaveNewValueParam(newValue);
		RotationMode = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_RotationMode);
	}

	public void SetAndSimulateOnRepFocalPoint(World world, float3 newValue)
	{
		OnRep_FocalPoint.SaveOldValueParam(FocalPoint);
		OnRep_FocalPoint.SaveNewValueParam(newValue);
		FocalPoint = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_FocalPoint);
	}

	protected override void OnPartialReset()
	{
		_OnRep_RotationMode?.Reset();
		_OnRep_FocalPoint?.Reset();
	}

	public override void OnInit(MonsterInfoComponent infoComponent)
	{
		NotMovingRotationSpeed = infoComponent.BaseProperty.Rotation.NotMovingRotationSpeed;
		RotationSpeed = infoComponent.BaseProperty.Rotation.RotationSpeed;
		ForceLerp = infoComponent.BaseProperty.ForceLerp == 1;
	}

	public override void OnReset()
	{
		FocalPoint = float3.zero;
		RotationSpeed = 0f;
		NotMovingRotationSpeed = 0f;
		RotationMode = AIRotationMode.Velocity;
		bEnableUpperBodyAim = false;
		bEnableHitAnimation = true;
		UpperBodyAimSpeed = 0f;
		ForceLerp = false;
	}
}
