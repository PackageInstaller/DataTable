#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleAvatarInfoComponentSerializer : ComponentSerializer<RoleAvatarInfoComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RoleAvatarInfoComponent roleAvatarInfoComponent = ComponentSerializer<RoleAvatarInfoComponent>.Cast(lhs);
		RoleAvatarInfoComponent roleAvatarInfoComponent2 = ComponentSerializer<RoleAvatarInfoComponent>.Cast(rhs);
		if (roleAvatarInfoComponent == null || roleAvatarInfoComponent2 == null)
		{
			return false;
		}
		bool flag = true && roleAvatarInfoComponent.m_EnableRagDoll.Equals(roleAvatarInfoComponent2.m_EnableRagDoll);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.m_PlayerRoleId.Equals(roleAvatarInfoComponent2.m_PlayerRoleId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.GroupId.Equals(roleAvatarInfoComponent2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.PlayerEntityId.Equals(roleAvatarInfoComponent2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.PlayerId.Equals(roleAvatarInfoComponent2.PlayerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.BotTag.Equals(roleAvatarInfoComponent2.BotTag);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.OBRoleTag.Equals(roleAvatarInfoComponent2.OBRoleTag);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarInfoComponent.level.Equals(roleAvatarInfoComponent2.level);
		if (!flag)
		{
			return flag;
		}
		return flag && roleAvatarInfoComponent.AiId.Equals(roleAvatarInfoComponent2.AiId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleAvatarInfoComponent roleAvatarInfoComponent = ComponentSerializer<RoleAvatarInfoComponent>.Cast(from);
		RoleAvatarInfoComponent roleAvatarInfoComponent2 = ComponentSerializer<RoleAvatarInfoComponent>.Cast(to);
		if (roleAvatarInfoComponent != null && roleAvatarInfoComponent2 != null)
		{
			roleAvatarInfoComponent2.m_EnableRagDoll = roleAvatarInfoComponent.m_EnableRagDoll;
			roleAvatarInfoComponent2.m_PlayerRoleId = roleAvatarInfoComponent.m_PlayerRoleId;
			roleAvatarInfoComponent2.GroupId = roleAvatarInfoComponent.GroupId;
			roleAvatarInfoComponent2.PlayerEntityId = roleAvatarInfoComponent.PlayerEntityId;
			roleAvatarInfoComponent2.PlayerId = roleAvatarInfoComponent.PlayerId;
			roleAvatarInfoComponent2.BotTag = roleAvatarInfoComponent.BotTag;
			roleAvatarInfoComponent2.OBRoleTag = roleAvatarInfoComponent.OBRoleTag;
			roleAvatarInfoComponent2.level = roleAvatarInfoComponent.level;
			roleAvatarInfoComponent2.AiId = roleAvatarInfoComponent.AiId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleAvatarInfoComponent roleAvatarInfoComponent = ComponentSerializer<RoleAvatarInfoComponent>.Cast(component);
		if (roleAvatarInfoComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(roleAvatarInfoComponent.m_PlayerRoleId);
			stream.AddUInt(roleAvatarInfoComponent.GroupId);
			stream.AddUInt(roleAvatarInfoComponent.PlayerEntityId);
			stream.AddUInt(roleAvatarInfoComponent.PlayerId);
			stream.AddUInt(roleAvatarInfoComponent.BotTag);
			stream.AddUInt(roleAvatarInfoComponent.OBRoleTag);
			stream.AddInt(roleAvatarInfoComponent.level);
			stream.AddInt(roleAvatarInfoComponent.AiId);
			ulong num = 0uL;
			if (roleAvatarInfoComponent.m_EnableRagDoll)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		RoleAvatarInfoComponent roleAvatarInfoComponent = ComponentSerializer<RoleAvatarInfoComponent>.Cast(component);
		if (roleAvatarInfoComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != roleAvatarInfoComponent.m_PlayerRoleId)
		{
			roleAvatarInfoComponent.m_PlayerRoleId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != roleAvatarInfoComponent.GroupId)
		{
			roleAvatarInfoComponent.GroupId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != roleAvatarInfoComponent.PlayerEntityId)
		{
			roleAvatarInfoComponent.PlayerEntityId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != roleAvatarInfoComponent.PlayerId)
		{
			roleAvatarInfoComponent.PlayerId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != roleAvatarInfoComponent.BotTag)
		{
			roleAvatarInfoComponent.BotTag = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != roleAvatarInfoComponent.OBRoleTag)
		{
			roleAvatarInfoComponent.OBRoleTag = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != roleAvatarInfoComponent.level)
		{
			roleAvatarInfoComponent.level = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num8 = stream.ReadInt();
		if (num8 != roleAvatarInfoComponent.AiId)
		{
			roleAvatarInfoComponent.AiId = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		roleAvatarInfoComponent.m_EnableRagDoll = (num9 & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
