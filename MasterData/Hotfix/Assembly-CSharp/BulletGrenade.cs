using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class BulletGrenade : MonoBehaviour
{
	public int damage;

	[Header("爆炸范围")]
	public float boomSize = 2f;

	[Header("子弹重量")]
	public float weight = 0.1f;

	public float speed = 20f;

	private float LGHLEJKDNEB;

	public float arrawTime = 2f;

	public float currentTime;

	[HideInInspector]
	public float repelSize = 1f;

	public List<FIOBGBFIHDB> elements;

	public Animator animator;

	private Rigidbody2D KDFMMJIAKLI;

	public GameObject bulletEffect;

	private void Awake()
	{
		bulletEffect = null;
	}

	private void OnTriggerEnter2D(Collider2D FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
		{
			animator.SetTrigger("IsBoom");
			speed = 0f;
		}
	}

	private void Update()
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			KDFMMJIAKLI.velocity = Vector2.zero;
			return;
		}
		KDFMMJIAKLI.velocity = transform.right * speed;
		currentTime += Time.deltaTime;
		if (currentTime > arrawTime)
		{
			currentTime = 0f;
			if (speed == 0f)
			{
				JHHAGHEEEFP();
			}
			else
			{
				PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
			}
		}
	}

	public void JHHAGHEEEFP()
	{
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, transform.localScale.x / 2f);
		foreach (Collider2D collider2D in array)
		{
			int GBLJEPILGAB = damage;
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				JMBIGKKPNHE(collider2D.gameObject, ref GBLJEPILGAB);
				collider2D.GetComponent<MonsterBase>().NHMNKCHKFHM(GBLJEPILGAB);
				collider2D.GetComponent<MonsterBase>().INBMGEPPKNL(KDFMMJIAKLI.velocity * repelSize, weight);
			}
		}
		PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
	}

	private void Start()
	{
		KDFMMJIAKLI = GetComponent<Rigidbody2D>();
		animator = GetComponent<Animator>();
		KDFMMJIAKLI.velocity = transform.right * speed;
		LGHLEJKDNEB = speed;
	}

	private void OnDisable()
	{
		speed = LGHLEJKDNEB;
		currentTime = 0f;
	}

	public void JMBIGKKPNHE(GameObject LMCLLHKLKJH, ref int GBLJEPILGAB)
	{
		MonsterBase component = LMCLLHKLKJH.GetComponent<MonsterBase>();
		if (elements == null)
		{
			return;
		}
		foreach (FIOBGBFIHDB element in elements)
		{
			if (element.JKJFFNKCNIF == DICKINIIKKP.Poison)
			{
				if ((float)Random.Range(0, 100) < element.DJBFJOBJEHN * 100f)
				{
					component.INAFBJKNNGD(new FDFAAEKJIHN(element));
				}
			}
			else if (element.JKJFFNKCNIF == DICKINIIKKP.Palsy)
			{
				if ((float)Random.Range(0, 100) < element.DJBFJOBJEHN * 100f)
				{
					component.INAFBJKNNGD(new CENGGHKGDJM(element), ref GBLJEPILGAB);
				}
			}
			else if (element.JKJFFNKCNIF == DICKINIIKKP.Boom)
			{
				if ((float)Random.Range(0, 100) < element.DJBFJOBJEHN * 100f)
				{
					component.INAFBJKNNGD(new HFEPACNDFPD(element));
				}
			}
			else
			{
				if (element.JKJFFNKCNIF != DICKINIIKKP.Weak)
				{
					continue;
				}
				int count = element.PCKKJKAIPJN.Count;
				for (int i = 0; i < count; i++)
				{
					if (element.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().AMFOLGGNHFE)
					{
						GBLJEPILGAB = (int)((float)GBLJEPILGAB * 1.5f);
						break;
					}
				}
			}
		}
	}
}
