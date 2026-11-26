using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Lens.Framework.Manager;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Lens.Framework.Tools;

public class AtlasReferenceInspector : MonoBehaviour
{
	[Header("检查设置")]
	[SerializeField]
	private Transform m_rootNode;

	[SerializeField]
	private bool m_includeInactive = true;

	[SerializeField]
	private bool m_autoRefresh;

	[SerializeField]
	private float m_refreshInterval = 2f;

	[Header("显示设置")]
	[SerializeField]
	private bool m_showDetails = true;

	[SerializeField]
	private bool m_showStatistics = true;

	[SerializeField]
	private bool m_groupByAtlasType;

	[Header("过滤设置")]
	[SerializeField]
	private ETextureReadType m_filterType = ETextureReadType.DynamicAtlas;

	[SerializeField]
	private bool m_enableFilter;

	[Header("忽略节点设置")]
	[SerializeField]
	private bool m_enableIgnoreNodes = true;

	[SerializeField]
	private List<IgnoreNodeConfig> m_ignoreNodeConfigs = new List<IgnoreNodeConfig>();

	[SerializeField]
	private bool m_useDefaultIgnoreList;

	private List<AtlasReferenceInfo> m_referenceInfos = new List<AtlasReferenceInfo>();

	private AtlasUsageStatistics m_statistics = new AtlasUsageStatistics();

	private Dictionary<ETextureReadType, List<AtlasReferenceInfo>> m_groupedInfos = new Dictionary<ETextureReadType, List<AtlasReferenceInfo>>();

	private float m_lastRefreshTime;

	private bool m_isDirty = true;

	private Dictionary<Sprite, string> m_spriteAtlasCache = new Dictionary<Sprite, string>();

	private Dictionary<string, SpriteAtlas> m_allSpriteAtlases = new Dictionary<string, SpriteAtlas>();

	private bool m_atlasDataCached;

	private void Start()
	{
		if (m_rootNode == null)
		{
			m_rootNode = transform;
		}
		RefreshInspection();
	}

	private void Update()
	{
		if (m_autoRefresh && Time.time - m_lastRefreshTime > m_refreshInterval)
		{
			RefreshInspection();
		}
	}

	[ContextMenu("刷新检查")]
	public void RefreshInspection()
	{
		if (m_rootNode == null)
		{
			Debug.LogError("根节点未设置！");
			return;
		}
		m_referenceInfos.Clear();
		m_spriteAtlasCache.Clear();
		m_allSpriteAtlases.Clear();
		m_atlasDataCached = false;
		CollectAtlasReferences(m_rootNode);
		CalculateStatistics();
		GroupReferences();
		m_lastRefreshTime = Time.time;
		m_isDirty = false;
		LogResults();
	}

	public void SetRootNode(Transform root)
	{
		m_rootNode = root;
		m_isDirty = true;
	}

	public List<AtlasReferenceInfo> GetReferenceInfos()
	{
		if (m_isDirty)
		{
			RefreshInspection();
		}
		return m_referenceInfos;
	}

	public AtlasUsageStatistics GetStatistics()
	{
		if (m_isDirty)
		{
			RefreshInspection();
		}
		return m_statistics;
	}

