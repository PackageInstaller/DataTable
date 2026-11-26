using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(ParticleSystem))]
public class ParticleSpeedScaler : MonoBehaviour
{
	public enum ScaleAccumulationMode
	{
		Multiplicative,
		Additive,
		MaxAxis,
		Average
	}

	public enum ScaleReferenceAxis
	{
		X,
		Y,
		Z,
		Average,
		Max,
		Min
	}

	[Header("层级缩放设置")]
	[Tooltip("启用层级缩放同步")]
	public bool enableHierarchicalScaling = true;

	[Tooltip("缩放累积模式")]
	public ScaleAccumulationMode accumulationMode = ScaleAccumulationMode.Average;

	[Tooltip("参考缩放轴")]
	public ScaleReferenceAxis referenceAxis = ScaleReferenceAxis.Average;

	[Tooltip("忽略的层级（从粒子系统向上数）")]
	public int ignoreLevels;

	[Tooltip("缩放乘数")]
	public float scaleMultiplier = 1f;

	[Header("受影响的参数")]
	public bool scaleStartSpeed = true;

	public bool scaleStartSize = true;

	public bool scaleVelocityOverLifetime = true;

	public bool scaleForceOverLifetime = true;

	[Header("缩放限制")]
	[Tooltip("最小缩放因子")]
	public float minScaleFactor = 0.1f;

	[Tooltip("最大缩放因子")]
	public float maxScaleFactor = 10f;

	[Header("调试")]
	public bool showDebugInfo;

	public bool drawScaleGizmos;

	private ParticleSystem m_ParticleSystem;

	private Transform m_ParticleTransform;

	private Transform[] m_ParentChain;

	private Vector3[] m_LastParentScales;

	private float m_LastWorldScaleFactor = 1f;

	private bool m_IsInitialized;

	private float m_OriginalStartSpeed;

	private float m_OriginalStartSize;

	private Vector3 m_OriginalVelocityOverLifetime;

	private Vector3 m_OriginalForceOverLifetime;

	private void Awake()
	{
		InitializeHierarchy();
	}

	private void InitializeHierarchy()
	{
		m_ParticleSystem = GetComponent<ParticleSystem>();
		m_ParticleTransform = transform;
		if (m_ParticleSystem == null)
		{
			Debug.LogError("ParticleSpeedScaler需要ParticleSystem组件", this);
			return;
		}
		CacheOriginalParameters();
		BuildParentChain();
		m_LastWorldScaleFactor = CalculateWorldScaleFactor();
		m_IsInitialized = true;
		if (showDebugInfo)
		{
			Debug.Log($"层级缩放器初始化完成 - 父级数量: {m_ParentChain?.Length ?? 0}, 缩放因子: {m_LastWorldScaleFactor:F2}", this);
		}
	}

