using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class PrefabParentCollector : MonoBehaviour
{
	[Serializable]
	private struct Record(string name, string path)
	{
		public string prefabName = name;

		public string assetPath = path;
	}

	public interface IEffectControl
	{
		bool IsEffectActive { get; }

		void PlayEffect();

		void StopEffect();
	}

	[Header("收集设置")]
	[Tooltip("收集间隔（秒），0表示每帧收集")]
	public float collectInterval = 0.5f;

	[Tooltip("是否在收集时输出调试信息")]
	public bool debugLog = true;

	public List<GameObject> activeEffectPrefabs = new List<GameObject>();

	private float lastCollectTime;

	[Header("游戏状态控制")]
	[SerializeField]
	private bool isPaused;

	public int setPassCounts;

	public int matSetPassCounts;

	public int materialsCounts;

	private Dictionary<Material, HashSet<int>> materialInstances = new Dictionary<Material, HashSet<int>>();

	public List<Material> effectMaterials = new List<Material>();

	public int totalSetPassCalls;

	public bool logToConsole = true;

	public bool recordToFile;

	public int maxPrefabCount;

	public int maxPrefabFrame;

	public float maxTime;

	public int maxSetPassCount;

	public int maxSetPassFrame;

	private List<Record> peakRecords = new List<Record>();

	private void TogglePause()
	{
		Time.timeScale = (isPaused ? 0f : 1f);
	}

	private void OnDestroy()
	{
		Time.timeScale = 1f;
	}

	private void Update()
	{
		if (collectInterval <= 0f)
		{
			CollectActiveEffectPrefabs();
		}
		else if (Time.time - lastCollectTime >= collectInterval)
		{
			CollectActiveEffectPrefabs();
			lastCollectTime = Time.time;
		}
		TogglePause();
		CalculateSetPassForAllObjects();
		CalculateSetPassCalls();
		GetActiveEffectPrefabCount();
	}

	public void CollectActiveEffectPrefabs()
	{
		activeEffectPrefabs.Clear();
		GameObject[] array = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
		foreach (GameObject gameObject in array)
		{
			if (gameObject.activeInHierarchy && HasEffectControlComponent(gameObject) && IsPrefabInstance(gameObject))
			{
				activeEffectPrefabs.Add(gameObject);
			}
		}
		_ = debugLog;
	}

	private void CalculateSetPassForAllObjects()
	{
		setPassCounts = 0;
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			if (activeEffectPrefab == null || !activeEffectPrefab.activeInHierarchy)
			{
				continue;
			}
			int num = 0;
			ParticleSystem[] componentsInChildren = activeEffectPrefab.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				if (particleSystem.isPlaying || particleSystem.particleCount > 0)
				{
					ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
					if (component != null && component.enabled)
					{
						num += component.sharedMaterials.Length;
					}
				}
			}
			MeshRenderer[] componentsInChildren2 = activeEffectPrefab.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (MeshRenderer meshRenderer in componentsInChildren2)
			{
				if (meshRenderer.enabled)
				{
					num += meshRenderer.sharedMaterials.Length;
				}
			}
			setPassCounts += num;
		}
	}

	private void CalculateSetPassCalls()
	{
		materialInstances.Clear();
		totalSetPassCalls = 0;
		effectMaterials.Clear();
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			if (activeEffectPrefab == null || !activeEffectPrefab.activeInHierarchy)
			{
				continue;
			}
			ParticleSystem[] componentsInChildren = activeEffectPrefab.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				if (particleSystem == null || !particleSystem.gameObject.activeInHierarchy)
				{
					continue;
				}
				ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
				if (component == null || component.sharedMaterial == null)
				{
					continue;
				}
				Material sharedMaterial = component.sharedMaterial;
				_ = component.trailMaterial;
				sharedMaterial.SetPass(matSetPassCounts);
				bool flag = particleSystem.customData.enabled;
				bool flag2 = CheckForModifiedParameters(component, sharedMaterial);
				if (flag | flag2)
				{
					int item = CreateMaterialInstanceID(particleSystem, component, sharedMaterial);
					if (!materialInstances.ContainsKey(sharedMaterial))
					{
						materialInstances.set_Item(sharedMaterial, new HashSet<int>());
						effectMaterials.Add(component.sharedMaterial);
						effectMaterials.Add(component.trailMaterial);
					}
					if (materialInstances.get_Item(sharedMaterial).Add(item))
					{
						totalSetPassCalls++;
					}
				}
				else if (!materialInstances.ContainsKey(sharedMaterial))
				{
					materialInstances.set_Item(sharedMaterial, new HashSet<int>());
					totalSetPassCalls++;
				}
				sharedMaterial.SetPass(matSetPassCounts);
			}
		}
	}

	private bool CheckForModifiedParameters(ParticleSystemRenderer renderer, Material originalMaterial)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		renderer.AZGetPropertyBlock("EffectSetPassHelper", materialPropertyBlock);
		if (!materialPropertyBlock.isEmpty)
		{
			return true;
		}
		if (renderer.material != originalMaterial)
		{
			return true;
		}
		return false;
	}

	private int CreateMaterialInstanceID(ParticleSystem ps, ParticleSystemRenderer renderer, Material originalMaterial)
	{
		int num = 17;
		num = num * 31 + ps.GetInstanceID();
		ParticleSystem.CustomDataModule customData = ps.customData;
		if (customData.enabled)
		{
			num = (int)(num * 31 + customData.GetMode(ParticleSystemCustomData.Custom1));
			if (customData.GetMode(ParticleSystemCustomData.Custom1) == ParticleSystemCustomDataMode.Vector)
			{
				num = num * 31 + customData.GetVectorComponentCount(ParticleSystemCustomData.Custom1);
				for (int i = 0; i < 4; i++)
				{
					num = num * 31 + customData.GetVector(ParticleSystemCustomData.Custom1, 0).GetHashCode();
				}
			}
			else if (customData.GetMode(ParticleSystemCustomData.Custom1) == ParticleSystemCustomDataMode.Color)
			{
				num = num * 31 + customData.GetColor(ParticleSystemCustomData.Custom1).GetHashCode();
			}
			if (customData.GetMode(ParticleSystemCustomData.Custom2) == ParticleSystemCustomDataMode.Vector)
			{
				num = num * 31 + customData.GetVectorComponentCount(ParticleSystemCustomData.Custom2);
				for (int j = 0; j < 4; j++)
				{
					num = num * 31 + customData.GetVector(ParticleSystemCustomData.Custom2, 0).GetHashCode();
				}
			}
			else if (customData.GetMode(ParticleSystemCustomData.Custom2) == ParticleSystemCustomDataMode.Color)
			{
				num = num * 31 + customData.GetColor(ParticleSystemCustomData.Custom2).GetHashCode();
			}
		}
		num = num * 31 + (originalMaterial ? originalMaterial.GetInstanceID() : 0);
		MaterialPropertyBlock b = new MaterialPropertyBlock();
		renderer.AZGetPropertyBlock("EffectSetPassHelper", b);
		return num;
	}

	private bool HasEffectControlComponent(GameObject obj)
	{
		if (obj.GetComponent<EffectControl>() != null)
		{
			return true;
		}
		if (obj.GetComponent<IEffectControl>() != null)
		{
			return true;
		}
		Component[] components = obj.GetComponents<Component>();
		foreach (Component component in components)
		{
			if (component != null && component.GetType().Name.Contains("EffectControl"))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsPrefabInstance(GameObject obj)
	{
		if (obj.scene.IsValid() && obj.scene.isLoaded)
		{
			return true;
		}
		if (obj.CompareTag("EffectPrefab") || obj.name.Contains("_Prefab"))
		{
			return true;
		}
		return obj.GetComponent<PrefabInstanceMarker>() != null;
	}

	public List<GameObject> GetActiveEffectPrefabs()
	{
		return new List<GameObject>(activeEffectPrefabs);
	}

	public List<T> GetEffectControlComponents<T>() where T : Component
	{
		List<T> list = new List<T>();
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			T component = activeEffectPrefab.GetComponent<T>();
			if (component != null)
			{
				list.Add(component);
			}
		}
		return list;
	}

	public List<GameObject> GetEffectPrefabsByTag(string tag)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			if (activeEffectPrefab.CompareTag(tag))
			{
				list.Add(activeEffectPrefab);
			}
		}
		return list;
	}

	public List<GameObject> GetEffectPrefabsByName(string nameContains)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			if (activeEffectPrefab.name.Contains(nameContains))
			{
				list.Add(activeEffectPrefab);
			}
		}
		return list;
	}

	public void GetActiveEffectPrefabCount()
	{
		int count = activeEffectPrefabs.Count;
		if (count > maxPrefabCount)
		{
			maxPrefabCount = count;
			maxPrefabFrame = Time.frameCount;
			maxTime = Time.time;
			if (logToConsole)
			{
				AnalyzeAndExportPrefabs();
			}
			peakRecords.Clear();
		}
		int num = setPassCounts;
		if (num > maxSetPassCount)
		{
			maxSetPassCount = num;
			maxSetPassFrame = Time.frameCount;
		}
	}

	private void ExportPeakToCSV()
	{
		string text = Path.Combine(Application.dataPath, "../Logs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string path = string.Format(arg1: DateTime.Now.ToString("yyyyMMdd_HHmmss"), format: "Peak_{0}_{1}.csv", arg0: maxPrefabCount);
		string fullPath = Path.Combine(text, path);
		Task.Run(() =>
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("PrefabName,AssetPath");
			foreach (Record peakRecord in peakRecords)
			{
				stringBuilder.AppendLine("\"" + peakRecord.prefabName + "\",\"" + peakRecord.assetPath + "\"");
			}
			File.WriteAllText(fullPath, stringBuilder.ToString(), Encoding.UTF8);
		});
	}

	public void PlayAllEffects()
	{
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			activeEffectPrefab.GetComponent<IEffectControl>()?.PlayEffect();
		}
	}

	public void StopAllEffects()
	{
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			activeEffectPrefab.GetComponent<IEffectControl>()?.StopEffect();
		}
	}

	public void AnalyzeAndExportPrefabs()
	{
		if (activeEffectPrefabs == null || activeEffectPrefabs.Count == 0)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (GameObject activeEffectPrefab in activeEffectPrefabs)
		{
			if (activeEffectPrefab != null)
			{
				string key = activeEffectPrefab.name.Replace("(Clone)", "").Trim();
				if (dictionary.ContainsKey(key))
				{
					dictionary.get_Item(key)++;
				}
				else
				{
					dictionary.set_Item(key, 1);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Prefab Name,Count,Bar Chart");
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			string arg = GenerateBarChart(item.Value, 20);
			stringBuilder.AppendLine($"\"{item.Key}\",{item.Value},\"{arg}\"");
		}
		string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		File.WriteAllText(Application.dataPath + "/PrefabAnalysis_" + text + ".csv", stringBuilder.ToString());
	}

	private string GenerateBarChart(int value, int maxLength)
	{
		int count = Mathf.Clamp(value, 0, maxLength);
		return new string('█', count);
	}

	private void PrintConsoleStats(Dictionary<string, int> prefabCounts)
	{
		foreach (KeyValuePair<string, int> prefabCount in prefabCounts)
		{
			_ = prefabCount;
		}
	}
}
