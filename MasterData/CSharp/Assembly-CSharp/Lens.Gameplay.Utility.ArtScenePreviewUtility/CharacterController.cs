using System;
using System.Collections;
using UnityEngine;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

public class CharacterController : MonoBehaviour
{
	public float speed = 0.1f;

	public float flashPower = 1.5f;

	public float flashValue;

	public float jumpHeight = 2f;

	public float jumpDistanceMultiplier = 1f;

	public float jumpDuration = 0.5f;

	private Vector3 velocity;

	private new Transform transform;

	private bool running;

	private Transform camera;

	private Animator animator;

	private Quaternion originRotation;

	private Quaternion targetRotation;

	private float turnTime;

	private bool isJumping;

	private float jumpStartTime;

	private Vector3 jumpStartPos;

	private Vector3 jumpInitialVelocity;

	protected void Awake()
	{
		transform = gameObject.transform;
		camera = Camera.main.transform;
		animator = GetComponent<Animator>();
	}

	protected void Start()
	{
		running = false;
		originRotation = transform.rotation;
	}

	protected void Update()
	{
		float deltaTime = Time.deltaTime;
		ApplyGravity();
		ControlMove(deltaTime);
		ApplyMove();
		JumpState();
	}

	private void JumpState()
	{
		if (isJumping)
		{
			float num = Time.time - jumpStartTime;
			float num2 = num / jumpDuration;
			if (num2 < 1f)
			{
				float num3 = jumpHeight * Mathf.Sin(num2 * MathF.PI);
				Vector3 position = jumpStartPos;
				position.y = jumpStartPos.y + num3;
				position.x = jumpStartPos.x + jumpInitialVelocity.x * num * 60f * jumpDistanceMultiplier;
				position.z = jumpStartPos.z + jumpInitialVelocity.z * num * 60f * jumpDistanceMultiplier;
				transform.position = position;
			}
			else
			{
				isJumping = false;
			}
		}
	}

	private void ControlMove(float dt)
	{
		Vector3 zero = Vector3.zero;
		if (Input.GetKey(KeyCode.W))
		{
			zero.z = 1f;
		}
		else if (Input.GetKey(KeyCode.S))
		{
			zero.z = -1f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			zero.x = -1f;
		}
		else if (Input.GetKey(KeyCode.D))
		{
			zero.x = 1f;
		}
		Quaternion quaternion = Quaternion.Euler(0f, camera.eulerAngles.y, 0f);
		if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
		{
			animator?.SetBool("Jump", value: true);
			isJumping = true;
			jumpStartTime = Time.time;
			jumpStartPos = transform.position;
			if (zero != Vector3.zero)
			{
				jumpInitialVelocity = (quaternion * zero).normalized * speed * jumpDistanceMultiplier;
			}
			else
			{
				jumpInitialVelocity = transform.forward * speed * jumpDistanceMultiplier;
			}
			StartCoroutine(ResetJumpParameter());
		}
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			flashValue = flashPower;
			animator?.SetBool("Running", value: true);
			running = false;
			Vector3 forward = ((zero == Vector3.zero) ? transform.forward : (quaternion * zero));
			transform.rotation = Quaternion.LookRotation(forward);
		}
		if (flashValue > 0f)
		{
			Move(transform.forward * (flashValue * dt * 60f));
			flashValue -= 0.2f * dt * 60f;
			if (flashValue <= 0f)
			{
				flashValue = 0f;
				animator?.SetBool("Running", value: false);
			}
		}
		else if (zero != Vector3.zero)
		{
			Move(quaternion * zero * (speed * dt * 60f));
			if (targetRotation != Quaternion.LookRotation(zero))
			{
				turnTime = 1f;
				targetRotation = Quaternion.LookRotation(zero);
			}
			if (!running)
			{
				animator?.SetBool("Running", value: true);
				running = true;
			}
		}
		else if (running)
		{
			animator?.SetBool("Running", value: false);
			running = false;
		}
		if (turnTime > 0f)
		{
			turnTime -= 0.3f;
			if (turnTime < 0f)
			{
				turnTime = 0f;
				originRotation = targetRotation;
			}
			transform.rotation = Quaternion.Lerp(originRotation, targetRotation, 1f - turnTime) * quaternion;
		}
		else if (running)
		{
			transform.rotation = Quaternion.LookRotation(quaternion * zero);
		}
	}

	private IEnumerator ResetJumpParameter()
	{
		yield return new WaitForSeconds(0.467f);
		animator?.SetBool("Jump", value: false);
	}

	private void ApplyGravity()
	{
		if (!isJumping && Physics.Raycast(transform.position + Vector3.up, Vector3.down, out var hitInfo))
		{
			transform.position = hitInfo.point;
		}
	}

	private void ApplyMove()
	{
		if (velocity != Vector3.zero)
		{
			if (isJumping)
			{
				Vector3 vector = new Vector3(velocity.x, 0f, velocity.z);
				Vector3 position = transform.position;
				position.x += vector.x;
				position.z += vector.z;
				transform.position = position;
			}
			else
			{
				transform.position += velocity;
			}
			velocity = Vector3.zero;
		}
	}

	public void Move(Vector3 velocity)
	{
		this.velocity += velocity;
	}
}
