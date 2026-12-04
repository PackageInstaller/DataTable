#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SceneAMBAudioNotifyReliableSerializer : ComponentSerializer<SceneAMBAudioNotifyReliable>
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
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(lhs);
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable2 = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(rhs);
		if (sceneAMBAudioNotifyReliable == null || sceneAMBAudioNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sceneAMBAudioNotifyReliable.AMBName.Equals(sceneAMBAudioNotifyReliable2.AMBName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAMBAudioNotifyReliable.Consumed.Equals(sceneAMBAudioNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAMBAudioNotifyReliable.RequestFrame.Equals(sceneAMBAudioNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAMBAudioNotifyReliable.CheckEntityID.Equals(sceneAMBAudioNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAMBAudioNotifyReliable.CheckKeepFrame.Equals(sceneAMBAudioNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAMBAudioNotifyReliable.UnDiscard.Equals(sceneAMBAudioNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sceneAMBAudioNotifyReliable.WaitCheckEntity.Equals(sceneAMBAudioNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(from);
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable2 = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(to);
		if (sceneAMBAudioNotifyReliable != null && sceneAMBAudioNotifyReliable2 != null)
		{
			sceneAMBAudioNotifyReliable2.AMBName = sceneAMBAudioNotifyReliable.AMBName;
			sceneAMBAudioNotifyReliable2.Consumed = sceneAMBAudioNotifyReliable.Consumed;
			sceneAMBAudioNotifyReliable2.RequestFrame = sceneAMBAudioNotifyReliable.RequestFrame;
			sceneAMBAudioNotifyReliable2.CheckEntityID = sceneAMBAudioNotifyReliable.CheckEntityID;
			sceneAMBAudioNotifyReliable2.CheckKeepFrame = sceneAMBAudioNotifyReliable.CheckKeepFrame;
			sceneAMBAudioNotifyReliable2.UnDiscard = sceneAMBAudioNotifyReliable.UnDiscard;
			sceneAMBAudioNotifyReliable2.WaitCheckEntity = sceneAMBAudioNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(component);
		if (sceneAMBAudioNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(sceneAMBAudioNotifyReliable.AMBName);
			stream.AddUInt(sceneAMBAudioNotifyReliable.RequestFrame);
			stream.AddUInt(sceneAMBAudioNotifyReliable.CheckEntityID);
			stream.AddUInt(sceneAMBAudioNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sceneAMBAudioNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (sceneAMBAudioNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sceneAMBAudioNotifyReliable.WaitCheckEntity)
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
		SceneAMBAudioNotifyReliable sceneAMBAudioNotifyReliable = ComponentSerializer<SceneAMBAudioNotifyReliable>.Cast(component);
		if (sceneAMBAudioNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			sceneAMBAudioNotifyReliable.AMBName = stream.ReadString();
		}
		else
		{
			sceneAMBAudioNotifyReliable.AMBName = stream.ReadString();
		}
		uint num = stream.ReadUInt();
		if (num != sceneAMBAudioNotifyReliable.RequestFrame)
		{
			sceneAMBAudioNotifyReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sceneAMBAudioNotifyReliable.CheckEntityID)
		{
			sceneAMBAudioNotifyReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sceneAMBAudioNotifyReliable.CheckKeepFrame)
		{
			sceneAMBAudioNotifyReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sceneAMBAudioNotifyReliable.Consumed = (num4 & 1) != 0;
		sceneAMBAudioNotifyReliable.UnDiscard = (num4 & 2) != 0;
		sceneAMBAudioNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
