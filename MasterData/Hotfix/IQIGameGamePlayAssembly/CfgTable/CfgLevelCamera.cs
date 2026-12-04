using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelCamera
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int XAngle { get; private set; }

	public int YAngle { get; private set; }

	public int YAngleMin { get; private set; }

	public int YAngleMax { get; private set; }

	public int Distance { get; private set; }

	private CfgLevelCamera(ByteBuf _buf, _TbCommonLevelCamera _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		XAngle = _buf.ReadInt();
		YAngle = _buf.ReadInt();
		YAngleMin = _buf.ReadInt();
		YAngleMax = _buf.ReadInt();
		Distance = _buf.ReadInt();
	}

	internal static CfgLevelCamera DeserializeCfgLevelCamera(ByteBuf _buf, _TbCommonLevelCamera _commonData)
	{
		return new CfgLevelCamera(_buf, _commonData);
	}
}
