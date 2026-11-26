using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class EffectParticleHelper : MonoBehaviour
{
	[Serializable]
	public class ColorPreset
	{
		public ColorPresetType type;

		[ColorUsage(true, true)]
		public Color hdrColor;
	}

	[Serializable]
	public class PermanentCache
	{
		public List<string> objectPaths = new List<string>();

		public List<Color> particleColors = new List<Color>();

		public List<Color> lightColors = new List<Color>();
	}

	[Header("Color Presets")]
	public List<ColorPreset> colorPresets = new List<ColorPreset>
	{
		new ColorPreset
		{
			type = ColorPresetType.Red,
			hdrColor = new Color(1f, 0.47f, 0.47f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Orange,
			hdrColor = new Color(0.84f, 0.4346242f, 0.2411691f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Yellow,
			hdrColor = new Color(205f / 255f, 0.7048922f, 0.2666667f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Green,
			hdrColor = new Color(0.2584549f, 0.8301887f, 0.2584549f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Cyan,
			hdrColor = new Color(0.4056045f, 1.156275f, 0.9310222f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Blue,
			hdrColor = new Color(0.2967212f, 0.5497232f, 1.317994f, 1f)
		},
		new ColorPreset
		{
			type = ColorPresetType.Purple,
			hdrColor = new Color(0.6224735f, 0.2967212f, 1.317994f, 1f)
		}
	};

	[Header("Current Color")]
	[SerializeField]
	private ColorPresetType currentColorType;

	[Header("Particle Settings")]
	[Range(0f, 1f)]
	public float desaturationAmount = 0.5f;

	[Header("Culling List")]
	public List<GameObject> cullingList = new List<GameObject>();

	private Dictionary<GameObject, Color> runtimeParticleCache = new Dictionary<GameObject, Color>();

	private Dictionary<GameObject, Color> runtimeLightCache = new Dictionary<GameObject, Color>();

	public PermanentCache permanentCache = new PermanentCache();

	private Dictionary<GameObject, Color> originalParticleColorsBackup;

	private Dictionary<GameObject, Color> originalLightColors = new Dictionary<GameObject, Color>();

	private Dictionary<GameObject, Color> originalParticleColors = new Dictionary<GameObject, Color>();

	private Dictionary<GameObject, Color> backupLightColors;

	public List<GameObject> allChildren = new List<GameObject>();

	private Dictionary<ColorPresetType, Color> colorPresetDict;

	private void Awake()
	{
		SaveRuntimeToPermanent();
		LoadRuntimeCache();
		CacheAllChildren();
	}

	private void OnEnable()
	{
		ApplyColor(GetCurrentColor());
	}

	private void OnDisable()
	{
		RestoreOriginalColors();
	}

	private void LoadRuntimeCache()
	{
		runtimeParticleCache.Clear();
		runtimeLightCache.Clear();
		for (int i = 0; i < permanentCache.objectPaths.Count; i++)
		{
			GameObject gameObject = GameObject.Find(permanentCache.objectPaths.get_Item(i));
			if (gameObject != null)
			{
				runtimeParticleCache.set_Item(gameObject, permanentCache.particleColors.get_Item(i));
				runtimeLightCache.set_Item(gameObject, permanentCache.lightColors.get_Item(i));
			}
		}
	}

	public void SaveRuntimeToPermanent()
	{
		permanentCache.objectPaths.Clear();
		permanentCache.particleColors.Clear();
		permanentCache.lightColors.Clear();
		foreach (KeyValuePair<GameObject, Color> item in runtimeParticleCache)
		{
			if (item.Key != null)
			{
				permanentCache.objectPaths.Add(GetObjectPath(item.Key));
				permanentCache.particleColors.Add(item.Value);
				if (runtimeLightCache.TryGetValue(item.Key, out var value))
				{
					permanentCache.lightColors.Add(value);
				}
				else
				{
					permanentCache.lightColors.Add(Color.white);
				}
			}
		}
		Debug.Log($"永久缓存已更新: {permanentCache.objectPaths.Count}个对象");
	}

	public void ClearAllCache()
	{
		permanentCache.objectPaths.Clear();
		permanentCache.particleColors.Clear();
		permanentCache.lightColors.Clear();
		runtimeParticleCache.Clear();
		runtimeLightCache.Clear();
		Debug.Log("所有缓存已清除");
		CacheAllChildren();
	}

	private void CacheAllChildren()
	{
		allChildren.Clear();
		GetAllChildrenRecursive(transform);
		foreach (GameObject allChild in allChildren)
		{
			if (!(allChild == null) && !cullingList.Contains(allChild))
			{
				ParticleSystem component = allChild.GetComponent<ParticleSystem>();
				if (component != null && !runtimeParticleCache.ContainsKey(allChild))
				{
					runtimeParticleCache.set_Item(allChild, component.main.startColor.color);
				}
				Light component2 = allChild.GetComponent<Light>();
				if (component2 != null && !runtimeLightCache.ContainsKey(allChild))
				{
					runtimeLightCache.set_Item(allChild, component2.color);
				}
			}
		}
	}

	private void GetAllChildrenRecursive(Transform parent)
	{
		foreach (Transform item in parent)
		{
			if (!(item == null) && !cullingList.Contains(item.gameObject))
			{
				allChildren.Add(item.gameObject);
				GetAllChildrenRecursive(item);
			}
		}
	}

	private void ApplyColor(Color targetColor)
	{
		foreach (GameObject allChild in allChildren)
		{
			if (!(allChild == null) && !cullingList.Contains(allChild))
			{
				ApplyParticleColor(allChild, targetColor);
				ApplyLightColor(allChild, targetColor);
			}
		}
	}

	private void ApplyParticleColor(GameObject child, Color targetColor)
	{
		ParticleSystem component = child.GetComponent<ParticleSystem>();
		if (!(component != null))
		{
			return;
		}
		ParticleSystem.MainModule main = component.main;
		Color value2;
		if (currentColorType == ColorPresetType.Original)
		{
			if (runtimeParticleCache.TryGetValue(child, out var value))
			{
				main.startColor = value;
			}
		}
		else if (runtimeParticleCache.TryGetValue(child, out value2))
		{
			Color color = DesaturateAndMultiply(value2, targetColor);
			color.a = value2.a;
			main.startColor = color;
		}
		else
		{
			main.startColor = targetColor;
		}
	}

	private void ApplyLightColor(GameObject child, Color targetColor)
	{
		Light component = child.GetComponent<Light>();
		if (component != null)
		{
			component.color = ((currentColorType == ColorPresetType.Original && runtimeLightCache.TryGetValue(child, out var value)) ? value : targetColor);
		}
	}

	private Color DesaturateAndMultiply(Color original, Color target)
	{
		float grayscale = original.grayscale;
		Color color = Color.Lerp(original, new Color(grayscale, grayscale, grayscale), desaturationAmount);
		return new Color(color.r * target.r, color.g * target.g, color.b * target.b, original.a);
	}

	private void RestoreOriginalColors()
	{
		foreach (GameObject allChild in allChildren)
		{
			if (!(allChild == null))
			{
				ParticleSystem component = allChild.GetComponent<ParticleSystem>();
				ParticleSystem.MainModule main = component.main;
				if (component != null && runtimeParticleCache.TryGetValue(allChild, out var value))
				{
					main.startColor = value;
				}
				Light component2 = allChild.GetComponent<Light>();
				if (component2 != null && runtimeLightCache.TryGetValue(allChild, out var value2))
				{
					component2.color = value2;
				}
			}
		}
	}

	private void OnValidate()
	{
	}

	private Color GetCurrentColor()
	{
		if (currentColorType == ColorPresetType.Original)
		{
			return Color.clear;
		}
		foreach (ColorPreset colorPreset in colorPresets)
		{
			if (colorPreset.type == currentColorType)
			{
				return colorPreset.hdrColor;
			}
		}
		return Color.white;
	}

	private string GetObjectPath(GameObject obj)
	{
		if (obj.transform.parent == null)
		{
			return obj.name;
		}
		return GetObjectPath(obj.transform.parent.gameObject) + "/" + obj.name;
	}

	[ContextMenu("保存永久缓存")]
	private void EditorSaveCache()
	{
		SaveRuntimeToPermanent();
	}

	[ContextMenu("清除所有缓存")]
	private void EditorClearCache()
	{
		ClearAllCache();
	}

	[ContextMenu("刷新子物体")]
	private void RefreshChildren()
	{
		CacheAllChildren();
	}

	[ContextMenu("打印缓存状态")]
	private void PrintCacheStatus()
	{
		Debug.Log($"粒子缓存: {runtimeParticleCache.Count}\n" + $"灯光缓存: {runtimeLightCache.Count}\n" + $"永久缓存: {permanentCache.objectPaths.Count}");
	}
}