	[ContextMenu("分析图集内容")]
	public void AnalyzeAtlasContents()
	{
		CacheAllSpriteAtlases();
		Debug.Log("=== SpriteAtlas 内容分析 ===");
		foreach (KeyValuePair<string, SpriteAtlas> allSpriteAtlase in m_allSpriteAtlases)
		{
			string key = allSpriteAtlase.Key;
			SpriteAtlas value = allSpriteAtlase.Value;
			if (value == null)
			{
				continue;
			}
			Debug.Log("\n\ud83d\udce6 Atlas: " + key);
			try
			{
				List<Sprite> list = FindSceneSpritesFromAtlas(value);
				if (list.Count > 0)
				{
					Debug.Log($"  在当前场景中发现 {list.Count} 个sprite:");
					foreach (Sprite item in list)
					{
						Debug.Log("    • " + item.name + " (texture: " + item.texture.name + ")");
					}
				}
				else
				{
					Debug.Log("  在当前场景中未发现使用此图集的sprite");
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("  分析失败: " + ex.Message);
			}
		}
	}

	private List<Sprite> FindSceneSpritesFromAtlas(SpriteAtlas atlas)
	{
		List<Sprite> list = new List<Sprite>();
		Image[] array = UnityEngine.Object.FindObjectsOfType<Image>(includeInactive: true);
		foreach (Image image in array)
		{
			if (!(image.sprite != null) || !image.sprite.packed)
			{
				continue;
			}
			try
			{
				Sprite sprite = atlas.GetSprite(image.sprite.name);
				if (sprite != null && IsSameSpriteContent(image.sprite, sprite))
				{
					list.Add(image.sprite);
				}
			}
			catch
			{
			}
		}
		HashSet<Sprite> hashSet = new HashSet<Sprite>();
		List<Sprite> list2 = new List<Sprite>();
		foreach (Sprite item in list)
		{
			if (hashSet.Add(item))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public Dictionary<string, Dictionary<string, int>> GetAtlasNamesSummary()
	{
		if (m_isDirty)
		{
			RefreshInspection();
		}
		Dictionary<string, Dictionary<string, int>> dictionary = new Dictionary<string, Dictionary<string, int>>();
		List<AtlasReferenceInfo> list = new List<AtlasReferenceInfo>();
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (referenceInfo.isValid)
			{
				list.Add(referenceInfo);
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
		foreach (AtlasReferenceInfo item in list)
		{
			string displayAtlasName = item.GetDisplayAtlasName();
			if (string.IsNullOrEmpty(displayAtlasName))
			{
				continue;
			}
			switch (item.textureType)
			{
			case ETextureReadType.DynamicAtlas:
				if (!dictionary2.ContainsKey(displayAtlasName))
				{
					dictionary2.set_Item(displayAtlasName, 0);
				}
				dictionary2.get_Item(displayAtlasName)++;
				break;
			case ETextureReadType.SpriteAtlas:
				if (!dictionary3.ContainsKey(displayAtlasName))
				{
					dictionary3.set_Item(displayAtlasName, 0);
				}
				dictionary3.get_Item(displayAtlasName)++;
				break;
			default:
				if (!dictionary4.ContainsKey(displayAtlasName))
				{
					dictionary4.set_Item(displayAtlasName, 0);
				}
				dictionary4.get_Item(displayAtlasName)++;
				break;
			}
		}
		dictionary.set_Item("DynamicAtlas", dictionary2);
		dictionary.set_Item("StaticAtlas", dictionary3);
		dictionary.set_Item("Other", dictionary4);
		return dictionary;
	}

	private void CollectAtlasReferences(Transform root)
	{
		CollectAtlasReferencesRecursive(root);
	}

	private void CollectAtlasReferencesRecursive(Transform node)
	{
		if (ShouldIgnoreNode(node.name))
		{
			return;
		}
		bool flag = false;
		LImage[] components = node.GetComponents<LImage>();
		foreach (LImage lImage in components)
		{
			if (lImage.sprite == null)
			{
				continue;
			}
			AtlasReferenceInfo atlasReferenceInfo = CreateReferenceInfo(lImage);
			if (atlasReferenceInfo != null)
			{
				m_referenceInfos.Add(atlasReferenceInfo);
				if (atlasReferenceInfo.textureType == ETextureReadType.DynamicAtlas || (atlasReferenceInfo.textureType == ETextureReadType.SpriteAtlas && !string.IsNullOrEmpty(atlasReferenceInfo.atlasName)))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			Image[] components2 = node.GetComponents<Image>();
			foreach (Image image in components2)
			{
				if (!(image.sprite == null))
				{
					AtlasReferenceInfo atlasReferenceInfo2 = CreateReferenceInfo(image);
					if (atlasReferenceInfo2 != null)
					{
						m_referenceInfos.Add(atlasReferenceInfo2);
					}
				}
			}
		}
		for (int j = 0; j < node.childCount; j++)
		{
			Transform child = node.GetChild(j);
			if (m_includeInactive || child.gameObject.activeInHierarchy)
			{
				CollectAtlasReferencesRecursive(child);
			}
		}
	}

	private AtlasReferenceInfo CreateReferenceInfo(LImage lImage)
	{
		if (lImage == null)
		{
			return null;
		}
		AtlasReferenceInfo atlasReferenceInfo = new AtlasReferenceInfo
		{
			nodePath = GetNodePath(lImage.transform),
			componentType = "LImage",
			gameObject = lImage.gameObject,
			isValid = (lImage.sprite != null)
		};
		if (lImage.sprite != null)
		{
			atlasReferenceInfo.spriteName = lImage.sprite.name;
			atlasReferenceInfo.textureSize = new Vector2Int(lImage.sprite.texture.width, lImage.sprite.texture.height);
			atlasReferenceInfo.memorySize = CalculateTextureMemorySize(lImage.sprite.texture);
			FieldInfo field = typeof(LImage).GetField("m_resourceHandle", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null && field.GetValue(lImage) is TextureHandleWrapper textureHandleWrapper)
			{
				atlasReferenceInfo.textureType = textureHandleWrapper.textureReadType;
				atlasReferenceInfo.texturePath = textureHandleWrapper.path;
				if (textureHandleWrapper.dynamicHandle != null && textureHandleWrapper.dynamicHandle.IsValid())
				{
					atlasReferenceInfo.atlasLogicType = textureHandleWrapper.dynamicHandle.identifier.logicType;
					atlasReferenceInfo.atlasName = $"DynamicAtlas_{atlasReferenceInfo.atlasLogicType}";
				}
				else if (textureHandleWrapper.atlasHandle.IsValid)
				{
					SpriteAtlas asset = textureHandleWrapper.atlasHandle.GetAsset<SpriteAtlas>();
					if (asset != null)
					{
						atlasReferenceInfo.atlasName = asset.name;
					}
				}
			}
		}
		return atlasReferenceInfo;
	}

	private AtlasReferenceInfo CreateReferenceInfo(Image image)
	{
		if (image == null)
		{
			return null;
		}
		AtlasReferenceInfo atlasReferenceInfo = new AtlasReferenceInfo
		{
			nodePath = GetNodePath(image.transform),
			componentType = "Image",
			gameObject = image.gameObject,
			textureType = ETextureReadType.DefaultSprite,
			isValid = (image.sprite != null)
		};
		if (image.sprite != null)
		{
			atlasReferenceInfo.spriteName = image.sprite.name;
			atlasReferenceInfo.textureSize = new Vector2Int(image.sprite.texture.width, image.sprite.texture.height);
			atlasReferenceInfo.memorySize = CalculateTextureMemorySize(image.sprite.texture);
			if (image.sprite.packed)
			{
				AtlasLookupResult spriteAtlasNameWithValidation = GetSpriteAtlasNameWithValidation(image.sprite);
				if (spriteAtlasNameWithValidation.isValid)
				{
					atlasReferenceInfo.textureType = ETextureReadType.SpriteAtlas;
					atlasReferenceInfo.atlasName = spriteAtlasNameWithValidation.atlasName;
				}
				else
				{
					atlasReferenceInfo.textureType = ETextureReadType.DefaultSprite;
					atlasReferenceInfo.atlasName = spriteAtlasNameWithValidation.atlasName;
				}
			}
		}
		return atlasReferenceInfo;
	}

	private string GetNodePath(Transform transform)
	{
		string text = transform.name;
		Transform parent = transform.parent;
		while (parent != null && parent != m_rootNode)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}

	private long CalculateTextureMemorySize(Texture2D texture)
	{
		if (texture == null)
		{
			return 0L;
		}
		return texture.width * texture.height * 4;
	}

	private string GetSpriteAtlasName(Sprite sprite)
	{
		if (sprite == null || !sprite.packed)
		{
			return "DirectSprite";
		}
		try
		{
			if (!m_spriteAtlasCache.ContainsKey(sprite))
			{
				string text = FindSpriteAtlasName(sprite);
				m_spriteAtlasCache.set_Item(sprite, text);
				if (m_showDetails && text.StartsWith("PackedAtlas_"))
				{
					Debug.LogWarning("[图集查找] Sprite '" + sprite.name + "' 未找到对应图集，使用后备名称: " + text);
				}
			}
			return m_spriteAtlasCache.get_Item(sprite);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("获取SpriteAtlas名称失败 (Sprite: " + sprite.name + "): " + ex.Message);
			return "PackedAtlas_Unknown";
		}
	}

	private AtlasLookupResult GetSpriteAtlasNameWithValidation(Sprite sprite)
	{
		if (sprite == null || !sprite.packed)
		{
			return new AtlasLookupResult("DirectSprite", isValid: false);
		}
		try
		{
			string text = FindSpriteAtlasNameWithValidation(sprite, out var isValid);
			if (m_showDetails)
			{
				if (isValid)
				{
					Debug.Log("[图集验证] Sprite '" + sprite.name + "' 成功找到图集: " + text);
				}
				else
				{
					Debug.LogWarning("[图集验证] Sprite '" + sprite.name + "' 未找到对应图集，使用后备名称: " + text);
				}
			}
			return new AtlasLookupResult(text, isValid);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("获取SpriteAtlas名称失败 (Sprite: " + sprite.name + "): " + ex.Message);
			return new AtlasLookupResult("PackedAtlas_Unknown", isValid: false);
		}
	}

	private void CacheAllSpriteAtlases()
	{
		if (m_atlasDataCached)
		{
			return;
		}
		m_allSpriteAtlases.Clear();
		SpriteAtlas[] array = Resources.FindObjectsOfTypeAll<SpriteAtlas>();
		foreach (SpriteAtlas spriteAtlas in array)
		{
			if (spriteAtlas != null && !string.IsNullOrEmpty(spriteAtlas.name))
			{
				m_allSpriteAtlases.set_Item(spriteAtlas.name, spriteAtlas);
			}
		}
		m_atlasDataCached = true;
		if (m_showDetails)
		{
			Debug.Log($"[图集缓存] 找到 {m_allSpriteAtlases.Count} 个SpriteAtlas:");
			{
				foreach (string key in m_allSpriteAtlases.Keys)
				{
					Debug.Log("  • " + key);
				}
				return;
			}
		}
		Debug.Log($"缓存了 {m_allSpriteAtlases.Count} 个SpriteAtlas");
	}

	private string FindSpriteAtlasName(Sprite sprite)
	{
		CacheAllSpriteAtlases();
		string text = sprite.name;
		if (m_showDetails)
		{
			Debug.Log($"[开始查找] Sprite: '{text}', Texture: '{sprite.texture.name}', Packed: {sprite.packed}");
		}
		string text2 = TryExactNameMatch(sprite);
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		string text3 = TryVariantNameMatch(sprite);
		if (!string.IsNullOrEmpty(text3))
		{
			return text3;
		}
		string text4 = TryTextureBasedMatch(sprite);
		if (!string.IsNullOrEmpty(text4))
		{
			return text4;
		}
		string text5 = TryReflectionBasedMatch(sprite);
		if (!string.IsNullOrEmpty(text5))
		{
			return text5;
		}
		if (m_showDetails)
		{
			Debug.LogWarning("[查找失败] 无法为 Sprite '" + text + "' 找到对应的SpriteAtlas");
			Debug.LogWarning($"  可用图集数量: {m_allSpriteAtlases.Count}");
			Debug.LogWarning($"  纹理信息: {sprite.texture.name} ({sprite.texture.width}x{sprite.texture.height})");
		}
		return "StaticAtlas_" + sprite.texture.name;
	}

	private string FindSpriteAtlasNameWithValidation(Sprite sprite, out bool isValid)
	{
		CacheAllSpriteAtlases();
		string text = sprite.name;
		isValid = false;
		if (m_showDetails)
		{
			Debug.Log($"[开始验证查找] Sprite: '{text}', Texture: '{sprite.texture.name}', Packed: {sprite.packed}");
		}
		string text2 = TryExactNameMatch(sprite);
		if (!string.IsNullOrEmpty(text2))
		{
			isValid = true;
			return text2;
		}
		string text3 = TryVariantNameMatch(sprite);
		if (!string.IsNullOrEmpty(text3))
		{
			isValid = true;
			return text3;
		}
		string text4 = TryTextureBasedMatch(sprite);
		if (!string.IsNullOrEmpty(text4))
		{
			isValid = true;
			return text4;
		}
		string text5 = TryReflectionBasedMatch(sprite);
		if (!string.IsNullOrEmpty(text5))
		{
			isValid = true;
			return text5;
		}
		if (m_showDetails)
		{
			Debug.LogWarning("[验证查找失败] 无法为 Sprite '" + text + "' 找到对应的SpriteAtlas");
			Debug.LogWarning($"  可用图集数量: {m_allSpriteAtlases.Count}");
			Debug.LogWarning($"  纹理信息: {sprite.texture.name} ({sprite.texture.width}x{sprite.texture.height})");
		}
		isValid = false;
		return "StaticAtlas_" + sprite.texture.name;
	}

	private string TryExactNameMatch(Sprite sprite)
	{
		string text = sprite.name;
		foreach (KeyValuePair<string, SpriteAtlas> allSpriteAtlase in m_allSpriteAtlases)
		{
			string key = allSpriteAtlase.Key;
			SpriteAtlas value = allSpriteAtlase.Value;
			if (value == null)
			{
				continue;
			}
			try
			{
				Sprite sprite2 = value.GetSprite(text);
				if (sprite2 != null && IsSameSpriteContent(sprite, sprite2))
				{
					if (m_showDetails)
					{
						Debug.Log("[精确匹配] Sprite '" + text + "' -> Atlas '" + key + "'");
					}
					return key;
				}
			}
			catch (Exception ex)
			{
				if (m_showDetails)
				{
					Debug.LogWarning("[精确匹配异常] Atlas '" + key + "': " + ex.Message);
				}
			}
		}
		return null;
	}

	private string TryVariantNameMatch(Sprite sprite)
	{
		string text = sprite.name;
		List<string> list = GenerateSpriteNameVariants(text);
		if (m_showDetails)
		{
			Debug.Log(string.Format("[变体匹配] 生成 {0} 个名称变体: {1}", list.Count, string.Join(", ", list)));
		}
		foreach (KeyValuePair<string, SpriteAtlas> allSpriteAtlase in m_allSpriteAtlases)
		{
			string key = allSpriteAtlase.Key;
			SpriteAtlas value = allSpriteAtlase.Value;
			if (value == null)
			{
				continue;
			}
			foreach (string item in list)
			{
				if (item == text)
				{
					continue;
				}
				try
				{
					Sprite sprite2 = value.GetSprite(item);
					if (sprite2 != null && IsSameSpriteContent(sprite, sprite2))
					{
						if (m_showDetails)
						{
							Debug.Log("[变体匹配] Sprite '" + text + "' -> Atlas '" + key + "' (变体: '" + item + "')");
						}
						return key;
					}
				}
				catch
				{
				}
			}
		}
		return null;
	}

	private string TryTextureBasedMatch(Sprite sprite)
	{
		string name = sprite.texture.name;
		foreach (KeyValuePair<string, SpriteAtlas> allSpriteAtlase in m_allSpriteAtlases)
		{
			string key = allSpriteAtlase.Key;
			if (IsSimilarName(key, name))
			{
				if (m_showDetails)
				{
					Debug.Log("[纹理匹配] Sprite '" + sprite.name + "' -> Atlas '" + key + "' (基于纹理名称相似性)");
				}
				return key;
			}
		}
		return null;
	}

	private string TryReflectionBasedMatch(Sprite sprite)
	{
		try
		{
			foreach (KeyValuePair<string, SpriteAtlas> allSpriteAtlase in m_allSpriteAtlases)
			{
				string key = allSpriteAtlase.Key;
				SpriteAtlas value = allSpriteAtlase.Value;
				if (!(value == null) && TryMatchSpriteByTexture(sprite, value))
				{
					if (m_showDetails)
					{
						Debug.Log("[反射匹配] Sprite '" + sprite.name + "' -> Atlas '" + key + "' (基于纹理比较)");
					}
					return key;
				}
			}
		}
		catch (Exception ex)
		{
			if (m_showDetails)
			{
				Debug.LogWarning("[反射匹配异常] " + ex.Message);
			}
		}
		return null;
	}

	private bool TryMatchSpriteByTexture(Sprite sprite, SpriteAtlas atlas)
	{
		try
		{
			Texture2D texture = sprite.texture;
			Rect rect = sprite.rect;
			string[] array = sprite.name.Split('/');
			string text = ((array.Length != 0) ? array[^1] : sprite.name);
			string[] array2 = new string[4]
			{
				sprite.name,
				Path.GetFileNameWithoutExtension(sprite.name),
				sprite.name.Replace("(Clone)", "").Trim(),
				text
			};
			HashSet<string> hashSet = new HashSet<string>();
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				if (!hashSet.Add(text2) || string.IsNullOrEmpty(text2))
				{
					continue;
				}
				try
				{
					Sprite sprite2 = atlas.GetSprite(text2);
					if (sprite2 != null && (sprite2.texture.name.Equals(texture.name, StringComparison.OrdinalIgnoreCase) || (sprite2.rect.width == rect.width && sprite2.rect.height == rect.height)))
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private List<string> GenerateSpriteNameVariants(string originalName)
	{
		HashSet<string> hashSet = new HashSet<string> { originalName };
		string[] array = new string[8] { "(Clone)", " (Clone)", "_clone", "_Clone", "_copy", "_Copy", " (1)", "(1)" };
		foreach (string text in array)
		{
			if (originalName.Contains(text))
			{
				hashSet.Add(originalName.Replace(text, ""));
			}
		}
		if (originalName.Contains("/"))
		{
			string[] array2 = originalName.Split('/');
			hashSet.Add(array2[^1]);
			for (int j = 1; j < array2.Length; j++)
			{
				string item = string.Join("/", array2.Skip(j));
				hashSet.Add(item);
			}
			if (originalName.StartsWith("Assets/"))
			{
				hashSet.Add(originalName.Substring(7));
			}
		}
		if (originalName.Contains("\\"))
		{
			string[] array3 = originalName.Split('\\');
			hashSet.Add(array3[^1]);
			for (int k = 1; k < array3.Length; k++)
			{
				string item2 = string.Join("\\", array3.Skip(k));
				hashSet.Add(item2);
			}
		}
		foreach (string item4 in new List<string>(hashSet))
		{
			if (item4.Contains("."))
			{
				string item3 = item4.Substring(0, item4.LastIndexOf('.'));
				hashSet.Add(item3);
			}
		}
		string[] array4 = new string[11]
		{
			"Assets/", "UI/", "Sprites/", "Textures/", "Images/", "Icon/", "Icons/", "Assets/UI/", "Assets/Sprites/", "Assets/Textures/",
			"Assets/Images/"
		};
		foreach (string item5 in new List<string>(hashSet))
		{
			array = array4;
			foreach (string text2 in array)
			{
				if (!item5.StartsWith(text2))
				{
					hashSet.Add(text2 + item5);
				}
			}
		}
		foreach (string item6 in new List<string>(hashSet))
		{
			if (item6.Contains("_"))
			{
				hashSet.Add(item6.Replace("_", "-"));
				hashSet.Add(item6.Replace("_", " "));
				hashSet.Add(item6.Replace("_", ""));
			}
			if (item6.Contains("-"))
			{
				hashSet.Add(item6.Replace("-", "_"));
				hashSet.Add(item6.Replace("-", " "));
				hashSet.Add(item6.Replace("-", ""));
			}
			if (item6.Contains(" "))
			{
				hashSet.Add(item6.Replace(" ", "_"));
				hashSet.Add(item6.Replace(" ", "-"));
				hashSet.Add(item6.Replace(" ", ""));
			}
		}
		foreach (string item7 in new List<string>(hashSet))
		{
			if (!string.IsNullOrEmpty(item7))
			{
				hashSet.Add(item7.ToLowerInvariant());
				hashSet.Add(item7.ToUpperInvariant());
				if (item7.Length > 1)
				{
					hashSet.Add(char.ToUpperInvariant(item7.get_Chars(0)) + item7.Substring(1).ToLowerInvariant());
				}
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		List<string> list = new List<string>();
		foreach (string item8 in hashSet)
		{
			if (!string.IsNullOrEmpty(item8) && hashSet2.Add(item8))
			{
				list.Add(item8);
				if (list.Count >= 10)
				{
					break;
				}
			}
		}
		return list;
	}

	private bool IsSameSpriteContent(Sprite sprite1, Sprite sprite2)
	{
		if (sprite1 == null || sprite2 == null)
		{
			return false;
		}
		if (sprite1.GetInstanceID() == sprite2.GetInstanceID())
		{
			return true;
		}
		if (sprite1.texture == sprite2.texture && sprite1.rect == sprite2.rect && sprite1.pivot == sprite2.pivot)
		{
			return true;
		}
		return false;
	}

	private bool IsSimilarName(string name1, string name2)
	{
		if (string.IsNullOrEmpty(name1) || string.IsNullOrEmpty(name2))
		{
			return false;
		}
		name1 = name1.ToLower();
		name2 = name2.ToLower();
		if (name1.Contains(name2) || name2.Contains(name1))
		{
			return true;
		}
		string text = name1.Replace("_", "").Replace("-", "").Replace(" ", "");
		string text2 = name2.Replace("_", "").Replace("-", "").Replace(" ", "");
		if (text.Contains(text2) || text2.Contains(text))
		{
			return true;
		}
		return false;
	}

	private void CalculateStatistics()
	{
		m_statistics = new AtlasUsageStatistics();
		m_statistics.totalNodes = m_referenceInfos.Count;
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (!referenceInfo.isValid)
			{
				m_statistics.invalidCount++;
				continue;
			}
			m_statistics.totalMemoryUsage += referenceInfo.memorySize;
			switch (referenceInfo.textureType)
			{
			case ETextureReadType.DynamicAtlas:
				m_statistics.dynamicAtlasCount++;
				if (!m_statistics.dynamicAtlasTypeCount.ContainsKey(referenceInfo.atlasLogicType))
				{
					m_statistics.dynamicAtlasTypeCount.set_Item(referenceInfo.atlasLogicType, 0);
				}
				m_statistics.dynamicAtlasTypeCount.get_Item(referenceInfo.atlasLogicType)++;
				break;
			case ETextureReadType.SpriteAtlas:
				m_statistics.staticAtlasCount++;
				if (!string.IsNullOrEmpty(referenceInfo.atlasName))
				{
					if (!m_statistics.staticAtlasUsageCount.ContainsKey(referenceInfo.atlasName))
					{
						m_statistics.staticAtlasUsageCount.set_Item(referenceInfo.atlasName, 0);
					}
					m_statistics.staticAtlasUsageCount.get_Item(referenceInfo.atlasName)++;
				}
				break;
			case ETextureReadType.DefaultSprite:
				m_statistics.directSpriteCount++;
				break;
			}
		}
	}

	private void GroupReferences()
	{
		m_groupedInfos.Clear();
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (!m_groupedInfos.ContainsKey(referenceInfo.textureType))
			{
				m_groupedInfos.set_Item(referenceInfo.textureType, new List<AtlasReferenceInfo>());
			}
			m_groupedInfos.get_Item(referenceInfo.textureType).Add(referenceInfo);
		}
	}

	private void LogResults()
	{
		Debug.Log("=== 图集引用检查结果 (根节点: " + m_rootNode.name + ") ===");
		Debug.Log($"总节点数: {m_statistics.totalNodes}");
		Debug.Log($"动态图集: {m_statistics.dynamicAtlasCount}");
		Debug.Log($"静态图集: {m_statistics.staticAtlasCount}");
		Debug.Log($"直接纹理: {m_statistics.directSpriteCount}");
		Debug.Log($"无效引用: {m_statistics.invalidCount}");
		Debug.Log($"估算内存: {(float)m_statistics.totalMemoryUsage / 1048576f:F2} MB");
		ShowAtlasSummary();
		ShowAtlasNamesSummary();
		if (m_enableIgnoreNodes)
		{
			List<IgnoreNodeConfig> list = m_ignoreNodeConfigs.FindAll((IgnoreNodeConfig config) => config.enabled);
			Debug.Log($"忽略节点规则: {list.Count} 条启用");
			if (list.Count > 0)
			{
				Debug.Log("忽略规则详情:");
				foreach (IgnoreNodeConfig item in list)
				{
					Debug.Log($"  {item.matchMode}: '{item.matchString}' - {item.description}");
				}
			}
		}
		if (!m_showDetails)
		{
			return;
		}
		ShowDetailedAtlasInfo();
		foreach (KeyValuePair<ETextureReadType, List<AtlasReferenceInfo>> groupedInfo in m_groupedInfos)
		{
			Debug.Log($"\n--- {groupedInfo.Key} ({groupedInfo.Value.Count}个) ---");
			int num = ((groupedInfo.Value.Count > 10) ? 10 : groupedInfo.Value.Count);
			for (int num2 = 0; num2 < num; num2++)
			{
				Debug.Log("  " + groupedInfo.Value.get_Item(num2).GetDisplayInfo());
			}
			if (groupedInfo.Value.Count > 10)
			{
				Debug.Log($"  ... 还有 {groupedInfo.Value.Count - 10} 个");
			}
		}
	}

	private void InitializeDefaultIgnoreList()
	{
	}

	public void AddDefaultIgnoreConfigs()
	{
		if (m_ignoreNodeConfigs.Count > 0)
		{
			Debug.LogWarning("忽略配置列表不为空，是否确定要添加默认配置？");
			return;
		}
		List<IgnoreNodeConfig> list = new List<IgnoreNodeConfig>
		{
			new IgnoreNodeConfig("EventSystem", ENodeNameMatchMode.ExactMatch, "Unity事件系统"),
			new IgnoreNodeConfig("StandaloneInputModule", ENodeNameMatchMode.ExactMatch, "输入模块"),
			new IgnoreNodeConfig("GraphicRaycaster", ENodeNameMatchMode.ExactMatch, "图形射线检测器"),
			new IgnoreNodeConfig("DOTween", ENodeNameMatchMode.StartsWith, "DOTween相关节点"),
			new IgnoreNodeConfig("Temp_", ENodeNameMatchMode.StartsWith, "临时节点"),
			new IgnoreNodeConfig("Debug", ENodeNameMatchMode.StartsWith, "调试节点"),
			new IgnoreNodeConfig("_Mask", ENodeNameMatchMode.EndsWith, "遮罩节点"),
			new IgnoreNodeConfig("_Helper", ENodeNameMatchMode.EndsWith, "辅助节点"),
			new IgnoreNodeConfig("Outline", ENodeNameMatchMode.Contains, "描边相关节点"),
			new IgnoreNodeConfig("Shadow", ENodeNameMatchMode.Contains, "阴影相关节点"),
			new IgnoreNodeConfig("SafeArea", ENodeNameMatchMode.ExactMatch, "安全区域节点"),
			new IgnoreNodeConfig("Viewport", ENodeNameMatchMode.ExactMatch, "滚动视口节点"),
			new IgnoreNodeConfig("Content", ENodeNameMatchMode.ExactMatch, "滚动内容节点"),
			new IgnoreNodeConfig("Scrollbar", ENodeNameMatchMode.Contains, "滚动条相关节点"),
			new IgnoreNodeConfig("Handle Slide Area", ENodeNameMatchMode.ExactMatch, "滑动条区域"),
			new IgnoreNodeConfig("Background", ENodeNameMatchMode.ExactMatch, "背景节点")
		};
		m_ignoreNodeConfigs.AddRange(list);
		Debug.Log($"已添加 {list.Count} 条默认忽略配置");
	}

	private bool ShouldIgnoreNode(string nodeName)
	{
		if (!m_enableIgnoreNodes || string.IsNullOrEmpty(nodeName))
		{
			return false;
		}
		foreach (IgnoreNodeConfig ignoreNodeConfig in m_ignoreNodeConfigs)
		{
			if (ignoreNodeConfig.enabled && !string.IsNullOrEmpty(ignoreNodeConfig.matchString) && ignoreNodeConfig.matchMode switch
			{
				ENodeNameMatchMode.ExactMatch => nodeName.Equals(ignoreNodeConfig.matchString, StringComparison.OrdinalIgnoreCase), 
				ENodeNameMatchMode.Contains => nodeName.Contains(ignoreNodeConfig.matchString, StringComparison.OrdinalIgnoreCase), 
				ENodeNameMatchMode.StartsWith => nodeName.StartsWith(ignoreNodeConfig.matchString, StringComparison.OrdinalIgnoreCase), 
				ENodeNameMatchMode.EndsWith => nodeName.EndsWith(ignoreNodeConfig.matchString, StringComparison.OrdinalIgnoreCase), 
				ENodeNameMatchMode.Regex => IsRegexMatch(nodeName, ignoreNodeConfig.matchString), 
				_ => false, 
			})
			{
				return true;
			}
		}
		return false;
	}

	private bool IsRegexMatch(string input, string pattern)
	{
		try
		{
			return Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void AddIgnoreNodeConfig(string matchString, ENodeNameMatchMode mode = ENodeNameMatchMode.ExactMatch, string description = "")
	{
		IgnoreNodeConfig item = new IgnoreNodeConfig(matchString, mode, description);
		m_ignoreNodeConfigs.Add(item);
	}

	public void ClearIgnoreNodeConfigs()
	{
		m_ignoreNodeConfigs.Clear();
	}

	public List<IgnoreNodeConfig> GetIgnoreNodeConfigs()
	{
		return new List<IgnoreNodeConfig>(m_ignoreNodeConfigs);
	}

	private void ShowAtlasSummary()
	{
		List<AtlasReferenceInfo> list = new List<AtlasReferenceInfo>();
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (referenceInfo.isValid)
			{
				list.Add(referenceInfo);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<string, List<AtlasReferenceInfo>> dictionary = new Dictionary<string, List<AtlasReferenceInfo>>();
		foreach (AtlasReferenceInfo item in list)
		{
			string displayAtlasName = item.GetDisplayAtlasName();
			if (!dictionary.TryGetValue(displayAtlasName, out var value))
			{
				value = new List<AtlasReferenceInfo>();
				dictionary.set_Item(displayAtlasName, value);
			}
			value.Add(item);
		}
		List<KeyValuePair<string, List<AtlasReferenceInfo>>> list2 = new List<KeyValuePair<string, List<AtlasReferenceInfo>>>(dictionary);
		list2.Sort((KeyValuePair<string, List<AtlasReferenceInfo>> a, KeyValuePair<string, List<AtlasReferenceInfo>> b) => b.Value.Count.CompareTo(a.Value.Count));
		int num = ((list2.Count > 10) ? 10 : list2.Count);
		Debug.Log("\n=== 主要图集使用摘要 ===");
		for (int num2 = 0; num2 < num; num2++)
		{
			KeyValuePair<string, List<AtlasReferenceInfo>> keyValuePair = list2.get_Item(num2);
			List<AtlasReferenceInfo> value2 = keyValuePair.Value;
			long num3 = 0L;
			foreach (AtlasReferenceInfo item2 in value2)
			{
				num3 += item2.memorySize;
			}
			Debug.Log($"{keyValuePair.Key}: {value2.Count} sprites, {(float)num3 / 1048576f:F2} MB");
		}
	}

	private void ShowAtlasNamesSummary()
	{
		List<AtlasReferenceInfo> list = new List<AtlasReferenceInfo>();
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (referenceInfo.isValid)
			{
				list.Add(referenceInfo);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		foreach (AtlasReferenceInfo item in list)
		{
			string displayAtlasName = item.GetDisplayAtlasName();
			if (string.IsNullOrEmpty(displayAtlasName))
			{
				continue;
			}
			switch (item.textureType)
			{
			case ETextureReadType.DynamicAtlas:
				if (!dictionary.ContainsKey(displayAtlasName))
				{
					dictionary.set_Item(displayAtlasName, 0);
				}
				dictionary.get_Item(displayAtlasName)++;
				break;
			case ETextureReadType.SpriteAtlas:
				if (!dictionary2.ContainsKey(displayAtlasName))
				{
					dictionary2.set_Item(displayAtlasName, 0);
				}
				dictionary2.get_Item(displayAtlasName)++;
				break;
			default:
				if (!dictionary3.ContainsKey(displayAtlasName))
				{
					dictionary3.set_Item(displayAtlasName, 0);
				}
				dictionary3.get_Item(displayAtlasName)++;
				break;
			}
		}
		int count = dictionary.Count;
		int num = 0;
		foreach (int value in dictionary.Values)
		{
			num += value;
		}
		int count2 = dictionary2.Count;
		int num2 = 0;
		foreach (int value2 in dictionary2.Values)
		{
			num2 += value2;
		}
		int count3 = dictionary3.Count;
		int num3 = 0;
		foreach (int value3 in dictionary3.Values)
		{
			num3 += value3;
		}
		int num4 = count + count2 + count3;
		int num5 = num + num2 + num3;
		Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			dictionary4.set_Item("\ud83d\udcf1" + item2.Key, item2.Value);
		}
		foreach (KeyValuePair<string, int> item3 in dictionary2)
		{
			dictionary4.set_Item("\ud83d\udce6" + item3.Key, item3.Value);
		}
		foreach (KeyValuePair<string, int> item4 in dictionary3)
		{
			dictionary4.set_Item("\ud83d\uddbc\ufe0f" + item4.Key, item4.Value);
		}
		List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>(dictionary4);
		list2.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => b.Value.CompareTo(a.Value));
		StringBuilder stringBuilder = new StringBuilder();
		for (int num6 = 0; num6 < list2.Count; num6++)
		{
			if (num6 > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(list2.get_Item(num6).Key);
			stringBuilder.Append('(');
			stringBuilder.Append(list2.get_Item(num6).Value);
			stringBuilder.Append(')');
		}
		string text = stringBuilder.ToString();
		Debug.Log($"\ud83d\udcca 图集汇总: 动态图集({count}个/{num}次) 静态图集({count2}个/{num2}次) 其他({count3}个/{num3}次) 总计({num4}个/{num5}次)");
		if (dictionary4.Count > 0)
		{
			Debug.Log("\ud83d\udccb 全部图集使用详情: " + text);
		}
	}

	private void ShowDetailedAtlasInfo()
	{
		Dictionary<string, List<AtlasReferenceInfo>> dictionary = new Dictionary<string, List<AtlasReferenceInfo>>();
		foreach (AtlasReferenceInfo referenceInfo in m_referenceInfos)
		{
			if (referenceInfo.isValid)
			{
				string displayAtlasName = referenceInfo.GetDisplayAtlasName();
				if (!dictionary.ContainsKey(displayAtlasName))
				{
					dictionary.set_Item(displayAtlasName, new List<AtlasReferenceInfo>());
				}
				dictionary.get_Item(displayAtlasName).Add(referenceInfo);
			}
		}
		Debug.Log($"\n=== 按图集分组统计 ({dictionary.Count} 个图集) ===");
		List<KeyValuePair<string, List<AtlasReferenceInfo>>> list = new List<KeyValuePair<string, List<AtlasReferenceInfo>>>(dictionary);
		list.Sort((KeyValuePair<string, List<AtlasReferenceInfo>> a, KeyValuePair<string, List<AtlasReferenceInfo>> b) => b.Value.Count.CompareTo(a.Value.Count));
		foreach (KeyValuePair<string, List<AtlasReferenceInfo>> item in list)
		{
			List<AtlasReferenceInfo> value = item.Value;
			long num = 0L;
			float num2 = 0f;
			foreach (AtlasReferenceInfo item2 in value)
			{
				num += item2.memorySize;
				num2 += (float)(item2.textureSize.x * item2.textureSize.y);
			}
			float num3 = ((value.Count > 0) ? (num2 / (float)value.Count) : 0f);
			Debug.Log("\n\ud83d\udcc1 " + item.Key + ":");
			Debug.Log($"   数量: {value.Count} 个sprite");
			Debug.Log($"   总内存: {(float)num / 1048576f:F2} MB");
			Debug.Log($"   平均尺寸: {num3:F0} 像素²");
			List<AtlasReferenceInfo> list2 = new List<AtlasReferenceInfo>(value);
			list2.Sort((AtlasReferenceInfo a, AtlasReferenceInfo b) => b.memorySize.CompareTo(a.memorySize));
			int num4 = ((list2.Count > 5) ? 5 : list2.Count);
			for (int num5 = 0; num5 < num4; num5++)
			{
				AtlasReferenceInfo atlasReferenceInfo = list2.get_Item(num5);
				Debug.Log($"     • {atlasReferenceInfo.GetDisplaySpriteName()} ({atlasReferenceInfo.textureSize.x}x{atlasReferenceInfo.textureSize.y}) - {atlasReferenceInfo.nodePath}");
			}
			if (value.Count > 5)
			{
				Debug.Log($"     ... 还有 {value.Count - 5} 个sprite");
			}
		}
		Debug.Log("\n=== 图集内存使用排行 ===");
		int num6 = ((list.Count > 10) ? 10 : list.Count);
		for (int num7 = 0; num7 < num6; num7++)
		{
			KeyValuePair<string, List<AtlasReferenceInfo>> keyValuePair = list.get_Item(num7);
			long num8 = 0L;
			foreach (AtlasReferenceInfo item3 in keyValuePair.Value)
			{
				num8 += item3.memorySize;
			}
			Debug.Log($"{keyValuePair.Key}: {(float)num8 / 1048576f:F2} MB ({keyValuePair.Value.Count} sprites)");
		}
	}

	private void OnGUI()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		GUILayout.BeginArea(new Rect(10f, 10f, 400f, Screen.height - 20));
		GUILayout.BeginVertical("box");
		GUILayout.Label("图集引用检查器");
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("刷新检查"))
		{
			RefreshInspection();
		}
		m_autoRefresh = GUILayout.Toggle(m_autoRefresh, "自动刷新");
		GUILayout.EndHorizontal();
		GUILayout.Space(10f);
		if (m_showStatistics)
		{
			GUILayout.Label("统计信息:");
			GUILayout.Label($"总节点: {m_statistics.totalNodes}");
			GUILayout.Label($"动态图集: {m_statistics.dynamicAtlasCount}");
			GUILayout.Label($"静态图集: {m_statistics.staticAtlasCount}");
			GUILayout.Label($"直接纹理: {m_statistics.directSpriteCount}");
			GUILayout.Label($"无效引用: {m_statistics.invalidCount}");
			GUILayout.Label($"内存估算: {(float)m_statistics.totalMemoryUsage / 1048576f:F2} MB");
			if (m_enableIgnoreNodes)
			{
				int num = 0;
				foreach (IgnoreNodeConfig ignoreNodeConfig in m_ignoreNodeConfigs)
				{
					if (ignoreNodeConfig.enabled)
					{
						num++;
					}
				}
				GUILayout.Label($"忽略规则: {num} 条启用");
			}
		}
		GUILayout.EndVertical();
		GUILayout.EndArea();
	}

	public static void QuickInspect(Transform root)
	{
		AtlasReferenceInspector atlasReferenceInspector = new GameObject("AtlasInspector_Temp").AddComponent<AtlasReferenceInspector>();
		atlasReferenceInspector.SetRootNode(root);
		atlasReferenceInspector.RefreshInspection();
		UnityEngine.Object.DestroyImmediate(atlasReferenceInspector.gameObject);
	}
}
