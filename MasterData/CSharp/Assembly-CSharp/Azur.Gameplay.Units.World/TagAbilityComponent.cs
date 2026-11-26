using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class TagAbilityComponent : AzurUnitComponent, IWorldUnitViewLifeCycle, ITagAbilityOperationCallback
{
	private struct ModuleTagAbilityData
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

		public ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module;

		public bool CheckModuleRid(int moduleRid)
		{
			return moduleRid == this.moduleRid;
		}

		public bool CheckModuleName(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module)
		{
			return module == this.module;
		}
	}

	public struct ModuleToUnitTagAbilityChange
	{
		public enum ETagAbilityChangeModule
		{
			Dialogue = 1,
			StartTask = 12,
			RunningTask = 13,
			TaskSubmitItem = 14,
			TaskChat = 15,
			Shop = 1000,
			Stp = 10001,
			Interact = 10002,
			Graph = 10003,
			Story = 10004,
			WorldRandomEvt = 10005,
			Ecology = 10006,
			All = 10007,
			GM = 10008
		}

		public int moduleRid;

		public string abilityPath;

		public ETagAbilityChangeModule module;

		public int interactId;
	}

	private WorldUnit m_WorldUnit;

	private Dictionary<ModuleToUnitTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> m_moduleTagAbilityMap = new Dictionary<ModuleToUnitTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>>();

	private Dictionary<int, ReleasingTagAbility> m_addingTagAbility = new Dictionary<int, ReleasingTagAbility>();

	private TagAbilityOperation m_tagAbilityOperation;

	private bool CreateAbility(string abilityPath, out int abilityRid)
	{
		CreateAbilityData data = new CreateAbilityData
		{
			abilityPath = abilityPath,
			targetRid = -1,
			targetUnitId = m_WorldUnit.id,
			sourceUnitId = m_WorldUnit.id
		};
		return AzurWorld.AbsMgr.CreateAbility(data, out abilityRid);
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

	private bool RemoveTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module, int moduleRid, string abilityPath)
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
		AzurWorld.AbsMgr?.RemoveAbility(abilityRid);
		return true;
	}

	private bool RemoveTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData((int)module);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return RemoveTagAbility(module, 0, data.abilityPath);
	}

	private bool RemoveTagAbilityToPath(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module, string abilityPath)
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
		return RemoveTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact, 0, data.abilityPath);
	}

	private bool RemoveGraphTagAbility(int moduleRid, string abilityPath)
	{
		if (string.IsNullOrEmpty(abilityPath))
		{
			return RemoveAllTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph, moduleRid);
		}
		return RemoveTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph, moduleRid, abilityPath);
	}

	private bool RemoveWorldRandomEvt(int moduleRid, string abilityPath)
	{
		if (string.IsNullOrEmpty(abilityPath))
		{
			return RemoveAllTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt, moduleRid);
		}
		return RemoveTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt, moduleRid, abilityPath);
	}

	private bool RemoveAllTagAbility(string abilityPath)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		foreach (KeyValuePair<ModuleToUnitTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> item in m_moduleTagAbilityMap)
		{
			foreach (KeyValuePair<int, ModuleTagAbilityData> item2 in item.Value)
			{
				foreach (KeyValuePair<string, int> item3 in item2.Value.abilityRidToPathDict)
				{
					if (item3.Key.Equals(abilityPath))
					{
						RemoveTagAbility(item3.Value);
						list.Add(item3.Key);
						AzurWorld.AbsMgr.RemoveAbility(item3.Value);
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

	private bool RemoveAllTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module, int moduleRid)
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
			AzurWorld.AbsMgr.RemoveAbility(item.Value);
		}
		value2.ClearAbilityRid();
		return true;
	}

	private bool AddTagAbility(ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData((int)module);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return AddTagAbility(data.abilityPath, 0, module);
	}

	private bool AddTagAbility(string abilityPath, int moduleRid, ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module)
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
			RemoveTagAbility(abilityRid2);
		}
		ReleasingTagAbility value3 = new ReleasingTagAbility
		{
			module = module,
			moduleRid = moduleRid
		};
		m_addingTagAbility.Add(abilityRid, value3);
		if (!ReleaseTagAbility(abilityRid))
		{
			return false;
		}
		return true;
	}

	private bool AddInteractTagAbility(int interactId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data == null || data.abilityPath.Equals(string.Empty))
		{
			return false;
		}
		return AddTagAbility(data.abilityPath, 0, ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact);
	}

	private bool AddTagAbilityModule(string abilityPath, ModuleToUnitTagAbilityChange.ETagAbilityChangeModule module)
	{
		return AddTagAbility(abilityPath, 0, module);
	}

	private bool AddGraphTagAbility(string abilityPath, int moduleRid)
	{
		return AddTagAbility(abilityPath, moduleRid, ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph);
	}

	private bool AddWorldRandomEvtTagAbility(string abilityPath, int moduleRid)
	{
		return AddTagAbility(abilityPath, moduleRid, ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt);
	}

	public bool HasActiveAbility(string abilityPath)
	{
		if (m_tagAbilityOperation == null)
		{
			return false;
		}
		return m_tagAbilityOperation.HasActiveAbility(abilityPath);
	}

	public bool ModuleRemoveTagAbility(int abilityRid)
	{
		foreach (KeyValuePair<ModuleToUnitTagAbilityChange.ETagAbilityChangeModule, Dictionary<int, ModuleTagAbilityData>> item in m_moduleTagAbilityMap)
		{
			foreach (KeyValuePair<int, ModuleTagAbilityData> item2 in item.Value)
			{
				if (item2.Value.CheckTagAbilityRid(abilityRid))
				{
					item2.Value.RemoveToTagAbilityRid(abilityRid);
					AzurWorld.AbsMgr?.RemoveAbility(abilityRid);
					return true;
				}
			}
		}
		return false;
	}

	public bool ModuleAddTagAbility(int abilityRid)
	{
		if (!m_addingTagAbility.TryGetValue(abilityRid, out var value))
		{
			return false;
		}
		if (!AzurWorld.AbsMgr.GetAbility(abilityRid, out var tagAbility))
		{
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
		if (!value3.AddValue(tagAbility.GetAbilityName(), abilityRid, out var oldAbilityRid))
		{
			RemoveTagAbility(oldAbilityRid);
			AzurWorld.AbsMgr?.RemoveAbility(oldAbilityRid);
		}
		m_addingTagAbility.Remove(abilityRid);
		return true;
	}

	public bool ModuleRemoveTagAbility(ModuleToUnitTagAbilityChange args)
	{
		switch (args.module)
		{
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Dialogue:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.StartTask:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.RunningTask:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.TaskSubmitItem:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.TaskChat:
			return RemoveTagAbility(args.module);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph:
			return RemoveGraphTagAbility(args.moduleRid, args.abilityPath);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Shop:
			return RemoveTagAbility(args.module);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt:
			return RemoveWorldRandomEvt(args.moduleRid, args.abilityPath);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Stp:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Story:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Ecology:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.GM:
			return RemoveTagAbilityToPath(args.module, args.abilityPath);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact:
			return RemoveInteractTagAbility(args.interactId);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.All:
			return RemoveAllTagAbility(args.abilityPath);
		default:
			return false;
		}
	}

	public bool ModuleAddTagAbility(ModuleToUnitTagAbilityChange args)
	{
		switch (args.module)
		{
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Dialogue:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.StartTask:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.RunningTask:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.TaskSubmitItem:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.TaskChat:
			return AddTagAbility(args.module);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph:
			return AddGraphTagAbility(args.abilityPath, args.moduleRid);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Shop:
			return AddTagAbility(args.module);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt:
			return AddWorldRandomEvtTagAbility(args.abilityPath, args.moduleRid);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Stp:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Story:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Ecology:
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.GM:
			return AddTagAbilityModule(args.abilityPath, args.module);
		case ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact:
			return AddInteractTagAbility(args.interactId);
		default:
			return false;
		}
	}

	public bool TargetAddTagAbility(int abilityRid)
	{
		if (m_tagAbilityOperation == null)
		{
			return false;
		}
		return m_tagAbilityOperation.TargetAddTagAbility(abilityRid);
	}

	public bool TargetCancelTagAbility(int abilityRid)
	{
		return ModuleRemoveTagAbility(abilityRid);
	}

	public bool TargetRestoreTagAbility(int abilityRid)
	{
		return true;
	}

	public bool TargetBlockedTagAbility(int abilityRid)
	{
		return true;
	}

	public bool TargetAddResultTagAbility(int abilityRid)
	{
		return true;
	}

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldUnit;
	}

	private void OnInit()
	{
		if (m_tagAbilityOperation == null)
		{
			m_tagAbilityOperation = ClassManager.Get<TagAbilityOperation>();
			m_tagAbilityOperation.Init(m_WorldUnit.gameplayTagContainer, this);
		}
	}

	protected override void OnDispose()
	{
		OnClear();
	}

	private void OnClear()
	{
		if (m_tagAbilityOperation != null)
		{
			ClassManager.Free(m_tagAbilityOperation);
			m_tagAbilityOperation = null;
		}
		m_moduleTagAbilityMap.Clear();
		m_addingTagAbility.Clear();
	}

	bool ITagAbilityOperationCallback.IsTarget(ITagAbility tagAbility)
	{
		return tagAbility.GetTargetUnitId() == m_WorldUnit.id;
	}

	bool ITagAbilityOperationCallback.IsSource(ITagAbility tagAbility)
	{
		return tagAbility.GetSourceUnitId() == m_WorldUnit.id;
	}

	void ITagAbilityOperationCallback.OnSourceRelease(int abilityRid)
	{
		if (AzurWorld.AbsMgr.GetAbility(abilityRid, out var tagAbility))
		{
			ulong targetUnitId = tagAbility.GetTargetUnitId();
			if (targetUnitId == m_WorldUnit.id)
			{
				m_tagAbilityOperation.TargetAddTagAbility(abilityRid);
			}
			else
			{
				AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId)?.GetComponent<TagAbilityComponent>()?.TargetAddTagAbility(abilityRid);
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
	}

	void ITagAbilityOperationCallback.OnTargetBlocked(int abilityRid)
	{
		m_addingTagAbility.Remove(abilityRid);
	}

	void ITagAbilityOperationCallback.OnTargetRestored(int abilityRid)
	{
	}

	void ITagAbilityOperationCallback.OnTargetAddResult(int abilityRid, bool isResult)
	{
		if (!isResult && m_addingTagAbility.Remove(abilityRid))
		{
			AzurWorld.AbsMgr?.RemoveAbility(abilityRid);
		}
	}

	void ITagAbilityOperationCallback.OnTargetDetached(int abilityRid)
	{
	}

	public void OnPreWorldUnitViewCreate()
	{
		OnInit();
	}

	public void OnPostWorldUnitViewCreate()
	{
	}

	public void OnPreWorldUnitViewDestroy()
	{
	}

	public void OnPostWorldUnitViewDestroy()
	{
		OnClear();
	}
}
