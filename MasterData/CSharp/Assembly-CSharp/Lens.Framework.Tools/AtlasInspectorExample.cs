using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Lens.Framework.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Tools;

public class AtlasInspectorExample : MonoBehaviour
{
	[Header("示例设置")]
	[SerializeField]
	private Transform[] m_checkTargets;

	[SerializeField]
	private bool m_enablePerformanceMonitor = true;

	[SerializeField]
	private float m_monitorInterval = 5f;

	private AtlasReferenceInspector m_inspector;

	private float m_lastMonitorTime;

	private void Start()
	{
		SetupInspector();
		DemonstrateUsage();
	}

	private void Update()
	{
		if (m_enablePerformanceMonitor && Time.time - m_lastMonitorTime > m_monitorInterval)
		{
			PerformanceMonitor();
			m_lastMonitorTime = Time.time;
		}
	}

	private void SetupInspector()
	{
		m_inspector = gameObject.GetComponent<AtlasReferenceInspector>();
		if (m_inspector == null)
		{
			m_inspector = gameObject.AddComponent<AtlasReferenceInspector>();
		}
		Canvas canvas = Object.FindObjectOfType<Canvas>();
		if (canvas != null)
		{
			m_inspector.SetRootNode(canvas.transform);
		}
		SetupCustomIgnoreNodes();
	}

	private void SetupCustomIgnoreNodes()
	{
		if (!(m_inspector == null))
		{
			m_inspector.AddIgnoreNodeConfig("Loading", ENodeNameMatchMode.Contains, "加载相关节点");
			m_inspector.AddIgnoreNodeConfig("Tutorial_", ENodeNameMatchMode.StartsWith, "教程节点");
			m_inspector.AddIgnoreNodeConfig("_Placeholder", ENodeNameMatchMode.EndsWith, "占位符节点");
			m_inspector.AddIgnoreNodeConfig("^Temp\\d+$", ENodeNameMatchMode.Regex, "带数字的临时节点");
			Debug.Log("已添加自定义忽略节点配置");
		}
	}

	private void DemonstrateUsage()
	{
		Debug.Log("=== 图集检查器使用示例 ===");
		if (m_inspector != null)
		{
			AtlasUsageStatistics statistics = m_inspector.GetStatistics();
			Debug.Log($"方式1 - 组件检查器结果: 总节点{statistics.totalNodes}, 动态图集{statistics.dynamicAtlasCount}");
		}
		Transform[] checkTargets = m_checkTargets;
		foreach (Transform transform in checkTargets)
		{
			if (transform != null)
			{
				Debug.Log("快速检查目标: " + transform.name);
				AtlasReferenceInspector.QuickInspect(transform);
			}
		}
	}

	private void PerformanceMonitor()
	{
		if (!(m_inspector == null))
		{
			AtlasUsageStatistics statistics = m_inspector.GetStatistics();
			List<AtlasReferenceInfo> referenceInfos = m_inspector.GetReferenceInfos();
			Debug.Log("=== 性能监控报告 ===");
			Debug.Log($"总UI节点数: {statistics.totalNodes}");
			Debug.Log($"动态图集使用: {statistics.dynamicAtlasCount} ({GetPercentage(statistics.dynamicAtlasCount, statistics.totalNodes)}%)");
			Debug.Log($"静态图集使用: {statistics.staticAtlasCount} ({GetPercentage(statistics.staticAtlasCount, statistics.totalNodes)}%)");
			Debug.Log($"直接纹理使用: {statistics.directSpriteCount} ({GetPercentage(statistics.directSpriteCount, statistics.totalNodes)}%)");
			Debug.Log($"估算内存占用: {(float)statistics.totalMemoryUsage / 1048576f:F2} MB");
			CheckOptimizationSuggestions(statistics, referenceInfos);
		}
	}

	private void CheckOptimizationSuggestions(AtlasUsageStatistics statistics, List<AtlasReferenceInfo> infos)
	{
		List<string> list = new List<string>();
		if ((float)statistics.directSpriteCount > (float)statistics.totalNodes * 0.3f)
		{
			list.Add($"建议：{statistics.directSpriteCount}个直接纹理可以考虑使用动态图集优化");
		}
		if (statistics.invalidCount > 0)
		{
			list.Add($"警告：发现{statistics.invalidCount}个无效的图片引用");
		}
		float num = (float)statistics.totalMemoryUsage / 1048576f;
		if (num > 100f)
		{
			list.Add($"内存警告：UI纹理占用{num:F2}MB，建议检查大纹理使用");
		}
		foreach (AtlasReferenceInfo info in infos)
		{
			if (info.textureSize.x * info.textureSize.y > 1048576)
			{
				list.Add($"大纹理发现：{info.nodePath} ({info.textureSize.x}x{info.textureSize.y})");
			}
		}
		if (list.Count > 0)
		{
			Debug.Log("=== 优化建议 ===");
			{
				foreach (string item in list)
				{
					Debug.Log(item);
				}
				return;
			}
		}
		Debug.Log("✓ 图集使用状况良好，暂无优化建议");
	}

