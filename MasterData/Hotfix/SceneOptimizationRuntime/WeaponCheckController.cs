using UnityEngine;

[ExecuteInEditMode]
public class WeaponCheckController : MonoBehaviour
{
	private bool m_IsRotating;

	private bool m_IsMoving;

	private bool m_IsLeft;

	private Vector2 m_OriginPosForRotation;

	private Vector2 m_CurrentPosForRotation;

	private Vector2 m_OriginPosForMoving;

	private Vector2 m_CurrentPosForMoving;

	private Vector3 m_OriginEuler;

	private Vector3 m_OriginCameraPos;

	private GameObject m_CurrentPrefab;

	public string CurrentPrefabName;

	private void Update()
	{
		CheckMouse();
	}

	public void CheckMouse()
	{
		if (Input.GetMouseButtonDown(0) && !m_IsRotating)
		{
			m_IsRotating = true;
			m_OriginPosForRotation = Input.mousePosition;
			m_OriginEuler = transform.localEulerAngles;
			m_IsLeft = transform.forward.z < 0f;
			return;
		}
		if (Input.GetMouseButton(0) && m_IsRotating)
		{
			m_CurrentPosForRotation = Input.mousePosition;
			m_CurrentPosForRotation -= m_OriginPosForRotation;
			m_CurrentPosForRotation /= new Vector2(Screen.width, Screen.height);
			m_CurrentPosForRotation.x *= -1f;
			if (m_IsLeft)
			{
				m_CurrentPosForRotation.y *= -1f;
			}
			m_CurrentPosForRotation *= 180f;
			Vector3 vector = new Vector3(m_CurrentPosForRotation.y, m_CurrentPosForRotation.x, 0f);
			transform.localEulerAngles = m_OriginEuler + vector;
		}
		if (Input.GetMouseButtonUp(0))
		{
			m_IsRotating = false;
		}
		if (Input.GetMouseButtonDown(2) && !m_IsMoving)
		{
			m_IsMoving = true;
			m_OriginPosForMoving = Input.mousePosition;
			m_OriginCameraPos = Camera.main.transform.position;
			return;
		}
		if (Input.GetMouseButton(2) && m_IsMoving)
		{
			m_CurrentPosForMoving = Input.mousePosition;
			m_CurrentPosForMoving -= m_OriginPosForMoving;
			m_CurrentPosForMoving /= 1000f;
			m_CurrentPosForMoving *= -0.5f;
			Vector3 position = m_OriginCameraPos + Vector3.right * m_CurrentPosForMoving.x + Vector3.up * m_CurrentPosForMoving.y;
			if (position.x > 0.5f)
			{
				position.x = 0.5f;
			}
			if (position.x < -0.5f)
			{
				position.x = -0.5f;
			}
			if (position.y > 0.4f)
			{
				position.y = 0.4f;
			}
			if (position.y < -0.4f)
			{
				position.y = -0.4f;
			}
			Camera.main.transform.position = position;
		}
		if (Input.GetMouseButtonUp(2))
		{
			m_IsMoving = false;
		}
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			Vector3 position2 = Camera.main.transform.position + Vector3.forward * 0.1f;
			if (position2.z > -0.1f)
			{
				position2.z = -0.1f;
			}
			Camera.main.transform.position = position2;
		}
		else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			Vector3 position3 = Camera.main.transform.position - Vector3.forward * 0.1f;
			if (position3.z < -1.5f)
			{
				position3.z = -1.5f;
			}
			Camera.main.transform.position = position3;
		}
	}

	public GameObject SelectWeaponView(GameObject selectedPrefab, out bool edited, bool forceRefresh = false)
	{
		edited = false;
		if (m_CurrentPrefab != null && CurrentPrefabName == selectedPrefab.name && !forceRefresh)
		{
			return m_CurrentPrefab;
		}
		edited = true;
		if (forceRefresh)
		{
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				Object.DestroyImmediate(transform.GetChild(num).gameObject);
			}
		}
		else
		{
			Object.DestroyImmediate(m_CurrentPrefab);
		}
		m_CurrentPrefab = Object.Instantiate(selectedPrefab, transform);
		CurrentPrefabName = selectedPrefab.name;
		return m_CurrentPrefab;
	}
}
