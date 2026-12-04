using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

public class Flow_Action_SpawnAI : Flow_Action_Base
{
	[Header("图销毁时自动移除")]
	public bool AutoDespawn = true;

	public MonsterSpawnData SpawnData;

	public override string name => "生成到事件" + TargetEventName + "里的AI";

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		SpawnData.SetEventName(TargetEventName);
	}

	public override void Invoke()
	{
	}
}
