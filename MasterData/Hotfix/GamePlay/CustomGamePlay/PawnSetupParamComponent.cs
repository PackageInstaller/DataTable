using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.AutoResetAfterSend)]
public class PawnSetupParamComponent : BaseComponent
{
	public VersionList<PawnPassiveSetupParam> SetupPassiveList = new VersionList<PawnPassiveSetupParam>();

	public VersionList<PawnPassiveTriggerSetupParam> SetupPassiveTriggerList = new VersionList<PawnPassiveTriggerSetupParam>();

	public VersionList<PawnAbilitySetupParam> SetupAbilityList = new VersionList<PawnAbilitySetupParam>();

	public override void OnReset()
	{
		SetupPassiveList.Clear();
		SetupPassiveTriggerList.Clear();
		SetupAbilityList.Clear();
	}

	public override bool AutoResetAfterSend()
	{
		OnReset();
		return base.AutoResetAfterSend();
	}
}
