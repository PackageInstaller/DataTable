using Luban.Serialization;

namespace cfg.common;

public sealed class SettingCustomizeConfig : BeanBase
{
	public readonly string UIControlType;

	public readonly PlayerInputType CodeMapping;

	public readonly string CustomizeImage;

	public readonly int OutlineImage;

	public readonly bool CanSelected;

	public readonly int SizeRangeX;

	public readonly int SizeRangeY;

	public readonly int AlphaRangeX;

	public readonly int AlphaRangeY;

	public readonly int Layer;

	public readonly bool CanInvisible;

	public readonly SettingSideType ScreenSideType;

	public readonly string ButtonMoveType;

	public const int __ID__ = -431370120;

	public SettingCustomizeConfig(ByteBuf _buf)
	{
		UIControlType = _buf.ReadString();
		CodeMapping = (PlayerInputType)_buf.ReadInt();
		CustomizeImage = _buf.ReadString();
		OutlineImage = _buf.ReadInt();
		CanSelected = _buf.ReadBool();
		SizeRangeX = _buf.ReadInt();
		SizeRangeY = _buf.ReadInt();
		AlphaRangeX = _buf.ReadInt();
		AlphaRangeY = _buf.ReadInt();
		Layer = _buf.ReadInt();
		CanInvisible = _buf.ReadBool();
		ScreenSideType = (SettingSideType)_buf.ReadInt();
		ButtonMoveType = _buf.ReadString();
	}

	public static SettingCustomizeConfig DeserializeSettingCustomizeConfig(ByteBuf _buf)
	{
		return new SettingCustomizeConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -431370120;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ UIControlType:" + UIControlType + ",CodeMapping:" + CodeMapping.ToString() + ",CustomizeImage:" + CustomizeImage + ",OutlineImage:" + OutlineImage + ",CanSelected:" + CanSelected + ",SizeRangeX:" + SizeRangeX + ",SizeRangeY:" + SizeRangeY + ",AlphaRangeX:" + AlphaRangeX + ",AlphaRangeY:" + AlphaRangeY + ",Layer:" + Layer + ",CanInvisible:" + CanInvisible + ",ScreenSideType:" + ScreenSideType.ToString() + ",ButtonMoveType:" + ButtonMoveType + ",}";
	}
}
