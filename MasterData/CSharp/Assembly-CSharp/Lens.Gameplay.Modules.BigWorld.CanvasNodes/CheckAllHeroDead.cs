using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查人物是否全部死亡", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckAllHeroDead : ConditionTask
{
	private bool isHeroAllDead;

	protected override string info => "检查人物是否全部死亡";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		isHeroAllDead = false;
		DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
	}

	private void OnHeroAllDead(BaseDriveArgs args)
	{
		isHeroAllDead = true;
	}

	protected override void OnDisable()
	{
		DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		if (!isHeroAllDead)
		{
			return false;
		}
		return true;
	}
}
