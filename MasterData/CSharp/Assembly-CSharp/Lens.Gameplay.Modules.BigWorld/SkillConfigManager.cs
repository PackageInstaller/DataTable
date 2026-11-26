using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillConfigManager : Singleton<SkillConfigManager>
{
	public struct ElementInfo
	{
		public int ID;

		public string Name;
	}

	public struct PreloadSkillInfo
	{
		public int id;

		public int markCount;
	}

	private Dictionary<int, ConfigSkillControlConfig> m_skillControlConfigDic = new Dictionary<int, ConfigSkillControlConfig>(512);

	private Dictionary<uint, ConfigBulletConfig> m_bullets = new Dictionary<uint, ConfigBulletConfig>(15);

	private Dictionary<int, ConfigObject> m_elementParamDic = new Dictionary<int, ConfigObject>();

	public Dictionary<long, ConfigSkillControlConfig> m_storedSkillList = new Dictionary<long, ConfigSkillControlConfig>();

	public Dictionary<long, ConfigBulletConfig> m_storedBulletList = new Dictionary<long, ConfigBulletConfig>();

	public Dictionary<long, ConfigObject> m_storedElementList = new Dictionary<long, ConfigObject>();

	private List<Action> m_callbacks = new List<Action>();

	private List<Action> m_callbacks2 = new List<Action>();

	private const string ELEMENT_SAVE_PATH = "Assets/ResourcesAssets/Config/Battle/Element/Assets";

	private const string ELEMENT_SAVE_PATH_FORMAT = "Config/Battle/Element/Assets/ast_{0}.asset";

	private List<long> m_waitDelete = new List<long>();

	private LiteTimer timer = new LiteTimer();

	private static List<ElementInfo> cachedElementInfo;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		MyRandom.Init();
	}

	public static void PreloadAllElement()
	{
	}

	public override void LateUpdate()
	{
		if (m_callbacks.Count <= 0)
		{
			return;
		}
		m_callbacks2.Clear();
		m_callbacks2.AddRange(m_callbacks);
		m_callbacks.Clear();
		foreach (Action item in m_callbacks2)
		{
			item?.Invoke();
		}
		m_callbacks2.Clear();
	}

	public void ManualGC()
	{
	}

	public static void AddElementCounter(int elementID)
	{
	}

	public static void RemoveElementCounter(int elementID)
	{
	}

	public static void StoreElements(int entityID, List<int> elementIDs, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		onStoreOver?.Invoke();
	}

	public static void ChangeElementConfig(int id)
	{
		ConfigObject configObject = ConfigUObjectTable.GetConfigObject($"Config/Battle/Element/Assets/ast_{id}.asset");
		Singleton<SkillConfigManager>.p_instance.m_elementParamDic.set_Item(id, configObject);
	}

	public static ConfigObject GetElement(int id)
	{
		if (Singleton<SkillConfigManager>.p_instance.m_elementParamDic.TryGetValue(id, out var value))
		{
			return value;
		}
		value = ConfigUObjectTable.GetConfigObject($"Config/Battle/Element/Assets/ast_{id}.asset");
		Singleton<SkillConfigManager>.p_instance.m_elementParamDic.Add(id, value);
		return value;
	}

	public static ConfigInterfaceHandle GetElementInterfaceHandle<T>(int id, out T element)
	{
		ConfigObject element2 = GetElement(id);
		if (element2 != null)
		{
			ConfigInterfaceHandle result = element2.ReadAsInterface();
			if (result.isValid)
			{
				element = result.TryAs<T>();
				return result;
			}
		}
		element = default;
		return default;
	}

	public static ConfigObject GetElementExist(int id)
	{
		return GetElement(id);
	}

	public static void StoreAnimatorTimelineBullets(List<int> indexList, AnimatorStateTimeLineConfigPreloadData config, int markIndex)
	{
		EntityManager.GetEntity(markIndex);
		for (int i = 0; i < indexList.Count; i++)
		{
			int index = indexList.get_Item(i);
			string bulletPath = config.resourceMap.bullets.get_Item(index);
			StoreBulletAsync(markIndex, bulletPath, null);
		}
	}

	public static void StoreBullets(int entityID, List<string> bulletPaths, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		int count = bulletPaths.Count;
		if (bulletPaths.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action onStoreOver2 = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		for (int num = bulletPaths.Count - 1; num >= 0; num--)
		{
			StoreBulletAsync(entityID, bulletPaths.get_Item(num), onStoreOver2, isSync: false, priority);
		}
	}

	public static void StoreBulletAsync(int entityID, string bulletPath, Action onStoreOver, bool isSync = false, LoadPriority priority = LoadPriority.Low)
	{
		int hashCode = bulletPath.GetHashCode();
		if (!Singleton<SkillConfigManager>.p_instance.m_storedBulletList.TryGetValue(hashCode, out var value))
		{
			value = ConfigUObjectTable.GetConfig<ConfigBulletConfig>(bulletPath);
			if (value.isValidConfig)
			{
				Singleton<SkillConfigManager>.p_instance.m_bullets.TryAdd(value.bulletId, value);
				Singleton<SkillConfigManager>.p_instance.m_storedBulletList.Add(hashCode, value);
			}
		}
		onStoreOver?.Invoke();
	}

	public static void StoreSkills(int entityID, List<string> pathDic, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		int count = pathDic.Count;
		if (pathDic.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action onStoreOver2 = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		for (int num = pathDic.Count - 1; num >= 0; num--)
		{
			StoreSkillAsync(entityID, pathDic.get_Item(num), onStoreOver2, priority);
		}
	}

	public static void StoreSkillAsync(int entityID, string skillPath, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		int hashCode = skillPath.GetHashCode();
		if (!Singleton<SkillConfigManager>.p_instance.m_storedSkillList.TryGetValue(hashCode, out var value))
		{
			value = ConfigUObjectTable.GetConfig<ConfigSkillControlConfig>(skillPath);
			if (value.isValidConfig)
			{
				Singleton<SkillConfigManager>.p_instance.m_skillControlConfigDic.TryAdd(value.skillControlData.skillId, value);
				Singleton<SkillConfigManager>.p_instance.m_storedSkillList.Add(hashCode, value);
			}
		}
		onStoreOver?.Invoke();
	}

	public static void StoreSkillSync(int entityID, string skillPath)
	{
	}

	public static void ForceReloadSkill(int skillId)
	{
		if (Singleton<SkillConfigManager>.p_instance == null)
		{
			return;
		}
		Singleton<SkillConfigManager>.p_instance.m_skillControlConfigDic.Remove(skillId);
		bool flag = false;
		long key = 0L;
		foreach (System.Collections.Generic.KeyValuePair<long, ConfigSkillControlConfig> storedSkill in Singleton<SkillConfigManager>.p_instance.m_storedSkillList)
		{
			if (storedSkill.Value != null && storedSkill.Value.skillControlData.skillId == skillId)
			{
				key = storedSkill.Key;
				flag = true;
				break;
			}
		}
		if (flag && Singleton<SkillConfigManager>.p_instance.m_storedSkillList.TryGetValue(key, out var _))
		{
			ConfigUObjectTable.UpdateConfig(new UObjectId(PreloadSkillComponent.CreateSkillPath(skillId), 0L));
		}
	}

	public static ConfigSkillControlConfig GetSkillControlConfig(int id)
	{
		if (Singleton<SkillConfigManager>.p_instance.m_skillControlConfigDic.TryGetValue(id, out var value))
		{
			return value;
		}
		value = ConfigUObjectTable.GetConfig<ConfigSkillControlConfig>(PreloadSkillComponent.CreateSkillPath(id));
		if (value.isValidConfig)
		{
			Singleton<SkillConfigManager>.p_instance.m_skillControlConfigDic.Add(id, value);
			return value;
		}
		return default;
	}

	public static ConfigSkillControlData GetById(int id)
	{
		ConfigSkillControlConfig skillControlConfig = GetSkillControlConfig(id);
		if (skillControlConfig.isValidConfig)
		{
			return skillControlConfig.skillControlData;
		}
		return default;
	}

	public static ConfigResourceMap GetSkillResourceMap(int id, int subSkillIndex)
	{
		ConfigSkillControlConfig skillControlConfig = GetSkillControlConfig(id);
		if (skillControlConfig.isValidConfig)
		{
			if (skillControlConfig.skillResourceMaps.Count > subSkillIndex)
			{
				return skillControlConfig.skillResourceMaps[subSkillIndex];
			}
			if (skillControlConfig.skillResourceMaps.Count > 0)
			{
				return skillControlConfig.skillResourceMaps[0];
			}
		}
		return default;
	}

	public static ConfigArray<ConfigResourceMap> GetSkillResourceMap(int id)
	{
		ConfigSkillControlConfig skillControlConfig = GetSkillControlConfig(id);
		if (skillControlConfig.isValidConfig)
		{
			return skillControlConfig.skillResourceMaps;
		}
		return default;
	}

	public static void ChangeBulletConfig(uint bulletId, UObjectId bulletPath)
	{
		ConfigBulletConfig config = ConfigUObjectTable.GetConfig<ConfigBulletConfig>(bulletPath);
		Singleton<SkillConfigManager>.p_instance.m_bullets.set_Item(bulletId, config);
	}

	public static ConfigBulletConfig GetBulletConfig(uint bulletId)
	{
		if (Singleton<SkillConfigManager>.p_instance.m_bullets.TryGetValue(bulletId, out var value))
		{
			return value;
		}
		return default;
	}

	public static ConfigBulletConfig GetBulletConfigBySourceId(long sourceId)
	{
		if (Singleton<SkillConfigManager>.p_instance.m_storedBulletList.TryGetValue(sourceId, out var value))
		{
			return value;
		}
		return default;
	}

	public static void UnmarkSkillReference(int markIndex)
	{
	}

	public static void UnmarkBulletReference(int markIndex)
	{
	}

	public static void UnmarkElementReference(int markIndex)
	{
	}

	private static void AddSkillHashMarkRecord(long pathHash, int entityId)
	{
	}

	private static void AddBulletHashMarkRecord(long pathHash, int entityId)
	{
	}

	private static void AddElementMarkRecord(long pathHash, int entityId)
	{
	}

	public override void Dispose()
	{
		m_skillControlConfigDic.Clear();
		m_elementParamDic.Clear();
		m_bullets.Clear();
		base.Dispose();
	}

	public override void ExitGame()
	{
		m_storedBulletList.Clear();
		m_storedElementList.Clear();
		m_storedSkillList.Clear();
		m_skillControlConfigDic.Clear();
		m_elementParamDic.Clear();
		m_bullets.Clear();
		base.ExitGame();
	}

	public static List<ElementInfo> GetElementInfos()
	{
		if (cachedElementInfo == null)
		{
			cachedElementInfo = new List<ElementInfo>();
			string[] files = Directory.GetFiles("Assets/ResourcesAssets/Config/Battle/Element/Assets");
			for (int i = 0; i < files.Length; i++)
			{
				_ = Path.GetExtension(files[i]) == ".meta";
			}
		}
		return cachedElementInfo;
	}

	public static PreloadSkillInfo[] GetSkillInfos()
	{
		if (Singleton<SkillConfigManager>.p_instance == null)
		{
			return null;
		}
		PreloadSkillInfo[] array = new PreloadSkillInfo[Singleton<SkillConfigManager>.p_instance.m_storedSkillList.Count];
		int num = 0;
		foreach (System.Collections.Generic.KeyValuePair<long, ConfigSkillControlConfig> storedSkill in Singleton<SkillConfigManager>.p_instance.m_storedSkillList)
		{
			PreloadSkillInfo preloadSkillInfo = new PreloadSkillInfo
			{
				id = storedSkill.Value.skillControlData.skillId
			};
			array[num] = preloadSkillInfo;
			num++;
		}
		return array;
	}

	public static PreloadSkillInfo[] GetBulletInfos()
	{
		if (Singleton<SkillConfigManager>.p_instance == null)
		{
			return null;
		}
		PreloadSkillInfo[] array = new PreloadSkillInfo[Singleton<SkillConfigManager>.p_instance.m_storedBulletList.Count];
		int num = 0;
		foreach (System.Collections.Generic.KeyValuePair<long, ConfigBulletConfig> storedBullet in Singleton<SkillConfigManager>.p_instance.m_storedBulletList)
		{
			PreloadSkillInfo preloadSkillInfo = new PreloadSkillInfo
			{
				id = (int)storedBullet.Value.bulletId
			};
			array[num] = preloadSkillInfo;
			num++;
		}
		return array;
	}

	public static int GetUsingSkillCount()
	{
		if (Singleton<SkillConfigManager>.p_instance == null)
		{
			return 0;
		}
		return 0 + Singleton<SkillConfigManager>.p_instance.m_storedSkillList.Count + Singleton<SkillConfigManager>.p_instance.m_storedBulletList.Count;
	}

	public static int GetFreeSkillCount()
	{
		if (Singleton<SkillConfigManager>.p_instance == null)
		{
			return 0;
		}
		return Singleton<SkillConfigManager>.p_instance.m_waitDelete.Count;
	}
}
