#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerDebugComponentSerializer : ComponentSerializer<PlayerDebugComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 5;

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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerDebugComponent playerDebugComponent = ComponentSerializer<PlayerDebugComponent>.Cast(lhs);
		PlayerDebugComponent playerDebugComponent2 = ComponentSerializer<PlayerDebugComponent>.Cast(rhs);
		if (playerDebugComponent == null || playerDebugComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerDebugComponent.totalAFKTime.Equals(playerDebugComponent2.totalAFKTime);
		if (!flag)
		{
			return flag;
		}
		return flag && playerDebugComponent.gmStopAFK.Equals(playerDebugComponent2.gmStopAFK);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerDebugComponent playerDebugComponent = ComponentSerializer<PlayerDebugComponent>.Cast(from);
		PlayerDebugComponent playerDebugComponent2 = ComponentSerializer<PlayerDebugComponent>.Cast(to);
		if (playerDebugComponent != null && playerDebugComponent2 != null)
		{
			playerDebugComponent2.totalAFKTime = playerDebugComponent.totalAFKTime;
			playerDebugComponent2.gmStopAFK = playerDebugComponent.gmStopAFK;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerDebugComponent playerDebugComponent = ComponentSerializer<PlayerDebugComponent>.Cast(component);
		if (playerDebugComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(playerDebugComponent.totalAFKTime);
			ulong num = 0uL;
			if (playerDebugComponent.gmStopAFK)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerDebugComponent playerDebugComponent = ComponentSerializer<PlayerDebugComponent>.Cast(component);
		if (playerDebugComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != playerDebugComponent.totalAFKTime)
		{
			playerDebugComponent.totalAFKTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num2 = stream.ReadByte();
		playerDebugComponent.gmStopAFK = (num2 & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
