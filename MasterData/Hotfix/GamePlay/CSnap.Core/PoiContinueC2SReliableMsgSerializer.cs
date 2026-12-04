#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PoiContinueC2SReliableMsgSerializer : ComponentSerializer<PoiContinueC2SReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EPoiContinueVoteType ePoiContinueVoteType = (EPoiContinueVoteType)lhs.ReadInt();
		EPoiContinueVoteType ePoiContinueVoteType2 = (EPoiContinueVoteType)rhs.ReadInt();
		flag = flag && ePoiContinueVoteType.ValueEquals(ePoiContinueVoteType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, ePoiContinueVoteType, ePoiContinueVoteType2);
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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(lhs);
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg2 = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(rhs);
		if (poiContinueC2SReliableMsg == null || poiContinueC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && poiContinueC2SReliableMsg.VoteType.ValueEquals(poiContinueC2SReliableMsg2.VoteType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.CurTowerStage.Equals(poiContinueC2SReliableMsg2.CurTowerStage);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.playerId.Equals(poiContinueC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.isAgree.Equals(poiContinueC2SReliableMsg2.isAgree);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.Consumed.Equals(poiContinueC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.RequestFrame.Equals(poiContinueC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.CheckEntityID.Equals(poiContinueC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.CheckKeepFrame.Equals(poiContinueC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && poiContinueC2SReliableMsg.UnDiscard.Equals(poiContinueC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && poiContinueC2SReliableMsg.WaitCheckEntity.Equals(poiContinueC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(from);
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg2 = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(to);
		if (poiContinueC2SReliableMsg != null && poiContinueC2SReliableMsg2 != null)
		{
			poiContinueC2SReliableMsg2.VoteType = poiContinueC2SReliableMsg.VoteType;
			poiContinueC2SReliableMsg2.CurTowerStage = poiContinueC2SReliableMsg.CurTowerStage;
			poiContinueC2SReliableMsg2.playerId = poiContinueC2SReliableMsg.playerId;
			poiContinueC2SReliableMsg2.isAgree = poiContinueC2SReliableMsg.isAgree;
			poiContinueC2SReliableMsg2.Consumed = poiContinueC2SReliableMsg.Consumed;
			poiContinueC2SReliableMsg2.RequestFrame = poiContinueC2SReliableMsg.RequestFrame;
			poiContinueC2SReliableMsg2.CheckEntityID = poiContinueC2SReliableMsg.CheckEntityID;
			poiContinueC2SReliableMsg2.CheckKeepFrame = poiContinueC2SReliableMsg.CheckKeepFrame;
			poiContinueC2SReliableMsg2.UnDiscard = poiContinueC2SReliableMsg.UnDiscard;
			poiContinueC2SReliableMsg2.WaitCheckEntity = poiContinueC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(component);
		if (poiContinueC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)poiContinueC2SReliableMsg.VoteType);
			stream.AddInt(poiContinueC2SReliableMsg.CurTowerStage);
			stream.AddUInt(poiContinueC2SReliableMsg.playerId);
			stream.AddUInt(poiContinueC2SReliableMsg.RequestFrame);
			stream.AddUInt(poiContinueC2SReliableMsg.CheckEntityID);
			stream.AddUInt(poiContinueC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (poiContinueC2SReliableMsg.isAgree)
			{
				num |= 1;
			}
			if (poiContinueC2SReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (poiContinueC2SReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (poiContinueC2SReliableMsg.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ComponentSerializer<PoiContinueC2SReliableMsg>.Cast(component);
		if (poiContinueC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		EPoiContinueVoteType ePoiContinueVoteType = (EPoiContinueVoteType)stream.ReadInt();
		if (ePoiContinueVoteType != poiContinueC2SReliableMsg.VoteType)
		{
			poiContinueC2SReliableMsg.VoteType = ePoiContinueVoteType;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != poiContinueC2SReliableMsg.CurTowerStage)
		{
			poiContinueC2SReliableMsg.CurTowerStage = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != poiContinueC2SReliableMsg.playerId)
		{
			poiContinueC2SReliableMsg.playerId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != poiContinueC2SReliableMsg.RequestFrame)
		{
			poiContinueC2SReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != poiContinueC2SReliableMsg.CheckEntityID)
		{
			poiContinueC2SReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != poiContinueC2SReliableMsg.CheckKeepFrame)
		{
			poiContinueC2SReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		poiContinueC2SReliableMsg.isAgree = (num6 & 1) != 0;
		poiContinueC2SReliableMsg.Consumed = (num6 & 2) != 0;
		poiContinueC2SReliableMsg.UnDiscard = (num6 & 4) != 0;
		poiContinueC2SReliableMsg.WaitCheckEntity = (num6 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
