using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class WindManagerObject : MonoBehaviour
{
	public CWindManager m_windManager = new CWindManager();

	private void Start()
	{
	}

	private void Update()
	{
		m_windManager.Update();
	}
}
