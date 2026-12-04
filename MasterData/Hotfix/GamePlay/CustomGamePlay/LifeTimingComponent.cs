using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class LifeTimingComponent : BaseComponent
{
	[DontSerialize]
	private LifeTimingComponent_CreateTime_OnRepNotify _OnRep_CreateTime;

	[DontSerialize]
	private LifeTimingComponent_LifeTime_OnRepNotify _OnRep_LifeTime;

	[ValueChangeNotify]
	public float CreateTime = -1f;

	[ValueChangeNotify]
	public float LifeTime = -1f;

	public LifeTimingComponent_CreateTime_OnRepNotify OnRep_CreateTime
	{
		get
		{
			if (_OnRep_CreateTime == null)
			{
				_OnRep_CreateTime = new LifeTimingComponent_CreateTime_OnRepNotify();
			}
			return _OnRep_CreateTime;
		}
	}

	public bool Has_OnRep_CreateTime => _OnRep_CreateTime != null;

	public LifeTimingComponent_LifeTime_OnRepNotify OnRep_LifeTime
	{
		get
		{
			if (_OnRep_LifeTime == null)
			{
				_OnRep_LifeTime = new LifeTimingComponent_LifeTime_OnRepNotify();
			}
			return _OnRep_LifeTime;
		}
	}

	public bool Has_OnRep_LifeTime => _OnRep_LifeTime != null;

	public void SetAndSimulateOnRepCreateTime(World world, float newValue)
	{
		OnRep_CreateTime.SaveOldValueParam(CreateTime);
		OnRep_CreateTime.SaveNewValueParam(newValue);
		CreateTime = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CreateTime);
	}

	public void SetAndSimulateOnRepLifeTime(World world, float newValue)
	{
		OnRep_LifeTime.SaveOldValueParam(LifeTime);
		OnRep_LifeTime.SaveNewValueParam(newValue);
		LifeTime = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_LifeTime);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CreateTime?.Reset();
		_OnRep_LifeTime?.Reset();
	}

	public void Init(World _world, int _lifeTime)
	{
		if (_world != null)
		{
			CreateTime = (float)_world.CommandFrame * _world.ConstantCommandFrameInterval;
			LifeTime = (float)_lifeTime * 0.001f;
		}
	}

	public override void OnReset()
	{
		CreateTime = -1f;
		LifeTime = -1f;
	}
}
