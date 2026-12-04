using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLotteryPool
{
	public int Id { get; private set; }

	public int SPPack { get; private set; }

	public float SPPackPercentage { get; private set; }

	public IReadOnlyList<int> OtherPacks { get; private set; }

	public IReadOnlyList<int> OtherPackWeights { get; private set; }

	public int InsureTimes { get; private set; }

	private CfgLotteryPool(ByteBuf _buf, _TbCommonLotteryPool _commonData)
	{
		Id = _buf.ReadInt();
		SPPack = _buf.ReadInt();
		SPPackPercentage = _buf.ReadFloat();
		int index = _buf.ReadInt() - 1;
		OtherPacks = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		OtherPackWeights = _commonData._field1.get_Item(index2);
		InsureTimes = _buf.ReadInt();
	}

	internal static CfgLotteryPool DeserializeCfgLotteryPool(ByteBuf _buf, _TbCommonLotteryPool _commonData)
	{
		return new CfgLotteryPool(_buf, _commonData);
	}
}
