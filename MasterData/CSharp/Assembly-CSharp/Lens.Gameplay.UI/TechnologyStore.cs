using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Lens.Gameplay.UI;

public class TechnologyStore : BaseStore
{
	private const string LuaEventRefresh = "refresh";

	private bool _hasInited;

	private Dictionary<int, TechnologyTypeInfoData> m_typeData;

	private Dictionary<int, TechnologyData> m_techData;

	private TechnologyCommonInfoData m_commonData;

	private HashSet<int> m_techRedDirtySet;

	private Dictionary<string, int> RDName2TechTreeId;

	private const int TechTplIdLevelFactor = 100;

	private const int HomeUnlockBuilding = 2;

	private const int HomeUnlockTechnology = 4;

	private Dictionary<int, int> m_techTplIdMap;

	private Dictionary<int, int> m_techMaxLevelByTreeId;

	private Dictionary<int, int> m_maxLevelByCategory;

	private Dictionary<int, int> m_belongLevel1IdByTreeId;

	public int TechnologyPoint => m_commonData.point;

	private void TryInitTechnologyDataDic()
	{
		if (_hasInited)
		{
			return;
		}
		_hasInited = true;
		RDName2TechTreeId.Clear();
		m_techData.Clear();
		RedDotNode redDotNode = AzurWorld.RedDotMgr.RegistRedDot("HomeTechnology");
		redDotNode.BindSystemId(702);
		int key;
		foreach (KeyValuePair<int, TDHomeTechnologyType> item in TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance())
		{
			item.Deconstruct(out key, out var value);
			TDHomeTechnologyType tDHomeTechnologyType = value;
			int categroy = tDHomeTechnologyType.categroy;
			AzurWorld.RedDotMgr.RegistRedDot(StringTool.Format("HomeTechnologyType_{0}", categroy), redDotNode);
			TechnologyTypeInfoData technologyTypeInfoData = new TechnologyTypeInfoData
			{
				type = categroy
			};
			technologyTypeInfoData.list.Clear();
			m_typeData.set_Item(categroy, technologyTypeInfoData);
		}
		foreach (KeyValuePair<int, TDHomeTechnologyTree> item2 in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			item2.Deconstruct(out key, out var value2);
			int num = key;
			TDHomeTechnologyTree tDHomeTechnologyTree = value2;
			if (!m_techData.ContainsKey(num))
			{
				TechnologyTypeInfoData technologyTypeInfoData2 = m_typeData.get_Item(tDHomeTechnologyTree.category);
				RedDotNode redDotNode2 = AzurWorld.RedDotMgr.RegistRedDot(StringTool.Format("HomeTechnologyTreeNode_{0}", num), AzurWorld.RedDotMgr.GetRedDot(StringTool.Format("HomeTechnologyType_{0}", tDHomeTechnologyTree.category)), null, isRefresh: true);
				RDName2TechTreeId.Add(redDotNode2.name, num);
				TechnologyData technologyData = new TechnologyData
				{
					subType = num,
					subLevel = 0,
					lastTime = 0L,
					maxSubLevel = getCurTechnologyMaxLevelById(num),
					isOpened = false
				};
				technologyTypeInfoData2.list.Add(technologyData);
				m_techData.set_Item(technologyData.subType, technologyData);
			}
		}
	}