	private float GetPercentage(int part, int total)
	{
		if (total == 0)
		{
			return 0f;
		}
		return (float)part / (float)total * 100f;
	}

	[ContextMenu("手动检查")]
	public void ManualInspect()
	{
		if (m_inspector != null)
		{
			m_inspector.RefreshInspection();
		}
	}

	[ContextMenu("生成详细报告")]
	public void GenerateDetailedReport()
	{
		if (m_inspector == null)
		{
			return;
		}
		List<AtlasReferenceInfo> referenceInfos = m_inspector.GetReferenceInfos();
		m_inspector.GetStatistics();
		Debug.Log("=== 详细图集使用报告 ===");
		List<AtlasReferenceInfo> list = referenceInfos.FindAll((AtlasReferenceInfo info) => info.textureType == ETextureReadType.DynamicAtlas);
		List<AtlasReferenceInfo> list2 = referenceInfos.FindAll((AtlasReferenceInfo info) => info.textureType == ETextureReadType.SpriteAtlas);
		List<AtlasReferenceInfo> list3 = referenceInfos.FindAll((AtlasReferenceInfo info) => info.textureType == ETextureReadType.DefaultSprite);
		Debug.Log($"\n--- 动态图集使用 ({list.Count}个) ---");
		foreach (AtlasReferenceInfo item in list)
		{
			Debug.Log($"  {item.nodePath} -> {item.GetDisplayAtlasName()} -> {item.GetDisplaySpriteName()} ({item.textureSize.x}x{item.textureSize.y})");
		}
		Debug.Log($"\n--- 静态图集使用 ({list2.Count}个) ---");
		foreach (AtlasReferenceInfo item2 in list2)
		{
			Debug.Log($"  {item2.nodePath} -> {item2.GetDisplayAtlasName()} -> {item2.GetDisplaySpriteName()} ({item2.textureSize.x}x{item2.textureSize.y})");
		}
		Debug.Log($"\n--- 直接纹理使用 ({list3.Count}个) ---");
		foreach (AtlasReferenceInfo item3 in list3)
		{
			Debug.Log($"  {item3.nodePath} -> {item3.GetDisplayAtlasName()} -> {item3.GetDisplaySpriteName()} ({item3.textureSize.x}x{item3.textureSize.y})");
		}
	}

	public void InspectSpecificNode(Transform node)
	{
		if (node != null)
		{
			Debug.Log("检查指定节点: " + node.name);
			AtlasReferenceInspector.QuickInspect(node);
		}
	}

	[ContextMenu("显示忽略节点配置")]
	public void ShowIgnoreNodeConfigs()
	{
		if (!(m_inspector == null))
		{
			List<IgnoreNodeConfig> ignoreNodeConfigs = m_inspector.GetIgnoreNodeConfigs();
			Debug.Log($"=== 忽略节点配置 ({ignoreNodeConfigs.Count} 条) ===");
			for (int i = 0; i < ignoreNodeConfigs.Count; i++)
			{
				IgnoreNodeConfig ignoreNodeConfig = ignoreNodeConfigs.get_Item(i);
				string text = (ignoreNodeConfig.enabled ? "✓" : "✗");
				Debug.Log($"{i + 1}. {text} [{ignoreNodeConfig.matchMode}] '{ignoreNodeConfig.matchString}' - {ignoreNodeConfig.description}");
			}
		}
	}

	[ContextMenu("清除忽略节点配置")]
	public void ClearIgnoreNodeConfigs()
	{
		if (m_inspector != null)
		{
			m_inspector.ClearIgnoreNodeConfigs();
			Debug.Log("已清除所有忽略节点配置");
		}
	}

