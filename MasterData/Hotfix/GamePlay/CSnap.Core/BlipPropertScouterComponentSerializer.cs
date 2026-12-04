#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BlipPropertScouterComponentSerializer : ComponentSerializer<BlipPropertScouterComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 5;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BlipPropertScouterComponent blipPropertScouterComponent = ComponentSerializer<BlipPropertScouterComponent>.Cast(lhs);
		BlipPropertScouterComponent blipPropertScouterComponent2 = ComponentSerializer<BlipPropertScouterComponent>.Cast(rhs);
		if (blipPropertScouterComponent == null || blipPropertScouterComponent2 == null)
		{
			return false;
		}
		bool flag = true && blipPropertScouterComponent.SpottedFlag.Equals(blipPropertScouterComponent2.SpottedFlag);
		if (!flag)
		{
			return flag;
		}
		return flag && blipPropertScouterComponent.SpottedGroupID.Equals(blipPropertScouterComponent2.SpottedGroupID);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BlipPropertScouterComponent blipPropertScouterComponent = ComponentSerializer<BlipPropertScouterComponent>.Cast(from);
		BlipPropertScouterComponent blipPropertScouterComponent2 = ComponentSerializer<BlipPropertScouterComponent>.Cast(to);
		if (blipPropertScouterComponent != null && blipPropertScouterComponent2 != null)
		{
			blipPropertScouterComponent2.SpottedFlag = blipPropertScouterComponent.SpottedFlag;
			blipPropertScouterComponent2.SpottedGroupID = blipPropertScouterComponent.SpottedGroupID;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BlipPropertScouterComponent blipPropertScouterComponent = ComponentSerializer<BlipPropertScouterComponent>.Cast(component);
		if (blipPropertScouterComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(blipPropertScouterComponent.SpottedFlag);
			stream.AddInt(blipPropertScouterComponent.SpottedGroupID);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		BlipPropertScouterComponent blipPropertScouterComponent = ComponentSerializer<BlipPropertScouterComponent>.Cast(component);
		if (blipPropertScouterComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != blipPropertScouterComponent.SpottedFlag)
		{
			blipPropertScouterComponent.SpottedFlag = b;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != blipPropertScouterComponent.SpottedGroupID)
		{
			blipPropertScouterComponent.SpottedGroupID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