	private void CacheOriginalParameters()
	{
		ParticleSystem.MainModule main = m_ParticleSystem.main;
		if (main.startSpeed.mode == ParticleSystemCurveMode.Constant)
		{
			m_OriginalStartSpeed = main.startSpeed.constant;
		}
		else if (main.startSpeed.mode == ParticleSystemCurveMode.TwoConstants)
		{
			m_OriginalStartSpeed = (main.startSpeed.constantMin + main.startSpeed.constantMax) / 2f;
		}
		if (main.startSize.mode == ParticleSystemCurveMode.Constant)
		{
			m_OriginalStartSize = main.startSize.constant;
		}
		if (m_ParticleSystem.velocityOverLifetime.enabled)
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = m_ParticleSystem.velocityOverLifetime;
			if (velocityOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				m_OriginalVelocityOverLifetime = new Vector3(velocityOverLifetime.x.constant, velocityOverLifetime.y.constant, velocityOverLifetime.z.constant);
			}
		}
		if (m_ParticleSystem.forceOverLifetime.enabled)
		{
			ParticleSystem.ForceOverLifetimeModule forceOverLifetime = m_ParticleSystem.forceOverLifetime;
			if (forceOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				m_OriginalForceOverLifetime = new Vector3(forceOverLifetime.x.constant, forceOverLifetime.y.constant, forceOverLifetime.z.constant);
			}
		}
	}

	private void BuildParentChain()
	{
		if (m_ParticleTransform == null)
		{
			return;
		}
		Transform parent = m_ParticleTransform.parent;
		int num = 0;
		while (parent != null)
		{
			num++;
			parent = parent.parent;
		}
		m_ParentChain = new Transform[num];
		m_LastParentScales = new Vector3[num];
		parent = m_ParticleTransform.parent;
		for (int i = 0; i < num; i++)
		{
			if (!(parent != null))
			{
				break;
			}
			m_ParentChain[i] = parent;
			m_LastParentScales[i] = parent.lossyScale;
			parent = parent.parent;
		}
	}

	private void Update()
	{
		if (enableHierarchicalScaling && m_IsInitialized && !(m_ParticleSystem == null) && HasHierarchyScaleChanged())
		{
			ApplyHierarchicalScaling();
		}
	}

	private bool HasHierarchyScaleChanged()
	{
		if (!m_IsInitialized || m_ParticleTransform == null)
		{
			return false;
		}
		float num = CalculateWorldScaleFactor();
		if (!Mathf.Approximately(num, m_LastWorldScaleFactor))
		{
			m_LastWorldScaleFactor = num;
			return true;
		}
		if (m_ParentChain == null || m_LastParentScales == null)
		{
			return false;
		}
		for (int i = 0; i < m_ParentChain.Length; i++)
		{
			if (m_ParentChain[i] != null)
			{
				Vector3 lossyScale = m_ParentChain[i].lossyScale;
				if (lossyScale != m_LastParentScales[i])
				{
					m_LastParentScales[i] = lossyScale;
					return true;
				}
			}
		}
		return false;
	}

	private float CalculateWorldScaleFactor()
	{
		if (!m_IsInitialized || m_ParticleTransform == null)
		{
			return 1f;
		}
		if (m_ParentChain == null || m_ParentChain.Length == 0)
		{
			return GetSingleScaleFactor(m_ParticleTransform.lossyScale);
		}
		float num = 1f;
		for (int i = 0; i < m_ParentChain.Length; i++)
		{
			if (m_ParentChain[i] != null && i >= ignoreLevels)
			{
				float singleScaleFactor = GetSingleScaleFactor(m_ParentChain[i].lossyScale);
				switch (accumulationMode)
				{
				case ScaleAccumulationMode.Multiplicative:
					num *= singleScaleFactor;
					break;
				case ScaleAccumulationMode.Additive:
					num += singleScaleFactor - 1f;
					break;
				case ScaleAccumulationMode.MaxAxis:
					num = Mathf.Max(num, singleScaleFactor);
					break;
				case ScaleAccumulationMode.Average:
					num = (num + singleScaleFactor) / 2f;
					break;
				}
			}
		}
		float singleScaleFactor2 = GetSingleScaleFactor(m_ParticleTransform.localScale);
		num *= singleScaleFactor2;
		return Mathf.Clamp(num, minScaleFactor, maxScaleFactor);
	}

	private float GetSingleScaleFactor(Vector3 scale)
	{
		return referenceAxis switch
		{
			ScaleReferenceAxis.X => scale.x, 
			ScaleReferenceAxis.Y => scale.y, 
			ScaleReferenceAxis.Z => scale.z, 
			ScaleReferenceAxis.Average => (scale.x + scale.y + scale.z) / 3f, 
			ScaleReferenceAxis.Max => Mathf.Max(scale.x, scale.y, scale.z), 
			ScaleReferenceAxis.Min => Mathf.Min(scale.x, scale.y, scale.z), 
			_ => scale.x, 
		};
	}

	private void ApplyHierarchicalScaling()
	{
		if (!m_IsInitialized || m_ParticleSystem == null)
		{
			return;
		}
		float value = m_LastWorldScaleFactor * scaleMultiplier;
		value = Mathf.Clamp(value, minScaleFactor, maxScaleFactor);
		ParticleSystem.MainModule main = m_ParticleSystem.main;
		if (scaleStartSpeed)
		{
			if (main.startSpeed.mode == ParticleSystemCurveMode.Constant)
			{
				float num = m_OriginalStartSpeed * value;
				main.startSpeed = Mathf.Max(0.01f, num);
				if (showDebugInfo)
				{
					Debug.Log($"StartSpeed缩放 - 因子: {value:F2}, 原始: {m_OriginalStartSpeed:F2}, 新值: {num:F2}", this);
				}
			}
			else if (main.startSpeed.mode == ParticleSystemCurveMode.TwoConstants)
			{
				ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
				float b = startSpeed.constantMin * value;
				float b2 = startSpeed.constantMax * value;
				main.startSpeed = new ParticleSystem.MinMaxCurve(Mathf.Max(0.01f, b), Mathf.Max(0.01f, b2));
			}
		}
		if (scaleStartSize && main.startSize.mode == ParticleSystemCurveMode.Constant)
		{
			float b3 = m_OriginalStartSize * value;
			main.startSize = Mathf.Max(0.01f, b3);
		}
		if (scaleVelocityOverLifetime && m_ParticleSystem.velocityOverLifetime.enabled)
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = m_ParticleSystem.velocityOverLifetime;
			if (velocityOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				velocityOverLifetime.x = m_OriginalVelocityOverLifetime.x * value;
				velocityOverLifetime.y = m_OriginalVelocityOverLifetime.y * value;
				velocityOverLifetime.z = m_OriginalVelocityOverLifetime.z * value;
			}
		}
		if (scaleForceOverLifetime && m_ParticleSystem.forceOverLifetime.enabled)
		{
			ParticleSystem.ForceOverLifetimeModule forceOverLifetime = m_ParticleSystem.forceOverLifetime;
			if (forceOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				forceOverLifetime.x = m_OriginalForceOverLifetime.x * value;
				forceOverLifetime.y = m_OriginalForceOverLifetime.y * value;
				forceOverLifetime.z = m_OriginalForceOverLifetime.z * value;
			}
		}
	}

	public void SetScaleFactor(float factor)
	{
		if (m_IsInitialized)
		{
			m_LastWorldScaleFactor = Mathf.Clamp(factor, minScaleFactor, maxScaleFactor);
			ApplyHierarchicalScaling();
		}
	}

	public float GetCurrentScaleFactor()
	{
		return m_LastWorldScaleFactor;
	}

	public void RefreshParentChain()
	{
		if (!m_IsInitialized)
		{
			InitializeHierarchy();
		}
		else
		{
			BuildParentChain();
		}
		ApplyHierarchicalScaling();
	}

	public string GetHierarchyInfo()
	{
		if (!m_IsInitialized)
		{
			return "未初始化";
		}
		if (m_ParentChain == null)
		{
			return "父级链为空";
		}
		string text = $"总层级数: {m_ParentChain.Length}\n";
		text += $"当前缩放因子: {m_LastWorldScaleFactor:F2}\n";
		text += $"累积模式: {accumulationMode}\n";
		text += $"参考轴: {referenceAxis}\n";
		for (int i = 0; i < m_ParentChain.Length; i++)
		{
			if (m_ParentChain[i] != null)
			{
				float singleScaleFactor = GetSingleScaleFactor(m_ParentChain[i].lossyScale);
				text += $"层级 {i}: {m_ParentChain[i].name} - 缩放: {m_ParentChain[i].lossyScale} (因子: {singleScaleFactor:F2})\n";
			}
		}
		return text;
	}

	public void ResetToOriginal()
	{
		if (!m_IsInitialized || m_ParticleSystem == null)
		{
			return;
		}
		ParticleSystem.MainModule main = m_ParticleSystem.main;
		if (main.startSpeed.mode == ParticleSystemCurveMode.Constant)
		{
			main.startSpeed = m_OriginalStartSpeed;
		}
		if (main.startSize.mode == ParticleSystemCurveMode.Constant)
		{
			main.startSize = m_OriginalStartSize;
		}
		if (m_ParticleSystem.velocityOverLifetime.enabled)
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = m_ParticleSystem.velocityOverLifetime;
			if (velocityOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				velocityOverLifetime.x = m_OriginalVelocityOverLifetime.x;
				velocityOverLifetime.y = m_OriginalVelocityOverLifetime.y;
				velocityOverLifetime.z = m_OriginalVelocityOverLifetime.z;
			}
		}
		if (m_ParticleSystem.forceOverLifetime.enabled)
		{
			ParticleSystem.ForceOverLifetimeModule forceOverLifetime = m_ParticleSystem.forceOverLifetime;
			if (forceOverLifetime.x.mode == ParticleSystemCurveMode.Constant)
			{
				forceOverLifetime.x = m_OriginalForceOverLifetime.x;
				forceOverLifetime.y = m_OriginalForceOverLifetime.y;
				forceOverLifetime.z = m_OriginalForceOverLifetime.z;
			}
		}
	}

	private void OnEnable()
	{
		if (!m_IsInitialized)
		{
			InitializeHierarchy();
		}
		else
		{
			ApplyHierarchicalScaling();
		}
	}
}
