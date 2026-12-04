using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvTargetTips
{
	public int Id { get; private set; }

	public int Order { get; private set; }

	public string Desc { get; private set; }

	public IReadOnlyList<int> DisplayParts { get; private set; }

	public IReadOnlyList<int> DisplayClue { get; private set; }

	public IReadOnlyList<int> CompletParts { get; private set; }

	public IReadOnlyList<int> CompletClue { get; private set; }

	private CfgPuzzleAdvTargetTips(ByteBuf _buf, _TbCommonPuzzleAdvTargetTips _commonData)
	{
		Id = _buf.ReadInt();
		Order = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		DisplayParts = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		DisplayClue = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		CompletParts = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		CompletClue = _commonData._field3.get_Item(index4);
	}

	internal static CfgPuzzleAdvTargetTips DeserializeCfgPuzzleAdvTargetTips(ByteBuf _buf, _TbCommonPuzzleAdvTargetTips _commonData)
	{
		return new CfgPuzzleAdvTargetTips(_buf, _commonData);
	}
}
