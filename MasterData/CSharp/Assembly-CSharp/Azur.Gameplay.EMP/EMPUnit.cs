using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.CommonCondition;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.EMP;

public class EMPUnit : AzurUnit
{
	private int m_ConfigId;

	private int m_SpawnerId;

	private int m_WorldMapId;

	private TDWorldEmp m_Config;

	private Vector3 m_Position;

	private Quaternion m_Rotation;

	private int m_AOIItemSID;

	private Action<int, int, int> m_PlayEndCallback;

	private CommonActionExecutor m_ActionExecutor;

	private EMPTemplateAsset m_EmpTemplateAsset;

	private AssetOperation m_EmpTemplateAssetOperation;

	private List<int> m_CondCheckers = new List<int>();

	private bool m_IsPlay;

	private float m_ShowTime;

	private float m_RunningTime;

	private GameObject m_EMPObject;

	private bool m_IsInitAssetLoading;

	private bool m_IsInitAssetLoaded;

	private bool m_IsPlayAssetLoading;

	private bool m_IsPlayAssetLoaded;

	private bool m_IsCalcImmediately;

	private Action<AssetOperation> m_OnInitAssetLoadCallback;

	private Action<AssetOperation> m_OnPlayAssetLoadCallback;

	private bool m_IsPreLoad;

	private bool m_IsPendingPlay;

	public Action<EMPUnit> EventOnEMPCreated;

	private EmpTempData m_EmpTempData;

	public int WorldMapId => m_WorldMapId;

	protected override void OnCreate(VarList varlist = null)
	{
		m_ConfigId = varlist.GetInt(0);
		m_SpawnerId = varlist.GetInt(1);
		m_WorldMapId = varlist.GetInt(2);
		m_Config = TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetData(m_ConfigId);
		if (!GetEMPTemplate(m_Config.GetEmpTempList, out m_EmpTempData))
		{
			m_PlayEndCallback?.Invoke(m_ConfigId, m_SpawnerId, m_WorldMapId);
			return;
		}
		m_Position = m_Config.GetPos();
		if (m_ActionExecutor == null)
		{
			m_ActionExecutor = PoolManager.Instance.FastGet<CommonActionExecutor>();
		}
		m_OnInitAssetLoadCallback = OnInitAssetLoadCallback;
		m_OnPlayAssetLoadCallback = OnPlayAssetLoadCallback;
		LoadInitAssetAsync();
	}

	public void SetPlayEndCallback(Action<int, int, int> playEndCallback)
	{
		m_PlayEndCallback = playEndCallback;
	}

	protected override void OnDispose(VarList varlist = null)
	{
		Stop();
		m_ActionExecutor.Dispose();
		PoolManager.Instance.FastRecycle(m_ActionExecutor);
		m_ActionExecutor = null;
		if (m_EmpTemplateAssetOperation.IsValid)
		{
			m_EmpTemplateAssetOperation.Dispose();
		}
		if (m_CondCheckers != null && m_CondCheckers.Count > 0)
		{
			for (int i = 0; i < m_CondCheckers.Count; i++)
			{
				int condId = m_CondCheckers.get_Item(i);
				AzurWorld.ConditionMgr.Free(condId);
			}
			m_CondCheckers.Clear();
		}
		m_EmpTemplateAssetOperation = default;
		m_EmpTemplateAsset = null;
		m_IsInitAssetLoaded = false;
		m_IsInitAssetLoading = false;
		m_IsPlayAssetLoaded = false;
		m_IsPlayAssetLoading = false;
		m_IsCalcImmediately = false;
		m_ConfigId = 0;
		m_SpawnerId = 0;
		m_WorldMapId = 0;
		m_ShowTime = 0f;
		if (m_AOIItemSID > 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
		}
		EventOnEMPCreated = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsPlay || m_ActionExecutor == null)
		{
			return;
		}
		if (m_ShowTime < m_RunningTime)
		{
			m_PlayEndCallback?.Invoke(m_ConfigId, m_SpawnerId, m_WorldMapId);
			return;
		}
		m_ActionExecutor.Update(deltaTime);
		if (!m_ActionExecutor.IsRunning())
		{
			m_PlayEndCallback?.Invoke(m_ConfigId, m_SpawnerId, m_WorldMapId);
		}
		m_RunningTime += deltaTime;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public static bool GetEMPTemplate(List<EmpTempData> templateDatas, out EmpTempData data)
	{
		data = default;
		int num = 0;
		for (int i = 0; i < templateDatas.Count; i++)
		{
			num += templateDatas.get_Item(i).weight;
		}
		float num2 = UnityEngine.Random.Range(0, num);
		float num3 = 0f;
		for (int j = 0; j < templateDatas.Count; j++)
		{
			num3 += (float)templateDatas.get_Item(j).weight;
			if (num2 < num3)
			{
				data = templateDatas.get_Item(j);
				return true;
			}
		}
		return false;
	}

