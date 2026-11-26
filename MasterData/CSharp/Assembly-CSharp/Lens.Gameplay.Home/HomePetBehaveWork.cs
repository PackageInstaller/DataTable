using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;

namespace Lens.Gameplay.Home;

public class HomePetBehaveWork : HomePetBehaveBase
{
	private int m_SubBehaviourTree;

	private int m_BuildingType;

	private uint m_CurWorkBuild;

	private bool m_InProduction;

	private bool m_CachedStationLock;

	protected override void OnReset()
	{
		m_WorkStatus = WorkInnerStatus.None;
		m_AITreeStoped = false;
	}

	protected override void OnStart()
	{
		_SetStartParam();
	}

	private bool _IsInProduction()
	{
		PetStationedWorkStatusType workStatus = m_Pet.storeData.workStatus;
		if (m_Pet.storeData.GetIsStationLock() || workStatus == PetStationedWorkStatusType.PswstHomeWork)
		{
			return m_Pet.storeData.IsProducting();
		}
		return workStatus == PetStationedWorkStatusType.PswstWildWork;
	}

	private void _CheckInProduction()
	{
		bool flag = _IsInProduction();
		if (flag != m_InProduction)
		{
			m_InProduction = flag;
			petEntity.SetTreeBlackboard("inProduction", m_InProduction);
		}
	}

	private void _CheckStationLock()
	{
		bool isStationLock = m_Pet.storeData.GetIsStationLock();
		if (isStationLock != m_CachedStationLock)
		{
			m_CachedStationLock = isStationLock;
			petEntity.SetTreeBlackboard("isStationLock", isStationLock);
		}
	}

	private void _SetStartParam()
	{
		if (m_Pet.storeData.canteenId != 0 || m_Pet.storeData.workPause || m_AITreeStoped)
		{
			return;
		}
		TDHomeLaborCapacity data = TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetData((int)m_Pet.currLabor);
		if (m_WorkStatus != WorkInnerStatus.Eating)
		{
			if (m_CurWorkBuild != 0 && m_Pet.storeData.workBuild != m_CurWorkBuild)
			{
				m_WorkStatus = WorkInnerStatus.None;
			}
			if (m_SubBehaviourTree != data.subBehaviourTree)
			{
				m_WorkStatus = WorkInnerStatus.None;
			}
		}
		if (m_WorkStatus != WorkInnerStatus.None)
		{
			return;
		}
		m_WorkStatus = WorkInnerStatus.Work;
		m_SubBehaviourTree = data.subBehaviourTree;
		m_CurWorkBuild = m_Pet.storeData.workBuild;
		m_BuildingType = 0;
		petEntity.SetTreeBlackboard("isWorkPause", value: false);
		if (m_Pet.storeData.workBuild != 0)
		{
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_Pet.storeData.workBuild);
			if (buildData != null)
			{
				TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(buildData.GetBuildConfig().groupId);
				if (data2 != null)
				{
					m_BuildingType = data2.type;
				}
			}
		}
		petEntity.SetTreeBlackboard("subBehaviourTree", data.subBehaviourTree);
		petEntity.SetTreeBlackboard("canTransport", value: false);
		petEntity.SetTreeBlackboard("isPlayerRange", value: false);
		m_CachedStationLock = m_Pet.storeData.GetIsStationLock();
		petEntity.SetTreeBlackboard("isStationLock", m_CachedStationLock);
		m_InProduction = _IsInProduction();
		petEntity.SetTreeBlackboard("inProduction", m_InProduction);
		switch (m_BuildingType)
		{
		case 2:
		case 8:
		case 10:
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_05"));
			return;
		case 12:
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_10"));
			return;
		case 24:
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_06"));
			return;
		case 16:
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_07"));
			return;
		}
		if (m_Pet.storeData.workStatus == PetStationedWorkStatusType.PswstRanchWork && m_SubBehaviourTree == 7)
		{
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_08"));
		}
		else if (m_Pet.storeData.workStatus == PetStationedWorkStatusType.PswstRanchWork && m_SubBehaviourTree == 5)
		{
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_09"));
		}
		else
		{
			AzurWorld.HomeMgr.HudModule.RemoveHomePetEat(m_Pet.storeData.guid);
		}
	}

	protected override void OnStop()
	{
		AzurWorld.HomeMgr.HudModule.RemoveHomePetEat(m_Pet.storeData.guid);
	}

	protected override void OnStatusChange()
	{
	}

	protected override void OnUpdate()
	{
		if (Pause || m_Pet.storeData == null || petEntity == null)
		{
			return;
		}
		_CheckBehaveTreeStatus();
		if (m_AITreeStoped)
		{
			return;
		}
		_SetStartParam();
		_CheckStationLock();
		_CheckInProduction();
		switch (m_WorkStatus)
		{
		case WorkInnerStatus.None:
		case WorkInnerStatus.Work:
			if (!_CheckEat() && !_CheckWorkWait() && !m_Pet.IsWork())
			{
				Stop();
			}
			break;
		case WorkInnerStatus.Eating:
			_CheckEatComplete();
			break;
		case WorkInnerStatus.WorkWaiting:
			if (!_CheckWorkWaitComplete() && !_CheckEat() && !m_Pet.IsWork())
			{
				Stop();
			}
			break;
		}
		uint value = AzurWorld.petMgr.GetPetItem(m_Pet.storeData.guid)?.satietyVal ?? 0;
		petEntity?.SetTreeBlackboard("satiety", (int)value);
	}

	private bool _CheckWorkWaitComplete()
	{
		if (m_Pet.storeData.IsProducting())
		{
			m_WorkStatus = WorkInnerStatus.None;
			return true;
		}
		return false;
	}

	private bool _CheckWorkWait()
	{
		if (m_SubBehaviourTree == 4 && !m_Pet.storeData.IsProducting())
		{
			m_WorkStatus = WorkInnerStatus.WorkWaiting;
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "", TDWordsTable.GetValue("ui_home_pet_state_04"));
			_CheckInProduction();
			return true;
		}
		return false;
	}
}
