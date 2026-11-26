using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home.Crop;

public class BaseHomeCrop : IClass
{
	protected HomeCropBuild m_homeCropBuild;

	private uint m_homeBuildGuid;

	private HomeBuildCropData m_homeBuildCropData;

	private Transform m_cropRoot;

	private uint m_seedId;

	private int m_homeObjectId;

	private int m_updateCropRootPosTimerId;

	private int m_updateGrow1ModelTimerId;

	protected Dictionary<Type, IBaseHomeCropComponent> m_componentsDic;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected virtual void InitFields(HomeCropBuild homeCropBuild)
	{
		m_homeCropBuild = homeCropBuild;
		m_homeBuildGuid = m_homeCropBuild.guid;
		m_homeBuildCropData = StoreManager.GetStore<HomeStore>().GetBuildData(m_homeBuildGuid).crop;
		m_cropRoot = new GameObject("cropNode").transform;
		m_cropRoot.SetParent(m_homeCropBuild.offsetNode);
		m_cropRoot.Reset();
		m_seedId = 0u;
		m_homeObjectId = 0;
		m_updateCropRootPosTimerId = -1;
		m_updateGrow1ModelTimerId = -1;
	}

	protected virtual void DisposeFields()
	{
		m_homeCropBuild = null;
		m_homeBuildGuid = 0u;
		m_homeBuildCropData = null;
		UnityEngine.Object.Destroy(m_cropRoot.gameObject);
		m_cropRoot = null;
		m_seedId = 0u;
		m_homeObjectId = 0;
		TimerMgr.instance.Stop(m_updateCropRootPosTimerId);
		m_updateCropRootPosTimerId = -1;
		TimerMgr.instance.Stop(m_updateGrow1ModelTimerId);
		m_updateGrow1ModelTimerId = -1;
	}

	public HomeCropBuild GetHomeCropBuild()
	{
		return m_homeCropBuild;
	}

	public HomeBuildCropData GetHomeBuildCropData()
	{
		if (m_homeBuildCropData == null)
		{
			m_homeBuildCropData = StoreManager.GetStore<HomeStore>().GetBuildData(m_homeBuildGuid).crop;
		}
		return m_homeBuildCropData;
	}

	public Transform GetCropRoot()
	{
		return m_cropRoot;
	}

	public uint GetSeedId()
	{
		return m_seedId;
	}

	public int GetHomeObjectId()
	{
		return m_homeObjectId;
	}

	private void InitComponents()
	{
		m_componentsDic = new Dictionary<Type, IBaseHomeCropComponent>();
		AddComponent<BaseHomeCropComponent>();
	}

	private void DisposeComponents()
	{
		foreach (KeyValuePair<Type, IBaseHomeCropComponent> item in m_componentsDic)
		{
			ClassManager.Free(item.Value);
		}
		m_componentsDic.Clear();
		m_componentsDic = null;
	}

	public void AddComponent<T>() where T : class, IBaseHomeCropComponent, new()
	{
		if (!m_componentsDic.ContainsKey(typeof(T)))
		{
			T val = ClassManager.Get<T>();
			val.Init(this);
			m_componentsDic.Add(typeof(T), val);
		}
	}

	public T GetComponent<T>() where T : class, IBaseHomeCropComponent, new()
	{
		if (!m_componentsDic.ContainsKey(typeof(T)))
		{
			return null;
		}
		return m_componentsDic.get_Item(typeof(T)) as T;
	}

	public T GetAddComponent<T>() where T : class, IBaseHomeCropComponent, new()
	{
		if (!m_componentsDic.ContainsKey(typeof(T)))
		{
			AddComponent<T>();
		}
		return m_componentsDic.get_Item(typeof(T)) as T;
	}

	public void RemoveComponent<T>() where T : class, IBaseHomeCropComponent, new()
	{
		if (m_componentsDic.ContainsKey(typeof(T)))
		{
			ClassManager.Free(m_componentsDic.get_Item(typeof(T)));
			m_componentsDic.Remove(typeof(T));
		}
	}

	public void Init(HomeCropBuild homeCropBuild)
	{
		InitFields(homeCropBuild);
		InitComponents();
	}

	public void OnReset()
	{
		DisposeFields();
		DisposeComponents();
	}

	public void RefreshFromData()
	{
		HomeBuildCropData homeBuildCropData = GetHomeBuildCropData();
		if (homeBuildCropData == null)
		{
			ClearPlant();
			return;
		}
		uint seedId = homeBuildCropData.seedId;
		int objId = homeBuildCropData.GetObjId();
		if (seedId == 0 || objId <= 0)
		{
			ClearPlant();
		}
		else
		{
			Refresh(seedId, objId);
		}
	}

	private void Refresh(uint seedId, int objId)
	{
		m_seedId = seedId;
		m_homeObjectId = objId;
		GetAddComponent<BaseHomeCropComponent>().Refresh();
		TDHomeDnatree data = TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetData((int)seedId);
		if (data != null && data.treeType == 1)
		{
			GetAddComponent<HomeDnaTreeComponent>().Refresh();
		}
		else
		{
			RemoveComponent<HomeDnaTreeComponent>();
		}
		RefreshCropRootPos();
		RefreshUpdateGrow1ModelTimer();
	}

