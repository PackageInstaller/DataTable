using System.Runtime.CompilerServices;
using UnityEngine;
using zFrame.UI;

namespace zFrame.Example;

public class TransformMoveSolution : MonoBehaviour
{
	[SerializeField]
	private Joystick joystick;

	public float speed = 5f;

	private void Start()
	{
		joystick.OnValueChanged.AddListener((Vector2 NECKPKCEBJM) =>
		{
			if (NECKPKCEBJM.magnitude != 0f)
			{
				transform.Translate(NECKPKCEBJM.x * speed * Time.deltaTime, 0f, NECKPKCEBJM.y * speed * Time.deltaTime, Space.World);
				transform.rotation = Quaternion.LookRotation(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
			}
		});
	}

	[CompilerGenerated]
	private void LCPCFIBIFOL(Vector2 NECKPKCEBJM)
	{
		if (NECKPKCEBJM.magnitude != 0f)
		{
			transform.Translate(NECKPKCEBJM.x * speed * Time.deltaTime, 0f, NECKPKCEBJM.y * speed * Time.deltaTime, Space.World);
			transform.rotation = Quaternion.LookRotation(new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y));
		}
	}
}
