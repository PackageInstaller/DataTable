using Luban.Serialization;

namespace cfg.common;

public sealed class PlayerPawnPersistenceConfig : BeanBase
{
	public readonly int Id;

	public readonly float CameraDefaultFOV;

	public const int __ID__ = 1182801173;

	public PlayerPawnPersistenceConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		CameraDefaultFOV = _buf.ReadFloat();
	}

	public static PlayerPawnPersistenceConfig DeserializePlayerPawnPersistenceConfig(ByteBuf _buf)
	{
		return new PlayerPawnPersistenceConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1182801173;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",CameraDefaultFOV:" + CameraDefaultFOV + ",}";
	}
}
