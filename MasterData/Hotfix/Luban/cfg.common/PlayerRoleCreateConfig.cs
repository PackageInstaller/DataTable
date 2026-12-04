using Luban.Serialization;

namespace cfg.common;

public sealed class PlayerRoleCreateConfig : BeanBase
{
	public readonly int Id;

	public readonly int RoleId1;

	public readonly int RoleId2;

	public readonly int RoleId3;

	public readonly int GroupId;

	public readonly int GroupIndex;

	public readonly int? PlayerName;

	public readonly Vec3 SpawnPosition;

	public readonly Vec3 SpawnRotation;

	public const int __ID__ = 894977912;

	public PlayerRoleCreateConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		RoleId1 = _buf.ReadInt();
		RoleId2 = _buf.ReadInt();
		RoleId3 = _buf.ReadInt();
		GroupId = _buf.ReadInt();
		GroupIndex = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			PlayerName = _buf.ReadInt();
		}
		else
		{
			PlayerName = null;
		}
		SpawnPosition = Vec3.DeserializeVec3(_buf);
		SpawnRotation = Vec3.DeserializeVec3(_buf);
	}

	public static PlayerRoleCreateConfig DeserializePlayerRoleCreateConfig(ByteBuf _buf)
	{
		return new PlayerRoleCreateConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 894977912;
	}

	public void ResolveRef(Tables tables)
	{
		SpawnPosition?.ResolveRef(tables);
		SpawnRotation?.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",RoleId1:" + RoleId1 + ",RoleId2:" + RoleId2 + ",RoleId3:" + RoleId3 + ",GroupId:" + GroupId + ",GroupIndex:" + GroupIndex + ",PlayerName:" + PlayerName + ",SpawnPosition:" + SpawnPosition?.ToString() + ",SpawnRotation:" + SpawnRotation?.ToString() + ",}";
	}
}
