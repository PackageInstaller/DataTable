using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgQuickBarItem
{
	public int Id { get; private set; }

	public int ItemId { get; private set; }

	private string Remark { get; set; }

	public int Sort { get; private set; }

	public int UseAudioId { get; private set; }

	private CfgQuickBarItem(ByteBuf _buf, _TbCommonQuickBarItem _commonData)
	{
		Id = _buf.ReadInt();
		ItemId = _buf.ReadInt();
		Remark = _buf.ReadString();
		Sort = _buf.ReadInt();
		UseAudioId = _buf.ReadInt();
	}

	internal static CfgQuickBarItem DeserializeCfgQuickBarItem(ByteBuf _buf, _TbCommonQuickBarItem _commonData)
	{
		return new CfgQuickBarItem(_buf, _commonData);
	}
}
