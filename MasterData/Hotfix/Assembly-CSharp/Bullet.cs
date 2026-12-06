using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class Bullet : MonoBehaviour
{
	public int damage;

	[Header("子弹重量")]
	public float weight = 0.1f;

	public float speed;

	private float LGHLEJKDNEB;

	public float arrawTime = 2f;

	public float currentTime;

	[HideInInspector]
	public float repelSize = 1f;

	public List<FIOBGBFIHDB> elements;

	private Rigidbody2D KDFMMJIAKLI;

	public GameObject bulletEffect;

	private bool JIODIBCJCHD;

	private void Start()
	{
		KDFMMJIAKLI = GetComponent<Rigidbody2D>();
		KDFMMJIAKLI.velocity = transform.right * speed;
		LGHLEJKDNEB = speed;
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
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
	}

	private void OnDisable()
	{
		speed = LGHLEJKDNEB;
		currentTime = 0f;
	}

	private void Awake()
	{
		bulletEffect = null;
	}

	private void OnTriggerEnter2D(Collider2D FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.CompareTag(IKALDPNAOPP.AHKOPNPDABI) && !JIODIBCJCHD)
		{
			MonsterBase component = FAGMGGJEEDO.GetComponent<MonsterBase>();
			if (!(component == null) && !component.deadTag)
			{
				int GBLJEPILGAB = damage;
				JMBIGKKPNHE(FAGMGGJEEDO.gameObject, ref GBLJEPILGAB);
				component.NHMNKCHKFHM(GBLJEPILGAB);
				component.INBMGEPPKNL(KDFMMJIAKLI.velocity * repelSize, weight);
				speed = 0f;
				PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
				JIODIBCJCHD = true;
			}
		}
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
					}
					else if (element.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().GIMJAABNMOC)
					{
						GBLJEPILGAB = (int)((float)GBLJEPILGAB * 1.5f);
					}
				}
			}
		}
	}

	public void JHHAGHEEEFP()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void OnEnable()
	{
		JIODIBCJCHD = false;
	}
}
