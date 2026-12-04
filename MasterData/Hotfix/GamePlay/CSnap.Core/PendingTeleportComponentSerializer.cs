#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PendingTeleportComponentSerializer : ComponentSerializer<PendingTeleportComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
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
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PendingTeleportComponent pendingTeleportComponent = ComponentSerializer<PendingTeleportComponent>.Cast(lhs);
		PendingTeleportComponent pendingTeleportComponent2 = ComponentSerializer<PendingTeleportComponent>.Cast(rhs);
		if (pendingTeleportComponent == null || pendingTeleportComponent2 == null)
		{
			return false;
		}
		bool flag = true && pendingTeleportComponent.TeleportUIStartCommandFrame.Equals(pendingTeleportComponent2.TeleportUIStartCommandFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.TeleportLogicPosStartCommandFrame.Equals(pendingTeleportComponent2.TeleportLogicPosStartCommandFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.TeleportEndCommandFrame.Equals(pendingTeleportComponent2.TeleportEndCommandFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.TeleportUITriggered.Equals(pendingTeleportComponent2.TeleportUITriggered);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.TeleportLogicTriggered.Equals(pendingTeleportComponent2.TeleportLogicTriggered);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.InvincibleBuffId.Equals(pendingTeleportComponent2.InvincibleBuffId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.IsImmediatelyOrGM.Equals(pendingTeleportComponent2.IsImmediatelyOrGM);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingTeleportComponent.IsNoUIType.Equals(pendingTeleportComponent2.IsNoUIType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(pendingTeleportComponent.Position - pendingTeleportComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(pendingTeleportComponent.Rotation - pendingTeleportComponent2.Rotation) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PendingTeleportComponent pendingTeleportComponent = ComponentSerializer<PendingTeleportComponent>.Cast(from);
		PendingTeleportComponent pendingTeleportComponent2 = ComponentSerializer<PendingTeleportComponent>.Cast(to);
		if (pendingTeleportComponent != null && pendingTeleportComponent2 != null)
		{
			pendingTeleportComponent2.TeleportUIStartCommandFrame = pendingTeleportComponent.TeleportUIStartCommandFrame;
			pendingTeleportComponent2.TeleportLogicPosStartCommandFrame = pendingTeleportComponent.TeleportLogicPosStartCommandFrame;
			pendingTeleportComponent2.TeleportEndCommandFrame = pendingTeleportComponent.TeleportEndCommandFrame;
			pendingTeleportComponent2.TeleportUITriggered = pendingTeleportComponent.TeleportUITriggered;
			pendingTeleportComponent2.TeleportLogicTriggered = pendingTeleportComponent.TeleportLogicTriggered;
			pendingTeleportComponent2.InvincibleBuffId = pendingTeleportComponent.InvincibleBuffId;
			pendingTeleportComponent2.IsImmediatelyOrGM = pendingTeleportComponent.IsImmediatelyOrGM;
			pendingTeleportComponent2.IsNoUIType = pendingTeleportComponent.IsNoUIType;
			pendingTeleportComponent2.Position = pendingTeleportComponent.Position;
			pendingTeleportComponent2.Rotation = pendingTeleportComponent.Rotation;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PendingTeleportComponent pendingTeleportComponent = ComponentSerializer<PendingTeleportComponent>.Cast(component);
		if (pendingTeleportComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(pendingTeleportComponent.TeleportUIStartCommandFrame);
			stream.AddUInt(pendingTeleportComponent.TeleportLogicPosStartCommandFrame);
			stream.AddUInt(pendingTeleportComponent.TeleportEndCommandFrame);
			stream.AddInt(pendingTeleportComponent.InvincibleBuffId);
			stream.AddInt(pendingTeleportComponent.IsNoUIType);
			stream.AddInt((int)math.round(pendingTeleportComponent.Position.x * 1000f)).AddInt((int)math.round(pendingTeleportComponent.Position.y * 1000f)).AddInt((int)math.round(pendingTeleportComponent.Position.z * 1000f));
			stream.AddInt((int)math.round(pendingTeleportComponent.Rotation.x * 1000f)).AddInt((int)math.round(pendingTeleportComponent.Rotation.y * 1000f)).AddInt((int)math.round(pendingTeleportComponent.Rotation.z * 1000f));
			ulong num = 0uL;
			if (pendingTeleportComponent.TeleportUITriggered)
			{
				num |= 1;
			}
			if (pendingTeleportComponent.TeleportLogicTriggered)
			{
				num |= 2;
			}
			if (pendingTeleportComponent.IsImmediatelyOrGM)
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
		PendingTeleportComponent pendingTeleportComponent = ComponentSerializer<PendingTeleportComponent>.Cast(component);
		if (pendingTeleportComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != pendingTeleportComponent.TeleportUIStartCommandFrame)
		{
			pendingTeleportComponent.TeleportUIStartCommandFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != pendingTeleportComponent.TeleportLogicPosStartCommandFrame)
		{
			pendingTeleportComponent.TeleportLogicPosStartCommandFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != pendingTeleportComponent.TeleportEndCommandFrame)
		{
			pendingTeleportComponent.TeleportEndCommandFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != pendingTeleportComponent.InvincibleBuffId)
		{
			pendingTeleportComponent.InvincibleBuffId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != pendingTeleportComponent.IsNoUIType)
		{
			pendingTeleportComponent.IsNoUIType = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != pendingTeleportComponent.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			pendingTeleportComponent.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != pendingTeleportComponent.Rotation;
		if (bool6.x || bool6.y || bool6.z)
		{
			pendingTeleportComponent.Rotation = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		pendingTeleportComponent.TeleportUITriggered = (num6 & 1) != 0;
		pendingTeleportComponent.TeleportLogicTriggered = (num6 & 2) != 0;
		pendingTeleportComponent.IsImmediatelyOrGM = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
