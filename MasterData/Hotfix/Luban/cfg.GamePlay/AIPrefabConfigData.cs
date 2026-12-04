using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class AIPrefabConfigData : BeanBase
{
	public readonly string AIConfigName;

	public readonly float Radius;

	public readonly float Height;

	public readonly float AimSupportBoxCenterX;

	public readonly float AimSupportBoxSizeX;

	public readonly float AutoFireBoxCenterX;

	public readonly float AutoFireBoxSizeX;

	public readonly float AimSupportBoxCenterY;

	public readonly float AimSupportBoxSizeY;

	public readonly float AutoFireBoxCenterY;

	public readonly float AutoFireBoxSizeY;

	public readonly float AimSupportBoxCenterZ;

	public readonly float AimSupportBoxSizeZ;

	public readonly float AutoFireBoxCenterZ;

	public readonly float AutoFireBoxSizeZ;

	public const int __ID__ = -1783709824;

	public AIPrefabConfigData(ByteBuf _buf)
	{
		AIConfigName = _buf.ReadString();
		Radius = _buf.ReadFloat();
		Height = _buf.ReadFloat();
		AimSupportBoxCenterX = _buf.ReadFloat();
		AimSupportBoxSizeX = _buf.ReadFloat();
		AutoFireBoxCenterX = _buf.ReadFloat();
		AutoFireBoxSizeX = _buf.ReadFloat();
		AimSupportBoxCenterY = _buf.ReadFloat();
		AimSupportBoxSizeY = _buf.ReadFloat();
		AutoFireBoxCenterY = _buf.ReadFloat();
		AutoFireBoxSizeY = _buf.ReadFloat();
		AimSupportBoxCenterZ = _buf.ReadFloat();
		AimSupportBoxSizeZ = _buf.ReadFloat();
		AutoFireBoxCenterZ = _buf.ReadFloat();
		AutoFireBoxSizeZ = _buf.ReadFloat();
	}

	public static AIPrefabConfigData DeserializeAIPrefabConfigData(ByteBuf _buf)
	{
		return new AIPrefabConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return -1783709824;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ AIConfigName:" + AIConfigName + ",Radius:" + Radius + ",Height:" + Height + ",AimSupportBoxCenterX:" + AimSupportBoxCenterX + ",AimSupportBoxSizeX:" + AimSupportBoxSizeX + ",AutoFireBoxCenterX:" + AutoFireBoxCenterX + ",AutoFireBoxSizeX:" + AutoFireBoxSizeX + ",AimSupportBoxCenterY:" + AimSupportBoxCenterY + ",AimSupportBoxSizeY:" + AimSupportBoxSizeY + ",AutoFireBoxCenterY:" + AutoFireBoxCenterY + ",AutoFireBoxSizeY:" + AutoFireBoxSizeY + ",AimSupportBoxCenterZ:" + AimSupportBoxCenterZ + ",AimSupportBoxSizeZ:" + AimSupportBoxSizeZ + ",AutoFireBoxCenterZ:" + AutoFireBoxCenterZ + ",AutoFireBoxSizeZ:" + AutoFireBoxSizeZ + ",}";
	}
}
