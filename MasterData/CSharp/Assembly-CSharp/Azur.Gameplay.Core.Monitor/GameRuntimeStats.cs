using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using YooAsset;

namespace Azur.Gameplay.Core.Monitor;

public static class GameRuntimeStats
{
	public static int itemObjInAOI = WorldAOIMgr.GetCurCreateCount(EAOILogicType.GameObject);

	public static long luaKB => LuaManager.GetLuaEnv().Memory;

	public static int abCount => YooAssets.GetPackage(AzurAssets.DefaultPackageName)?.GetPackageDetails().BundleTotalCount ?? 0;

	public static int assetCount => YooAssets.GetPackage(AzurAssets.DefaultPackageName)?.GetPackageDetails().AssetTotalCount ?? 0;

	public static int prefabCount => PrefabManager.Instance.DebugAllInstantiatedObjectsCount();

	public static int entityCount => EntityManager.GetAllEntities().Count;

	public static int aliveEntityCount
	{
		get
		{
			int count = 0;
			EntityManager.Walk_Unsafe((AliveEntity e) =>
			{
				int num = count + 1;
				count = num;
				return false;
			});
			return count;
		}
	}

	public static int itemCount { get; set; }

	public static int itemInAOI => WorldAOIMgr.GetCurCreateCount(EAOILogicType.Item);

	public static int npcCount { get; set; }

	public static int npcKiboCount { get; set; }

	public static int npcVATCount { get; set; }

	public static int monsterCount { get; set; }

	public static int npcInAOI => WorldAOIMgr.GetCurCreateCount(EAOILogicType.Npc);

	public static int monsterInAOI => WorldAOIMgr.GetCurCreateCount(EAOILogicType.Enemy);

	public static int npcOrMonsterInAOI => npcInAOI + WorldAOIMgr.GetCurCreateCount(EAOILogicType.Enemy);

	public static int modelUsedCount => ModelManager.GetUsingCount();

	public static int modelCachedCount => ModelManager.GetFreeCount();

	public static int effectUsedCount => EffectManager.GetUsingCount();

	public static int effectCachedCount => EffectManager.GetFreeCount();

	public static int skillUsedCount => SkillConfigManager.GetUsingSkillCount();

	public static int skillCachedCount => SkillConfigManager.GetFreeSkillCount();

	public static int ClassManagerPoolCount => ClassManager.GetClassManagerPoolCount();

	public static ClassPoolsInfo ClassManagerPoolsInfo => ClassManager.GetPoolsInfo();

	public static int uiStackCount => UIManager.GetAllPagesCount(EUIGroup.Stack);

	public static int uiFreeCount => UIManager.GetAllPagesCount(EUIGroup.Freedom);

	public static int CanvasFsDataCacheCount => JSONSerializer.fsDataCacheCount;

	public static int WorldEntityMoveSystemCount { get; set; }

	public static int WorldEntityAISystemCount { get; set; }

	public static int WorldEntityAnimatorCount { get; set; }

	public static int WorldEntityFSMCount { get; set; }
}
