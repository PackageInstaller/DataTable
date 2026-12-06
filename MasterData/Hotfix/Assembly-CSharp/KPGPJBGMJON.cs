using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using GF2.Message;
using UnityEngine;

public class KPGPJBGMJON : MHENBDMLMAE
{
	private GKFEIGOBAHE PCCOADKMDPB;

	private readonly List<GameObject> ABHMCFEPAEG = new List<GameObject>();

	private readonly List<GameObject> EGOAFDGOODP = new List<GameObject>();

	private StageSide MKFGODECOIG;

	private MLGCBFDMNPA PEIMNEINELE;

	private bool BGCPIBCJAOO = true;

	[CompilerGenerated]
	private long NIJLKPPBALB__BackingField;

	private bool MBOOPAIFNEH;

	[CompilerGenerated]
	private readonly bool KCAKIFNCCKA__BackingField;

	public GKFEIGOBAHE MDOEPDEILIN => PCCOADKMDPB;

	public long FADHDKIGJOC
	{
		[CompilerGenerated]
		get
		{
			return NIJLKPPBALB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NIJLKPPBALB__BackingField = value;
		}
	}

	public bool MJHJDECAOOA
	{
		[CompilerGenerated]
		get
		{
			return KCAKIFNCCKA__BackingField;
		}
	}

	private void MLLJGOONJAF()
	{
		if (MKFGODECOIG == StageSide.NAN)
		{
			KGKBDAGKNKE(BGCPIBCJAOO);
			return;
		}
		NPDMGKJOMDO();
		KGKBDAGKNKE(BGCPIBCJAOO);
	}

