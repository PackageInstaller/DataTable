#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GoldRushComponentSerializer : ComponentSerializer<GoldRushComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 16;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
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
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GoldRushComponent goldRushComponent = ComponentSerializer<GoldRushComponent>.Cast(lhs);
		GoldRushComponent goldRushComponent2 = ComponentSerializer<GoldRushComponent>.Cast(rhs);
		if (goldRushComponent == null || goldRushComponent2 == null)
		{
			return false;
		}
		bool flag = true && goldRushComponent.ParticipantEntityId.Equals(goldRushComponent2.ParticipantEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && goldRushComponent.CurrentState.Equals(goldRushComponent2.CurrentState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && goldRushComponent.UploadCompletionFrame.Equals(goldRushComponent2.UploadCompletionFrame);
		if (!flag)
		{
			return flag;
		}
		return flag && goldRushComponent.UploadStartFrame.Equals(goldRushComponent2.UploadStartFrame);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GoldRushComponent goldRushComponent = ComponentSerializer<GoldRushComponent>.Cast(from);
		GoldRushComponent goldRushComponent2 = ComponentSerializer<GoldRushComponent>.Cast(to);
		if (goldRushComponent != null && goldRushComponent2 != null)
		{
			goldRushComponent2.ParticipantEntityId = goldRushComponent.ParticipantEntityId;
			goldRushComponent2.CurrentState = goldRushComponent.CurrentState;
			goldRushComponent2.UploadCompletionFrame = goldRushComponent.UploadCompletionFrame;
			goldRushComponent2.UploadStartFrame = goldRushComponent.UploadStartFrame;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GoldRushComponent goldRushComponent = ComponentSerializer<GoldRushComponent>.Cast(component);
		if (goldRushComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(goldRushComponent.ParticipantEntityId);
			stream.AddInt(goldRushComponent.CurrentState);
			stream.AddUInt(goldRushComponent.UploadCompletionFrame);
			stream.AddUInt(goldRushComponent.UploadStartFrame);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		GoldRushComponent goldRushComponent = ComponentSerializer<GoldRushComponent>.Cast(component);
		if (goldRushComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != goldRushComponent.ParticipantEntityId)
		{
			goldRushComponent.ParticipantEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != goldRushComponent.CurrentState)
		{
			goldRushComponent.CurrentState = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != goldRushComponent.UploadCompletionFrame)
		{
			goldRushComponent.UploadCompletionFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != goldRushComponent.UploadStartFrame)
		{
			goldRushComponent.UploadStartFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
