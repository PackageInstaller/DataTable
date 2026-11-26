using Lens.Framework.Managers;
using UnityEngine;

namespace CAT;

[AddComponentMenu("引擎工具/键鼠触屏飞行")]
public class MouseKeybordTouchControlUtillity : MonoBehaviour
{
	private bool m_touchedLeft;

	private bool m_touchedRight;

	private Vector2 m_positionLeft;

	private Vector2 m_positionRight;

	public float moveSpeed = 12f;

	public float rotateSpeed = 1f;

	public float maxUpAngle = 60f;

	private void Update()
	{
		if (Input.GetMouseButtonDown(1))
		{
			CameraManager.SetCursor(isShow: false);
		}
		if (Input.GetMouseButtonUp(1))
		{
			CameraManager.SetCursor(isShow: true);
		}
	}

	private void FixedUpdate()
	{
		if (maxUpAngle > 89f)
		{
			maxUpAngle = 89f;
		}
		else if (maxUpAngle <= 0f)
		{
			maxUpAngle = 1f;
		}
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			if (Input.GetKey(KeyCode.W))
			{
				transform.position += transform.forward * Time.deltaTime * moveSpeed;
			}
			if (Input.GetKey(KeyCode.S))
			{
				transform.position -= transform.forward * Time.deltaTime * moveSpeed;
			}
			if (Input.GetKey(KeyCode.A))
			{
				transform.position -= transform.right * Time.deltaTime * moveSpeed;
			}
			if (Input.GetKey(KeyCode.D))
			{
				transform.position += transform.right * Time.deltaTime * moveSpeed;
			}
			if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.E))
			{
				transform.position += transform.up * Time.deltaTime * moveSpeed;
			}
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.Q))
			{
				transform.position -= transform.up * Time.deltaTime * moveSpeed;
			}
			if (Cursor.lockState == CursorLockMode.Locked)
			{
				float axis = Input.GetAxis("Mouse Y");
				float axis2 = Input.GetAxis("Mouse X");
				Vector3 eulerAngles = transform.rotation.eulerAngles;
				if (eulerAngles.x > 90f)
				{
					eulerAngles.x -= 360f;
				}
				eulerAngles.x = Mathf.Max(0f - maxUpAngle, Mathf.Min(maxUpAngle, eulerAngles.x - axis * Time.deltaTime * 180f * rotateSpeed));
				eulerAngles.y += axis2 * Time.deltaTime * 180f * rotateSpeed;
				eulerAngles.z = 0f;
				transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
		if (!Input.touchSupported)
		{
			return;
		}
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = Vector2.zero;
		bool flag = false;
		if (Input.touches.Length != 0)
		{
			Touch touch = Input.touches[0];
			if (touch.position.x < (float)(Screen.width / 2))
			{
				if (m_touchedLeft && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
				{
					m_touchedLeft = false;
				}
				if (!m_touchedLeft && touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
				{
					m_touchedLeft = true;
					m_positionLeft = touch.position;
				}
				if (m_touchedLeft)
				{
					vector = touch.position - m_positionLeft;
				}
				flag = true;
			}
			else
			{
				if (m_touchedRight && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
				{
					m_touchedRight = false;
				}
				if (!m_touchedRight && touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
				{
					m_touchedRight = true;
					m_positionRight = touch.position;
				}
				if (m_touchedRight)
				{
					vector2 = touch.position - m_positionRight;
					m_positionRight = touch.position;
				}
			}
		}
		if (Input.touches.Length > 1)
		{
			Touch touch2 = Input.touches[1];
			if (touch2.position.x < (float)(Screen.width / 2))
			{
				if (!flag)
				{
					if (m_touchedLeft && (touch2.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Stationary))
					{
						m_touchedLeft = false;
					}
					if (!m_touchedLeft && touch2.phase != TouchPhase.Ended && touch2.phase != TouchPhase.Stationary)
					{
						m_touchedLeft = true;
						m_positionLeft = touch2.position;
					}
					if (m_touchedLeft)
					{
						vector = touch2.position - m_positionLeft;
					}
				}
			}
			else if (flag)
			{
				if (m_touchedRight && (touch2.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Stationary))
				{
					m_touchedRight = false;
				}
				if (!m_touchedRight && touch2.phase != TouchPhase.Ended && touch2.phase != TouchPhase.Stationary)
				{
					m_touchedRight = true;
					m_positionRight = touch2.position;
				}
				if (m_touchedRight)
				{
					vector2 = touch2.position - m_positionRight;
					m_positionRight = touch2.position;
				}
			}
		}
		transform.position += transform.forward * vector.y * Time.deltaTime * moveSpeed * 0.005f + transform.right * vector.x * Time.deltaTime * moveSpeed * 0.005f;
		Vector3 eulerAngles2 = transform.rotation.eulerAngles;
		if (eulerAngles2.x > 90f)
		{
			eulerAngles2.x -= 360f;
		}
		eulerAngles2.x = Mathf.Max(0f - maxUpAngle, Mathf.Min(maxUpAngle, eulerAngles2.x - vector2.y * Time.deltaTime * 180f * rotateSpeed * 0.05f));
		eulerAngles2.y += vector2.x * Time.deltaTime * 180f * rotateSpeed * 0.05f;
		eulerAngles2.z = 0f;
		transform.rotation = Quaternion.Euler(eulerAngles2);
	}
}
