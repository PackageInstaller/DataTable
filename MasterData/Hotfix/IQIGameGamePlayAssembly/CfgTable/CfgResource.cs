using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgResource
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Url { get; private set; }

	public int GameArea { get; private set; }

	private CfgResource(ByteBuf _buf, _TbCommonResource _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		Url = _commonData._field0.get_Item(index);
		GameArea = _buf.ReadInt();
	}

	internal static CfgResource DeserializeCfgResource(ByteBuf _buf, _TbCommonResource _commonData)
	{
		return new CfgResource(_buf, _commonData);
	}
}
