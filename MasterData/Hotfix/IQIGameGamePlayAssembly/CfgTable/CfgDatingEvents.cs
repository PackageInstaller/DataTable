using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgDatingEvents
{
	public int Id { get; private set; }

	public int SoulId { get; private set; }

	public int PlaceID { get; private set; }

	public int ConditionId { get; private set; }

	public int DialogId { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	private CfgDatingEvents(ByteBuf _buf, _TbCommonDatingEvents _commonData)
	{
		Id = _buf.ReadInt();
		SoulId = _buf.ReadInt();
		PlaceID = _buf.ReadInt();
		ConditionId = _buf.ReadInt();
		DialogId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
	}

	internal static CfgDatingEvents DeserializeCfgDatingEvents(ByteBuf _buf, _TbCommonDatingEvents _commonData)
	{
		return new CfgDatingEvents(_buf, _commonData);
	}
}
