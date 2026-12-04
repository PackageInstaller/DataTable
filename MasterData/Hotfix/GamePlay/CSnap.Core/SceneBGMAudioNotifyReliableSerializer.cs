#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SceneBGMAudioNotifyReliableSerializer : ComponentSerializer<SceneBGMAudioNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 28;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, text, text2);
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
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(lhs);
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable2 = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(rhs);
		if (sceneBGMAudioNotifyReliable == null || sceneBGMAudioNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sceneBGMAudioNotifyReliable.BGMName.Equals(sceneBGMAudioNotifyReliable2.BGMName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneBGMAudioNotifyReliable.Consumed.Equals(sceneBGMAudioNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneBGMAudioNotifyReliable.RequestFrame.Equals(sceneBGMAudioNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneBGMAudioNotifyReliable.CheckEntityID.Equals(sceneBGMAudioNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneBGMAudioNotifyReliable.CheckKeepFrame.Equals(sceneBGMAudioNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneBGMAudioNotifyReliable.UnDiscard.Equals(sceneBGMAudioNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sceneBGMAudioNotifyReliable.WaitCheckEntity.Equals(sceneBGMAudioNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(from);
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable2 = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(to);
		if (sceneBGMAudioNotifyReliable != null && sceneBGMAudioNotifyReliable2 != null)
		{
			sceneBGMAudioNotifyReliable2.BGMName = sceneBGMAudioNotifyReliable.BGMName;
			sceneBGMAudioNotifyReliable2.Consumed = sceneBGMAudioNotifyReliable.Consumed;
			sceneBGMAudioNotifyReliable2.RequestFrame = sceneBGMAudioNotifyReliable.RequestFrame;
			sceneBGMAudioNotifyReliable2.CheckEntityID = sceneBGMAudioNotifyReliable.CheckEntityID;
			sceneBGMAudioNotifyReliable2.CheckKeepFrame = sceneBGMAudioNotifyReliable.CheckKeepFrame;
			sceneBGMAudioNotifyReliable2.UnDiscard = sceneBGMAudioNotifyReliable.UnDiscard;
			sceneBGMAudioNotifyReliable2.WaitCheckEntity = sceneBGMAudioNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(component);
		if (sceneBGMAudioNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(sceneBGMAudioNotifyReliable.BGMName);
			stream.AddUInt(sceneBGMAudioNotifyReliable.RequestFrame);
			stream.AddUInt(sceneBGMAudioNotifyReliable.CheckEntityID);
			stream.AddUInt(sceneBGMAudioNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sceneBGMAudioNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (sceneBGMAudioNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sceneBGMAudioNotifyReliable.WaitCheckEntity)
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
		SceneBGMAudioNotifyReliable sceneBGMAudioNotifyReliable = ComponentSerializer<SceneBGMAudioNotifyReliable>.Cast(component);
		if (sceneBGMAudioNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			sceneBGMAudioNotifyReliable.BGMName = stream.ReadString();
		}
		else
		{
			sceneBGMAudioNotifyReliable.BGMName = stream.ReadString();
		}
		uint num = stream.ReadUInt();
		if (num != sceneBGMAudioNotifyReliable.RequestFrame)
		{
			sceneBGMAudioNotifyReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sceneBGMAudioNotifyReliable.CheckEntityID)
		{
			sceneBGMAudioNotifyReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sceneBGMAudioNotifyReliable.CheckKeepFrame)
		{
			sceneBGMAudioNotifyReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sceneBGMAudioNotifyReliable.Consumed = (num4 & 1) != 0;
		sceneBGMAudioNotifyReliable.UnDiscard = (num4 & 2) != 0;
		sceneBGMAudioNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
