using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class VolumeTimelineContainer : MonoBehaviour
{
	public enum EParamType
	{
		Float,
		Int,
		Bool
	}

	public VolumeProfile volumeProfile;

	public VolumeProfile fogVolumeProfile;

	public FeatureProfile featureProfile;

	private int m_ProfileHandleId;

	private int m_ProfileFogHandleId;

	private GameObject m_FeatureSettingsGo;

	[NonSerialized]
	public VolumeProfile runtimeVolumeProfile;

	[NonSerialized]
	public FeatureProfile runtimeFeatureProfile;

	[NonSerialized]
	public VolumeProfile runtimeFogVolumeProfile;

	[NonSerialized]
	public Dictionary<Type, VolumeComponent> comps = new Dictionary<Type, VolumeComponent>();

	[NonSerialized]
	public Dictionary<Type, VolumeComponent> fogComps = new Dictionary<Type, VolumeComponent>();

	[NonSerialized]
	public Dictionary<Type, FeatureSetting> settings = new Dictionary<Type, FeatureSetting>();

	private void Start()
	{
		Fix();
	}

	private VolumeProfile CopyVolume(VolumeProfile source)
	{
		VolumeProfile volumeProfile = AssetManager.Instance.Instantiate("VolumeTimelineC CV", source);
		volumeProfile.components = new List<VolumeComponent>();
		foreach (VolumeComponent component in source.components)
		{
			volumeProfile.components.Add(AssetManager.Instance.Instantiate("VolumeTimelineC CV comps", component));
		}
		return volumeProfile;
	}

	private FeatureProfile CopyFeature(FeatureProfile source)
	{
		FeatureProfile featureProfile = AssetManager.Instance.Instantiate("VolumeTimelineC CF", source);
		featureProfile.settings = new List<FeatureSetting>();
		foreach (FeatureSetting setting in source.settings)
		{
			featureProfile.settings.Add(AssetManager.Instance.Instantiate("VolumeTimelineC CF comps", setting));
		}
		return featureProfile;
	}

	private void OnValidate()
	{
		Fix();
	}

	private void Fix()
	{
		if (runtimeFogVolumeProfile != null)
		{
			foreach (VolumeComponent component in runtimeFogVolumeProfile.components)
			{
				AssetManager.Instance.DestroyInstantiatedObj(component);
			}
			AssetManager.Instance.DestroyInstantiatedObj(runtimeFogVolumeProfile);
			runtimeFogVolumeProfile = null;
		}
		if (runtimeFeatureProfile != null)
		{
			foreach (FeatureSetting setting in runtimeFeatureProfile.settings)
			{
				AssetManager.Instance.DestroyInstantiatedObj(setting);
			}
			AssetManager.Instance.DestroyInstantiatedObj(runtimeFeatureProfile);
			runtimeFeatureProfile = null;
		}
		if (runtimeVolumeProfile != null)
		{
			foreach (VolumeComponent component2 in runtimeVolumeProfile.components)
			{
				AssetManager.Instance.DestroyInstantiatedObj(component2);
			}
			AssetManager.Instance.DestroyInstantiatedObj(runtimeVolumeProfile);
			runtimeVolumeProfile = null;
		}
		if (volumeProfile != null)
		{
			runtimeVolumeProfile = CopyVolume(volumeProfile);
			if (!VolumeProfileManager.Contains(m_ProfileHandleId))
			{
				m_ProfileHandleId = VolumeProfileManager.Add(runtimeVolumeProfile);
			}
			Volume volume = VolumeProfileManager.GetVolume(m_ProfileHandleId);
			volume.sharedProfile = runtimeVolumeProfile;
			volume.renderPassEvent = 900;
			volume.priority = 10f;
			foreach (VolumeComponent component3 in runtimeVolumeProfile.components)
			{
				comps.set_Item(component3.GetType(), component3);
			}
		}
		if (featureProfile != null)
		{
			if (m_FeatureSettingsGo == null)
			{
				m_FeatureSettingsGo = new GameObject("[volume timeline temp object, don't save]");
				m_FeatureSettingsGo.transform.SetParent(VolumeProfileManager.profileGo.transform);
			}
			FeatureSettings featureSettings = m_FeatureSettingsGo.GetComponent<FeatureSettings>();
			if (featureSettings == null)
			{
				featureSettings = m_FeatureSettingsGo.AddComponent<FeatureSettings>();
			}
			runtimeFeatureProfile = CopyFeature(featureProfile);
			featureSettings.SetData(runtimeFeatureProfile);
			featureSettings.enabled = false;
			featureSettings.enabled = true;
			foreach (FeatureSetting setting2 in runtimeFeatureProfile.settings)
			{
				settings.set_Item(setting2.GetType(), setting2);
			}
		}
		if (!(fogVolumeProfile != null))
		{
			return;
		}
		runtimeFogVolumeProfile = CopyVolume(fogVolumeProfile);
		if (!VolumeProfileManager.Contains(m_ProfileFogHandleId))
		{
			m_ProfileFogHandleId = VolumeProfileManager.Add(runtimeFogVolumeProfile);
		}
		Volume volume2 = VolumeProfileManager.GetVolume(m_ProfileFogHandleId);
		volume2.sharedProfile = runtimeFogVolumeProfile;
		volume2.priority = 10f;
		volume2.renderPassEvent = 300;
		foreach (VolumeComponent component4 in runtimeFogVolumeProfile.components)
		{
			fogComps.set_Item(component4.GetType(), component4);
		}
	}

	private void OnEnable()
	{
		Fix();
		Volume volume = VolumeProfileManager.GetVolume(m_ProfileHandleId);
		if (volume != null)
		{
			volume.enabled = true;
		}
		volume = VolumeProfileManager.GetVolume(m_ProfileFogHandleId);
		if (volume != null)
		{
			volume.enabled = true;
		}
	}

	private void OnDisable()
	{
		Volume volume = VolumeProfileManager.GetVolume(m_ProfileHandleId);
		if (volume != null)
		{
			volume.enabled = false;
		}
		volume = VolumeProfileManager.GetVolume(m_ProfileFogHandleId);
		if (volume != null)
		{
			volume.enabled = false;
		}
	}

	private void OnDestroy()
	{
		VolumeProfileManager.Remove(m_ProfileHandleId);
		VolumeProfileManager.Remove(m_ProfileFogHandleId);
		m_ProfileHandleId = 0;
		m_ProfileFogHandleId = 0;
		if (m_FeatureSettingsGo != null)
		{
			CoreUtils.Destroy(m_FeatureSettingsGo);
			m_FeatureSettingsGo = null;
		}
		if (runtimeFogVolumeProfile != null)
		{
			CoreUtils.Destroy(runtimeFogVolumeProfile);
		}
		if (runtimeFeatureProfile != null)
		{
			CoreUtils.Destroy(runtimeFeatureProfile);
		}
		if (runtimeVolumeProfile != null)
		{
			CoreUtils.Destroy(runtimeVolumeProfile);
		}
	}
}