	[Obsolete("目前用不到，回包不处理")]
	public void req_homeTechnologyTypeInfo(int type)
	{
		CSTechnologyTypeInfo cSTechnologyTypeInfo = ProtoFactory.Get<CSTechnologyTypeInfo>();
		cSTechnologyTypeInfo.type = (uint)type;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeTechnologyTypeInfo, cSTechnologyTypeInfo, (int errorCode, object msgData) =>
		{
		});
	}

	public void req_homeTechnologyLevelUp(int type, int subType, Action callback)
	{
		CSTechnologyLevelUp cSTechnologyLevelUp = ProtoFactory.Get<CSTechnologyLevelUp>();
		cSTechnologyLevelUp.type = (uint)type;
		cSTechnologyLevelUp.subType = (uint)subType;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeTechnologyLevelUp, cSTechnologyLevelUp, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
				MarkRedDirtyByType(type);
			}
		});
	}

	public void ReqTechnologyFirstOpen(int treeId, Action callback = null)
	{
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(treeId);
		CSTechnologyFirstOpen cSTechnologyFirstOpen = ProtoFactory.Get<CSTechnologyFirstOpen>();
		cSTechnologyFirstOpen.type = (uint)data.category;
		cSTechnologyFirstOpen.subType = (uint)treeId;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeTechnologyFirstOpen, cSTechnologyFirstOpen, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public bool RspSyncTechnologyTypeInfo(SCTechnologyTypeSync data)
	{
		if (data == null || data.info == null)
		{
			return false;
		}
		bool flag = ApplyTechnologyInfoFromProto(data.info, (int)data.syncType);
		if (flag)
		{
			EventAdapter<ETechnologyEvent>.instance.DispatchEvent(ETechnologyEvent.SyncTechInfo);
			CallLuaEvent("refresh");
		}
		return flag;
	}

	public bool RspSyncTechnologyInfo(TechnologyTypeList data)
	{
		if (data == null)
		{
			return false;
		}
		m_commonData.point = (int)data.point;
		EventAdapter<ETechnologyEvent>.instance.DispatchEvent(ETechnologyEvent.SyncTechPoint);
		if (data.lists != null && (data.lists.Count > 0 || m_techData.Count == 0))
		{
			_hasInited = true;
			RDName2TechTreeId.Clear();
			m_techData.Clear();
			RedDotNode redDotNode = AzurWorld.RedDotMgr.RegistRedDot("HomeTechnology");
			redDotNode.BindSystemId(702);
			int key;
			foreach (KeyValuePair<int, TDHomeTechnologyType> item in TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance())
			{
				item.Deconstruct(out key, out var value);
				TDHomeTechnologyType tDHomeTechnologyType = value;
				int categroy = tDHomeTechnologyType.categroy;
				AzurWorld.RedDotMgr.RegistRedDot(StringTool.Format("HomeTechnologyType_{0}", categroy), redDotNode);
				TechnologyTypeInfoData technologyTypeInfoData = new TechnologyTypeInfoData
				{
					type = categroy
				};
				technologyTypeInfoData.list.Clear();
				m_typeData.set_Item(categroy, technologyTypeInfoData);
			}
			for (int i = 0; i < data.lists.Count; i++)
			{
				TechnologyTypeInfo technologyTypeInfo = data.lists.get_Item(i);
				if (!m_typeData.TryGetValue((int)technologyTypeInfo.type, out var value2))
				{
					continue;
				}
				for (int j = 0; j < technologyTypeInfo.lists.Count; j++)
				{
					Technology technology = technologyTypeInfo.lists.get_Item(j);
					if (technology != null)
					{
						TechnologyData technologyData = new TechnologyData
						{
							subType = (int)technology.subType,
							subLevel = (int)technology.subLevel,
							lastTime = technology.lastTime,
							maxSubLevel = (int)technology.maxSubLevel,
							isOpened = technology.isOpened
						};
						value2.list.Add(technologyData);
						RedDotNode redDotNode2 = AzurWorld.RedDotMgr.RegistRedDot(StringTool.Format("HomeTechnologyTreeNode_{0}", technologyData.subType), AzurWorld.RedDotMgr.GetRedDot(StringTool.Format("HomeTechnologyType_{0}", technologyTypeInfo.type)), null, isRefresh: true);
						RDName2TechTreeId.Add(redDotNode2.name, technologyData.subType);
						m_techData.set_Item(technologyData.subType, technologyData);
					}
				}
			}
			foreach (KeyValuePair<int, TDHomeTechnologyTree> item2 in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
			{
				item2.Deconstruct(out key, out var value3);
				int num = key;
				TDHomeTechnologyTree tDHomeTechnologyTree = value3;
				if (!m_techData.ContainsKey(num))
				{
					TechnologyTypeInfoData technologyTypeInfoData2 = m_typeData.get_Item(tDHomeTechnologyTree.category);
					RedDotNode redDotNode3 = AzurWorld.RedDotMgr.RegistRedDot(StringTool.Format("HomeTechnologyTreeNode_{0}", num), AzurWorld.RedDotMgr.GetRedDot(StringTool.Format("HomeTechnologyType_{0}", tDHomeTechnologyTree.category)), null, isRefresh: true);
					RDName2TechTreeId.Add(redDotNode3.name, num);
					TechnologyData technologyData2 = new TechnologyData
					{
						subType = num,
						subLevel = 0,
						lastTime = 0L,
						maxSubLevel = getCurTechnologyMaxLevelById(num),
						isOpened = false
					};
					technologyTypeInfoData2.list.Add(technologyData2);
					m_techData.set_Item(technologyData2.subType, technologyData2);
				}
			}
		}
		MarkRedDirtyAll();
		EventAdapter<ETechnologyEvent>.instance.DispatchEvent(ETechnologyEvent.SyncTechInfo);
		CallLuaEvent("refresh");
		return true;
	}

	private bool ApplyTechnologyInfoFromProto(TechnologyTypeList info, int syncType)
	{
		if (info == null)
		{
			return false;
		}
		int num = 0;
		if (syncType == 1)
		{
			num = (int)info.point - m_commonData.point;
			m_commonData.point = (int)info.point;
			EventAdapter<ETechnologyEvent>.instance.DispatchEvent(ETechnologyEvent.SyncTechPoint);
		}
		if (info.lists != null)
		{
			foreach (TechnologyTypeInfo list in info.lists)
			{
				UpdateTechListDelta((int)list.type, list.lists);
			}
			if (num != 0)
			{
				MarkRedDirtyAll();
			}
			return true;
		}
		return false;
	}

	private void UpdateTechListDelta(int type, List<Technology> listTech)
	{
		TryInitTechnologyDataDic();
		if (!m_typeData.TryGetValue(type, out var value))
		{
			MJLog.LogError("UpdateTechListDelta type not found {0}", type, ELogModule.Home);
			return;
		}
		foreach (Technology item in listTech)
		{
			if (item != null)
			{
				TechnologyData technologyData = new TechnologyData
				{
					subType = (int)item.subType,
					subLevel = (int)item.subLevel,
					lastTime = item.lastTime,
					maxSubLevel = (int)item.maxSubLevel,
					isOpened = item.isOpened
				};
				UpdateOrInsertTech(value, technologyData);
				m_techData.set_Item(technologyData.subType, technologyData);
				MarkRedDirtyById(technologyData.subType);
			}
		}
	}

	private void UpdateOrInsertTech(TechnologyTypeInfoData typeInfo, TechnologyData tech)
	{
		bool flag = false;
		for (int i = 0; i < typeInfo.list.Count; i++)
		{
			if (typeInfo.list.get_Item(i).subType == tech.subType)
			{
				typeInfo.list.set_Item(i, tech);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			typeInfo.list.Add(tech);
			m_techData.set_Item(tech.subType, tech);
		}
	}

	internal void CallLuaEvent(string eventName)
	{
		LuaTable l_TechnologyStore = LuaShitManager.L_TechnologyStore;
		if (l_TechnologyStore != null && !string.IsNullOrEmpty(eventName))
		{
			l_TechnologyStore.DoAction("call", eventName);
		}
	}

	private void OnSystemUnlockInit(ESystemUnlockEvent id, VarList args)
	{
		AzurWorld.RedDotMgr.MarkDirty("HomeTechnology");
	}

	private void OnSystemUnlock(ESystemUnlockEvent id, VarList args)
	{
		if (args != null && args.count > 0 && args.GetInt(0) == 702)
		{
			AzurWorld.RedDotMgr.MarkDirty("HomeTechnology");
		}
	}

	public TechnologyTypeInfoData getTechTypeInfo(int techType)
	{
		if (m_typeData == null)
		{
			return null;
		}
		m_typeData.TryGetValue(techType, out var value);
		return value;
	}

	public int getTechTypeSubCnt(int techType, int tabId)
	{
		TechnologyTypeInfoData techTypeInfo = getTechTypeInfo(techType);
		if (techTypeInfo == null || techTypeInfo.list == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < techTypeInfo.list.Count; i++)
		{
			TechnologyData technologyData = techTypeInfo.list.get_Item(i);
			if (TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(technologyData.subType).category == tabId)
			{
				num += technologyData.subLevel;
			}
		}
		return num;
	}

	public List<KeyValuePair<int, TechnologyTypeInfoData>> getAllTechnology()
	{
		if (m_typeData == null || m_typeData.Count == 0)
		{
			return new List<KeyValuePair<int, TechnologyTypeInfoData>>();
		}
		return new List<KeyValuePair<int, TechnologyTypeInfoData>>(m_typeData);
	}

	public bool isTechnologyUnlock(int techTreeId)
	{
		if (m_techData != null)
		{
			return m_techData.ContainsKey(techTreeId);
		}
		return false;
	}

	public TechnologyData getTechnologyInfo(int techTreeId)
	{
		if (m_techData == null)
		{
			return null;
		}
		if (!m_techData.TryGetValue(techTreeId, out var value))
		{
			TechnologyTypeInfoData techTypeInfo = getTechTypeInfo(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId).category);
			if (techTypeInfo != null)
			{
				value = new TechnologyData
				{
					subType = techTreeId,
					subLevel = 0,
					lastTime = 0L,
					maxSubLevel = getCurTechnologyMaxLevelById(techTreeId),
					isOpened = false
				};
				UpdateOrInsertTech(techTypeInfo, value);
			}
		}
		return value;
	}

	public TechnologyNodeStatus GetTechnologyNodeStatus(int techTreeId)
	{
		TechnologyData technologyInfo = getTechnologyInfo(techTreeId);
		if (technologyInfo == null)
		{
			return TechnologyNodeStatus.Locked;
		}
		if (technologyInfo.status != TechnologyNodeStatus.None && !m_techRedDirtySet.Contains(techTreeId))
		{
			return technologyInfo.status;
		}
		m_techRedDirtySet.Remove(techTreeId);
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		if (data.isAutoUnlock == 1 && !technologyInfo.isOpened)
		{
			technologyInfo.status = TechnologyNodeStatus.Locked;
			return technologyInfo.status;
		}
		if (technologyInfo.subLevel == technologyInfo.maxSubLevel)
		{
			technologyInfo.status = TechnologyNodeStatus.MaxLevel;
		}
		else if (technologyInfo.subLevel > 0 && technologyInfo.subLevel < technologyInfo.maxSubLevel)
		{
			technologyInfo.status = TechnologyNodeStatus.CanUpgrade;
		}
		else
		{
			TDHomeTechnology data2 = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(GetTechnologyTplId(techTreeId, 1));
			if (AzurWorld.ConditionMgr.CheckCond(data2.unlockCondi1))
			{
				if (data.pretechnologyTypeId != null)
				{
					foreach (int item in data.pretechnologyTypeId)
					{
						TechnologyData technologyInfo2 = getTechnologyInfo(item);
						if (technologyInfo2.subLevel == 0 || (!technologyInfo2.isOpened && technologyInfo2.treeTpl.isAutoUnlock == 1))
						{
							technologyInfo.status = TechnologyNodeStatus.Locked;
							return TechnologyNodeStatus.Locked;
						}
					}
				}
				technologyInfo.status = TechnologyNodeStatus.Activatable;
			}
			else
			{
				technologyInfo.status = TechnologyNodeStatus.Locked;
			}
		}
		return technologyInfo.status;
	}

	public int getCurTechnologyLevelById(int techTreeId)
	{
		return getTechnologyInfo(techTreeId)?.subLevel ?? 0;
	}

	public int getCurTechnologyMaxLevelById(int techTreeId)
	{
		InitTechnologyTplIdMap();
		m_techMaxLevelByTreeId.TryGetValue(techTreeId, out var value);
		return value;
	}

	public bool getCurTechnologyFirstOpenById(int techTreeId)
	{
		return getTechnologyInfo(techTreeId)?.isOpened ?? false;
	}

	public List<int> getAllCurTechnologyList()
	{
		List<int> list = new List<int>();
		if (m_techData != null)
		{
			foreach (KeyValuePair<int, TechnologyData> techDatum in m_techData)
			{
				TechnologyData value = techDatum.Value;
				if (value.subLevel > 0)
				{
					int technologyTplId = GetTechnologyTplId(value.subType, value.subLevel);
					if (technologyTplId > 0)
					{
						list.Add(technologyTplId);
					}
				}
			}
		}
		return list;
	}

	public List<int> getAllCurTechnologyListByType(int type)
	{
		List<int> list = new List<int>();
		TechnologyTypeInfoData techTypeInfo = getTechTypeInfo(type);
		if (techTypeInfo != null && techTypeInfo.list != null)
		{
			for (int i = 0; i < techTypeInfo.list.Count; i++)
			{
				TechnologyData technologyData = techTypeInfo.list.get_Item(i);
				if (technologyData.subLevel > 0)
				{
					int technologyTplId = GetTechnologyTplId(technologyData.subType, technologyData.subLevel);
					if (technologyTplId > 0)
					{
						list.Add(technologyTplId);
					}
				}
			}
		}
		return list;
	}

	public List<int> getTechnologyTypeRedList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDHomeTechnologyTree> item in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			TDHomeTechnologyTree value = item.Value;
			int category = value.category;
			if (!hashSet.Contains(category) && GetTechnologyRedByTreeId(value.id))
			{
				hashSet.Add(category);
			}
		}
		return new List<int>(hashSet);
	}

	public bool GetTechnologyRedByTreeId(int treeId)
	{
		int curTechnologyLevelById = getCurTechnologyLevelById(treeId);
		int technologyTplId = GetTechnologyTplId(treeId, curTechnologyLevelById);
		if (technologyTplId <= 0)
		{
			return false;
		}
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(treeId);
		TDHomeTechnology data2 = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId);
		if (data2 == null)
		{
			return false;
		}
		if (data.isAutoUnlock == 1)
		{
			if (curTechnologyLevelById > 0 && !getCurTechnologyFirstOpenById(treeId))
			{
				return true;
			}
		}
		else
		{
			TechnologyNodeStatus technologyNodeStatus = GetTechnologyNodeStatus(treeId);
			int curTechnologyMaxLevelById = getCurTechnologyMaxLevelById(treeId);
			if ((technologyNodeStatus == TechnologyNodeStatus.Activatable || technologyNodeStatus == TechnologyNodeStatus.CanUpgrade) && curTechnologyLevelById < curTechnologyMaxLevelById)
			{
				int point = data2.point;
				if (m_commonData.point >= point)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int GetValidActivatedTechnologyNumByType(int type)
	{
		int num = 0;
		TechnologyTypeInfoData techTypeInfo = getTechTypeInfo(type);
		if (techTypeInfo != null && techTypeInfo.list != null)
		{
			for (int i = 0; i < techTypeInfo.list.Count; i++)
			{
				TechnologyData technologyData = techTypeInfo.list.get_Item(i);
				if (technologyData.subLevel <= 0)
				{
					continue;
				}
				int technologyTplId = GetTechnologyTplId(technologyData.subType, technologyData.subLevel);
				if (technologyTplId <= 0)
				{
					continue;
				}
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId);
				List<int> newTechnologyProduct = data.newTechnologyProduct;
				if (newTechnologyProduct == null || newTechnologyProduct.Count <= 0)
				{
					List<int> buffId = data.buffId;
					if (buffId == null || buffId.Count <= 0)
					{
						continue;
					}
				}
				num++;
			}
		}
		return num;
	}

	public int GetTechnologyNodeNumByType(int type)
	{
		int num = 0;
		TechnologyTypeInfoData techTypeInfo = getTechTypeInfo(type);
		if (techTypeInfo != null && techTypeInfo.list != null)
		{
			for (int i = 0; i < techTypeInfo.list.Count; i++)
			{
				TechnologyData technologyData = techTypeInfo.list.get_Item(i);
				int technologyTplId = GetTechnologyTplId(technologyData.subType, technologyData.subLevel);
				if (technologyTplId <= 0)
				{
					continue;
				}
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId);
				List<int> newTechnologyProduct = data.newTechnologyProduct;
				if (newTechnologyProduct == null || newTechnologyProduct.Count <= 0)
				{
					List<int> buffId = data.buffId;
					if (buffId == null || buffId.Count <= 0)
					{
						continue;
					}
				}
				num++;
			}
		}
		return num;
	}

	public bool IsTechnolotyUnlock()
	{
		return StoreManager.GetStore<SystemUnlockStore>()?.GetSystemIsOpen(702) ?? false;
	}

	public bool CheckTechnologyRed(RedDotNode node)
	{
		if (!IsTechnolotyUnlock())
		{
			return false;
		}
		if (!RDName2TechTreeId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		return GetTechnologyRedByTreeId(value);
	}

	public void MarkRedDirtyById(int techTreeId)
	{
		m_techRedDirtySet.Add(techTreeId);
		foreach (int item in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId).posttechnologyTypeId)
		{
			m_techRedDirtySet.Add(item);
		}
		RefreshTechnologyRedDotStates();
	}

	public void MarkRedDirtyByType(int techType)
	{
		foreach (var (item, tDHomeTechnologyTree2) in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			if (tDHomeTechnologyTree2.category == techType)
			{
				m_techRedDirtySet.Add(item);
			}
		}
		RefreshTechnologyRedDotStates();
	}

	public void MarkRedDirtyAll()
	{
		foreach (var (item, _) in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			m_techRedDirtySet.Add(item);
		}
		RefreshTechnologyRedDotStates();
	}

	private void RefreshTechnologyRedDotStates()
	{
		RedDotManager redDotMgr = AzurWorld.RedDotMgr;
		if (redDotMgr == null)
		{
			return;
		}
		foreach (var (num2, _) in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			string name = $"HomeTechnologyTreeNode_{num2}";
			redDotMgr.ForceSetRedDotState(name, GetTechnologyRedByTreeId(num2));
		}
	}

	public void showPointRewardTip(int addNum)
	{
		if (addNum > 0)
		{
			List<WorldRewardData> tempDropRewardList = DataConst.tempDropRewardList;
			tempDropRewardList.Clear();
			tempDropRewardList.Add(new WorldRewardData
			{
				itemType = 10,
				itemId = 205,
				itemNum = addNum
			});
			WorldAdapter.ShowCommonRewards(tempDropRewardList, 0);
		}
	}

	public static TechnologyStore GetStore()
	{
		return StoreManager.GetStore<TechnologyStore>();
	}

	public override void Initialize()
	{
		if (m_typeData == null)
		{
			m_typeData = new Dictionary<int, TechnologyTypeInfoData>();
		}
		if (m_techData == null)
		{
			m_techData = new Dictionary<int, TechnologyData>();
		}
		if (m_commonData == null)
		{
			m_commonData = new TechnologyCommonInfoData();
		}
		if (m_techRedDirtySet == null)
		{
			m_techRedDirtySet = new HashSet<int>();
		}
		if (m_techTplIdMap == null)
		{
			m_techTplIdMap = new Dictionary<int, int>();
		}
		if (m_techMaxLevelByTreeId == null)
		{
			m_techMaxLevelByTreeId = new Dictionary<int, int>();
		}
		if (m_maxLevelByCategory == null)
		{
			m_maxLevelByCategory = new Dictionary<int, int>();
		}
		if (m_belongLevel1IdByTreeId == null)
		{
			m_belongLevel1IdByTreeId = new Dictionary<int, int>();
		}
		if (RDName2TechTreeId == null)
		{
			RDName2TechTreeId = new Dictionary<string, int>();
		}
		InitTechnologyTplIdMap();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, onEvent_playerLevelUp);
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, OnSystemUnlock);
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.InitSystem, OnSystemUnlockInit);
	}

	public override void Clear()
	{
		m_typeData?.Clear();
		m_techData?.Clear();
		m_techTplIdMap?.Clear();
		m_techMaxLevelByTreeId?.Clear();
		m_maxLevelByCategory?.Clear();
		RDName2TechTreeId?.Clear();
		m_techRedDirtySet?.Clear();
		m_belongLevel1IdByTreeId?.Clear();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, onEvent_playerLevelUp);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, OnSystemUnlock);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.InitSystem, OnSystemUnlockInit);
		_hasInited = false;
	}

	private void onEvent_playerLevelUp(EPlayerEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		if (num == level)
		{
			return;
		}
		foreach (var (techType, _) in TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance())
		{
			MarkRedDirtyByType(techType);
		}
	}

	public int technologyTreeId2TechnologyId(int treeId)
	{
		return treeId * 100 + 1;
	}

	public int technologyId2TechnologyTreeId(int id)
	{
		return TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(id).type;
	}

	private void ShowHomeContentUnlock(int typeValue)
	{
		if (typeValue > 0)
		{
			SCHomeUnlockInfo sCHomeUnlockInfo = ProtoFactory.Get<SCHomeUnlockInfo>();
			sCHomeUnlockInfo.type = (uint)typeValue;
			AzurWorld.FlymsgManager.Enqueue("homeContentUnlock_flyMsg", sCHomeUnlockInfo);
		}
	}

	private int GetUnlockLevel(List<List<int>> tier)
	{
		if (tier == null)
		{
			return 0;
		}
		if (tier.Count == 0 || tier.get_Item(0) == null || tier.get_Item(0).Count < 2)
		{
			return 0;
		}
		return tier.get_Item(0).get_Item(1);
	}

	public int GetTechnologyTplId(int treeId, int level)
	{
		int num = ((level <= 0) ? 1 : level);
		int key = treeId * 100 + num;
		if (m_techTplIdMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return 0;
	}

	public int GetLevel1NodeId(int treeId)
	{
		InitTechnologyTplIdMap();
		return m_belongLevel1IdByTreeId.get_Item(treeId);
	}

	public bool IsLevel1NodeEnable(int treeId)
	{
		int level1NodeId = GetLevel1NodeId(treeId);
		return getTechnologyInfo(level1NodeId).subLevel > 0;
	}

	public bool IsProductUnlockable(int productId)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(702))
		{
			return false;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		List<List<int>> retList = AzurCollectionPool<List<List<int>>, List<int>>.Get();
		TDProductsTable.GetUnlockCondition(data).ToListList(ref retList);
		List<int> list = null;
		for (int i = 0; i < retList.Count; i++)
		{
			List<int> list2 = retList.get_Item(i);
			if (list2.get_Item(0) == 11012)
			{
				list = list2;
				break;
			}
		}
		if (list == null)
		{
			return false;
		}
		TechnologyData technologyInfo = getTechnologyInfo(list.get_Item(1));
		if (technologyInfo == null)
		{
			return false;
		}
		if (technologyInfo.subLevel == 0)
		{
			bool result = true;
			for (int j = 0; j < technologyInfo.treeTpl.pretechnologyTypeId.Count; j++)
			{
				int techTreeId = technologyInfo.treeTpl.pretechnologyTypeId.get_Item(j);
				if (getCurTechnologyLevelById(techTreeId) == 0)
				{
					result = false;
					break;
				}
			}
			return result;
		}
		return false;
	}

	private void InitTechnologyTplIdMap()
	{
		if (m_techTplIdMap.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDHomeTechnology> item in TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance())
		{
			TDHomeTechnology value = item.Value;
			int key = value.type * 100 + value.level;
			if (!m_techTplIdMap.ContainsKey(key))
			{
				m_techTplIdMap.Add(key, value.id);
			}
			if (!m_techMaxLevelByTreeId.TryGetValue(value.type, out var value2))
			{
				m_techMaxLevelByTreeId.Add(value.type, value.level);
			}
			m_techMaxLevelByTreeId.set_Item(value.type, Math.Max(value2, value.level));
		}
		foreach (KeyValuePair<int, TDHomeTechnologyTree> item2 in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			int value3 = FindLevel1NodeId(item2.Key);
			m_belongLevel1IdByTreeId.set_Item(item2.Key, value3);
		}
	}

	private int FindLevel1NodeId(int treeId)
	{
		if (treeId == 0)
		{
			return 0;
		}
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(treeId);
		if (data.nodeType == 1)
		{
			return data.id;
		}
		if (data.pretechnologyTypeId.Count == 0)
		{
			return 0;
		}
		return FindLevel1NodeId(data.pretechnologyTypeId.get_Item(0));
	}
}
