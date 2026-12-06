using UnityEngine;

public class DarkSingleTestInputMgr : MonoBehaviour
{
	[SerializeField]
	private JoystickBase joystick;

	public GameObject Host;

	private Camera AABEEMMEOOG;

	public static float m_Speed = 4f;

	private string GFFDHHCPLLG = "";

	private void Update()
	{
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			m_Speed = 8f;
		}
		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			m_Speed = 4f;
		}
		if (axis != 0f || axis2 != 0f)
		{
			GHLJMLFGFCN(axis, axis2);
		}
	}

	private void Start()
	{
	}

	private void Awake()
	{
		if (joystick != null)
		{
			joystick.OnValueChanged.AddListener(BJBMHPDPNIE);
			joystick.OnPointerUp.AddListener(AABKBDMJANA);
			joystick.OnPointerDown.AddListener(BODJKGJNCML);
		}
	}

	private void BODJKGJNCML(Vector2 NECKPKCEBJM)
	{
	}

	private void AABKBDMJANA(Vector2 NECKPKCEBJM)
	{
	}

	private void GHLJMLFGFCN(float PMLLAOBEDGB, float NECKPKCEBJM)
	{
		Vector2 nECKPKCEBJM = new Vector2(PMLLAOBEDGB, NECKPKCEBJM);
		BJBMHPDPNIE(nECKPKCEBJM);
	}

	public void OnDestroy()
	{
	}

	private void BJBMHPDPNIE(Vector2 NECKPKCEBJM)
	{
		if (NECKPKCEBJM.sqrMagnitude != 0f)
		{
			if (AABEEMMEOOG == null)
			{
				AABEEMMEOOG = Camera.main;
			}
			float y = AABEEMMEOOG.transform.rotation.eulerAngles.y;
			Vector3 vector = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
			vector = Quaternion.Euler(0f, y, 0f) * vector;
			Host.transform.rotation = Quaternion.LookRotation(vector);
			Host.transform.Translate(Vector3.forward * m_Speed * Time.deltaTime);
		}
	}
}
