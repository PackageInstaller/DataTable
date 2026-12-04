using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSMS
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public int NpcId { get; private set; }

	public string Name { get; private set; }

	public int ConditionId { get; private set; }

	public int TriggerType { get; private set; }

	public IReadOnlyList<int> DynamicKey { get; private set; }

	public int Reward { get; private set; }

	public int QuestID { get; private set; }

	public IReadOnlyList<int> ClaimReward { get; private set; }

	private CfgSMS(ByteBuf _buf, _TbCommonSMS _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		NpcId = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		ConditionId = _buf.ReadInt();
		TriggerType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		DynamicKey = _commonData._field0.get_Item(index);
		Reward = _buf.ReadInt();
		QuestID = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		ClaimReward = _commonData._field1.get_Item(index2);
	}

	internal static CfgSMS DeserializeCfgSMS(ByteBuf _buf, _TbCommonSMS _commonData)
	{
		return new CfgSMS(_buf, _commonData);
	}
}
