using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityEquipHero : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		TaskEquipHeroData contentData = GetContentData<TaskEquipHeroData>();
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(contentData.heroId);
		if (heroByConfigId == null)
		{
			MJLog.LogError("[TaskExec][Action][EquipHero] 玩家英雄池中找不到 {0}，强制装备失败！", contentData.heroId, ELogModule.Task);
		}
		else
		{
			FormationManager formationMgr = AzurWorld.formationMgr;
			uint curFormationType = formationMgr.GetCurFormationType();
			uint usingTeamIndex = formationMgr.GetUsingTeamIndex(curFormationType);
			List<FormationPosData> allPosData = formationMgr.GetAllPosData(curFormationType, usingTeamIndex);
			while (allPosData.Count <= contentData.teamIndex)
			{
				allPosData.Add(default);
			}
			FormationPosData value = allPosData.get_Item(contentData.teamIndex);
			value.hero_guid = heroByConfigId.guid;
			allPosData.set_Item(contentData.teamIndex, value);
			formationMgr.ReqQuickFormation(curFormationType, usingTeamIndex, allPosData, null);
		}
		StepOver();
		Complate();
	}
}
