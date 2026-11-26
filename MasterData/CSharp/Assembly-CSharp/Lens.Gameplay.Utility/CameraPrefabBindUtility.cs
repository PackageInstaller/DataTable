using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Utility;

public class CameraPrefabBindUtility : MonoBehaviour
{
	public GameObject prefab;

	public Vector3 offset;

	public Quaternion rotation;

	private GameObject m_prefab;

	private void Start()
	{
	}

	private void OnDisable()
	{
		if (m_prefab != null)
		{
			if (SingletonMonoManager<UpdateSource>.isInstanced)
			{
				Object.Destroy(m_prefab);
			}
			else
			{
				Object.DestroyImmediate(m_prefab);
			}
			m_prefab = null;
		}
	}

	private void OnEnable()
	{
		if (!(prefab == null) && m_prefab == null)
		{
			if (SingletonMonoManager<UpdateSource>.isInstanced)
			{
				m_prefab = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
				m_prefab.transform.SetParent(CameraManager.mainCamera.transform);
				m_prefab.transform.localPosition = offset;
				m_prefab.transform.localRotation = rotation;
			}
			else if (Camera.main != null)
			{
				m_prefab = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
				m_prefab.transform.SetParent(Camera.main.transform);
				m_prefab.transform.localPosition = offset;
				m_prefab.transform.localRotation = rotation;
			}
			else
			{
				Debug.LogError("Dont has MainCamera please set Camera to mainCamera");
			}
		}
	}

	private void OnDestroy()
	{
		if (m_prefab != null)
		{
			if (SingletonMonoManager<UpdateSource>.isInstanced)
			{
				Object.Destroy(m_prefab);
			}
			else
			{
				Object.DestroyImmediate(m_prefab);
			}
			m_prefab = null;
		}
	}

	private void Update()
	{
		if (!SingletonMonoManager<UpdateSource>.isInstanced && m_prefab != null)
		{
			m_prefab.transform.localPosition = offset;
			m_prefab.transform.localRotation = rotation;
		}
	}
}
