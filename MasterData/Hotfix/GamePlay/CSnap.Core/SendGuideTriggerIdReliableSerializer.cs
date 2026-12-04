#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendGuideTriggerIdReliableSerializer : ComponentSerializer<SendGuideTriggerIdReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 22;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(lhs);
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable2 = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(rhs);
		if (sendGuideTriggerIdReliable == null || sendGuideTriggerIdReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendGuideTriggerIdReliable.GuideId.Equals(sendGuideTriggerIdReliable2.GuideId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.GuideStepId.Equals(sendGuideTriggerIdReliable2.GuideStepId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.GuideDataList == sendGuideTriggerIdReliable2.GuideDataList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.Consumed.Equals(sendGuideTriggerIdReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.RequestFrame.Equals(sendGuideTriggerIdReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.CheckEntityID.Equals(sendGuideTriggerIdReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.CheckKeepFrame.Equals(sendGuideTriggerIdReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideTriggerIdReliable.UnDiscard.Equals(sendGuideTriggerIdReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendGuideTriggerIdReliable.WaitCheckEntity.Equals(sendGuideTriggerIdReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(from);
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable2 = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(to);
		if (sendGuideTriggerIdReliable == null || sendGuideTriggerIdReliable2 == null)
		{
			return;
		}
		sendGuideTriggerIdReliable2.GuideId = sendGuideTriggerIdReliable.GuideId;
		sendGuideTriggerIdReliable2.GuideStepId = sendGuideTriggerIdReliable.GuideStepId;
		sendGuideTriggerIdReliable2.GuideDataList.Clear();
		foreach (int guideData in sendGuideTriggerIdReliable.GuideDataList)
		{
			sendGuideTriggerIdReliable2.GuideDataList.Add(guideData);
		}
		sendGuideTriggerIdReliable2.GuideDataList.Version = sendGuideTriggerIdReliable.GuideDataList.Version;
		sendGuideTriggerIdReliable2.Consumed = sendGuideTriggerIdReliable.Consumed;
		sendGuideTriggerIdReliable2.RequestFrame = sendGuideTriggerIdReliable.RequestFrame;
		sendGuideTriggerIdReliable2.CheckEntityID = sendGuideTriggerIdReliable.CheckEntityID;
		sendGuideTriggerIdReliable2.CheckKeepFrame = sendGuideTriggerIdReliable.CheckKeepFrame;
		sendGuideTriggerIdReliable2.UnDiscard = sendGuideTriggerIdReliable.UnDiscard;
		sendGuideTriggerIdReliable2.WaitCheckEntity = sendGuideTriggerIdReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(component);
		if (sendGuideTriggerIdReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(sendGuideTriggerIdReliable.GuideId);
			stream.AddInt(sendGuideTriggerIdReliable.GuideStepId);
			stream.AddValueVersionList(sendGuideTriggerIdReliable.GuideDataList);
			stream.AddUInt(sendGuideTriggerIdReliable.RequestFrame);
			stream.AddUInt(sendGuideTriggerIdReliable.CheckEntityID);
			stream.AddUInt(sendGuideTriggerIdReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendGuideTriggerIdReliable.Consumed)
			{
				num |= 1;
			}
			if (sendGuideTriggerIdReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendGuideTriggerIdReliable.WaitCheckEntity)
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
		SendGuideTriggerIdReliable sendGuideTriggerIdReliable = ComponentSerializer<SendGuideTriggerIdReliable>.Cast(component);
		if (sendGuideTriggerIdReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != sendGuideTriggerIdReliable.GuideId)
		{
			sendGuideTriggerIdReliable.GuideId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != sendGuideTriggerIdReliable.GuideStepId)
		{
			sendGuideTriggerIdReliable.GuideStepId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(sendGuideTriggerIdReliable.GuideDataList);
		}
		else
		{
			stream.ReadValueVersionList(sendGuideTriggerIdReliable.GuideDataList);
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendGuideTriggerIdReliable.RequestFrame)
		{
			sendGuideTriggerIdReliable.RequestFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendGuideTriggerIdReliable.CheckEntityID)
		{
			sendGuideTriggerIdReliable.CheckEntityID = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendGuideTriggerIdReliable.CheckKeepFrame)
		{
			sendGuideTriggerIdReliable.CheckKeepFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		sendGuideTriggerIdReliable.Consumed = (num6 & 1) != 0;
		sendGuideTriggerIdReliable.UnDiscard = (num6 & 2) != 0;
		sendGuideTriggerIdReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
