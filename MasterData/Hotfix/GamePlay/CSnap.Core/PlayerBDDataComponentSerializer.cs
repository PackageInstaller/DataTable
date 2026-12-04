#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerBDDataComponentSerializer : ComponentSerializer<PlayerBDDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 6;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerBDDataComponent playerBDDataComponent = ComponentSerializer<PlayerBDDataComponent>.Cast(lhs);
		PlayerBDDataComponent playerBDDataComponent2 = ComponentSerializer<PlayerBDDataComponent>.Cast(rhs);
		if (playerBDDataComponent == null || playerBDDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerBDDataComponent.BDLevel.Equals(playerBDDataComponent2.BDLevel);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerBDDataComponent.RoleBDGrooveList == playerBDDataComponent2.RoleBDGrooveList;
		if (!flag)
		{
			return flag;
		}
		return flag && playerBDDataComponent.BDGrooveList == playerBDDataComponent2.BDGrooveList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerBDDataComponent playerBDDataComponent = ComponentSerializer<PlayerBDDataComponent>.Cast(from);
		PlayerBDDataComponent playerBDDataComponent2 = ComponentSerializer<PlayerBDDataComponent>.Cast(to);
		if (playerBDDataComponent == null || playerBDDataComponent2 == null)
		{
			return;
		}
		playerBDDataComponent2.BDLevel = playerBDDataComponent.BDLevel;
		playerBDDataComponent2.RoleBDGrooveList.Clear();
		foreach (int roleBDGroove in playerBDDataComponent.RoleBDGrooveList)
		{
			playerBDDataComponent2.RoleBDGrooveList.Add(roleBDGroove);
		}
		playerBDDataComponent2.RoleBDGrooveList.Version = playerBDDataComponent.RoleBDGrooveList.Version;
		playerBDDataComponent2.BDGrooveList.Clear();
		foreach (int bDGroove in playerBDDataComponent.BDGrooveList)
		{
			playerBDDataComponent2.BDGrooveList.Add(bDGroove);
		}
		playerBDDataComponent2.BDGrooveList.Version = playerBDDataComponent.BDGrooveList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerBDDataComponent playerBDDataComponent = ComponentSerializer<PlayerBDDataComponent>.Cast(component);
		if (playerBDDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(playerBDDataComponent.BDLevel);
			stream.AddValueVersionList(playerBDDataComponent.RoleBDGrooveList);
			stream.AddValueVersionList(playerBDDataComponent.BDGrooveList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerBDDataComponent playerBDDataComponent = ComponentSerializer<PlayerBDDataComponent>.Cast(component);
		if (playerBDDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != playerBDDataComponent.BDLevel)
		{
			playerBDDataComponent.BDLevel = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			playerBDDataComponent.OnRep_RoleBDGrooveList.SaveOldValueParam(playerBDDataComponent.RoleBDGrooveList);
			stream.ReadValueVersionList(playerBDDataComponent.RoleBDGrooveList);
			if (playerBDDataComponent.OnRep_RoleBDGrooveList.GetOldValueParam().Version != playerBDDataComponent.RoleBDGrooveList.Version)
			{
				playerBDDataComponent.OnRep_RoleBDGrooveList.SaveNewValueParam(playerBDDataComponent.RoleBDGrooveList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerBDDataComponent.OnRep_RoleBDGrooveList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(playerBDDataComponent.RoleBDGrooveList);
		}
		if (flag)
		{
			playerBDDataComponent.OnRep_BDGrooveList.SaveOldValueParam(playerBDDataComponent.BDGrooveList);
			stream.ReadValueVersionList(playerBDDataComponent.BDGrooveList);
			if (playerBDDataComponent.OnRep_BDGrooveList.GetOldValueParam().Version != playerBDDataComponent.BDGrooveList.Version)
			{
				playerBDDataComponent.OnRep_BDGrooveList.SaveNewValueParam(playerBDDataComponent.BDGrooveList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerBDDataComponent.OnRep_BDGrooveList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(playerBDDataComponent.BDGrooveList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
