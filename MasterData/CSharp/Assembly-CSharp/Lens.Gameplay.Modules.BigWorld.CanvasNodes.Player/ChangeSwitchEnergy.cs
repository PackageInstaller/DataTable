using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes.Player;

[Category("Player")]
[Description("")]
[Name("改变切人能量", 0)]
[Icon("Skill", false, "")]
public class ChangeSwitchEnergy : ActionTask
{
	[Name("能量改变量", 0)]
	public int energyChange;

	protected override string info
	{
		get
		{
			if (energyChange < 0)
			{
				return $"减少切人能量 {energyChange}";
			}
			return $"增加切人能量 {energyChange}";
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.ModifySwitchEnergyPoint(energyChange);
		EndAction(success: true);
	}
}
