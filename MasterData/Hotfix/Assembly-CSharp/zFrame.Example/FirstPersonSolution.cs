using System.Runtime.CompilerServices;
using UnityEngine;
using zFrame.UI;

namespace zFrame.Example;

public class FirstPersonSolution : MonoBehaviour
{
	[SerializeField]
	private Joystick joystick;

	[SerializeField]
	private Joystick joystick2;

	public float speed = 5f;

	private CharacterController OINGEAGOEFI;

	[SerializeField]
	private Camera m_Camera;

	public float rotateRange = 120f;

	public float viewRange = 60f;

	private float INLDBEDBMOC;

	private float MIPKKNJAMMH;

	private void Start()
	{
		OINGEAGOEFI = GetComponent<CharacterController>();
		joystick.OnValueChanged.AddListener((Vector2 NECKPKCEBJM) =>
		{
			if (NECKPKCEBJM.magnitude != 0f)
			{
				Vector3 vector = transform.TransformDirection(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
				OINGEAGOEFI.SimpleMove(vector * speed);
			}
		});
		joystick2.OnPointerUp.AddListener((Vector2 NECKPKCEBJM) =>
		{
			INLDBEDBMOC = transform.localEulerAngles.y;
			MIPKKNJAMMH = m_Camera.transform.localEulerAngles.y;
		});
		joystick2.OnValueChanged.AddListener((Vector2 NECKPKCEBJM) =>
		{
			if (NECKPKCEBJM.magnitude != 0f)
			{
				float y = INLDBEDBMOC + NECKPKCEBJM.x * rotateRange;
				float num = Mathf.Clamp(MIPKKNJAMMH + NECKPKCEBJM.y * viewRange, -45f, 60f);
				m_Camera.transform.localEulerAngles = new Vector3(0f - num, 0f, 0f);
				transform.localEulerAngles = new Vector3(0f, y, 0f);
			}
		});
	}

	[CompilerGenerated]
	private void ACGCEMHJJOM(Vector2 NECKPKCEBJM)
	{
		if (NECKPKCEBJM.magnitude != 0f)
		{
			float y = INLDBEDBMOC + NECKPKCEBJM.x * rotateRange;
			float num = Mathf.Clamp(MIPKKNJAMMH + NECKPKCEBJM.y * viewRange, -45f, 60f);
			m_Camera.transform.localEulerAngles = new Vector3(0f - num, 0f, 0f);
			transform.localEulerAngles = new Vector3(0f, y, 0f);
		}
	}

	[CompilerGenerated]
	private void NBCCCGJCEDD(Vector2 NECKPKCEBJM)
	{
		if (NECKPKCEBJM.magnitude != 0f)
		{
			Vector3 vector = transform.TransformDirection(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
			OINGEAGOEFI.SimpleMove(vector * speed);
		}
	}

	[CompilerGenerated]
	private void JHPJEHNKPKP(Vector2 NECKPKCEBJM)
	{
		INLDBEDBMOC = transform.localEulerAngles.y;
		MIPKKNJAMMH = m_Camera.transform.localEulerAngles.y;
	}
}
