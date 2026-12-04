using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class StrongHoldStateComponent : BaseComponent
{
	[DontSerialize]
	private StrongHoldStateComponent_CurState_OnRepNotify _OnRep_CurState;

	[DontSerialize]
	private StrongHoldStateComponent_ShutDownTime_OnRepNotify _OnRep_ShutDownTime;

	[ValueChangeNotify]
	public EStrongHoldStateEnum CurState;

	[ValueChangeNotify]
	public float ShutDownTime;

	public StrongHoldStateComponent_CurState_OnRepNotify OnRep_CurState
	{
		get
		{
			if (_OnRep_CurState == null)
			{
				_OnRep_CurState = new StrongHoldStateComponent_CurState_OnRepNotify();
			}
			return _OnRep_CurState;
		}
	}

	public bool Has_OnRep_CurState => _OnRep_CurState != null;

	public StrongHoldStateComponent_ShutDownTime_OnRepNotify OnRep_ShutDownTime
	{
		get
		{
			if (_OnRep_ShutDownTime == null)
			{
				_OnRep_ShutDownTime = new StrongHoldStateComponent_ShutDownTime_OnRepNotify();
			}
			return _OnRep_ShutDownTime;
		}
	}

	public bool Has_OnRep_ShutDownTime => _OnRep_ShutDownTime != null;

	public void SetAndSimulateOnRepCurState(World world, EStrongHoldStateEnum newValue)
	{
		OnRep_CurState.SaveOldValueParam(CurState);
		OnRep_CurState.SaveNewValueParam(newValue);
		CurState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurState);
	}

	public void SetAndSimulateOnRepShutDownTime(World world, float newValue)
	{
		OnRep_ShutDownTime.SaveOldValueParam(ShutDownTime);
		OnRep_ShutDownTime.SaveNewValueParam(newValue);
		ShutDownTime = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ShutDownTime);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurState?.Reset();
		_OnRep_ShutDownTime?.Reset();
	}

	public void SetState(EStrongHoldStateEnum _newState)
	{
		if (_newState != CurState)
		{
			CurState = _newState;
			ShutDownTime = -1f;
		}
	}

	public void SetShutDown(float _value)
	{
		ShutDownTime = _value;
	}

	public bool CheckShutDownEnd(World _world)
	{
		return _world.CommandFrameTime > ShutDownTime;
	}

	public override void OnReset()
	{
		CurState = EStrongHoldStateEnum.DeActive;
		ShutDownTime = -1f;
	}
}
