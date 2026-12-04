#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ItemsBagComponentSerializer : ComponentSerializer<ItemsBagComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<ItemData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<ItemData>(ref version2);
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
		ItemsBagComponent itemsBagComponent = ComponentSerializer<ItemsBagComponent>.Cast(lhs);
		ItemsBagComponent itemsBagComponent2 = ComponentSerializer<ItemsBagComponent>.Cast(rhs);
		if (itemsBagComponent == null || itemsBagComponent2 == null)
		{
			return false;
		}
		return true && itemsBagComponent.ItemsBag == itemsBagComponent2.ItemsBag;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ItemsBagComponent itemsBagComponent = ComponentSerializer<ItemsBagComponent>.Cast(from);
		ItemsBagComponent itemsBagComponent2 = ComponentSerializer<ItemsBagComponent>.Cast(to);
		if (itemsBagComponent == null || itemsBagComponent2 == null)
		{
			return;
		}
		itemsBagComponent2.ItemsBag.Clear();
		foreach (ItemData item in itemsBagComponent.ItemsBag)
		{
			itemsBagComponent2.ItemsBag.Add(item);
		}
		itemsBagComponent2.ItemsBag.Version = itemsBagComponent.ItemsBag.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ItemsBagComponent itemsBagComponent = ComponentSerializer<ItemsBagComponent>.Cast(component);
		if (itemsBagComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(itemsBagComponent.ItemsBag);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		ItemsBagComponent itemsBagComponent = ComponentSerializer<ItemsBagComponent>.Cast(component);
		if (itemsBagComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(itemsBagComponent.ItemsBag);
		}
		else
		{
			stream.ReadValueVersionList(itemsBagComponent.ItemsBag);
		}
		stream.EndReadComponent();
		return result;
	}
}
