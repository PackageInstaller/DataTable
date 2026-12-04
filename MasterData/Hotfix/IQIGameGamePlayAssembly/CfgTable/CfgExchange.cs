using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgExchange
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public int GetItem { get; private set; }

	public bool Bulk { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> CostItems { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> GetItems { get; private set; }

	public int Limit { get; private set; }

	public IReadOnlyList<int> CritWeights { get; private set; }

	public IReadOnlyList<float> CritMultiples { get; private set; }

	public int Coefficient { get; private set; }

	public int ResetType { get; private set; }

	private CfgExchange(ByteBuf _buf, _TbCommonExchange _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		GetItem = _buf.ReadInt();
		Bulk = _buf.ReadBool();
		int index = _buf.ReadInt() - 1;
		CostItems = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GetItems = _commonData._field1.get_Item(index2);
		Limit = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		CritWeights = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		CritMultiples = _commonData._field3.get_Item(index4);
		Coefficient = _buf.ReadInt();
		ResetType = _buf.ReadInt();
	}

	internal static CfgExchange DeserializeCfgExchange(ByteBuf _buf, _TbCommonExchange _commonData)
	{
		return new CfgExchange(_buf, _commonData);
	}
}
