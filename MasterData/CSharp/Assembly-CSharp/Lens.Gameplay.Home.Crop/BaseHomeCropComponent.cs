using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using GPUSkinInstancing;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home.Crop;

public class BaseHomeCropComponent : IBaseHomeCropComponent, IClass
{
	private BaseHomeCrop m_baseHomeCrop;

	private uint m_buildGuid;

	private int m_homeObjectId;

	private int m_seedId;

	private int m_oldEntityId;

	private int m_entityId;

	private EntityHandle m_entityHandle;

	private Vector3 m_lastEntityWorldPos;

	private HashSet<Collider> m_cropColliderHashSet;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int destroyItemGradeUpgradeEffectGoTimerId { get; private set; }

	public List<GameObject> itemGradeUpgradeEffectGoList { get; private set; } = new List<GameObject>();

	private void InitFields(BaseHomeCrop baseHomeCrop)
	{
		m_baseHomeCrop = baseHomeCrop;
		m_buildGuid = m_baseHomeCrop.GetHomeCropBuild().guid;
		m_homeObjectId = -1;
		m_seedId = -1;
		m_oldEntityId = -1;
		m_entityId = -1;
		m_entityHandle = null;
		m_lastEntityWorldPos = default;
	}

	private void DisposeFields()
	{
		m_baseHomeCrop = null;
		m_buildGuid = 0u;
		m_homeObjectId = -1;
		m_seedId = -1;
		if (m_oldEntityId != -1)
		{
			EntityManager.RemoveEntityWithEntityId(m_oldEntityId);
		}
		m_oldEntityId = -1;
		if (m_entityId != -1)
		{
			EntityManager.RemoveEntityWithEntityId(m_entityId);
		}
		m_entityId = -1;
		m_entityHandle = null;
		m_lastEntityWorldPos = default;
	}

	public int GetEntityId()
	{
		return m_entityId;
	}

	public void Init(BaseHomeCrop baseHomeCrop)
	{
		InitFields(baseHomeCrop);
		InitSkillHarvest();
		InitEvents();
		InitItemGradeUpgradeEffectFeature();
	}

	public void OnReset()
	{
		DisposeFields();
		DisposeSkillHarvest();
		DisposeEvents();
		DisposeItemGradeUpgradeEffectFeature();
	}

	public void Refresh()
	{
		if (GetIsNeedRefresh())
		{
			m_homeObjectId = m_baseHomeCrop.GetHomeObjectId();
			m_seedId = (int)m_baseHomeCrop.GetSeedId();
			EntityManager.CreateHomeObjectEntity(m_homeObjectId, (int entityId) =>
			{
				m_oldEntityId = m_entityId;
				m_entityId = entityId;
			}, _OnEntityCreate);
		}
	}

	protected void _OnEntityCreate(EntityHandle handle)
	{
		if (m_oldEntityId != -1)
		{
			EntityManager.RemoveEntityWithEntityId(m_oldEntityId);
		}
		m_oldEntityId = -1;
		m_entityHandle = handle;
		Transform rawTransform = m_entityHandle.entity.transform.GetRawTransform();
		m_entityHandle.entity.Transmit(ETransmitType.HideAllHud, null);
		rawTransform.SetParent(m_baseHomeCrop.GetCropRoot());
		rawTransform.Reset();
		rawTransform.SetLocalPosition(0f, (m_baseHomeCrop.GetHomeBuildCropData().GetState() == HomeCropState.SEED) ? 0f : 0.092f, 0f);
		m_entityHandle.GetEntity<HomeObjectEntity>().homeObjectData.SetHomeBuildGuid(m_baseHomeCrop.GetHomeCropBuild().guid);
		m_lastEntityWorldPos = rawTransform.position;
		HomeObjectEntity entity = m_entityHandle.GetEntity<HomeObjectEntity>();
		entity.GetAddComponent<HomeObjectEntityGpuSkinPlayerComponent>(m_entityHandle).PlayGpuSkinAnimation("Grow");
		entity.GetAddComponent<HomeObjectEntityEffectComponent>(m_entityHandle);
		OnBuildLodLevelChanged(EAOILodLevel.None, m_baseHomeCrop.GetHomeCropBuild().LodLevel);
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(m_seedId);
		if (data != null && data.cropType != 3)
		{
			GPUSkinInstancingPreview[] componentsInChildren = rawTransform.GetComponentsInChildren<GPUSkinInstancingPreview>();
			if (componentsInChildren != null)
			{
				GPUSkinInstancingPreview[] array = componentsInChildren;
				for (int i = 0; i < array.Length; i++)
				{
					Transform transform = array[i].transform;
					int num = RandomUtility.Range(0, 4);
					Vector3 euler = new Vector3(0f, num * 90, 0f);
					transform.localRotation = Quaternion.Euler(euler);
					if (transform.parent.childCount > 1)
					{
						Transform child = transform.parent.GetChild(1);
						if ((bool)child)
						{
							child.localRotation = Quaternion.Euler(euler);
						}
					}
				}
			}
		}
		RefreshSkillHarvestData(rawTransform);
	}

