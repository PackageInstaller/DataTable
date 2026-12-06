using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using UnityEngine;

public class OPDBIAMPNLO : ICloneable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct KBDCHBJOCDO
	{
		public StageSide clientStageSide;
	}

	public GameObject HKHNLOMKDMN;

	public HNDLGGLPIJP JHCEICKGPPH;

	public NCNLJOAEJGK LLMDEDJFAED;

	public PJLBEMJEBEL GODBDPCIMGN;

	public AOALLMGELOF KLGBCMBGJKB;

	public GEDOJPFMCMG HLONCDAPKEE;

	public Vector3 MCPKBJGHOOL;

	public JJOADGHFLBG LAOCGMKBLHG;

	private GLKMFDJKPKJ CBJNHMPKKCN;

	public Color BMJKLBHJADJ;

	private int NNPPMFEJKIK;

	public void LPGHBBNLIFA(GLKMFDJKPKJ CBJNHMPKKCN)
	{
		this.CBJNHMPKKCN = CBJNHMPKKCN;
		LLMDEDJFAED = CBJNHMPKKCN.BHHDFGNPJGE;
		GODBDPCIMGN = CBJNHMPKKCN.GODBDPCIMGN;
		HLONCDAPKEE = CBJNHMPKKCN.HLONCDAPKEE;
		MCPKBJGHOOL = CBJNHMPKKCN.MCPKBJGHOOL;
		LAOCGMKBLHG = CBJNHMPKKCN.LAOCGMKBLHG;
		KLGBCMBGJKB = CBJNHMPKKCN.OJHADNFGMJA;
		EDMIMECFJAF();
	}

	private void EDMIMECFJAF()
	{
		if (GODBDPCIMGN != PJLBEMJEBEL.NormalMoveRange)
		{
			return;
		}
		List<DGBHFPIMCAC> list = global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.BPNNBLKPKGL();
		list.Clear();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.HCLHDBKIEJN.HAAKBDOIDJP(LLMDEDJFAED.GPNEDNDNELJ, list);
		KBDCHBJOCDO kBDCHBJOCDO = default;
		kBDCHBJOCDO.clientStageSide = Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
		foreach (DGBHFPIMCAC item in list)
		{
			if (POHBGOCHHOP(item, true, ref kBDCHBJOCDO) && item.GNMPEMELNBJ.HAELFPMPAFO != 0)
			{
				GODBDPCIMGN = PJLBEMJEBEL.EnemyMagicField;
				break;
			}
		}
		foreach (DGBHFPIMCAC item2 in list)
		{
			if (POHBGOCHHOP(item2, false, ref kBDCHBJOCDO))
			{
				LJDMKEIMDCM lJDMKEIMDCM = item2.GNMPEMELNBJ;
				if (lJDMKEIMDCM.KGJOHEDLFPN == 1)
				{
					GODBDPCIMGN = PJLBEMJEBEL.FriendMagicField;
					break;
				}
				if (lJDMKEIMDCM.KGJOHEDLFPN == 2)
				{
					GODBDPCIMGN = PJLBEMJEBEL.EnemyMagicField;
					break;
				}
			}
		}
		global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.ReleaseGlobal(list);
	}

	public void GCOIBHGFMOC()
	{
		if (JHCEICKGPPH != null)
		{
			JHCEICKGPPH.GCOIBHGFMOC();
		}
		JHCEICKGPPH = null;
		if (HKHNLOMKDMN == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.AEFDHAGGANH(HKHNLOMKDMN);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
		}
		HKHNLOMKDMN = null;
		LLMDEDJFAED = null;
		HLONCDAPKEE = null;
	}

	[CompilerGenerated]
	internal static bool POHBGOCHHOP(DGBHFPIMCAC LPKOOABGPFF, bool CPFHIEMNEPP, ref KBDCHBJOCDO P_2)
	{
		if (LPKOOABGPFF.FNPEKDGCHHJ)
		{
			return false;
		}
		LJDMKEIMDCM lJDMKEIMDCM = LPKOOABGPFF.GNMPEMELNBJ;
		if (lJDMKEIMDCM == null)
		{
			return false;
		}
		if (lJDMKEIMDCM.IDIIIOHBNDB == 0)
		{
			return false;
		}
		return (FEIGEFKHBMM.GIDOKNDIBFL(LPKOOABGPFF.HPMLIOLJFFH) & P_2.clientStageSide) == P_2.clientStageSide == CPFHIEMNEPP;
	}

	public void NALMLFBHNBK()
	{
		if (JHCEICKGPPH != null)
		{
			JHCEICKGPPH.NALMLFBHNBK();
		}
		LLMDEDJFAED = null;
	}

	public object Clone()
	{
		OPDBIAMPNLO oPDBIAMPNLO = new OPDBIAMPNLO();
		oPDBIAMPNLO.LPGHBBNLIFA(CBJNHMPKKCN);
		return oPDBIAMPNLO;
	}

	public void GHHMGPGKEBD(Transform GLBFMEOGCKC, bool LELAAMKKANP, bool CAGPDHGMGEG)
	{
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = (GameObject)Singleton<JIHMNDGPNMF>.Instance.KJCMGKJDPIF("GridSfx/CombatGrid", GLBFMEOGCKC);
		}
		Vector3 vector = LLMDEDJFAED.DNDDFBCEICN + new Vector3(0f, 0.1f, 0f);
		HKHNLOMKDMN.transform.position = vector;
		HKHNLOMKDMN.transform.localScale = MCPKBJGHOOL;
		if (JHCEICKGPPH == null)
		{
			JHCEICKGPPH = new HNDLGGLPIJP();
		}
		JHCEICKGPPH.LPGHBBNLIFA(HKHNLOMKDMN, GODBDPCIMGN, LELAAMKKANP, CAGPDHGMGEG, CBJNHMPKKCN.LAOCGMKBLHG, vector);
		JHCEICKGPPH.EFDJMJEPBCF = KLGBCMBGJKB;
		JHCEICKGPPH.FPNPPHIPMGF(ECACABAAFDJ: true);
	}

	public void CKJMPBMDOBD(Transform GLBFMEOGCKC)
	{
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = (GameObject)Singleton<JIHMNDGPNMF>.Instance.KJCMGKJDPIF("GridSfx/CombatGrid", GLBFMEOGCKC);
			HKHNLOMKDMN.SetActive(value: false);
		}
	}

	public Material OANOGMJOJMG()
	{
		if (JHCEICKGPPH != null)
		{
			return JHCEICKGPPH.OANOGMJOJMG();
		}
		return null;
	}

	public OPDBIAMPNLO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
