using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("自身健康值自动改变", 0)]
[Category("服务端/交互物/交互物自身Action")]
public class Flow_Action_InteractHealthAutoChangeSelf : Flow_SelfAction_Base
{
	[Header("每秒改变量（正负）")]
	public int ChangeValue;

	public override string name => $"健康值每秒自动改变{ChangeValue}";
}
