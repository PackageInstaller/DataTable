using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class RoleAndWeaponSkinComponent : BaseComponent
{
	[DontSerialize]
	private RoleAndWeaponSkinComponent_ModelState_OnRepNotify _OnRep_ModelState;

	public int RoleSkinId;

	public int WeaponSkinId;

	public int MeleeWeaponSkinId;

	public int RoleSkinVariantId;

	public int WeaponSkinVariantId;

	public int MeleeWeaponSkinVariantId;

	public VersionList<int> RoleSkinVariantMatList = new VersionList<int>();

	public VersionList<int> WeaponSkinVariantMatList = new VersionList<int>();

	public VersionList<int> MeleeWeaponSkinVariantMatList = new VersionList<int>();

	public VersionList<DecorationInfo> DecorationList = new VersionList<DecorationInfo>();

	public VersionList<int> EmotesAnimList = new VersionList<int>();

	public int TrailingEffectId;

	[ValueChangeNotify]
	public byte ModelState;

	[DontSerialize]
	public float RemainTime;

	[DontSerialize]
	public RoleSkin RoleSkin;

	[DontSerialize]
	public WeaponSkin WeaponSkin;

	[DontSerialize]
	public WeaponSkin MeleeWeaponSkin;

	public RoleAndWeaponSkinComponent_ModelState_OnRepNotify OnRep_ModelState
	{
		get
		{
			if (_OnRep_ModelState == null)
			{
				_OnRep_ModelState = new RoleAndWeaponSkinComponent_ModelState_OnRepNotify();
			}
			return _OnRep_ModelState;
		}
	}

	public bool Has_OnRep_ModelState => _OnRep_ModelState != null;

	public void SetAndSimulateOnRepModelState(World world, byte newValue)
	{
		OnRep_ModelState.SaveOldValueParam(ModelState);
		OnRep_ModelState.SaveNewValueParam(newValue);
		ModelState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ModelState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_ModelState?.Reset();
	}

	public override void OnReset()
	{
		ModelState = 0;
		RemainTime = 0f;
		RoleSkin = null;
		WeaponSkin = null;
		MeleeWeaponSkin = null;
		RoleSkinId = 0;
		TrailingEffectId = 0;
		WeaponSkinId = 0;
		MeleeWeaponSkinId = 0;
		RoleSkinVariantId = 0;
		WeaponSkinVariantId = 0;
		MeleeWeaponSkinVariantId = 0;
		RoleSkinVariantMatList.Clear();
		WeaponSkinVariantMatList.Clear();
		MeleeWeaponSkinVariantMatList.Clear();
		DecorationList.Clear();
		EmotesAnimList.Clear();
	}
}
