#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class S2CPayloadInitDataReliableMsgSerializer : ComponentSerializer<S2CPayloadInitDataReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 43;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(lhs);
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg2 = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(rhs);
		if (s2CPayloadInitDataReliableMsg == null || s2CPayloadInitDataReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CPayloadInitDataReliableMsg.TargetIndex_1.Equals(s2CPayloadInitDataReliableMsg2.TargetIndex_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.TargetIndex_2.Equals(s2CPayloadInitDataReliableMsg2.TargetIndex_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.BornIndex_1.Equals(s2CPayloadInitDataReliableMsg2.BornIndex_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.BornIndex_2.Equals(s2CPayloadInitDataReliableMsg2.BornIndex_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.SplinePointList == s2CPayloadInitDataReliableMsg2.SplinePointList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.SplineDisList == s2CPayloadInitDataReliableMsg2.SplineDisList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.SplinePointCount.Equals(s2CPayloadInitDataReliableMsg2.SplinePointCount);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CPayloadInitDataReliableMsg.CheckPointDis - s2CPayloadInitDataReliableMsg2.CheckPointDis) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CPayloadInitDataReliableMsg.InitMoveDis - s2CPayloadInitDataReliableMsg2.InitMoveDis) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.Consumed.Equals(s2CPayloadInitDataReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.RequestFrame.Equals(s2CPayloadInitDataReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.CheckEntityID.Equals(s2CPayloadInitDataReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.CheckKeepFrame.Equals(s2CPayloadInitDataReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadInitDataReliableMsg.UnDiscard.Equals(s2CPayloadInitDataReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CPayloadInitDataReliableMsg.WaitCheckEntity.Equals(s2CPayloadInitDataReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(from);
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg2 = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(to);
		if (s2CPayloadInitDataReliableMsg == null || s2CPayloadInitDataReliableMsg2 == null)
		{
			return;
		}
		s2CPayloadInitDataReliableMsg2.TargetIndex_1 = s2CPayloadInitDataReliableMsg.TargetIndex_1;
		s2CPayloadInitDataReliableMsg2.TargetIndex_2 = s2CPayloadInitDataReliableMsg.TargetIndex_2;
		s2CPayloadInitDataReliableMsg2.BornIndex_1 = s2CPayloadInitDataReliableMsg.BornIndex_1;
		s2CPayloadInitDataReliableMsg2.BornIndex_2 = s2CPayloadInitDataReliableMsg.BornIndex_2;
		s2CPayloadInitDataReliableMsg2.SplinePointList.Clear();
		foreach (float3 splinePoint in s2CPayloadInitDataReliableMsg.SplinePointList)
		{
			s2CPayloadInitDataReliableMsg2.SplinePointList.Add(splinePoint);
		}
		s2CPayloadInitDataReliableMsg2.SplinePointList.Version = s2CPayloadInitDataReliableMsg.SplinePointList.Version;
		s2CPayloadInitDataReliableMsg2.SplineDisList.Clear();
		foreach (float splineDis in s2CPayloadInitDataReliableMsg.SplineDisList)
		{
			s2CPayloadInitDataReliableMsg2.SplineDisList.Add(splineDis);
		}
		s2CPayloadInitDataReliableMsg2.SplineDisList.Version = s2CPayloadInitDataReliableMsg.SplineDisList.Version;
		s2CPayloadInitDataReliableMsg2.SplinePointCount = s2CPayloadInitDataReliableMsg.SplinePointCount;
		s2CPayloadInitDataReliableMsg2.CheckPointDis = s2CPayloadInitDataReliableMsg.CheckPointDis;
		s2CPayloadInitDataReliableMsg2.InitMoveDis = s2CPayloadInitDataReliableMsg.InitMoveDis;
		s2CPayloadInitDataReliableMsg2.Consumed = s2CPayloadInitDataReliableMsg.Consumed;
		s2CPayloadInitDataReliableMsg2.RequestFrame = s2CPayloadInitDataReliableMsg.RequestFrame;
		s2CPayloadInitDataReliableMsg2.CheckEntityID = s2CPayloadInitDataReliableMsg.CheckEntityID;
		s2CPayloadInitDataReliableMsg2.CheckKeepFrame = s2CPayloadInitDataReliableMsg.CheckKeepFrame;
		s2CPayloadInitDataReliableMsg2.UnDiscard = s2CPayloadInitDataReliableMsg.UnDiscard;
		s2CPayloadInitDataReliableMsg2.WaitCheckEntity = s2CPayloadInitDataReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(component);
		if (s2CPayloadInitDataReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2CPayloadInitDataReliableMsg.TargetIndex_1);
			stream.AddInt(s2CPayloadInitDataReliableMsg.TargetIndex_2);
			stream.AddInt(s2CPayloadInitDataReliableMsg.BornIndex_1);
			stream.AddInt(s2CPayloadInitDataReliableMsg.BornIndex_2);
			stream.AddValueVersionList(s2CPayloadInitDataReliableMsg.SplinePointList);
			stream.AddValueVersionList(s2CPayloadInitDataReliableMsg.SplineDisList);
			stream.AddInt(s2CPayloadInitDataReliableMsg.SplinePointCount);
			stream.AddInt((int)math.round(s2CPayloadInitDataReliableMsg.CheckPointDis * 1000f));
			stream.AddInt((int)math.round(s2CPayloadInitDataReliableMsg.InitMoveDis * 1000f));
			stream.AddUInt(s2CPayloadInitDataReliableMsg.RequestFrame);
			stream.AddUInt(s2CPayloadInitDataReliableMsg.CheckEntityID);
			stream.AddUInt(s2CPayloadInitDataReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CPayloadInitDataReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CPayloadInitDataReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CPayloadInitDataReliableMsg.WaitCheckEntity)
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
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg = ComponentSerializer<S2CPayloadInitDataReliableMsg>.Cast(component);
		if (s2CPayloadInitDataReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2CPayloadInitDataReliableMsg.TargetIndex_1)
		{
			s2CPayloadInitDataReliableMsg.TargetIndex_1 = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != s2CPayloadInitDataReliableMsg.TargetIndex_2)
		{
			s2CPayloadInitDataReliableMsg.TargetIndex_2 = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != s2CPayloadInitDataReliableMsg.BornIndex_1)
		{
			s2CPayloadInitDataReliableMsg.BornIndex_1 = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != s2CPayloadInitDataReliableMsg.BornIndex_2)
		{
			s2CPayloadInitDataReliableMsg.BornIndex_2 = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CPayloadInitDataReliableMsg.SplinePointList);
		}
		else
		{
			stream.ReadValueVersionList(s2CPayloadInitDataReliableMsg.SplinePointList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CPayloadInitDataReliableMsg.SplineDisList);
		}
		else
		{
			stream.ReadValueVersionList(s2CPayloadInitDataReliableMsg.SplineDisList);
		}
		int num5 = stream.ReadInt();
		if (num5 != s2CPayloadInitDataReliableMsg.SplinePointCount)
		{
			s2CPayloadInitDataReliableMsg.SplinePointCount = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != s2CPayloadInitDataReliableMsg.CheckPointDis)
		{
			s2CPayloadInitDataReliableMsg.CheckPointDis = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != s2CPayloadInitDataReliableMsg.InitMoveDis)
		{
			s2CPayloadInitDataReliableMsg.InitMoveDis = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != s2CPayloadInitDataReliableMsg.RequestFrame)
		{
			s2CPayloadInitDataReliableMsg.RequestFrame = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != s2CPayloadInitDataReliableMsg.CheckEntityID)
		{
			s2CPayloadInitDataReliableMsg.CheckEntityID = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != s2CPayloadInitDataReliableMsg.CheckKeepFrame)
		{
			s2CPayloadInitDataReliableMsg.CheckKeepFrame = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num11 = stream.ReadByte();
		s2CPayloadInitDataReliableMsg.Consumed = (num11 & 1) != 0;
		s2CPayloadInitDataReliableMsg.UnDiscard = (num11 & 2) != 0;
		s2CPayloadInitDataReliableMsg.WaitCheckEntity = (num11 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
