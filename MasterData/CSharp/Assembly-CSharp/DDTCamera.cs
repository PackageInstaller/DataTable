using UnityEngine;

public class DDTCamera : MonoBehaviour
{
	public Camera m_Camera;

	private float m_DebugCameraMovSpeedMultiplier = 0.1f;

	private Vector2 m_DebugCameraMovSpeedMultiplierRange = new Vector2(0.01f, 10f);

	private float m_DebugCameraPitch;

	private float m_DebugCameraYaw;

	private void Awake()
	{
		m_Camera = GetComponent<Camera>();
	}

	private void Start()
	{
		transform.position = Camera.main.transform.position;
		transform.rotation = Camera.main.transform.rotation;
	}

	public void InitializeCamRotation()
	{
		m_DebugCameraYaw = transform.eulerAngles.y;
		m_DebugCameraPitch = transform.eulerAngles.x;
	}

	private void Update()
	{
		float num = ((m_DebugCameraMovSpeedMultiplier < 1f) ? 2f : 10f);
		m_DebugCameraMovSpeedMultiplier += Input.mouseScrollDelta.y * num * Time.unscaledDeltaTime;
		m_DebugCameraMovSpeedMultiplier = Mathf.Clamp(m_DebugCameraMovSpeedMultiplier, m_DebugCameraMovSpeedMultiplierRange.x, m_DebugCameraMovSpeedMultiplierRange.y);
		float num2 = 50f * m_DebugCameraMovSpeedMultiplier;
		float num3 = 100f;
		Vector3 zero = Vector3.zero;
		zero.z = Input.GetAxisRaw("Vertical") * num2 * Time.unscaledDeltaTime;
		zero.x = Input.GetAxisRaw("Horizontal") * num2 * Time.unscaledDeltaTime;
		if (Input.GetKey(KeyCode.E))
		{
			zero.y = 0.8f * num2 * Time.unscaledDeltaTime;
		}
		if (Input.GetKey(KeyCode.Q))
		{
			zero.y = -0.8f * num2 * Time.unscaledDeltaTime;
		}
		transform.position += transform.right * zero.x + transform.forward * zero.z + Vector3.up * zero.y;
		if (Input.GetMouseButton(0))
		{
			m_DebugCameraYaw += Input.GetAxis("Mouse X") * num3 * Time.unscaledDeltaTime;
			m_DebugCameraPitch += (0f - Input.GetAxis("Mouse Y")) * num3 * Time.unscaledDeltaTime;
			transform.eulerAngles = new Vector3(m_DebugCameraPitch, m_DebugCameraYaw, 0f);
		}
	}

	public float GetDebugCameraMovSpeedMultiplier()
	{
		return m_DebugCameraMovSpeedMultiplier;
	}
}
