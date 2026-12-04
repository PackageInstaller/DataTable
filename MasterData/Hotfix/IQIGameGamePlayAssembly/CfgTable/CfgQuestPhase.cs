using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgQuestPhase
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int QuestId { get; private set; }

	public int Phase { get; private set; }

	public string DescFormat { get; private set; }

	public int Progress { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public int SceneId { get; private set; }

	private CfgQuestPhase(ByteBuf _buf, _TbCommonQuestPhase _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		QuestId = _buf.ReadInt();
		Phase = _buf.ReadInt();
		DescFormat = TableCenter.GetI18NText(_buf.ReadInt());
		Progress = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		SceneId = _buf.ReadInt();
	}

	internal static CfgQuestPhase DeserializeCfgQuestPhase(ByteBuf _buf, _TbCommonQuestPhase _commonData)
	{
		return new CfgQuestPhase(_buf, _commonData);
	}
}
