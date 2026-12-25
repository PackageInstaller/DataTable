using UnityEngine.Events;

namespace UnityEngine.UI;

[RequireComponent(typeof(Image))]
[AddComponentMenu("UI/Tweening/Image Material Float")]
public class TweenImageMaterialFloat : TweenMain
{
	public const string DefaultPropertyName = "_HoleRadius";

	private const string RuntimeMaterialNameSuffix = " (Tween Runtime)";

	public string propertyName = "_HoleRadius";

	public bool useRuntimeMaterialInstance = true;

	public float sliderMin;

	public float sliderMax = 1f;

	public float from;

	public float to = 1f;

	private float m_from;

	private float m_to;

	private Image m_image;

	private Material m_sourceMaterial;

	private Material m_runtimeMaterial;

	private bool m_ownsRuntimeMaterial;

	private bool m_hasLoggedMissingProperty;

	public float value
	{
		get
		{
			Material readMaterial = GetReadMaterial();
			string validPropertyName = GetValidPropertyName();
			if (readMaterial == null || !readMaterial.HasProperty(validPropertyName))
			{
				return 0f;
			}
			return readMaterial.GetFloat(validPropertyName);
		}
		set
		{
			SetMaterialFloat(value);
		}
	}

	protected override void OnInit()
	{
		if (!gameObject.activeSelf && activeOnPlay)
		{
			gameObject.SetActive(value: true);
		}
		RefreshTweenValueRange();
	}

	public override void ResetToBeginning()
	{
		RefreshTweenValueRange();
		base.ResetToBeginning();
	}

	protected override void OnUpdate(float p1)
	{
		value = Mathf.Lerp(m_from, m_to, p1);
	}

	public override void ToCurrentValue()
	{
		to = value;
	}

	public override void FromCurrentValue()
	{
		from = value;
	}

	public static TweenImageMaterialFloat Tween(GameObject p1, float p2, float p3, UnityAction p4 = null)
	{
		TweenImageMaterialFloat tweenImageMaterialFloat = TweenMain.Tween<TweenImageMaterialFloat>(p1, p2, p4);
		tweenImageMaterialFloat.from = tweenImageMaterialFloat.value;
		tweenImageMaterialFloat.to = p3;
		tweenImageMaterialFloat.RefreshTweenValueRange();
		tweenImageMaterialFloat.Play();
		return tweenImageMaterialFloat;
	}

	public static TweenImageMaterialFloat Tween(GameObject p1, float p2, float p3, float p4, UnityAction p5 = null)
	{
		return Tween(p1, p2, p3, p4, Style.Once, Method.Linear, p5);
	}

	public static TweenImageMaterialFloat Tween(GameObject p1, float p2, float p3, float p4, Style p5, Method p6, UnityAction p7 = null)
	{
		TweenImageMaterialFloat tweenImageMaterialFloat = TweenMain.Tween<TweenImageMaterialFloat>(p1, p2, p5, p6, p7);
		tweenImageMaterialFloat.from = p3;
		tweenImageMaterialFloat.to = p4;
		tweenImageMaterialFloat.RefreshTweenValueRange();
		tweenImageMaterialFloat.Play();
		return tweenImageMaterialFloat;
	}

	private void OnValidate()
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			propertyName = "_HoleRadius";
		}
		if (sliderMax < sliderMin)
		{
			sliderMax = sliderMin;
		}
	}

	private void OnDestroy()
	{
		if (!(m_runtimeMaterial == null))
		{
			if (m_ownsRuntimeMaterial && m_image != null && m_image.material == m_runtimeMaterial)
			{
				m_image.material = m_sourceMaterial;
			}
			if (m_ownsRuntimeMaterial)
			{
				Object.Destroy(m_runtimeMaterial);
			}
			m_runtimeMaterial = null;
			m_sourceMaterial = null;
			m_ownsRuntimeMaterial = false;
		}
	}

	private Image GetTargetImage()
	{
		if (m_image == null)
		{
			m_image = GetComponent<Image>();
		}
		return m_image;
	}

	private Material GetReadMaterial()
	{
		Image targetImage = GetTargetImage();
		if (!(targetImage != null))
		{
			return null;
		}
		return targetImage.material;
	}

	private Material GetWriteMaterial()
	{
		Image targetImage = GetTargetImage();
		if (targetImage == null || targetImage.material == null)
		{
			return null;
		}
		if (!Application.isPlaying || !useRuntimeMaterialInstance)
		{
			return targetImage.material;
		}
		Material material = targetImage.material;
		if (m_runtimeMaterial != null && material == m_runtimeMaterial)
		{
			return m_runtimeMaterial;
		}
		if (IsRuntimeMaterialInstance(material))
		{
			m_runtimeMaterial = material;
			m_ownsRuntimeMaterial = false;
			return m_runtimeMaterial;
		}
		m_sourceMaterial = material;
		m_runtimeMaterial = new Material(m_sourceMaterial);
		m_runtimeMaterial.name = m_sourceMaterial.name + " (Tween Runtime)";
		m_runtimeMaterial.hideFlags = HideFlags.DontSave;
		m_ownsRuntimeMaterial = true;
		targetImage.material = m_runtimeMaterial;
		return m_runtimeMaterial;
	}

	private void RefreshTweenValueRange()
	{
		float num = value;
		m_from = (fromOffset ? (num + from) : from);
		m_to = (toOffset ? (num + to) : to);
	}

	private void SetMaterialFloat(float p1)
	{
		Material writeMaterial = GetWriteMaterial();
		if (writeMaterial == null)
		{
			return;
		}
		string validPropertyName = GetValidPropertyName();
		if (!writeMaterial.HasProperty(validPropertyName))
		{
			if (!m_hasLoggedMissingProperty)
			{
				Debug.LogWarning("[TweenImageMaterialFloat] missing material property: " + validPropertyName, this);
				m_hasLoggedMissingProperty = true;
			}
			return;
		}
		writeMaterial.SetFloat(validPropertyName, p1);
		m_hasLoggedMissingProperty = false;
		Image targetImage = GetTargetImage();
		if (targetImage != null)
		{
			targetImage.SetMaterialDirty();
		}
	}

	private string GetValidPropertyName()
	{
		if (!string.IsNullOrEmpty(propertyName))
		{
			return propertyName;
		}
		return "_HoleRadius";
	}

	private static bool IsRuntimeMaterialInstance(Material p1)
	{
		if (p1 != null)
		{
			if ((p1.hideFlags & HideFlags.DontSave) == 0)
			{
				return p1.name.EndsWith(" (Tween Runtime)");
			}
			return true;
		}
		return false;
	}
}
