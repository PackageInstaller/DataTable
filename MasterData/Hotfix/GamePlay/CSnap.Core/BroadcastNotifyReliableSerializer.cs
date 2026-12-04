#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BroadcastNotifyReliableSerializer : ComponentSerializer<BroadcastNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 36;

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
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		ETeam eTeam = (ETeam)lhs.ReadInt();
		ETeam eTeam2 = (ETeam)rhs.ReadInt();
		flag = flag && eTeam.ValueEquals(eTeam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, eTeam, eTeam2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BroadcastNotifyReliable broadcastNotifyReliable = ComponentSerializer<BroadcastNotifyReliable>.Cast(lhs);
		BroadcastNotifyReliable broadcastNotifyReliable2 = ComponentSerializer<BroadcastNotifyReliable>.Cast(rhs);
		if (broadcastNotifyReliable == null || broadcastNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && broadcastNotifyReliable.TipsID.Equals(broadcastNotifyReliable2.TipsID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.TipsParam.Equals(broadcastNotifyReliable2.TipsParam);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.BreakState.Equals(broadcastNotifyReliable2.BreakState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.TeamId.ValueEquals(broadcastNotifyReliable2.TeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.Consumed.Equals(broadcastNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.RequestFrame.Equals(broadcastNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.CheckEntityID.Equals(broadcastNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.CheckKeepFrame.Equals(broadcastNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && broadcastNotifyReliable.UnDiscard.Equals(broadcastNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && broadcastNotifyReliable.WaitCheckEntity.Equals(broadcastNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BroadcastNotifyReliable broadcastNotifyReliable = ComponentSerializer<BroadcastNotifyReliable>.Cast(from);
		BroadcastNotifyReliable broadcastNotifyReliable2 = ComponentSerializer<BroadcastNotifyReliable>.Cast(to);
		if (broadcastNotifyReliable != null && broadcastNotifyReliable2 != null)
		{
			broadcastNotifyReliable2.TipsID = broadcastNotifyReliable.TipsID;
			broadcastNotifyReliable2.TipsParam = broadcastNotifyReliable.TipsParam;
			broadcastNotifyReliable2.BreakState = broadcastNotifyReliable.BreakState;
			broadcastNotifyReliable2.TeamId = broadcastNotifyReliable.TeamId;
			broadcastNotifyReliable2.Consumed = broadcastNotifyReliable.Consumed;
			broadcastNotifyReliable2.RequestFrame = broadcastNotifyReliable.RequestFrame;
			broadcastNotifyReliable2.CheckEntityID = broadcastNotifyReliable.CheckEntityID;
			broadcastNotifyReliable2.CheckKeepFrame = broadcastNotifyReliable.CheckKeepFrame;
			broadcastNotifyReliable2.UnDiscard = broadcastNotifyReliable.UnDiscard;
			broadcastNotifyReliable2.WaitCheckEntity = broadcastNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BroadcastNotifyReliable broadcastNotifyReliable = ComponentSerializer<BroadcastNotifyReliable>.Cast(component);
		if (broadcastNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(broadcastNotifyReliable.TipsID);
			stream.AddString(broadcastNotifyReliable.TipsParam);
			stream.AddInt((int)broadcastNotifyReliable.TeamId);
			stream.AddUInt(broadcastNotifyReliable.RequestFrame);
			stream.AddUInt(broadcastNotifyReliable.CheckEntityID);
			stream.AddUInt(broadcastNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (broadcastNotifyReliable.BreakState)
			{
				num |= 1;
			}
			if (broadcastNotifyReliable.Consumed)
			{
				num |= 2;
			}
			if (broadcastNotifyReliable.UnDiscard)
			{
				num |= 4;
			}
			if (broadcastNotifyReliable.WaitCheckEntity)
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
		BroadcastNotifyReliable broadcastNotifyReliable = ComponentSerializer<BroadcastNotifyReliable>.Cast(component);
		if (broadcastNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != broadcastNotifyReliable.TipsID)
		{
			broadcastNotifyReliable.TipsID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			broadcastNotifyReliable.TipsParam = stream.ReadString();
		}
		else
		{
			broadcastNotifyReliable.TipsParam = stream.ReadString();
		}
		ETeam eTeam = (ETeam)stream.ReadInt();
		if (eTeam != broadcastNotifyReliable.TeamId)
		{
			broadcastNotifyReliable.TeamId = eTeam;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != broadcastNotifyReliable.RequestFrame)
		{
			broadcastNotifyReliable.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != broadcastNotifyReliable.CheckEntityID)
		{
			broadcastNotifyReliable.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != broadcastNotifyReliable.CheckKeepFrame)
		{
			broadcastNotifyReliable.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		broadcastNotifyReliable.BreakState = (num5 & 1) != 0;
		broadcastNotifyReliable.Consumed = (num5 & 2) != 0;
		broadcastNotifyReliable.UnDiscard = (num5 & 4) != 0;
		broadcastNotifyReliable.WaitCheckEntity = (num5 & 8) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
