using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/TMP Effects/TMP Glitch Effect", 1)]
public class TMPGlitchEffect : MonoBehaviour, IMaterialModifier
{
	[Header("Glitch 效果参数")]
	[Tooltip("Glitch 分割高度")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_GlitchSplitHeight;

	[Tooltip("Glitch 强度")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float m_GlitchStrength;

	private TextMeshProUGUI m_TextComponent;

	private Material m_ModifiedMaterial;

	private float m_LastGlitchSplitHeight = -1f;

	private float m_LastGlitchStrength = -1f;

	private static readonly int s_GlitchSplitHeightProperty = Shader.PropertyToID("_GlitchSplitHeight");

	private static readonly int s_GlitchStrengthProperty = Shader.PropertyToID("_GlitchStrength");

	public float glitchSplitHeight
	{
		get
		{
			return m_GlitchSplitHeight;
		}
		set
		{
			value = Mathf.Max(0f, value);
			if (!Mathf.Approximately(m_GlitchSplitHeight, value))
			{
				m_GlitchSplitHeight = value;
				SetMaterialDirty();
			}
		}
	}

	public float glitchStrength
	{
		get
		{
			return m_GlitchStrength;
		}
		set
		{
			value = Mathf.Clamp(value, -1f, 1f);
			if (!Mathf.Approximately(m_GlitchStrength, value))
			{
				m_GlitchStrength = value;
				SetMaterialDirty();
			}
		}
	}

	private void Awake()
	{
		m_TextComponent = GetComponent<TextMeshProUGUI>();
		if (m_TextComponent == null)
		{
			Debug.LogError("[TMPGlitchEffect] TextMeshProUGUI component not found!");
			enabled = false;
		}
	}

	private void OnEnable()
	{
		SetMaterialDirty();
	}

	private void OnDisable()
	{
		SetMaterialDirty();
	}

	private void Update()
	{
		if (!Mathf.Approximately(m_LastGlitchSplitHeight, m_GlitchSplitHeight) || !Mathf.Approximately(m_LastGlitchStrength, m_GlitchStrength))
		{
			UpdateMaterialPropertiesDirectly();
			m_LastGlitchSplitHeight = m_GlitchSplitHeight;
			m_LastGlitchStrength = m_GlitchStrength;
		}
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		if (!isActiveAndEnabled || baseMaterial == null)
		{
			return baseMaterial;
		}
		if (m_ModifiedMaterial == null || m_ModifiedMaterial.shader != baseMaterial.shader)
		{
			if (m_ModifiedMaterial != null)
			{
				Object.DestroyImmediate(m_ModifiedMaterial);
			}
			m_ModifiedMaterial = new Material(baseMaterial);
			m_ModifiedMaterial.name = baseMaterial.name + " (Glitch Effect)";
		}
		UpdateMaterialProperties();
		return m_ModifiedMaterial;
	}

	private void UpdateMaterialProperties()
	{
		if (!(m_ModifiedMaterial == null))
		{
			m_ModifiedMaterial.SetFloat(s_GlitchSplitHeightProperty, m_GlitchSplitHeight);
			m_ModifiedMaterial.SetFloat(s_GlitchStrengthProperty, m_GlitchStrength);
			m_LastGlitchSplitHeight = m_GlitchSplitHeight;
			m_LastGlitchStrength = m_GlitchStrength;
		}
	}

	private void UpdateMaterialPropertiesDirectly()
	{
		if (m_TextComponent == null)
		{
			return;
		}
		Material materialForRendering = m_TextComponent.materialForRendering;
		if (materialForRendering != null)
		{
			if (materialForRendering == m_ModifiedMaterial)
			{
				materialForRendering.SetFloat(s_GlitchSplitHeightProperty, m_GlitchSplitHeight);
				materialForRendering.SetFloat(s_GlitchStrengthProperty, m_GlitchStrength);
			}
			else
			{
				SetMaterialDirty();
			}
		}
	}

	private void SetMaterialDirty()
	{
		if (m_TextComponent != null)
		{
			m_TextComponent.SetMaterialDirty();
		}
	}

	private void OnDestroy()
	{
		if (m_ModifiedMaterial != null)
		{
			Object.DestroyImmediate(m_ModifiedMaterial);
			m_ModifiedMaterial = null;
		}
	}
}
