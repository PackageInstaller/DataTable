#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendCreateChainLightningRequestSerializer : ComponentSerializer<SendCreateChainLightningRequest>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		FChainLightningModelInitParam fChainLightningModelInitParam = lhs.ReadValueType<FChainLightningModelInitParam>();
		FChainLightningModelInitParam fChainLightningModelInitParam2 = rhs.ReadValueType<FChainLightningModelInitParam>();
		flag = flag && fChainLightningModelInitParam.ValueEquals(fChainLightningModelInitParam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, fChainLightningModelInitParam, fChainLightningModelInitParam2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateChainLightningRequest sendCreateChainLightningRequest = ComponentSerializer<SendCreateChainLightningRequest>.Cast(lhs);
		SendCreateChainLightningRequest sendCreateChainLightningRequest2 = ComponentSerializer<SendCreateChainLightningRequest>.Cast(rhs);
		if (sendCreateChainLightningRequest == null || sendCreateChainLightningRequest2 == null)
		{
			return false;
		}
		bool flag = true && sendCreateChainLightningRequest.FChainLightningModelInitParam.ValueEquals(sendCreateChainLightningRequest2.FChainLightningModelInitParam);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateChainLightningRequest.Consumed.Equals(sendCreateChainLightningRequest2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateChainLightningRequest.RequestFrame.Equals(sendCreateChainLightningRequest2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateChainLightningRequest.CheckEntityID.Equals(sendCreateChainLightningRequest2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateChainLightningRequest.CheckKeepFrame.Equals(sendCreateChainLightningRequest2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateChainLightningRequest.UnDiscard.Equals(sendCreateChainLightningRequest2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateChainLightningRequest.WaitCheckEntity.Equals(sendCreateChainLightningRequest2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateChainLightningRequest sendCreateChainLightningRequest = ComponentSerializer<SendCreateChainLightningRequest>.Cast(from);
		SendCreateChainLightningRequest sendCreateChainLightningRequest2 = ComponentSerializer<SendCreateChainLightningRequest>.Cast(to);
		if (sendCreateChainLightningRequest != null && sendCreateChainLightningRequest2 != null)
		{
			sendCreateChainLightningRequest2.FChainLightningModelInitParam = sendCreateChainLightningRequest.FChainLightningModelInitParam;
			sendCreateChainLightningRequest2.Consumed = sendCreateChainLightningRequest.Consumed;
			sendCreateChainLightningRequest2.RequestFrame = sendCreateChainLightningRequest.RequestFrame;
			sendCreateChainLightningRequest2.CheckEntityID = sendCreateChainLightningRequest.CheckEntityID;
			sendCreateChainLightningRequest2.CheckKeepFrame = sendCreateChainLightningRequest.CheckKeepFrame;
			sendCreateChainLightningRequest2.UnDiscard = sendCreateChainLightningRequest.UnDiscard;
			sendCreateChainLightningRequest2.WaitCheckEntity = sendCreateChainLightningRequest.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateChainLightningRequest sendCreateChainLightningRequest = ComponentSerializer<SendCreateChainLightningRequest>.Cast(component);
		if (sendCreateChainLightningRequest != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueType(sendCreateChainLightningRequest.FChainLightningModelInitParam);
			stream.AddUInt(sendCreateChainLightningRequest.RequestFrame);
			stream.AddUInt(sendCreateChainLightningRequest.CheckEntityID);
			stream.AddUInt(sendCreateChainLightningRequest.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateChainLightningRequest.Consumed)
			{
				num |= 1;
			}
			if (sendCreateChainLightningRequest.UnDiscard)
			{
				num |= 2;
			}
			if (sendCreateChainLightningRequest.WaitCheckEntity)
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
		SendCreateChainLightningRequest sendCreateChainLightningRequest = ComponentSerializer<SendCreateChainLightningRequest>.Cast(component);
		if (sendCreateChainLightningRequest == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		FChainLightningModelInitParam fChainLightningModelInitParam = stream.ReadValueType<FChainLightningModelInitParam>();
		if (!fChainLightningModelInitParam.ValueEquals(sendCreateChainLightningRequest.FChainLightningModelInitParam))
		{
			sendCreateChainLightningRequest.FChainLightningModelInitParam = fChainLightningModelInitParam;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendCreateChainLightningRequest.RequestFrame)
		{
			sendCreateChainLightningRequest.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateChainLightningRequest.CheckEntityID)
		{
			sendCreateChainLightningRequest.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendCreateChainLightningRequest.CheckKeepFrame)
		{
			sendCreateChainLightningRequest.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sendCreateChainLightningRequest.Consumed = (num4 & 1) != 0;
		sendCreateChainLightningRequest.UnDiscard = (num4 & 2) != 0;
		sendCreateChainLightningRequest.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
