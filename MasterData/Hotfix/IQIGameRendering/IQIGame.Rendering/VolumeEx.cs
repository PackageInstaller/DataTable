using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

[ExecuteAlways]
public class VolumeEx : MonoBehaviour
{
	public VolumeProfile sharedProfile;

	private VolumeProfile m_InternalProfile;

	private List<BaseVolume> volumes;

	[SerializeField]
	private float m_Priority;

	private bool dirty;

	public VolumeProfile profile
	{
		get
		{
			if (m_InternalProfile == null)
			{
				m_InternalProfile = ScriptableObject.CreateInstance<VolumeProfile>();
				if (sharedProfile != null)
				{
					m_InternalProfile.name = sharedProfile.name;
					foreach (VolumeComponent component in sharedProfile.components)
					{
						if (component is BaseVolume)
						{
							VolumeComponent item = Object.Instantiate(component);
							m_InternalProfile.components.Add(item);
						}
					}
				}
			}
			return m_InternalProfile;
		}
		set
		{
			m_InternalProfile = value;
		}
	}

	public List<BaseVolume> CustomVolumes
	{
		get
		{
			if (profile == null || profile.components.Count < 1)
			{
				return null;
			}
			if (volumes == null || dirty)
			{
				volumes = new List<BaseVolume>();
				for (int i = 0; i < profile.components.Count; i++)
				{
					if (profile.components.get_Item(i) is BaseVolume)
					{
						BaseVolume baseVolume = (BaseVolume)profile.components.get_Item(i);
						baseVolume.Priority = m_Priority;
						volumes.Add(baseVolume);
					}
				}
				dirty = false;
			}
			return volumes;
		}
	}

	public float Priority
	{
		get
		{
			return m_Priority;
		}
		set
		{
			if (m_Priority != value)
			{
				m_Priority = value;
				UpdatePriority();
			}
		}
	}

	public bool HasInstantiatedProfile()
	{
		return m_InternalProfile != null;
	}

	private void UpdatePriority()
	{
		if (volumes != null && volumes.Count > 0)
		{
			for (int i = 0; i < volumes.Count; i++)
			{
				volumes.get_Item(i).Priority = m_Priority;
			}
			GameRenderPostProcess.Instance.UpdateVolumePriority(this);
		}
	}

	private void OnEnable()
	{
		GameRenderPostProcess.Instance.RegisterVolume(this);
	}

	private void OnDisable()
	{
		GameRenderPostProcess.Instance.UnregisterVolume(this);
		dirty = true;
	}

	private void OnDestroy()
	{
		GameRender.DestroyUnityObject(m_InternalProfile);
		m_InternalProfile = null;
	}

	public void SetDirty()
	{
		dirty = true;
	}
}
