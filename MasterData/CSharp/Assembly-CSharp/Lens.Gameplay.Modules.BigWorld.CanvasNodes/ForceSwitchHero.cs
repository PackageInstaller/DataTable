using System;
using System.ComponentModel;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Lens.Gameplay.Modules.BigWorld.CanvasCore.Design.Category("Battle/MonstertBattle/Action")]
[Lens.Gameplay.Modules.BigWorld.CanvasCore.Design.Description("强制切换英雄")]
[Name("强制切换英雄", 0)]
public class ForceSwitchHero : ActionTask
{
	[Flags]
	public enum EForceSwitchMainHeroCheck
	{
		[System.ComponentModel.Description("大招CutIn")]
		UltimateSkillCutIn = 2
	}

	[Name("切人编号", 0)]
	public int HeroIndex;

	[Name("等待Check组结束", 0)]
	public EForceSwitchMainHeroCheck forceSwitchMainHeroCheck = EForceSwitchMainHeroCheck.UltimateSkillCutIn;

	protected override void OnExecute()
	{
		base.OnExecute();
	}

	protected override void OnUpdate()
	{
		if (EntityManager.ControllingHeroEntity != null && ((forceSwitchMainHeroCheck & EForceSwitchMainHeroCheck.UltimateSkillCutIn) <= (EForceSwitchMainHeroCheck)0 || !CameraManager.IsCurrentCamera(ECameraType.UltimateSkill)) && AzurWorld.playerMgr.myPlayerData.GetHeroEntity() != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(HeroIndex, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Battle);
			EndAction();
		}
	}
}
