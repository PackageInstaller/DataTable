using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvTalk
{
	private string _BG_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string BG { get; private set; }

	public IReadOnlyList<float> BGPositon { get; private set; }

	public int StoryNpc { get; private set; }

	public int StoryNpcType { get; private set; }

	public int StoryNpcAction { get; private set; }

	public int Type { get; private set; }

	public int NextDescID { get; private set; }

	public int ShowClue { get; private set; }

	public IReadOnlyList<int> GetClue { get; private set; }

	public IReadOnlyList<int> DelClue { get; private set; }

	public int Story { get; private set; }

	public int CloseTip { get; private set; }

	public IReadOnlyList<bool> IsShow { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> OptionPreClue { get; private set; }

	public IReadOnlyList<string> OptionText { get; private set; }

	public IReadOnlyList<int> OptionNextTalk { get; private set; }

	public string BG_fullPath => _BG_fullPath ?? (_BG_fullPath = "Res/05_Images/Texture/" + BG + ".png");

	private CfgPuzzleAdvTalk(ByteBuf _buf, _TbCommonPuzzleAdvTalk _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		BG = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BGPositon = _commonData._field1.get_Item(index2);
		StoryNpc = _buf.ReadInt();
		StoryNpcType = _buf.ReadInt();
		StoryNpcAction = _buf.ReadInt();
		Type = _buf.ReadInt();
		NextDescID = _buf.ReadInt();
		ShowClue = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		GetClue = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		DelClue = _commonData._field3.get_Item(index4);
		Story = _buf.ReadInt();
		CloseTip = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		IsShow = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		OptionPreClue = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		OptionText = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		OptionNextTalk = _commonData._field7.get_Item(index8);
	}

	internal static CfgPuzzleAdvTalk DeserializeCfgPuzzleAdvTalk(ByteBuf _buf, _TbCommonPuzzleAdvTalk _commonData)
	{
		return new CfgPuzzleAdvTalk(_buf, _commonData);
	}
}
