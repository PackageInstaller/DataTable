using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class VisionHeightTestMover : MonoBehaviour
{
	public float moveSpeed = 4f;

	public float gravity = -20f;

	public float groundedStickForce = -2f;

	private CharacterController LBMHMAJPAPD;

	private float CKOGABEGJOD;

	private void Awake()
	{
		LBMHMAJPAPD = GetComponent<CharacterController>();
	}

	private void Update()
	{
		Vector2 vector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
		vector = Vector2.ClampMagnitude(vector, 1f);
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.y);
		if (LBMHMAJPAPD.isGrounded)
		{
			CKOGABEGJOD = groundedStickForce;
		}
		else
		{
			CKOGABEGJOD += gravity * Time.deltaTime;
		}
		Vector3 vector3 = vector2 * moveSpeed;
		vector3.y = CKOGABEGJOD;
		LBMHMAJPAPD.Move(vector3 * Time.deltaTime);
	}
}
