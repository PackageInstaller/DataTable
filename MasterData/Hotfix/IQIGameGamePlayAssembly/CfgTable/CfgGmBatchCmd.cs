using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGmBatchCmd
{
	public int Id { get; private set; }

	public string Remark { get; private set; }

	public string Cmds { get; private set; }

	private CfgGmBatchCmd(ByteBuf _buf, _TbCommonGmBatchCmd _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Remark = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Cmds = _commonData._field1.get_Item(index2);
	}

	internal static CfgGmBatchCmd DeserializeCfgGmBatchCmd(ByteBuf _buf, _TbCommonGmBatchCmd _commonData)
	{
		return new CfgGmBatchCmd(_buf, _commonData);
	}
}
