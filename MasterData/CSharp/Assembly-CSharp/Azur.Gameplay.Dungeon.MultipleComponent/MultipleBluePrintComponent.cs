using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleBluePrintComponent : IDungeonComponent, IClass
{
	private int m_GraphOwnerRid;

	private int m_BlueprintId;

	private GraphOwnerSetParamData m_SetParamData;

	private GameObject m_GraphObject;

	private GameObject graphOwnerObject
	{
		get
		{
			if (m_GraphObject == null)
			{
				m_GraphObject = new GameObject("MultipleGraph");
			}
			return m_GraphObject;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleBluePrint;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		if (data is MultipleBluePrintExecuteData multipleBluePrintExecuteData)
		{
			LoadBluePrint(multipleBluePrintExecuteData.dungeonSceneId);
		}
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
		if (m_GraphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_GraphOwnerRid, deltaTime);
		}
	}

	public void Stop()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.DungeonSettle, OnDungeonSettle);
		if (m_GraphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_GraphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GraphOwnerRid);
		}
		m_GraphOwnerRid = 0;
		if (m_GraphObject != null)
		{
			Object.DestroyImmediate(m_GraphObject);
		}
		m_GraphObject = null;
		m_BlueprintId = 0;
		m_SetParamData = default;
	}

	private void LoadBluePrint(int dungeonSceneId)
	{
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(dungeonSceneId);
		if (!(data == null) && data.blueprintId != 0 && InitGraphData(data, data.blueprintId))
		{
			if (m_GraphOwnerRid != 0)
			{
				MJLog.LogError("[多人蓝图组件]同场景不应该同时加载多次蓝图！移除已加载的蓝图,已存在的蓝图rid:{0}", m_GraphOwnerRid, ELogModule.Dungeon);
				AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GraphOwnerRid);
				m_GraphOwnerRid = 0;
			}
			m_BlueprintId = data.blueprintId;
			CreateGraphOwner(m_BlueprintId);
		}
	}

	private bool InitGraphData(TDDungeonScene sceneCfg, int blueId)
	{
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueId);
		if (data == null)
		{
			return false;
		}
		m_SetParamData = default;
		m_SetParamData.boolParamDict = new Dictionary<string, bool>();
		m_SetParamData.floatParamDict = new Dictionary<string, float>();
		m_SetParamData.intParamDict = new Dictionary<string, int>();
		m_SetParamData.stringParamDict = new Dictionary<string, string>();
		SetGraphBoolParam(data, sceneCfg.boolParam, ref m_SetParamData.boolParamDict);
		SetGraphFloatParam(data, sceneCfg.param, ref m_SetParamData.floatParamDict);
		SetGraphIntParam(data, sceneCfg.intParam, ref m_SetParamData.intParamDict);
		SetGraphStringParam(data, sceneCfg.stringParam, ref m_SetParamData.stringParamDict);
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
						MJLog.LogError("具有相同的key在覆盖boolParam参数里key：{0}", boolParamListData.Key, ELogModule.Dungeon);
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
					MJLog.LogError("具有相同的key在覆盖boolParam参数里key：{0}", item.Key, ELogModule.Dungeon);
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
						MJLog.LogError("具有相同的key在覆盖FloatParam参数里key：{0}", floatParamListData.Key, ELogModule.Dungeon);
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
					MJLog.LogError("具有相同的key在覆盖FloatParam参数里key：{0}", item.Key, ELogModule.Dungeon);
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
						MJLog.LogError("具有相同的key在覆盖IntParam参数里key：{0}", intParamListData.Key, ELogModule.Dungeon);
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
					MJLog.LogError("具有相同的key在覆盖IntParam参数里key：{0}", item.Key, ELogModule.Dungeon);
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
						MJLog.LogError("具有相同的key在覆盖StringParam参数里key：{0}", stringParamListData.Key, ELogModule.Dungeon);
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
					MJLog.LogError("具有相同的key在覆盖StringParam参数里key：{0}", item.Key, ELogModule.Dungeon);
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
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(blueId);
		azurFlowGraphOwnerCreateData.SetDeserializeCallback(OnGraphDeserialize);
		azurFlowGraphOwnerCreateData.SetInitSuccessCallback(OnGraphInitSuccess);
		azurFlowGraphOwnerCreateData.SetAttachObj(graphOwnerObject);
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_GraphOwnerRid);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
	}

	private void OnGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(m_GraphOwnerRid, m_SetParamData);
	}

	private void OnGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_GraphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_GraphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_GraphOwnerRid);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.DungeonSettle, OnDungeonSettle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.DungeonSettle, OnDungeonSettle);
	}

	private void OnDungeonSettle(EWorldEvent ev, VarList data)
	{
		if (m_GraphOwnerRid != 0)
		{
			switch ((CampaignStatusType)data.GetInt(0))
			{
			case CampaignStatusType.CstWin:
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonWin);
				break;
			case CampaignStatusType.CstLose:
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.DungeonLose);
				break;
			}
		}
	}

	private void OnCreateWorldMapByTags(EGraphSendEventType type, VarList args)
	{
		AzurWorld.MultipleDungeonMgr.CreateWorldMapByTag(args?.GetObject(0) as List<int>);
	}

	public void UpdateBlackboardValue(VarList data)
	{
		if (m_GraphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_GraphOwnerRid, EGraphSendEventType.RefreshBlackboardValue, data);
		}
	}
}