	private void InitData(EMPTemplateAsset empTemplateAsset)
	{
		if (empTemplateAsset == null)
		{
			MJLog.LogError("InitData: empTemplateAsset is null, ConfigId: {0}", m_ConfigId, ELogModule.Emp);
			return;
		}
		m_CondCheckers.Clear();
		if (empTemplateAsset.empConditionList != null && empTemplateAsset.empConditionList.Count > 0)
		{
			foreach (CommonConditionDataBase empCondition in empTemplateAsset.empConditionList)
			{
				m_CondCheckers.Add(empCondition.GetCondBase(OnCheckCondition));
			}
		}
		OnCheckCondition();
		m_ShowTime = empTemplateAsset.showTime;
	}

	private void LoadInitAssetAsync()
	{
		if (!m_IsInitAssetLoaded && !m_IsInitAssetLoading)
		{
			m_IsInitAssetLoading = true;
			string eMPTemplateAssetPath = EMPUtil.GetEMPTemplateAssetPath(m_EmpTempData.empTemplatePath);
			m_EmpTemplateAssetOperation = AssetManager.Instance.LoadAssetAsync<EMPTemplateAsset>(eMPTemplateAssetPath, EAssetOperationModule.World, m_OnInitAssetLoadCallback, AssetLoadPriority.GetPriority("World_RandomEvt"));
		}
	}

	private void OnInitAssetLoadCallback(AssetOperation operation)
	{
		m_IsInitAssetLoading = false;
		if (!operation.IsValid)
		{
			MJLog.LogError("EMP初始化资源加载失败, ConfigId: {0}", m_ConfigId, ELogModule.Emp);
			m_EmpTemplateAssetOperation = default;
			EventOnEMPCreated?.Invoke(this);
			return;
		}
		m_EmpTemplateAssetOperation = operation;
		m_EmpTemplateAsset = m_EmpTemplateAssetOperation.GetAsset<EMPTemplateAsset>();
		if (m_EmpTemplateAsset != null)
		{
			m_IsInitAssetLoaded = true;
			InitData(m_EmpTemplateAsset);
			if (!m_IsPlayAssetLoading && !m_IsPlayAssetLoaded && !m_IsPendingPlay)
			{
				m_EmpTemplateAssetOperation.Dispose();
				m_EmpTemplateAsset = null;
				m_EmpTemplateAssetOperation = default;
			}
		}
		else
		{
			EventOnEMPCreated?.Invoke(this);
		}
	}

	private void OnCheckCondition(int id)
	{
		OnCheckCondition();
	}

