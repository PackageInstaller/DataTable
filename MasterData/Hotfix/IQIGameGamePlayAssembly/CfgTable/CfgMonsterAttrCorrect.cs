using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgMonsterAttrCorrect
{
	public int Id { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValue { get; private set; }

	public IReadOnlyList<int> NonFixAttType { get; private set; }

	public IReadOnlyList<int> NonFixAttValue { get; private set; }

	private CfgMonsterAttrCorrect(ByteBuf _buf, _TbCommonMonsterAttrCorrect _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AttType = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AttValue = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		NonFixAttType = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		NonFixAttValue = _commonData._field3.get_Item(index4);
	}

	internal static CfgMonsterAttrCorrect DeserializeCfgMonsterAttrCorrect(ByteBuf _buf, _TbCommonMonsterAttrCorrect _commonData)
	{
		return new CfgMonsterAttrCorrect(_buf, _commonData);
	}
}
