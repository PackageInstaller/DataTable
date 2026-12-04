using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgMonsterPowerType
{
	public int Id { get; private set; }

	public int WeakNum { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValue { get; private set; }

	private CfgMonsterPowerType(ByteBuf _buf, _TbCommonMonsterPowerType _commonData)
	{
		Id = _buf.ReadInt();
		WeakNum = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AttType = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AttValue = _commonData._field1.get_Item(index2);
	}

	internal static CfgMonsterPowerType DeserializeCfgMonsterPowerType(ByteBuf _buf, _TbCommonMonsterPowerType _commonData)
	{
		return new CfgMonsterPowerType(_buf, _commonData);
	}
}
