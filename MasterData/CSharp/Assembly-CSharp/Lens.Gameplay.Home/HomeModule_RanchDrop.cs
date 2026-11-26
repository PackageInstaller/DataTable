using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_RanchDrop : BaseHomeModule
{
	public const uint RANCH_BLOCK_ID = 201u;

	private readonly Dictionary<uint, HomeRanchDropCommonObject> m_RanchDropCommonDic = new Dictionary<uint, HomeRanchDropCommonObject>(20);

	private readonly Dictionary<ulong, float> m_PetDropTimers = new Dictionary<ulong, float>(40);

	private int m_RanchPetUpdateIndex;

	private float m_PetDropElapsedTime;

	private uint m_LocalDropGuid;

	private float m_ShowIntervalMin;

	private float m_ShowIntervalMax;

	private float m_RecycleMin;

	private float m_RecycleMax;

	protected override string MODULE_NAME => "RanchCrop";

	protected override void OnEnterHomeScene()
	{
		m_PetDropTimers.Clear();
		m_RanchPetUpdateIndex = 0;
		m_PetDropElapsedTime = 0f;
		m_ShowIntervalMin = Mathf.Max(0.01f, TDGameTable.GetDataByDefaultFloat("HOME_RANCH_DROP_SHOW_INTERVAL_MIN", 10f));
		m_ShowIntervalMax = Mathf.Max(m_ShowIntervalMin, TDGameTable.GetDataByDefaultFloat("HOME_RANCH_DROP_SHOW_INTERVAL_MAX", 20f));
		m_RecycleMin = Mathf.Max(0.01f, TDGameTable.GetDataByDefaultFloat("HOME_RANCH_DROP_RECYCLE_MIN", 4f));
		m_RecycleMax = Mathf.Max(m_RecycleMin, TDGameTable.GetDataByDefaultFloat("HOME_RANCH_DROP_RECYCLE_MAX", 6f));
	}

	protected override void OnExitHomeScene()
	{
		OnAllDelRanchDropCommon();
		m_PetDropTimers.Clear();
	}

	protected override void OnDispose()
	{
		OnAllDelRanchDropCommon();
		m_PetDropTimers.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!InHomeScene)
		{
			return;
		}
		m_PetDropElapsedTime += deltaTime;
		HomeModule_Pet petModule = AzurWorld.HomeMgr.PetModule;
		if (!petModule.TryGetRanchPet(m_RanchPetUpdateIndex++, out var petGuid))
		{
			return;
		}
		if (!m_PetDropTimers.TryGetValue(petGuid, out var value))
		{
			m_PetDropTimers.set_Item(petGuid, m_PetDropElapsedTime + Random.Range(m_ShowIntervalMin, m_ShowIntervalMax));
		}
		else if (!(m_PetDropElapsedTime < value))
		{
			m_PetDropTimers.set_Item(petGuid, m_PetDropElapsedTime + Random.Range(m_ShowIntervalMin, m_ShowIntervalMax));
			HomePet homePet = petModule.GetHomePet(petGuid);
			if (homePet?.handle != null && homePet.handle.IsValid())
			{
				OnAddRanchDropCommon(homePet.handle.entity.transform.position);
			}
		}
	}

	protected override void OnRegisterSceneEvents()
	{
	}

	protected override void OnUnregisterSceneEvents()
	{
	}

	private void OnAddRanchDropCommon(Vector3 position)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && !((aliveEntity.transform.position - position).sqrMagnitude > 1600f))
		{
			do
			{
				m_LocalDropGuid++;
			}
			while (m_LocalDropGuid == 0 || m_RanchDropCommonDic.ContainsKey(m_LocalDropGuid));
			HomeRanchDropCommonObject homeRanchDropCommonObject = ClassManager.Get<HomeRanchDropCommonObject>();
			homeRanchDropCommonObject.OnSetData(new HomeRanchDropCommonData
			{
				DropGuid = m_LocalDropGuid,
				Pos = position,
				RecycleDuration = Random.Range(m_RecycleMin, m_RecycleMax),
				RecycleCallback = OnDropRecycle
			});
			homeRanchDropCommonObject.Init();
			m_RanchDropCommonDic.Add(m_LocalDropGuid, homeRanchDropCommonObject);
			homeRanchDropCommonObject.OnLoadModel();
		}
	}

	private void OnDropRecycle(uint dropGuid, HomeRanchDropCommonObject ranchDrop)
	{
		if (m_RanchDropCommonDic.TryGetValue(dropGuid, out var value) && value == ranchDrop)
		{
			m_RanchDropCommonDic.Remove(dropGuid);
			ClassManager.Free(ranchDrop);
		}
	}

	private void OnAllDelRanchDropCommon()
	{
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.AddRange(m_RanchDropCommonDic.Keys);
		foreach (uint item in list)
		{
			OnDropRecycle(item, m_RanchDropCommonDic.get_Item(item));
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
	}
}
