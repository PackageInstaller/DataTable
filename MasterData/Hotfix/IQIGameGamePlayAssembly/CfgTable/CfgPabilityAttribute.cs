using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPabilityAttribute
{
	public int Id { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValve { get; private set; }

	private CfgPabilityAttribute(ByteBuf _buf, _TbCommonPabilityAttribute _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AttType = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AttValve = _commonData._field1.get_Item(index2);
	}

	internal static CfgPabilityAttribute DeserializeCfgPabilityAttribute(ByteBuf _buf, _TbCommonPabilityAttribute _commonData)
	{
		return new CfgPabilityAttribute(_buf, _commonData);
	}
}
