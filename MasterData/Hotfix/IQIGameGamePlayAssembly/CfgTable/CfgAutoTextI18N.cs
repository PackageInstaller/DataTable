using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgAutoTextI18N
{
	public int Id { get; private set; }

	public long guid { get; private set; }

	public string Text { get; private set; }

	private CfgAutoTextI18N(ByteBuf _buf, _TbCommonAutoTextI18N _commonData)
	{
		Id = _buf.ReadInt();
		guid = _buf.ReadLong();
		Text = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgAutoTextI18N DeserializeCfgAutoTextI18N(ByteBuf _buf, _TbCommonAutoTextI18N _commonData)
	{
		return new CfgAutoTextI18N(_buf, _commonData);
	}
}
