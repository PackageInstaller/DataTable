#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerWaitRespawnComponentSerializer : ComponentSerializer<PlayerWaitRespawnComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 20;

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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerWaitRespawnComponent playerWaitRespawnComponent = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(lhs);
		PlayerWaitRespawnComponent playerWaitRespawnComponent2 = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(rhs);
		if (playerWaitRespawnComponent == null || playerWaitRespawnComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerWaitRespawnComponent.DeadCameraAtFrame.Equals(playerWaitRespawnComponent2.DeadCameraAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerWaitRespawnComponent.WaitRespawnPhaseAtFrame.Equals(playerWaitRespawnComponent2.WaitRespawnPhaseAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerWaitRespawnComponent.RespawnAtFrame.Equals(playerWaitRespawnComponent2.RespawnAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerWaitRespawnComponent.RescueStartFrame.Equals(playerWaitRespawnComponent2.RescueStartFrame);
		if (!flag)
		{
			return flag;
		}
		return flag && playerWaitRespawnComponent.RescueEndFrame.Equals(playerWaitRespawnComponent2.RescueEndFrame);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerWaitRespawnComponent playerWaitRespawnComponent = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(from);
		PlayerWaitRespawnComponent playerWaitRespawnComponent2 = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(to);
		if (playerWaitRespawnComponent != null && playerWaitRespawnComponent2 != null)
		{
			playerWaitRespawnComponent2.DeadCameraAtFrame = playerWaitRespawnComponent.DeadCameraAtFrame;
			playerWaitRespawnComponent2.WaitRespawnPhaseAtFrame = playerWaitRespawnComponent.WaitRespawnPhaseAtFrame;
			playerWaitRespawnComponent2.RespawnAtFrame = playerWaitRespawnComponent.RespawnAtFrame;
			playerWaitRespawnComponent2.RescueStartFrame = playerWaitRespawnComponent.RescueStartFrame;
			playerWaitRespawnComponent2.RescueEndFrame = playerWaitRespawnComponent.RescueEndFrame;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerWaitRespawnComponent playerWaitRespawnComponent = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(component);
		if (playerWaitRespawnComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerWaitRespawnComponent.DeadCameraAtFrame);
			stream.AddUInt(playerWaitRespawnComponent.WaitRespawnPhaseAtFrame);
			stream.AddUInt(playerWaitRespawnComponent.RespawnAtFrame);
			stream.AddUInt(playerWaitRespawnComponent.RescueStartFrame);
			stream.AddUInt(playerWaitRespawnComponent.RescueEndFrame);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerWaitRespawnComponent playerWaitRespawnComponent = ComponentSerializer<PlayerWaitRespawnComponent>.Cast(component);
		if (playerWaitRespawnComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerWaitRespawnComponent.DeadCameraAtFrame)
		{
			playerWaitRespawnComponent.DeadCameraAtFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerWaitRespawnComponent.WaitRespawnPhaseAtFrame)
		{
			playerWaitRespawnComponent.WaitRespawnPhaseAtFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != playerWaitRespawnComponent.RespawnAtFrame)
		{
			playerWaitRespawnComponent.RespawnAtFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != playerWaitRespawnComponent.RescueStartFrame)
		{
			playerWaitRespawnComponent.RescueStartFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != playerWaitRespawnComponent.RescueEndFrame)
		{
			playerWaitRespawnComponent.RescueEndFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
