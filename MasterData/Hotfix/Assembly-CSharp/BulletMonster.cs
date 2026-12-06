using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class BulletMonster : MonoBehaviour
{
	public int damage = 1;

	[Header("子弹重量")]
	public float weight = 0.1f;

	public float speed;

	private float LGHLEJKDNEB;

	public float arrawDistance;

	public float currentDistance;

	private Rigidbody2D KDFMMJIAKLI;

	public List<FIOBGBFIHDB> elements;

	public GameObject bulletEffect;

	private void Awake()
	{
		bulletEffect = null;
	}

	private void Start()
	{
		KDFMMJIAKLI = GetComponent<Rigidbody2D>();
		KDFMMJIAKLI.velocity = transform.right * speed;
		LGHLEJKDNEB = speed;
	}

	private void OnDisable()
	{
		speed = LGHLEJKDNEB;
		currentDistance = 0f;
	}

	private void Update()
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			KDFMMJIAKLI.velocity = Vector2.zero;
			return;
		}
		KDFMMJIAKLI.velocity = transform.right * speed;
		currentDistance += KDFMMJIAKLI.velocity.magnitude * Time.deltaTime;
		if (currentDistance > arrawDistance)
		{
			currentDistance = 0f;
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
	}

	private void OnTriggerEnter2D(Collider2D FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.gameObject.CompareTag("Player") && SingleTon<PlayerComponents>.IMEHFOJFKKB.canHurt)
		{
			SingleTon<PlayerComponents>.IMEHFOJFKKB.JNMLKGGBAMP(1, transform);
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
	}
}