	[ContextMenu("启用详细调试")]
	public void EnableDetailedLogging()
	{
		if (m_inspector != null)
		{
			FieldInfo field = typeof(AtlasReferenceInspector).GetField("m_showDetails", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(m_inspector, true);
				Debug.Log("✅ 已启用详细调试日志，现在重新运行检查将显示详细的匹配过程");
				Debug.Log("\ud83d\udca1 建议：现在运行'立即检查'或'调试图集匹配'来查看详细信息");
			}
			else
			{
				Debug.LogWarning("无法找到m_showDetails字段，请手动在Inspector中启用详细显示");
			}
		}
	}

	[ContextMenu("关闭详细调试")]
	public void DisableDetailedLogging()
	{
		if (m_inspector != null)
		{
			FieldInfo field = typeof(AtlasReferenceInspector).GetField("m_showDetails", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(m_inspector, false);
				Debug.Log("✅ 已关闭详细调试日志，切换到简洁模式");
			}
			else
			{
				Debug.LogWarning("无法找到m_showDetails字段，请手动在Inspector中关闭详细显示");
			}
		}
	}

	[ContextMenu("显示图集名称汇总")]
	public void ShowAtlasNamesSummary()
	{
		if (m_inspector == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, int>> atlasNamesSummary = m_inspector.GetAtlasNamesSummary();
		Debug.Log("=== 图集名称汇总报告 ===");
		foreach (KeyValuePair<string, Dictionary<string, int>> item in atlasNamesSummary)
		{
			string key = item.Key;
			Dictionary<string, int> value = item.Value;
			if (value.Count == 0)
			{
				continue;
			}
			Debug.Log(string.Format("\n{0} ({1} 个):", key switch
			{
				"DynamicAtlas" => (object)"\ud83d\udcf1 动态图集", 
				"StaticAtlas" => "\ud83d\udce6 静态图集", 
				"Other" => "\ud83d\uddbc\ufe0f 其他纹理来源", 
				_ => key, 
			}, value.Count));
			List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(value);
			list.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => b.Value.CompareTo(a.Value));
			foreach (KeyValuePair<string, int> item2 in list)
			{
				Debug.Log($"  • {item2.Key} (使用 {item2.Value} 次)");
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		int num = 0;
		foreach (Dictionary<string, int> value2 in atlasNamesSummary.Values)
		{
			foreach (KeyValuePair<string, int> item3 in value2)
			{
				hashSet.Add(item3.Key);
				num += item3.Value;
			}
		}
		int count = hashSet.Count;
		Debug.Log("\n\ud83d\udcca 汇总统计:");
		Debug.Log($"  不重复图集总数: {count}");
		Debug.Log($"  总使用次数: {num}");
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (Dictionary<string, int> value3 in atlasNamesSummary.Values)
		{
			foreach (KeyValuePair<string, int> item4 in value3)
			{
				if (!dictionary.ContainsKey(item4.Key))
				{
					dictionary.set_Item(item4.Key, 0);
				}
				dictionary.get_Item(item4.Key) += item4.Value;
			}
		}
		if (dictionary.Count > 0)
		{
			List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>(dictionary);
			list2.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => b.Value.CompareTo(a.Value));
			int num2 = ((list2.Count > 3) ? 3 : list2.Count);
			Debug.Log("\n\ud83c\udfc6 使用频率最高的图集 (TOP 3):");
			for (int num3 = 0; num3 < num2; num3++)
			{
				Debug.Log($"  {num3 + 1}. {list2.get_Item(num3).Key} (使用 {list2.get_Item(num3).Value} 次)");
			}
		}
	}

	[ContextMenu("调试图集匹配")]
	public void DebugAtlasMatching()
	{
		if (m_inspector == null)
		{
			return;
		}
		Debug.Log("=== 图集匹配调试报告 ===");
		List<AtlasReferenceInfo> referenceInfos = m_inspector.GetReferenceInfos();
		List<AtlasReferenceInfo> list = new List<AtlasReferenceInfo>();
		foreach (AtlasReferenceInfo item in referenceInfos)
		{
			if (item.textureType == ETextureReadType.SpriteAtlas)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			Debug.Log("未发现静态图集的使用");
			return;
		}
		Debug.Log("\ud83d\udcca 快速统计:");
		Debug.Log($"  总静态图集sprite: {list.Count}");
		Dictionary<string, List<AtlasReferenceInfo>> dictionary = new Dictionary<string, List<AtlasReferenceInfo>>();
		foreach (AtlasReferenceInfo item2 in list)
		{
			string displayAtlasName = item2.GetDisplayAtlasName();
			if (!dictionary.TryGetValue(displayAtlasName, out var value))
			{
				value = new List<AtlasReferenceInfo>();
				dictionary.set_Item(displayAtlasName, value);
			}
			value.Add(item2);
		}
		List<AtlasReferenceInfo> list2 = new List<AtlasReferenceInfo>();
		List<AtlasReferenceInfo> list3 = new List<AtlasReferenceInfo>();
		foreach (KeyValuePair<string, List<AtlasReferenceInfo>> item3 in dictionary)
		{
			string key = item3.Key;
			List<AtlasReferenceInfo> value2 = item3.Value;
			Debug.Log($"\n\ud83d\udce6 图集: {key} ({value2.Count} 个sprite)");
			List<AtlasReferenceInfo> list4 = new List<AtlasReferenceInfo>();
			foreach (AtlasReferenceInfo item4 in value2)
			{
				if (item4.atlasName.StartsWith("StaticAtlas_") || item4.atlasName.StartsWith("PackedAtlas_"))
				{
					list4.Add(item4);
				}
			}
			if (list4.Count > 0)
			{
				list2.AddRange(list4);
				Debug.LogWarning($"  ⚠\ufe0f 发现 {list4.Count} 个未正确识别图集名称的sprite:");
				int num = ((list4.Count > 3) ? 3 : list4.Count);
				for (int i = 0; i < num; i++)
				{
					AtlasReferenceInfo atlasReferenceInfo = list4.get_Item(i);
					Debug.LogWarning("    • " + atlasReferenceInfo.spriteName);
					Debug.LogWarning("      节点路径: " + atlasReferenceInfo.nodePath);
					Debug.LogWarning("      当前显示: " + atlasReferenceInfo.GetDisplayAtlasName());
					if (!(atlasReferenceInfo.gameObject != null))
					{
						continue;
					}
					Image component = atlasReferenceInfo.gameObject.GetComponent<Image>();
					if (!(component?.sprite != null))
					{
						continue;
					}
					Sprite sprite = component.sprite;
					Debug.LogWarning("      sprite名称: '" + sprite.name + "'");
					Debug.LogWarning("      纹理名称: '" + sprite.texture.name + "'");
					Debug.LogWarning($"      是否packed: {sprite.packed}");
					Debug.LogWarning($"      纹理尺寸: {sprite.texture.width}x{sprite.texture.height}");
					Debug.LogWarning($"      sprite矩形: {sprite.rect}");
					List<string> list5 = GenerateDebugNameVariants(sprite.name);
					int num2 = ((list5.Count > 5) ? 5 : list5.Count);
					StringBuilder stringBuilder = new StringBuilder();
					for (int j = 0; j < num2; j++)
					{
						if (j > 0)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(list5.get_Item(j));
					}
					Debug.LogWarning("      可能的名称变体: " + stringBuilder.ToString());
				}
				if (list4.Count > 3)
				{
					Debug.LogWarning($"    ... 还有 {list4.Count - 3} 个类似问题");
				}
			}
			else
			{
				list3.AddRange(value2);
				Debug.Log("  ✅ 所有sprite都正确识别了图集名称");
				if (value2.Count > 0)
				{
					Debug.Log("  成功案例: " + value2.First().spriteName + " -> " + value2.First().GetDisplayAtlasName());
				}
			}
		}
		int count = list.Count;
		int count2 = list3.Count;
		float num3 = ((count > 0) ? ((float)count2 / (float)count * 100f) : 0f);
		Debug.Log("\n\ud83d\udcca 详细统计:");
		Debug.Log($"  总静态图集sprite: {count}");
		Debug.Log($"  正确识别: {count2}");
		Debug.Log($"  识别失败: {list2.Count}");
		Debug.Log($"  识别成功率: {num3:F1}%");
		if (list2.Count > 0)
		{
			Debug.LogWarning("\n\ud83d\udd0d 失败分析:");
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			foreach (AtlasReferenceInfo item5 in list2)
			{
				string displayAtlasName2 = item5.GetDisplayAtlasName();
				if (!dictionary2.ContainsKey(displayAtlasName2))
				{
					dictionary2.set_Item(displayAtlasName2, 0);
				}
				dictionary2.get_Item(displayAtlasName2)++;
			}
			foreach (KeyValuePair<string, int> item6 in dictionary2)
			{
				Debug.LogWarning($"  {item6.Key}: {item6.Value} 个sprite");
			}
			Debug.LogWarning("\n\ud83d\udca1 排查建议:");
			Debug.LogWarning("  1. 启用详细日志查看具体匹配过程");
			Debug.LogWarning("  2. 检查SpriteAtlas资源是否正确加载到场景");
			Debug.LogWarning("  3. 确认sprite名称格式与atlas中的命名规则一致");
			Debug.LogWarning("  4. 运行'分析图集内容'查看系统发现的所有图集");
			Debug.LogWarning("  5. 检查是否存在路径、大小写、特殊字符等问题");
			Debug.LogWarning("\n\ud83d\udee0\ufe0f 常见问题修复:");
			Debug.LogWarning("  - 路径问题: sprite名称包含'Assets/'等路径信息");
			Debug.LogWarning("  - 命名问题: sprite名称与atlas中注册的名称不一致");
			Debug.LogWarning("  - 引用问题: SpriteAtlas没有正确包含在构建中");
			Debug.LogWarning("  - 加载问题: 图集在运行时没有被正确加载");
		}
		else
		{
			Debug.Log("\n\ud83c\udf89 恭喜！所有静态图集都正确识别了名称！");
		}
	}

	private List<string> GenerateDebugNameVariants(string originalName)
	{
		List<string> list = new List<string>();
		list.Add(originalName);
		if (originalName.Contains("/"))
		{
			list.Add(Path.GetFileName(originalName));
		}
		if (originalName.Contains("."))
		{
			list.Add(Path.GetFileNameWithoutExtension(originalName));
		}
		string text = originalName.Replace("(Clone)", "").Trim();
		if (text != originalName)
		{
			list.Add(text);
		}
		HashSet<string> hashSet = new HashSet<string>();
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			if (hashSet.Add(item))
			{
				list2.Add(item);
				if (list2.Count >= 10)
				{
					break;
				}
			}
		}
		return list2;
	}

