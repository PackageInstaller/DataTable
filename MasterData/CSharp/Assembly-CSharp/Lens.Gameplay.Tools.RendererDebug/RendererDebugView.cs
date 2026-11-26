using System;
using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Tools.RuntimeDebug;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Tools.RendererDebug;

public sealed class RendererDebugView
{
	private sealed class MpbEntry
	{
		public readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

		public readonly List<string> queryLines = new List<string>(8);

		public readonly List<MpbShaderOverride> shaderOverrides = new List<MpbShaderOverride>(16);

		public int materialIndex;

		public int shaderOverrideCount;

		public string owner;

		public MpbShaderOverride GetOrCreateShaderOverride(int index)
		{
			if (index >= shaderOverrides.Count)
			{
				shaderOverrides.Add(new MpbShaderOverride());
			}
			return shaderOverrides.get_Item(index);
		}
	}

	private sealed class ShaderPropertyEntry
	{
		public readonly List<string> valueLines = new List<string>(4);

		public int id;

		public string name;

		public string displayName;

		public ShaderPropertyType type;

		public ShaderPropertyFlags flags;
	}

	private sealed class MpbShaderOverride
	{
		public readonly List<string> valueLines = new List<string>(4);

		public int id;

		public string name;

		public string displayName;

		public ShaderPropertyType type;

		public ShaderPropertyFlags flags;
	}

	private const string ShaderPropertySearchFieldKey = "RendererDebuggerShaderPropertyFilter";

	private const float MaterialListWidth = 260f;

	private const float MaterialDetailWidth = 380f;

	private const float ListItemHeight = 24f;

	private static readonly Color s_selectedItemTextColor = new Color(0.35f, 1f, 0.2f, 1f);

	private static readonly Color s_warningTextColor = new Color(1f, 0.72f, 0.2f, 1f);

	private static readonly EffectUtility.EFadeOnType[] s_fadeOnTypes = (EffectUtility.EFadeOnType[])Enum.GetValues(typeof(EffectUtility.EFadeOnType));

	private readonly List<Material> m_materials = new List<Material>(8);

	private readonly List<string> m_shaderKeywords = new List<string>(16);

	private readonly List<string> m_enabledKeywords = new List<string>(16);

	private readonly List<string> m_materialQueryLines = new List<string>(8);

	private readonly List<ShaderPropertyEntry> m_shaderProperties = new List<ShaderPropertyEntry>(64);

	private readonly List<MpbEntry> m_mpbEntries = new List<MpbEntry>(8);

	private readonly HashSet<string> m_noIndexPropertyNames = new HashSet<string>(StringComparer.Ordinal);

	private Renderer m_renderer;

	private int m_selectedMaterialIndex = -1;

	private int m_shaderPropertyCount;

	private int m_mpbEntryCount;

	private string m_propertyName = string.Empty;

	private string m_selectedPropertyName = string.Empty;

	private string m_shaderPropertyFilter = string.Empty;

	private bool m_hasPropertyBlock;

	private bool m_hasNoIndexMpb;

	private bool m_hasIndexedMpb;

	private Shader m_cachedShader;

	private string m_rendererName = string.Empty;

	private string m_rendererPath = string.Empty;

	private string m_rendererType = string.Empty;

	private string m_meshName = string.Empty;

	private int m_rendererInstanceId;

	private bool m_rendererEnabled;

	private bool m_rendererActive;

	private bool m_rendererVisible;

	private Bounds m_rendererBounds;

	private Vector2 m_materialScroll;

	private Vector2 m_materialDetailScroll;

	private Vector2 m_mpbScroll;

	public bool liveUpdate { get; set; } = true;

	public void SetTarget(Renderer renderer)
	{
		if ((object)m_renderer != renderer)
		{
			m_renderer = renderer;
			m_selectedMaterialIndex = -1;
			m_materialScroll = Vector2.zero;
			m_materialDetailScroll = Vector2.zero;
			m_mpbScroll = Vector2.zero;
			m_selectedPropertyName = string.Empty;
		}
		Refresh();
	}

	public void Refresh()
	{
		if (!m_renderer)
		{
			ClearSnapshot();
			return;
		}
		RefreshRendererInfo();
		RefreshMaterials();
		RefreshMaterialKeywords();
		RefreshShaderProperties();
		RefreshMpbs();
		RefreshQueryResults();
	}

