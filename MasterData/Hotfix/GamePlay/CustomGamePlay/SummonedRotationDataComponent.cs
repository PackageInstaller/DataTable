using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class SummonedRotationDataComponent : SummonedBaseComponent
{
	[DontSerialize]
	private SummonedRotationDataComponent_ControlRotation_OnRepNotify _OnRep_ControlRotation;

	[DontSerialize]
	private SummonedRotationDataComponent_FocalPoint_OnRepNotify _OnRep_FocalPoint;

	public AIRotationMode RotationMode;

	[DontSerialize]
	public float NotMovingRotationSpeed;

	[DontSerialize]
	public float RotationSpeed;

	[ValueChangeNotify]
	public quaternion ControlRotation;

	[ValueChangeNotify]
	public float3 FocalPoint;

	public SummonedRotationDataComponent_ControlRotation_OnRepNotify OnRep_ControlRotation
	{
		get
		{
			if (_OnRep_ControlRotation == null)
			{
				_OnRep_ControlRotation = new SummonedRotationDataComponent_ControlRotation_OnRepNotify();
			}
			return _OnRep_ControlRotation;
		}
	}

	public bool Has_OnRep_ControlRotation => _OnRep_ControlRotation != null;

	public SummonedRotationDataComponent_FocalPoint_OnRepNotify OnRep_FocalPoint
	{
		get
		{
			if (_OnRep_FocalPoint == null)
			{
				_OnRep_FocalPoint = new SummonedRotationDataComponent_FocalPoint_OnRepNotify();
			}
			return _OnRep_FocalPoint;
		}
	}

	public bool Has_OnRep_FocalPoint => _OnRep_FocalPoint != null;

	public void SetAndSimulateOnRepControlRotation(World world, quaternion newValue)
	{
		OnRep_ControlRotation.SaveOldValueParam(ControlRotation);
		OnRep_ControlRotation.SaveNewValueParam(newValue);
		ControlRotation = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ControlRotation);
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
		_OnRep_ControlRotation?.Reset();
		_OnRep_FocalPoint?.Reset();
	}

	public override void OnInit(SummonedInfoComponent _infoComponent)
	{
		NotMovingRotationSpeed = _infoComponent.BaseProperty.Rotation.NotMovingRotationSpeed;
		RotationSpeed = _infoComponent.BaseProperty.Rotation.RotationSpeed;
	}

	public override void OnReset()
	{
		ControlRotation = quaternion.identity;
		FocalPoint = float3.zero;
		RotationSpeed = 0f;
		NotMovingRotationSpeed = 0f;
		RotationMode = AIRotationMode.Velocity;
	}
}
