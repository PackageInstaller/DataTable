using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class ANNFAKKJOJF : KBEABDFFONN
{
	protected override bool DIBDPOJGHNN(object LCHDHKPOFMB = null)
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			return false;
		}
		PIHGHGCMMEA = (KKLFNLOPMHB)LCHDHKPOFMB;
		Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.Clear();
		Singleton<OGNDAJIEOHA>.Instance.BIGBPEDOMMO = 0;
		KLGJDINICIK.PEILKMPKEOI(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE, PIHGHGCMMEA.FCEENHGHECC, Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL);
		Singleton<OGNDAJIEOHA>.Instance.MOIGGPHCFAL();
		if (Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.Count > 0)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.CHIFNAOACJL.get_Item(0);
			PIHGHGCMMEA.GJICFGOCPED(gEDOJPFMCMG);
			OBOONDNMPED<AIJNGPKJGMO>(PIHGHGCMMEA);
			Singleton<MessageSystemEx>.Instance.SendMessage(221003u, gEDOJPFMCMG, gEDOJPFMCMG);
			return true;
		}
		return false;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		OBLFJLMNIND(ABMFGNDBCDL.CameraBtn, ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.BossNameplate, ABMFGNDBCDL.SkillRelease, ABMFGNDBCDL.PlayerSkillList, ABMFGNDBCDL.StageStepList, ABMFGNDBCDL.RoundCount, ABMFGNDBCDL.CountDown, ABMFGNDBCDL.AffixBuff, ABMFGNDBCDL.Score, ABMFGNDBCDL.SubStage, ABMFGNDBCDL.InSkillSubStageItem);
		OGAHJJLDFAI.GHJINGEHKHC.FKFINAJFBPH(PIHGHGCMMEA);
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		bACPBJAAMDE.IPKFIHBCGGK();
		GEDOJPFMCMG iOJPEFJHEJM = IMGJCKONECM.JONCJHGAKLE;
		if ((PIHGHGCMMEA.FCEENHGHECC.OHJJNCNJCCN.PIDPCOGGPBA & 0x10) != 0)
		{
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.SkillAOEGridRange, DKEGFJLECIO.IDBJNDCKLAA(iOJPEFJHEJM, PIHGHGCMMEA.FCEENHGHECC, HNJIBCAJCLP: false, AMOOLJBNHJH: false, null, PIHGHGCMMEA));
		}
		else
		{
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.SkillGridRange, DKEGFJLECIO.IDBJNDCKLAA(iOJPEFJHEJM, PIHGHGCMMEA.FCEENHGHECC, HNJIBCAJCLP: false, AMOOLJBNHJH: false, null, PIHGHGCMMEA));
		}
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalPrepareMove, DKEGFJLECIO.JONCJHGAKLE());
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.OnlyBuffPanel, DKEGFJLECIO.FKAABAFBDPM(PIHGHGCMMEA.FCEENHGHECC, PIHGHGCMMEA.OHCKHPODKIN));
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.EnemyUnattackable, DKEGFJLECIO.MFJCFGNIAJJ(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.EnemyUnattackable, DKEGFJLECIO.LFFCOACJFEC(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.FlyUnit, DKEGFJLECIO.LKGOIGGMOKO(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.BDPEEKGNCAP();
		bACPBJAAMDE.KGLBMNBHBCE();
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.Normal, DKEGFJLECIO.MMBIELECOEG(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.UnattackLine, DKEGFJLECIO.DBBHCOPFNKP(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.Ally, DKEGFJLECIO.LFFCOACJFEC(PIHGHGCMMEA.FCEENHGHECC));
		bACPBJAAMDE.FOCODIFONDK();
		OGAHJJLDFAI.MKJLPLIHIKD(1f);
		List<GLKMFDJKPKJ> list = new List<GLKMFDJKPKJ>();
		List<uint> pBCHMNKIHKK = new List<uint>();
		List<NCNLJOAEJGK> lBLOFDOCNMI = new List<NCNLJOAEJGK>();
		if (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE == null)
		{
			return;
		}
		DKEGFJLECIO.MMBIELECOEG(PIHGHGCMMEA.FCEENHGHECC).HKKOALHFELP(list, pBCHMNKIHKK, lBLOFDOCNMI);
		foreach (GLKMFDJKPKJ item in list)
		{
			KJJGJOKJEMG pAPJDGEPNMB = NLBEPDOOAID.HGMNMKINKCG(item.HLONCDAPKEE);
			OGAHJJLDFAI.LBHGLHODKDM(PIHGHGCMMEA.FCEENHGHECC, new HBLOAPNMMHD(item.HLONCDAPKEE.GPNEDNDNELJ, pAPJDGEPNMB), IDAKKLENHKI: false, CKLHJKFFPED: true);
		}
		OGAHJJLDFAI.IGHCBNJGGLN(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.GPNEDNDNELJ);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		Singleton<BACPBJAAMDE>.Instance.KGLBMNBHBCE();
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		OGAHJJLDFAI.EJBPJGBPKNC();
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

	protected override bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.EJPFDKHOJBE)
		{
			GEDOJPFMCMG gEDOJPFMCMG = HLPDILGKDHA(PIHGHGCMMEA.FCEENHGHECC, CDNBFBNDOAL);
			if (gEDOJPFMCMG != null)
			{
				IMGJCKONECM.MPENGFBMNJI = gEDOJPFMCMG;
				PIHGHGCMMEA.GJICFGOCPED(gEDOJPFMCMG);
				if (!ODGDGFLMIBA())
				{
					bool flag = LKPKEOCIFAI.CAHFMCNKGKL.MFOGHPKDPPN;
					if ((DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance && PIHGHGCMMEA.FCEENHGHECC.OHJJNCNJCCN.IDICMKIKCGB == 1) & flag)
					{
						OBOONDNMPED<NFFHCJLDBBI>(PIHGHGCMMEA);
					}
					else
					{
						OBOONDNMPED<AIJNGPKJGMO>(PIHGHGCMMEA);
					}
				}
				return true;
			}
		}
		return base.ENKPPBOPDPI(CDNBFBNDOAL, CBGFDCIAHJH);
	}

	public unsafe ANNFAKKJOJF()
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
