using UnityEngine;

namespace BlackJack.ProjectU.Test;

public class AutoDisableParticle : MonoBehaviour
{
	public GameObject m_efxObject;

	private void OnDisable()
	{
		m_efxObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		m_efxObject.SetActive(value: true);
	}
}
