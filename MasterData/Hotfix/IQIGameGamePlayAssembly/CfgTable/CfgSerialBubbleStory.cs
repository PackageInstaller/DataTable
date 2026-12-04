using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgSerialBubbleStory
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public IReadOnlyList<int> BubbleSeries { get; private set; }

	public IReadOnlyList<int> EntityMcid { get; private set; }

	public bool AllowBreak { get; private set; }

	public int CD { get; private set; }

	private CfgSerialBubbleStory(ByteBuf _buf, _TbCommonSerialBubbleStory _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		BubbleSeries = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		EntityMcid = _commonData._field1.get_Item(index2);
		AllowBreak = _buf.ReadBool();
		CD = _buf.ReadInt();
	}

	internal static CfgSerialBubbleStory DeserializeCfgSerialBubbleStory(ByteBuf _buf, _TbCommonSerialBubbleStory _commonData)
	{
		return new CfgSerialBubbleStory(_buf, _commonData);
	}
}
