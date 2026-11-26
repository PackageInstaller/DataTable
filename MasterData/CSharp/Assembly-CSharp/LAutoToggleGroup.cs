using Lens.Framework.UI;
using UnityEngine;

public class LAutoToggleGroup : MonoBehaviour
{
	private LToggleGroup m_toggleGroup;

	public LToggle toggle;

	private void OnEnable()
	{
		m_toggleGroup = transform.parent.GetComponent<LToggleGroup>();
		if ((bool)m_toggleGroup)
		{
			toggle.group = m_toggleGroup;
		}
	}

	private void OnDisable()
	{
		if ((bool)m_toggleGroup)
		{
			toggle.group = null;
		}
	}
}
