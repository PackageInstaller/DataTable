using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("交互物摧毁自身", 0)]
[Category("服务端/交互物/交互物自身Action")]
public class Flow_Action_DespawnInteractSelf : Flow_SelfAction_Base
{
	public override string name => "摧毁自身";
}
