using Azur.Gameplay.Core.Asset;
using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Framework.UI;

public class LImageBreathMatSet : MonoManualUpdate
{
	[Range(0f, 2f)]
	public float scaleX = 1f;

	[Range(0f, 2f)]
	public float scaleY = 1f;

	[Range(0f, 1f)]
	public float breathIntensity = 1f;

	[Range(-360f, 360f)]
	public float breathRotationZ;

	[Range(-1f, 1f)]
	public float breathOffsetX;

	[Range(-1f, 1f)]
	public float breathOffsetY;

	private float m_lastScaleX = 1f;

	private float m_lastScaleY = 1f;

	private float m_lastBreathIntensity = 1f;

	private float m_lastBreathRotationZ;

	private float m_lastBreathOffsetX;

	private float m_lastBreathOffsetY;

	private Material m_materialInstance;

	private Material m_sharedMaterial;

	private LImage m_lImage;

	private static readonly int s_UVScaleX = Shader.PropertyToID("_UVScaleX");

	private static readonly int s_UVScaleY = Shader.PropertyToID("_UVScaleY");

	private static readonly int s_BreathIntensity = Shader.PropertyToID("_BreathIntensity");

	private static readonly int s_BreathRotationZ = Shader.PropertyToID("_BreathRotationZ");

	private static readonly int s_BreathOffsetX = Shader.PropertyToID("_BreathOffsetX");

	private static readonly int s_BreathOffsetY = Shader.PropertyToID("_BreathOffsetY");

	private bool m_initialized;

	public override string ClassName => "LImageBreathMatSet";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	private void OnDidApplyAnimationProperties()
	{
		bool flag = m_materialInstance == null;
		if (!Mathf.Approximately(scaleX, m_lastScaleX))
		{
			m_lastScaleX = scaleX;
			if (!flag)
			{
				m_materialInstance.SetFloat(s_UVScaleX, scaleX);
			}
		}
		if (!Mathf.Approximately(scaleY, m_lastScaleY))
		{
			m_lastScaleY = scaleY;
			if (!flag)
			{
				m_materialInstance.SetFloat(s_UVScaleY, scaleY);
			}
		}
		if (!Mathf.Approximately(breathIntensity, m_lastBreathIntensity))
		{
			m_lastBreathIntensity = breathIntensity;
			if (!flag)
			{
				m_materialInstance.SetFloat(s_BreathIntensity, breathIntensity);
			}
		}
		if (!Mathf.Approximately(breathRotationZ, m_lastBreathRotationZ))
		{
			m_lastBreathRotationZ = breathRotationZ;
			if (!flag)
			{
				float value = Mathf.Repeat(breathRotationZ, 360f);
				m_materialInstance.SetFloat(s_BreathRotationZ, value);
			}
		}
		if (!Mathf.Approximately(breathOffsetX, m_lastBreathOffsetX))
		{
			m_lastBreathOffsetX = breathOffsetX;
			if (!flag)
			{
				m_materialInstance.SetFloat(s_BreathOffsetX, breathOffsetX);
			}
		}
		if (!Mathf.Approximately(breathOffsetY, m_lastBreathOffsetY))
		{
			m_lastBreathOffsetY = breathOffsetY;
			if (!flag)
			{
				m_materialInstance.SetFloat(s_BreathOffsetY, breathOffsetY);
			}
		}
	}

	private void Awake()
	{
		m_lastScaleX = scaleX;
		m_lastScaleY = scaleY;
		m_lastBreathIntensity = breathIntensity;
		m_lastBreathRotationZ = breathRotationZ;
		m_lastBreathOffsetX = breathOffsetX;
		m_lastBreathOffsetY = breathOffsetY;
		m_lImage = GetComponent<LImage>();
	}

	private void InitializeMaterialInstance()
	{
		m_sharedMaterial = m_lImage.material;
		if (!(m_sharedMaterial == null))
		{
			m_materialInstance = AssetManager.Instance.NewMaterial(m_sharedMaterial.name + " (BreathInstance)", m_sharedMaterial);
			if (m_materialInstance != null)
			{
				ApplyPropertiesToMaterial();
				m_lImage.material = m_materialInstance;
			}
		}
	}

	private void ApplyPropertiesToMaterial()
	{
		if (!(m_materialInstance == null))
		{
			float value = breathRotationZ - Mathf.Floor(breathRotationZ / 360f) * 360f;
			m_materialInstance.SetFloat(s_UVScaleX, scaleX);
			m_materialInstance.SetFloat(s_UVScaleY, scaleY);
			m_materialInstance.SetFloat(s_BreathIntensity, breathIntensity);
			m_materialInstance.SetFloat(s_BreathRotationZ, value);
			m_materialInstance.SetFloat(s_BreathOffsetX, breathOffsetX);
			m_materialInstance.SetFloat(s_BreathOffsetY, breathOffsetY);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_lImage != null && !m_initialized)
		{
			InitializeMaterialInstance();
			m_initialized = false;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void OnDestroy()
	{
		if (m_lImage != null && m_sharedMaterial != null)
		{
			m_lImage.material = m_sharedMaterial;
		}
		if (m_materialInstance != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref m_materialInstance);
		}
	}

	public override void ManualUpdate()
	{
	}
}
