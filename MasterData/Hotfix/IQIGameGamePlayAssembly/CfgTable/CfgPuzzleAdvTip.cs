using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvTip
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public string Desc { get; private set; }

	public string Icon { get; private set; }

	public IReadOnlyList<int> Clue { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	private CfgPuzzleAdvTip(ByteBuf _buf, _TbCommonPuzzleAdvTip _commonData)
	{
		Id = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Clue = _commonData._field1.get_Item(index2);
	}

	internal static CfgPuzzleAdvTip DeserializeCfgPuzzleAdvTip(ByteBuf _buf, _TbCommonPuzzleAdvTip _commonData)
	{
		return new CfgPuzzleAdvTip(_buf, _commonData);
	}
}
