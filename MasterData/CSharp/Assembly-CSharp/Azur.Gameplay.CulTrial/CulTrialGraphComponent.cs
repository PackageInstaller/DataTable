using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.CulTrial;

public class CulTrialGraphComponent : AzurUnitComponent
{
	private bool m_IsLoadBluePrint;

	private GraphOwnerSetParamData m_SetParamData;

	private GameObject m_GraphObject;

	private CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

	private CulTrialLevelUnit m_CulTrialLevelUnit => m_Target as CulTrialLevelUnit;

	private int m_GraphOwnerRid => m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid;

	private int m_WorldId => AzurWorld.Instance.CurWorldId;

	private GameObject GraphOwnerObject
	{
		get
		{
			if (m_GraphObject == null)
			{
				m_GraphObject = new GameObject("CulTrialGraph");
			}
			return m_GraphObject;
		}
	}

	protected override void OnCreate()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialSettle, OnCulTrialSettle);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialReconnect, OnCulTrialReconnect);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialRefreshBlackboard, OnCulTrialRefreshBlackboard);
	}

	protected override void OnDispose()
	{
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonEnd);
		}
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialSettle, OnCulTrialSettle);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialReconnect, OnCulTrialReconnect);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialRefreshBlackboard, OnCulTrialRefreshBlackboard);
		m_IsLoadBluePrint = false;
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GraphOwnerRid);
			m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid = 0;
		}
		if (m_GraphObject != null)
		{
			Object.DestroyImmediate(m_GraphObject);
		}
		m_GraphObject = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_GraphOwnerRid, deltaTime);
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		if (m_IsLoadBluePrint || m_GraphOwnerRid != 0)
		{
			return;
		}
		if (m_WorldId == 0)
		{
			MJLog.LogError("[养成试炼关卡][加载蓝图] worldId 为 0", ELogModule.CulTrial);
			return;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(m_WorldId);
		if (data == null)
		{
			MJLog.LogError("[养成试炼关卡][加载蓝图] sceneData 为 null", ELogModule.CulTrial);
			return;
		}
		if (!InitGraphData(data))
		{
			MJLog.LogError("[养成试炼关卡][加载蓝图] 初始化蓝图失败", ELogModule.CulTrial);
			return;
		}
		m_IsLoadBluePrint = true;
		CreateGraphOwner(data.blueprintId);
	}

	private bool InitGraphData(TDDungeonScene sceneData)
	{
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(sceneData.blueprintId);
		if (data == null)
		{
			return false;
		}
		m_SetParamData = default;
		m_SetParamData.floatParamDict = new Dictionary<string, float>();
		m_SetParamData.stringParamDict = new Dictionary<string, string>();
		m_SetParamData.intParamDict = new Dictionary<string, int>();
		m_SetParamData.boolParamDict = new Dictionary<string, bool>();
		SetGraphBoolParam(data, sceneData.boolParam, ref m_SetParamData.boolParamDict);
		SetGraphFloatParam(data, sceneData.param, ref m_SetParamData.floatParamDict);
		SetGraphIntParam(data, sceneData.intParam, ref m_SetParamData.intParamDict);
		SetGraphStringParam(data, sceneData.stringParam, ref m_SetParamData.stringParamDict);
		return true;
	}

	private bool SetGraphBoolParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, bool> boolParam, ref Dictionary<string, bool> saveBoolParam)
	{
		if (boolParam == null)
		{
			if (tdData.GetBoolParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetBoolParamCount(); i++)
				{
					KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(i);
					if (saveBoolParam.ContainsKey(boolParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖boolParam参数里key：{0}", boolParamListData.Key));
					}
					else
					{
						saveBoolParam.Add(boolParamListData.Key, boolParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, bool> item in boolParam)
			{
				if (saveBoolParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖boolParam参数里key：{0}", item.Key));
				}
				else
				{
					saveBoolParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphFloatParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, float> floatParam, ref Dictionary<string, float> saveFloatParam)
	{
		if (floatParam == null)
		{
			if (tdData.GetFloatParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetFloatParamCount(); i++)
				{
					KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
					if (saveFloatParam.ContainsKey(floatParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖FloatParam参数里key：{0}", floatParamListData.Key));
					}
					else
					{
						saveFloatParam.Add(floatParamListData.Key, floatParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, float> item in floatParam)
			{
				if (saveFloatParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖FloatParam参数里key：{0}", item.Key));
				}
				else
				{
					saveFloatParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphIntParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, int> intParam, ref Dictionary<string, int> saveIntParam)
	{
		if (intParam == null)
		{
			if (tdData.GetIntParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetIntParamCount(); i++)
				{
					KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(i);
					if (saveIntParam.ContainsKey(intParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖IntParam参数里key：{0}", intParamListData.Key));
					}
					else
					{
						saveIntParam.Add(intParamListData.Key, intParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, int> item in intParam)
			{
				if (saveIntParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖IntParam参数里key：{0}", item.Key));
				}
				else
				{
					saveIntParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphStringParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, string> stringParam, ref Dictionary<string, string> saveStringParam)
	{
		if (stringParam == null)
		{
			if (tdData.GetStringParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetStringParamCount(); i++)
				{
					KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(i);
					if (saveStringParam.ContainsKey(stringParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖StringParam参数里key：{0}", stringParamListData.Key));
					}
					else
					{
						saveStringParam.Add(stringParamListData.Key, stringParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, string> item in stringParam)
			{
				if (saveStringParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖StringParam参数里key：{0}", item.Key));
				}
				else
				{
					saveStringParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private void CreateGraphOwner(int blueId)
	{
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GraphOwnerRid);
			m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid = 0;
		}
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(blueId);
		azurFlowGraphOwnerCreateData.SetAttachObj(GraphOwnerObject);
		azurFlowGraphOwnerCreateData.SetFirstActivation(GraphOwner.FirstActivation.OnEnable);
		azurFlowGraphOwnerCreateData.SetAsyncLoad(load: false);
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
		m_CulTrialMgr.DispatchEvent(ECulTrialEvent.CulTrialGraphLoadEnd);
		OnGraphDeserialize();
		OnGraphInitSuccess();
	}

	private void OnGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(m_GraphOwnerRid, m_SetParamData);
	}

	private void OnGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_GraphOwnerRid);
		EGraphSendEventType eventType = ((m_CulTrialLevelUnit.culTrialLevelData.waves == 0) ? EGraphSendEventType.DungeonStart : EGraphSendEventType.DungeonReconnect);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, eventType);
	}

	private void OnCulTrialSettle(ECulTrialEvent ev, VarList args)
	{
		if (ev == ECulTrialEvent.CulTrialSettle)
		{
			if (args.GetInt(0) == 3)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonWin);
			}
			else
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonLose);
			}
		}
	}

	private void OnCulTrialReconnect(ECulTrialEvent ev, VarList args)
	{
		if (ev == ECulTrialEvent.CulTrialReconnect)
		{
			m_IsLoadBluePrint = false;
			if (m_GraphOwnerRid != 0)
			{
				AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GraphOwnerRid);
				m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid = 0;
			}
		}
	}

	private void OnCulTrialRefreshBlackboard(ECulTrialEvent ev, VarList args)
	{
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.RefreshBlackboardValue, args);
		}
	}
}
