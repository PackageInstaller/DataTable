using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("debug编队添加初始测试buff")]
[Name("debug编队添加初始测试buff", 0)]
public class CreateDebugTeam : ActionTask
{
	protected override string info => "debug编队添加初始测试buff";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		if (!(AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter).isCustom)
		{
			EndAction();
			return;
		}
		List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
		for (int i = 0; i < allHeroes.Count; i++)
		{
			int configId = allHeroes.get_Item(i).entity.data.configId;
			TeamHeroData heroSimulateDataByConfigId = BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(configId);
			if (heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.templateId > 0)
			{
				List<int> baseElementList = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(heroSimulateDataByConfigId.templateId).GetBaseElementList();
				for (int j = 0; j < baseElementList.Count; j++)
				{
					AddBuff(allHeroes.get_Item(i), baseElementList.get_Item(j));
				}
			}
			if (allHeroes.get_Item(i).GetEntity<HeroEntity>().data.petEntity != null && heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.teamPetData.templateId > 0)
			{
				List<int> baseElementList2 = TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(heroSimulateDataByConfigId.teamPetData.templateId).GetBaseElementList();
				for (int k = 0; k < baseElementList2.Count; k++)
				{
					AddBuff(allHeroes.get_Item(i).GetEntity<HeroEntity>().data.petEntity, baseElementList2.get_Item(k));
				}
			}
		}
		EndAction();
	}

	private void AddBuff(EntityHandle entity, int elementId)
	{
		if (elementId > 0)
		{
			ConfigObject element = SkillConfigManager.GetElement(elementId);
			if (!(element == null))
			{
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeGM
				};
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(entity, entity, entity);
				element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
				entity.entity.Execute(element2);
			}
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
