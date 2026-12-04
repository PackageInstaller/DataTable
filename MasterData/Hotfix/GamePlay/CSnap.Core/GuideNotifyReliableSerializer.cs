#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GuideNotifyReliableSerializer : ComponentSerializer<GuideNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		ETeam eTeam = (ETeam)lhs.ReadInt();
		ETeam eTeam2 = (ETeam)rhs.ReadInt();
		flag = flag && eTeam.ValueEquals(eTeam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eTeam, eTeam2);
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GuideNotifyReliable guideNotifyReliable = ComponentSerializer<GuideNotifyReliable>.Cast(lhs);
		GuideNotifyReliable guideNotifyReliable2 = ComponentSerializer<GuideNotifyReliable>.Cast(rhs);
		if (guideNotifyReliable == null || guideNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && guideNotifyReliable.TeamGroupId.ValueEquals(guideNotifyReliable2.TeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.GuideId.Equals(guideNotifyReliable2.GuideId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.GuideStepId.Equals(guideNotifyReliable2.GuideStepId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.PlayerId.Equals(guideNotifyReliable2.PlayerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.Consumed.Equals(guideNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.RequestFrame.Equals(guideNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.CheckEntityID.Equals(guideNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.CheckKeepFrame.Equals(guideNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideNotifyReliable.UnDiscard.Equals(guideNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && guideNotifyReliable.WaitCheckEntity.Equals(guideNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GuideNotifyReliable guideNotifyReliable = ComponentSerializer<GuideNotifyReliable>.Cast(from);
		GuideNotifyReliable guideNotifyReliable2 = ComponentSerializer<GuideNotifyReliable>.Cast(to);
		if (guideNotifyReliable != null && guideNotifyReliable2 != null)
		{
			guideNotifyReliable2.TeamGroupId = guideNotifyReliable.TeamGroupId;
			guideNotifyReliable2.GuideId = guideNotifyReliable.GuideId;
			guideNotifyReliable2.GuideStepId = guideNotifyReliable.GuideStepId;
			guideNotifyReliable2.PlayerId = guideNotifyReliable.PlayerId;
			guideNotifyReliable2.Consumed = guideNotifyReliable.Consumed;
			guideNotifyReliable2.RequestFrame = guideNotifyReliable.RequestFrame;
			guideNotifyReliable2.CheckEntityID = guideNotifyReliable.CheckEntityID;
			guideNotifyReliable2.CheckKeepFrame = guideNotifyReliable.CheckKeepFrame;
			guideNotifyReliable2.UnDiscard = guideNotifyReliable.UnDiscard;
			guideNotifyReliable2.WaitCheckEntity = guideNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GuideNotifyReliable guideNotifyReliable = ComponentSerializer<GuideNotifyReliable>.Cast(component);
		if (guideNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)guideNotifyReliable.TeamGroupId);
			stream.AddInt(guideNotifyReliable.GuideId);
			stream.AddInt(guideNotifyReliable.GuideStepId);
			stream.AddUInt(guideNotifyReliable.PlayerId);
			stream.AddUInt(guideNotifyReliable.RequestFrame);
			stream.AddUInt(guideNotifyReliable.CheckEntityID);
			stream.AddUInt(guideNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (guideNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (guideNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (guideNotifyReliable.WaitCheckEntity)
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
		GuideNotifyReliable guideNotifyReliable = ComponentSerializer<GuideNotifyReliable>.Cast(component);
		if (guideNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		ETeam eTeam = (ETeam)stream.ReadInt();
		if (eTeam != guideNotifyReliable.TeamGroupId)
		{
			guideNotifyReliable.TeamGroupId = eTeam;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != guideNotifyReliable.GuideId)
		{
			guideNotifyReliable.GuideId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != guideNotifyReliable.GuideStepId)
		{
			guideNotifyReliable.GuideStepId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != guideNotifyReliable.PlayerId)
		{
			guideNotifyReliable.PlayerId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != guideNotifyReliable.RequestFrame)
		{
			guideNotifyReliable.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != guideNotifyReliable.CheckEntityID)
		{
			guideNotifyReliable.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != guideNotifyReliable.CheckKeepFrame)
		{
			guideNotifyReliable.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		guideNotifyReliable.Consumed = (num7 & 1) != 0;
		guideNotifyReliable.UnDiscard = (num7 & 2) != 0;
		guideNotifyReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
