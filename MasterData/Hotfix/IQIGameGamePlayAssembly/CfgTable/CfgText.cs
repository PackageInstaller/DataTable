using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgText
{
	public int Id { get; private set; }

	public string Text { get; private set; }

	private CfgText(ByteBuf _buf, _TbCommonText _commonData)
	{
		Id = _buf.ReadInt();
		Text = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgText DeserializeCfgText(ByteBuf _buf, _TbCommonText _commonData)
	{
		return new CfgText(_buf, _commonData);
	}
}
