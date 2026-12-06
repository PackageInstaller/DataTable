using UnityEngine;

public class GoldBox : MonoBehaviour
{
	public float jumpSpeed = 5f;

	public float fallSpeed = 5f;

	public float jumpDistance = 1f;

	public float fallDistance = 1f;

	public float currentDistance;

	public bool isJumpCompleted;

	public bool isFallCompeleted = true;

	private bool IOJJIMLNBII;

	private Vector3 OFMMBJAKPIN;

	public BoxCollider2D collider2D;

	public Animator animator;

	public void LLIGCPEMMHA()
	{
		animator.SetBool("IsOpen", value: false);
		Object.Destroy(gameObject);
	}

	private void OnTriggerEnter2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.CompareTag("Player") && !IOJJIMLNBII)
		{
			IOJJIMLNBII = true;
			animator.SetBool("IsOpen", value: true);
		}
	}

	private void Update()
	{
		if (!isJumpCompleted)
		{
			OFMMBJAKPIN = Vector3.up * Time.deltaTime * jumpSpeed;
			transform.Translate(OFMMBJAKPIN);
			currentDistance += OFMMBJAKPIN.magnitude;
			if (currentDistance >= jumpDistance)
			{
				currentDistance = 0f;
				isJumpCompleted = true;
			}
			isFallCompeleted = false;
		}
		else if (!isFallCompeleted)
		{
			OFMMBJAKPIN = Vector3.down * Time.deltaTime * fallSpeed;
			transform.Translate(OFMMBJAKPIN);
			currentDistance += OFMMBJAKPIN.magnitude;
			if (currentDistance >= fallDistance)
			{
				isFallCompeleted = true;
				collider2D.enabled = true;
			}
		}
	}

	private void OnEnable()
	{
		animator = GetComponent<Animator>();
		collider2D = GetComponent<BoxCollider2D>();
		collider2D.enabled = false;
	}
}
