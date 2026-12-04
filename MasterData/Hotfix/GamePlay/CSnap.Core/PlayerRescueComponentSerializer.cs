#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerRescueComponentSerializer : ComponentSerializer<PlayerRescueComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 16;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerRescueComponent playerRescueComponent = ComponentSerializer<PlayerRescueComponent>.Cast(lhs);
		PlayerRescueComponent playerRescueComponent2 = ComponentSerializer<PlayerRescueComponent>.Cast(rhs);
		if (playerRescueComponent == null || playerRescueComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerRescueComponent.PlayerEntityId.Equals(playerRescueComponent2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerRescueComponent.RescuedNum.Equals(playerRescueComponent2.RescuedNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerRescueComponent.SelfRescuedIconNum.Equals(playerRescueComponent2.SelfRescuedIconNum);
		if (!flag)
		{
			return flag;
		}
		return flag && playerRescueComponent.NextRescuedNeedIconNum.Equals(playerRescueComponent2.NextRescuedNeedIconNum);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerRescueComponent playerRescueComponent = ComponentSerializer<PlayerRescueComponent>.Cast(from);
		PlayerRescueComponent playerRescueComponent2 = ComponentSerializer<PlayerRescueComponent>.Cast(to);
		if (playerRescueComponent != null && playerRescueComponent2 != null)
		{
			playerRescueComponent2.PlayerEntityId = playerRescueComponent.PlayerEntityId;
			playerRescueComponent2.RescuedNum = playerRescueComponent.RescuedNum;
			playerRescueComponent2.SelfRescuedIconNum = playerRescueComponent.SelfRescuedIconNum;
			playerRescueComponent2.NextRescuedNeedIconNum = playerRescueComponent.NextRescuedNeedIconNum;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerRescueComponent playerRescueComponent = ComponentSerializer<PlayerRescueComponent>.Cast(component);
		if (playerRescueComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerRescueComponent.PlayerEntityId);
			stream.AddUInt(playerRescueComponent.RescuedNum);
			stream.AddUInt(playerRescueComponent.SelfRescuedIconNum);
			stream.AddUInt(playerRescueComponent.NextRescuedNeedIconNum);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerRescueComponent playerRescueComponent = ComponentSerializer<PlayerRescueComponent>.Cast(component);
		if (playerRescueComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerRescueComponent.PlayerEntityId)
		{
			playerRescueComponent.PlayerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerRescueComponent.RescuedNum)
		{
			playerRescueComponent.RescuedNum = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != playerRescueComponent.SelfRescuedIconNum)
		{
			playerRescueComponent.SelfRescuedIconNum = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != playerRescueComponent.NextRescuedNeedIconNum)
		{
			playerRescueComponent.NextRescuedNeedIconNum = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
