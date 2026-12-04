using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGlobal
{
	public int Id { get; private set; }

	public string Data { get; private set; }

	private CfgGlobal(ByteBuf _buf, _TbCommonGlobal _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Data = _commonData._field0.get_Item(index);
	}

	internal static CfgGlobal DeserializeCfgGlobal(ByteBuf _buf, _TbCommonGlobal _commonData)
	{
		return new CfgGlobal(_buf, _commonData);
	}
}
