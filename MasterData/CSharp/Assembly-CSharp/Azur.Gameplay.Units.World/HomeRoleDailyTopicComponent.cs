using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Units.World;

public class HomeRoleDailyTopicComponent : AzurUnitComponent
{
	private WorldUnit m_worldUnit;

	private EntityHandle m_worldEntity;

	private int m_roleId = -1;

	private Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo> m_storyId2HomeDormRoleDailyTopicConfigInfo = new Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo>();

	private HomeRoleDailyTopicData m_homeRoleDailyTopicData;

	public bool IsHomeDormDailyTopicAchievementCompleteCache;

	public int RoleId => m_roleId;

	public int GetDailyTopicStoryId()
	{
		return m_homeRoleDailyTopicData.GetDailyTopicStoryId(m_roleId);
	}

	private TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo GetDailyTopicConfigInfo()
	{
		int dailyTopicStoryId = GetDailyTopicStoryId();
		if (!m_storyId2HomeDormRoleDailyTopicConfigInfo.ContainsKey(dailyTopicStoryId))
		{
			return new TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo
			{
				StoryId = -1,
				FavorabilityReward = 0
			};
		}
		return m_storyId2HomeDormRoleDailyTopicConfigInfo.get_Item(dailyTopicStoryId);
	}

	protected override void OnCreate()
	{
		m_worldUnit = m_Target as WorldUnit;
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	public void Populate(int roleId)
	{
		m_roleId = roleId;
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(m_roleId);
		if (data.heroId == 0)
		{
			MJLog.LogError("home_dorm_scene 没有角色{0}的配置", m_roleId);
			return;
		}
		m_storyId2HomeDormRoleDailyTopicConfigInfo = data.StoryId2HomeDormRoleDailyTopicConfigInfo;
		m_homeRoleDailyTopicData = StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData;
	}

	private void OnWorldUnitEntityChange(EWorldObjectEvent id, VarList varList)
	{
		if (id == EWorldObjectEvent.WorldUnitGameObjectChange && varList.GetUlong(0) == m_worldUnit.id)
		{
			m_worldEntity = m_worldUnit.GetInstance<WorldEntity>()?.BindHandle;
			if (m_worldEntity != null && m_worldEntity.entity.GetSystem<HudSystem>() == null)
			{
				m_worldEntity.entity.AddSystem(ClassManager.Get<HudSystem>());
			}
		}
	}

	public bool GetCanTriggerHomeRoleDailyTopicAction()
	{
		if (GetDailyTopicStoryId() == -1)
		{
			return false;
		}
		if (GetDailyTopicConfigInfo().StoryId == -1)
		{
			return false;
		}
		return AzurWorld.HomeDormMgr.IsInDorm;
	}
}
