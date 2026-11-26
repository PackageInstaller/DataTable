using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility;

public class EntityTagAbilitySystem : ISystem, IClass, ITransmit, IUpdate, ITagAbilityOperationCallback
{
	public struct ModuleTagAbilityData
	{
		public Dictionary<string, int> abilityRidToPathDict;

		public bool AddValue(string path, int abilityRid, out int oldAbilityRid)
		{
			if (abilityRidToPathDict.TryGetValue(path, out oldAbilityRid))
			{
				abilityRidToPathDict.set_Item(path, abilityRid);
				return false;
			}
			abilityRidToPathDict.set_Item(path, abilityRid);
			return true;
		}

		public bool CheckTagAbilityPath(string abilityPath, out int abilityRid)
		{
			return abilityRidToPathDict.TryGetValue(abilityPath, out abilityRid);
		}

		public bool CheckTagAbilityRid(int abilityRid)
		{
			return abilityRidToPathDict.ContainsValue(abilityRid);
		}

		public bool RemoveToTagAbilityRid(int abilityRid)
		{
			foreach (KeyValuePair<string, int> item in abilityRidToPathDict)
			{
				if (item.Value == abilityRid)
				{
					abilityRidToPathDict.Remove(item.Key);
					return true;
				}
			}
			return false;
		}

		public bool RemoveToTagAbilityPath(string path)
		{
			return abilityRidToPathDict.Remove(path);
		}

		public bool GetAbilityRidToPath(string path, out int abilityRid)
		{
			return abilityRidToPathDict.TryGetValue(path, out abilityRid);
		}

		public bool ClearAbilityRid()
		{
			abilityRidToPathDict.Clear();
			return true;
		}
	}

	private struct ReleasingTagAbility
	{
		public int moduleRid;

		public ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module;

		public bool CheckModuleRid(int moduleRid)
		{
			return moduleRid == this.moduleRid;
		}

		public bool CheckModuleName(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
		{
			return module == this.module;
		}
	}

	private EntityHandle m_entityHandle;

	private Dictionary<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> m_moduleTagAbilityMap = new Dictionary<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>>();

	private Dictionary<int, ReleasingTagAbility> m_addingTagAbility = new Dictionary<int, ReleasingTagAbility>();

	private TagAbilityOperation m_tagAbilityOperation;

	private ITagAbilityManager m_tagAbilityManager;

	private ITagAbilityManager getTagAbilityManager
	{
		get
		{
			if (m_tagAbilityManager == null)
			{
				m_tagAbilityManager = AzurWorld.AbsMgr;
			}
			return m_tagAbilityManager;
		}
	}

	public string className { get; set; } = "EntityTagAbilitySystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	private bool CreateAbility(string abilityPath, out int abilityRid)
	{
		CreateAbilityData data = new CreateAbilityData
		{
			abilityPath = abilityPath,
			sourceRid = m_entityHandle.entity.data.entityId,
			targetRid = m_entityHandle.entity.data.entityId
		};
		return getTagAbilityManager.CreateAbility(data, out abilityRid);
	}

	private bool ReleaseTagAbility(int abilityRid)
	{
		if (m_tagAbilityOperation == null)
		{
			return false;
		}
		return m_tagAbilityOperation.SourceReleaseTagAbility(abilityRid);
	}

	private bool RemoveTagAbility(int abilityRid)
	{
		if (m_tagAbilityOperation == null)
		{
			return false;
		}
		return m_tagAbilityOperation.TargetRemoveTagAbility(abilityRid);
	}

	public bool AddTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData((int)module);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return AddTagAbility(data.abilityPath, 0, module);
	}

	public bool AddInteractTagAbility(int interactId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return AddTagAbility(data.abilityPath, 0, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact);
	}

	public bool AddTagAbilityModule(string abilityPath, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		return AddTagAbility(abilityPath, 0, module);
	}

	private bool AddGraphTagAbility(string abilityPath, int moduleRid)
	{
		return AddTagAbility(abilityPath, moduleRid, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph);
	}

