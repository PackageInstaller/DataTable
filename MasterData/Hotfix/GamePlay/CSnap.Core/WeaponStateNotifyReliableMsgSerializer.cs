#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponStateNotifyReliableMsgSerializer : ComponentSerializer<WeaponStateNotifyReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 26;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EWeaponLayer eWeaponLayer = (EWeaponLayer)lhs.ReadByte();
		EWeaponLayer eWeaponLayer2 = (EWeaponLayer)rhs.ReadByte();
		flag = flag && eWeaponLayer.ValueEquals(eWeaponLayer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eWeaponLayer, eWeaponLayer2);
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
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(lhs);
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg2 = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(rhs);
		if (weaponStateNotifyReliableMsg == null || weaponStateNotifyReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && weaponStateNotifyReliableMsg.WeaponLayer.ValueEquals(weaponStateNotifyReliableMsg2.WeaponLayer);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.State.Equals(weaponStateNotifyReliableMsg2.State);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.WeaponEntityId.Equals(weaponStateNotifyReliableMsg2.WeaponEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.OwnerRoleEntityId.Equals(weaponStateNotifyReliableMsg2.OwnerRoleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.Consumed.Equals(weaponStateNotifyReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.RequestFrame.Equals(weaponStateNotifyReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.CheckEntityID.Equals(weaponStateNotifyReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.CheckKeepFrame.Equals(weaponStateNotifyReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponStateNotifyReliableMsg.UnDiscard.Equals(weaponStateNotifyReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && weaponStateNotifyReliableMsg.WaitCheckEntity.Equals(weaponStateNotifyReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(from);
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg2 = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(to);
		if (weaponStateNotifyReliableMsg != null && weaponStateNotifyReliableMsg2 != null)
		{
			weaponStateNotifyReliableMsg2.WeaponLayer = weaponStateNotifyReliableMsg.WeaponLayer;
			weaponStateNotifyReliableMsg2.State = weaponStateNotifyReliableMsg.State;
			weaponStateNotifyReliableMsg2.WeaponEntityId = weaponStateNotifyReliableMsg.WeaponEntityId;
			weaponStateNotifyReliableMsg2.OwnerRoleEntityId = weaponStateNotifyReliableMsg.OwnerRoleEntityId;
			weaponStateNotifyReliableMsg2.Consumed = weaponStateNotifyReliableMsg.Consumed;
			weaponStateNotifyReliableMsg2.RequestFrame = weaponStateNotifyReliableMsg.RequestFrame;
			weaponStateNotifyReliableMsg2.CheckEntityID = weaponStateNotifyReliableMsg.CheckEntityID;
			weaponStateNotifyReliableMsg2.CheckKeepFrame = weaponStateNotifyReliableMsg.CheckKeepFrame;
			weaponStateNotifyReliableMsg2.UnDiscard = weaponStateNotifyReliableMsg.UnDiscard;
			weaponStateNotifyReliableMsg2.WaitCheckEntity = weaponStateNotifyReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(component);
		if (weaponStateNotifyReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddByte((byte)weaponStateNotifyReliableMsg.WeaponLayer);
			stream.AddByte(weaponStateNotifyReliableMsg.State);
			stream.AddUInt(weaponStateNotifyReliableMsg.WeaponEntityId);
			stream.AddUInt(weaponStateNotifyReliableMsg.OwnerRoleEntityId);
			stream.AddUInt(weaponStateNotifyReliableMsg.RequestFrame);
			stream.AddUInt(weaponStateNotifyReliableMsg.CheckEntityID);
			stream.AddUInt(weaponStateNotifyReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (weaponStateNotifyReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (weaponStateNotifyReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (weaponStateNotifyReliableMsg.WaitCheckEntity)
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
		WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg = ComponentSerializer<WeaponStateNotifyReliableMsg>.Cast(component);
		if (weaponStateNotifyReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		EWeaponLayer eWeaponLayer = (EWeaponLayer)stream.ReadByte();
		if (eWeaponLayer != weaponStateNotifyReliableMsg.WeaponLayer)
		{
			weaponStateNotifyReliableMsg.WeaponLayer = eWeaponLayer;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		byte b = stream.ReadByte();
		if (b != weaponStateNotifyReliableMsg.State)
		{
			weaponStateNotifyReliableMsg.State = b;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != weaponStateNotifyReliableMsg.WeaponEntityId)
		{
			weaponStateNotifyReliableMsg.WeaponEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != weaponStateNotifyReliableMsg.OwnerRoleEntityId)
		{
			weaponStateNotifyReliableMsg.OwnerRoleEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != weaponStateNotifyReliableMsg.RequestFrame)
		{
			weaponStateNotifyReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != weaponStateNotifyReliableMsg.CheckEntityID)
		{
			weaponStateNotifyReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != weaponStateNotifyReliableMsg.CheckKeepFrame)
		{
			weaponStateNotifyReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		weaponStateNotifyReliableMsg.Consumed = (num6 & 1) != 0;
		weaponStateNotifyReliableMsg.UnDiscard = (num6 & 2) != 0;
		weaponStateNotifyReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
