using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

public class Flow_Action_Base : CallableActionNode_Custom
{
	[Header("EventName")]
	public string TargetEventName;

	[Header("是否打印输出(只在编辑器模式下)")]
	public bool PrintLog;
}
