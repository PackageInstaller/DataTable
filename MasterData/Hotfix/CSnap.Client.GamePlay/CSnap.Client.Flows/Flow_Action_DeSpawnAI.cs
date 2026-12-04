using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("移除怪物", 0)]
[Category("服务端/关卡/关卡Action/怪物")]
public class Flow_Action_DeSpawnAI : Flow_Action_Base
{
	public MonsterDeSpawnData SpawnData;

	public override string name => "移除怪物:" + TargetEventName;
}
