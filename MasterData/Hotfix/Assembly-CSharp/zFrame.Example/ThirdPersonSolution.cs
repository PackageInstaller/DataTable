using System.Runtime.CompilerServices;
using UnityEngine;
using zFrame.UI;

namespace zFrame.Example;

public class ThirdPersonSolution : MonoBehaviour
{
	[SerializeField]
	private Joystick joystick;

	public float speed = 5f;

	private CharacterController OINGEAGOEFI;

	private void Start()
	{
		OINGEAGOEFI = GetComponent<CharacterController>();
		joystick.OnValueChanged.AddListener((Vector2 NECKPKCEBJM) =>
		{
			if (NECKPKCEBJM.magnitude != 0f)
			{
				Vector3 vector = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
				OINGEAGOEFI.Move(vector * speed * Time.deltaTime);
				transform.rotation = Quaternion.LookRotation(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
			}
		});
	}

	[CompilerGenerated]
	private void PLJLJDHIALO(Vector2 NECKPKCEBJM)
	{
		if (NECKPKCEBJM.magnitude != 0f)
		{
			Vector3 vector = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
			OINGEAGOEFI.Move(vector * speed * Time.deltaTime);
			transform.rotation = Quaternion.LookRotation(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
		}
	}
}
