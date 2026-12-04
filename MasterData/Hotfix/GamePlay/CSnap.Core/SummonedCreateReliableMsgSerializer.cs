#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SummonedCreateReliableMsgSerializer : ComponentSerializer<SummonedCreateReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 61;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		int3 int9 = default;
		int9.x = lhs.ReadInt();
		int9.y = lhs.ReadInt();
		int9.z = lhs.ReadInt();
		int3 int10 = default;
		int10.x = rhs.ReadInt();
		int10.y = rhs.ReadInt();
		int10.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int9 - int10) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int9, int10);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SummonedCreateReliableMsg summonedCreateReliableMsg = ComponentSerializer<SummonedCreateReliableMsg>.Cast(lhs);
		SummonedCreateReliableMsg summonedCreateReliableMsg2 = ComponentSerializer<SummonedCreateReliableMsg>.Cast(rhs);
		if (summonedCreateReliableMsg == null || summonedCreateReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(summonedCreateReliableMsg.SpawnPos - summonedCreateReliableMsg2.SpawnPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(summonedCreateReliableMsg.SpawnEuler - summonedCreateReliableMsg2.SpawnEuler) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(summonedCreateReliableMsg.SpawnDir - summonedCreateReliableMsg2.SpawnDir) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.CasterEntityId.Equals(summonedCreateReliableMsg2.CasterEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.SummonerEntityId.Equals(summonedCreateReliableMsg2.SummonerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.InstanceId.Equals(summonedCreateReliableMsg2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.BindBullet.Equals(summonedCreateReliableMsg2.BindBullet);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.Consumed.Equals(summonedCreateReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.RequestFrame.Equals(summonedCreateReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.CheckEntityID.Equals(summonedCreateReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.CheckKeepFrame.Equals(summonedCreateReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedCreateReliableMsg.UnDiscard.Equals(summonedCreateReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && summonedCreateReliableMsg.WaitCheckEntity.Equals(summonedCreateReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SummonedCreateReliableMsg summonedCreateReliableMsg = ComponentSerializer<SummonedCreateReliableMsg>.Cast(from);
		SummonedCreateReliableMsg summonedCreateReliableMsg2 = ComponentSerializer<SummonedCreateReliableMsg>.Cast(to);
		if (summonedCreateReliableMsg != null && summonedCreateReliableMsg2 != null)
		{
			summonedCreateReliableMsg2.SpawnPos = summonedCreateReliableMsg.SpawnPos;
			summonedCreateReliableMsg2.SpawnEuler = summonedCreateReliableMsg.SpawnEuler;
			summonedCreateReliableMsg2.SpawnDir = summonedCreateReliableMsg.SpawnDir;
			summonedCreateReliableMsg2.CasterEntityId = summonedCreateReliableMsg.CasterEntityId;
			summonedCreateReliableMsg2.SummonerEntityId = summonedCreateReliableMsg.SummonerEntityId;
			summonedCreateReliableMsg2.InstanceId = summonedCreateReliableMsg.InstanceId;
			summonedCreateReliableMsg2.BindBullet = summonedCreateReliableMsg.BindBullet;
			summonedCreateReliableMsg2.Consumed = summonedCreateReliableMsg.Consumed;
			summonedCreateReliableMsg2.RequestFrame = summonedCreateReliableMsg.RequestFrame;
			summonedCreateReliableMsg2.CheckEntityID = summonedCreateReliableMsg.CheckEntityID;
			summonedCreateReliableMsg2.CheckKeepFrame = summonedCreateReliableMsg.CheckKeepFrame;
			summonedCreateReliableMsg2.UnDiscard = summonedCreateReliableMsg.UnDiscard;
			summonedCreateReliableMsg2.WaitCheckEntity = summonedCreateReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SummonedCreateReliableMsg summonedCreateReliableMsg = ComponentSerializer<SummonedCreateReliableMsg>.Cast(component);
		if (summonedCreateReliableMsg != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(summonedCreateReliableMsg.SpawnPos.x * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnPos.y * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnPos.z * 1000f));
			stream.AddInt((int)math.round(summonedCreateReliableMsg.SpawnEuler.x * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnEuler.y * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnEuler.z * 1000f));
			stream.AddInt((int)math.round(summonedCreateReliableMsg.SpawnDir.x * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnDir.y * 1000f)).AddInt((int)math.round(summonedCreateReliableMsg.SpawnDir.z * 1000f));
			stream.AddUInt(summonedCreateReliableMsg.CasterEntityId);
			stream.AddUInt(summonedCreateReliableMsg.SummonerEntityId);
			stream.AddInt(summonedCreateReliableMsg.InstanceId);
			stream.AddUInt(summonedCreateReliableMsg.RequestFrame);
			stream.AddUInt(summonedCreateReliableMsg.CheckEntityID);
			stream.AddUInt(summonedCreateReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (summonedCreateReliableMsg.BindBullet)
			{
				num |= 1;
			}
			if (summonedCreateReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (summonedCreateReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (summonedCreateReliableMsg.WaitCheckEntity)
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
		SummonedCreateReliableMsg summonedCreateReliableMsg = ComponentSerializer<SummonedCreateReliableMsg>.Cast(component);
		if (summonedCreateReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != summonedCreateReliableMsg.SpawnPos;
		if (bool5.x || bool5.y || bool5.z)
		{
			summonedCreateReliableMsg.SpawnPos = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != summonedCreateReliableMsg.SpawnEuler;
		if (bool6.x || bool6.y || bool6.z)
		{
			summonedCreateReliableMsg.SpawnEuler = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != summonedCreateReliableMsg.SpawnDir;
		if (bool7.x || bool7.y || bool7.z)
		{
			summonedCreateReliableMsg.SpawnDir = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != summonedCreateReliableMsg.CasterEntityId)
		{
			summonedCreateReliableMsg.CasterEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != summonedCreateReliableMsg.SummonerEntityId)
		{
			summonedCreateReliableMsg.SummonerEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != summonedCreateReliableMsg.InstanceId)
		{
			summonedCreateReliableMsg.InstanceId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != summonedCreateReliableMsg.RequestFrame)
		{
			summonedCreateReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != summonedCreateReliableMsg.CheckEntityID)
		{
			summonedCreateReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != summonedCreateReliableMsg.CheckKeepFrame)
		{
			summonedCreateReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		summonedCreateReliableMsg.BindBullet = (num7 & 1) != 0;
		summonedCreateReliableMsg.Consumed = (num7 & 2) != 0;
		summonedCreateReliableMsg.UnDiscard = (num7 & 4) != 0;
		summonedCreateReliableMsg.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
