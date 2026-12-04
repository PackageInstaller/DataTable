#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class DeathInfoReliableMsgSerializer : ComponentSerializer<DeathInfoReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 54;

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
		EHitGroup eHitGroup = (EHitGroup)lhs.ReadByte();
		EHitGroup eHitGroup2 = (EHitGroup)rhs.ReadByte();
		flag = flag && eHitGroup.ValueEquals(eHitGroup2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eHitGroup, eHitGroup2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 13, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		uint num21 = lhs.ReadUInt();
		uint num22 = rhs.ReadUInt();
		flag = flag && num21.Equals(num22);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 14, local :{1}, remote:{2}", GetType().Name, num21, num22);
			return flag;
		}
		uint num23 = lhs.ReadUInt();
		uint num24 = rhs.ReadUInt();
		flag = flag && num23.Equals(num24);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 15, local :{1}, remote:{2}", GetType().Name, num23, num24);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DeathInfoReliableMsg deathInfoReliableMsg = ComponentSerializer<DeathInfoReliableMsg>.Cast(lhs);
		DeathInfoReliableMsg deathInfoReliableMsg2 = ComponentSerializer<DeathInfoReliableMsg>.Cast(rhs);
		if (deathInfoReliableMsg == null || deathInfoReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && deathInfoReliableMsg.KilledRoleEntity.Equals(deathInfoReliableMsg2.KilledRoleEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.KilledPlayerEntity.Equals(deathInfoReliableMsg2.KilledPlayerEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.HitGroup.ValueEquals(deathInfoReliableMsg2.HitGroup);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.KillerEntity.Equals(deathInfoReliableMsg2.KillerEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.KillCreditRoleEntity.Equals(deathInfoReliableMsg2.KillCreditRoleEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.KillerStreak.Equals(deathInfoReliableMsg2.KillerStreak);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.DeadStreak.Equals(deathInfoReliableMsg2.DeadStreak);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.AliveKillNum.Equals(deathInfoReliableMsg2.AliveKillNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.BountyKillNum.Equals(deathInfoReliableMsg2.BountyKillNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.KillerPlayerEntity.Equals(deathInfoReliableMsg2.KillerPlayerEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.AssistEntityLst == deathInfoReliableMsg2.AssistEntityLst;
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.IsFirstKill.Equals(deathInfoReliableMsg2.IsFirstKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.Consumed.Equals(deathInfoReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.RequestFrame.Equals(deathInfoReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.CheckEntityID.Equals(deathInfoReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.CheckKeepFrame.Equals(deathInfoReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && deathInfoReliableMsg.UnDiscard.Equals(deathInfoReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && deathInfoReliableMsg.WaitCheckEntity.Equals(deathInfoReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DeathInfoReliableMsg deathInfoReliableMsg = ComponentSerializer<DeathInfoReliableMsg>.Cast(from);
		DeathInfoReliableMsg deathInfoReliableMsg2 = ComponentSerializer<DeathInfoReliableMsg>.Cast(to);
		if (deathInfoReliableMsg == null || deathInfoReliableMsg2 == null)
		{
			return;
		}
		deathInfoReliableMsg2.KilledRoleEntity = deathInfoReliableMsg.KilledRoleEntity;
		deathInfoReliableMsg2.KilledPlayerEntity = deathInfoReliableMsg.KilledPlayerEntity;
		deathInfoReliableMsg2.HitGroup = deathInfoReliableMsg.HitGroup;
		deathInfoReliableMsg2.KillerEntity = deathInfoReliableMsg.KillerEntity;
		deathInfoReliableMsg2.KillCreditRoleEntity = deathInfoReliableMsg.KillCreditRoleEntity;
		deathInfoReliableMsg2.KillerStreak = deathInfoReliableMsg.KillerStreak;
		deathInfoReliableMsg2.DeadStreak = deathInfoReliableMsg.DeadStreak;
		deathInfoReliableMsg2.AliveKillNum = deathInfoReliableMsg.AliveKillNum;
		deathInfoReliableMsg2.BountyKillNum = deathInfoReliableMsg.BountyKillNum;
		deathInfoReliableMsg2.KillerPlayerEntity = deathInfoReliableMsg.KillerPlayerEntity;
		deathInfoReliableMsg2.AssistEntityLst.Clear();
		foreach (uint item in deathInfoReliableMsg.AssistEntityLst)
		{
			deathInfoReliableMsg2.AssistEntityLst.Add(item);
		}
		deathInfoReliableMsg2.AssistEntityLst.Version = deathInfoReliableMsg.AssistEntityLst.Version;
		deathInfoReliableMsg2.IsFirstKill = deathInfoReliableMsg.IsFirstKill;
		deathInfoReliableMsg2.Consumed = deathInfoReliableMsg.Consumed;
		deathInfoReliableMsg2.RequestFrame = deathInfoReliableMsg.RequestFrame;
		deathInfoReliableMsg2.CheckEntityID = deathInfoReliableMsg.CheckEntityID;
		deathInfoReliableMsg2.CheckKeepFrame = deathInfoReliableMsg.CheckKeepFrame;
		deathInfoReliableMsg2.UnDiscard = deathInfoReliableMsg.UnDiscard;
		deathInfoReliableMsg2.WaitCheckEntity = deathInfoReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DeathInfoReliableMsg deathInfoReliableMsg = ComponentSerializer<DeathInfoReliableMsg>.Cast(component);
		if (deathInfoReliableMsg != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddUInt(deathInfoReliableMsg.KilledRoleEntity);
			stream.AddUInt(deathInfoReliableMsg.KilledPlayerEntity);
			stream.AddByte((byte)deathInfoReliableMsg.HitGroup);
			stream.AddUInt(deathInfoReliableMsg.KillerEntity);
			stream.AddUInt(deathInfoReliableMsg.KillCreditRoleEntity);
			stream.AddUInt(deathInfoReliableMsg.KillerStreak);
			stream.AddUInt(deathInfoReliableMsg.DeadStreak);
			stream.AddUInt(deathInfoReliableMsg.AliveKillNum);
			stream.AddUInt(deathInfoReliableMsg.BountyKillNum);
			stream.AddUInt(deathInfoReliableMsg.KillerPlayerEntity);
			stream.AddValueVersionList(deathInfoReliableMsg.AssistEntityLst);
			stream.AddUInt(deathInfoReliableMsg.RequestFrame);
			stream.AddUInt(deathInfoReliableMsg.CheckEntityID);
			stream.AddUInt(deathInfoReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (deathInfoReliableMsg.IsFirstKill)
			{
				num |= 1;
			}
			if (deathInfoReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (deathInfoReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (deathInfoReliableMsg.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		DeathInfoReliableMsg deathInfoReliableMsg = ComponentSerializer<DeathInfoReliableMsg>.Cast(component);
		if (deathInfoReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		uint num = stream.ReadUInt();
		if (num != deathInfoReliableMsg.KilledRoleEntity)
		{
			deathInfoReliableMsg.KilledRoleEntity = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != deathInfoReliableMsg.KilledPlayerEntity)
		{
			deathInfoReliableMsg.KilledPlayerEntity = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EHitGroup eHitGroup = (EHitGroup)stream.ReadByte();
		if (eHitGroup != deathInfoReliableMsg.HitGroup)
		{
			deathInfoReliableMsg.HitGroup = eHitGroup;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != deathInfoReliableMsg.KillerEntity)
		{
			deathInfoReliableMsg.KillerEntity = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != deathInfoReliableMsg.KillCreditRoleEntity)
		{
			deathInfoReliableMsg.KillCreditRoleEntity = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != deathInfoReliableMsg.KillerStreak)
		{
			deathInfoReliableMsg.KillerStreak = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != deathInfoReliableMsg.DeadStreak)
		{
			deathInfoReliableMsg.DeadStreak = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != deathInfoReliableMsg.AliveKillNum)
		{
			deathInfoReliableMsg.AliveKillNum = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != deathInfoReliableMsg.BountyKillNum)
		{
			deathInfoReliableMsg.BountyKillNum = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != deathInfoReliableMsg.KillerPlayerEntity)
		{
			deathInfoReliableMsg.KillerPlayerEntity = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(deathInfoReliableMsg.AssistEntityLst);
		}
		else
		{
			stream.ReadValueVersionList(deathInfoReliableMsg.AssistEntityLst);
		}
		uint num10 = stream.ReadUInt();
		if (num10 != deathInfoReliableMsg.RequestFrame)
		{
			deathInfoReliableMsg.RequestFrame = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num11 = stream.ReadUInt();
		if (num11 != deathInfoReliableMsg.CheckEntityID)
		{
			deathInfoReliableMsg.CheckEntityID = num11;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num12 = stream.ReadUInt();
		if (num12 != deathInfoReliableMsg.CheckKeepFrame)
		{
			deathInfoReliableMsg.CheckKeepFrame = num12;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num13 = stream.ReadByte();
		deathInfoReliableMsg.IsFirstKill = (num13 & 1) != 0;
		deathInfoReliableMsg.Consumed = (num13 & 2) != 0;
		deathInfoReliableMsg.UnDiscard = (num13 & 4) != 0;
		deathInfoReliableMsg.WaitCheckEntity = (num13 & 8) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
