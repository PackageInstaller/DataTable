using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WorldMapBiliboard : MonoBehaviour
{
	private Quaternion _0024nzA;

	private Vector3 _0024NzA;

	public Camera m_mainCamera;

	private Transform _0024ozA;

	private void Start()
	{
		m_mainCamera = Camera.main;
		_0024nzA = Quaternion.FromToRotation(new Vector3(0f, 0f, 1f), _0024NzA);
		_0024ozA = transform;
	}

	private void Update()
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = Camera.main;
		}
		if (m_mainCamera != null && _0024ozA != null)
		{
			_0024ozA.rotation = m_mainCamera.transform.rotation * _0024nzA;
		}
	}
}
