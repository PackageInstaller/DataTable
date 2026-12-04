#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameAtmosphereReliableMsgSerializer : ComponentSerializer<GameAtmosphereReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(lhs);
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg2 = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(rhs);
		if (gameAtmosphereReliableMsg == null || gameAtmosphereReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && gameAtmosphereReliableMsg.LevelAtmosphereId.Equals(gameAtmosphereReliableMsg2.LevelAtmosphereId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameAtmosphereReliableMsg.Consumed.Equals(gameAtmosphereReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameAtmosphereReliableMsg.RequestFrame.Equals(gameAtmosphereReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameAtmosphereReliableMsg.CheckEntityID.Equals(gameAtmosphereReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameAtmosphereReliableMsg.CheckKeepFrame.Equals(gameAtmosphereReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameAtmosphereReliableMsg.UnDiscard.Equals(gameAtmosphereReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && gameAtmosphereReliableMsg.WaitCheckEntity.Equals(gameAtmosphereReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(from);
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg2 = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(to);
		if (gameAtmosphereReliableMsg != null && gameAtmosphereReliableMsg2 != null)
		{
			gameAtmosphereReliableMsg2.LevelAtmosphereId = gameAtmosphereReliableMsg.LevelAtmosphereId;
			gameAtmosphereReliableMsg2.Consumed = gameAtmosphereReliableMsg.Consumed;
			gameAtmosphereReliableMsg2.RequestFrame = gameAtmosphereReliableMsg.RequestFrame;
			gameAtmosphereReliableMsg2.CheckEntityID = gameAtmosphereReliableMsg.CheckEntityID;
			gameAtmosphereReliableMsg2.CheckKeepFrame = gameAtmosphereReliableMsg.CheckKeepFrame;
			gameAtmosphereReliableMsg2.UnDiscard = gameAtmosphereReliableMsg.UnDiscard;
			gameAtmosphereReliableMsg2.WaitCheckEntity = gameAtmosphereReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(component);
		if (gameAtmosphereReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(gameAtmosphereReliableMsg.LevelAtmosphereId);
			stream.AddUInt(gameAtmosphereReliableMsg.RequestFrame);
			stream.AddUInt(gameAtmosphereReliableMsg.CheckEntityID);
			stream.AddUInt(gameAtmosphereReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (gameAtmosphereReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (gameAtmosphereReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (gameAtmosphereReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		GameAtmosphereReliableMsg gameAtmosphereReliableMsg = ComponentSerializer<GameAtmosphereReliableMsg>.Cast(component);
		if (gameAtmosphereReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != gameAtmosphereReliableMsg.LevelAtmosphereId)
		{
			gameAtmosphereReliableMsg.LevelAtmosphereId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != gameAtmosphereReliableMsg.RequestFrame)
		{
			gameAtmosphereReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != gameAtmosphereReliableMsg.CheckEntityID)
		{
			gameAtmosphereReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != gameAtmosphereReliableMsg.CheckKeepFrame)
		{
			gameAtmosphereReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		gameAtmosphereReliableMsg.Consumed = (num5 & 1) != 0;
		gameAtmosphereReliableMsg.UnDiscard = (num5 & 2) != 0;
		gameAtmosphereReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
