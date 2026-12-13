using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UITransitionEffect", 5)]
public class UITransitionEffect : BaseMaterialEffect
{
	public enum EffectMode
	{
		Fade = 1,
		Cutoff,
		Dissolve
	}

	private const uint k_ShaderId = 40u;

	private static readonly int k_TransitionTexId = Shader.PropertyToID("_TransitionTex");

	private static readonly ParameterTexture s_ParamTex = new ParameterTexture(8, 128, "_ParamTex");

	private bool _lastKeepAspectRatio;

	private static Texture _defaultTransitionTexture;

	[Tooltip("Effect mode.")]
	[SerializeField]
	private EffectMode m_EffectMode = EffectMode.Cutoff;

	[Tooltip("Effect factor between 0(hidden) and 1(shown).")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_EffectFactor = 0.5f;

	[Tooltip("Transition texture (single channel texture).")]
	[SerializeField]
	private Texture m_TransitionTexture;

	[Header("Advanced Option")]
	[Tooltip("The area for effect.")]
	[SerializeField]
	private EffectArea m_EffectArea;

	[Tooltip("Keep effect aspect ratio.")]
	[SerializeField]
	private bool m_KeepAspectRatio;

	[Tooltip("Dissolve edge width.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_DissolveWidth = 0.5f;

	[Tooltip("Dissolve edge softness.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_DissolveSoftness = 0.5f;

	[Tooltip("Dissolve edge color.")]
	[SerializeField]
	[ColorUsage(false)]
	private Color m_DissolveColor = new Color(0f, 0.25f, 1f);

	[Tooltip("Disable the graphic's raycast target on hidden.")]
	[SerializeField]
	private bool m_PassRayOnHidden;

	[Header("Effect Player")]
	[SerializeField]
	private EffectPlayer m_Player;

	public float effectFactor
	{
		get
		{
			return m_EffectFactor;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_EffectFactor, value))
			{
				m_EffectFactor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public Texture transitionTexture
	{
		get
		{
			if (!m_TransitionTexture)
			{
				return defaultTransitionTexture;
			}
			return m_TransitionTexture;
		}
		set
		{
			if (!(m_TransitionTexture == value))
			{
				m_TransitionTexture = value;
				SetMaterialDirty();
			}
		}
	}

	private static Texture defaultTransitionTexture
	{
		get
		{
			if (!_defaultTransitionTexture)
			{
				return null;
			}
			return _defaultTransitionTexture;
		}
	}

	public EffectMode effectMode
	{
		get
		{
			return m_EffectMode;
		}
		set
		{
			if (m_EffectMode != value)
			{
				m_EffectMode = value;
				SetMaterialDirty();
			}
		}
	}

	public bool keepAspectRatio
	{
		get
		{
			return m_KeepAspectRatio;
		}
		set
		{
			if (m_KeepAspectRatio != value)
			{
				m_KeepAspectRatio = value;
				SetVerticesDirty();
			}
		}
	}

	public override ParameterTexture paramTex => s_ParamTex;

	public float dissolveWidth
	{
		get
		{
			return m_DissolveWidth;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_DissolveWidth, value))
			{
				m_DissolveWidth = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float dissolveSoftness
	{
		get
		{
			return m_DissolveSoftness;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_DissolveSoftness, value))
			{
				m_DissolveSoftness = value;
				SetEffectParamsDirty();
			}
		}
	}

	public Color dissolveColor
	{
		get
		{
			return m_DissolveColor;
		}
		set
		{
			if (!(m_DissolveColor == value))
			{
				m_DissolveColor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public bool passRayOnHidden
	{
		get
		{
			return m_PassRayOnHidden;
		}
		set
		{
			m_PassRayOnHidden = value;
		}
	}

	public EffectPlayer effectPlayer => m_Player ?? (m_Player = new EffectPlayer());

	public void Show(bool _1 = true)
	{
		effectPlayer.loop = false;
		effectPlayer.Play(_1, (float num) =>
		{
			effectFactor = num;
		});
	}

	public void Hide(bool _1 = true)
	{
		effectPlayer.loop = false;
		effectPlayer.Play(_1, (float num) =>
		{
			effectFactor = 1f - num;
		});
	}

	public override Hash128 GetMaterialHash(Material _1)
	{
		if (!isActiveAndEnabled || !_1 || !_1.shader)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		uint num = (uint)((int)m_EffectMode << 6);
		uint instanceID = (uint)transitionTexture.GetInstanceID();
		return new Hash128((uint)_1.GetInstanceID(), 40 + num, instanceID, 0u);
	}

	public override void ModifyMaterial(Material _1, Graphic _1)
	{
		GraphicConnector.FindConnector(_1);
		string text = "UITtransition.shader";
		_1.shader = GetShader(text);
		SetShaderVariants(_1, m_EffectMode);
		_1.SetTexture(k_TransitionTexId, transitionTexture);
		paramTex.RegisterMaterial(_1);
	}

	public override void ModifyMesh(VertexHelper _1, Graphic _1)
	{
		if (isActiveAndEnabled)
		{
			float normalizedIndex = paramTex.GetNormalizedIndex(this);
			Texture texture = transitionTexture;
			float num = ((m_KeepAspectRatio && (bool)texture) ? ((float)texture.width / (float)texture.height) : (-1f));
			Rect effectArea = m_EffectArea.GetEffectArea(_1, rectTransform.rect, num);
			UIVertex vertex = default;
			int currentVertCount = _1.currentVertCount;
			for (int i = 0; i < currentVertCount; i++)
			{
				_1.PopulateUIVertex(ref vertex, i);
				connector.GetPositionFactor(m_EffectArea, i, effectArea, vertex.position, out var _2, out var _3);
				vertex.uv0 = new Vector2(UIEffectPacker.ToFloat(vertex.uv0.x, vertex.uv0.y), UIEffectPacker.ToFloat(_2, _3, normalizedIndex));
				_1.SetUIVertex(vertex, i);
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		effectPlayer.OnEnable();
		effectPlayer.loop = false;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		effectPlayer.OnDisable();
	}

	protected override void SetEffectParamsDirty()
	{
		paramTex.SetData(this, 0, m_EffectFactor);
		if (m_EffectMode == EffectMode.Dissolve)
		{
			paramTex.SetData(this, 1, m_DissolveWidth);
			paramTex.SetData(this, 2, m_DissolveSoftness);
			paramTex.SetData(this, 4, m_DissolveColor.r);
			paramTex.SetData(this, 5, m_DissolveColor.g);
			paramTex.SetData(this, 6, m_DissolveColor.b);
		}
		if (m_PassRayOnHidden)
		{
			graphic.raycastTarget = 0f < m_EffectFactor;
		}
	}

	protected override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		_lastKeepAspectRatio = m_KeepAspectRatio;
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		if (_lastKeepAspectRatio != m_KeepAspectRatio)
		{
			SetVerticesDirty();
		}
	}
}
