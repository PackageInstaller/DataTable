using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdv
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public IReadOnlyList<int> Room { get; private set; }

	public int BeginRoom { get; private set; }

	public IReadOnlyList<int> BringInClues { get; private set; }

	public IReadOnlyList<int> DefaultClue { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public int ShowClue { get; private set; }

	public int BeginStory { get; private set; }

	public int EndStory { get; private set; }

	public IReadOnlyList<int> Tips { get; private set; }

	public IReadOnlyList<int> TargetTips { get; private set; }

	public IReadOnlyList<int> AutoTrigger { get; private set; }

	private CfgPuzzleAdv(ByteBuf _buf, _TbCommonPuzzleAdv _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Room = _commonData._field0.get_Item(index);
		BeginRoom = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		BringInClues = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		DefaultClue = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Reward = _commonData._field3.get_Item(index4);
		ShowClue = _buf.ReadInt();
		BeginStory = _buf.ReadInt();
		EndStory = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		Tips = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		TargetTips = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		AutoTrigger = _commonData._field6.get_Item(index7);
	}

	internal static CfgPuzzleAdv DeserializeCfgPuzzleAdv(ByteBuf _buf, _TbCommonPuzzleAdv _commonData)
	{
		return new CfgPuzzleAdv(_buf, _commonData);
	}
}
