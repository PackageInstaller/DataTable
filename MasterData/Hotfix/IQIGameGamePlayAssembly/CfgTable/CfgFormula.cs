using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgFormula
{
	public int Id { get; private set; }

	public string Value { get; private set; }

	private CfgFormula(ByteBuf _buf, _TbCommonFormula _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Value = _commonData._field0.get_Item(index);
	}

	internal static CfgFormula DeserializeCfgFormula(ByteBuf _buf, _TbCommonFormula _commonData)
	{
		return new CfgFormula(_buf, _commonData);
	}
}
