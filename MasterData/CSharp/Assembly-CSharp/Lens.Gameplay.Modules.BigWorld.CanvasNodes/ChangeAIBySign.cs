using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据标识更改AI状态")]
[Name("根据标识更改AI状态", 0)]
public class ChangeAIBySign : ActionTask
{
	[Name("识别标识", 0)]
	public BBParameter<string> sign;

	[Name("是否开启", 0)]
	public BBParameter<bool> isActive;

	protected override string info => "根据标识更改AI状态";

	protected override void OnExecute()
	{
		if (blackboard.variables.TryGetValue(sign.name, out var value))
		{
			if (!(EntityManager.GetAliveEntity((int)value.value)?.entity is AliveEntity aliveEntity) || aliveEntity.ai == null)
			{
				MJLog.LogError("Entity不存在 {0}", value.value);
				EndAction(success: true);
				return;
			}
			if (aliveEntity.ai.isRunning != isActive.value)
			{
				if (isActive.value)
				{
					aliveEntity.ai.StartBehaviour();
				}
				else
				{
					aliveEntity.ai.StopBehaviour();
				}
			}
		}
		else
		{
			MJLog.LogError("更改AI状态 Entity不存在识别标记 {0}", sign.name);
		}
		EndAction(success: true);
	}
}
