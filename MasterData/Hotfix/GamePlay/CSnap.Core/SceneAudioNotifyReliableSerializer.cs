#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SceneAudioNotifyReliableSerializer : ComponentSerializer<SceneAudioNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 73;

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
		string text3 = lhs.ReadString();
		string text4 = rhs.ReadString();
		flag = flag && text3.Equals(text4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, text3, text4);
			return flag;
		}
		string text5 = lhs.ReadString();
		string text6 = rhs.ReadString();
		flag = flag && text5.Equals(text6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, text5, text6);
			return flag;
		}
		string text7 = lhs.ReadString();
		string text8 = rhs.ReadString();
		flag = flag && text7.Equals(text8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, text7, text8);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SceneAudioNotifyReliable sceneAudioNotifyReliable = ComponentSerializer<SceneAudioNotifyReliable>.Cast(lhs);
		SceneAudioNotifyReliable sceneAudioNotifyReliable2 = ComponentSerializer<SceneAudioNotifyReliable>.Cast(rhs);
		if (sceneAudioNotifyReliable == null || sceneAudioNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sceneAudioNotifyReliable.EventName.Equals(sceneAudioNotifyReliable2.EventName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.CurrentStateName.Equals(sceneAudioNotifyReliable2.CurrentStateName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.PlayAudioName.Equals(sceneAudioNotifyReliable2.PlayAudioName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.StopAudioName.Equals(sceneAudioNotifyReliable2.StopAudioName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.Force.Equals(sceneAudioNotifyReliable2.Force);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.Consumed.Equals(sceneAudioNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.RequestFrame.Equals(sceneAudioNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.CheckEntityID.Equals(sceneAudioNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.CheckKeepFrame.Equals(sceneAudioNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sceneAudioNotifyReliable.UnDiscard.Equals(sceneAudioNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sceneAudioNotifyReliable.WaitCheckEntity.Equals(sceneAudioNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SceneAudioNotifyReliable sceneAudioNotifyReliable = ComponentSerializer<SceneAudioNotifyReliable>.Cast(from);
		SceneAudioNotifyReliable sceneAudioNotifyReliable2 = ComponentSerializer<SceneAudioNotifyReliable>.Cast(to);
		if (sceneAudioNotifyReliable != null && sceneAudioNotifyReliable2 != null)
		{
			sceneAudioNotifyReliable2.EventName = sceneAudioNotifyReliable.EventName;
			sceneAudioNotifyReliable2.CurrentStateName = sceneAudioNotifyReliable.CurrentStateName;
			sceneAudioNotifyReliable2.PlayAudioName = sceneAudioNotifyReliable.PlayAudioName;
			sceneAudioNotifyReliable2.StopAudioName = sceneAudioNotifyReliable.StopAudioName;
			sceneAudioNotifyReliable2.Force = sceneAudioNotifyReliable.Force;
			sceneAudioNotifyReliable2.Consumed = sceneAudioNotifyReliable.Consumed;
			sceneAudioNotifyReliable2.RequestFrame = sceneAudioNotifyReliable.RequestFrame;
			sceneAudioNotifyReliable2.CheckEntityID = sceneAudioNotifyReliable.CheckEntityID;
			sceneAudioNotifyReliable2.CheckKeepFrame = sceneAudioNotifyReliable.CheckKeepFrame;
			sceneAudioNotifyReliable2.UnDiscard = sceneAudioNotifyReliable.UnDiscard;
			sceneAudioNotifyReliable2.WaitCheckEntity = sceneAudioNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SceneAudioNotifyReliable sceneAudioNotifyReliable = ComponentSerializer<SceneAudioNotifyReliable>.Cast(component);
		if (sceneAudioNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddString(sceneAudioNotifyReliable.EventName);
			stream.AddString(sceneAudioNotifyReliable.CurrentStateName);
			stream.AddString(sceneAudioNotifyReliable.PlayAudioName);
			stream.AddString(sceneAudioNotifyReliable.StopAudioName);
			stream.AddUInt(sceneAudioNotifyReliable.RequestFrame);
			stream.AddUInt(sceneAudioNotifyReliable.CheckEntityID);
			stream.AddUInt(sceneAudioNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sceneAudioNotifyReliable.Force)
			{
				num |= 1;
			}
			if (sceneAudioNotifyReliable.Consumed)
			{
				num |= 2;
			}
			if (sceneAudioNotifyReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sceneAudioNotifyReliable.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		SceneAudioNotifyReliable sceneAudioNotifyReliable = ComponentSerializer<SceneAudioNotifyReliable>.Cast(component);
		if (sceneAudioNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		if (flag)
		{
			sceneAudioNotifyReliable.EventName = stream.ReadString();
		}
		else
		{
			sceneAudioNotifyReliable.EventName = stream.ReadString();
		}
		if (flag)
		{
			sceneAudioNotifyReliable.CurrentStateName = stream.ReadString();
		}
		else
		{
			sceneAudioNotifyReliable.CurrentStateName = stream.ReadString();
		}
		if (flag)
		{
			sceneAudioNotifyReliable.PlayAudioName = stream.ReadString();
		}
		else
		{
			sceneAudioNotifyReliable.PlayAudioName = stream.ReadString();
		}
		if (flag)
		{
			sceneAudioNotifyReliable.StopAudioName = stream.ReadString();
		}
		else
		{
			sceneAudioNotifyReliable.StopAudioName = stream.ReadString();
		}
		uint num = stream.ReadUInt();
		if (num != sceneAudioNotifyReliable.RequestFrame)
		{
			sceneAudioNotifyReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sceneAudioNotifyReliable.CheckEntityID)
		{
			sceneAudioNotifyReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sceneAudioNotifyReliable.CheckKeepFrame)
		{
			sceneAudioNotifyReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sceneAudioNotifyReliable.Force = (num4 & 1) != 0;
		sceneAudioNotifyReliable.Consumed = (num4 & 2) != 0;
		sceneAudioNotifyReliable.UnDiscard = (num4 & 4) != 0;
		sceneAudioNotifyReliable.WaitCheckEntity = (num4 & 8) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
