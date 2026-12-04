using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("插入任务", 0)]
[Category("服务端/关卡/关卡Action/任务")]
public class Flow_Action_InsertNewMission : Flow_Action_Base
{
	[Header("要插入的任务ID")]
	public long LevelMissionId;

	public override string name => $"插入任务{LevelMissionId}";
}