	public void Draw(IDebugGui gui)
	{
		DrawToolbar(gui);
		gui.Space(4f);
		if (!m_renderer)
		{
			gui.Label("Target Renderer is missing or has been destroyed.", bold: true, 0f, s_warningTextColor);
			return;
		}
		DrawRendererInfo(gui);
		gui.Space(6f);
		gui.BeginHorizontal();
		DrawMaterialList(gui);
		DrawMaterialDetail(gui);
		DrawMpbPanel(gui);
		gui.EndHorizontal();
	}

	private void DrawToolbar(IDebugGui gui)
	{
		gui.BeginHorizontal();
		liveUpdate = gui.Toggle(liveUpdate, "Live Update", 110f);
		bool enabled = m_renderer;
		if (gui.Button("Refresh Now", 100f, 0f, TextAnchor.MiddleCenter, null, enabled))
		{
			Refresh();
		}
		gui.Space(8f);
		gui.Label("Property Name", bold: true, 105f);
		string text = gui.TextField(m_propertyName);
		if (!string.Equals(text, m_propertyName, StringComparison.Ordinal))
		{
			m_propertyName = text ?? string.Empty;
			RefreshQueryResults();
		}
		gui.EndHorizontal();
	}

	private void DrawRendererInfo(IDebugGui gui)
	{
		gui.BeginVertical(box: true);
		gui.Label("Renderer Info", bold: true);
		DrawInfoRow(gui, "Name", $"{m_rendererName} ({m_rendererInstanceId})");
		DrawInfoRow(gui, "Path", m_rendererPath);
		DrawInfoRow(gui, "Type", m_rendererType);
		DrawInfoRow(gui, "Mesh", m_meshName);
		DrawInfoRow(gui, "State", $"Enabled={m_rendererEnabled}, Active={m_rendererActive}, Visible={m_rendererVisible}");
		DrawInfoRow(gui, "Bounds", "Center " + FormatVector(m_rendererBounds.center) + ", Size " + FormatVector(m_rendererBounds.size));
		gui.EndVertical();
	}

