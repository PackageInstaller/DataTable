#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerAimViewComponentSerializer : ComponentSerializer<PlayerAimViewComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.InputCommand;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		float3 float5 = default;
		float5.x = lhs.ReadHalf();
		float5.y = lhs.ReadHalf();
		float5.z = lhs.ReadHalf();
		float3 float6 = default;
		float6.x = rhs.ReadHalf();
		float6.y = rhs.ReadHalf();
		float6.z = rhs.ReadHalf();
		flag = flag && math.all(math.abs(float5 - float6) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, float5, float6);
			return flag;
		}
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		float3 float7 = default;
		float7.x = lhs.ReadHalf();
		float7.y = lhs.ReadHalf();
		float7.z = lhs.ReadHalf();
		float3 float8 = default;
		float8.x = rhs.ReadHalf();
		float8.y = rhs.ReadHalf();
		float8.z = rhs.ReadHalf();
		flag = flag && math.all(math.abs(float7 - float8) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, float7, float8);
			return flag;
		}
		float3 float9 = default;
		float9.x = lhs.ReadHalf();
		float9.y = lhs.ReadHalf();
		float9.z = lhs.ReadHalf();
		float3 float10 = default;
		float10.x = rhs.ReadHalf();
		float10.y = rhs.ReadHalf();
		float10.z = rhs.ReadHalf();
		flag = flag && math.all(math.abs(float9 - float10) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, float9, float10);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerAimViewComponent playerAimViewComponent = ComponentSerializer<PlayerAimViewComponent>.Cast(lhs);
		PlayerAimViewComponent playerAimViewComponent2 = ComponentSerializer<PlayerAimViewComponent>.Cast(rhs);
		if (playerAimViewComponent == null || playerAimViewComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(playerAimViewComponent.LogicAimRotation - playerAimViewComponent2.LogicAimRotation) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerAimViewComponent.rotationMode.Equals(playerAimViewComponent2.rotationMode);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(playerAimViewComponent.AbilityTargetPosition - playerAimViewComponent2.AbilityTargetPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(playerAimViewComponent.AbilityTargetRotation - playerAimViewComponent2.AbilityTargetRotation) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerAimViewComponent.AbilityTargetEntityId.Equals(playerAimViewComponent2.AbilityTargetEntityId);
		if (!flag)
		{
			return flag;
		}
		return flag && playerAimViewComponent.AbilityReportCommandFrame.Equals(playerAimViewComponent2.AbilityReportCommandFrame);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerAimViewComponent playerAimViewComponent = ComponentSerializer<PlayerAimViewComponent>.Cast(from);
		PlayerAimViewComponent playerAimViewComponent2 = ComponentSerializer<PlayerAimViewComponent>.Cast(to);
		if (playerAimViewComponent != null && playerAimViewComponent2 != null)
		{
			playerAimViewComponent2.LogicAimRotation = playerAimViewComponent.LogicAimRotation;
			playerAimViewComponent2.rotationMode = playerAimViewComponent.rotationMode;
			playerAimViewComponent2.AbilityTargetPosition = playerAimViewComponent.AbilityTargetPosition;
			playerAimViewComponent2.AbilityTargetRotation = playerAimViewComponent.AbilityTargetRotation;
			playerAimViewComponent2.AbilityTargetEntityId = playerAimViewComponent.AbilityTargetEntityId;
			playerAimViewComponent2.AbilityReportCommandFrame = playerAimViewComponent.AbilityReportCommandFrame;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerAimViewComponent playerAimViewComponent = ComponentSerializer<PlayerAimViewComponent>.Cast(component);
		if (playerAimViewComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddHalf(playerAimViewComponent.LogicAimRotation.x);
			stream.AddHalf(playerAimViewComponent.LogicAimRotation.y);
			stream.AddHalf(playerAimViewComponent.LogicAimRotation.z);
			stream.AddByte(playerAimViewComponent.rotationMode);
			stream.AddHalf(playerAimViewComponent.AbilityTargetPosition.x);
			stream.AddHalf(playerAimViewComponent.AbilityTargetPosition.y);
			stream.AddHalf(playerAimViewComponent.AbilityTargetPosition.z);
			stream.AddHalf(playerAimViewComponent.AbilityTargetRotation.x);
			stream.AddHalf(playerAimViewComponent.AbilityTargetRotation.y);
			stream.AddHalf(playerAimViewComponent.AbilityTargetRotation.z);
			stream.AddUInt(playerAimViewComponent.AbilityTargetEntityId);
			stream.AddUInt(playerAimViewComponent.AbilityReportCommandFrame);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerAimViewComponent playerAimViewComponent = ComponentSerializer<PlayerAimViewComponent>.Cast(component);
		if (playerAimViewComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float3 float5 = default;
		float5.x = stream.ReadHalf();
		float5.y = stream.ReadHalf();
		float5.z = stream.ReadHalf();
		bool3 bool5 = float5 != playerAimViewComponent.LogicAimRotation;
		if (bool5.x || bool5.y || bool5.z)
		{
			playerAimViewComponent.LogicAimRotation = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		byte b = stream.ReadByte();
		if (b != playerAimViewComponent.rotationMode)
		{
			playerAimViewComponent.rotationMode = b;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = stream.ReadHalf();
		float6.y = stream.ReadHalf();
		float6.z = stream.ReadHalf();
		bool3 bool6 = float6 != playerAimViewComponent.AbilityTargetPosition;
		if (bool6.x || bool6.y || bool6.z)
		{
			playerAimViewComponent.AbilityTargetPosition = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = stream.ReadHalf();
		float7.y = stream.ReadHalf();
		float7.z = stream.ReadHalf();
		bool3 bool7 = float7 != playerAimViewComponent.AbilityTargetRotation;
		if (bool7.x || bool7.y || bool7.z)
		{
			playerAimViewComponent.AbilityTargetRotation = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != playerAimViewComponent.AbilityTargetEntityId)
		{
			playerAimViewComponent.AbilityTargetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerAimViewComponent.AbilityReportCommandFrame)
		{
			playerAimViewComponent.AbilityReportCommandFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
