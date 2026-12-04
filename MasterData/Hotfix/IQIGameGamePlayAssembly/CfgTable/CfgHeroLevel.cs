using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgHeroLevel
{
	public int Id { get; private set; }

	public int NextEXP { get; private set; }

	private CfgHeroLevel(ByteBuf _buf, _TbCommonHeroLevel _commonData)
	{
		Id = _buf.ReadInt();
		NextEXP = _buf.ReadInt();
	}

	internal static CfgHeroLevel DeserializeCfgHeroLevel(ByteBuf _buf, _TbCommonHeroLevel _commonData)
	{
		return new CfgHeroLevel(_buf, _commonData);
	}
}
