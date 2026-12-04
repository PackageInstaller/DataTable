using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPetRandomAttrPool
{
	public int Id { get; private set; }

	public int AttrValueRangeMin { get; private set; }

	public int AttrValueRangeMax { get; private set; }

	public IReadOnlyList<int> FisrtValueRange { get; private set; }

	public IReadOnlyList<int> SecondValueRange { get; private set; }

	private CfgPetRandomAttrPool(ByteBuf _buf, _TbCommonPetRandomAttrPool _commonData)
	{
		Id = _buf.ReadInt();
		AttrValueRangeMin = _buf.ReadInt();
		AttrValueRangeMax = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		FisrtValueRange = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		SecondValueRange = _commonData._field1.get_Item(index2);
	}

	internal static CfgPetRandomAttrPool DeserializeCfgPetRandomAttrPool(ByteBuf _buf, _TbCommonPetRandomAttrPool _commonData)
	{
		return new CfgPetRandomAttrPool(_buf, _commonData);
	}
}
