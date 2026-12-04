using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMallType
{
	public int Id { get; private set; }

	public MallOriginalType OriginalType { get; private set; }

	public int Type { get; private set; }

	public string TabName { get; private set; }

	public MallShowType ShowType { get; private set; }

	public MallType_TimeLimitType TimeLimitType { get; private set; }

	public string TimeLimitOpen { get; private set; }

	public string TimeLimitEnd { get; private set; }

	public string Icon { get; private set; }

	public int Source { get; private set; }

	public int MallLinkageMallGoods { get; private set; }

	public bool AutoBuyPanel { get; private set; }

	public string BG { get; private set; }

	private CfgMallType(ByteBuf _buf, _TbCommonMallType _commonData)
	{
		Id = _buf.ReadInt();
		OriginalType = (MallOriginalType)_buf.ReadInt();
		Type = _buf.ReadInt();
		TabName = TableCenter.GetI18NText(_buf.ReadInt());
		ShowType = (MallShowType)_buf.ReadInt();
		TimeLimitType = (MallType_TimeLimitType)_buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		TimeLimitOpen = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		TimeLimitEnd = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Icon = _commonData._field2.get_Item(index3);
		Source = _buf.ReadInt();
		MallLinkageMallGoods = _buf.ReadInt();
		AutoBuyPanel = _buf.ReadBool();
		int index4 = _buf.ReadInt() - 1;
		BG = _commonData._field3.get_Item(index4);
	}

	internal static CfgMallType DeserializeCfgMallType(ByteBuf _buf, _TbCommonMallType _commonData)
	{
		return new CfgMallType(_buf, _commonData);
	}
}
