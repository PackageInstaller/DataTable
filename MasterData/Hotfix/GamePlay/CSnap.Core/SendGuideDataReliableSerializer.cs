#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendGuideDataReliableSerializer : ComponentSerializer<SendGuideDataReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 18;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendGuideDataReliable sendGuideDataReliable = ComponentSerializer<SendGuideDataReliable>.Cast(lhs);
		SendGuideDataReliable sendGuideDataReliable2 = ComponentSerializer<SendGuideDataReliable>.Cast(rhs);
		if (sendGuideDataReliable == null || sendGuideDataReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendGuideDataReliable.CurrentGuideId.Equals(sendGuideDataReliable2.CurrentGuideId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.GuideCompleteList == sendGuideDataReliable2.GuideCompleteList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.Consumed.Equals(sendGuideDataReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.RequestFrame.Equals(sendGuideDataReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.CheckEntityID.Equals(sendGuideDataReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.CheckKeepFrame.Equals(sendGuideDataReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendGuideDataReliable.UnDiscard.Equals(sendGuideDataReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendGuideDataReliable.WaitCheckEntity.Equals(sendGuideDataReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendGuideDataReliable sendGuideDataReliable = ComponentSerializer<SendGuideDataReliable>.Cast(from);
		SendGuideDataReliable sendGuideDataReliable2 = ComponentSerializer<SendGuideDataReliable>.Cast(to);
		if (sendGuideDataReliable == null || sendGuideDataReliable2 == null)
		{
			return;
		}
		sendGuideDataReliable2.CurrentGuideId = sendGuideDataReliable.CurrentGuideId;
		sendGuideDataReliable2.GuideCompleteList.Clear();
		foreach (int guideComplete in sendGuideDataReliable.GuideCompleteList)
		{
			sendGuideDataReliable2.GuideCompleteList.Add(guideComplete);
		}
		sendGuideDataReliable2.GuideCompleteList.Version = sendGuideDataReliable.GuideCompleteList.Version;
		sendGuideDataReliable2.Consumed = sendGuideDataReliable.Consumed;
		sendGuideDataReliable2.RequestFrame = sendGuideDataReliable.RequestFrame;
		sendGuideDataReliable2.CheckEntityID = sendGuideDataReliable.CheckEntityID;
		sendGuideDataReliable2.CheckKeepFrame = sendGuideDataReliable.CheckKeepFrame;
		sendGuideDataReliable2.UnDiscard = sendGuideDataReliable.UnDiscard;
		sendGuideDataReliable2.WaitCheckEntity = sendGuideDataReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendGuideDataReliable sendGuideDataReliable = ComponentSerializer<SendGuideDataReliable>.Cast(component);
		if (sendGuideDataReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(sendGuideDataReliable.CurrentGuideId);
			stream.AddValueVersionList(sendGuideDataReliable.GuideCompleteList);
			stream.AddUInt(sendGuideDataReliable.RequestFrame);
			stream.AddUInt(sendGuideDataReliable.CheckEntityID);
			stream.AddUInt(sendGuideDataReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendGuideDataReliable.Consumed)
			{
				num |= 1;
			}
			if (sendGuideDataReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendGuideDataReliable.WaitCheckEntity)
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
		SendGuideDataReliable sendGuideDataReliable = ComponentSerializer<SendGuideDataReliable>.Cast(component);
		if (sendGuideDataReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != sendGuideDataReliable.CurrentGuideId)
		{
			sendGuideDataReliable.CurrentGuideId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(sendGuideDataReliable.GuideCompleteList);
		}
		else
		{
			stream.ReadValueVersionList(sendGuideDataReliable.GuideCompleteList);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendGuideDataReliable.RequestFrame)
		{
			sendGuideDataReliable.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendGuideDataReliable.CheckEntityID)
		{
			sendGuideDataReliable.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendGuideDataReliable.CheckKeepFrame)
		{
			sendGuideDataReliable.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		sendGuideDataReliable.Consumed = (num5 & 1) != 0;
		sendGuideDataReliable.UnDiscard = (num5 & 2) != 0;
		sendGuideDataReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
