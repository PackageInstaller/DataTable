using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgGmCmd
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public string TypeName { get; private set; }

	public int SubType { get; private set; }

	public string SubTypeName { get; private set; }

	public string Name { get; private set; }

	public string Cmd { get; private set; }

	public string DefaultParam { get; private set; }

	public string Remark2 { get; private set; }

	private CfgGmCmd(ByteBuf _buf, _TbCommonGmCmd _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		TypeName = TableCenter.GetI18NText(_buf.ReadInt());
		SubType = _buf.ReadInt();
		SubTypeName = TableCenter.GetI18NText(_buf.ReadInt());
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Cmd = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		DefaultParam = _commonData._field1.get_Item(index2);
		Remark2 = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgGmCmd DeserializeCfgGmCmd(ByteBuf _buf, _TbCommonGmCmd _commonData)
	{
		return new CfgGmCmd(_buf, _commonData);
	}
}
