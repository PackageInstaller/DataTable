using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Abyss;

public class AbyssGraphComponent : AzurUnitComponent
{
	private bool m_IsLoadBluePrint;

	private GraphOwnerSetParamData m_setParamData;

	private GameObject m_graphObject;

	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	private AbyssLevelUnit m_AbyssLevelUnit => m_Target as AbyssLevelUnit;

	private int m_graphOwnerRid => m_AbyssLevelUnit.abyssLevelData.graphOwnerRid;

	private int m_worldId => AzurWorld.Instance.CurWorldId;

	private int m_dungeonId => m_AbyssLevelUnit.abyssLevelData.dungeonId;

	private GameObject getGraphOwnerObject
	{
		get
		{
			if (m_graphObject == null)
			{
				m_graphObject = new GameObject("AbyssGraph");
			}
			return m_graphObject;
		}
	}

	protected override void OnCreate()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssSettle, OnAbyssSettle);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssRefreshBlackboard, OnAbyssRefreshBlackboard);
	}

	protected override void OnDispose()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssSettle, OnAbyssSettle);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssRefreshBlackboard, OnAbyssRefreshBlackboard);
		m_IsLoadBluePrint = false;
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_graphOwnerRid);
			m_AbyssLevelUnit.abyssLevelData.graphOwnerRid = 0;
		}
		if (m_graphObject != null)
		{
			Object.DestroyImmediate(m_graphObject);
		}
		m_graphObject = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_graphOwnerRid, deltaTime);
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		if (m_IsLoadBluePrint || m_graphOwnerRid != 0)
		{
			return;
		}
		if (m_worldId == 0)
		{
			MJLog.LogError("[深渊关卡][加载蓝图] worldId 为 0", ELogModule.Abyss);
			return;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(m_worldId);
		if (data == null)
		{
			MJLog.LogError("[深渊关卡][加载蓝图] sceneData 为 null", ELogModule.Abyss);
			return;
		}
		if (!InitGraphData(data))
		{
			MJLog.LogError("[深渊关卡][加载蓝图] 初始化蓝图失败", ELogModule.Abyss);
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
		m_setParamData = default;
		m_setParamData.floatParamDict = new Dictionary<string, float>();
		m_setParamData.stringParamDict = new Dictionary<string, string>();
		m_setParamData.intParamDict = new Dictionary<string, int>();
		m_setParamData.boolParamDict = new Dictionary<string, bool>();
		SetGraphBoolParam(data, sceneData.boolParam, ref m_setParamData.boolParamDict);
		SetGraphFloatParam(data, sceneData.param, ref m_setParamData.floatParamDict);
		SetGraphIntParam(data, sceneData.intParam, ref m_setParamData.intParamDict);
		SetGraphStringParam(data, sceneData.stringParam, ref m_setParamData.stringParamDict);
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
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_graphOwnerRid);
			m_AbyssLevelUnit.abyssLevelData.graphOwnerRid = 0;
		}
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(blueId);
		azurFlowGraphOwnerCreateData.SetAttachObj(getGraphOwnerObject);
		azurFlowGraphOwnerCreateData.SetFirstActivation(GraphOwner.FirstActivation.OnEnable);
		azurFlowGraphOwnerCreateData.SetAsyncLoad(load: false);
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_AbyssLevelUnit.abyssLevelData.graphOwnerRid);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
		m_AbyssMgr.DispatchEvent(EAbyssEvent.AbyssGraphLoadEnd);
		OnGraphDeserialize();
		OnGraphInitSuccess();
	}

	private void OnGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(m_graphOwnerRid, m_setParamData);
	}

	private void OnGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_graphOwnerRid);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonStart);
		NetManager.SendMessage(CSProtoIDType.CSProtoStartDungeonClientOk);
		(AzurWorld.proxyCenter.curProxy as AbyssProxy)?.OnDungeonClientReadySent();
	}

	private void OnAbyssSettle(EAbyssEvent ev, VarList args)
	{
		if (args.GetInt(0) == 3)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonWin);
		}
		else
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonLose);
		}
	}

	private void OnAbyssRefreshBlackboard(EAbyssEvent ev, VarList args)
	{
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.RefreshBlackboardValue, args);
		}
	}
}
