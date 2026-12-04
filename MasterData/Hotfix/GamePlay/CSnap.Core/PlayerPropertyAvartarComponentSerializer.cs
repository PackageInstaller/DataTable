#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerPropertyAvartarComponentSerializer : ComponentSerializer<PlayerPropertyAvartarComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

	protected override byte TypeQualifiers => 2;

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
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(lhs);
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent2 = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(rhs);
		if (playerPropertyAvartarComponent == null || playerPropertyAvartarComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerPropertyAvartarComponent.GroupId.Equals(playerPropertyAvartarComponent2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerPropertyAvartarComponent.PlayerIndex.Equals(playerPropertyAvartarComponent2.PlayerIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerPropertyAvartarComponent.PlayerName.Equals(playerPropertyAvartarComponent2.PlayerName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerPropertyAvartarComponent.NameplateId.Equals(playerPropertyAvartarComponent2.NameplateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerPropertyAvartarComponent.m_RoleIDs == playerPropertyAvartarComponent2.m_RoleIDs;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerPropertyAvartarComponent.IsVip.Equals(playerPropertyAvartarComponent2.IsVip);
		if (!flag)
		{
			return flag;
		}
		return flag && playerPropertyAvartarComponent.AFKCheck.Equals(playerPropertyAvartarComponent2.AFKCheck);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(from);
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent2 = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(to);
		if (playerPropertyAvartarComponent == null || playerPropertyAvartarComponent2 == null)
		{
			return;
		}
		playerPropertyAvartarComponent2.GroupId = playerPropertyAvartarComponent.GroupId;
		playerPropertyAvartarComponent2.PlayerIndex = playerPropertyAvartarComponent.PlayerIndex;
		playerPropertyAvartarComponent2.PlayerName = playerPropertyAvartarComponent.PlayerName;
		playerPropertyAvartarComponent2.NameplateId = playerPropertyAvartarComponent.NameplateId;
		playerPropertyAvartarComponent2.m_RoleIDs.Clear();
		foreach (uint roleID in playerPropertyAvartarComponent.m_RoleIDs)
		{
			playerPropertyAvartarComponent2.m_RoleIDs.Add(roleID);
		}
		playerPropertyAvartarComponent2.m_RoleIDs.Version = playerPropertyAvartarComponent.m_RoleIDs.Version;
		playerPropertyAvartarComponent2.IsVip = playerPropertyAvartarComponent.IsVip;
		playerPropertyAvartarComponent2.AFKCheck = playerPropertyAvartarComponent.AFKCheck;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(component);
		if (playerPropertyAvartarComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerPropertyAvartarComponent.GroupId);
			stream.AddUInt(playerPropertyAvartarComponent.PlayerIndex);
			stream.AddString(playerPropertyAvartarComponent.PlayerName);
			stream.AddInt(playerPropertyAvartarComponent.NameplateId);
			stream.AddValueVersionList(playerPropertyAvartarComponent.m_RoleIDs);
			stream.AddInt(playerPropertyAvartarComponent.AFKCheck);
			ulong num = 0uL;
			if (playerPropertyAvartarComponent.IsVip)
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
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = ComponentSerializer<PlayerPropertyAvartarComponent>.Cast(component);
		if (playerPropertyAvartarComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerPropertyAvartarComponent.GroupId)
		{
			playerPropertyAvartarComponent.GroupId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerPropertyAvartarComponent.PlayerIndex)
		{
			playerPropertyAvartarComponent.PlayerIndex = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			playerPropertyAvartarComponent.PlayerName = stream.ReadString();
		}
		else
		{
			playerPropertyAvartarComponent.PlayerName = stream.ReadString();
		}
		int num3 = stream.ReadInt();
		if (num3 != playerPropertyAvartarComponent.NameplateId)
		{
			playerPropertyAvartarComponent.NameplateId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerPropertyAvartarComponent.m_RoleIDs);
		}
		else
		{
			stream.ReadValueVersionList(playerPropertyAvartarComponent.m_RoleIDs);
		}
		int num4 = stream.ReadInt();
		if (num4 != playerPropertyAvartarComponent.AFKCheck)
		{
			playerPropertyAvartarComponent.AFKCheck = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		playerPropertyAvartarComponent.IsVip = (num5 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
