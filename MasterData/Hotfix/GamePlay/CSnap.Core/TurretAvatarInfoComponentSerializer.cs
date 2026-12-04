#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class TurretAvatarInfoComponentSerializer : ComponentSerializer<TurretAvatarInfoComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 41;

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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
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
		List<int> listBuffer = TempCacheBuffer<int>.GetListBuffer();
		List<int> listBuffer2 = TempCacheBuffer<int>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		TurretAvatarInfoComponent turretAvatarInfoComponent = ComponentSerializer<TurretAvatarInfoComponent>.Cast(lhs);
		TurretAvatarInfoComponent turretAvatarInfoComponent2 = ComponentSerializer<TurretAvatarInfoComponent>.Cast(rhs);
		if (turretAvatarInfoComponent == null || turretAvatarInfoComponent2 == null)
		{
			return false;
		}
		bool flag = true && turretAvatarInfoComponent.GroupId.Equals(turretAvatarInfoComponent2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && turretAvatarInfoComponent.UniqueID.Equals(turretAvatarInfoComponent2.UniqueID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && turretAvatarInfoComponent.Index.Equals(turretAvatarInfoComponent2.Index);
		if (!flag)
		{
			return flag;
		}
		flag = flag && turretAvatarInfoComponent.HealthThresholdIndex.Equals(turretAvatarInfoComponent2.HealthThresholdIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && turretAvatarInfoComponent.IsMainBase.Equals(turretAvatarInfoComponent2.IsMainBase);
		if (!flag)
		{
			return flag;
		}
		return flag && turretAvatarInfoComponent.LinkIndexLst.BitwiseEquals(turretAvatarInfoComponent2.LinkIndexLst);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TurretAvatarInfoComponent turretAvatarInfoComponent = ComponentSerializer<TurretAvatarInfoComponent>.Cast(from);
		TurretAvatarInfoComponent turretAvatarInfoComponent2 = ComponentSerializer<TurretAvatarInfoComponent>.Cast(to);
		if (turretAvatarInfoComponent == null || turretAvatarInfoComponent2 == null)
		{
			return;
		}
		turretAvatarInfoComponent2.GroupId = turretAvatarInfoComponent.GroupId;
		turretAvatarInfoComponent2.UniqueID = turretAvatarInfoComponent.UniqueID;
		turretAvatarInfoComponent2.Index = turretAvatarInfoComponent.Index;
		turretAvatarInfoComponent2.HealthThresholdIndex = turretAvatarInfoComponent.HealthThresholdIndex;
		turretAvatarInfoComponent2.IsMainBase = turretAvatarInfoComponent.IsMainBase;
		turretAvatarInfoComponent2.LinkIndexLst.Clear();
		foreach (int item in turretAvatarInfoComponent.LinkIndexLst)
		{
			turretAvatarInfoComponent2.LinkIndexLst.Add(item);
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TurretAvatarInfoComponent turretAvatarInfoComponent = ComponentSerializer<TurretAvatarInfoComponent>.Cast(component);
		if (turretAvatarInfoComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(turretAvatarInfoComponent.GroupId);
			stream.AddInt(turretAvatarInfoComponent.UniqueID);
			stream.AddInt(turretAvatarInfoComponent.Index);
			stream.AddUInt(turretAvatarInfoComponent.HealthThresholdIndex);
			stream.AddValueList(turretAvatarInfoComponent.LinkIndexLst);
			ulong num = 0uL;
			if (turretAvatarInfoComponent.IsMainBase)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		TurretAvatarInfoComponent turretAvatarInfoComponent = ComponentSerializer<TurretAvatarInfoComponent>.Cast(component);
		if (turretAvatarInfoComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != turretAvatarInfoComponent.GroupId)
		{
			turretAvatarInfoComponent.GroupId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != turretAvatarInfoComponent.UniqueID)
		{
			turretAvatarInfoComponent.UniqueID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != turretAvatarInfoComponent.Index)
		{
			turretAvatarInfoComponent.Index = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != turretAvatarInfoComponent.HealthThresholdIndex)
		{
			turretAvatarInfoComponent.HealthThresholdIndex = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(turretAvatarInfoComponent.LinkIndexLst);
		}
		else
		{
			stream.ReadValueList(turretAvatarInfoComponent.LinkIndexLst);
		}
		ulong num5 = stream.ReadByte();
		turretAvatarInfoComponent.IsMainBase = (num5 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
