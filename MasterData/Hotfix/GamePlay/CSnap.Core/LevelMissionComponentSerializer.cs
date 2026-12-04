#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class LevelMissionComponentSerializer : ComponentSerializer<LevelMissionComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 2;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<LevelMissionNotifyData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<LevelMissionNotifyData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<LevelMissionConditionNotifyData>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<LevelMissionConditionNotifyData>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		LevelMissionComponent levelMissionComponent = ComponentSerializer<LevelMissionComponent>.Cast(lhs);
		LevelMissionComponent levelMissionComponent2 = ComponentSerializer<LevelMissionComponent>.Cast(rhs);
		if (levelMissionComponent == null || levelMissionComponent2 == null)
		{
			return false;
		}
		bool flag = true && levelMissionComponent.LevelMissionNotifyDataList == levelMissionComponent2.LevelMissionNotifyDataList;
		if (!flag)
		{
			return flag;
		}
		return flag && levelMissionComponent.LevelMissionConditionNotifyDataList == levelMissionComponent2.LevelMissionConditionNotifyDataList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		LevelMissionComponent levelMissionComponent = ComponentSerializer<LevelMissionComponent>.Cast(from);
		LevelMissionComponent levelMissionComponent2 = ComponentSerializer<LevelMissionComponent>.Cast(to);
		if (levelMissionComponent == null || levelMissionComponent2 == null)
		{
			return;
		}
		levelMissionComponent2.LevelMissionNotifyDataList.Clear();
		foreach (LevelMissionNotifyData levelMissionNotifyData in levelMissionComponent.LevelMissionNotifyDataList)
		{
			levelMissionComponent2.LevelMissionNotifyDataList.Add(levelMissionNotifyData);
		}
		levelMissionComponent2.LevelMissionNotifyDataList.Version = levelMissionComponent.LevelMissionNotifyDataList.Version;
		levelMissionComponent2.LevelMissionConditionNotifyDataList.Clear();
		foreach (LevelMissionConditionNotifyData levelMissionConditionNotifyData in levelMissionComponent.LevelMissionConditionNotifyDataList)
		{
			levelMissionComponent2.LevelMissionConditionNotifyDataList.Add(levelMissionConditionNotifyData);
		}
		levelMissionComponent2.LevelMissionConditionNotifyDataList.Version = levelMissionComponent.LevelMissionConditionNotifyDataList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		LevelMissionComponent levelMissionComponent = ComponentSerializer<LevelMissionComponent>.Cast(component);
		if (levelMissionComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(levelMissionComponent.LevelMissionNotifyDataList);
			stream.AddValueVersionList(levelMissionComponent.LevelMissionConditionNotifyDataList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		LevelMissionComponent levelMissionComponent = ComponentSerializer<LevelMissionComponent>.Cast(component);
		if (levelMissionComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			levelMissionComponent.OnRep_LevelMissionNotifyDataList.SaveOldValueParam(levelMissionComponent.LevelMissionNotifyDataList);
			stream.ReadValueVersionList(levelMissionComponent.LevelMissionNotifyDataList);
			if (levelMissionComponent.OnRep_LevelMissionNotifyDataList.GetOldValueParam().Version != levelMissionComponent.LevelMissionNotifyDataList.Version)
			{
				levelMissionComponent.OnRep_LevelMissionNotifyDataList.SaveNewValueParam(levelMissionComponent.LevelMissionNotifyDataList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(levelMissionComponent.OnRep_LevelMissionNotifyDataList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(levelMissionComponent.LevelMissionNotifyDataList);
		}
		if (flag)
		{
			levelMissionComponent.OnRep_LevelMissionConditionNotifyDataList.SaveOldValueParam(levelMissionComponent.LevelMissionConditionNotifyDataList);
			stream.ReadValueVersionList(levelMissionComponent.LevelMissionConditionNotifyDataList);
			if (levelMissionComponent.OnRep_LevelMissionConditionNotifyDataList.GetOldValueParam().Version != levelMissionComponent.LevelMissionConditionNotifyDataList.Version)
			{
				levelMissionComponent.OnRep_LevelMissionConditionNotifyDataList.SaveNewValueParam(levelMissionComponent.LevelMissionConditionNotifyDataList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(levelMissionComponent.OnRep_LevelMissionConditionNotifyDataList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(levelMissionComponent.LevelMissionConditionNotifyDataList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
