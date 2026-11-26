using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;

namespace Lens.Gameplay.Home;

public class HomeModule_ShowPet : BaseHomeModule
{
	private Dictionary<uint, Dictionary<ulong, HomeShowPet>> m_ShowPets;

	private readonly Dictionary<uint, ulong> m_LoadedShowPetGuid = new Dictionary<uint, ulong>();

	protected override string MODULE_NAME => "ShowPet";

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomeScene()
	{
	}

	protected override void OnEnterHomeScene()
	{
		OnReconcileAllShowPet();
	}

	protected override void OnExitHomeScene()
	{
		OnClearAllShowPet();
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnRegisterSceneEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BaseHomeBuildCreated, OnBaseHomeBuildCreated);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BeforeBaseHomeBuildRemoved, OnBeforeBaseHomeBuildRemoved);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnHomeBuildRefreshComplete);
	}

	protected override void OnUnregisterSceneEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BaseHomeBuildCreated, OnBaseHomeBuildCreated);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BeforeBaseHomeBuildRemoved, OnBeforeBaseHomeBuildRemoved);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnHomeBuildRefreshComplete);
	}

	private void OnBaseHomeBuildCreated(EHomeEvents id, VarList args)
	{
		if (args?.GetObject(0) is BaseHomeBuild baseHomeBuild)
		{
			OnReconcileShowPet(baseHomeBuild.guid);
		}
	}

	private void OnBeforeBaseHomeBuildRemoved(EHomeEvents id, VarList args)
	{
		if (args?.GetObject(0) is BaseHomeBuild baseHomeBuild)
		{
			OnRemoveShowPet(baseHomeBuild.guid);
		}
	}

	private void OnHomeBuildRefreshComplete(EHomeEvents id, VarList args)
	{
		if (args?.GetObject(0) is List<uint> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				OnReconcileShowPet(list.get_Item(i), playAppearSound: true);
			}
		}
	}

	private void OnReconcileAllShowPet()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		if (store != null)
		{
			List<int> allBuildGuidByBuildType = store.GetAllBuildGuidByBuildType(WorldMapBuildType.WmbtPetShow);
			for (int i = 0; i < allBuildGuidByBuildType.Count; i++)
			{
				OnReconcileShowPet((uint)allBuildGuidByBuildType.get_Item(i));
			}
		}
	}

	private void OnReconcileShowPet(uint buildGuid, bool playAppearSound = false)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildGuid);
		ulong num = ((buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtPetShow) ? buildData.showPetGuid : 0);
		m_LoadedShowPetGuid.TryGetValue(buildGuid, out var value);
		if (num == value)
		{
			return;
		}
		if (value != 0)
		{
			OnDelAllShowPet(buildGuid);
			m_LoadedShowPetGuid.Remove(buildGuid);
		}
		if (num != 0 && AzurWorld.HomeMgr.BuildModule.GetHomeBuild(buildGuid) != null)
		{
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(num);
			if (pet == null)
			{
				MJLog.LogError("展示奇波数据缺失, buildGuid = {0}, showPetGuid = {1}", buildGuid, num);
				return;
			}
			OnAddShowPet(buildGuid, pet, playAppearSound);
			m_LoadedShowPetGuid.set_Item(buildGuid, num);
		}
	}

	private void OnRemoveShowPet(uint buildGuid)
	{
		if (m_LoadedShowPetGuid.ContainsKey(buildGuid))
		{
			OnDelAllShowPet(buildGuid);
			m_LoadedShowPetGuid.Remove(buildGuid);
		}
	}

	private void OnClearAllShowPet()
	{
		if (m_ShowPets != null)
		{
			foreach (Dictionary<ulong, HomeShowPet> value in m_ShowPets.Values)
			{
				foreach (HomeShowPet value2 in value.Values)
				{
					ClassManager.Free(value2);
				}
				value.Clear();
			}
			m_ShowPets.Clear();
		}
		m_LoadedShowPetGuid.Clear();
	}

	public HomeShowPet OnAddShowPet(uint buildGuid, PetData petData, bool playAppearSound = false)
	{
		if (m_ShowPets == null)
		{
			m_ShowPets = new Dictionary<uint, Dictionary<ulong, HomeShowPet>>();
		}
		if (!m_ShowPets.TryGetValue(buildGuid, out var value))
		{
			value = new Dictionary<ulong, HomeShowPet>();
			m_ShowPets.Add(buildGuid, value);
		}
		if (value.ContainsKey(petData.guid))
		{
			MJLog.LogError("ShowPet {0} is already exists.", petData.guid, ELogModule.Home);
			return null;
		}
		HomeShowPet homeShowPet = ClassManager.Get<HomeShowPet>();
		value.Add(petData.guid, homeShowPet);
		homeShowPet.OnInit(buildGuid, petData, playAppearSound);
		return homeShowPet;
	}

	public void OnDelShowPetByIndex(uint buildGuid, ulong petGuid)
	{
		if (m_ShowPets != null && m_ShowPets.TryGetValue(buildGuid, out var value) && value.TryGetValue(petGuid, out var value2))
		{
			ClassManager.Free(value2);
			value.Remove(petGuid);
		}
	}

	public void OnDelAllShowPet(uint buildGuid)
	{
		if (m_ShowPets == null || !m_ShowPets.TryGetValue(buildGuid, out var value))
		{
			return;
		}
		foreach (KeyValuePair<ulong, HomeShowPet> item in value)
		{
			ClassManager.Free(item.Value);
		}
		value.Clear();
	}

	public HomeShowPet OnGetShowPet(uint buildGuid)
	{
		if (m_ShowPets == null || !m_ShowPets.TryGetValue(buildGuid, out var value))
		{
			return null;
		}
		if (value.Count == 0)
		{
			return null;
		}
		return value.FirstOrDefault().Value;
	}
}
