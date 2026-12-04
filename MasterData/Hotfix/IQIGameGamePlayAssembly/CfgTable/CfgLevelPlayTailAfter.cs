using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelPlayTailAfter
{
	private string _PredefinedPath_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string PlayName { get; private set; }

	public string PredefinedPath { get; private set; }

	public bool ShowPopup { get; private set; }

	public string AbandonQuestTitle { get; private set; }

	public string AbandonQuestMessage { get; private set; }

	public string AbandonTaskName { get; private set; }

	public string StartTaskTitle { get; private set; }

	public string StartTaskName { get; private set; }

	public string EventEndMessage { get; private set; }

	public string PredefinedPath_fullPath => _PredefinedPath_fullPath ?? (_PredefinedPath_fullPath = "Res/03_Prefabs/MiniGame/Level/NpcTailing/" + PredefinedPath + ".prefab");

	private CfgLevelPlayTailAfter(ByteBuf _buf, _TbCommonLevelPlayTailAfter _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		PlayName = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		PredefinedPath = _commonData._field1.get_Item(index2);
		ShowPopup = _buf.ReadBool();
		int index3 = _buf.ReadInt() - 1;
		AbandonQuestTitle = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		AbandonQuestMessage = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		AbandonTaskName = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		StartTaskTitle = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		StartTaskName = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		EventEndMessage = _commonData._field7.get_Item(index8);
	}

	internal static CfgLevelPlayTailAfter DeserializeCfgLevelPlayTailAfter(ByteBuf _buf, _TbCommonLevelPlayTailAfter _commonData)
	{
		return new CfgLevelPlayTailAfter(_buf, _commonData);
	}
}
