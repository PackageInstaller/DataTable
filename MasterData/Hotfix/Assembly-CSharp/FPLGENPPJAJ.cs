using System;
using System.Collections.Generic;
using CommonFrameWork;
using Spine;
using UnityEngine;

public class FPLGENPPJAJ : PLIAMHCALPA, ODOMBFEBKBN
{
	public float HJAFFFOCHBJ;

	public float HBGKNBBBFOG;

	public float HIKEFEFCJAK = 10f;

	public float CAPPBKDANJN = 20f;

	public float FMDKECGDKIN = 10f;

	public float FBEBBFNHCGB = 5f;

	public float NDKCMFPBCPF = 1f;

	public float FBGGANHPOHP = 1f;

	public int FDDGAPMEOLE = 10;

	public int ADIGPBOOPGC = 10;

	public int MNJFEGCIAFF = 4;

	public int FDCJPKBFBHC = 6;

	public List<FIOBGBFIHDB> BNCPNBFJPAG;

	public int CALCPMPABFB = 6;

	public Vector3 GPAMMKPMLML;

	public Vector2 DEEKIFLEHFG;

	private Quaternion HHOAFMOFEOB;

	private Quaternion GCEFHCAJNNC;

	private Action KMKCAINCBFP;

	public float FDGBBMEJOLM;

	public float DOGHOPKIPDA;

	public float EDHKANKADJJ;

	public bool DMDIPOALEBO = true;

	public bool NGANCPHINEC = true;

	public bool NHNDJAPEFAF;

	public Vector3 FFLCPCEIPIG;

	public bool NDNBLJMOILK;

	private bool AHIBDGDOJFL;

	public void Update(PlayerComponents FOKCCMBPPMC)
	{
		if (!Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			DAICJNFOHJJ(FOKCCMBPPMC);
			bool PODDEKCBBIP = true;
			NFJGCICFFJB(FOKCCMBPPMC, ref PODDEKCBBIP);
			PIMCJKKCKEO(FOKCCMBPPMC);
			JEBLFLOENPL(FOKCCMBPPMC);
		}
	}

	public void GDIJMOKCDPD(Vector3 HIBJHKBGELE, Quaternion EIJOALBJBCK)
	{
		PlayerComponents playerComponents = SingleTon<PlayerComponents>.IMEHFOJFKKB;
		if (playerComponents.miniWeapon.HENDANPPHGB == "BulletGrenade")
		{
			GMMGCJNJEAI cJOLBDBFKHN = (GMMGCJNJEAI)Enum.Parse(typeof(GMMGCJNJEAI), playerComponents.miniWeapon.HENDANPPHGB);
			BulletGrenade component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(cJOLBDBFKHN, HIBJHKBGELE, EIJOALBJBCK).gameObject.GetComponent<BulletGrenade>();
			component.repelSize = EDHKANKADJJ;
			component.speed = CAPPBKDANJN;
			component.elements = BNCPNBFJPAG;
			component.damage = (int)((float)FDDGAPMEOLE * SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate * IKALDPNAOPP.GCJDNAOBMDE);
			component.arrawTime = HIKEFEFCJAK;
			component.gameObject.transform.localScale = new Vector3(HBGKNBBBFOG, HBGKNBBBFOG, HBGKNBBBFOG);
		}
		else
		{
			GMMGCJNJEAI cJOLBDBFKHN2 = (GMMGCJNJEAI)Enum.Parse(typeof(GMMGCJNJEAI), playerComponents.miniWeapon.HENDANPPHGB);
			Bullet component2 = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(cJOLBDBFKHN2, HIBJHKBGELE, EIJOALBJBCK).gameObject.GetComponent<Bullet>();
			component2.repelSize = EDHKANKADJJ;
			component2.speed = CAPPBKDANJN;
			component2.elements = BNCPNBFJPAG;
			component2.damage = (int)((float)FDDGAPMEOLE * SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate * IKALDPNAOPP.GCJDNAOBMDE);
			component2.arrawTime = HIKEFEFCJAK;
			component2.gameObject.transform.localScale = new Vector3(HBGKNBBBFOG, HBGKNBBBFOG, HBGKNBBBFOG);
		}
	}

