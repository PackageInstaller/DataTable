using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class ILLBLHHCGGD : KJHCBGLKHPJ, MHKMNHAKMMM, IAOOPEPOJDO, JFFCBHPKHEL
{
	private HashSet<BDMBBEEBBJP> JPDCHHPHNIP = new HashSet<BDMBBEEBBJP>();

	private HashSet<BDMBBEEBBJP> FBDFEHJFPHH = new HashSet<BDMBBEEBBJP>();

	private HashSet<BDMBBEEBBJP> MDGOEOFBJAM = new HashSet<BDMBBEEBBJP>();

	private Dictionary<uint, bool> JIEANPJCMAA = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private BDMBBEEBBJP NELFJHDGODF__BackingField;

	public List<BDMBBEEBBJP> LPCHMMANGDN = new List<BDMBBEEBBJP>();

	private float NGBFAEINHMO;

	private bool KDKKFMHINDN;

	public BDMBBEEBBJP OEPCPNGIPAF
	{
		[CompilerGenerated]
		get
		{
			return NELFJHDGODF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NELFJHDGODF__BackingField = value;
		}
	}

	public override void Destroy()
	{
		MEIGKFFGNAO.FOGGPEIOMPL.MODICEEOPPK(JPGMLFJKLEL);
	}

	private void MMBJLAEGEGC(BDMBBEEBBJP IEELGIJIDAL)
	{
		CNMKILDMBEM(IEELGIJIDAL);
	}

	private void CNMKILDMBEM(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (IEELGIJIDAL != OEPCPNGIPAF)
		{
			if (CHOHOKNDMHN())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.OMNMLHGIFCM.FECFOELHJDM(IEELGIJIDAL, LOOHGDHAOOF: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000075u, OEPCPNGIPAF, IEELGIJIDAL);
			DMAIBPDOCDD.CNEGNMJOJDI.GLCOGPBHEJL(OEPCPNGIPAF, IEELGIJIDAL);
			OEPCPNGIPAF = IEELGIJIDAL;
		}
	}

	public void DKHNCKMDAOI(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		if (MOOIAKONNFG == DMKIJJNKNLA.AimAttack)
		{
			FBDFEHJFPHH.Add(LHNLBNABPBD);
			JPDCHHPHNIP.Remove(LHNLBNABPBD);
		}
	}

	public void OMPIIGHOHFL(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		if (MOOIAKONNFG == DMKIJJNKNLA.AimAttack)
		{
			JPDCHHPHNIP.Add(LHNLBNABPBD);
			FBDFEHJFPHH.Remove(LHNLBNABPBD);
		}
	}

	public void GLCOGPBHEJL(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (IEELGIJIDAL != OEPCPNGIPAF && DIMLPEDMIBI.MAOHHLJACDI.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming) && (LPCHMMANGDN.Contains(IEELGIJIDAL) || IEELGIJIDAL == null))
		{
			CNMKILDMBEM(IEELGIJIDAL);
			if (OEPCPNGIPAF != null)
			{
				BKJIPACLGPP();
			}
		}
	}

	private void EFAEHOBIIMJ(BDMBBEEBBJP IEELGIJIDAL)
	{
		LPCHMMANGDN.Add(IEELGIJIDAL);
		DMAIBPDOCDD.CNEGNMJOJDI.EFAEHOBIIMJ(IEELGIJIDAL, AKFAFKHLFDG: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public void GBNLINFEJBF()
	{
		foreach (BDMBBEEBBJP item in MDGOEOFBJAM)
		{
			bool flag = JIEANPJCMAA.get_Item(item.JIKEGFMPGMP);
			bool flag2 = ILMPNGLALOJ.NDFPDEFOCNE(item);
			if (flag != flag2)
			{
				if (flag2)
				{
					EFAEHOBIIMJ(item);
				}
				else
				{
					KMBGNCLHONI(item);
				}
				JIEANPJCMAA.set_Item(item.JIKEGFMPGMP, flag2);
			}
		}
		foreach (BDMBBEEBBJP item2 in JPDCHHPHNIP)
		{
			if (MDGOEOFBJAM.Add(item2))
			{
				bool flag3 = ILMPNGLALOJ.NDFPDEFOCNE(item2);
				if (flag3)
				{
					EFAEHOBIIMJ(item2);
				}
				JIEANPJCMAA.Add(item2.JIKEGFMPGMP, flag3);
			}
		}
		JPDCHHPHNIP.Clear();
		foreach (BDMBBEEBBJP item3 in FBDFEHJFPHH)
		{
			if (MDGOEOFBJAM.Remove(item3))
			{
				if (JIEANPJCMAA.get_Item(item3.JIKEGFMPGMP))
				{
					KMBGNCLHONI(item3);
				}
				JIEANPJCMAA.Remove(item3.JIKEGFMPGMP);
			}
		}
		FBDFEHJFPHH.Clear();
	}

	private bool CHOHOKNDMHN()
	{
		return DIMLPEDMIBI.MAOHHLJACDI?.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming) ?? false;
	}

	public override void Init()
	{
		NGBFAEINHMO = (float)LKPKEOCIFAI.FNDKCHDODEH.EFAGGCADGJL * 0.5f;
		MEIGKFFGNAO.FOGGPEIOMPL.BKLNOBHICGJ(JPGMLFJKLEL);
	}

	private void KMBGNCLHONI(BDMBBEEBBJP IEELGIJIDAL)
	{
		LPCHMMANGDN.Remove(IEELGIJIDAL);
		if (IEELGIJIDAL == OEPCPNGIPAF)
		{
			CNMKILDMBEM(null);
		}
		DMAIBPDOCDD.CNEGNMJOJDI.KMBGNCLHONI(IEELGIJIDAL);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public void IAOCJCILBJF(float PHLIBECGKMO)
	{
		if (!BHBCAJFEOJG())
		{
			GBNLINFEJBF();
			INBDLOMKPOE(NGBFAEINHMO);
		}
	}

	private void FGJKJEHAMPM()
	{
		foreach (BDMBBEEBBJP item in LPCHMMANGDN)
		{
			if (item != null)
			{
				DMAIBPDOCDD.CNEGNMJOJDI.KMBGNCLHONI(item);
			}
		}
		LPCHMMANGDN.Clear();
		OEPCPNGIPAF = null;
	}

	public BDMBBEEBBJP KCEKCDJDDIE(float DHGMFPJDFNG)
	{
		BDMBBEEBBJP result = null;
		fix64 jNMGEKPDOCF = fix64.MaxValue;
		BDMBBEEBBJP bDMBBEEBBJP = null;
		fix64 jNMGEKPDOCF2 = fix64.MaxValue;
		foreach (BDMBBEEBBJP item in LPCHMMANGDN)
		{
			fixV3 fixV4 = fixV3.LIPKFHHPDOF(item.COAJIAIFHLN.OPADFCOKLIM, DIMLPEDMIBI.MAOHHLJACDI.COAJIAIFHLN.OPADFCOKLIM);
			fix64 fix65 = fixV3.BJFHCNBOKON(fixV4, fixV4);
			if (fix64.GJFPPBMKEJA(fix65, jNMGEKPDOCF))
			{
				jNMGEKPDOCF = fix65;
				result = item;
			}
			if (DHGMFPJDFNG > 0f)
			{
				Vector3 vector = DIMLPEDMIBI.FMCKIKEBBJJ();
				Vector3 normalized = (item.COAJIAIFHLN.EHHBOIHKAOJ - DIMLPEDMIBI.MAOHHLJACDI.COAJIAIFHLN.EHHBOIHKAOJ).normalized;
				if (Mathf.Abs(Vector3.SignedAngle(vector, normalized, Vector3.up)) > DHGMFPJDFNG)
				{
					continue;
				}
			}
			if (fix64.GJFPPBMKEJA(fix65, jNMGEKPDOCF2))
			{
				jNMGEKPDOCF2 = fix65;
				bDMBBEEBBJP = item;
			}
		}
		if (bDMBBEEBBJP == null)
		{
			return result;
		}
		return bDMBBEEBBJP;
	}

	private bool BHBCAJFEOJG()
	{
		if (KDKKFMHINDN)
		{
			return true;
		}
		if (fix64.DPCKPIFHMEG(DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM, fix64.MEKONCAOKFG(0)))
		{
			return true;
		}
		if (BADMHDJFNBB.NJDAHKKCOKB.DPADDOKMOGJ.PNPOIHHMNJD)
		{
			return true;
		}
		return CHOHOKNDMHN();
	}

	private void HBLIAAAFPEH()
	{
		FGJKJEHAMPM();
		MDGOEOFBJAM.Clear();
		JIEANPJCMAA.Clear();
		FBDFEHJFPHH.Clear();
		JPDCHHPHNIP.Clear();
	}

	private void BKJIPACLGPP()
	{
		HHJDAHGOEAP hHJDAHGOEAP = DIMLPEDMIBI.MAOHHLJACDI.KFBECIBMOEF.JILALONNJLE.ACPDBHOHOEF;
		if (OEPCPNGIPAF != null)
		{
			Vector3 gPBHLGIAMPK = OEPCPNGIPAF.DIMLPEDMIBI.EKJFIIHOJHE() - DIMLPEDMIBI.EKJFIIHOJHE();
			DIMLPEDMIBI.MAOHHLJACDI.ILGJJCCMJOB?.NMEMPNFCFNJ(gPBHLGIAMPK, GDPBKBOIBCL.LockAt);
			if (OEPCPNGIPAF.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE))
			{
				hHJDAHGOEAP.JAEFFHNAMFF(DBJOIDADKOE.position - DCKLMGPOEDG.BBADOHEPMDO, KOIOGLNOFPH: true, 0f);
				hHJDAHGOEAP.JLDODGDMNFG(1f, KOIOGLNOFPH: true, 0f);
			}
		}
	}

	public void INBDLOMKPOE(float DHGMFPJDFNG = 0f)
	{
		if (LPCHMMANGDN.Count > 0)
		{
			BDMBBEEBBJP iEELGIJIDAL = KCEKCDJDDIE(DHGMFPJDFNG);
			MMBJLAEGEGC(iEELGIJIDAL);
		}
	}

	public void GLCOGPBHEJL(int AIAFGJLGBHB)
	{
		if (!DIMLPEDMIBI.MAOHHLJACDI.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			return;
		}
		List<BDMBBEEBBJP> lPCHMMANGDN = LPCHMMANGDN;
		if (lPCHMMANGDN.Count <= 1)
		{
			return;
		}
		int index = (lPCHMMANGDN.IndexOf(OEPCPNGIPAF) + AIAFGJLGBHB + lPCHMMANGDN.Count) % lPCHMMANGDN.Count;
		BDMBBEEBBJP bDMBBEEBBJP = lPCHMMANGDN.get_Item(index);
		if (bDMBBEEBBJP != OEPCPNGIPAF)
		{
			CNMKILDMBEM(bDMBBEEBBJP);
			if (OEPCPNGIPAF != null)
			{
				BKJIPACLGPP();
			}
		}
	}

	private void JPGMLFJKLEL(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.Monster)
		{
			FBDFEHJFPHH.Add(LHNLBNABPBD);
			JPDCHHPHNIP.Remove(LHNLBNABPBD);
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.PhysicActive:
			if (!KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC))
			{
				HBLIAAAFPEH();
			}
			break;
		case GNGCBBDALLC.RefreshAttackRange:
		{
			if (!DIMLPEDMIBI.KEDJINKIKOB.LFHDPPJKIBN(DMKIJJNKNLA.AimAttack, out var BPNAMLNEDMJ) || BPNAMLNEDMJ.DMFODEFHOFF == null)
			{
				break;
			}
			{
				foreach (Collider item in BPNAMLNEDMJ.DMFODEFHOFF)
				{
					if (item is SphereCollider sphereCollider)
					{
						sphereCollider.radius = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
					}
				}
				break;
			}
		}
		case GNGCBBDALLC.RefreshAllTarget:
			GBNLINFEJBF();
			break;
		case GNGCBBDALLC.StopUpdateTarget:
			KDKKFMHINDN = true;
			break;
		case GNGCBBDALLC.ResumeUpdateTarget:
			KDKKFMHINDN = false;
			break;
		}
	}
}
