using UnityEngine;

public class UniqueShadowSun : MonoBehaviour
{
	public static Light instance;

	private Light m_lightSource;

	private void Awake()
	{
		m_lightSource = GetComponent<Light>();
		if (!m_lightSource)
		{
			Debug.LogErrorFormat("No light component found in UniqueShadowSun '{0}!", name);
		}
	}

	private void OnEnable()
	{
		if ((bool)instance)
		{
			Debug.LogErrorFormat("Not setting 'UniqueShadowSun.instance' because '{0}' is already active!", instance.name);
		}
		else
		{
			instance = m_lightSource;
		}
	}

	private void OnDisable()
	{
		if (instance == null)
		{
			Debug.LogErrorFormat("'UniqueShadowSun.instance' is already null when disabling '{0}'!", name);
		}
		else if (instance != m_lightSource)
		{
			Debug.LogErrorFormat("Not UNsetting 'UniqueShadowSun.instance' because it points to someone else '{0}'!", instance.name);
		}
		else
		{
			instance = null;
		}
	}
}
