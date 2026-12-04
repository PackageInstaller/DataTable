using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class RoleAvatarStateComponent : BaseComponent
{
	[DontSerialize]
	private RoleAvatarStateComponent_ModelState_OnRepNotify _OnRep_ModelState;

	[DontSerialize]
	private RoleAvatarStateComponent_WeaponModelState_OnRepNotify _OnRep_WeaponModelState;

	[DontSerialize]
	private RoleAvatarStateComponent_visualState_OnRepNotify _OnRep_visualState;

	[ValueChangeNotify]
	public byte ModelState;

	[DontSerialize]
	public byte LastModelState;

	[ValueChangeNotify]
	public byte WeaponModelState;

	[DontSerialize]
	public byte LastWeaponModelState;

	[DontSerialize]
	public float ResetModelStateTime;

	[ValueChangeNotify]
	public int visualState = 1;

	public int extendVisualState = 1;

	[DontSerialize]
	public bool currentVisualState;

	[DontSerialize]
	public float HideTime;

	[DontSerialize]
	public uint LastTakeDamageFrame;

	[DontSerialize]
	public uint LastestRayDamageByRoleFrame;

	[DontSerialize]
	public uint LastApplyTakeDamageFrame;

	[DontSerialize]
	public uint KccChangedForSnapShotFrame;

	[DontSerialize]
	public uint KccWaitForSnapShotFrameOver;

	public RoleAvatarStateComponent_ModelState_OnRepNotify OnRep_ModelState
	{
		get
		{
			if (_OnRep_ModelState == null)
			{
				_OnRep_ModelState = new RoleAvatarStateComponent_ModelState_OnRepNotify();
			}
			return _OnRep_ModelState;
		}
	}

	public bool Has_OnRep_ModelState => _OnRep_ModelState != null;

	public RoleAvatarStateComponent_WeaponModelState_OnRepNotify OnRep_WeaponModelState
	{
		get
		{
			if (_OnRep_WeaponModelState == null)
			{
				_OnRep_WeaponModelState = new RoleAvatarStateComponent_WeaponModelState_OnRepNotify();
			}
			return _OnRep_WeaponModelState;
		}
	}

	public bool Has_OnRep_WeaponModelState => _OnRep_WeaponModelState != null;

	public RoleAvatarStateComponent_visualState_OnRepNotify OnRep_visualState
	{
		get
		{
			if (_OnRep_visualState == null)
			{
				_OnRep_visualState = new RoleAvatarStateComponent_visualState_OnRepNotify();
			}
			return _OnRep_visualState;
		}
	}

	public bool Has_OnRep_visualState => _OnRep_visualState != null;

	public void SetAndSimulateOnRepModelState(World world, byte newValue)
	{
		OnRep_ModelState.SaveOldValueParam(ModelState);
		OnRep_ModelState.SaveNewValueParam(newValue);
		ModelState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ModelState);
	}

	public void SetAndSimulateOnRepWeaponModelState(World world, byte newValue)
	{
		OnRep_WeaponModelState.SaveOldValueParam(WeaponModelState);
		OnRep_WeaponModelState.SaveNewValueParam(newValue);
		WeaponModelState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_WeaponModelState);
	}

	public void SetAndSimulateOnRepvisualState(World world, int newValue)
	{
		OnRep_visualState.SaveOldValueParam(visualState);
		OnRep_visualState.SaveNewValueParam(newValue);
		visualState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_visualState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_ModelState?.Reset();
		_OnRep_WeaponModelState?.Reset();
		_OnRep_visualState?.Reset();
	}

	public override void OnReset()
	{
		ModelState = 0;
		WeaponModelState = 0;
		LastWeaponModelState = 0;
		ResetModelStateTime = 0f;
		visualState = 1;
		currentVisualState = false;
		extendVisualState = 1;
		LastTakeDamageFrame = 0u;
		LastestRayDamageByRoleFrame = 0u;
		HideTime = 0f;
		LastApplyTakeDamageFrame = 0u;
		KccChangedForSnapShotFrame = 0u;
		KccWaitForSnapShotFrameOver = 0u;
	}
}
