using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgI18N
{
	public int Id { get; private set; }

	public string Str { get; private set; }

	public int RefId { get; private set; }

	private CfgI18N(ByteBuf _buf, _TbCommonI18N _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Str = _commonData._field0.get_Item(index);
		RefId = _buf.ReadInt();
	}

	internal static CfgI18N DeserializeCfgI18N(ByteBuf _buf, _TbCommonI18N _commonData)
	{
		return new CfgI18N(_buf, _commonData);
	}
}
