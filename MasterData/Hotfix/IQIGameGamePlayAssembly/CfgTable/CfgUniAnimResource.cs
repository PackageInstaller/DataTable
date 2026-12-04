using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgUniAnimResource
{
	public int Id { get; private set; }

	public int ResType { get; private set; }

	public string Resource { get; private set; }

	public string Timeline { get; private set; }

	private CfgUniAnimResource(ByteBuf _buf, _TbCommonUniAnimResource _commonData)
	{
		Id = _buf.ReadInt();
		ResType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Resource = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Timeline = _commonData._field1.get_Item(index2);
	}

	internal static CfgUniAnimResource DeserializeCfgUniAnimResource(ByteBuf _buf, _TbCommonUniAnimResource _commonData)
	{
		return new CfgUniAnimResource(_buf, _commonData);
	}
}
