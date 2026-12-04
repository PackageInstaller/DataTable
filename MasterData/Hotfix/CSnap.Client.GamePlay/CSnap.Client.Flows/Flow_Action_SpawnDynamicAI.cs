using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("投放动态怪物", 0)]
[Category("服务端/关卡/关卡Action/怪物")]
public class Flow_Action_SpawnDynamicAI : Flow_Action_Base
{
	[Header("图销毁时自动移除")]
	public bool AutoDespawn = true;

	public MonsterSpawnData SpawnData = new MonsterSpawnData
	{
		allSpawnTime = 0.5f,
		effectDelayTime = 1f
	};

	public override string name => "投放动态怪物:" + TargetEventName;
}
