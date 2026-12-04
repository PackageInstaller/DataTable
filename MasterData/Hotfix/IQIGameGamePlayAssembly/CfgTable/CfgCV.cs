using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgCV
{
	public int Id { get; private set; }

	public int AudioID { get; private set; }

	public string Text { get; private set; }

	public int TextTime { get; private set; }

	private CfgCV(ByteBuf _buf, _TbCommonCV _commonData)
	{
		Id = _buf.ReadInt();
		AudioID = _buf.ReadInt();
		Text = TableCenter.GetI18NText(_buf.ReadInt());
		TextTime = _buf.ReadInt();
	}

	internal static CfgCV DeserializeCfgCV(ByteBuf _buf, _TbCommonCV _commonData)
	{
		return new CfgCV(_buf, _commonData);
	}
}
