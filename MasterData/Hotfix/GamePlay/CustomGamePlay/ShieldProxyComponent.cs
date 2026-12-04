using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class ShieldProxyComponent : BaseComponent
{
	public FShieldInfo Info;

	[DontSerialize]
	private ShieldProxyComponent_Info_OnRepNotify _OnRep_Info;

	public ShieldProxyComponent_Info_OnRepNotify OnRep_Info
	{
		get
		{
			if (_OnRep_Info == null)
			{
				_OnRep_Info = new ShieldProxyComponent_Info_OnRepNotify();
			}
			return _OnRep_Info;
		}
	}

	public bool Has_OnRep_Info => _OnRep_Info != null;

	public override void OnReset()
	{
		Info = default;
	}

	public void SetAndSimulateOnRepInfo(World world, FShieldInfo newValue)
	{
		OnRep_Info.SaveOldValueParam(Info);
		OnRep_Info.SaveNewValueParam(newValue);
		Info = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Info);
	}

	protected override void OnPartialReset()
	{
		_OnRep_Info?.Reset();
	}
}
