using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KMELNOMNFAO : KBEABDFFONN
{
	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	protected override void EBFLBBEJIMH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xF7*/;
	}

	protected override bool DIBDPOJGHNN(object LCHDHKPOFMB = null)
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			return false;
		}
		PIHGHGCMMEA = (KKLFNLOPMHB)LCHDHKPOFMB;
		Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.Clear();
		Singleton<OGNDAJIEOHA>.Instance.BIGBPEDOMMO = 0;
		KLGJDINICIK.GEPMLGNKDHH(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE, PIHGHGCMMEA.FCEENHGHECC, Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL);
		Singleton<OGNDAJIEOHA>.Instance.MOIGGPHCFAL();
		if (Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.Count > 0)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.get_Item(0);
			PIHGHGCMMEA.GJICFGOCPED(gEDOJPFMCMG);
			OBOONDNMPED<ODJNKBAKGJM>(PIHGHGCMMEA);
			Singleton<MessageSystemEx>.Instance.SendMessage(221003u, gEDOJPFMCMG, gEDOJPFMCMG);
			return true;
		}
		return false;
	}

	protected override bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		GEDOJPFMCMG gEDOJPFMCMG = IDGHBMPFMMN(CDNBFBNDOAL);
		if (gEDOJPFMCMG == null && Singleton<INKLJKHHPFJ>.Instance != null && Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null)
		{
			gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.BMOHNLOHOBM());
		}
		if (gEDOJPFMCMG != null && FEIGEFKHBMM.KNHLHBEEDKK(gEDOJPFMCMG.HPMLIOLJFFH, IMGJCKONECM.JONCJHGAKLE.HPMLIOLJFFH) && FKMFKJHEBJL.PIECOLKJIJA(IMGJCKONECM.JONCJHGAKLE, gEDOJPFMCMG, IIGNFPLPFGL(IMGJCKONECM.JONCJHGAKLE), PIHGHGCMMEA.FCEENHGHECC))
		{
			if (FCAIJKDEKHF.MCFMKKCDEAN && gEDOJPFMCMG.OHAAPMNAEPF)
			{
				PDOCNHDPILG.CBBIHBMBHCF(HOMJKCMHFCE.OEFJKLGKDEC(80330));
				return true;
			}
			CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG, PIHHLFFNOCK.BattleSound);
			PIHGHGCMMEA.GJICFGOCPED(gEDOJPFMCMG);
			IMGJCKONECM.MPENGFBMNJI = gEDOJPFMCMG;
			if (!ODGDGFLMIBA())
			{
				OBOONDNMPED<ODJNKBAKGJM>(PIHGHGCMMEA);
			}
			return true;
		}
		return base.ENKPPBOPDPI(CDNBFBNDOAL, CBGFDCIAHJH);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		OBLFJLMNIND(ABMFGNDBCDL.CameraBtn, ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.SkillRelease, ABMFGNDBCDL.PlayerSkillList, ABMFGNDBCDL.StageStepList, ABMFGNDBCDL.RoundCount, ABMFGNDBCDL.CountDown, ABMFGNDBCDL.AffixBuff, ABMFGNDBCDL.BossNameplate, ABMFGNDBCDL.Score, ABMFGNDBCDL.SubStage, ABMFGNDBCDL.InSkillSubStageItem);
		OGAHJJLDFAI.GHJINGEHKHC.FKFINAJFBPH(PIHGHGCMMEA);
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(PIHGHGCMMEA.OHCKHPODKIN.GPNEDNDNELJ);
		bACPBJAAMDE.IPKFIHBCGGK();
		GEDOJPFMCMG iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		HKGPJAKNMDP hKGPJAKNMDP = PIHGHGCMMEA.FCEENHGHECC;
		if ((hKGPJAKNMDP.OHJJNCNJCCN.PIDPCOGGPBA & 0x10) != 0)
		{
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.SkillAOEGridRange, DKEGFJLECIO.IDBJNDCKLAA(iOJPEFJHEJM, hKGPJAKNMDP, HNJIBCAJCLP: false, AMOOLJBNHJH: false, null, PIHGHGCMMEA));
		}
		else
		{
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.SkillGridRange, DKEGFJLECIO.IDBJNDCKLAA(iOJPEFJHEJM, hKGPJAKNMDP, HNJIBCAJCLP: false, AMOOLJBNHJH: false, null, PIHGHGCMMEA));
		}
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalPrepareMove, DKEGFJLECIO.JONCJHGAKLE());
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalUnselected, DKEGFJLECIO.MNDFGOLKBNO());
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalUnselected, DKEGFJLECIO.HIPMAIDPKOC(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI));
		if (gEDOJPFMCMG != null)
		{
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.HealingSelected, DKEGFJLECIO.HIPMAIDPKOC(gEDOJPFMCMG));
		}
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.HealingFriendly, DKEGFJLECIO.LFFCOACJFEC(hKGPJAKNMDP));
		bACPBJAAMDE.BDPEEKGNCAP();
		bACPBJAAMDE.KGLBMNBHBCE();
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.Ally, DKEGFJLECIO.LFFCOACJFEC(hKGPJAKNMDP));
		if (gEDOJPFMCMG != null)
		{
			bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AllyHighlight, DKEGFJLECIO.HIPMAIDPKOC(gEDOJPFMCMG));
		}
		bACPBJAAMDE.FOCODIFONDK();
	}

	public unsafe KMELNOMNFAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	private HCMEGELGGDA MDCGOMFKGBI(List<HCMEGELGGDA> KIHGHGCCPAB)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error near IL_0007: Invalid field token*/;
		}
		/*Error near IL_0061: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected unsafe override void NADJLGBDPEA()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ <= /*Error near IL_002f: Stack underflow*/)
		{
			_ = *(uint*)(nint)/*Error near IL_0030: Stack underflow*/;
			/*Error near IL_0030: Unknown opcode: 0xCC*/;
		}
		if (/*Error near IL_0070: Stack underflow*/ < /*Error near IL_0070: Stack underflow*/)
		{
			_ = /*Error near IL_0038: Stack underflow*/>> (int)/*Error near IL_0038: Stack underflow*/;
			/*Error near IL_0038: Unknown opcode: 0xF1*/;
		}
		if (/*Error near IL_0075: Stack underflow*/ <= /*Error near IL_0075: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(byte*)(nint)/*Error near IL_0076: Stack underflow*/;
		/*Error near IL_0076: Unknown opcode: 0xC0*/;
	}
}
