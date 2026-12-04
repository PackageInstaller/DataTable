using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMonthCard
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string Desc1 { get; private set; }

	public int Type { get; private set; }

	public int Time { get; private set; }

	public int Limit { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public IReadOnlyList<int> DailyReward { get; private set; }

	public int DailyGetPaypoint { get; private set; }

	private CfgMonthCard(ByteBuf _buf, _TbCommonMonthCard _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		Desc1 = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		Time = _buf.ReadInt();
		Limit = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		DailyReward = _commonData._field1.get_Item(index2);
		DailyGetPaypoint = _buf.ReadInt();
	}

	internal static CfgMonthCard DeserializeCfgMonthCard(ByteBuf _buf, _TbCommonMonthCard _commonData)
	{
		return new CfgMonthCard(_buf, _commonData);
	}
}