	private void RefreshUpdateGrow1ModelTimer()
	{
		if (m_homeBuildCropData.state == HomeCropState.GROW1)
		{
			m_updateGrow1ModelTimerId = TimerMgr.instance.Repeat(UpdateGrow1Model, 1f);
			return;
		}
		TimerMgr.instance.Stop(m_updateGrow1ModelTimerId);
		m_updateGrow1ModelTimerId = -1;
	}

	private void UpdateGrow1Model(float deltaTime)
	{
		if (m_homeBuildCropData == null)
		{
			TimerMgr.instance.Stop(m_updateGrow1ModelTimerId);
			m_updateGrow1ModelTimerId = 0;
			return;
		}
		int objId = m_homeBuildCropData.GetObjId();
		if (objId != m_homeObjectId)
		{
			m_homeObjectId = objId;
			if (m_homeObjectId == 0)
			{
				ClearPlant();
			}
			else
			{
				GetAddComponent<BaseHomeCropComponent>().Refresh();
			}
		}
	}

	public void ClearPlant()
	{
		GetComponent<HomeDnaTreeComponent>()?.ClearFruit();
		GetComponent<BaseHomeCropComponent>().ClearCrop();
		TimerMgr.instance.Stop(m_updateCropRootPosTimerId);
		m_updateCropRootPosTimerId = -1;
		TimerMgr.instance.Stop(m_updateGrow1ModelTimerId);
		m_updateGrow1ModelTimerId = -1;
	}

	public void RefreshCropRootPos()
	{
		HomeBuildCropData homeBuildCropData = GetHomeBuildCropData();
		if (homeBuildCropData == null || homeBuildCropData.homeBuildCropNxNData.followedBuildGuidList.Count == 0)
		{
			m_cropRoot.Reset();
			return;
		}
		if (m_updateCropRootPosTimerId > 0)
		{
			TimerMgr.instance.Stop(m_updateCropRootPosTimerId);
			m_updateCropRootPosTimerId = -1;
		}
		UpdateCropRootPos(0f);
		m_updateCropRootPosTimerId = TimerMgr.instance.Repeat(UpdateCropRootPos, 0f);
	}

	private void UpdateCropRootPos(float deltaTime)
	{
		List<uint> followedBuildGuidList = GetHomeBuildCropData().homeBuildCropNxNData.followedBuildGuidList;
		int num = 1 + followedBuildGuidList.Count;
		Vector2 vector = new Vector2(m_homeCropBuild.offsetNode.position.x, m_homeCropBuild.offsetNode.position.z);
		HomeModule_Build buildModule = AzurWorld.HomeMgr.BuildModule;
		foreach (uint item in followedBuildGuidList)
		{
			BaseHomeBuild homeBuild = buildModule.GetHomeBuild(item);
			if (homeBuild?.offsetNode == null)
			{
				return;
			}
			vector += new Vector2(homeBuild.offsetNode.position.x, homeBuild.offsetNode.position.z);
		}
		vector /= (float)num;
		m_cropRoot.Reset();
		if (vector.x > m_cropRoot.position.x && vector.y < m_cropRoot.position.z)
		{
			m_cropRoot.eulerAngles = new Vector3(0f, 90f, 0f);
		}
		else if (vector.x < m_cropRoot.position.x && vector.y < m_cropRoot.position.z)
		{
			m_cropRoot.eulerAngles = new Vector3(0f, 180f, 0f);
		}
		else if (vector.x < m_cropRoot.position.x && vector.y > m_cropRoot.position.z)
		{
			m_cropRoot.eulerAngles = new Vector3(0f, 270f, 0f);
		}
		m_cropRoot.position = new Vector3(vector.x, m_cropRoot.position.y, vector.y);
		TimerMgr.instance.Stop(m_updateCropRootPosTimerId);
		m_updateCropRootPosTimerId = -1;
	}

	public void OnRefreshSelect(bool isEditing, bool isSelect)
	{
		GetComponent<BaseHomeCropComponent>().SetFade(isEditing);
		GetComponent<BaseHomeCropComponent>().SetOutLine(isSelect && !isEditing);
	}

	public void OnSetEntityUpdatePriority(bool priorityEnable)
	{
		GetComponent<BaseHomeCropComponent>().OnSetEntityUpdatePriority(priorityEnable);
	}

	public void OnRefreshEffect()
	{
		GetComponent<BaseHomeCropComponent>().OnRefreshEffect();
	}

	public void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource)
	{
		int entityId = GetComponent<BaseHomeCropComponent>().GetEntityId();
		if (entityId > 0)
		{
			AzurWorld.visbleMgr.SetHomeEntityVisible(visible, entityId, hideSource);
		}
	}

	public void OnBuildLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
		GetComponent<BaseHomeCropComponent>().OnBuildLodLevelChanged(oldLod, newLod);
	}

	public void OnHarvest(out bool hadPreLoad)
	{
		hadPreLoad = false;
		uint harvestSeedId = GetHomeBuildCropData().harvestSeedId;
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)harvestSeedId);
		if (data == null)
		{
			MJLog.LogError("[家园种植] 收获作物种子配置有问题{0}", harvestSeedId, ELogModule.Home);
		}
		else if (data.cropType == 3)
		{
			int num = data.OnGetGrow2ObjId();
			if (num > 0)
			{
				hadPreLoad = true;
				Refresh(harvestSeedId, num);
			}
		}
	}

	public bool GetIsOwnCropCollider(Collider collider)
	{
		return GetComponent<BaseHomeCropComponent>().GetIsOwnCropCollider(collider);
	}
}
