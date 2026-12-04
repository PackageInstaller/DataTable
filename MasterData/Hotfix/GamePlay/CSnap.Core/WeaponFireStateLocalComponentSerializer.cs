#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponFireStateLocalComponentSerializer : ComponentSerializer<WeaponFireStateLocalComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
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
		EWeaponMainStateType eWeaponMainStateType = (EWeaponMainStateType)lhs.ReadByte();
		EWeaponMainStateType eWeaponMainStateType2 = (EWeaponMainStateType)rhs.ReadByte();
		flag = flag && eWeaponMainStateType.ValueEquals(eWeaponMainStateType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eWeaponMainStateType, eWeaponMainStateType2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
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
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponFireStateLocalComponent weaponFireStateLocalComponent = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(lhs);
		WeaponFireStateLocalComponent weaponFireStateLocalComponent2 = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(rhs);
		if (weaponFireStateLocalComponent == null || weaponFireStateLocalComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(weaponFireStateLocalComponent.CurrentMainStateElapseTime - weaponFireStateLocalComponent2.CurrentMainStateElapseTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.CurrentMainStateFrame.Equals(weaponFireStateLocalComponent2.CurrentMainStateFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.SyncMainStateTypeId.ValueEquals(weaponFireStateLocalComponent2.SyncMainStateTypeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.m_BeginFireFrame.Equals(weaponFireStateLocalComponent2.m_BeginFireFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(weaponFireStateLocalComponent.lastFireStateEndTime - weaponFireStateLocalComponent2.lastFireStateEndTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.hasReloadedAmmo.Equals(weaponFireStateLocalComponent2.hasReloadedAmmo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.StartFireDownInState.Equals(weaponFireStateLocalComponent2.StartFireDownInState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.IsEmptyReload.Equals(weaponFireStateLocalComponent2.IsEmptyReload);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(weaponFireStateLocalComponent.bulletMoveEndPoint - weaponFireStateLocalComponent2.bulletMoveEndPoint) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.bHasRotationMoveDuringFireState.Equals(weaponFireStateLocalComponent2.bHasRotationMoveDuringFireState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(weaponFireStateLocalComponent.LastMove_CamRot - weaponFireStateLocalComponent2.LastMove_CamRot) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateLocalComponent.bAutoAimEtcHappenedDuringFireState.Equals(weaponFireStateLocalComponent2.bAutoAimEtcHappenedDuringFireState);
		if (!flag)
		{
			return flag;
		}
		return flag && weaponFireStateLocalComponent.IsJustAfterAds.Equals(weaponFireStateLocalComponent2.IsJustAfterAds);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponFireStateLocalComponent weaponFireStateLocalComponent = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(from);
		WeaponFireStateLocalComponent weaponFireStateLocalComponent2 = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(to);
		if (weaponFireStateLocalComponent != null && weaponFireStateLocalComponent2 != null)
		{
			weaponFireStateLocalComponent2.CurrentMainStateElapseTime = weaponFireStateLocalComponent.CurrentMainStateElapseTime;
			weaponFireStateLocalComponent2.CurrentMainStateFrame = weaponFireStateLocalComponent.CurrentMainStateFrame;
			weaponFireStateLocalComponent2.SyncMainStateTypeId = weaponFireStateLocalComponent.SyncMainStateTypeId;
			weaponFireStateLocalComponent2.m_BeginFireFrame = weaponFireStateLocalComponent.m_BeginFireFrame;
			weaponFireStateLocalComponent2.lastFireStateEndTime = weaponFireStateLocalComponent.lastFireStateEndTime;
			weaponFireStateLocalComponent2.hasReloadedAmmo = weaponFireStateLocalComponent.hasReloadedAmmo;
			weaponFireStateLocalComponent2.StartFireDownInState = weaponFireStateLocalComponent.StartFireDownInState;
			weaponFireStateLocalComponent2.IsEmptyReload = weaponFireStateLocalComponent.IsEmptyReload;
			weaponFireStateLocalComponent2.bulletMoveEndPoint = weaponFireStateLocalComponent.bulletMoveEndPoint;
			weaponFireStateLocalComponent2.bHasRotationMoveDuringFireState = weaponFireStateLocalComponent.bHasRotationMoveDuringFireState;
			weaponFireStateLocalComponent2.LastMove_CamRot = weaponFireStateLocalComponent.LastMove_CamRot;
			weaponFireStateLocalComponent2.bAutoAimEtcHappenedDuringFireState = weaponFireStateLocalComponent.bAutoAimEtcHappenedDuringFireState;
			weaponFireStateLocalComponent2.IsJustAfterAds = weaponFireStateLocalComponent.IsJustAfterAds;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponFireStateLocalComponent weaponFireStateLocalComponent = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(component);
		if (weaponFireStateLocalComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(weaponFireStateLocalComponent.CurrentMainStateElapseTime * 1000f));
			stream.AddUInt(weaponFireStateLocalComponent.CurrentMainStateFrame);
			stream.AddByte((byte)weaponFireStateLocalComponent.SyncMainStateTypeId);
			stream.AddUInt(weaponFireStateLocalComponent.m_BeginFireFrame);
			stream.AddInt((int)math.round(weaponFireStateLocalComponent.lastFireStateEndTime * 1000f));
			stream.AddInt((int)math.round(weaponFireStateLocalComponent.bulletMoveEndPoint.x * 1000f)).AddInt((int)math.round(weaponFireStateLocalComponent.bulletMoveEndPoint.y * 1000f)).AddInt((int)math.round(weaponFireStateLocalComponent.bulletMoveEndPoint.z * 1000f));
			stream.AddInt((int)math.round(weaponFireStateLocalComponent.LastMove_CamRot.x * 1000f)).AddInt((int)math.round(weaponFireStateLocalComponent.LastMove_CamRot.y * 1000f)).AddInt((int)math.round(weaponFireStateLocalComponent.LastMove_CamRot.z * 1000f));
			ulong num = 0uL;
			if (weaponFireStateLocalComponent.hasReloadedAmmo)
			{
				num |= 1;
			}
			if (weaponFireStateLocalComponent.StartFireDownInState)
			{
				num |= 2;
			}
			if (weaponFireStateLocalComponent.IsEmptyReload)
			{
				num |= 4;
			}
			if (weaponFireStateLocalComponent.bHasRotationMoveDuringFireState)
			{
				num |= 8;
			}
			if (weaponFireStateLocalComponent.bAutoAimEtcHappenedDuringFireState)
			{
				num |= 0x10;
			}
			if (weaponFireStateLocalComponent.IsJustAfterAds)
			{
				num |= 0x20;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		WeaponFireStateLocalComponent weaponFireStateLocalComponent = ComponentSerializer<WeaponFireStateLocalComponent>.Cast(component);
		if (weaponFireStateLocalComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != weaponFireStateLocalComponent.CurrentMainStateElapseTime)
		{
			weaponFireStateLocalComponent.CurrentMainStateElapseTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != weaponFireStateLocalComponent.CurrentMainStateFrame)
		{
			weaponFireStateLocalComponent.CurrentMainStateFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		EWeaponMainStateType eWeaponMainStateType = (EWeaponMainStateType)stream.ReadByte();
		if (eWeaponMainStateType != weaponFireStateLocalComponent.SyncMainStateTypeId)
		{
			weaponFireStateLocalComponent.SyncMainStateTypeId = eWeaponMainStateType;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != weaponFireStateLocalComponent.m_BeginFireFrame)
		{
			weaponFireStateLocalComponent.m_BeginFireFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != weaponFireStateLocalComponent.lastFireStateEndTime)
		{
			weaponFireStateLocalComponent.lastFireStateEndTime = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != weaponFireStateLocalComponent.bulletMoveEndPoint;
		if (bool5.x || bool5.y || bool5.z)
		{
			weaponFireStateLocalComponent.bulletMoveEndPoint = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != weaponFireStateLocalComponent.LastMove_CamRot;
		if (bool6.x || bool6.y || bool6.z)
		{
			weaponFireStateLocalComponent.LastMove_CamRot = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		weaponFireStateLocalComponent.hasReloadedAmmo = (num5 & 1) != 0;
		weaponFireStateLocalComponent.StartFireDownInState = (num5 & 2) != 0;
		weaponFireStateLocalComponent.IsEmptyReload = (num5 & 4) != 0;
		weaponFireStateLocalComponent.bHasRotationMoveDuringFireState = (num5 & 8) != 0;
		weaponFireStateLocalComponent.bAutoAimEtcHappenedDuringFireState = (num5 & 0x10) != 0;
		weaponFireStateLocalComponent.IsJustAfterAds = (num5 & 0x20) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
