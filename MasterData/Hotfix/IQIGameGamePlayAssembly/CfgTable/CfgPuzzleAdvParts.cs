using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvParts
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> Param { get; private set; }

	public string Prefab { get; private set; }

	public IReadOnlyList<string> Desc { get; private set; }

	public string FeedbackText { get; private set; }

	public IReadOnlyList<int> HiddenClues { get; private set; }

	public IReadOnlyList<int> PreParts { get; private set; }

	public IReadOnlyList<int> PreClue { get; private set; }

	public int NextRoom { get; private set; }

	public IReadOnlyList<int> GetClue { get; private set; }

	public int DelClue { get; private set; }

	public int Story { get; private set; }

	public int NextParts { get; private set; }

	public bool CloseTip { get; private set; }

	private CfgPuzzleAdvParts(ByteBuf _buf, _TbCommonPuzzleAdvParts _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Param = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Prefab = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Desc = _commonData._field2.get_Item(index3);
		FeedbackText = TableCenter.GetI18NText(_buf.ReadInt());
		int index4 = _buf.ReadInt() - 1;
		HiddenClues = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		PreParts = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		PreClue = _commonData._field5.get_Item(index6);
		NextRoom = _buf.ReadInt();
		int index7 = _buf.ReadInt() - 1;
		GetClue = _commonData._field6.get_Item(index7);
		DelClue = _buf.ReadInt();
		Story = _buf.ReadInt();
		NextParts = _buf.ReadInt();
		CloseTip = _buf.ReadBool();
	}

	internal static CfgPuzzleAdvParts DeserializeCfgPuzzleAdvParts(ByteBuf _buf, _TbCommonPuzzleAdvParts _commonData)
	{
		return new CfgPuzzleAdvParts(_buf, _commonData);
	}
}