	[ContextMenu("按图集分组显示")]
	public void ShowAtlasGroupedUsage()
	{
		if (m_inspector == null)
		{
			return;
		}
		List<AtlasReferenceInfo> referenceInfos = m_inspector.GetReferenceInfos();
		Dictionary<string, List<AtlasReferenceInfo>> dictionary = new Dictionary<string, List<AtlasReferenceInfo>>();
		foreach (AtlasReferenceInfo item in referenceInfos)
		{
			if (item.isValid)
			{
				string displayAtlasName = item.GetDisplayAtlasName();
				if (!dictionary.TryGetValue(displayAtlasName, out var value))
				{
					value = new List<AtlasReferenceInfo>();
					dictionary.set_Item(displayAtlasName, value);
				}
				value.Add(item);
			}
		}
		List<KeyValuePair<string, List<AtlasReferenceInfo>>> list = new List<KeyValuePair<string, List<AtlasReferenceInfo>>>(dictionary);
		list.Sort((KeyValuePair<string, List<AtlasReferenceInfo>> a, KeyValuePair<string, List<AtlasReferenceInfo>> b) => b.Value.Count.CompareTo(a.Value.Count));
		Debug.Log("=== 图集使用情况分组 ===");
		foreach (KeyValuePair<string, List<AtlasReferenceInfo>> item2 in list)
		{
			List<AtlasReferenceInfo> value2 = item2.Value;
			long num = 0L;
			foreach (AtlasReferenceInfo item3 in value2)
			{
				num += item3.memorySize;
			}
			Debug.Log($"\n\ud83d\udcc1 {item2.Key} ({value2.Count} sprites, {(float)num / 1048576f:F2} MB)");
			List<AtlasReferenceInfo> list2 = new List<AtlasReferenceInfo>(value2);
			list2.Sort((AtlasReferenceInfo a, AtlasReferenceInfo b) => b.memorySize.CompareTo(a.memorySize));
			int num2 = ((list2.Count > 10) ? 10 : list2.Count);
			for (int num3 = 0; num3 < num2; num3++)
			{
				AtlasReferenceInfo atlasReferenceInfo = list2.get_Item(num3);
				Debug.Log($"  • {atlasReferenceInfo.GetDisplaySpriteName()} ({atlasReferenceInfo.textureSize.x}x{atlasReferenceInfo.textureSize.y}, {(float)atlasReferenceInfo.memorySize / 1024f:F1}KB) - {atlasReferenceInfo.nodePath}");
			}
			if (value2.Count > 10)
			{
				Debug.Log($"  ... 还有 {value2.Count - 10} 个sprite");
			}
		}
	}
}
