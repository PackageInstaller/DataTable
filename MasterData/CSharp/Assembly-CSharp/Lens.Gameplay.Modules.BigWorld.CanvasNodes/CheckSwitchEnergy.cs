using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Player")]
[Name("检查切人能量", 0)]
[Description("检查切人能量是否满足条件")]
public class CheckSwitchEnergy : ConditionTask
{
	[Name("判断类型", 0)]
	public CompareMethod compareMethod;

	[Name("判断值", 0)]
	public int value;

	protected override string info => $"切人能量 {compareMethod.ToName()} {value}";

	protected override bool OnCheck()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer?.entity == null)
		{
			return false;
		}
		return OperationTools.Compare(mainPlayer.GetEntity<PlayerEntity>().data.switchEnergyPoint, value, compareMethod);
	}
}
