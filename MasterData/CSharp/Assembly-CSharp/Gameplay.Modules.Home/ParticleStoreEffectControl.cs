using UnityEngine;

namespace Gameplay.Modules.Home;

public class ParticleStoreEffectControl : MonoBehaviour
{
	[SerializeField]
	private GameObject[] effectRootList;

	private int m_curShowLevel;

	public void SetShowLevel(int showLevel)
	{
		m_curShowLevel = showLevel;
		UpdateShowLevel();
	}

	private void UpdateShowLevel()
	{
		for (int i = 0; i < effectRootList.Length; i++)
		{
			GameObject obj = effectRootList[i];
			bool active = m_curShowLevel > i;
			obj.SetActive(active);
		}
	}

	private void Start()
	{
		UpdateShowLevel();
	}

	private void OnDestroy()
	{
	}
}
