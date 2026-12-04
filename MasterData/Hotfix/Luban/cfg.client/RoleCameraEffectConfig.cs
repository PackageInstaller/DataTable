using Luban.Serialization;

namespace cfg.client;

public sealed class RoleCameraEffectConfig : BeanBase
{
	public readonly int Id;

	public readonly string JumpEffectAssetName;

	public readonly string LandEffectAssetName;

	public readonly string LandHighEffectAssetName;

	public readonly string LandWalkEffectAssetName;

	public readonly string LandSprintEffectAssetName;

	public readonly string DashEffectAssetName;

	public const int __ID__ = -670500687;

	public RoleCameraEffectConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		JumpEffectAssetName = _buf.ReadString();
		LandEffectAssetName = _buf.ReadString();
		LandHighEffectAssetName = _buf.ReadString();
		LandWalkEffectAssetName = _buf.ReadString();
		LandSprintEffectAssetName = _buf.ReadString();
		DashEffectAssetName = _buf.ReadString();
	}

	public static RoleCameraEffectConfig DeserializeRoleCameraEffectConfig(ByteBuf _buf)
	{
		return new RoleCameraEffectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -670500687;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",JumpEffectAssetName:" + JumpEffectAssetName + ",LandEffectAssetName:" + LandEffectAssetName + ",LandHighEffectAssetName:" + LandHighEffectAssetName + ",LandWalkEffectAssetName:" + LandWalkEffectAssetName + ",LandSprintEffectAssetName:" + LandSprintEffectAssetName + ",DashEffectAssetName:" + DashEffectAssetName + ",}";
	}
}
