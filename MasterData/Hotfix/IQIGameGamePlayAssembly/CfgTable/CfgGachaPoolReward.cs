using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGachaPoolReward
{
	public int Id { get; private set; }

	public int Rare { get; private set; }

	public int TimesNeeds { get; private set; }

	public int Weight { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public bool Mark { get; private set; }

	public IReadOnlyList<int> RefreshReward { get; private set; }

	private CfgGachaPoolReward(ByteBuf _buf, _TbCommonGachaPoolReward _commonData)
	{
		Id = _buf.ReadInt();
		Rare = _buf.ReadInt();
		TimesNeeds = _buf.ReadInt();
		Weight = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		Mark = _buf.ReadBool();
		int index2 = _buf.ReadInt() - 1;
		RefreshReward = _commonData._field1.get_Item(index2);
	}

	internal static CfgGachaPoolReward DeserializeCfgGachaPoolReward(ByteBuf _buf, _TbCommonGachaPoolReward _commonData)
	{
		return new CfgGachaPoolReward(_buf, _commonData);
	}
}
