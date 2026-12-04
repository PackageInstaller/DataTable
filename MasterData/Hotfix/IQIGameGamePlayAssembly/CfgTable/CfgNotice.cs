using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgNotice
{
	public int Id { get; private set; }

	public NoticeType Type { get; private set; }

	public string Title { get; private set; }

	public string Describe { get; private set; }

	public string Subtext { get; private set; }

	public bool IsChangeColor { get; private set; }

	public bool IsShowHavingNum { get; private set; }

	public int AutoChoose { get; private set; }

	public int AutoChooseTime { get; private set; }

	public bool CanBeIgnored { get; private set; }

	public string ButtonText1 { get; private set; }

	public string ButtonText2 { get; private set; }

	public bool IsShowClose { get; private set; }

	private CfgNotice(ByteBuf _buf, _TbCommonNotice _commonData)
	{
		Id = _buf.ReadInt();
		Type = (NoticeType)_buf.ReadInt();
		Title = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		Subtext = TableCenter.GetI18NText(_buf.ReadInt());
		IsChangeColor = _buf.ReadBool();
		IsShowHavingNum = _buf.ReadBool();
		AutoChoose = _buf.ReadInt();
		AutoChooseTime = _buf.ReadInt();
		CanBeIgnored = _buf.ReadBool();
		ButtonText1 = TableCenter.GetI18NText(_buf.ReadInt());
		ButtonText2 = TableCenter.GetI18NText(_buf.ReadInt());
		IsShowClose = _buf.ReadBool();
	}

	internal static CfgNotice DeserializeCfgNotice(ByteBuf _buf, _TbCommonNotice _commonData)
	{
		return new CfgNotice(_buf, _commonData);
	}
}
