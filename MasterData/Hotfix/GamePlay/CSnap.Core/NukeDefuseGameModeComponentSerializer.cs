#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class NukeDefuseGameModeComponentSerializer : ComponentSerializer<NukeDefuseGameModeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 81;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && (float)math.abs(num15 - num16) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		int num17 = lhs.ReadInt();
		int num18 = rhs.ReadInt();
		flag = flag && (float)math.abs(num17 - num18) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		uint num21 = lhs.ReadUInt();
		uint num22 = rhs.ReadUInt();
		flag = flag && num21.Equals(num22);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num21, num22);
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
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
			Log.Publish("compare failed !!,type {0} index = 13, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		int3 int9 = default;
		int9.x = lhs.ReadInt();
		int9.y = lhs.ReadInt();
		int9.z = lhs.ReadInt();
		int3 int10 = default;
		int10.x = rhs.ReadInt();
		int10.y = rhs.ReadInt();
		int10.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int9 - int10) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 14, local :{1}, remote:{2}", GetType().Name, int9, int10);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(lhs);
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent2 = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(rhs);
		if (nukeDefuseGameModeComponent == null || nukeDefuseGameModeComponent2 == null)
		{
			return false;
		}
		bool flag = true && nukeDefuseGameModeComponent.PasswordResults == nukeDefuseGameModeComponent2.PasswordResults;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.redZoneRadius - nukeDefuseGameModeComponent2.redZoneRadius) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.yellowZoneRadius - nukeDefuseGameModeComponent2.yellowZoneRadius) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.blueZoneRadius - nukeDefuseGameModeComponent2.blueZoneRadius) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.redZoneExpansionRate - nukeDefuseGameModeComponent2.redZoneExpansionRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.redZoneDamagePerSeconds - nukeDefuseGameModeComponent2.redZoneDamagePerSeconds) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.yellowZoneExpansionRate - nukeDefuseGameModeComponent2.yellowZoneExpansionRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.yellowZoneDamagePerSeconds - nukeDefuseGameModeComponent2.yellowZoneDamagePerSeconds) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.blueZoneExpansionRate - nukeDefuseGameModeComponent2.blueZoneExpansionRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(nukeDefuseGameModeComponent.blueZoneDamagePerSeconds - nukeDefuseGameModeComponent2.blueZoneDamagePerSeconds) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && nukeDefuseGameModeComponent.StartFrame.Equals(nukeDefuseGameModeComponent2.StartFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && nukeDefuseGameModeComponent.FinishFrame.Equals(nukeDefuseGameModeComponent2.FinishFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(nukeDefuseGameModeComponent.RedCenterPos - nukeDefuseGameModeComponent2.RedCenterPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(nukeDefuseGameModeComponent.YellowCenterPos - nukeDefuseGameModeComponent2.YellowCenterPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(nukeDefuseGameModeComponent.BlueCenterPos - nukeDefuseGameModeComponent2.BlueCenterPos) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(from);
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent2 = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(to);
		if (nukeDefuseGameModeComponent == null || nukeDefuseGameModeComponent2 == null)
		{
			return;
		}
		nukeDefuseGameModeComponent2.PasswordResults.Clear();
		foreach (int passwordResult in nukeDefuseGameModeComponent.PasswordResults)
		{
			nukeDefuseGameModeComponent2.PasswordResults.Add(passwordResult);
		}
		nukeDefuseGameModeComponent2.PasswordResults.Version = nukeDefuseGameModeComponent.PasswordResults.Version;
		nukeDefuseGameModeComponent2.redZoneRadius = nukeDefuseGameModeComponent.redZoneRadius;
		nukeDefuseGameModeComponent2.yellowZoneRadius = nukeDefuseGameModeComponent.yellowZoneRadius;
		nukeDefuseGameModeComponent2.blueZoneRadius = nukeDefuseGameModeComponent.blueZoneRadius;
		nukeDefuseGameModeComponent2.redZoneExpansionRate = nukeDefuseGameModeComponent.redZoneExpansionRate;
		nukeDefuseGameModeComponent2.redZoneDamagePerSeconds = nukeDefuseGameModeComponent.redZoneDamagePerSeconds;
		nukeDefuseGameModeComponent2.yellowZoneExpansionRate = nukeDefuseGameModeComponent.yellowZoneExpansionRate;
		nukeDefuseGameModeComponent2.yellowZoneDamagePerSeconds = nukeDefuseGameModeComponent.yellowZoneDamagePerSeconds;
		nukeDefuseGameModeComponent2.blueZoneExpansionRate = nukeDefuseGameModeComponent.blueZoneExpansionRate;
		nukeDefuseGameModeComponent2.blueZoneDamagePerSeconds = nukeDefuseGameModeComponent.blueZoneDamagePerSeconds;
		nukeDefuseGameModeComponent2.StartFrame = nukeDefuseGameModeComponent.StartFrame;
		nukeDefuseGameModeComponent2.FinishFrame = nukeDefuseGameModeComponent.FinishFrame;
		nukeDefuseGameModeComponent2.RedCenterPos = nukeDefuseGameModeComponent.RedCenterPos;
		nukeDefuseGameModeComponent2.YellowCenterPos = nukeDefuseGameModeComponent.YellowCenterPos;
		nukeDefuseGameModeComponent2.BlueCenterPos = nukeDefuseGameModeComponent.BlueCenterPos;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(component);
		if (nukeDefuseGameModeComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddValueVersionList(nukeDefuseGameModeComponent.PasswordResults);
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.redZoneRadius * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.yellowZoneRadius * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.blueZoneRadius * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.redZoneExpansionRate * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.redZoneDamagePerSeconds * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.yellowZoneExpansionRate * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.yellowZoneDamagePerSeconds * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.blueZoneExpansionRate * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.blueZoneDamagePerSeconds * 1000f));
			stream.AddUInt(nukeDefuseGameModeComponent.StartFrame);
			stream.AddUInt(nukeDefuseGameModeComponent.FinishFrame);
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.RedCenterPos.x * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.RedCenterPos.y * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.RedCenterPos.z * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.YellowCenterPos.x * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.YellowCenterPos.y * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.YellowCenterPos.z * 1000f));
			stream.AddInt((int)math.round(nukeDefuseGameModeComponent.BlueCenterPos.x * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.BlueCenterPos.y * 1000f)).AddInt((int)math.round(nukeDefuseGameModeComponent.BlueCenterPos.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		NukeDefuseGameModeComponent nukeDefuseGameModeComponent = ComponentSerializer<NukeDefuseGameModeComponent>.Cast(component);
		if (nukeDefuseGameModeComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		if (flag)
		{
			stream.ReadValueVersionList(nukeDefuseGameModeComponent.PasswordResults);
		}
		else
		{
			stream.ReadValueVersionList(nukeDefuseGameModeComponent.PasswordResults);
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != nukeDefuseGameModeComponent.redZoneRadius)
		{
			nukeDefuseGameModeComponent.redZoneRadius = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != nukeDefuseGameModeComponent.yellowZoneRadius)
		{
			nukeDefuseGameModeComponent.yellowZoneRadius = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != nukeDefuseGameModeComponent.blueZoneRadius)
		{
			nukeDefuseGameModeComponent.blueZoneRadius = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != nukeDefuseGameModeComponent.redZoneExpansionRate)
		{
			nukeDefuseGameModeComponent.redZoneExpansionRate = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != nukeDefuseGameModeComponent.redZoneDamagePerSeconds)
		{
			nukeDefuseGameModeComponent.redZoneDamagePerSeconds = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != nukeDefuseGameModeComponent.yellowZoneExpansionRate)
		{
			nukeDefuseGameModeComponent.yellowZoneExpansionRate = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != nukeDefuseGameModeComponent.yellowZoneDamagePerSeconds)
		{
			nukeDefuseGameModeComponent.yellowZoneDamagePerSeconds = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num8 = (float)stream.ReadInt() / 1000f;
		if (num8 != nukeDefuseGameModeComponent.blueZoneExpansionRate)
		{
			nukeDefuseGameModeComponent.blueZoneExpansionRate = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num9 = (float)stream.ReadInt() / 1000f;
		if (num9 != nukeDefuseGameModeComponent.blueZoneDamagePerSeconds)
		{
			nukeDefuseGameModeComponent.blueZoneDamagePerSeconds = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != nukeDefuseGameModeComponent.StartFrame)
		{
			nukeDefuseGameModeComponent.StartFrame = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num11 = stream.ReadUInt();
		if (num11 != nukeDefuseGameModeComponent.FinishFrame)
		{
			nukeDefuseGameModeComponent.FinishFrame = num11;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != nukeDefuseGameModeComponent.RedCenterPos;
		if (bool5.x || bool5.y || bool5.z)
		{
			nukeDefuseGameModeComponent.RedCenterPos = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != nukeDefuseGameModeComponent.YellowCenterPos;
		if (bool6.x || bool6.y || bool6.z)
		{
			nukeDefuseGameModeComponent.YellowCenterPos = float6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != nukeDefuseGameModeComponent.BlueCenterPos;
		if (bool7.x || bool7.y || bool7.z)
		{
			nukeDefuseGameModeComponent.BlueCenterPos = float7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