	private void DrawMaterialList(IDebugGui gui)
	{
		gui.BeginVertical(box: true, 260f);
		gui.Label($"Shared Materials ({m_materials.Count})", bold: true);
		m_materialScroll = gui.BeginScrollView(m_materialScroll);
		for (int i = 0; i < m_materials.Count; i++)
		{
			Material material = m_materials.get_Item(i);
			bool flag = i == m_selectedMaterialIndex;
			string arg = (material ? material.name : "(null)");
			string text = (flag ? $"> [{i}] {arg}" : $"[{i}] {arg}");
			Color? textColor = (flag ? new Color?(s_selectedItemTextColor) : ((Color?)null));
			if (gui.Button(text, 0f, 24f, TextAnchor.MiddleLeft, textColor))
			{
				m_selectedMaterialIndex = i;
				RefreshMaterialKeywords();
				RefreshShaderProperties();
				RefreshQueryResults();
			}
		}
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawMaterialDetail(IDebugGui gui)
	{
		gui.BeginVertical(box: true, 380f);
		gui.Label("Selected Material", bold: true);
		m_materialDetailScroll = gui.BeginScrollView(m_materialDetailScroll);
		Material selectedMaterial = GetSelectedMaterial();
		if (!selectedMaterial)
		{
			gui.Label((m_selectedMaterialIndex >= 0) ? "Selected material is null." : "Select a material.");
			gui.EndScrollView();
			gui.EndVertical();
			return;
		}
		DrawInfoRow(gui, "Index", m_selectedMaterialIndex.ToString());
		DrawInfoRow(gui, "Name", $"{selectedMaterial.name} ({selectedMaterial.GetInstanceID()})");
		DrawInfoRow(gui, "Shader", selectedMaterial.shader ? selectedMaterial.shader.name : "(null)");
		DrawInfoRow(gui, "Render Queue", selectedMaterial.renderQueue.ToString());
		DrawInfoRow(gui, "Instancing", selectedMaterial.enableInstancing.ToString());
		DrawKeywordList(gui, "material.shaderKeywords", m_shaderKeywords);
		DrawKeywordList(gui, "material.enabledKeywords", m_enabledKeywords);
		gui.Separator("Exact Property Query");
		DrawQueryLines(gui, m_materialQueryLines);
		DrawShaderPropertyList(gui);
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawShaderPropertyList(IDebugGui gui)
	{
		gui.Separator($"Shader Properties ({m_shaderPropertyCount})");
		gui.BeginHorizontal();
		gui.Label("Filter", bold: false, 42f);
		m_shaderPropertyFilter = gui.SearchField("RendererDebuggerShaderPropertyFilter", m_shaderPropertyFilter, 308f);
		gui.EndHorizontal();
		int visibleShaderPropertyCount = GetVisibleShaderPropertyCount();
		if (!string.IsNullOrWhiteSpace(m_shaderPropertyFilter))
		{
			gui.Label($"Matched: {visibleShaderPropertyCount}/{m_shaderPropertyCount}");
		}
		if (m_shaderPropertyCount == 0)
		{
			gui.Label("Selected material has no shader properties.");
			return;
		}
		if (visibleShaderPropertyCount == 0)
		{
			gui.Label("No shader properties match the filter.");
			return;
		}
		for (int i = 0; i < m_shaderPropertyCount; i++)
		{
			ShaderPropertyEntry shaderPropertyEntry = m_shaderProperties.get_Item(i);
			if (IsShaderPropertyVisible(shaderPropertyEntry))
			{
				gui.BeginVertical(box: true);
				Color? textColor = (IsSelectedProperty(shaderPropertyEntry.name) ? new Color?(s_selectedItemTextColor) : ((Color?)null));
				if (gui.Button(GetShaderPropertyLabel(shaderPropertyEntry), 0f, 0f, TextAnchor.MiddleLeft, textColor))
				{
					SelectProperty(shaderPropertyEntry.name);
				}
				DrawQueryLines(gui, shaderPropertyEntry.valueLines);
				gui.EndVertical();
				gui.Space(3f);
			}
		}
	}

	private void DrawMpbPanel(IDebugGui gui)
	{
		gui.BeginVertical(box: true);
		gui.Label($"Material Property Blocks ({m_mpbEntryCount})", bold: true);
		if (m_hasNoIndexMpb && m_hasIndexedMpb)
		{
			gui.Label("Indexed MPB overrides the No Index MPB for that material slot.", bold: false, 0f, s_warningTextColor);
		}
		if (m_mpbEntryCount == 0)
		{
			if (m_hasPropertyBlock)
			{
				gui.Label("Renderer reports a PropertyBlock, but all readable slots are empty.", bold: false, 0f, s_warningTextColor);
			}
			else
			{
				gui.Label("No MaterialPropertyBlock.");
			}
			gui.EndVertical();
			return;
		}
		m_mpbScroll = gui.BeginScrollView(m_mpbScroll);
		for (int i = 0; i < m_mpbEntryCount; i++)
		{
			MpbEntry mpbEntry = m_mpbEntries.get_Item(i);
			gui.BeginVertical(box: true);
			gui.Label(GetMpbTitle(mpbEntry), bold: true);
			if (!string.IsNullOrEmpty(mpbEntry.owner))
			{
				gui.Label("Owner: " + mpbEntry.owner);
			}
			gui.Separator($"Shader Overrides ({mpbEntry.shaderOverrideCount})");
			DrawMpbShaderOverrides(gui, mpbEntry);
			if (!string.IsNullOrWhiteSpace(m_propertyName))
			{
				gui.Separator("Exact Property Query");
				DrawQueryLines(gui, mpbEntry.queryLines);
			}
			gui.EndVertical();
			gui.Space(4f);
		}
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawMpbShaderOverrides(IDebugGui gui, MpbEntry entry)
	{
		if (entry.shaderOverrideCount == 0)
		{
			gui.Label("No overrides found in the Renderer shader properties.");
			return;
		}
		for (int i = 0; i < entry.shaderOverrideCount; i++)
		{
			MpbShaderOverride mpbShaderOverride = entry.shaderOverrides.get_Item(i);
			Color? textColor = (IsSelectedProperty(mpbShaderOverride.name) ? new Color?(s_selectedItemTextColor) : ((Color?)null));
			if (gui.Button(GetShaderPropertyLabel(mpbShaderOverride), 0f, 0f, TextAnchor.MiddleLeft, textColor))
			{
				SelectProperty(mpbShaderOverride.name);
				m_shaderPropertyFilter = mpbShaderOverride.name ?? string.Empty;
			}
			DrawQueryLines(gui, mpbShaderOverride.valueLines);
			gui.Space(3f);
		}
	}

	private void RefreshRendererInfo()
	{
		m_rendererName = m_renderer.name;
		m_rendererPath = GetHierarchyPath(m_renderer.transform);
		m_rendererType = m_renderer.GetType().Name;
		m_meshName = GetMeshName(m_renderer);
		m_rendererInstanceId = m_renderer.GetInstanceID();
		m_rendererEnabled = m_renderer.enabled;
		m_rendererActive = m_renderer.gameObject.activeInHierarchy;
		m_rendererVisible = m_renderer.isVisible;
		m_rendererBounds = m_renderer.bounds;
	}

	private void RefreshMaterials()
	{
		m_materials.Clear();
		m_renderer.GetSharedMaterials(m_materials);
		if (m_materials.Count == 0)
		{
			m_selectedMaterialIndex = -1;
		}
		else if (m_selectedMaterialIndex < 0 || m_selectedMaterialIndex >= m_materials.Count)
		{
			m_selectedMaterialIndex = 0;
		}
	}

	private void RefreshMaterialKeywords()
	{
		m_shaderKeywords.Clear();
		m_enabledKeywords.Clear();
		Material selectedMaterial = GetSelectedMaterial();
		if ((bool)selectedMaterial)
		{
			string[] shaderKeywords = selectedMaterial.shaderKeywords;
			for (int i = 0; i < shaderKeywords.Length; i++)
			{
				m_shaderKeywords.Add(shaderKeywords[i]);
			}
			LocalKeyword[] enabledKeywords = selectedMaterial.enabledKeywords;
			for (int j = 0; j < enabledKeywords.Length; j++)
			{
				m_enabledKeywords.Add(enabledKeywords[j].name);
			}
			m_shaderKeywords.Sort(StringComparer.Ordinal);
			m_enabledKeywords.Sort(StringComparer.Ordinal);
		}
	}

	private void RefreshShaderProperties()
	{
		Material selectedMaterial = GetSelectedMaterial();
		Shader shader = (selectedMaterial ? selectedMaterial.shader : null);
		if (!shader)
		{
			m_cachedShader = null;
			m_shaderPropertyCount = 0;
			return;
		}
		int propertyCount = shader.GetPropertyCount();
		bool flag = (object)m_cachedShader != shader || m_shaderPropertyCount != propertyCount;
		m_cachedShader = shader;
		m_shaderPropertyCount = propertyCount;
		for (int i = 0; i < propertyCount; i++)
		{
			ShaderPropertyEntry orCreateShaderProperty = GetOrCreateShaderProperty(i);
			if (flag)
			{
				orCreateShaderProperty.id = shader.GetPropertyNameId(i);
				orCreateShaderProperty.name = shader.GetPropertyName(i);
				orCreateShaderProperty.displayName = shader.GetPropertyDescription(i);
				orCreateShaderProperty.type = shader.GetPropertyType(i);
				orCreateShaderProperty.flags = shader.GetPropertyFlags(i);
			}
			orCreateShaderProperty.valueLines.Clear();
			BuildMaterialPropertyValue(selectedMaterial, orCreateShaderProperty.id, orCreateShaderProperty.name, orCreateShaderProperty.type, orCreateShaderProperty.valueLines);
		}
	}

	private ShaderPropertyEntry GetOrCreateShaderProperty(int index)
	{
		if (index >= m_shaderProperties.Count)
		{
			m_shaderProperties.Add(new ShaderPropertyEntry());
		}
		return m_shaderProperties.get_Item(index);
	}

	private void RefreshMpbs()
	{
		m_mpbEntryCount = 0;
		m_hasNoIndexMpb = false;
		m_hasIndexedMpb = false;
		m_hasPropertyBlock = m_renderer.HasPropertyBlock();
		if (!m_hasPropertyBlock)
		{
			return;
		}
		if (TryCaptureMpb(-1))
		{
			m_hasNoIndexMpb = true;
		}
		for (int i = 0; i < m_materials.Count; i++)
		{
			if (TryCaptureMpb(i))
			{
				m_hasIndexedMpb = true;
			}
		}
	}

	private bool TryCaptureMpb(int materialIndex)
	{
		MpbEntry orCreateMpbEntry = GetOrCreateMpbEntry(m_mpbEntryCount);
		orCreateMpbEntry.block.Clear();
		if (materialIndex < 0)
		{
			m_renderer.GetPropertyBlock(orCreateMpbEntry.block);
		}
		else
		{
			m_renderer.GetPropertyBlock(orCreateMpbEntry.block, materialIndex);
		}
		if (orCreateMpbEntry.block.isEmpty)
		{
			return false;
		}
		orCreateMpbEntry.materialIndex = materialIndex;
		orCreateMpbEntry.owner = null;
		if (m_renderer.TryGetBlockData(materialIndex, out var data) && data.operateType == RendererExtension.EMpbOperateType.Set)
		{
			orCreateMpbEntry.owner = data.owner;
		}
		RefreshMpbShaderOverrides(orCreateMpbEntry);
		m_mpbEntryCount++;
		return true;
	}

	private void RefreshMpbShaderOverrides(MpbEntry entry)
	{
		entry.shaderOverrideCount = 0;
		if (entry.materialIndex >= 0)
		{
			Material material = (((uint)entry.materialIndex < (uint)m_materials.Count) ? m_materials.get_Item(entry.materialIndex) : null);
			AddMpbShaderOverrides(entry, material, deduplicate: false);
			return;
		}
		m_noIndexPropertyNames.Clear();
		for (int i = 0; i < m_materials.Count; i++)
		{
			AddMpbShaderOverrides(entry, m_materials.get_Item(i), deduplicate: true);
		}
	}

	private void AddMpbShaderOverrides(MpbEntry entry, Material material, bool deduplicate)
	{
		if (!material || !material.shader)
		{
			return;
		}
		Shader shader = material.shader;
		int propertyCount = shader.GetPropertyCount();
		for (int i = 0; i < propertyCount; i++)
		{
			string propertyName = shader.GetPropertyName(i);
			if ((!deduplicate || m_noIndexPropertyNames.Add(propertyName)) && entry.block.HasProperty(propertyName))
			{
				MpbShaderOverride orCreateShaderOverride = entry.GetOrCreateShaderOverride(entry.shaderOverrideCount);
				orCreateShaderOverride.id = shader.GetPropertyNameId(i);
				orCreateShaderOverride.name = propertyName;
				orCreateShaderOverride.displayName = shader.GetPropertyDescription(i);
				orCreateShaderOverride.type = shader.GetPropertyType(i);
				orCreateShaderOverride.flags = shader.GetPropertyFlags(i);
				orCreateShaderOverride.valueLines.Clear();
				BuildMpbQueryResult(entry.block, orCreateShaderOverride.id, propertyName, orCreateShaderOverride.valueLines);
				entry.shaderOverrideCount++;
			}
		}
	}

	private MpbEntry GetOrCreateMpbEntry(int index)
	{
		if (index >= m_mpbEntries.Count)
		{
			m_mpbEntries.Add(new MpbEntry());
		}
		return m_mpbEntries.get_Item(index);
	}

	private void RefreshQueryResults()
	{
		m_materialQueryLines.Clear();
		BuildMaterialQueryResult(GetSelectedMaterial(), m_propertyName, m_materialQueryLines);
		string text = m_propertyName?.Trim();
		int propertyId = ((!string.IsNullOrEmpty(text)) ? Shader.PropertyToID(text) : 0);
		for (int i = 0; i < m_mpbEntryCount; i++)
		{
			MpbEntry mpbEntry = m_mpbEntries.get_Item(i);
			mpbEntry.queryLines.Clear();
			BuildMpbQueryResult(mpbEntry.block, propertyId, m_propertyName, mpbEntry.queryLines);
		}
	}

	private Material GetSelectedMaterial()
	{
		if ((uint)m_selectedMaterialIndex >= (uint)m_materials.Count)
		{
			return null;
		}
		return m_materials.get_Item(m_selectedMaterialIndex);
	}

	private int GetVisibleShaderPropertyCount()
	{
		int num = 0;
		for (int i = 0; i < m_shaderPropertyCount; i++)
		{
			if (IsShaderPropertyVisible(m_shaderProperties.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	private bool IsShaderPropertyVisible(ShaderPropertyEntry property)
	{
		string value = m_shaderPropertyFilter?.Trim();
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		if (property.name.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (!string.IsNullOrEmpty(property.displayName))
			{
				return property.displayName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	private bool IsSelectedProperty(string propertyName)
	{
		if (!string.IsNullOrEmpty(m_selectedPropertyName))
		{
			return string.Equals(m_selectedPropertyName, propertyName, StringComparison.Ordinal);
		}
		return false;
	}

	private void SelectProperty(string propertyName)
	{
		m_selectedPropertyName = propertyName ?? string.Empty;
	}

	private string GetMpbTitle(MpbEntry entry)
	{
		if (entry.materialIndex < 0)
		{
			return "No Index";
		}
		string arg = (((uint)entry.materialIndex < (uint)m_materials.Count && (bool)m_materials.get_Item(entry.materialIndex)) ? m_materials.get_Item(entry.materialIndex).name : "(null)");
		return $"Index [{entry.materialIndex}] -> {arg}";
	}

	private void ClearSnapshot()
	{
		m_materials.Clear();
		m_shaderKeywords.Clear();
		m_enabledKeywords.Clear();
		m_materialQueryLines.Clear();
		m_cachedShader = null;
		m_shaderPropertyCount = 0;
		m_mpbEntryCount = 0;
		m_hasPropertyBlock = false;
		m_hasNoIndexMpb = false;
		m_hasIndexedMpb = false;
		m_selectedMaterialIndex = -1;
	}

	private static void BuildMaterialQueryResult(Material material, string propertyName, List<string> output)
	{
		string text = propertyName?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			output.Add("Enter a property name above.");
			return;
		}
		if (!material)
		{
			output.Add("No material selected.");
			return;
		}
		Shader shader = material.shader;
		if (!shader || !material.HasProperty(text))
		{
			output.Add("Property is not declared by the selected material shader.");
			return;
		}
		int num = shader.FindPropertyIndex(text);
		if (num < 0)
		{
			output.Add("Property type could not be resolved.");
			return;
		}
		ShaderPropertyType propertyType = shader.GetPropertyType(num);
		output.Add($"Type: {propertyType}");
		BuildMaterialPropertyValue(material, shader.GetPropertyNameId(num), text, propertyType, output);
	}

	private static void BuildMaterialPropertyValue(Material material, int propertyId, string propertyName, ShaderPropertyType propertyType, List<string> output)
	{
		if (propertyId == MaterialPropId.FadeOnMask)
		{
			float value = material.GetFloat(propertyId);
			int num = material.GetInt(propertyId);
			output.Add("Stored Float: " + FormatFloat(value));
			output.Add($"Mask (GetInt): {num}");
			AppendFadeOnMaskInfo(num, output);
			return;
		}
		switch (propertyType)
		{
		case ShaderPropertyType.Int:
		{
			int integer = material.GetInteger(propertyName);
			output.Add($"Value: {integer}");
			break;
		}
		case ShaderPropertyType.Float:
		case ShaderPropertyType.Range:
			output.Add("Value: " + FormatFloat(material.GetFloat(propertyName)));
			break;
		case ShaderPropertyType.Color:
			output.Add("Value: " + FormatColor(material.GetColor(propertyName)));
			break;
		case ShaderPropertyType.Vector:
			output.Add("Value: " + FormatVector(material.GetVector(propertyName)));
			break;
		case ShaderPropertyType.Texture:
			output.Add("Value: " + FormatTexture(material.GetTexture(propertyName)));
			output.Add("Scale: " + FormatVector(material.GetTextureScale(propertyName)));
			output.Add("Offset: " + FormatVector(material.GetTextureOffset(propertyName)));
			break;
		default:
			output.Add("Unsupported material property type.");
			break;
		}
	}

	private static void BuildMpbQueryResult(MaterialPropertyBlock block, int propertyId, string propertyName, List<string> output)
	{
		string text = propertyName?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			output.Add("Enter a property name above.");
			return;
		}
		if (!block.HasProperty(text))
		{
			output.Add("Property is not set in this MPB.");
			return;
		}
		if (propertyId == MaterialPropId.FadeOnMask)
		{
			if (block.HasFloat(text))
			{
				float value = block.GetFloat(propertyId);
				int num = block.GetInt(propertyId);
				output.Add("Stored Float: " + FormatFloat(value));
				output.Add($"Mask (GetInt): {num}");
				AppendFadeOnMaskInfo(num, output);
				return;
			}
			if (block.HasInteger(text))
			{
				int integer = block.GetInteger(propertyId);
				output.Add($"Mask (GetInteger): {integer}");
				AppendFadeOnMaskInfo(integer, output);
				return;
			}
		}
		int num2 = 0;
		if (block.HasInteger(text))
		{
			int integer2 = block.GetInteger(text);
			output.Add($"Integer: {integer2}");
			num2++;
		}
		if (block.HasFloat(text))
		{
			output.Add("Float: " + FormatFloat(block.GetFloat(text)));
			num2++;
		}
		if (block.HasColor(text))
		{
			output.Add("Color: " + FormatColor(block.GetColor(text)));
			num2++;
		}
		if (block.HasVector(text))
		{
			output.Add("Vector: " + FormatVector(block.GetVector(text)));
			num2++;
		}
		if (block.HasTexture(text))
		{
			output.Add("Texture: " + FormatTexture(block.GetTexture(text)));
			num2++;
		}
		if (block.HasMatrix(text))
		{
			Matrix4x4 matrix = block.GetMatrix(text);
			output.Add("Matrix Row 0: " + FormatVector(matrix.GetRow(0)));
			output.Add("Matrix Row 1: " + FormatVector(matrix.GetRow(1)));
			output.Add("Matrix Row 2: " + FormatVector(matrix.GetRow(2)));
			output.Add("Matrix Row 3: " + FormatVector(matrix.GetRow(3)));
			num2++;
		}
		if (block.HasBuffer(text))
		{
			output.Add("Buffer: set (value cannot be read from MaterialPropertyBlock)");
			num2++;
		}
		if (block.HasConstantBuffer(text))
		{
			output.Add("Constant Buffer: set (value cannot be read from MaterialPropertyBlock)");
			num2++;
		}
		if (num2 == 0)
		{
			output.Add("Property exists, but its value type cannot be resolved.");
		}
	}

	private static string GetMeshName(Renderer renderer)
	{
		Mesh mesh = null;
		if (!(renderer is SkinnedMeshRenderer skinnedMeshRenderer))
		{
			if (!(renderer is MeshRenderer meshRenderer))
			{
				if (renderer is ParticleSystemRenderer particleSystemRenderer)
				{
					mesh = particleSystemRenderer.mesh;
				}
			}
			else
			{
				mesh = meshRenderer.GetComponent<MeshFilter>()?.sharedMesh;
			}
		}
		else
		{
			mesh = skinnedMeshRenderer.sharedMesh;
		}
		if (!mesh)
		{
			return "(n/a)";
		}
		return mesh.name;
	}

	private static string GetHierarchyPath(Transform transform)
	{
		if (!transform)
		{
			return "(null)";
		}
		string text = transform.name;
		while ((bool)transform.parent)
		{
			transform = transform.parent;
			text = transform.name + "/" + text;
		}
		return text;
	}

	private static void DrawInfoRow(IDebugGui gui, string name, string value)
	{
		gui.BeginHorizontal();
		gui.Label(name, bold: true, 100f);
		gui.Label(value ?? string.Empty);
		gui.EndHorizontal();
	}

	private static void DrawKeywordList(IDebugGui gui, string title, List<string> keywords)
	{
		gui.Separator($"{title} ({keywords.Count})");
		if (keywords.Count == 0)
		{
			gui.Label("(none)");
			return;
		}
		for (int i = 0; i < keywords.Count; i++)
		{
			gui.Label(keywords.get_Item(i));
		}
	}

	private static void DrawQueryLines(IDebugGui gui, List<string> lines)
	{
		if (lines.Count == 0)
		{
			gui.Label("(no result)");
			return;
		}
		for (int i = 0; i < lines.Count; i++)
		{
			gui.Label(lines.get_Item(i));
		}
	}

	private static string GetShaderPropertyLabel(ShaderPropertyEntry property)
	{
		return GetShaderPropertyLabel(property.name, property.displayName, property.type, property.flags);
	}

	private static string GetShaderPropertyLabel(MpbShaderOverride shaderOverride)
	{
		return GetShaderPropertyLabel(shaderOverride.name, shaderOverride.displayName, shaderOverride.type, shaderOverride.flags);
	}

	private static string GetShaderPropertyLabel(string propertyName, string displayName, ShaderPropertyType propertyType, ShaderPropertyFlags flags)
	{
		string arg = ((string.IsNullOrEmpty(displayName) || string.Equals(displayName, propertyName, StringComparison.Ordinal)) ? propertyName : (displayName + " (" + propertyName + ")"));
		string arg2 = ((flags == ShaderPropertyFlags.None) ? string.Empty : $" [{flags}]");
		return $"[{propertyType}] {arg}{arg2}";
	}

	private static void AppendFadeOnMaskInfo(int value, List<string> output)
	{
		output.Add($"Hex: 0x{(uint)value:X8}");
		output.Add("Active Bits: " + FormatActiveBits((uint)value));
		uint num = 0u;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < s_fadeOnTypes.Length; i++)
		{
			EffectUtility.EFadeOnType eFadeOnType = s_fadeOnTypes[i];
			byte b = (byte)eFadeOnType;
			uint num2 = (uint)(1 << (int)b);
			num |= num2;
			if (((uint)value & num2) != 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" | ");
				}
				stringBuilder.Append(eFadeOnType);
				stringBuilder.Append("(Bit ");
				stringBuilder.Append(b);
				stringBuilder.Append(')');
			}
		}
		if (stringBuilder.Length == 0)
		{
			output.Add("EFadeOnType Slots: None");
		}
		else
		{
			output.Add($"EFadeOnType Slots: {stringBuilder}");
		}
		uint num3 = 8388608u;
		uint num4 = (uint)value & (num3 - 1) & ~num;
		if (num4 != 0)
		{
			output.Add("MaterialUtility Auto Bits: " + FormatActiveBits(num4) + " (owner untracked)");
		}
		if (((uint)value & num3) != 0)
		{
			output.Add($"MAX_MASK_INDEX: Bit {23} (owner unknown)");
		}
		uint num5 = num3 | (num3 - 1);
		uint num6 = (uint)value & ~num5;
		if (num6 != 0)
		{
			output.Add("Out-of-range Bits: " + FormatActiveBits(num6));
			output.Add($"Warning: Bits above MAX_MASK_INDEX ({23}) are outside the FloatImpl-safe layout and may have lost lower bits.");
		}
	}

	private static string FormatActiveBits(uint mask)
	{
		if (mask == 0)
		{
			return "(none)";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 32; i++)
		{
			if ((mask & (uint)(1 << i)) != 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(i);
			}
		}
		return stringBuilder.ToString();
	}

	private static string FormatFloat(float value)
	{
		return value.ToString("G9");
	}

	private static string FormatVector(Vector2 value)
	{
		return "(" + FormatFloat(value.x) + ", " + FormatFloat(value.y) + ")";
	}

	private static string FormatVector(Vector3 value)
	{
		return "(" + FormatFloat(value.x) + ", " + FormatFloat(value.y) + ", " + FormatFloat(value.z) + ")";
	}

	private static string FormatVector(Vector4 value)
	{
		return "(" + FormatFloat(value.x) + ", " + FormatFloat(value.y) + ", " + FormatFloat(value.z) + ", " + FormatFloat(value.w) + ")";
	}

	private static string FormatColor(Color value)
	{
		return "RGBA(" + FormatFloat(value.r) + ", " + FormatFloat(value.g) + ", " + FormatFloat(value.b) + ", " + FormatFloat(value.a) + ")";
	}

	private static string FormatTexture(Texture texture)
	{
		if (!texture)
		{
			return "(null)";
		}
		return $"{texture.name} ({texture.width}x{texture.height}, {texture.dimension})";
	}
}
