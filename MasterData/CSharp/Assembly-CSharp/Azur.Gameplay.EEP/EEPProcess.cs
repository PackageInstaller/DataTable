using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPProcess : IEEPFindPoint, IEEPFindEntity
{
	public enum EProcessStatus
	{
		None,
		Init,
		Filter,
		Running,
		End
	}

	private EProcessStatus m_ProcessStatus;

	private List<IEEPProcess> m_ProcessList = new List<IEEPProcess>();

	private int m_ProcessID;

	private int m_CurrentProcessIndex;

	private List<EEPProcessConfigBase> m_ProcessConfigList = new List<EEPProcessConfigBase>();

	private AssetOperation m_AssetOperation;

	private int m_EepID;

	private uint m_DynamicID;

	private int m_StartStepIndex;

	private List<int> m_LimitedGroupIndicesForStart;

	private EEPCreateData m_EepCreateData;

	private IEEPFindEntity m_FindEntity;

	private IEEPFindPoint m_FindPoint;

	private FilterRulesLogic m_FilterLogic;

	private IEEPEntityHandler m_EntityHandler;

	private ICommonBlackBoard m_CommonBlackBoard;

	private bool m_IsSuccess;

	private void Init()
	{
		m_FindEntity = this;
		m_FindPoint = this;
		m_FilterLogic = m_EepCreateData.filterRulesCreateData.CreateLogic();
		m_EntityHandler = new EEPEntityHandler();
		m_EntityHandler.RegisterBreakAction(ProcessEnd);
		InitBlackBoard();
		m_ProcessStatus = EProcessStatus.Init;
		m_CurrentProcessIndex = 0;
		ExecuteProcess();
	}

	private void InitBlackBoard()
	{
		m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
		m_CommonBlackBoard.SetValue("EEP_FindEntity", m_FindEntity);
		m_CommonBlackBoard.SetValue("EEP_FindPoint", m_FindPoint);
		m_CommonBlackBoard.SetValue("EEP_EntityHandler", m_EntityHandler);
		m_CommonBlackBoard.SetValue("EEP_UnitId", GetEEPUniqueID());
		List<ulong> value = new List<ulong>();
		m_CommonBlackBoard.SetValue("EEP_CreatedUnit", value);
	}

	public void Play(EEPCreateData eepCreateData, uint dynamicID, int startStepIndex = 0)
	{
		if (eepCreateData != null)
		{
			int eepID = eepCreateData.eepID;
			int templateID = eepCreateData.templateID;
			m_EepID = eepID;
			m_DynamicID = dynamicID;
			m_StartStepIndex = startStepIndex;
			m_EepCreateData = eepCreateData;
			LoadAsset(templateID);
			Init();
		}
	}

	public uint GetEEPUniqueID()
	{
		if (m_DynamicID != 0)
		{
			return m_DynamicID;
		}
		return (uint)m_EepID;
	}

	public void Update(float deltaTime)
	{
		if (m_ProcessStatus == EProcessStatus.Filter)
		{
			if (m_FilterLogic.ExecuteFilters(m_LimitedGroupIndicesForStart))
			{
				OnFilterSuccess();
			}
		}
		else if (m_ProcessStatus == EProcessStatus.Running && m_CurrentProcessIndex >= 0 && m_CurrentProcessIndex < m_ProcessList.Count)
		{
			m_ProcessList.get_Item(m_CurrentProcessIndex).Update(deltaTime);
		}
	}

	public void OnReset()
	{
		for (int i = 0; i < m_ProcessList.Count; i++)
		{
			m_ProcessList.get_Item(i)?.Stop();
		}
		m_ProcessConfigList.Clear();
		m_ProcessID = 0;
		m_ProcessList.Clear();
		m_AssetOperation.Dispose();
		m_AssetOperation = default;
		m_EepCreateData = null;
		if (m_FilterLogic != null)
		{
			ClassManager.Free(m_FilterLogic);
		}
		m_EntityHandler?.Reset();
		if (m_CommonBlackBoard != null)
		{
			if (m_CommonBlackBoard.TryGetValue<List<ulong>>("EEP_CreatedUnit", out var value) && value != null && value.Count > 0)
			{
				for (int num = value.Count - 1; num >= 0; num--)
				{
					ulong num2 = value.get_Item(num);
					if (num2 != 0L)
					{
						WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num2);
						if (worldUnit != null)
						{
							AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit, immediately: true);
						}
					}
				}
				value.Clear();
			}
			ClassManager.Free(m_CommonBlackBoard);
			m_CommonBlackBoard = null;
		}
		m_ProcessStatus = EProcessStatus.None;
		m_CurrentProcessIndex = 0;
		m_EepID = 0;
		m_DynamicID = 0u;
	}

	public bool IsEnd()
	{
		return m_ProcessStatus == EProcessStatus.End;
	}

	public bool IsSuccess()
	{
		return m_IsSuccess;
	}

	public EProcessStatus GetStatus()
	{
		return m_ProcessStatus;
	}

	public ICommonBlackBoard GetCommonBlackBoard()
	{
		return m_CommonBlackBoard;
	}

	public bool IsEntityCreatedByAction(int entityId)
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		if (m_CommonBlackBoard.TryGetValue<List<ulong>>("EEP_CreatedUnit", out var value) && value != null && value.Count > 0)
		{
			foreach (ulong item in value)
			{
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(item);
				if (worldUnit.GetInstance<WorldEntity>() != null && entityId == worldUnit.GetInstance<WorldEntity>().data.entityId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void ExecuteProcess()
	{
		if (m_ProcessStatus == EProcessStatus.Init)
		{
			StartFilterProcess();
		}
	}

	private void ExecuteProcessList(int index, bool isStart = false)
	{
		if (index < 0 || index >= m_ProcessList.Count)
		{
			m_IsSuccess = true;
			ProcessEnd();
			SendServerStep(0);
			return;
		}
		if (!isStart && m_ProcessConfigList.get_Item(index) is EEPProcessActionConfig { isAutoReleaseUnusedGroups: not false } eEPProcessActionConfig)
		{
			TryDoAutoReleaseUnusedGroups(eEPProcessActionConfig);
		}
		m_ProcessID = index;
		IEEPProcess iEEPProcess = m_ProcessList.get_Item(index);
		EEPProcessRunningData eEPProcessRunningData = new EEPProcessRunningData();
		eEPProcessRunningData.OnInitFinished = (Action<int, bool>)Delegate.Combine(eEPProcessRunningData.OnInitFinished, new Action<int, bool>(OnInitCallback));
		eEPProcessRunningData.OnEndFinished = (Action<int, bool>)Delegate.Combine(eEPProcessRunningData.OnEndFinished, new Action<int, bool>(OnEndCallback));
		eEPProcessRunningData.processIndex = m_ProcessID;
		iEEPProcess.Start(eEPProcessRunningData);
		SendServerStep(index + 1);
	}

	private void TryDoAutoReleaseUnusedGroups(EEPProcessActionConfig processActionConfig)
	{
		if (!processActionConfig.isAutoReleaseUnusedGroups)
		{
			return;
		}
		List<WorldConst.EEEPEntityGroup> list = AzurCollectionPool<List<WorldConst.EEEPEntityGroup>, WorldConst.EEEPEntityGroup>.Get();
		if (processActionConfig.GetUnusedGroups(list, m_FilterLogic.numFilters))
		{
			List<int> entityIDList = AzurCollectionPool<List<int>, int>.Get();
			foreach (WorldConst.EEEPEntityGroup item in list)
			{
				if (GetEntity(item, ref entityIDList))
				{
					m_EntityHandler.ReleaseControl(entityIDList);
				}
			}
			AzurCollectionPool<List<int>, int>.Release(entityIDList);
		}
		AzurCollectionPool<List<WorldConst.EEEPEntityGroup>, WorldConst.EEEPEntityGroup>.Release(list);
	}

	private void CreateProcess(int index)
	{
		if (index < 0 || index >= m_ProcessConfigList.Count)
		{
			m_ProcessStatus = EProcessStatus.End;
		}
		else if (m_ProcessConfigList.get_Item(index) is EEPProcessActionConfig config)
		{
			EEPProcessRunningAction eEPProcessRunningAction = new EEPProcessRunningAction();
			eEPProcessRunningAction.SetConfig(config, m_CommonBlackBoard);
			m_ProcessList.Add(eEPProcessRunningAction);
		}
	}

	private void CreateProcess()
	{
		m_ProcessList.Clear();
		for (int i = 0; i < m_ProcessConfigList.Count; i++)
		{
			CreateProcess(i);
		}
	}

	private void OnInitCallback(int index, bool isSuccess)
	{
		if (!isSuccess)
		{
			m_ProcessStatus = EProcessStatus.End;
		}
	}

	private void OnEndCallback(int index, bool isSuccess)
	{
		if (m_ProcessStatus == EProcessStatus.Running)
		{
			m_CurrentProcessIndex++;
			if (m_CurrentProcessIndex == m_EepCreateData.finishStep)
			{
				SendServerStep(m_CurrentProcessIndex);
				SendGetReward();
			}
			ExecuteProcessList(m_CurrentProcessIndex);
		}
	}

	private void StartFilterProcess()
	{
		m_ProcessStatus = EProcessStatus.Filter;
		DetermineLimitedIndicesForStart();
		if (m_FilterLogic.ExecuteFilters(m_LimitedGroupIndicesForStart))
		{
			OnFilterSuccess();
		}
	}

	private void DetermineLimitedIndicesForStart()
	{
		int num = m_StartStepIndex;
		if (num >= m_ProcessConfigList.Count)
		{
			if (m_LimitedGroupIndicesForStart == null)
			{
				m_LimitedGroupIndicesForStart = new List<int>();
			}
			m_LimitedGroupIndicesForStart.Clear();
			return;
		}
		while (num >= 0)
		{
			if (m_ProcessConfigList.get_Item(num) is EEPProcessActionConfig { groupFilterMode: not EEPGroupFilterMode.Default } eEPProcessActionConfig)
			{
				if (m_LimitedGroupIndicesForStart == null)
				{
					m_LimitedGroupIndicesForStart = new List<int>();
				}
				m_LimitedGroupIndicesForStart.Clear();
				List<WorldConst.EEEPEntityGroup> list = AzurCollectionPool<List<WorldConst.EEEPEntityGroup>, WorldConst.EEEPEntityGroup>.Get();
				eEPProcessActionConfig.GetUsedGroups(list, m_FilterLogic.numFilters);
				foreach (WorldConst.EEEPEntityGroup item in list)
				{
					m_LimitedGroupIndicesForStart.Add((int)item);
				}
				AzurCollectionPool<List<WorldConst.EEEPEntityGroup>, WorldConst.EEEPEntityGroup>.Release(list);
				return;
			}
			num--;
		}
		m_LimitedGroupIndicesForStart = null;
	}

	private void OnFilterSuccess()
	{
		m_EntityHandler.RegisterCallbacksAndListeners();
		BindFilteredEntities();
		CreateProcess();
		StartProcessRunning();
	}

	private void BindFilteredEntities()
	{
		if (m_FilterLogic == null)
		{
			return;
		}
		List<int> entityIds = new List<int>();
		if (m_LimitedGroupIndicesForStart == null)
		{
			for (int i = 0; i < m_FilterLogic.numFilters; i++)
			{
				m_FilterLogic.QueryTargets(i, ref entityIds);
				m_EntityHandler.BindControlOnlyMonsters(entityIds);
			}
			return;
		}
		foreach (int item in m_LimitedGroupIndicesForStart)
		{
			m_FilterLogic.QueryTargets(item, ref entityIds);
			m_EntityHandler.BindControlOnlyMonsters(entityIds);
		}
	}

	private void StartProcessRunning()
	{
		m_ProcessStatus = EProcessStatus.Running;
		m_CurrentProcessIndex = m_StartStepIndex;
		ExecuteProcessList(m_StartStepIndex, isStart: true);
	}

	private void ProcessEnd()
	{
		m_EntityHandler.ClearEntityBindings();
		m_EntityHandler.UnregisterCallbacksAndListeners();
		m_ProcessStatus = EProcessStatus.End;
	}

	private void LoadAsset(int eepTempID)
	{
		string eEPTemplateAssetPath = EEPUtil.GetEEPTemplateAssetPath(eepTempID);
		m_ProcessConfigList.Clear();
		m_AssetOperation = AssetManager.Instance.LoadAssetSync<EEPProcessRunningConfig>(eEPTemplateAssetPath, EAssetOperationModule.World);
		EEPProcessRunningConfig asset = m_AssetOperation.GetAsset<EEPProcessRunningConfig>();
		if (asset != null && asset.processConfigList != null)
		{
			m_ProcessConfigList.AddRange(asset.processConfigList);
		}
		else
		{
			MJLog.LogError("EEPProcess LoadAsset配置为空, eepTempID: {0}, path: {1}", eepTempID, eEPTemplateAssetPath, ELogModule.EEP);
		}
	}

	private void SendServerStep(int step)
	{
		StoreManager.GetStore<EEPStore>().SendStep(GetEEPUniqueID(), (uint)step);
	}

	private void SendGetReward()
	{
		StoreManager.GetStore<EEPStore>().SendGetReward(GetEEPUniqueID());
	}

	public bool GetPoint(WorldConst.EEEPPoint pointID, out Vector3 point)
	{
		point = Vector3.zero;
		if ((int)pointID >= m_EepCreateData.pointList.Count)
		{
			return false;
		}
		point = m_EepCreateData.pointList.get_Item((int)pointID);
		return true;
	}

	public bool GetEntity(WorldConst.EEEPEntityGroup enemyGroup, ref List<int> entityIDList)
	{
		return m_FilterLogic.QueryTargets((int)enemyGroup, ref entityIDList);
	}
}
