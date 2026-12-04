using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgAttribute
{
	private string _Icon_fullPath;

	private string _IconWhite_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Icon { get; private set; }

	public string IconWhite { get; private set; }

	public int ValueType { get; private set; }

	public int ShowType { get; private set; }

	public float PowerValue { get; private set; }

	public int Min { get; private set; }

	public int Max { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Type/" + Icon);

	public string IconWhite_fullPath => _IconWhite_fullPath ?? (_IconWhite_fullPath = "Res/05_Images/Sprite/Icon_Type/" + IconWhite);

	private CfgAttribute(ByteBuf _buf, _TbCommonAttribute _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		IconWhite = _commonData._field1.get_Item(index2);
		ValueType = _buf.ReadInt();
		ShowType = _buf.ReadInt();
		PowerValue = _buf.ReadFloat();
		Min = _buf.ReadInt();
		Max = _buf.ReadInt();
	}

	internal static CfgAttribute DeserializeCfgAttribute(ByteBuf _buf, _TbCommonAttribute _commonData)
	{
		return new CfgAttribute(_buf, _commonData);
	}
}
