using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FreeCameraController : MonoSingleton<FreeCameraController>
{
	public float m_LookSpeedController = 120f;

	public float m_LookSpeedMouse = 4f;

	public float m_MoveSpeed = 10f;

	public float m_MoveSpeedIncrement = 2.5f;

	public float m_FovSpeed = 10f;

	public float m_LookSpeedAcc = 10f;

	private CinemachineBrain KPOAKJLILBO;

	private Camera FIDKFDAAMKD;

	private MessageSystemEx JJCMOPDNFMP;

	private bool JLDANEKNAAH;

	private List<Canvas> KJJGNMPNNJA = new List<Canvas>();

	private int IHEFOIJIIPD = 1;

	private static string MLABHLDBBJD = "Mouse X";

	private static string HOFKOOPBFHI = "Mouse Y";

	private static string EGCKECPNJBL = "Mouse ScrollWheel";

	public void EIDLNOECEOA(bool ECACABAAFDJ)
	{
		JLDANEKNAAH = ECACABAAFDJ;
		if (KPOAKJLILBO != null)
		{
			KPOAKJLILBO.enabled = !ECACABAAFDJ;
		}
		if (ECACABAAFDJ)
		{
			KJJGNMPNNJA = new List<Canvas>();
			Canvas[] array = Object.FindObjectsOfType<Canvas>();
			foreach (Canvas canvas in array)
			{
				if (canvas.gameObject.activeInHierarchy)
				{
					KJJGNMPNNJA.Add(canvas);
				}
			}
			foreach (Canvas item in KJJGNMPNNJA)
			{
				item.gameObject.SetActive(value: false);
			}
			if (JJCMOPDNFMP != null)
			{
				JJCMOPDNFMP.SendMessage(1000079u, null);
				JJCMOPDNFMP.SendMessage(1000095u, false, CPNPJMDIHLD.FreeCamera);
			}
			return;
		}
		foreach (Canvas item2 in KJJGNMPNNJA)
		{
			if (item2 != null)
			{
				item2.gameObject.SetActive(value: true);
			}
		}
		if (JJCMOPDNFMP != null)
		{
			JJCMOPDNFMP.SendMessage(1000095u, true, CPNPJMDIHLD.FreeCamera);
		}
	}

	public void Update()
	{
		if (JLDANEKNAAH)
		{
			MJCINCLOOJO();
			HIAKFCKMHHB();
			if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.I))
			{
				GIPOELMMAHP();
			}
		}
	}

	private void HIAKFCKMHHB()
	{
		float num = 0f;
		float num2 = 0f;
		if (GFInput.GetMouseButton(1))
		{
			num = Input.GetAxis(MLABHLDBBJD) * m_LookSpeedMouse;
			num2 = Input.GetAxis(HOFKOOPBFHI) * m_LookSpeedMouse;
		}
		float axis = Input.GetAxis(EGCKECPNJBL);
		if (axis != 0f)
		{
			m_MoveSpeed += axis * m_MoveSpeedIncrement;
			m_MoveSpeed = Mathf.Clamp(m_MoveSpeed, 1f, 50f);
		}
		float num3 = 0f;
		float num4 = 0f;
		if (Input.GetKey(KeyCode.W))
		{
			num3++;
		}
		if (Input.GetKey(KeyCode.S))
		{
			num3--;
		}
		if (Input.GetKey(KeyCode.A))
		{
			num4--;
		}
		if (Input.GetKey(KeyCode.D))
		{
			num4++;
		}
		if (num != 0f || num2 != 0f || num3 != 0f || num4 != 0f)
		{
			float x = transform.localEulerAngles.x;
			float y = transform.localEulerAngles.y + num;
			float num5 = x - num2;
			if (x <= 90f && num5 >= 0f)
			{
				num5 = Mathf.Clamp(num5, 0f, 90f);
			}
			if (x >= 270f)
			{
				num5 = Mathf.Clamp(num5, 270f, 360f);
			}
			transform.localRotation = Quaternion.Euler(num5, y, transform.localEulerAngles.z);
			float num6 = Time.unscaledDeltaTime * m_MoveSpeed;
			transform.position += transform.forward * num6 * num3 + transform.right * num6 * num4;
		}
		float num7 = 0f;
		if (Input.GetKey(KeyCode.Minus))
		{
			num7--;
		}
		if (Input.GetKey(KeyCode.Equals))
		{
			num7++;
		}
		if (num7 != 0f)
		{
			FIDKFDAAMKD.fieldOfView += num7 * m_FovSpeed * Time.unscaledDeltaTime;
		}
		float num8 = 0f;
		if (Input.GetKey(KeyCode.LeftBracket))
		{
			num8--;
		}
		if (Input.GetKey(KeyCode.RightBracket))
		{
			num8++;
		}
		if (num8 != 0f)
		{
			m_LookSpeedMouse += num8 * m_LookSpeedAcc * Time.unscaledDeltaTime;
			m_LookSpeedMouse = Mathf.Clamp(m_LookSpeedMouse, 1f, 15f);
		}
	}

	private void OnEnable()
	{
		KPOAKJLILBO = GetComponent<CinemachineBrain>();
		FIDKFDAAMKD = GetComponent<Camera>();
		JJCMOPDNFMP = Singleton<MessageSystemEx>.Instance;
	}

	private void GIPOELMMAHP()
	{
		switch (IHEFOIJIIPD)
		{
		default:
			DebugCenter.Instance.MLOELOEPCIB(1f);
			break;
		case 1:
			DebugCenter.Instance.MLOELOEPCIB(0f);
			break;
		case 2:
			DebugCenter.Instance.MLOELOEPCIB(0.1f);
			break;
		}
		IHEFOIJIIPD = (IHEFOIJIIPD + 1) % 3;
	}

	private void MJCINCLOOJO()
	{
		Canvas[] array = Object.FindObjectsOfType<Canvas>();
		foreach (Canvas canvas in array)
		{
			if (canvas.gameObject.activeInHierarchy && !KJJGNMPNNJA.Contains(canvas))
			{
				KJJGNMPNNJA.Add(canvas);
				canvas.gameObject.SetActive(value: false);
			}
		}
	}
}
