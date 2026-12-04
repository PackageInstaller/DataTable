#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerKillStreakComponentSerializer : ComponentSerializer<PlayerKillStreakComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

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
		PlayerKillStreakComponent playerKillStreakComponent = ComponentSerializer<PlayerKillStreakComponent>.Cast(lhs);
		PlayerKillStreakComponent playerKillStreakComponent2 = ComponentSerializer<PlayerKillStreakComponent>.Cast(rhs);
		if (playerKillStreakComponent == null || playerKillStreakComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerKillStreakComponent.CurDeadStreakWithOutKill.Equals(playerKillStreakComponent2.CurDeadStreakWithOutKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakComponent.CurKillStreak.Equals(playerKillStreakComponent2.CurKillStreak);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakComponent.AliveKill.Equals(playerKillStreakComponent2.AliveKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakComponent.BountyKillNum.Equals(playerKillStreakComponent2.BountyKillNum);
		if (!flag)
		{
			return flag;
		}
		return flag && playerKillStreakComponent.EndFrame.Equals(playerKillStreakComponent2.EndFrame);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerKillStreakComponent playerKillStreakComponent = ComponentSerializer<PlayerKillStreakComponent>.Cast(from);
		PlayerKillStreakComponent playerKillStreakComponent2 = ComponentSerializer<PlayerKillStreakComponent>.Cast(to);
		if (playerKillStreakComponent != null && playerKillStreakComponent2 != null)
		{
			playerKillStreakComponent2.CurDeadStreakWithOutKill = playerKillStreakComponent.CurDeadStreakWithOutKill;
			playerKillStreakComponent2.CurKillStreak = playerKillStreakComponent.CurKillStreak;
			playerKillStreakComponent2.AliveKill = playerKillStreakComponent.AliveKill;
			playerKillStreakComponent2.BountyKillNum = playerKillStreakComponent.BountyKillNum;
			playerKillStreakComponent2.EndFrame = playerKillStreakComponent.EndFrame;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerKillStreakComponent playerKillStreakComponent = ComponentSerializer<PlayerKillStreakComponent>.Cast(component);
		if (playerKillStreakComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerKillStreakComponent.CurDeadStreakWithOutKill);
			stream.AddUInt(playerKillStreakComponent.CurKillStreak);
			stream.AddUInt(playerKillStreakComponent.AliveKill);
			stream.AddUInt(playerKillStreakComponent.BountyKillNum);
			stream.AddUInt(playerKillStreakComponent.EndFrame);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerKillStreakComponent playerKillStreakComponent = ComponentSerializer<PlayerKillStreakComponent>.Cast(component);
		if (playerKillStreakComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerKillStreakComponent.CurDeadStreakWithOutKill)
		{
			playerKillStreakComponent.CurDeadStreakWithOutKill = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerKillStreakComponent.CurKillStreak)
		{
			playerKillStreakComponent.CurKillStreak = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != playerKillStreakComponent.AliveKill)
		{
			playerKillStreakComponent.AliveKill = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != playerKillStreakComponent.BountyKillNum)
		{
			playerKillStreakComponent.BountyKillNum = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != playerKillStreakComponent.EndFrame)
		{
			playerKillStreakComponent.EndFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
