#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AreaDamageDetailEffectNotifyReliableSerializer : ComponentSerializer<AreaDamageDetailEffectNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 169;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		AreaDamageDetailSpawnHitEffectParam areaDamageDetailSpawnHitEffectParam = lhs.ReadValueType<AreaDamageDetailSpawnHitEffectParam>();
		AreaDamageDetailSpawnHitEffectParam areaDamageDetailSpawnHitEffectParam2 = rhs.ReadValueType<AreaDamageDetailSpawnHitEffectParam>();
		flag = flag && areaDamageDetailSpawnHitEffectParam.ValueEquals(areaDamageDetailSpawnHitEffectParam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, areaDamageDetailSpawnHitEffectParam, areaDamageDetailSpawnHitEffectParam2);
			return flag;
		}
		List<AreaDamageDetailHitEffectParam> listBuffer = TempCacheBuffer<AreaDamageDetailHitEffectParam>.GetListBuffer();
		List<AreaDamageDetailHitEffectParam> listBuffer2 = TempCacheBuffer<AreaDamageDetailHitEffectParam>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<AreaDamageDetailHitEffectParam>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<AreaDamageDetailHitEffectParam>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(lhs);
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable2 = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(rhs);
		if (areaDamageDetailEffectNotifyReliable == null || areaDamageDetailEffectNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && areaDamageDetailEffectNotifyReliable.ConfigID.Equals(areaDamageDetailEffectNotifyReliable2.ConfigID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.OwnerEntityId.Equals(areaDamageDetailEffectNotifyReliable2.OwnerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(areaDamageDetailEffectNotifyReliable.WorldPosition - areaDamageDetailEffectNotifyReliable2.WorldPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.SpawnHitEffect.ValueEquals(areaDamageDetailEffectNotifyReliable2.SpawnHitEffect);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.HitEffects.BitwiseEquals(areaDamageDetailEffectNotifyReliable2.HitEffects);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.Consumed.Equals(areaDamageDetailEffectNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.RequestFrame.Equals(areaDamageDetailEffectNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.CheckEntityID.Equals(areaDamageDetailEffectNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.CheckKeepFrame.Equals(areaDamageDetailEffectNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && areaDamageDetailEffectNotifyReliable.UnDiscard.Equals(areaDamageDetailEffectNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && areaDamageDetailEffectNotifyReliable.WaitCheckEntity.Equals(areaDamageDetailEffectNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(from);
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable2 = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(to);
		if (areaDamageDetailEffectNotifyReliable == null || areaDamageDetailEffectNotifyReliable2 == null)
		{
			return;
		}
		areaDamageDetailEffectNotifyReliable2.ConfigID = areaDamageDetailEffectNotifyReliable.ConfigID;
		areaDamageDetailEffectNotifyReliable2.OwnerEntityId = areaDamageDetailEffectNotifyReliable.OwnerEntityId;
		areaDamageDetailEffectNotifyReliable2.WorldPosition = areaDamageDetailEffectNotifyReliable.WorldPosition;
		areaDamageDetailEffectNotifyReliable2.SpawnHitEffect = areaDamageDetailEffectNotifyReliable.SpawnHitEffect;
		areaDamageDetailEffectNotifyReliable2.HitEffects.Clear();
		foreach (AreaDamageDetailHitEffectParam hitEffect in areaDamageDetailEffectNotifyReliable.HitEffects)
		{
			areaDamageDetailEffectNotifyReliable2.HitEffects.Add(hitEffect);
		}
		areaDamageDetailEffectNotifyReliable2.Consumed = areaDamageDetailEffectNotifyReliable.Consumed;
		areaDamageDetailEffectNotifyReliable2.RequestFrame = areaDamageDetailEffectNotifyReliable.RequestFrame;
		areaDamageDetailEffectNotifyReliable2.CheckEntityID = areaDamageDetailEffectNotifyReliable.CheckEntityID;
		areaDamageDetailEffectNotifyReliable2.CheckKeepFrame = areaDamageDetailEffectNotifyReliable.CheckKeepFrame;
		areaDamageDetailEffectNotifyReliable2.UnDiscard = areaDamageDetailEffectNotifyReliable.UnDiscard;
		areaDamageDetailEffectNotifyReliable2.WaitCheckEntity = areaDamageDetailEffectNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(component);
		if (areaDamageDetailEffectNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(areaDamageDetailEffectNotifyReliable.ConfigID);
			stream.AddUInt(areaDamageDetailEffectNotifyReliable.OwnerEntityId);
			stream.AddInt((int)math.round(areaDamageDetailEffectNotifyReliable.WorldPosition.x * 1000f)).AddInt((int)math.round(areaDamageDetailEffectNotifyReliable.WorldPosition.y * 1000f)).AddInt((int)math.round(areaDamageDetailEffectNotifyReliable.WorldPosition.z * 1000f));
			stream.AddValueType(areaDamageDetailEffectNotifyReliable.SpawnHitEffect);
			stream.AddValueList(areaDamageDetailEffectNotifyReliable.HitEffects);
			stream.AddUInt(areaDamageDetailEffectNotifyReliable.RequestFrame);
			stream.AddUInt(areaDamageDetailEffectNotifyReliable.CheckEntityID);
			stream.AddUInt(areaDamageDetailEffectNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (areaDamageDetailEffectNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (areaDamageDetailEffectNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (areaDamageDetailEffectNotifyReliable.WaitCheckEntity)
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
		AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable = ComponentSerializer<AreaDamageDetailEffectNotifyReliable>.Cast(component);
		if (areaDamageDetailEffectNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != areaDamageDetailEffectNotifyReliable.ConfigID)
		{
			areaDamageDetailEffectNotifyReliable.ConfigID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != areaDamageDetailEffectNotifyReliable.OwnerEntityId)
		{
			areaDamageDetailEffectNotifyReliable.OwnerEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != areaDamageDetailEffectNotifyReliable.WorldPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			areaDamageDetailEffectNotifyReliable.WorldPosition = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		AreaDamageDetailSpawnHitEffectParam areaDamageDetailSpawnHitEffectParam = stream.ReadValueType<AreaDamageDetailSpawnHitEffectParam>();
		if (!areaDamageDetailSpawnHitEffectParam.ValueEquals(areaDamageDetailEffectNotifyReliable.SpawnHitEffect))
		{
			areaDamageDetailEffectNotifyReliable.SpawnHitEffect = areaDamageDetailSpawnHitEffectParam;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(areaDamageDetailEffectNotifyReliable.HitEffects);
		}
		else
		{
			stream.ReadValueList(areaDamageDetailEffectNotifyReliable.HitEffects);
		}
		uint num3 = stream.ReadUInt();
		if (num3 != areaDamageDetailEffectNotifyReliable.RequestFrame)
		{
			areaDamageDetailEffectNotifyReliable.RequestFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != areaDamageDetailEffectNotifyReliable.CheckEntityID)
		{
			areaDamageDetailEffectNotifyReliable.CheckEntityID = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != areaDamageDetailEffectNotifyReliable.CheckKeepFrame)
		{
			areaDamageDetailEffectNotifyReliable.CheckKeepFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		areaDamageDetailEffectNotifyReliable.Consumed = (num6 & 1) != 0;
		areaDamageDetailEffectNotifyReliable.UnDiscard = (num6 & 2) != 0;
		areaDamageDetailEffectNotifyReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
