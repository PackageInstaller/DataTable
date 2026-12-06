using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class RepelCover : MonoBehaviour
{
	public float forceSize = 6f;

	public float repelFre = 2f;

	public float curRepelTime = 1f;

	public float firstRepelFre;

	private float FIMDDNLGKLM;

	private int DGEPFGNCLKN;

	public bool canRepel;

	public bool canAddBullet;

	public int damageNum;

	public float addForceRate = 1f;

	private ParticleSystem[] FPEHKEJKHBB;

	private void Start()
	{
	}

	private void Awake()
	{
		firstRepelFre = repelFre;
		FIMDDNLGKLM = forceSize;
		DGEPFGNCLKN = damageNum;
	}

	public void IDJLJONHJGK(GameObject LMCLLHKLKJH, ref int GBLJEPILGAB, List<FIOBGBFIHDB> KKCANNJLEKJ)
	{
		MonsterBase component = LMCLLHKLKJH.GetComponent<MonsterBase>();
		if (component.elements == null || KKCANNJLEKJ == null)
		{
			return;
		}
		foreach (FCPEIKLHALJ element in component.elements)
		{
			if (element.ABJMFPKFPCC.JKJFFNKCNIF != DICKINIIKKP.Palsy)
			{
				continue;
			}
			foreach (FIOBGBFIHDB item in KKCANNJLEKJ)
			{
				if (item.JKJFFNKCNIF != DICKINIIKKP.Palsy)
				{
					continue;
				}
				foreach (string item2 in item.PCKKJKAIPJN)
				{
					if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().JACPHJHNNAB)
					{
						GBLJEPILGAB += 5;
						break;
					}
				}
			}
		}
	}

	private void NKGCBENPKHB()
	{
		for (int i = 0; i < FPEHKEJKHBB.Length; i++)
		{
			if (!FPEHKEJKHBB[i].isPlaying)
			{
				FPEHKEJKHBB[i].Play();
			}
		}
	}

	public void JMBIGKKPNHE(GameObject LMCLLHKLKJH, ref int GBLJEPILGAB, List<FIOBGBFIHDB> BNCPNBFJPAG)
	{
		MonsterBase component = LMCLLHKLKJH.GetComponent<MonsterBase>();
		if (BNCPNBFJPAG == null)
		{
			return;
		}
		foreach (FIOBGBFIHDB item in BNCPNBFJPAG)
		{
			if (item.JKJFFNKCNIF == DICKINIIKKP.Poison)
			{
				if ((float)Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
				{
					component.INAFBJKNNGD(new FDFAAEKJIHN(item));
				}
			}
			else if (item.JKJFFNKCNIF == DICKINIIKKP.Palsy)
			{
				if ((float)Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
				{
					component.INAFBJKNNGD(new CENGGHKGDJM(item), ref GBLJEPILGAB);
				}
			}
			else if (item.JKJFFNKCNIF == DICKINIIKKP.Boom && (float)Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
			{
				component.INAFBJKNNGD(new HFEPACNDFPD(item));
			}
		}
	}

	private void PDFNEBIAHKE()
	{
		for (int i = 0; i < FPEHKEJKHBB.Length; i++)
		{
			if (FPEHKEJKHBB[i].isPlaying)
			{
				FPEHKEJKHBB[i].Pause();
			}
		}
	}

	public void EAOJDOCMKCF()
	{
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB == null || SingleTon<PlayerComponents>.IMEHFOJFKKB.skills == null)
		{
			return;
		}
		List<JECAKIAOABP> skills = SingleTon<PlayerComponents>.IMEHFOJFKKB.skills;
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().AIHBEDLJNMP)
			{
				addForceRate = IKALDPNAOPP.JKOBBFGPKEI;
			}
		}
	}

	private void Update()
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			return;
		}
		curRepelTime += Time.deltaTime;
		if (!(curRepelTime >= 1f / repelFre))
		{
			return;
		}
		curRepelTime = 0f;
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, SingleTon<PlayerComponents>.IMEHFOJFKKB.collectRadius / 2f);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				MonsterBase component = collider2D.GetComponent<MonsterBase>();
				EAOJDOCMKCF();
				component.rigidbody.AddForce((component.transform.position - SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position).normalized * forceSize * addForceRate * (1f / component.rigidbody.mass), ForceMode.Impulse);
				int GBLJEPILGAB = damageNum;
				IDJLJONHJGK(collider2D.gameObject, ref GBLJEPILGAB, SingleTon<PlayerComponents>.IMEHFOJFKKB.KJIPPBOKELN());
				OLPKEBNOAAI(collider2D.gameObject, ref GBLJEPILGAB, SingleTon<PlayerComponents>.IMEHFOJFKKB.skills);
				component.NHMNKCHKFHM(GBLJEPILGAB);
				if (canAddBullet)
				{
					JMBIGKKPNHE(collider2D.gameObject, ref GBLJEPILGAB, SingleTon<PlayerComponents>.IMEHFOJFKKB.KJIPPBOKELN());
				}
			}
		}
	}

	private void OnDisable()
	{
		PDFNEBIAHKE();
	}

	private void OnEnable()
	{
		repelFre = firstRepelFre;
		forceSize = FIMDDNLGKLM;
		damageNum = DGEPFGNCLKN;
		canAddBullet = false;
		addForceRate = 1f;
		FPEHKEJKHBB = GetComponentsInChildren<ParticleSystem>();
		Singleton<IAEHKHOJJGL>.Instance.LCAEGEEMKII(gameObject);
		NKGCBENPKHB();
	}

	public void OLPKEBNOAAI(GameObject LMCLLHKLKJH, ref int GBLJEPILGAB, List<JECAKIAOABP> DPEPHAICLOO)
	{
		LMCLLHKLKJH.GetComponent<MonsterBase>();
		if (DPEPHAICLOO == null)
		{
			return;
		}
		foreach (JECAKIAOABP item in DPEPHAICLOO)
		{
			if (item.JKJFFNKCNIF == 5 && item.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().OPDADBABAMP)
			{
				int num = GBLJEPILGAB;
				GBLJEPILGAB += (int)((float)GBLJEPILGAB * 0.05f * (float)SingleTon<PlayerComponents>.IMEHFOJFKKB.BJGCMDALLIH());
				if (GBLJEPILGAB == num)
				{
					GBLJEPILGAB++;
				}
				break;
			}
		}
	}
}
