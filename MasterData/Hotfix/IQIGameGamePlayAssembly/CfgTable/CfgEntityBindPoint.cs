using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgEntityBindPoint
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Path { get; private set; }

	private CfgEntityBindPoint(ByteBuf _buf, _TbCommonEntityBindPoint _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		Path = _commonData._field0.get_Item(index);
	}

	internal static CfgEntityBindPoint DeserializeCfgEntityBindPoint(ByteBuf _buf, _TbCommonEntityBindPoint _commonData)
	{
		return new CfgEntityBindPoint(_buf, _commonData);
	}
}
