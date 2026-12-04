using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgStoryDialog
{
	public int Id { get; private set; }

	public int QuestType { get; private set; }

	private string Remark { get; set; }

	public StoryDialogSysType SysType { get; private set; }

	public string Res { get; private set; }

	public string NpcSelectionName { get; private set; }

	public float StartDelay { get; private set; }

	public int GameArea { get; private set; }

	public IReadOnlyList<int> LevelServices { get; private set; }

	public string Name { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> NonLevelExecution { get; private set; }

	public bool NeedRecoverNotInLevel { get; private set; }

	private CfgStoryDialog(ByteBuf _buf, _TbCommonStoryDialog _commonData)
	{
		Id = _buf.ReadInt();
		QuestType = _buf.ReadInt();
		Remark = _buf.ReadString();
		SysType = (StoryDialogSysType)_buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Res = _commonData._field0.get_Item(index);
		NpcSelectionName = TableCenter.GetI18NText(_buf.ReadInt());
		StartDelay = _buf.ReadFloat();
		GameArea = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		LevelServices = _commonData._field1.get_Item(index2);
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		NonLevelExecution = _commonData._field2.get_Item(index3);
		NeedRecoverNotInLevel = _buf.ReadBool();
	}

	internal static CfgStoryDialog DeserializeCfgStoryDialog(ByteBuf _buf, _TbCommonStoryDialog _commonData)
	{
		return new CfgStoryDialog(_buf, _commonData);
	}
}
