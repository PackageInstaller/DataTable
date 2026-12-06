using System.Collections.Generic;
using UnityEngine;

public class EDLCIOJNLFA : BOKNLBMHDEO, JCMIIHNGEBA, KHGLMFEDMKD, ADJMHPEFECF, ALEJIAOFHDN, KCGNJLPELGI, DDDODHLADEK
{
	private const float HFENOLPLFKK = 45f;

	private const int NGKMILGGIDF = 8;

	private static int HCMHHJPJIMB = -1;

	private static int HCLOFIAGKDM;

	private static readonly uint[] BCILIFHOJKP = new uint[1] { 1u };

	private static readonly uint[] GANJJFPBLDB = new uint[2] { 1u, 0u };

	private const float KCGMGGCPMGI = -float.Epsilon;

	private float HFDENFAJGBP = 30f;

	private GBKHGKCNLLH KPAGMNGBKPJ;

	private HOLJFDFOCHE AJEIKDPGGEK;

	private string NJEIFDBAKBH;

	private bool PLLGFHPPJJI;

	private Transform MGLIDLPBIEI;

	private bool DGPFIFEPJFI()
	{
		return DNCPDCJEAIG.KIAONMANDFJ?.KIIPJDNLPGO ?? false;
	}

	private bool DANMEKBCMKC()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		Vector3 vector = DNCPDCJEAIG.MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 vector2 = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		if ((vector - vector2).sqrMagnitude > 2025f)
		{
			return false;
		}
		return OFIJJHJADAD();
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		EJLDJNIEGDA();
		NJEIFDBAKBH = null;
		MGLIDLPBIEI = null;
		PLLGFHPPJJI = false;
	}

	private void EJLDJNIEGDA()
	{
		AJEIKDPGGEK?.BGEOHDGJPOC();
		AJEIKDPGGEK = null;
	}

	public override void LPGHBBNLIFA()
	{
		DNCPDCJEAIG?.MAOHHLJACDI?.HBGBMHBDPGK.LNKPBHDLICJ.BKLNOBHICGJ(FAHOJJBHPKK);
		DNCPDCJEAIG?.MAOHHLJACDI?.MFIOGNJJLCB.BKLNOBHICGJ(7008, PGEIMCNLBHJ);
		DNCPDCJEAIG?.MAOHHLJACDI?.MFIOGNJJLCB.BKLNOBHICGJ(7046, PGEIMCNLBHJ);
		KPAGMNGBKPJ = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		BDNLMFCDCGJ();
	}

	private void PGEIMCNLBHJ(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		BDNLMFCDCGJ();
	}

	private static bool OFIJJHJADAD()
	{
		int frameCount = Time.frameCount;
		if (HCMHHJPJIMB != frameCount)
		{
			HCMHHJPJIMB = frameCount;
			HCLOFIAGKDM = 0;
		}
		if (HCLOFIAGKDM >= 8)
		{
			return false;
		}
		HCLOFIAGKDM++;
		return true;
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		bool flag = LDDMHGPMDNP();
		if (PLLGFHPPJJI != flag)
		{
			PLLGFHPPJJI = flag;
			AJEIKDPGGEK?.PCBBFPHFMNJ(flag);
		}
	}

	private bool LFPLBEIFOLG(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, out Vector3 HCAMKFEPJJI)
	{
		HCAMKFEPJJI = BHPNAHLMIHE;
		if (KPAGMNGBKPJ == null)
		{
			return false;
		}
		bool result = false;
		float num = float.MaxValue;
		if (KPAGMNGBKPJ.OOFLOPLDCIP(FEJNILNCPEL, BHPNAHLMIHE, DNCPDCJEAIG.MAOHHLJACDI, GBKHGKCNLLH.GBDAALGKOJP.Ray, out var PLDNADKNAIA, -float.Epsilon))
		{
			result = true;
			num = PLDNADKNAIA.CBMMNJHIOLH;
			HCAMKFEPJJI = PLDNADKNAIA.FMGBEOFMIDM;
		}
		Vector3 PLBJLNMMDCI = BHPNAHLMIHE;
		if (KPAGMNGBKPJ.EEIHLEGCGPP(FEJNILNCPEL, BHPNAHLMIHE, ref PLBJLNMMDCI, DNCPDCJEAIG.MAOHHLJACDI, null, AADDGFPLDHB()) && Vector3.Dot(PLBJLNMMDCI - FEJNILNCPEL, (BHPNAHLMIHE - FEJNILNCPEL).normalized) < num)
		{
			result = true;
			HCAMKFEPJJI = PLBJLNMMDCI;
		}
		return result;
	}

	private void GOGCMOGPIBM()
	{
		if (AJEIKDPGGEK == null && DNCPDCJEAIG != null)
		{
			AJEIKDPGGEK = new HOLJFDFOCHE(DNCPDCJEAIG);
			NJEIFDBAKBH = null;
		}
	}

	private void MLOFCMCKPAO(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		GICOAIFKGJM(in JDNMKPCKAOB);
	}

	void DDDODHLADEK.GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MLOFCMCKPAO
		this.MLOFCMCKPAO(in JDNMKPCKAOB);
	}

	private void BDNLMFCDCGJ()
	{
		KLEJAKJNEKA dNCPDCJEAIG = DNCPDCJEAIG;
		float? num;
		if (dNCPDCJEAIG == null)
		{
			num = null;
		}
		else
		{
			NOIBENINIII nOIBENINIII = dNCPDCJEAIG.MAOHHLJACDI;
			num = ((nOIBENINIII != null) ? new float?(nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.FireRange)) : ((float?)null));
		}
		HFDENFAJGBP = (num ?? 0f) / 1000f;
	}

	private bool CJNJCHJNLJG(Vector3 ACCPPFCJFKG)
	{
		Transform transform = DNCPDCJEAIG.FMFKPIGFEJD;
		KOGLJBPFAHL nNGDJJABHDA = DNCPDCJEAIG.NNGDJJABHDA;
		if (transform == null || nNGDJJABHDA == null)
		{
			return false;
		}
		Vector3 vector = new Vector3(ACCPPFCJFKG.x, 0f, ACCPPFCJFKG.z);
		Vector3 forward = transform.forward;
		Vector3 to = new Vector3(forward.x, 0f, forward.z);
		if (vector.sqrMagnitude < 1E-06f || to.sqrMagnitude < 1E-06f)
		{
			return false;
		}
		return Vector3.Angle(vector, to) > nNGDJJABHDA.LDJMHOLPGHF();
	}

	private void MECHJNFAFEE()
	{
		MGLIDLPBIEI = null;
		if (DNCPDCJEAIG?.MAOHHLJACDI == null || !DNCPDCJEAIG.HKIAHPPIIPP || DNCPDCJEAIG.MAOHHLJACDI.OOKDOHDEFMC)
		{
			PLLGFHPPJJI = false;
			EJLDJNIEGDA();
			NJEIFDBAKBH = null;
		}
		else
		{
			GOGCMOGPIBM();
			EFNNILFOEDD(PHGBGLPINFN());
		}
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void FAHOJJBHPKK(MEIPFEEBMBE KMGKMBGJOCK, uint CJJKMPMJOGB)
	{
		EFNNILFOEDD(PHGBGLPINFN());
	}

	private static string CFNCPEFAEKE(uint NJNPFMFJJCP)
	{
		IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(NJNPFMFJJCP);
		if (dataById != null && dataById.PAPJDGEPNMB == 401 && !string.IsNullOrEmpty(dataById.NOIPMNCIALI))
		{
			return dataById.NOIPMNCIALI;
		}
		return null;
	}

	public void GMKECDAAICC()
	{
		if (!PLLGFHPPJJI || AJEIKDPGGEK == null || DNCPDCJEAIG == null || DNCPDCJEAIG.MAOHHLJACDI == null)
		{
			return;
		}
		if (MGLIDLPBIEI == null)
		{
			GHGGHEAOGMP gOOJKACKHMK = DNCPDCJEAIG.MAOHHLJACDI.GOOJKACKHMK;
			if ((gOOJKACKHMK != null && gOOJKACKHMK.NBMIGHOOAMB?.JJJGGHICLLA.HIOMMDNHNCK == 0) || !DNCPDCJEAIG.ILMDGPGDHBI((PIMILFHPNJI)(DNCPDCJEAIG.MAOHHLJACDI.GOOJKACKHMK?.NBMIGHOOAMB?.JJJGGHICLLA.HIOMMDNHNCK).Value, out MGLIDLPBIEI))
			{
				MGLIDLPBIEI = DNCPDCJEAIG?.MAOHHLJACDI?.MNBPAODDDJG?.BEBBGPNIMAH;
			}
			if (MGLIDLPBIEI == null)
			{
				return;
			}
		}
		Vector3 position = MGLIDLPBIEI.position;
		NCLDPPBFPJH oONPPDDLLNL = DNCPDCJEAIG.MAOHHLJACDI.OONPPDDLLNL;
		Vector3 aCCPPFCJFKG = oONPPDDLLNL?.FGLMLPNDGIK() ?? Vector3.zero;
		if (oONPPDDLLNL != null && oONPPDDLLNL.IOKNADIGOCO != null && oONPPDDLLNL.OGJOAECMNKF(out var HIBJHKBGELE))
		{
			Vector3 vector = oONPPDDLLNL.IOKNADIGOCO.position - position;
			if (vector.sqrMagnitude > 1E-06f)
			{
				aCCPPFCJFKG = vector;
			}
		}
		if (CJNJCHJNLJG(aCCPPFCJFKG))
		{
			AJEIKDPGGEK.PPBBKKPLMDP(position, position, LGAMNCIBLDB: false);
			return;
		}
		Transform transform = DNCPDCJEAIG.MAOHHLJACDI.MNBPAODDDJG?.AEDJMLFFOEH;
		if (transform != null && LFPLBEIFOLG(oONPPDDLLNL?.PDPJEBNNALI() ?? transform.position, position, out HIBJHKBGELE))
		{
			AJEIKDPGGEK.PPBBKKPLMDP(position, position, LGAMNCIBLDB: true);
			return;
		}
		Vector3 eJBCFMABPMG = IKGMEFBJMIK(position, aCCPPFCJFKG, MGLIDLPBIEI, out var LGAMNCIBLDB);
		AJEIKDPGGEK.PPBBKKPLMDP(position, eJBCFMABPMG, LGAMNCIBLDB);
	}

	private uint[] AADDGFPLDHB()
	{
		IOGEODDMGCJ nIDNEAJCGIG = DNCPDCJEAIG.MAOHHLJACDI.NIDNEAJCGIG;
		if (nIDNEAJCGIG == null || nIDNEAJCGIG.MPGDGALNHOB != IHHGMOJMEBP.Character)
		{
			return GANJJFPBLDB;
		}
		return BCILIFHOJKP;
	}

	public void PNLGPGHKBDG()
	{
		MECHJNFAFEE();
	}

	public void GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		MGLIDLPBIEI = null;
		EFNNILFOEDD(PHGBGLPINFN());
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		MECHJNFAFEE();
	}

	private Vector3 IKGMEFBJMIK(Vector3 CONEILLICCH, Vector3 ACCPPFCJFKG, Transform OFLGNEJMDJB, out bool LGAMNCIBLDB)
	{
		LGAMNCIBLDB = false;
		if (ACCPPFCJFKG.sqrMagnitude < 1E-06f)
		{
			return CONEILLICCH + OFLGNEJMDJB.forward * HFDENFAJGBP;
		}
		ACCPPFCJFKG = ACCPPFCJFKG.normalized;
		Vector3 vector = CONEILLICCH + ACCPPFCJFKG * HFDENFAJGBP;
		float num = HFDENFAJGBP;
		if (LFPLBEIFOLG(CONEILLICCH, vector, out var HCAMKFEPJJI))
		{
			LGAMNCIBLDB = true;
			num = Mathf.Clamp(Vector3.Dot(HCAMKFEPJJI - CONEILLICCH, ACCPPFCJFKG), 0f, HFDENFAJGBP);
		}
		if (!LGAMNCIBLDB)
		{
			return vector;
		}
		return CONEILLICCH + ACCPPFCJFKG * num;
	}

	private bool LDDMHGPMDNP()
	{
		if (DNCPDCJEAIG?.MAOHHLJACDI == null || DNCPDCJEAIG.MAOHHLJACDI.OOKDOHDEFMC)
		{
			return false;
		}
		IKGIAKKDHIC iKGIAKKDHIC = ((AJEIKDPGGEK == null || !AJEIKDPGGEK.HKIAHPPIIPP) ? null : DNCPDCJEAIG?.MAOHHLJACDI?.HPMHAMDGPII?.JMPFMEIHELG);
		if (iKGIAKKDHIC == null || !iKGIAKKDHIC.HMJGALHBBFB("TacStateKey"))
		{
			return false;
		}
		if (DNCPDCJEAIG.MAOHHLJACDI.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter && iKGIAKKDHIC.HMJGALHBBFB("FireActingKey"))
		{
			return false;
		}
		if (DGPFIFEPJFI())
		{
			return false;
		}
		if (DNCPDCJEAIG.MAOHHLJACDI.BINOPALHLCI)
		{
			return true;
		}
		return DANMEKBCMKC();
	}

	public void FACOHNHALIH()
	{
		MGLIDLPBIEI = null;
	}

	private string PHGBGLPINFN()
	{
		KKDIJOBHDDC kKDIJOBHDDC = DNCPDCJEAIG?.MAOHHLJACDI?.GOOJKACKHMK?.NBMIGHOOAMB;
		if (kKDIJOBHDDC?.PCKGGIMNNOC != null)
		{
			foreach (KeyValuePair<MEIPFEEBMBE, uint> item in kKDIJOBHDDC.PCKGGIMNNOC)
			{
				if (item.Value != 0)
				{
					string text = CFNCPEFAEKE(item.Value);
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
			}
		}
		return null;
	}

	private void EFNNILFOEDD(string HBDKFJNLNOM)
	{
		HBDKFJNLNOM = (string.IsNullOrEmpty(HBDKFJNLNOM) ? null : HBDKFJNLNOM);
		if (!(NJEIFDBAKBH == HBDKFJNLNOM))
		{
			NJEIFDBAKBH = HBDKFJNLNOM;
			AJEIKDPGGEK?.FLPMKNDIEFA(HBDKFJNLNOM);
		}
	}

	public void ENNLADGPKPG()
	{
		MECHJNFAFEE();
	}

	public override void GCOIBHGFMOC()
	{
		DNCPDCJEAIG?.MAOHHLJACDI?.HBGBMHBDPGK.LNKPBHDLICJ.MODICEEOPPK(FAHOJJBHPKK);
		DNCPDCJEAIG?.MAOHHLJACDI?.MFIOGNJJLCB.MODICEEOPPK(7008, PGEIMCNLBHJ);
		DNCPDCJEAIG?.MAOHHLJACDI?.MFIOGNJJLCB.MODICEEOPPK(7046, PGEIMCNLBHJ);
		EJLDJNIEGDA();
		NJEIFDBAKBH = null;
		PLLGFHPPJJI = false;
	}
}
