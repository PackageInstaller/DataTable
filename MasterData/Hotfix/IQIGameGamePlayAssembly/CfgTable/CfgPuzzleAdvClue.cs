using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvClue
{
	private string _icon_fullPath;

	private string _IconBig_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string icon { get; private set; }

	public string IconBig { get; private set; }

	public int PluzzleAdvEvent { get; private set; }

	public int Item { get; private set; }

	public string icon_fullPath => _icon_fullPath ?? (_icon_fullPath = "Res/05_Images/Sprite/" + icon);

	public string IconBig_fullPath => _IconBig_fullPath ?? (_IconBig_fullPath = "Res/05_Images/Sprite/" + IconBig);

	private CfgPuzzleAdvClue(ByteBuf _buf, _TbCommonPuzzleAdvClue _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		IconBig = _commonData._field1.get_Item(index2);
		PluzzleAdvEvent = _buf.ReadInt();
		Item = _buf.ReadInt();
	}

	internal static CfgPuzzleAdvClue DeserializeCfgPuzzleAdvClue(ByteBuf _buf, _TbCommonPuzzleAdvClue _commonData)
	{
		return new CfgPuzzleAdvClue(_buf, _commonData);
	}
}