	public void ClearCrop()
	{
		m_homeObjectId = -1;
		m_seedId = -1;
		if (m_oldEntityId != -1)
		{
			EntityManager.RemoveEntityWithEntityId(m_oldEntityId);
		}
		m_oldEntityId = -1;
		if (m_entityId != -1)
		{
			EntityManager.RemoveEntityWithEntityId(m_entityId);
		}
		m_entityId = -1;
		m_entityHandle = null;
	}

	public void SetFade(bool status)
	{
		m_entityHandle?.GetEntity<HomeObjectEntity>().SetFade(status);
	}

	public void SetOutLine(bool status)
	{
		m_entityHandle?.GetEntity<HomeObjectEntity>().SetOutLine(status);
	}

	public void OnBuildLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
		m_entityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>()?.OnChangeEffectModel(newLod);
	}

	public void OnSetEntityUpdatePriority(bool priorityEnable)
	{
		m_entityHandle?.GetEntity<HomeObjectEntity>()?.SetUpdatePriority(priorityEnable);
	}

	public void OnRefreshEffect()
	{
		(m_entityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>())?.OnRefreshEffectModel();
	}

	private void InitSkillHarvest()
	{
		m_cropColliderHashSet = new HashSet<Collider>();
	}

	private void DisposeSkillHarvest()
	{
		m_cropColliderHashSet.Clear();
		m_cropColliderHashSet = null;
	}

	private void RefreshSkillHarvestData(Transform cropTrans)
	{
		m_cropColliderHashSet.Clear();
		Collider[] componentsInChildren = cropTrans.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			m_cropColliderHashSet.Add(collider);
			collider.gameObject.layer = 21;
		}
	}

	public bool GetIsOwnCropCollider(Collider collider)
	{
		return m_cropColliderHashSet.Contains(collider);
	}

	public void InitEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.CropTreeStarLevelUp, OnHomeCropItemGradeUpgrade);
	}

	public void DisposeEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.CropTreeStarLevelUp, OnHomeCropItemGradeUpgrade);
	}

	private void InitItemGradeUpgradeEffectFeature()
	{
	}

	private void DisposeItemGradeUpgradeEffectFeature()
	{
		TimerMgr.instance.Stop(destroyItemGradeUpgradeEffectGoTimerId);
		destroyItemGradeUpgradeEffectGoTimerId = 0;
		itemGradeUpgradeEffectGoList?.Clear();
		itemGradeUpgradeEffectGoList = null;
	}

	private void OnHomeCropItemGradeUpgrade(EHomeEvents eHomeEvents, VarList varList)
	{
		uint num = varList.GetUint(0);
		if (m_buildGuid != num)
		{
			return;
		}
		HomeBuildCropData crop = StoreManager.GetStore<HomeStore>().GetBuildData(num).crop;
		HomeModule_Crop cropModule = AzurWorld.HomeMgr.CropModule;
		int cropStar = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)crop.seedId).cropStar;
		GameObject gameObject = ((!crop.GetIsDnaTree()) ? cropModule.GetNormalCropEffectGoByUpgradedItemGrade(cropStar) : cropModule.GetDnaTreeEffectGoByUpgradedItemGrade(cropStar));
		gameObject.transform.SetParent(m_baseHomeCrop.GetCropRoot(), worldPositionStays: false);
		gameObject.transform.position = m_lastEntityWorldPos;
		itemGradeUpgradeEffectGoList.Add(gameObject);
		if (destroyItemGradeUpgradeEffectGoTimerId != 0)
		{
			return;
		}
		destroyItemGradeUpgradeEffectGoTimerId = TimerMgr.instance.Once((float deltaTime) =>
		{
			for (int i = 0; i < itemGradeUpgradeEffectGoList.Count; i++)
			{
				Object.Destroy(itemGradeUpgradeEffectGoList.get_Item(i));
			}
			itemGradeUpgradeEffectGoList.Clear();
			destroyItemGradeUpgradeEffectGoTimerId = 0;
		}, 5f);
	}

	public bool GetIsNeedRefresh()
	{
		if (m_homeObjectId != m_baseHomeCrop.GetHomeObjectId() || m_seedId != (int)m_baseHomeCrop.GetSeedId())
		{
			return true;
		}
		return false;
	}
}
