using UnityEngine;

public class WeatherComponent_Moon : MonoBehaviour
{
	public Transform moon;

	private Material m_RuntimeMoonMaterial;

	private Transform m_RuntimeMoonTransform;

	private WeatherMgr m_WeatherMgr;

	public void Init(WeatherMgr weatherMgr)
	{
		m_WeatherMgr = weatherMgr;
		initMoon();
	}

	private void initMoon()
	{
		if (m_RuntimeMoonTransform == null && moon != null)
		{
			m_RuntimeMoonTransform = Object.Instantiate(moon);
			moon.gameObject.SetActive(value: false);
			Light moonLight = m_WeatherMgr.GetMoonLight();
			if (moonLight != null)
			{
				m_RuntimeMoonTransform.SetParent(moonLight.transform);
				m_RuntimeMoonTransform.gameObject.SetActive(value: true);
			}
			Camera mainCamera = m_WeatherMgr.GetMainCamera();
			if (mainCamera != null)
			{
				if (mainCamera.farClipPlane < 2000f)
				{
					m_RuntimeMoonTransform.localPosition = new Vector3(0f, 0f, mainCamera.farClipPlane * -1f);
					m_RuntimeMoonTransform.localEulerAngles = new Vector3(270f, 0f, 0f);
				}
				else
				{
					m_RuntimeMoonTransform.localPosition = new Vector3(0f, 0f, -2000f);
					m_RuntimeMoonTransform.localEulerAngles = new Vector3(270f, 0f, 0f);
				}
			}
			m_RuntimeMoonTransform.localScale = Vector3.zero;
		}
		if (m_RuntimeMoonMaterial == null)
		{
			MeshRenderer component = moon.GetComponent<MeshRenderer>();
			if (component != null)
			{
				m_RuntimeMoonMaterial = Object.Instantiate(component.sharedMaterial);
			}
			MeshRenderer component2 = m_RuntimeMoonTransform.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				component2.sharedMaterial = m_RuntimeMoonMaterial;
			}
		}
	}

	public void SetMoonSize(float size)
	{
		if (!(m_RuntimeMoonTransform != null))
		{
			return;
		}
		Camera mainCamera = m_WeatherMgr.GetMainCamera();
		if (mainCamera != null)
		{
			float num = 1f;
			if (mainCamera.farClipPlane < 2000f)
			{
				num = mainCamera.farClipPlane / 2000f;
			}
			m_RuntimeMoonTransform.localScale = Vector3.one * num * size;
		}
	}

	public Material GetMoonMaterial()
	{
		return m_RuntimeMoonMaterial;
	}
}
