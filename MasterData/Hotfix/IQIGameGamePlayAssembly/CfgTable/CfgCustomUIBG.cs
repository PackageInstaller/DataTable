using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgCustomUIBG
{
	private string _Icon_fullPath;

	private string _Background_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Icon { get; private set; }

	public string Background { get; private set; }

	public bool IsHide { get; private set; }

	public bool IsUnlock { get; private set; }

	public string GainWay { get; private set; }

	public int UIGoTO { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string Background_fullPath => _Background_fullPath ?? (_Background_fullPath = "Res/03_Prefabs/UI/PhoneBGPrefab/" + Background + ".prefab");

	private CfgCustomUIBG(ByteBuf _buf, _TbCommonCustomUIBG _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Background = _commonData._field1.get_Item(index2);
		IsHide = _buf.ReadBool();
		IsUnlock = _buf.ReadBool();
		GainWay = TableCenter.GetI18NText(_buf.ReadInt());
		UIGoTO = _buf.ReadInt();
	}

	internal static CfgCustomUIBG DeserializeCfgCustomUIBG(ByteBuf _buf, _TbCommonCustomUIBG _commonData)
	{
		return new CfgCustomUIBG(_buf, _commonData);
	}
}
