using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(30)]
public class MountSearchBehavior : SkillBehaviorBase
{
	private ESearchTargetType searchTargetType = ESearchTargetType.All;

	public ESearchTargetInfoType searchTargetInfoType;

	private int searchCount;

	private ESearchType searchType;

	private int searchRange;

	private int searchLastTime;

	private EntityHandle m_entityHandle;

	public override string behaviorName { get; set; } = "MountSearchBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		ConfigMountSearchBehaviorData value = data.ReadAs<ConfigMountSearchBehaviorData>();
		if (value == null)
		{
			MJLog.LogError("MountSearchBehavior Initialize error, data is not MountSearchBehaviorData");
			return;
		}
		m_entityHandle = entity;
		searchTargetType = value.searchTargetType;
		searchCount = value.searchCount;
		searchType = value.searchType;
		searchRange = value.searchRange;
		searchLastTime = value.searchLastTime;
		searchTargetInfoType = value.searchTargetInfoType;
	}

	public override void Start()
	{
		base.Start();
		if (m_entityHandle.entity.data.entityType == EEntityType.Mount)
		{
			TDGame data = TDGameTable.GetData("SKILL_SEARCHSKILL_MAX_RANGE");
			if (data == null || TDGameExtend.intVal(data) < searchRange)
			{
				MJLog.LogError("MountSearchBehavior Start error, searchRange is greater than maxRange");
				return;
			}
			float durationSeconds = ((searchLastTime > 0) ? ((float)searchLastTime / 1000f) : 0f);
			StoreManager.GetStore<MapStore>().StartBattleExploreMarkTrace((int)searchTargetType, searchRange, durationSeconds, searchCount);
		}
	}
}
