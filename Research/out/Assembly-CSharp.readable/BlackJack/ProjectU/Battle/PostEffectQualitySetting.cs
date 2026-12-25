using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Battle;

public class PostEffectQualitySetting : MonoBehaviour, IQualityInterface
{
	private PostProcessLayer m_postProcessLayer;

	public PostProcessVolume m_postProcessVolume;

	private void Awake()
	{
		m_postProcessLayer = GetComponent<PostProcessLayer>();
		if (m_postProcessLayer != null)
		{
			m_postProcessVolume = m_postProcessLayer.GetComponentInChildren<PostProcessVolume>();
		}
		RegisterQualityChange();
		ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
	}

	private void OnDestroy()
	{
		RemoveQualityChange();
	}

	public void ChangeQuality(int p1)
	{
		if (!(m_postProcessLayer == null))
		{
			switch (p1)
			{
			case 0:
				m_postProcessLayer.enabled = false;
				ToggleBloom(p1: false);
				break;
			case 1:
				m_postProcessLayer.enabled = true;
				ToggleBloom(p1: true);
				break;
			case 2:
				m_postProcessLayer.enabled = true;
				ToggleBloom(p1: true);
				break;
			}
		}
	}

	private Bloom FindBloomSetting()
	{
		foreach (PostProcessEffectSettings setting in m_postProcessVolume.profile.settings)
		{
			if (setting is Bloom)
			{
				return setting as Bloom;
			}
		}
		return null;
	}

	private void ToggleBloom(bool p1)
	{
		Bloom bloom = FindBloomSetting();
		if (bloom != null)
		{
			bloom.enabled.Override(p1);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Quality_Change, ChangeQuality);
	}
}