	private void PIMCJKKCKEO(PlayerComponents FOKCCMBPPMC)
	{
		GPAMMKPMLML = FOKCCMBPPMC.playerInput;
		GPAMMKPMLML.z = 0f;
		if (FOKCCMBPPMC.playerInput.x > 0f)
		{
			DEEKIFLEHFG = FOKCCMBPPMC.transform.right;
		}
		else if (FOKCCMBPPMC.playerInput.x < 0f)
		{
			DEEKIFLEHFG = -FOKCCMBPPMC.transform.right;
		}
		float num = 0f;
		if (FOKCCMBPPMC.transform.localScale.x >= 0f)
		{
			num = Vector2.Angle(Vector2.right, DEEKIFLEHFG);
			if (num > 90f)
			{
				FOKCCMBPPMC.PosGun.localScale = new Vector3(-1f, 1f, 1f);
				num = 90f - (num - 90f);
				num = 0f - num;
			}
			else
			{
				FOKCCMBPPMC.PosGun.localScale = new Vector3(1f, 1f, 1f);
			}
			if (GPAMMKPMLML.y < FOKCCMBPPMC.transform.position.y)
			{
				num = 0f - num;
			}
		}
		else
		{
			num = 0f - Vector2.Angle(-Vector2.right, DEEKIFLEHFG);
			if (num < -90f)
			{
				FOKCCMBPPMC.PosGun.localScale = new Vector3(-1f, 1f, 1f);
				num = 90f + (num + 90f);
			}
			else
			{
				FOKCCMBPPMC.PosGun.localScale = new Vector3(1f, 1f, 1f);
			}
			if (GPAMMKPMLML.y < FOKCCMBPPMC.transform.position.y)
			{
				num = 0f - num;
			}
		}
		FOKCCMBPPMC.PosGun.eulerAngles = new Vector3(0f, 0f, num);
	}

	public void KLGLDCMIGNL(JECAKIAOABP PAICNDDONKG)
	{
		NMBOGICKMOD(PAICNDDONKG);
		HHOAFMOFEOB = Quaternion.AngleAxis(ADIGPBOOPGC, Vector3.forward);
		GCEFHCAJNNC = Quaternion.AngleAxis(-ADIGPBOOPGC, Vector3.forward);
	}

