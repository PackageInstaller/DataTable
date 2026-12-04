using Luban.Serialization;

namespace cfg.common;

public sealed class RolePrefabConfig : BeanBase
{
	public readonly RoleName NameEnum;

	public readonly bool IsColorVariantSkin;

	public readonly string BattlePrefabModelPath;

	public readonly string LobbyPrefabModelPath;

	public const int __ID__ = -48663745;

	public RolePrefabConfig(ByteBuf _buf)
	{
		NameEnum = (RoleName)_buf.ReadInt();
		IsColorVariantSkin = _buf.ReadBool();
		BattlePrefabModelPath = _buf.ReadString();
		LobbyPrefabModelPath = _buf.ReadString();
	}

	public static RolePrefabConfig DeserializeRolePrefabConfig(ByteBuf _buf)
	{
		return new RolePrefabConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -48663745;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ nameEnum:" + NameEnum.ToString() + ",isColorVariantSkin:" + IsColorVariantSkin + ",battlePrefabModelPath:" + BattlePrefabModelPath + ",lobbyPrefabModelPath:" + LobbyPrefabModelPath + ",}";
	}
}