	public void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(69u, ELKNLEFDMPC);
	}

	private void AEJMHPNDJEI(int LMOJOLOLOCJ)
	{
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.LJDDFMOCHIL("slg_strongholdShift"));
		if (gameObject != null)
		{
			gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
		}
		EGOAFDGOODP.Add(gameObject);
		AMKNLFKIFDO(gameObject);
		NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(PCCOADKMDPB.IJKEAFKNBND[LMOJOLOLOCJ]);
		float y = ((PCCOADKMDPB.IJKEAFKNBND.Length > 0) ? nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC() : 0.1f);
		Vector3 position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, y, nCNLJOAEJGK.DNDDFBCEICN.z);
		gameObject.transform.position = position;
		gameObject.transform.localScale = Vector3.one;
	}

	public void COBGEMNABPH(StageSide ECPLMNIMDGH)
	{
		if (ECPLMNIMDGH != MKFGODECOIG)
		{
			MKFGODECOIG = ECPLMNIMDGH;
			MLLJGOONJAF();
		}
	}

	private void ELKNLEFDMPC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MBOOPAIFNEH = true;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA != BGCPIBCJAOO)
		{
			KPFJMBNOCGL(KGLHBNLBMMA);
			MLLJGOONJAF();
		}
	}

	public void LNHDFBDCEGH(ALEPDIOCFKG HABDPLPJODM)
	{
		if (HABDPLPJODM.GIDNPPNHNJI == 0)
		{
			KGKBDAGKNKE(HABDPLPJODM.GHBBPPICJHA);
		}
		else
		{
			COBGEMNABPH((StageSide)HABDPLPJODM.GIDNPPNHNJI);
		}
	}

	public void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(69u, ELKNLEFDMPC);
	}

	private void KPFJMBNOCGL(bool KGLHBNLBMMA)
	{
		BGCPIBCJAOO = KGLHBNLBMMA;
	}

	public KPGPJBGMJON(MLGCBFDMNPA LBAGFFMFJLC, int IDAPKGFFPOD, bool KNGBGFPDILJ)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		PCCOADKMDPB = LKPKEOCIFAI.DCPACGGEMAE.GetDataById(IDAPKGFFPOD);
		FADHDKIGJOC = IDAPKGFFPOD;
		MKFGODECOIG = (StageSide)PCCOADKMDPB.COJAEMGBMNG;
		KCAKIFNCCKA__BackingField = KNGBGFPDILJ;
		KPFJMBNOCGL(KGLHBNLBMMA: true);
		MLLJGOONJAF();
		FGJBANIBOHB();
	}

	public void NMFPABAAILM(bool MMBHNNOPFIP = false)
	{
		foreach (GameObject item in ABHMCFEPAEG)
		{
			if (ABHMCFEPAEG != null)
			{
				Object.Destroy(item);
			}
		}
		ABHMCFEPAEG.Clear();
		foreach (GameObject item2 in EGOAFDGOODP)
		{
			if (EGOAFDGOODP != null)
			{
				Object.Destroy(item2);
			}
		}
		EGOAFDGOODP.Clear();
		if (MMBHNNOPFIP)
		{
			JPNOPOCODEK();
		}
	}

	public void NPDMGKJOMDO()
	{
		NMFPABAAILM();
		StageSide stageSide = PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		if (JONOBBEMDHK())
		{
			float num = 0.1f;
			Vector3 zero = Vector3.zero;
			float num2 = 0.1f;
			for (int i = 0; i < PCCOADKMDPB.IJKEAFKNBND.Length; i++)
			{
				uint num3 = PCCOADKMDPB.IJKEAFKNBND[i];
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num3);
				}
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(num3);
				num = ((PCCOADKMDPB.IJKEAFKNBND.Length > 0) ? nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC() : 0.1f);
				Vector3 vector = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, num, nCNLJOAEJGK.DNDDFBCEICN.z);
				if (i == 0)
				{
					num2 = num;
				}
				else if (num2 > num)
				{
					num2 = num;
				}
				zero += vector;
			}
			zero.y = Mathf.Max(0.1f, num2);
			GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.LJDDFMOCHIL("slg_strongholdShift"));
			if (gameObject != null)
			{
				gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
			}
			AMKNLFKIFDO(gameObject);
			GameObject gameObject2 = null;
			EGOAFDGOODP.Add(gameObject);
			Vector3 position = new Vector3(zero.x / 4f, zero.y, zero.z / 4f);
			gameObject.transform.position = position;
			gameObject.transform.localScale = Vector3.one;
			if (MKFGODECOIG != StageSide.NAN)
			{
				if (MKFGODECOIG == stageSide)
				{
					gameObject2 = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("AllyArea_2x2"));
				}
				else
				{
					gameObject2 = ((MKFGODECOIG != StageSide.Player3) ? Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("HostileArea_2x2")) : Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("NeutralArea_2x2")));
				}
			}
			else
			{
				gameObject2 = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("GuideArea_2x2"));
			}
			if (gameObject2 != null)
			{
				gameObject2.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
			}
			ABHMCFEPAEG.Add(gameObject2);
			gameObject2.transform.position = position;
			gameObject2.transform.localScale = Vector3.one;
			return;
		}
		for (int j = 0; j < PCCOADKMDPB.IJKEAFKNBND.Length; j++)
		{
			AEJMHPNDJEI(j);
			GameObject gameObject3 = null;
			if (MKFGODECOIG != StageSide.NAN)
			{
				if (MKFGODECOIG == stageSide)
				{
					gameObject3 = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("AllyArea"));
				}
				else
				{
					gameObject3 = ((MKFGODECOIG != StageSide.Player3) ? Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("HostileArea")) : Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("NeutralArea")));
				}
			}
			else
			{
				gameObject3 = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII("GuideArea"));
			}
			ABHMCFEPAEG.Add(gameObject3);
			float num4 = 0.1f;
			uint num5 = PCCOADKMDPB.IJKEAFKNBND[j];
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num5);
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(num5);
			num4 = ((PCCOADKMDPB.IJKEAFKNBND.Length > 0) ? nCNLJOAEJGK2.KLCPEBDGJAM.AEGDKGKFIEC() : 0.1f);
			Vector3 position2 = new Vector3(nCNLJOAEJGK2.DNDDFBCEICN.x, num4, nCNLJOAEJGK2.DNDDFBCEICN.z);
			if (gameObject3 != null)
			{
				gameObject3.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
			}
			gameObject3.transform.position = position2;
			gameObject3.transform.localScale = Vector3.one;
		}
	}

	public void DHGBGHCLEEO()
	{
		KGKBDAGKNKE(IMBDBDFDNLH: false);
		KPFJMBNOCGL(KGLHBNLBMMA: false);
	}

	private bool JONOBBEMDHK()
	{
		if (PCCOADKMDPB.IJKEAFKNBND.Length != 4)
		{
			return false;
		}
		NCNLJOAEJGK nCNLJOAEJGK = null;
		NCNLJOAEJGK nCNLJOAEJGK2 = null;
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < PCCOADKMDPB.IJKEAFKNBND.Length; i++)
		{
			uint num = PCCOADKMDPB.IJKEAFKNBND[i];
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num);
			}
			NCNLJOAEJGK nCNLJOAEJGK3 = pJMCJFAEDFP.EFNOKNLJFLE(num);
			list.Add(nCNLJOAEJGK3);
			if (nCNLJOAEJGK == null && nCNLJOAEJGK2 == null)
			{
				nCNLJOAEJGK = nCNLJOAEJGK3;
				nCNLJOAEJGK2 = nCNLJOAEJGK3;
				continue;
			}
			if (nCNLJOAEJGK.HMAFMFPMMAA > nCNLJOAEJGK3.HMAFMFPMMAA && nCNLJOAEJGK.PDJKLHDPGMC > nCNLJOAEJGK3.PDJKLHDPGMC)
			{
				nCNLJOAEJGK = nCNLJOAEJGK3;
			}
			if (nCNLJOAEJGK2.HMAFMFPMMAA < nCNLJOAEJGK3.HMAFMFPMMAA && nCNLJOAEJGK2.PDJKLHDPGMC < nCNLJOAEJGK3.PDJKLHDPGMC)
			{
				nCNLJOAEJGK2 = nCNLJOAEJGK3;
			}
		}
		if (nCNLJOAEJGK2.HMAFMFPMMAA - nCNLJOAEJGK.HMAFMFPMMAA != 1 || nCNLJOAEJGK2.PDJKLHDPGMC - nCNLJOAEJGK.PDJKLHDPGMC != 1)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j).HMAFMFPMMAA == nCNLJOAEJGK.HMAFMFPMMAA + 1 && list.get_Item(j).PDJKLHDPGMC == nCNLJOAEJGK.PDJKLHDPGMC)
			{
				flag = true;
			}
			if (list.get_Item(j).HMAFMFPMMAA == nCNLJOAEJGK.HMAFMFPMMAA && list.get_Item(j).PDJKLHDPGMC == nCNLJOAEJGK.PDJKLHDPGMC + 1)
			{
				flag2 = true;
			}
		}
		if (!flag || flag != flag2)
		{
			return false;
		}
		return true;
	}

	private void AMKNLFKIFDO(GameObject OEHBJHOIKDN)
	{
		if (OEHBJHOIKDN.activeSelf && MBOOPAIFNEH)
		{
			EffectAudioComponent component = OEHBJHOIKDN.GetComponent<EffectAudioComponent>();
			if (component != null)
			{
				component.PADJHECFOCO();
			}
		}
	}

	public void OKEAKCJENIO(bool KGLHBNLBMMA)
	{
		foreach (GameObject item in ABHMCFEPAEG)
		{
			item.SetActive(value: true);
		}
		KPFJMBNOCGL(KGLHBNLBMMA);
	}

	private void KGKBDAGKNKE(bool IMBDBDFDNLH)
	{
		foreach (GameObject item in ABHMCFEPAEG)
		{
			item.SetActive(IMBDBDFDNLH);
		}
		foreach (GameObject item2 in EGOAFDGOODP)
		{
			item2.SetActive(IMBDBDFDNLH);
		}
	}

	public void Clear()
	{
		KGKBDAGKNKE(IMBDBDFDNLH: false);
	}
}
