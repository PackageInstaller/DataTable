using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据类型添加Buff元素")]
[Name("根据类型添加Buff元素", 0)]
public class AddBuffByEntityType : ActionTask
{
	[Name("buffId", 0)]
	public BBParameter<int> buffId;

	[Name("entity类型枚举列表(仅支持Player(我) hero pet)", 0)]
	public BBParameter<List<EEntityType>> eEntityTypeData;

	protected override string info => "根据类型添加Buff元素";

	protected override void OnExecute()
	{
		foreach (MonsterGroupBattleInfo nowBattleInfo in BattleManager.battleNormalCenter.GetNowBattleInfoList())
		{
			for (int i = 0; i < nowBattleInfo.enemyGroup.MaxEnemyCount; i++)
			{
				int entityIDByEnemyIndex = nowBattleInfo.enemyGroup.GetEntityIDByEnemyIndex(i);
				if (EntityManager.GetEntity(entityIDByEnemyIndex)?.entity is MonsterEntity monsterEntity && eEntityTypeData.value.Contains(monsterEntity.data.entityType))
				{
					AddElement(EntityManager.GetEntity(entityIDByEnemyIndex), buffId.value);
				}
			}
		}
		if (eEntityTypeData.value.Contains(EEntityType.Hero))
		{
			List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
			for (int j = 0; j < allHeroes.Count; j++)
			{
				EntityHandle entityHandle = allHeroes.get_Item(j);
				if (entityHandle.IsValid())
				{
					AddElement(entityHandle, buffId.value);
				}
			}
		}
		if (eEntityTypeData.value.Contains(EEntityType.Pet))
		{
			List<EntityHandle> allPets = EntityManager.GetAllPets();
			for (int k = 0; k < allPets.Count; k++)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(allPets.get_Item(k).entity.data.entityId);
				if (entityHandle2.IsValid())
				{
					AddElement(entityHandle2, buffId.value);
				}
			}
		}
		if (eEntityTypeData.value.Contains(EEntityType.Player))
		{
			AddElement(EntityManager.MainPlayer, buffId.value);
		}
		BattleService.SendBattleInfoDatas();
		EndAction(success: true);
	}

	public IElement AddElement(EntityHandle handle, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
			source_id = 9L,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		element2.SetExecutor(handle, handle, handle);
		element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
		handle.entity.Execute(element2);
		return element2;
	}
}
