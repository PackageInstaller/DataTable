#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ChangeDisplacementCurveMoveReliableMsgSerializer : ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 73;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		BaseMoveStateInfo baseMoveStateInfo = lhs.ReadValueType<BaseMoveStateInfo>();
		BaseMoveStateInfo baseMoveStateInfo2 = rhs.ReadValueType<BaseMoveStateInfo>();
		flag = flag && baseMoveStateInfo.ValueEquals(baseMoveStateInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, baseMoveStateInfo, baseMoveStateInfo2);
			return flag;
		}
		CustomDisplacementCurveStruct customDisplacementCurveStruct = lhs.ReadValueType<CustomDisplacementCurveStruct>();
		CustomDisplacementCurveStruct customDisplacementCurveStruct2 = rhs.ReadValueType<CustomDisplacementCurveStruct>();
		flag = flag && customDisplacementCurveStruct.ValueEquals(customDisplacementCurveStruct2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, customDisplacementCurveStruct, customDisplacementCurveStruct2);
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
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(lhs);
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg2 = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(rhs);
		if (changeDisplacementCurveMoveReliableMsg == null || changeDisplacementCurveMoveReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && changeDisplacementCurveMoveReliableMsg.MoveStateInfo.ValueEquals(changeDisplacementCurveMoveReliableMsg2.MoveStateInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.CustomConfig.ValueEquals(changeDisplacementCurveMoveReliableMsg2.CustomConfig);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.Consumed.Equals(changeDisplacementCurveMoveReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.RequestFrame.Equals(changeDisplacementCurveMoveReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.CheckEntityID.Equals(changeDisplacementCurveMoveReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.CheckKeepFrame.Equals(changeDisplacementCurveMoveReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeDisplacementCurveMoveReliableMsg.UnDiscard.Equals(changeDisplacementCurveMoveReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && changeDisplacementCurveMoveReliableMsg.WaitCheckEntity.Equals(changeDisplacementCurveMoveReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(from);
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg2 = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(to);
		if (changeDisplacementCurveMoveReliableMsg != null && changeDisplacementCurveMoveReliableMsg2 != null)
		{
			changeDisplacementCurveMoveReliableMsg2.MoveStateInfo = changeDisplacementCurveMoveReliableMsg.MoveStateInfo;
			changeDisplacementCurveMoveReliableMsg2.CustomConfig = changeDisplacementCurveMoveReliableMsg.CustomConfig;
			changeDisplacementCurveMoveReliableMsg2.Consumed = changeDisplacementCurveMoveReliableMsg.Consumed;
			changeDisplacementCurveMoveReliableMsg2.RequestFrame = changeDisplacementCurveMoveReliableMsg.RequestFrame;
			changeDisplacementCurveMoveReliableMsg2.CheckEntityID = changeDisplacementCurveMoveReliableMsg.CheckEntityID;
			changeDisplacementCurveMoveReliableMsg2.CheckKeepFrame = changeDisplacementCurveMoveReliableMsg.CheckKeepFrame;
			changeDisplacementCurveMoveReliableMsg2.UnDiscard = changeDisplacementCurveMoveReliableMsg.UnDiscard;
			changeDisplacementCurveMoveReliableMsg2.WaitCheckEntity = changeDisplacementCurveMoveReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(component);
		if (changeDisplacementCurveMoveReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueType(changeDisplacementCurveMoveReliableMsg.MoveStateInfo);
			stream.AddValueType(changeDisplacementCurveMoveReliableMsg.CustomConfig);
			stream.AddUInt(changeDisplacementCurveMoveReliableMsg.RequestFrame);
			stream.AddUInt(changeDisplacementCurveMoveReliableMsg.CheckEntityID);
			stream.AddUInt(changeDisplacementCurveMoveReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (changeDisplacementCurveMoveReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (changeDisplacementCurveMoveReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (changeDisplacementCurveMoveReliableMsg.WaitCheckEntity)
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
		ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg = ComponentSerializer<ChangeDisplacementCurveMoveReliableMsg>.Cast(component);
		if (changeDisplacementCurveMoveReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		BaseMoveStateInfo baseMoveStateInfo = stream.ReadValueType<BaseMoveStateInfo>();
		if (!baseMoveStateInfo.ValueEquals(changeDisplacementCurveMoveReliableMsg.MoveStateInfo))
		{
			changeDisplacementCurveMoveReliableMsg.MoveStateInfo = baseMoveStateInfo;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		CustomDisplacementCurveStruct customDisplacementCurveStruct = stream.ReadValueType<CustomDisplacementCurveStruct>();
		if (!customDisplacementCurveStruct.ValueEquals(changeDisplacementCurveMoveReliableMsg.CustomConfig))
		{
			changeDisplacementCurveMoveReliableMsg.CustomConfig = customDisplacementCurveStruct;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != changeDisplacementCurveMoveReliableMsg.RequestFrame)
		{
			changeDisplacementCurveMoveReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != changeDisplacementCurveMoveReliableMsg.CheckEntityID)
		{
			changeDisplacementCurveMoveReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != changeDisplacementCurveMoveReliableMsg.CheckKeepFrame)
		{
			changeDisplacementCurveMoveReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		changeDisplacementCurveMoveReliableMsg.Consumed = (num4 & 1) != 0;
		changeDisplacementCurveMoveReliableMsg.UnDiscard = (num4 & 2) != 0;
		changeDisplacementCurveMoveReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
