using CSnap.Core;

namespace CustomGamePlay;

public class S2CRebuildSkillNotify : BaseReliableMsg
{
	public VersionList<FPropertyForceRepInfo> PropertyForceRepInfos = new VersionList<FPropertyForceRepInfo>();

	public VersionList<FPassiveSkillForceRepInfo> SkillForceRepInfos = new VersionList<FPassiveSkillForceRepInfo>();

	public VersionList<FBuffForceRepInfo> BuffForceRepInfos = new VersionList<FBuffForceRepInfo>();

	public VersionList<FAbilityForceRepInfo> AbilityForceRepInfos = new VersionList<FAbilityForceRepInfo>();

	public VersionList<FLockOnForceRepInfo> LockOnForceRepInfos = new VersionList<FLockOnForceRepInfo>();

	public override void OnReset()
	{
		PropertyForceRepInfos.Clear();
		SkillForceRepInfos.Clear();
		BuffForceRepInfos.Clear();
		AbilityForceRepInfos.Clear();
		LockOnForceRepInfos.Clear();
	}
}