	private bool AddWorldRandomEvtTagAbility(string abilityPath, int moduleRid)
	{
		return AddTagAbility(abilityPath, moduleRid, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt);
	}

	private bool ModuleAddTagAbility(ModuleToEntityTagAbilityChange args)
	{
		switch (args.module)
		{
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Dialogue:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.StartTask:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.RunningTask:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.TaskSubmitItem:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.TaskChat:
			return AddTagAbility(args.module);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph:
			return AddGraphTagAbility(args.abilityPath, args.moduleRid);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Shop:
			return AddTagAbility(args.module);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt:
			return AddWorldRandomEvtTagAbility(args.abilityPath, args.moduleRid);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Stp:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Story:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.EEP:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.GM:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Monster:
			return AddTagAbilityModule(args.abilityPath, args.module);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact:
			return AddInteractTagAbility(args.interactId);
		default:
			return false;
		}
	}

	private bool RemoveTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData((int)module);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return RemoveTagAbility(module, 0, data.abilityPath);
	}

	private bool RemoveTagAbilityToPath(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module, string abilityPath)
	{
		return RemoveTagAbility(module, 0, abilityPath);
	}

	private bool RemoveInteractTagAbility(int interactId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return RemoveTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact, 0, data.abilityPath);
	}

	private bool RemoveGraphTagAbility(int moduleRid, string abilityPath)
	{
		if (string.IsNullOrEmpty(abilityPath))
		{
			return RemoveAllTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph, moduleRid);
		}
		return RemoveTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph, moduleRid, abilityPath);
	}

	private bool RemoveWorldRandomEvt(int moduleRid, string abilityPath)
	{
		if (string.IsNullOrEmpty(abilityPath))
		{
			return RemoveAllTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt, moduleRid);
		}
		return RemoveTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt, moduleRid, abilityPath);
	}

	private bool RemoveTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module, int moduleRid, string abilityPath)
	{
		if (!m_moduleTagAbilityMap.TryGetValue(module, out var value))
		{
			return false;
		}
		if (!value.TryGetValue(moduleRid, out var value2))
		{
			return false;
		}
		if (!value2.GetAbilityRidToPath(abilityPath, out var abilityRid))
		{
			return false;
		}
		RemoveTagAbility(abilityRid);
		value2.RemoveToTagAbilityPath(abilityPath);
		m_tagAbilityManager?.RemoveAbility(abilityRid);
		return true;
	}

	private bool RemoveAllTagAbility(string abilityPath)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		foreach (KeyValuePair<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> item in m_moduleTagAbilityMap)
		{
			foreach (KeyValuePair<int, ModuleTagAbilityData> item2 in item.Value)
			{
				foreach (KeyValuePair<string, int> item3 in item2.Value.abilityRidToPathDict)
				{
					if (item3.Key.Equals(abilityPath))
					{
						RemoveTagAbility(item3.Value);
						list.Add(item3.Key);
						m_tagAbilityManager.RemoveAbility(item3.Value);
					}
				}
				for (int i = 0; i < list.Count; i++)
				{
					item2.Value.RemoveToTagAbilityPath(list.get_Item(i));
				}
				list.Clear();
			}
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
		return true;
	}

	private bool RemoveAllTagAbility(ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module, int moduleRid)
	{
		if (!m_moduleTagAbilityMap.TryGetValue(module, out var value))
		{
			return false;
		}
		if (!value.TryGetValue(moduleRid, out var value2))
		{
			return false;
		}
		foreach (KeyValuePair<string, int> item in value2.abilityRidToPathDict)
		{
			RemoveTagAbility(item.Value);
			m_tagAbilityManager.RemoveAbility(item.Value);
		}
		value2.ClearAbilityRid();
		return true;
	}

	private bool ModuleRemoveTagAbility(ModuleToEntityTagAbilityChange args)
	{
		switch (args.module)
		{
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Dialogue:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.StartTask:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.RunningTask:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.TaskSubmitItem:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.TaskChat:
			return RemoveTagAbility(args.module);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph:
			return RemoveGraphTagAbility(args.moduleRid, args.abilityPath);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Shop:
			return RemoveTagAbility(args.module);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt:
			return RemoveWorldRandomEvt(args.moduleRid, args.abilityPath);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Stp:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Story:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.EEP:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.GM:
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Monster:
			return RemoveTagAbilityToPath(args.module, args.abilityPath);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact:
			return RemoveInteractTagAbility(args.interactId);
		case ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.All:
			return RemoveAllTagAbility(args.abilityPath);
		default:
			return false;
		}
	}

	private bool AddTagAbility(string abilityPath, int moduleRid, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		if (!CreateAbility(abilityPath, out var abilityRid))
		{
			return false;
		}
		if (!m_moduleTagAbilityMap.TryGetValue(module, out var value))
		{
			value = new Dictionary<int, ModuleTagAbilityData>();
			m_moduleTagAbilityMap.Add(module, value);
		}
		if (!value.TryGetValue(moduleRid, out var value2))
		{
			value2 = new ModuleTagAbilityData
			{
				abilityRidToPathDict = new Dictionary<string, int>()
			};
			value.Add(moduleRid, value2);
		}
		if (value2.CheckTagAbilityPath(abilityPath, out var abilityRid2))
		{
			if (m_addingTagAbility.ContainsKey(abilityRid2))
			{
				m_addingTagAbility.Remove(abilityRid2);
			}
			else
			{
				RemoveTagAbility(abilityRid2);
			}
			m_tagAbilityManager?.RemoveAbility(abilityRid2);
		}
		ReleasingTagAbility value3 = new ReleasingTagAbility
		{
			module = module,
			moduleRid = moduleRid
		};
		m_addingTagAbility.Add(abilityRid, value3);
		if (!ReleaseTagAbility(abilityRid))
		{
			m_addingTagAbility.Remove(abilityRid);
			m_tagAbilityManager?.RemoveAbility(abilityRid);
			return false;
		}
		return true;
	}

	private bool ModuleAddTagAbility(int abilityRid)
	{
		if (!m_addingTagAbility.TryGetValue(abilityRid, out var value))
		{
			return false;
		}
		if (!getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			m_addingTagAbility.Remove(abilityRid);
			return false;
		}
		if (!m_moduleTagAbilityMap.TryGetValue(value.module, out var value2))
		{
			value2 = new Dictionary<int, ModuleTagAbilityData>();
			m_moduleTagAbilityMap.Add(value.module, value2);
		}
		if (!value2.TryGetValue(value.moduleRid, out var value3))
		{
			value3 = new ModuleTagAbilityData
			{
				abilityRidToPathDict = new Dictionary<string, int>()
			};
			value2.Add(value.moduleRid, value3);
		}
		value3.AddValue(ability.GetAbilityName(), abilityRid, out var _);
		m_addingTagAbility.Remove(abilityRid);
		return true;
	}

	private bool ModuleRemoveTagAbility(int abilityRid)
	{
		foreach (KeyValuePair<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> item in m_moduleTagAbilityMap)
		{
			foreach (KeyValuePair<int, ModuleTagAbilityData> item2 in item.Value)
			{
				if (item2.Value.CheckTagAbilityRid(abilityRid))
				{
					item2.Value.RemoveToTagAbilityRid(abilityRid);
					m_tagAbilityManager?.RemoveAbility(abilityRid);
					return true;
				}
			}
		}
		return false;
	}

	public Dictionary<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> GetModuleTagAbilityMap()
	{
		return m_moduleTagAbilityMap;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_tagAbilityOperation = ClassManager.Get<TagAbilityOperation>();
		m_tagAbilityOperation.Init(entity.entity.data.gameplayTagContainer, this);
	}

	public void OnReset()
	{
		int num = 0;
		foreach (KeyValuePair<int, ReleasingTagAbility> item in m_addingTagAbility)
		{
			m_tagAbilityManager?.RemoveAbility(item.Key);
			num++;
		}
		m_addingTagAbility.Clear();
		int num2 = 0;
		foreach (KeyValuePair<ModuleToEntityTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> item2 in m_moduleTagAbilityMap)
		{
			foreach (KeyValuePair<int, ModuleTagAbilityData> item3 in item2.Value)
			{
				foreach (KeyValuePair<string, int> item4 in item3.Value.abilityRidToPathDict)
				{
					m_tagAbilityOperation?.TargetRemoveTagAbility(item4.Value);
					m_tagAbilityManager?.RemoveAbility(item4.Value);
					num2++;
				}
			}
		}
		m_moduleTagAbilityMap.Clear();
		if (m_tagAbilityOperation != null)
		{
			ClassManager.Free(m_tagAbilityOperation);
			m_tagAbilityOperation = null;
		}
		m_tagAbilityManager = null;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.TargetAddTagAbility:
			if (args is TagAbilityParamsData tagAbilityParamsData2)
			{
				m_tagAbilityOperation?.TargetAddTagAbility(tagAbilityParamsData2.abilityRid);
			}
			break;
		case ETransmitType.TargetRemoveTagAbility:
			if (args is TagAbilityParamsData tagAbilityParamsData)
			{
				m_tagAbilityOperation?.TargetRemoveTagAbility(tagAbilityParamsData.abilityRid);
			}
			break;
		case ETransmitType.SourceAbilityRemoved:
			_ = args is TagAbilityParamsData;
			break;
		case ETransmitType.SourceAbilityCancelled:
			_ = args is TagAbilityParamsData;
			break;
		case ETransmitType.SourceAbilityBlocked:
			_ = args is TagAbilityParamsData;
			break;
		case ETransmitType.SourceAbilityRestored:
			_ = args is TagAbilityParamsData;
			break;
		case ETransmitType.ModuleToEntityAddTagAbility:
			if (args is ModuleToEntityTagAbilityChange args3)
			{
				ModuleAddTagAbility(args3);
			}
			break;
		case ETransmitType.ModuleToEntityRemoveTagAbility:
			if (args is ModuleToEntityTagAbilityChange args2)
			{
				ModuleRemoveTagAbility(args2);
			}
			break;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		m_tagAbilityOperation?.OnUpdate(deltaTime * m_entityHandle.entity.timeScale);
	}

	public void OnLateUpdate()
	{
	}

	bool ITagAbilityOperationCallback.IsTarget(ITagAbility tagAbility)
	{
		return tagAbility.GetTargetRid() == m_entityHandle.entity.data.entityId;
	}

	bool ITagAbilityOperationCallback.IsSource(ITagAbility tagAbility)
	{
		return tagAbility.GetSourceRid() == m_entityHandle.entity.data.entityId;
	}

	void ITagAbilityOperationCallback.OnSourceRelease(int abilityRid)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int targetRid = ability.GetTargetRid();
			if (targetRid == m_entityHandle.entity.data.entityId)
			{
				m_tagAbilityOperation.TargetAddTagAbility(abilityRid);
			}
			else
			{
				SendTargetAddAbility(targetRid, abilityRid);
			}
		}
	}

	void ITagAbilityOperationCallback.OnTargetActivated(int abilityRid)
	{
		ModuleAddTagAbility(abilityRid);
	}

	void ITagAbilityOperationCallback.OnTargetCancelled(int abilityRid)
	{
		ModuleRemoveTagAbility(abilityRid);
		SendSourceAbilityCancelled(abilityRid);
	}

	void ITagAbilityOperationCallback.OnTargetBlocked(int abilityRid)
	{
		m_addingTagAbility.Remove(abilityRid);
		SendSourceAbilityBlocked(abilityRid);
	}

	void ITagAbilityOperationCallback.OnTargetRestored(int abilityRid)
	{
		SendSourceAbilityRestored(abilityRid);
	}

	void ITagAbilityOperationCallback.OnTargetAddResult(int abilityRid, bool isResult)
	{
		if (!isResult)
		{
			if (m_addingTagAbility.Remove(abilityRid))
			{
				m_tagAbilityManager?.RemoveAbility(abilityRid);
			}
			SendSourceAddResult(abilityRid, isResult: false);
		}
		else
		{
			SendSourceAddResult(abilityRid, isResult: true);
		}
	}

	void ITagAbilityOperationCallback.OnTargetDetached(int abilityRid)
	{
		SendSourceAbilityRemoved(abilityRid);
	}

	private bool GetTargetEntity(int targetEntityRid, out AliveEntity aliveEntity)
	{
		aliveEntity = null;
		EntityHandle entity = EntityManager.GetEntity(targetEntityRid);
		if (entity == null || entity.entity == null)
		{
			return false;
		}
		aliveEntity = entity.entity as AliveEntity;
		return aliveEntity != null;
	}

	private void SendTargetAddAbility(int entityRid, int abilityRid)
	{
		if (GetTargetEntity(entityRid, out var aliveEntity))
		{
			TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
			tagAbilityParamsData.abilityRid = abilityRid;
			aliveEntity.Transmit(ETransmitType.TargetAddTagAbility, tagAbilityParamsData);
			tagAbilityParamsData.OnReset();
			PoolManager.Instance.FastRecycle(tagAbilityParamsData);
		}
	}

	private void SendSourceAddResult(int abilityRid, bool isResult)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int sourceRid = ability.GetSourceRid();
			if (sourceRid != m_entityHandle.entity.data.entityId && GetTargetEntity(sourceRid, out var aliveEntity))
			{
				TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
				tagAbilityParamsData.abilityRid = abilityRid;
				tagAbilityParamsData.isResult = isResult;
				aliveEntity.Transmit(ETransmitType.TargetAddResultTagAbility, tagAbilityParamsData);
				tagAbilityParamsData.OnReset();
				PoolManager.Instance.FastRecycle(tagAbilityParamsData);
			}
		}
	}

	private void SendSourceAbilityRemoved(int abilityRid)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int sourceRid = ability.GetSourceRid();
			if (sourceRid != m_entityHandle.entity.data.entityId && GetTargetEntity(sourceRid, out var aliveEntity))
			{
				TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
				tagAbilityParamsData.abilityRid = abilityRid;
				aliveEntity.Transmit(ETransmitType.SourceAbilityRemoved, tagAbilityParamsData);
				tagAbilityParamsData.OnReset();
				PoolManager.Instance.FastRecycle(tagAbilityParamsData);
			}
		}
	}

	private void SendSourceAbilityCancelled(int abilityRid)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int sourceRid = ability.GetSourceRid();
			if (sourceRid != m_entityHandle.entity.data.entityId && GetTargetEntity(sourceRid, out var aliveEntity))
			{
				TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
				tagAbilityParamsData.abilityRid = abilityRid;
				aliveEntity.Transmit(ETransmitType.SourceAbilityCancelled, tagAbilityParamsData);
				tagAbilityParamsData.OnReset();
				PoolManager.Instance.FastRecycle(tagAbilityParamsData);
			}
		}
	}

	private void SendSourceAbilityBlocked(int abilityRid)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int sourceRid = ability.GetSourceRid();
			if (sourceRid != m_entityHandle.entity.data.entityId && GetTargetEntity(sourceRid, out var aliveEntity))
			{
				TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
				tagAbilityParamsData.abilityRid = abilityRid;
				aliveEntity.Transmit(ETransmitType.SourceAbilityBlocked, tagAbilityParamsData);
				tagAbilityParamsData.OnReset();
				PoolManager.Instance.FastRecycle(tagAbilityParamsData);
			}
		}
	}

	private void SendSourceAbilityRestored(int abilityRid)
	{
		if (getTagAbilityManager.GetAbility(abilityRid, out var ability))
		{
			int sourceRid = ability.GetSourceRid();
			if (sourceRid != m_entityHandle.entity.data.entityId && GetTargetEntity(sourceRid, out var aliveEntity))
			{
				TagAbilityParamsData tagAbilityParamsData = PoolManager.Instance.FastGet<TagAbilityParamsData>();
				tagAbilityParamsData.abilityRid = abilityRid;
				aliveEntity.Transmit(ETransmitType.SourceAbilityRestored, tagAbilityParamsData);
				tagAbilityParamsData.OnReset();
				PoolManager.Instance.FastRecycle(tagAbilityParamsData);
			}
		}
	}
}
