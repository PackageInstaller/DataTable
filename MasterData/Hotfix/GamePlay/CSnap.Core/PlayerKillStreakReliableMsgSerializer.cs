#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerKillStreakReliableMsgSerializer : ComponentSerializer<PlayerKillStreakReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 30;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<EnemyKillInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<EnemyKillInfo>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(lhs);
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg2 = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(rhs);
		if (playerKillStreakReliableMsg == null || playerKillStreakReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && playerKillStreakReliableMsg.PlayerEntityId.Equals(playerKillStreakReliableMsg2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.LastAliveKill.Equals(playerKillStreakReliableMsg2.LastAliveKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.AliveKill.Equals(playerKillStreakReliableMsg2.AliveKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.KillStreak.Equals(playerKillStreakReliableMsg2.KillStreak);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.KillStreaks == playerKillStreakReliableMsg2.KillStreaks;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.Consumed.Equals(playerKillStreakReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.RequestFrame.Equals(playerKillStreakReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.CheckEntityID.Equals(playerKillStreakReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.CheckKeepFrame.Equals(playerKillStreakReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerKillStreakReliableMsg.UnDiscard.Equals(playerKillStreakReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && playerKillStreakReliableMsg.WaitCheckEntity.Equals(playerKillStreakReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(from);
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg2 = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(to);
		if (playerKillStreakReliableMsg == null || playerKillStreakReliableMsg2 == null)
		{
			return;
		}
		playerKillStreakReliableMsg2.PlayerEntityId = playerKillStreakReliableMsg.PlayerEntityId;
		playerKillStreakReliableMsg2.LastAliveKill = playerKillStreakReliableMsg.LastAliveKill;
		playerKillStreakReliableMsg2.AliveKill = playerKillStreakReliableMsg.AliveKill;
		playerKillStreakReliableMsg2.KillStreak = playerKillStreakReliableMsg.KillStreak;
		playerKillStreakReliableMsg2.KillStreaks.Clear();
		foreach (EnemyKillInfo killStreak in playerKillStreakReliableMsg.KillStreaks)
		{
			playerKillStreakReliableMsg2.KillStreaks.Add(killStreak);
		}
		playerKillStreakReliableMsg2.KillStreaks.Version = playerKillStreakReliableMsg.KillStreaks.Version;
		playerKillStreakReliableMsg2.Consumed = playerKillStreakReliableMsg.Consumed;
		playerKillStreakReliableMsg2.RequestFrame = playerKillStreakReliableMsg.RequestFrame;
		playerKillStreakReliableMsg2.CheckEntityID = playerKillStreakReliableMsg.CheckEntityID;
		playerKillStreakReliableMsg2.CheckKeepFrame = playerKillStreakReliableMsg.CheckKeepFrame;
		playerKillStreakReliableMsg2.UnDiscard = playerKillStreakReliableMsg.UnDiscard;
		playerKillStreakReliableMsg2.WaitCheckEntity = playerKillStreakReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(component);
		if (playerKillStreakReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(playerKillStreakReliableMsg.PlayerEntityId);
			stream.AddUInt(playerKillStreakReliableMsg.LastAliveKill);
			stream.AddUInt(playerKillStreakReliableMsg.AliveKill);
			stream.AddUInt(playerKillStreakReliableMsg.KillStreak);
			stream.AddValueVersionList(playerKillStreakReliableMsg.KillStreaks);
			stream.AddUInt(playerKillStreakReliableMsg.RequestFrame);
			stream.AddUInt(playerKillStreakReliableMsg.CheckEntityID);
			stream.AddUInt(playerKillStreakReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (playerKillStreakReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (playerKillStreakReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (playerKillStreakReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerKillStreakReliableMsg playerKillStreakReliableMsg = ComponentSerializer<PlayerKillStreakReliableMsg>.Cast(component);
		if (playerKillStreakReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != playerKillStreakReliableMsg.PlayerEntityId)
		{
			playerKillStreakReliableMsg.PlayerEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerKillStreakReliableMsg.LastAliveKill)
		{
			playerKillStreakReliableMsg.LastAliveKill = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != playerKillStreakReliableMsg.AliveKill)
		{
			playerKillStreakReliableMsg.AliveKill = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != playerKillStreakReliableMsg.KillStreak)
		{
			playerKillStreakReliableMsg.KillStreak = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerKillStreakReliableMsg.KillStreaks);
		}
		else
		{
			stream.ReadValueVersionList(playerKillStreakReliableMsg.KillStreaks);
		}
		uint num5 = stream.ReadUInt();
		if (num5 != playerKillStreakReliableMsg.RequestFrame)
		{
			playerKillStreakReliableMsg.RequestFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != playerKillStreakReliableMsg.CheckEntityID)
		{
			playerKillStreakReliableMsg.CheckEntityID = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != playerKillStreakReliableMsg.CheckKeepFrame)
		{
			playerKillStreakReliableMsg.CheckKeepFrame = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		playerKillStreakReliableMsg.Consumed = (num8 & 1) != 0;
		playerKillStreakReliableMsg.UnDiscard = (num8 & 2) != 0;
		playerKillStreakReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
