#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameFaceTipsDataComponentSerializer : ComponentSerializer<GameFaceTipsDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameFaceTipsDataComponent gameFaceTipsDataComponent = ComponentSerializer<GameFaceTipsDataComponent>.Cast(lhs);
		GameFaceTipsDataComponent gameFaceTipsDataComponent2 = ComponentSerializer<GameFaceTipsDataComponent>.Cast(rhs);
		if (gameFaceTipsDataComponent == null || gameFaceTipsDataComponent2 == null)
		{
			return false;
		}
		return true && gameFaceTipsDataComponent.TipsList == gameFaceTipsDataComponent2.TipsList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameFaceTipsDataComponent gameFaceTipsDataComponent = ComponentSerializer<GameFaceTipsDataComponent>.Cast(from);
		GameFaceTipsDataComponent gameFaceTipsDataComponent2 = ComponentSerializer<GameFaceTipsDataComponent>.Cast(to);
		if (gameFaceTipsDataComponent == null || gameFaceTipsDataComponent2 == null)
		{
			return;
		}
		gameFaceTipsDataComponent2.TipsList.Clear();
		foreach (uint tips in gameFaceTipsDataComponent.TipsList)
		{
			gameFaceTipsDataComponent2.TipsList.Add(tips);
		}
		gameFaceTipsDataComponent2.TipsList.Version = gameFaceTipsDataComponent.TipsList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameFaceTipsDataComponent gameFaceTipsDataComponent = ComponentSerializer<GameFaceTipsDataComponent>.Cast(component);
		if (gameFaceTipsDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(gameFaceTipsDataComponent.TipsList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		GameFaceTipsDataComponent gameFaceTipsDataComponent = ComponentSerializer<GameFaceTipsDataComponent>.Cast(component);
		if (gameFaceTipsDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			gameFaceTipsDataComponent.OnRep_TipsList.SaveOldValueParam(gameFaceTipsDataComponent.TipsList);
			stream.ReadValueVersionList(gameFaceTipsDataComponent.TipsList);
			if (gameFaceTipsDataComponent.OnRep_TipsList.GetOldValueParam().Version != gameFaceTipsDataComponent.TipsList.Version)
			{
				gameFaceTipsDataComponent.OnRep_TipsList.SaveNewValueParam(gameFaceTipsDataComponent.TipsList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceTipsDataComponent.OnRep_TipsList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(gameFaceTipsDataComponent.TipsList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
