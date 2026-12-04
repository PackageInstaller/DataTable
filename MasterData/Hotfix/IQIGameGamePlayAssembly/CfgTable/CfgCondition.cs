using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgCondition
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public string PassDesc { get; private set; }

	public string FailDesc { get; private set; }

	public int GameArea { get; private set; }

	public int Type { get; private set; }

	public int SubType { get; private set; }

	public string DynamicKey { get; private set; }

	public IReadOnlyList<int> CurValueParams { get; private set; }

	public ComparisonType Comparison { get; private set; }

	public int SpecifiedValue { get; private set; }

	public IReadOnlyList<int> Condition { get; private set; }

	public IReadOnlyList<LogicalOPType> LogicalOP { get; private set; }

	private CfgCondition(ByteBuf _buf, _TbCommonCondition _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		PassDesc = TableCenter.GetI18NText(_buf.ReadInt());
		FailDesc = TableCenter.GetI18NText(_buf.ReadInt());
		GameArea = _buf.ReadInt();
		Type = _buf.ReadInt();
		SubType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		DynamicKey = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		CurValueParams = _commonData._field1.get_Item(index2);
		Comparison = (ComparisonType)_buf.ReadInt();
		SpecifiedValue = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		Condition = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		LogicalOP = _commonData._field3.get_Item(index4);
	}

	internal static CfgCondition DeserializeCfgCondition(ByteBuf _buf, _TbCommonCondition _commonData)
	{
		return new CfgCondition(_buf, _commonData);
	}
}
