using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查自身交互状态", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
[Color("00CD00")]
public class Flow_Condition_CheckInteractHandleStateSelf : Flow_Condition_Base
{
	[Header("交互状态ID")]
	public int HandleStateId = -1;

	public override string name => $"检查进入交互状态 {HandleStateId}";
}
