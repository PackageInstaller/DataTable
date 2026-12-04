using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("启动并监听场景内兵线", 0)]
[Category("服务端/关卡/关卡Action/怪物")]
public class Flow_Action_SpawnLineAI : Flow_Action_Base
{
	public override string name => "启动配置兵线并监听 event:" + TargetEventName;
}