	public void NMBOGICKMOD(JECAKIAOABP PAICNDDONKG)
	{
		CAPPBKDANJN *= 1f + PAICNDDONKG.CAPPBKDANJN;
		FMDKECGDKIN *= 1f + PAICNDDONKG.FMDKECGDKIN;
		FBEBBFNHCGB *= 1f + PAICNDDONKG.FBEBBFNHCGB;
		NDKCMFPBCPF *= 1f + PAICNDDONKG.NDKCMFPBCPF;
		HBGKNBBBFOG *= 1f + PAICNDDONKG.HBGKNBBBFOG;
		FDDGAPMEOLE += PAICNDDONKG.FDDGAPMEOLE;
		FDDGAPMEOLE = (int)((float)FDDGAPMEOLE * (1f + PAICNDDONKG.FBGGANHPOHP));
		ADIGPBOOPGC += PAICNDDONKG.ADIGPBOOPGC;
		MNJFEGCIAFF += PAICNDDONKG.MNJFEGCIAFF;
		FDCJPKBFBHC += PAICNDDONKG.FDCJPKBFBHC;
		SingleTon<PlayerComponents>.IMEHFOJFKKB.recoilSpeed = FMDKECGDKIN;
		for (int i = 0; i < BNCPNBFJPAG.Count; i++)
		{
			if (BNCPNBFJPAG.get_Item(i).JKJFFNKCNIF == (DICKINIIKKP)PAICNDDONKG.JKJFFNKCNIF)
			{
				BNCPNBFJPAG.get_Item(i).DJBFJOBJEHN = ((BNCPNBFJPAG.get_Item(i).DJBFJOBJEHN == 0f) ? PAICNDDONKG.DJBFJOBJEHN : (BNCPNBFJPAG.get_Item(i).DJBFJOBJEHN + PAICNDDONKG.DJBFJOBJEHN));
				BNCPNBFJPAG.get_Item(i).EDNHLIPEAFN = ((BNCPNBFJPAG.get_Item(i).EDNHLIPEAFN == 0f) ? PAICNDDONKG.EDNHLIPEAFN : (BNCPNBFJPAG.get_Item(i).EDNHLIPEAFN * (1f + PAICNDDONKG.EDNHLIPEAFN)));
				BNCPNBFJPAG.get_Item(i).OAGHCNJHBFJ += PAICNDDONKG.OAGHCNJHBFJ;
				BNCPNBFJPAG.get_Item(i).OAGHCNJHBFJ = BNCPNBFJPAG.get_Item(i).OAGHCNJHBFJ * (1f + BNCPNBFJPAG.get_Item(i).EDNHLIPEAFN);
				BNCPNBFJPAG.get_Item(i).OICPBBBMPPH += PAICNDDONKG.OICPBBBMPPH;
				BNCPNBFJPAG.get_Item(i).CAGJLCGHNGI += PAICNDDONKG.CAGJLCGHNGI;
				BNCPNBFJPAG.get_Item(i).PCKKJKAIPJN.Add(PAICNDDONKG.EDNDKJEHOFC);
			}
		}
		if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().MJMIDPMNOAB)
		{
			NHNDJAPEFAF = true;
			if ((float)SingleTon<PlayerComponents>.IMEHFOJFKKB.BJGCMDALLIH() < (float)SingleTon<PlayerComponents>.IMEHFOJFKKB.BGAMNFMEMGD() / 2f)
			{
				ACHBMGAKEIC.GFMLAFHFHCJ();
			}
		}
	}

	private void AGDFOMKMPJG()
	{
		if (NHNDJAPEFAF)
		{
			FDDGAPMEOLE /= 2;
			if (FDDGAPMEOLE <= 0)
			{
				FDDGAPMEOLE = 1;
			}
		}
	}

	public void NDHAKFEKDGH()
	{
		foreach (FIOBGBFIHDB item in BNCPNBFJPAG)
		{
			foreach (string item2 in item.PCKKJKAIPJN)
			{
				if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().NDHAKFEKDGH)
				{
					if ((float)UnityEngine.Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
					{
						SingleTon<PlayerComponents>.IMEHFOJFKKB.IEPOHNAOPPK();
					}
				}
				else if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().BFFAFGABHIA && NGANCPHINEC)
				{
					NGANCPHINEC = false;
					DOGHOPKIPDA = FBEBBFNHCGB;
					FBEBBFNHCGB *= 1.5f;
					SingleTon<PlayerComponents>.IMEHFOJFKKB.Invoke("DMEIPIILALG", 1f);
				}
				else if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().IFECEAIMMPG && DMDIPOALEBO)
				{
					DMDIPOALEBO = false;
					FDGBBMEJOLM = SingleTon<PlayerComponents>.IMEHFOJFKKB.targetSpeed;
					SingleTon<PlayerComponents>.IMEHFOJFKKB.targetSpeed *= 1.5f;
					SingleTon<PlayerComponents>.IMEHFOJFKKB.Invoke("BNJBMINPCBF", 1f);
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		ACHBMGAKEIC.KHMNLNALNLB -= CGNGPKBGCFO;
		ACHBMGAKEIC.EPCDAKDDLOD -= EPCDAKDDLOD;
		ACHBMGAKEIC.AGDFOMKMPJG -= AGDFOMKMPJG;
		ACHBMGAKEIC.NOBIDPEAEBF -= NDHAKFEKDGH;
	}

	private void DAICJNFOHJJ(PlayerComponents FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.playerInput.magnitude > 0f && FOKCCMBPPMC.state != CNKFDJKJPLF.Move)
		{
			FOKCCMBPPMC.state = CNKFDJKJPLF.Move;
			Singleton<IAEHKHOJJGL>.Instance.ANKAOONOMAO.PADJHECFOCO("move02", EIJJJNEBLLN: true);
		}
		else if (FOKCCMBPPMC.playerInput.magnitude == 0f && FOKCCMBPPMC.state != CNKFDJKJPLF.Wait)
		{
			FOKCCMBPPMC.state = CNKFDJKJPLF.Wait;
			Singleton<IAEHKHOJJGL>.Instance.ANKAOONOMAO.PADJHECFOCO("wait02", EIJJJNEBLLN: true);
		}
	}

	public FPLGENPPJAJ(float CAPPBKDANJN, float FMDKECGDKIN, float FBEBBFNHCGB, int FDDGAPMEOLE, int ADIGPBOOPGC, int MNJFEGCIAFF, float HBGKNBBBFOG, float HIKEFEFCJAK, float EDHKANKADJJ)
	{
		BNCPNBFJPAG = new List<FIOBGBFIHDB>();
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Fire));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Frost));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Lighting));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Poison));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Palsy));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Boom));
		BNCPNBFJPAG.Add(new FIOBGBFIHDB(DICKINIIKKP.Weak));
		this.CAPPBKDANJN = CAPPBKDANJN;
		this.FMDKECGDKIN = FMDKECGDKIN;
		this.FBEBBFNHCGB = FBEBBFNHCGB;
		this.FDDGAPMEOLE = FDDGAPMEOLE;
		this.ADIGPBOOPGC = ADIGPBOOPGC;
		this.MNJFEGCIAFF = MNJFEGCIAFF;
		this.HBGKNBBBFOG = HBGKNBBBFOG;
		this.HIKEFEFCJAK = HIKEFEFCJAK;
		this.EDHKANKADJJ = EDHKANKADJJ;
		ACHBMGAKEIC.NOBIDPEAEBF += NDHAKFEKDGH;
		SingleTon<PlayerComponents>.IMEHFOJFKKB.recoilSpeed = FMDKECGDKIN;
		ACHBMGAKEIC.KHMNLNALNLB += CGNGPKBGCFO;
		ACHBMGAKEIC.EPCDAKDDLOD += EPCDAKDDLOD;
		ACHBMGAKEIC.AGDFOMKMPJG += AGDFOMKMPJG;
	}

	public void JEBLFLOENPL(PlayerComponents FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.playerInput.x > 0f)
		{
			FOKCCMBPPMC.transform.localScale = new Vector3(Mathf.Abs(FOKCCMBPPMC.transform.localScale.x), FOKCCMBPPMC.transform.localScale.y, 1f);
		}
		else if (FOKCCMBPPMC.playerInput.x < 0f)
		{
			FOKCCMBPPMC.transform.localScale = new Vector3(0f - Mathf.Abs(FOKCCMBPPMC.transform.localScale.x), FOKCCMBPPMC.transform.localScale.y, 1f);
		}
	}

	public void KJJDGCGALOJ(TrackEntry AKOPIEPIMGE)
	{
		AHIBDGDOJFL = true;
	}

	public void DGDIFEOJKAH(FIOBGBFIHDB OIAPNLFMIFI)
	{
		PoisonCloud component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.Poisoning, SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position, Quaternion.identity).GetComponent<PoisonCloud>();
		component.elementProperty = new FIOBGBFIHDB(OIAPNLFMIFI.JKJFFNKCNIF);
		component.elementProperty.EDNHLIPEAFN = OIAPNLFMIFI.EDNHLIPEAFN;
		component.elementProperty.OICPBBBMPPH = OIAPNLFMIFI.OICPBBBMPPH;
		component.elementProperty.DJBFJOBJEHN = OIAPNLFMIFI.DJBFJOBJEHN;
		component.elementProperty.OAGHCNJHBFJ = OIAPNLFMIFI.OAGHCNJHBFJ;
		component.elementProperty.CAGJLCGHNGI = OIAPNLFMIFI.CAGJLCGHNGI;
		component.elementProperty.PCKKJKAIPJN = OIAPNLFMIFI.PCKKJKAIPJN;
	}

	public void JMBIGKKPNHE()
	{
		foreach (FIOBGBFIHDB item in BNCPNBFJPAG)
		{
			foreach (string item2 in item.PCKKJKAIPJN)
			{
				if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().GKLNNKCNGBB)
				{
					if ((float)UnityEngine.Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
					{
						DGDIFEOJKAH(item);
					}
				}
				else if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().PLAFBPCLJFH)
				{
					if (UnityEngine.Random.Range(0, 100) < 1)
					{
						SingleTon<PlayerComponents>.IMEHFOJFKKB.IEPOHNAOPPK();
					}
				}
				else if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().AMFOLGGNHFE && (float)UnityEngine.Random.Range(0, 100) < item.DJBFJOBJEHN * 100f)
				{
					FCPJMCIGNOB(item);
				}
			}
		}
	}

	private void EPCDAKDDLOD()
	{
		if (NHNDJAPEFAF)
		{
			FDDGAPMEOLE *= 2;
		}
	}

	public void HPKAAMFOCCB(PlayerComponents FOKCCMBPPMC)
	{
	}

	public void CGNGPKBGCFO(int LOKMLJIFKIO)
	{
		foreach (FIOBGBFIHDB item in BNCPNBFJPAG)
		{
			foreach (string item2 in item.PCKKJKAIPJN)
			{
				if (item2 == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().JHGDPEOOPON)
				{
					SingleTon<PlayerComponents>.IMEHFOJFKKB.OEMGFNIOIGF(1.01f);
					if ((int)((float)FDDGAPMEOLE * 1.1f) == FDDGAPMEOLE)
					{
						FDDGAPMEOLE++;
					}
					else
					{
						FDDGAPMEOLE = (int)((float)FDDGAPMEOLE * 1.1f);
					}
				}
			}
		}
	}

	public void GDIJMOKCDPD(PlayerComponents FOKCCMBPPMC, Quaternion EIJOALBJBCK)
	{
		if (FOKCCMBPPMC.ShootPos == null)
		{
			Debug.LogError("枪口位置为空");
			return;
		}
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB.PlayerFireParticle != null)
		{
			SingleTon<PlayerComponents>.IMEHFOJFKKB.PlayerFireParticle.Play(withChildren: true);
		}
		Singleton<IAEHKHOJJGL>.Instance.GCNBKBOGDID.transform.position = SingleTon<PlayerComponents>.IMEHFOJFKKB.ShootPos.position;
		Quaternion lLKOLAIIBDB = FOKCCMBPPMC.PosGun.rotation * EIJOALBJBCK;
		if ((FOKCCMBPPMC.transform.localScale.x < 0f && FOKCCMBPPMC.PosGun.localScale.x > 0f) || (FOKCCMBPPMC.transform.localScale.x > 0f && FOKCCMBPPMC.PosGun.localScale.x < 0f))
		{
			Vector3 eulerAngles = lLKOLAIIBDB.eulerAngles;
			eulerAngles.z += 180f;
			lLKOLAIIBDB = Quaternion.Euler(eulerAngles);
		}
		if (FOKCCMBPPMC.miniWeapon.HENDANPPHGB == "BulletGrenade")
		{
			GMMGCJNJEAI cJOLBDBFKHN = (GMMGCJNJEAI)Enum.Parse(typeof(GMMGCJNJEAI), FOKCCMBPPMC.miniWeapon.HENDANPPHGB);
			BulletGrenade component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(cJOLBDBFKHN, FOKCCMBPPMC.ShootPos.position, lLKOLAIIBDB).gameObject.GetComponent<BulletGrenade>();
			component.repelSize = EDHKANKADJJ;
			component.speed = CAPPBKDANJN;
			component.elements = BNCPNBFJPAG;
			component.damage = (int)((float)FDDGAPMEOLE * SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate);
			component.arrawTime = HIKEFEFCJAK;
			component.gameObject.transform.localScale = new Vector3(HBGKNBBBFOG, HBGKNBBBFOG, HBGKNBBBFOG);
		}
		else
		{
			GMMGCJNJEAI cJOLBDBFKHN2 = (GMMGCJNJEAI)Enum.Parse(typeof(GMMGCJNJEAI), FOKCCMBPPMC.miniWeapon.HENDANPPHGB);
			Bullet component2 = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(cJOLBDBFKHN2, FOKCCMBPPMC.ShootPos.position, lLKOLAIIBDB).gameObject.GetComponent<Bullet>();
			component2.repelSize = EDHKANKADJJ;
			component2.speed = CAPPBKDANJN;
			component2.elements = BNCPNBFJPAG;
			component2.damage = (int)((float)FDDGAPMEOLE * SingleTon<PlayerComponents>.IMEHFOJFKKB.defendDamageRate);
			component2.arrawTime = HIKEFEFCJAK;
			component2.gameObject.transform.localScale = new Vector3(HBGKNBBBFOG, HBGKNBBBFOG, HBGKNBBBFOG);
		}
	}

	public virtual void HAIABPHKMIA(PlayerComponents FOKCCMBPPMC)
	{
		HHOAFMOFEOB = Quaternion.AngleAxis(ADIGPBOOPGC, Vector3.forward);
		GCEFHCAJNNC = Quaternion.AngleAxis(-ADIGPBOOPGC, Vector3.forward);
		Quaternion eIJOALBJBCK = HHOAFMOFEOB;
		Quaternion eIJOALBJBCK2 = GCEFHCAJNNC;
		if (MNJFEGCIAFF % 2 == 0)
		{
			for (int i = 0; i < MNJFEGCIAFF / 2; i++)
			{
				if (i == 0)
				{
					eIJOALBJBCK = Quaternion.AngleAxis(ADIGPBOOPGC / 2, Vector3.forward);
					eIJOALBJBCK2 = Quaternion.AngleAxis(-ADIGPBOOPGC / 2, Vector3.forward);
				}
				GDIJMOKCDPD(FOKCCMBPPMC, eIJOALBJBCK);
				GDIJMOKCDPD(FOKCCMBPPMC, eIJOALBJBCK2);
				eIJOALBJBCK *= HHOAFMOFEOB;
				eIJOALBJBCK2 *= GCEFHCAJNNC;
			}
		}
		else
		{
			for (int j = 0; j < (MNJFEGCIAFF + 1) / 2; j++)
			{
				if (j == 0)
				{
					GDIJMOKCDPD(FOKCCMBPPMC, Quaternion.identity);
					continue;
				}
				GDIJMOKCDPD(FOKCCMBPPMC, eIJOALBJBCK);
				GDIJMOKCDPD(FOKCCMBPPMC, eIJOALBJBCK2);
				eIJOALBJBCK *= HHOAFMOFEOB;
				eIJOALBJBCK2 *= GCEFHCAJNNC;
			}
		}
		JMBIGKKPNHE();
	}

	public void FCPJMCIGNOB(FIOBGBFIHDB OIAPNLFMIFI)
	{
		WeakZone component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.WeakZone, SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position, Quaternion.identity).GetComponent<WeakZone>();
		component.elementProperty = new FIOBGBFIHDB(OIAPNLFMIFI.JKJFFNKCNIF);
		component.elementProperty.EDNHLIPEAFN = OIAPNLFMIFI.EDNHLIPEAFN;
		component.elementProperty.OICPBBBMPPH = OIAPNLFMIFI.OICPBBBMPPH;
		component.elementProperty.DJBFJOBJEHN = OIAPNLFMIFI.DJBFJOBJEHN;
		component.elementProperty.OAGHCNJHBFJ = OIAPNLFMIFI.OAGHCNJHBFJ;
		component.elementProperty.CAGJLCGHNGI = OIAPNLFMIFI.CAGJLCGHNGI;
		component.elementProperty.PCKKJKAIPJN = OIAPNLFMIFI.PCKKJKAIPJN;
	}

	private void NFJGCICFFJB(PlayerComponents FOKCCMBPPMC, ref bool PODDEKCBBIP)
	{
		HJAFFFOCHBJ += Time.deltaTime;
		GPAMMKPMLML = FOKCCMBPPMC.playerInput;
		GPAMMKPMLML.z = 0f;
		if (Time.timeScale == 0f)
		{
			return;
		}
		PODDEKCBBIP = false;
		if ((double)HJAFFFOCHBJ > 1.0 / (double)FBEBBFNHCGB)
		{
			HJAFFFOCHBJ = 0f;
			Vector3 vector = Vector3.zero;
			if (FOKCCMBPPMC.playerInput.x > 0f)
			{
				vector = FOKCCMBPPMC.transform.right;
			}
			else if (FOKCCMBPPMC.playerInput.x < 0f)
			{
				vector = -FOKCCMBPPMC.transform.right;
			}
			vector = vector.normalized;
			AHIBDGDOJFL = true;
			HAIABPHKMIA(FOKCCMBPPMC);
		}
	}
}
