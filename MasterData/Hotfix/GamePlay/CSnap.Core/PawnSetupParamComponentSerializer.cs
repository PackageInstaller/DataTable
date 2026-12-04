#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PawnSetupParamComponentSerializer : ComponentSerializer<PawnSetupParamComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 3;

	protected override byte TypeQualifiers => 8;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnPassiveSetupParam>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnPassiveSetupParam>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnPassiveTriggerSetupParam>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnPassiveTriggerSetupParam>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnAbilitySetupParam>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<PawnAbilitySetupParam>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PawnSetupParamComponent pawnSetupParamComponent = ComponentSerializer<PawnSetupParamComponent>.Cast(lhs);
		PawnSetupParamComponent pawnSetupParamComponent2 = ComponentSerializer<PawnSetupParamComponent>.Cast(rhs);
		if (pawnSetupParamComponent == null || pawnSetupParamComponent2 == null)
		{
			return false;
		}
		bool flag = true && pawnSetupParamComponent.SetupPassiveList == pawnSetupParamComponent2.SetupPassiveList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && pawnSetupParamComponent.SetupPassiveTriggerList == pawnSetupParamComponent2.SetupPassiveTriggerList;
		if (!flag)
		{
			return flag;
		}
		return flag && pawnSetupParamComponent.SetupAbilityList == pawnSetupParamComponent2.SetupAbilityList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PawnSetupParamComponent pawnSetupParamComponent = ComponentSerializer<PawnSetupParamComponent>.Cast(from);
		PawnSetupParamComponent pawnSetupParamComponent2 = ComponentSerializer<PawnSetupParamComponent>.Cast(to);
		if (pawnSetupParamComponent == null || pawnSetupParamComponent2 == null)
		{
			return;
		}
		pawnSetupParamComponent2.SetupPassiveList.Clear();
		foreach (PawnPassiveSetupParam setupPassive in pawnSetupParamComponent.SetupPassiveList)
		{
			pawnSetupParamComponent2.SetupPassiveList.Add(setupPassive);
		}
		pawnSetupParamComponent2.SetupPassiveList.Version = pawnSetupParamComponent.SetupPassiveList.Version;
		pawnSetupParamComponent2.SetupPassiveTriggerList.Clear();
		foreach (PawnPassiveTriggerSetupParam setupPassiveTrigger in pawnSetupParamComponent.SetupPassiveTriggerList)
		{
			pawnSetupParamComponent2.SetupPassiveTriggerList.Add(setupPassiveTrigger);
		}
		pawnSetupParamComponent2.SetupPassiveTriggerList.Version = pawnSetupParamComponent.SetupPassiveTriggerList.Version;
		pawnSetupParamComponent2.SetupAbilityList.Clear();
		foreach (PawnAbilitySetupParam setupAbility in pawnSetupParamComponent.SetupAbilityList)
		{
			pawnSetupParamComponent2.SetupAbilityList.Add(setupAbility);
		}
		pawnSetupParamComponent2.SetupAbilityList.Version = pawnSetupParamComponent.SetupAbilityList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PawnSetupParamComponent pawnSetupParamComponent = ComponentSerializer<PawnSetupParamComponent>.Cast(component);
		if (pawnSetupParamComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(pawnSetupParamComponent.SetupPassiveList);
			stream.AddValueVersionList(pawnSetupParamComponent.SetupPassiveTriggerList);
			stream.AddValueVersionList(pawnSetupParamComponent.SetupAbilityList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		PawnSetupParamComponent pawnSetupParamComponent = ComponentSerializer<PawnSetupParamComponent>.Cast(component);
		if (pawnSetupParamComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupPassiveList);
		}
		else
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupPassiveList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupPassiveTriggerList);
		}
		else
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupPassiveTriggerList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupAbilityList);
		}
		else
		{
			stream.ReadValueVersionList(pawnSetupParamComponent.SetupAbilityList);
		}
		stream.EndReadComponent();
		return result;
	}
}
