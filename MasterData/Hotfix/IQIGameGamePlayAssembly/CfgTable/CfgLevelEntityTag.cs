using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelEntityTag
{
	public int Id { get; private set; }

	public int Tag { get; private set; }

	public int LevelCid { get; private set; }

	private CfgLevelEntityTag(ByteBuf _buf, _TbCommonLevelEntityTag _commonData)
	{
		Id = _buf.ReadInt();
		Tag = _buf.ReadInt();
		LevelCid = _buf.ReadInt();
	}

	internal static CfgLevelEntityTag DeserializeCfgLevelEntityTag(ByteBuf _buf, _TbCommonLevelEntityTag _commonData)
	{
		return new CfgLevelEntityTag(_buf, _commonData);
	}
}
