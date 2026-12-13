using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WorldMapBiliboard : MonoBehaviour
{
	private Quaternion _0024Ibb;

	private Vector3 _0024jbb;

	public Camera m_mainCamera;

	private Transform _0024Jbb;

	private void Start()
	{
		m_mainCamera = Camera.main;
		_0024Ibb = Quaternion.FromToRotation(new Vector3(0f, 0f, 1f), _0024jbb);
		_0024Jbb = transform;
	}

	private void Update()
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = Camera.main;
		}
		if (m_mainCamera != null && _0024Jbb != null)
		{
			_0024Jbb.rotation = m_mainCamera.transform.rotation * _0024Ibb;
		}
	}
}