	private void OnCheckCondition()
	{
		if (m_CondCheckers != null)
		{
			if (m_CondCheckers.Count > 0)
			{
				foreach (int condChecker in m_CondCheckers)
				{
					IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condChecker);
					if (cond == null || !cond.CheckCond())
					{
						RemovePoint();
						return;
					}
				}
			}
			CreatePoint();
		}
		else
		{
			EventOnEMPCreated?.Invoke(this);
		}
	}

	private void CreatePoint()
	{
		if (m_AOIItemSID == 0)
		{
			float aoiRange = 0f;
			bool ignoreAoiHeightLimit = false;
			if (m_SpawnerId > 0)
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerId);
				if (data != null)
				{
					aoiRange = data.aoiRange;
					ignoreAoiHeightLimit = data.aoiHeight;
				}
			}
			AOIBaseInfo baseData = new AOIBaseInfo
			{
				aoiRange = aoiRange,
				logicType = EAOILogicType.EMP,
				pos = m_Position,
				ignoreAoiHeightLimit = ignoreAoiHeightLimit
			};
			m_AOIItemSID = AzurWorld.AOI.CreateEmp(baseData, m_ConfigId, OnCreateEMPBehavior, OnDestroyEMPBehavior);
			if (m_IsCalcImmediately)
			{
				CalcImmediately();
			}
		}
		else
		{
			EventOnEMPCreated?.Invoke(this);
		}
	}

	private void RemovePoint()
	{
		if (m_AOIItemSID > 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
			Stop();
		}
	}

	private void OnCreateEMPBehavior(int aoiSID, int empId)
	{
		if (aoiSID != m_AOIItemSID)
		{
			MJLog.LogError("AOI创建错误回调了 {0} {1}", aoiSID, m_AOIItemSID, ELogModule.Emp);
			EventOnEMPCreated?.Invoke(this);
			return;
		}
		if (empId != m_ConfigId)
		{
			MJLog.LogError("EMP创建错误回调了 {0} {1}", empId, m_ConfigId, ELogModule.Emp);
			EventOnEMPCreated?.Invoke(this);
			return;
		}
		InitObject(m_Config);
		m_ActionExecutor.SetBlackBoard("entityParent", m_EMPObject.transform);
		m_ActionExecutor.SetBlackBoard("centerPoint", m_EMPObject.transform.position);
		Play();
	}

	private void InitObject(TDWorldEmp empConfig)
	{
		if ((bool)m_EMPObject)
		{
			m_EMPObject.SetActive(value: true);
			return;
		}
		m_EMPObject = new GameObject(StringTool.Format("EMP-{0}", empConfig.id));
		AzurWorld.Instance.SetGameObjectAttachToNode(m_EMPObject, "[Node-EMPNode]");
		m_EMPObject.transform.localScale = Vector3.one;
		m_EMPObject.transform.position = empConfig.GetPos();
		m_EMPObject.transform.eulerAngles = empConfig.GetRot();
	}

	private void OnDestroyEMPBehavior(int aoiSID, int empID)
	{
		if (aoiSID != m_AOIItemSID)
		{
			MJLog.LogError("AOI销毁错误回调了 {0} {1}", aoiSID, m_AOIItemSID, ELogModule.Emp);
		}
		else
		{
			Stop();
		}
	}

	public void Play()
	{
		if (!m_IsPlay)
		{
			if (m_IsPendingPlay)
			{
				TryResumePendingPlay();
			}
			else if (m_IsPlayAssetLoaded && m_EmpTemplateAsset != null)
			{
				PlayInternal();
			}
			else if (!m_IsPlayAssetLoading)
			{
				LoadPlayAssetAsync();
			}
		}
	}

	private void LoadPlayAssetAsync()
	{
		if (m_IsPlayAssetLoaded && m_EmpTemplateAsset != null)
		{
			PlayInternal();
		}
		else if (!m_IsPlayAssetLoading)
		{
			m_IsPlayAssetLoading = true;
			if (m_EmpTemplateAsset != null)
			{
				OnPlayAssetLoadCallback(m_EmpTemplateAssetOperation);
				return;
			}
			string eMPTemplateAssetPath = EMPUtil.GetEMPTemplateAssetPath(m_EmpTempData.empTemplatePath);
			m_EmpTemplateAssetOperation = AssetManager.Instance.LoadAssetAsync<EMPTemplateAsset>(eMPTemplateAssetPath, EAssetOperationModule.World, m_OnPlayAssetLoadCallback, AssetLoadPriority.GetPriority("World_RandomEvt"));
		}
	}

	private void OnPlayAssetLoadCallback(AssetOperation operation)
	{
		m_IsPlayAssetLoading = false;
		if (!operation.IsValid)
		{
			MJLog.LogError("EMP播放资源加载失败, ConfigId: {0}", m_ConfigId, ELogModule.Emp);
			m_EmpTemplateAssetOperation = default;
			EventOnEMPCreated?.Invoke(this);
			return;
		}
		m_EmpTemplateAssetOperation = operation;
		if (m_EmpTemplateAsset == null)
		{
			m_EmpTemplateAsset = m_EmpTemplateAssetOperation.GetAsset<EMPTemplateAsset>();
		}
		m_IsPlayAssetLoaded = m_EmpTemplateAsset != null;
		EventOnEMPCreated?.Invoke(this);
		if (!AzurWorld.visbleMgr.IsEMPVisible(m_WorldMapId))
		{
			m_IsPendingPlay = true;
		}
		else if (m_IsPlayAssetLoaded)
		{
			PlayInternal();
		}
	}

	private void PlayInternal()
	{
		if (m_EmpTemplateAsset == null || m_ActionExecutor == null)
		{
			MJLog.LogError("PlayInternal: 资源未就绪, ConfigId: {0}", m_ConfigId, ELogModule.Emp);
			return;
		}
		ParallelGroupActionData parallelGroupActionData = new ParallelGroupActionData();
		parallelGroupActionData.stpActionList = m_EmpTemplateAsset.empActionList;
		List<CommonActionDataBase> value;
		using (AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Get(out value))
		{
			value.Add(parallelGroupActionData);
			if (!m_IsPreLoad)
			{
				m_ActionExecutor.Init(value);
			}
			m_ActionExecutor.Start();
			m_IsPlay = true;
		}
	}

	private void Stop()
	{
		if (m_ActionExecutor != null)
		{
			if (m_ActionExecutor.GetBlackBoard<List<CreateEntityActionData>>("createEntityIdList", out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					EntityManager.RemoveEntityWithEntityId(value.get_Item(i).entityId);
				}
			}
			m_ActionExecutor.Stop();
		}
		if (m_IsPlayAssetLoaded && m_EmpTemplateAssetOperation.IsValid)
		{
			m_EmpTemplateAssetOperation.Dispose();
			m_EmpTemplateAssetOperation = default;
		}
		m_EmpTemplateAsset = null;
		m_IsPlayAssetLoaded = false;
		m_IsPlayAssetLoading = false;
		m_IsCalcImmediately = false;
		if ((bool)m_EMPObject)
		{
			UnityEngine.Object.DestroyImmediate(m_EMPObject);
		}
		m_RunningTime = 0f;
		m_IsPlay = false;
		m_IsPreLoad = false;
		m_IsPendingPlay = false;
	}

	public bool IsPlayAssetLoaded()
	{
		return m_IsPlayAssetLoaded;
	}

	public void CalcImmediately()
	{
		if (m_AOIItemSID > 0)
		{
			m_IsCalcImmediately = false;
			AzurWorld.AOI.CalcImmediately(m_AOIItemSID);
		}
		else
		{
			m_IsCalcImmediately = true;
		}
	}

	public void PreloadAction()
	{
		if (m_EmpTemplateAsset == null || m_ActionExecutor == null)
		{
			MJLog.LogError("PreloadAction: 资源未就绪, ConfigId: {0}", m_ConfigId, ELogModule.Emp);
			return;
		}
		ParallelGroupActionData parallelGroupActionData = new ParallelGroupActionData();
		parallelGroupActionData.stpActionList = m_EmpTemplateAsset.empActionList;
		List<CommonActionDataBase> value;
		using (AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Get(out value))
		{
			value.Add(parallelGroupActionData);
			m_ActionExecutor.Init(value);
			m_ActionExecutor.Preload();
			m_IsPreLoad = true;
		}
	}

	public void TryResumePendingPlay()
	{
		if (!m_IsPendingPlay || !AzurWorld.visbleMgr.IsEMPVisible(m_WorldMapId))
		{
			return;
		}
		if (m_EMPObject == null)
		{
			m_IsPendingPlay = false;
			return;
		}
		m_IsPendingPlay = false;
		if (!m_IsPlay)
		{
			PlayInternal();
		}
	}
}
