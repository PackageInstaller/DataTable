using System;
using System.Collections;
using UnityEngine;

namespace Lens.Gameplay.World;

public class Dice : MonoBehaviour
{
	[Header("非空白面数")]
	public int faceNum = 6;

	[Header("旋转扭矩系数")]
	public int tor = 8000;

	[Header("重力加速度系数")]
	public float gra = 1f;

	[Header("下落高度上限")]
	public int maxHeight = 10;

	[Header("下落高度下限")]
	public int minHeight = 6;

	private Rigidbody rigBody;

	private bool isRoll;

	private Action<int> endRoll;

	private static System.Random rd = new System.Random();

	private void Awake()
	{
		rigBody = transform.gameObject.GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (rigBody.velocity.magnitude < 0.01f && isRoll && transform.position.y < 2f)
		{
			ResetDice();
		}
	}

	private void FixedUpdate()
	{
		if (isRoll)
		{
			rigBody.AddForce(Physics.gravity * gra, ForceMode.Acceleration);
		}
	}

	public void ResetDice()
	{
		isRoll = false;
		rigBody.velocity = Vector3.zero;
		rigBody.angularVelocity = Vector3.zero;
		endRoll?.Invoke(GetDiceCount());
		StopCoroutine("SafeTime");
	}

	public int GetDiceCount()
	{
		int num = 0;
		if (Mathf.Abs(Vector3.Dot(transform.forward, Vector3.up) - 1f) < 0.5f)
		{
			num = 5;
		}
		if (Mathf.Abs(Vector3.Dot(-transform.forward, Vector3.up) - 1f) < 0.5f)
		{
			num = 2;
		}
		if (Mathf.Abs(Vector3.Dot(transform.up, Vector3.up) - 1f) < 0.5f)
		{
			num = 1;
		}
		if (Mathf.Abs(Vector3.Dot(-transform.up, Vector3.up) - 1f) < 0.5f)
		{
			num = 6;
		}
		if (Mathf.Abs(Vector3.Dot(transform.right, Vector3.up) - 1f) < 0.5f)
		{
			num = 4;
		}
		if (Mathf.Abs(Vector3.Dot(-transform.right, Vector3.up) - 1f) < 0.5f)
		{
			num = 3;
		}
		if (num > faceNum)
		{
			num = 0;
		}
		return num;
	}

	public void RollTheDice(Action<int> callback)
	{
		endRoll = callback;
		Vector3 position = transform.position;
		position.y = rd.Next(minHeight, maxHeight);
		transform.position = position;
		int num = rd.Next(0, 4);
		int num2 = rd.Next(0, 4);
		int num3 = rd.Next(0, 4);
		transform.rotation = Quaternion.Euler(new Vector3(90 * num, 90 * num2, 90 * num3));
		Vector3 torque = new Vector3(tor, tor, tor);
		rigBody.velocity = Vector3.zero;
		rigBody.AddTorque(torque, ForceMode.Impulse);
		isRoll = true;
		StartCoroutine("SafeTime");
	}

	private IEnumerator SafeTime()
	{
		yield return new WaitForSeconds(5f);
		ResetDice();
	}
}
