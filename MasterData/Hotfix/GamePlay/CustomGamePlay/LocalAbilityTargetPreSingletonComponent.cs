using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Singleton]
[Game]
[DontSerialize]
public class LocalAbilityTargetPreSingletonComponent : BaseComponent
{
	public LocalAbilityTargetPreRequest Request;

	public EAbilityTargetChooseType AbilityTargetType;

	public float3 Position;

	public quaternion Rotation;

	public AbilityPointTargetPreEventParam Param;

	public bool IsRoleAbilityTargetPre => AbilityTargetType != EAbilityTargetChooseType.None;

	public override void OnReset()
	{
		Request = default;
		AbilityTargetType = EAbilityTargetChooseType.None;
		Position = float3.zero;
		Rotation = quaternion.identity;
		Param = default;
	}
}
