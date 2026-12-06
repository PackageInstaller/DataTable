using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public abstract class OGELHIMJJII : JEDDCELOEPH.CLFPKNOMCEK
{
	private static string GEPGONNMGBP = "MultiMove";

	private List<HCMEGELGGDA> NBCAALPJPLI;

	private bool ICAIDGDKIGH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (HPNEGFGKGCA != null)
		{
			MKPIHHGMKLH(HPNEGFGKGCA);
		}
		EJJEANEGLFD();
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		NKHLABCOKNA nKHLABCOKNA = dNJBEJGCEKM.NGKDJOAJPGD as NKHLABCOKNA;
		HCMEGELGGDA hCMEGELGGDA = dNJBEJGCEKM.JOKJKBCBJAG("SkillAttacker") as HCMEGELGGDA;
		Transform transform;
		if (!(dNJBEJGCEKM.JOKJKBCBJAG("SkillTargetRole") is HCMEGELGGDA hCMEGELGGDA2))
		{
			transform = HPNEGFGKGCA.transform.Find("CameraTarget");
			if (transform == null)
			{
				transform = new GameObject("CameraTarget").transform;
				transform.SetParent(HPNEGFGKGCA.transform);
			}
			transform.position = (Vector3)dNJBEJGCEKM.JOKJKBCBJAG("SkillTargetPos");
		}
		else
		{
			transform = hCMEGELGGDA2.JEMOHMDKCNI.BIMLIPCAPBJ;
		}
		CinemachineTargetGroupHelper.GMBACJEEACH(HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>()).GCINOJALDHK(hCMEGELGGDA.JEMOHMDKCNI.BIMLIPCAPBJ, transform, nKHLABCOKNA.HNOBDDMAMNP);
		return true;
	}

	private bool NOHCJGLDHOK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		Vector3 position = HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>().transform.position;
		position.y = 0.01f;
		KBAHGELCINM(position);
		return true;
	}

	protected abstract void PHDCNENHHCK(OIMGJIKLIOP IHIJNGMLPPK);

	private bool PIHHPDFANFI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 gOOONKDDAHE = (Vector3)obj.PGLIFEADPLM;
		float mKLGCENPBKL = (int)obj.NGKDJOAJPGD;
		CinemachineTargetGroup componentInChildren = HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>();
		OIMGJIKLIOP iHIJNGMLPPK = new OIMGJIKLIOP(gOOONKDDAHE, componentInChildren.transform.position, mKLGCENPBKL, JJCDNPHLBPL: false, IEBPHBEAGDB: true);
		PHDCNENHHCK(iHIJNGMLPPK);
		return true;
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA(GEPGONNMGBP, JEDDCELOEPH.JLCBALOGKHE);
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		CinemachineTargetGroupHelper.GMBACJEEACH(HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>()).DFLHKKIPPOA();
		return true;
	}

	protected abstract void KBAHGELCINM(Vector3 HIBJHKBGELE);

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221015u, NOHCJGLDHOK);
		POKNMPLHGLK(221025u, ICAIDGDKIGH);
		POKNMPLHGLK(41u, NIFOIDENHAG);
		POKNMPLHGLK(9u, LJDDEGNEPLC);
		POKNMPLHGLK(640u, NOHCJGLDHOK);
		POKNMPLHGLK(607u, PIHHPDFANFI);
		POKNMPLHGLK(221064u, HCBENPBDEIM);
	}

	private bool HCBENPBDEIM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<HLFBDJHPPAD>(KADMGCKFHND);
		return true;
	}

	private void EJJEANEGLFD()
	{
		CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 3));
		CinemachineTransposer cinemachineComponent = AIMBMNHBDAE.GetCinemachineComponent<CinemachineTransposer>();
		if (cinemachineComponent != null)
		{
			Vector3 followOffset = DOOKJHKEONF.LBJAPELKOGO();
			cinemachineComponent.m_FollowOffset = followOffset;
		}
		Transform[] array = new Transform[NBCAALPJPLI.Count];
		for (int i = 0; i < NBCAALPJPLI.Count; i++)
		{
			array[i] = NBCAALPJPLI.get_Item(i).JEMOHMDKCNI.BIMLIPCAPBJ;
		}
		OHFGKNJEBCH(array);
	}

	private void OHFGKNJEBCH(Transform[] FCCLKAPJDNH)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I8
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0051: Stack underflow*/ < /*Error near IL_0051: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0055: Stack underflow*/ <= (long)checked((ulong)unchecked(/*Error near IL_0052: Stack underflow*/ + /*Error near IL_0052: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005a: Stack underflow*/ < /*Error near IL_005a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_005f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0061: Stack underflow*/ > /*Error near IL_0061: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0063: Stack underflow*/ <= /*Error near IL_0063: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0064: Stack underflow*/% /*Error near IL_0064: Stack underflow*/;
		if ((double)/*Error near IL_0066: Stack underflow*/ <= ((double[])/*Error near IL_0065: Stack underflow*/)[val])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0067: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		NBCAALPJPLI = LCHDHKPOFMB as List<HCMEGELGGDA>;
		EJJEANEGLFD();
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private bool LJDDEGNEPLC(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		CinemachineTargetGroupHelper.GMBACJEEACH(HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>()).LJDDEGNEPLC();
		return true;
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		if (NBCAALPJPLI == null || NBCAALPJPLI.Count <= 0)
		{
			return;
		}
		foreach (HCMEGELGGDA item in NBCAALPJPLI)
		{
			FAAEJELHCGO(item);
		}
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (NBCAALPJPLI == null || NBCAALPJPLI.Count <= 0)
		{
			return;
		}
		foreach (HCMEGELGGDA item in NBCAALPJPLI)
		{
			KDBEGGHAILI(item);
		}
	}
}
