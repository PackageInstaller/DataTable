using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace AzurEngine.QualityOverride;

public class LodBiasSink : IQualityParamSink
{
	private bool m_subscribed;

	public string ParamName => "lodBias";

	public float BaseValue
	{
		get
		{
			EnsureSubscribed();
			return ReadAuthoredBase();
		}
	}

	public float CurrentValue => QualitySettings.lodBias;

	private static float ReadAuthoredBase()
	{
		float valueOrDefault = (AzurQualityIDs.Lod?.Data?.LODBias.Value).GetValueOrDefault();
		if (valueOrDefault > 0f)
		{
			return valueOrDefault;
		}
		if (!(QualitySettings.lodBias > 0f))
		{
			return 1f;
		}
		return QualitySettings.lodBias;
	}

	private void EnsureSubscribed()
	{
		if (!m_subscribed)
		{
			QualityAgent<AzurLodSettings> lod = AzurQualityIDs.Lod;
			if (lod != null)
			{
				lod.OnQualityChanged += OnQualityChanged;
				m_subscribed = true;
			}
		}
	}

	private void OnQualityChanged(EAzurQuality quality)
	{
		QualityParamOverride.ForceRewrite(ParamName);
	}

	public void Shutdown()
	{
		if (m_subscribed)
		{
			QualityAgent<AzurLodSettings> lod = AzurQualityIDs.Lod;
			if (lod != null)
			{
				lod.OnQualityChanged -= OnQualityChanged;
			}
			m_subscribed = false;
		}
	}

	public void Apply(float finalValue)
	{
		QualitySettings.lodBias = finalValue;
	}

	public void Restore()
	{
		QualitySettings.lodBias = BaseValue;
	}
}
