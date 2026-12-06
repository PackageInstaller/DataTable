using UnityEngine;

public class MBDLOGBPDAB : HDIAMKPOILB, ODOMBFEBKBN
{
	public int OHBBLPOKCJE = 1;

	public int PBAOCFHCOIO;

	public int AMPBALIGPOG = 50;

	public int NCKPBIDIFLI;

	public bool PHCFDHCNGLM;

	public float PLDHFMMOJGN = 60f;

	public float GJKIFJHPHPP;

	public float EDHKANKADJJ = 200f;

	public bool KCOPGEAAHCM;

	public bool CGPHKKBHOBK;

	public GameObject LLJMDMEOLKJ;

	public GameObject NICBMFCNEGL;

	public GameObject KCIPKJBJMOO;

	public ParticleSystem EEDFPPEJBKP;

	public void GBJMFBJDEPO(int INBEPFFJIJG = 1)
	{
		OHBBLPOKCJE += INBEPFFJIJG;
		PIEKDOCANBI(INBEPFFJIJG);
		EEDFPPEJBKP.Play();
	}

	public void CHGAPBFBPKN()
	{
		LLJMDMEOLKJ.SetActive(value: false);
	}

	public MBDLOGBPDAB(GameObject LLJMDMEOLKJ)
	{
		PBAOCFHCOIO = OHBBLPOKCJE;
		NCKPBIDIFLI = 0;
		GJKIFJHPHPP = 0f;
		this.LLJMDMEOLKJ = LLJMDMEOLKJ;
		NICBMFCNEGL = LLJMDMEOLKJ.transform.Find("DefendShieldEffect").gameObject;
		KCIPKJBJMOO = LLJMDMEOLKJ.transform.Find("DefendShieldEffect/flash").gameObject;
		EEDFPPEJBKP = KCIPKJBJMOO.GetComponent<ParticleSystem>();
		ACHBMGAKEIC.PPNNPIADDHN += PMJGEBFHHIF;
		ACHBMGAKEIC.ODHJCNPAEPK += CHGAPBFBPKN;
	}

	~MBDLOGBPDAB()
	{
		ACHBMGAKEIC.PPNNPIADDHN -= PMJGEBFHHIF;
		ACHBMGAKEIC.ODHJCNPAEPK -= CHGAPBFBPKN;
	}

	public void PMJGEBFHHIF()
	{
		if (EEDFPPEJBKP != null)
		{
			EEDFPPEJBKP.Play();
		}
	}

	public void PIEKDOCANBI(int INBEPFFJIJG = 1)
	{
		PBAOCFHCOIO += INBEPFFJIJG;
		PBAOCFHCOIO = Mathf.Clamp(PBAOCFHCOIO, 0, OHBBLPOKCJE);
		if (PBAOCFHCOIO > 0)
		{
			return;
		}
		Collider2D[] array = Physics2D.OverlapCircleAll(SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position, SingleTon<PlayerComponents>.IMEHFOJFKKB.bodyAroundRadius);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				MonsterBase component = collider2D.GetComponent<MonsterBase>();
				component.rigidbody.AddForce(-component.rigidbody.velocity.normalized * EDHKANKADJJ * (1f / component.rigidbody.mass), ForceMode.Impulse);
			}
		}
		NCKPBIDIFLI = 0;
		ACHBMGAKEIC.OJJALMGPPOO();
		LLJMDMEOLKJ.SetActive(value: false);
		SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate = 1f;
		CGPHKKBHOBK = true;
	}

	public void Update(PlayerComponents FOKCCMBPPMC)
	{
		if (!KCOPGEAAHCM)
		{
			return;
		}
		if (NCKPBIDIFLI >= AMPBALIGPOG && PHCFDHCNGLM)
		{
			NCKPBIDIFLI = 0;
			SingleTon<PlayerComponents>.IMEHFOJFKKB.IEPOHNAOPPK();
		}
		if (!CGPHKKBHOBK)
		{
			return;
		}
		GJKIFJHPHPP += Time.deltaTime;
		if (GJKIFJHPHPP >= PLDHFMMOJGN)
		{
			GJKIFJHPHPP = 0f;
			PBAOCFHCOIO = OHBBLPOKCJE;
			CGPHKKBHOBK = false;
			LLJMDMEOLKJ.SetActive(value: true);
			if (SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageAdd)
			{
				SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate = 1.2f;
			}
			if (OHBBLPOKCJE >= 2)
			{
				EEDFPPEJBKP.Play();
			}
		}
	}

	public void HPKAAMFOCCB(PlayerComponents FOKCCMBPPMC)
	{
	}
}
