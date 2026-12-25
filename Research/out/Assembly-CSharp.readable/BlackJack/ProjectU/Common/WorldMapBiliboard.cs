using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WorldMapBiliboard : MonoBehaviour
{
	private Quaternion _0024gBb;

	private Vector3 _0024GBb;

	public Camera m_mainCamera;

	private Transform _0024hBb;

	private void Start()
	{
		m_mainCamera = Camera.main;
		_0024gBb = Quaternion.FromToRotation(new Vector3(0f, 0f, 1f), _0024GBb);
		_0024hBb = transform;
	}

	private void Update()
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = Camera.main;
		}
		if (m_mainCamera != null && _0024hBb != null)
		{
			_0024hBb.rotation = m_mainCamera.transform.rotation * _0024gBb;
		}
	}
}
