using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPNAHOKGJCG : HGIJGJADKDD
{
	private enum KBHKKKBPCOD
	{
		None,
		DisableInput,
		TalentActiveAnim,
		CommonReceive,
		ExtraReceive,
		RefreshView,
		FocusNextTalent,
		EnableInput,
		Finish
	}

	private uint DAMDDNBNJMP;

	private DBEHHLLLHLN PCLPBNLHPAA;

	private GEGPCMBCBBF DMLHDLOFHPA;

	private JMMJAADPBIM GCGEHEODLPB;

	private BCKOLPNNNHO HODKDDLNHMM;

	private LACJHPEEBJD IPIMAFMFBDO;

	public Animator DKAGJBFEGBC;

	private long IEONOMDICHH;

	private bool BGFIBLPAGKG;

	private bool OMOCFJIJDHP;

	private AJKNCHEJGEA JMPOJOAPAEC;

	private bool AJMNEFLMKLE;

	private AJKNCHEJGEA KDLPKNGOKGJ;

	private bool HNAPILFCCJL;

	private KBHKKKBPCOD MCGIIGOJBKH;

	private AJKNCHEJGEA LLJCNKNLIGF;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image MGMLILIPNKK;

	private Text PKJPNBFBGLP;

	private Image ABJBPKEAFPK;

	private TextFit JMCCHBGLAMG;

	private RectTransform LEIMOHEBDGD;

	private Component HKNFMHHDALN;

	private Component NKBCNNJOLJC;

	private RectTransform LJBKNAMEENH;

	private RectTransform CJGAIDDDKOO;

	private Animator KNLOEPNJDIK;

	private ScrollRect CAIECOMPLCA;

	private HorizontalLayoutGroup DKOCJHNKGMP;

	private RectTransform BFAMIGHNHJH;

	private CanvasGroup KPBFJPDCEGC;

	private GFButton JHMLABFIDEL;

	private RectTransform JDJHPIKOOJL;

	private RectTransform GEBIFKLMNLI;

	private RectTransform ACJMOIHAIAJ;

	private RectTransform KAONAEFAAJP;

	private RectTransform MBMDNOPJDFN;

	private RectTransform PFAPIFJOLMK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemIcon");
		PKJPNBFBGLP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnTips");
		ABJBPKEAFPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_RightIcon");
		JMCCHBGLAMG = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_SkillDesc");
		LEIMOHEBDGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkillDesc");
		HKNFMHHDALN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ShareProType1");
		NKBCNNJOLJC = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ShareProType2");
		LJBKNAMEENH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TreeSubPanel");
		CJGAIDDDKOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DescSubPanel");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		DKOCJHNKGMP = EBPOFLJGDIC.GMBACJEEACH<HorizontalLayoutGroup>("mLayoutGroup");
		BFAMIGHNHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SetTalent");
		KPBFJPDCEGC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		JHMLABFIDEL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ExtraReward");
		JDJHPIKOOJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TalentSet");
		GEBIFKLMNLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSHome");
		ACJMOIHAIAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSDescription");
		KAONAEFAAJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSBack");
		MBMDNOPJDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSDetail");
		PFAPIFJOLMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraRewardPSHint");
	}

	[CompilerGenerated]
	private void KPMNAIGIBKH(AOMBBHDCADF LIIAEDJDEMG)
	{
		JHLCHFDPPJE(LIIAEDJDEMG);
	}

	public void CNDHHKFFOGA()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrTalentExtraRewardDialog, new object[1] { DAMDDNBNJMP });
	}

	private void EEILNMOLAJB()
	{
		PCLPBNLHPAA?.OPGONBCICFD();
		DMLHDLOFHPA?.OOBMAFNFHCM();
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
		GCGEHEODLPB?.PKBKGFGNFBL((int)DAMDDNBNJMP);
		HODKDDLNHMM?.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void NNKHAOFNKMM()
	{
		LKDFHPMCECM();
	}

	private void AIOIINEGKBB()
	{
		PCLPBNLHPAA = new DBEHHLLLHLN(LJBKNAMEENH, this);
		PCLPBNLHPAA?.IDODJAGIGHL((AOMBBHDCADF LIIAEDJDEMG) =>
		{
			JHLCHFDPPJE(LIIAEDJDEMG);
		});
		PCLPBNLHPAA?.NPJMIFBMCIO(() =>
		{
			DLCJGIFGKPC();
		});
		PCLPBNLHPAA?.CHGEENBIAAB(() =>
		{
			LKDFHPMCECM();
		});
		PCLPBNLHPAA?.HFHFJOKDNIM(() =>
		{
			GIKLBEPNAFI();
		});
		PCLPBNLHPAA?.JOODALPIKEP(() =>
		{
			MEBHHHNMJON();
		});
		PCLPBNLHPAA?.FCHGPGONDMM(KGLHBNLBMMA: true);
		DMLHDLOFHPA = new GEGPCMBCBBF(CJGAIDDDKOO, this);
		DMLHDLOFHPA?.FCHGPGONDMM(KGLHBNLBMMA: false);
		GCGEHEODLPB = new JMMJAADPBIM(BFAMIGHNHJH, this);
		GCGEHEODLPB?.KFEHMMKEJLO(BEGBCDBKMME);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, GCGEHEODLPB.IGPGPFPFPKL(), GCGEHEODLPB.JKCDLFAMGCJ());
		HODKDDLNHMM = new BCKOLPNNNHO(JHMLABFIDEL.transform.parent);
		HODKDDLNHMM?.KFEHMMKEJLO(() =>
		{
			CNDHHKFFOGA();
		});
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, JHMLABFIDEL.transform, PFAPIFJOLMK);
	}

	[CompilerGenerated]
	private void EKAHNKMHIPF()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE5*/;
	}

	[CompilerGenerated]
	private void LJBGNMMPCLJ(object BPHHALPPCME)
	{
		AMPEDGPGMEO();
	}

	[CompilerGenerated]
	private void NEDEBDFNJDK()
	{
		MEBHHHNMJON();
	}

	public override void IMMBAAMFMKB()
	{
		BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Base);
		PCLPBNLHPAA?.IMMBAAMFMKB();
		BarrackHelper.JPDJAOLLJPE.MODICEEOPPK();
		BarrackHelper.JPDJAOLLJPE.CNMIIGPMJFL();
	}

	public override void FALCDMCOLAO(bool NOIAGHPCDMI = false)
	{
		if (JMPOJOAPAEC != null)
		{
			JMPOJOAPAEC.OFCHJEBIIKP();
			JMPOJOAPAEC = null;
		}
		if (LLJCNKNLIGF != null)
		{
			LLJCNKNLIGF.OFCHJEBIIKP();
			LLJCNKNLIGF = null;
		}
		if (KDLPKNGOKGJ != null)
		{
			KDLPKNGOKGJ.OFCHJEBIIKP();
			KDLPKNGOKGJ = null;
			AJMNEFLMKLE = false;
		}
		IEONOMDICHH = 0L;
		DAMDDNBNJMP = 0u;
	}

	public void BOLAMGINEOB()
	{
		PCLPBNLHPAA?.KMAAHGAMMAA();
		Singleton<IPOOJMGOLIE>.Instance.OJOPMKHOMGL(DAMDDNBNJMP, POAAELKFHKN: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
	}

	[CompilerGenerated]
	private void KOHFMGJELCF()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE5*/;
	}

	[CompilerGenerated]
	private void ECINDOEHOBC(object BPHHALPPCME)
	{
		AJMNEFLMKLE = false;
		if (HNAPILFCCJL)
		{
			PEFPIKNIMCM();
		}
	}

	public override void FCHGPGONDMM(bool HAMJCPFIONN)
	{
		OMOCFJIJDHP = HAMJCPFIONN;
		if (HAMJCPFIONN)
		{
			KPBFJPDCEGC.alpha = 1f;
			KPBFJPDCEGC.blocksRaycasts = true;
		}
		else
		{
			KPBFJPDCEGC.alpha = 0f;
			KPBFJPDCEGC.blocksRaycasts = false;
		}
	}

	public override void CBNHIAGIGNK(bool NOIAGHPCDMI = false)
	{
		EBPOFLJGDIC.IJHDOHIDJAF(IIOABMACGMK);
		Singleton<IPOOJMGOLIE>.Instance.OJOPMKHOMGL(DAMDDNBNJMP, POAAELKFHKN: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
		double num = KNLOEPNJDIK.JKJOPJLNFIP("FadeOut");
		if (PCLPBNLHPAA != null)
		{
			PCLPBNLHPAA?.CBNHIAGIGNK();
		}
		if (DMLHDLOFHPA != null)
		{
			DMLHDLOFHPA?.CBNHIAGIGNK();
		}
		if (JMPOJOAPAEC != null)
		{
			JMPOJOAPAEC.OFCHJEBIIKP();
			JMPOJOAPAEC = null;
		}
		JMPOJOAPAEC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)num, (object BPHHALPPCME) =>
		{
			IAADGMJOODK();
		});
	}

	private void LOJPAGKLLDN()
	{
		if (Singleton<IPOOJMGOLIE>.Instance.PICNKOGKPLE(DAMDDNBNJMP, IEONOMDICHH).NLCEOGLCJCH == IPOOJMGOLIE.ECFNDFJPPAE.CBGHDAKDNPF.PrivateTalentKey)
		{
			DGKGGJCCNMH dGKGGJCCNMH = Singleton<IPOOJMGOLIE>.Instance.KGNNIJPIBCB(DAMDDNBNJMP);
			if (dGKGGJCCNMH != null)
			{
				int num = Singleton<IPOOJMGOLIE>.Instance.CHNAHKIMGIF(DAMDDNBNJMP);
				if (dGKGGJCCNMH.ACCKFBHMHNN == num)
				{
					Action action = () =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0007: Unknown opcode: 0x24*/;
					};
					OEJGAGBOBOE(NMBFAHLNFFF: false);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrTalentExtraRewardLevelUpDialog, new object[2] { DAMDDNBNJMP, action });
				}
				else
				{
					AMPEDGPGMEO();
				}
			}
			else
			{
				AMPEDGPGMEO();
			}
		}
		else
		{
			AMPEDGPGMEO();
		}
	}

	public void DLCJGIFGKPC()
	{
		DMLHDLOFHPA?.ONGEFIBJFMP();
	}

	[CompilerGenerated]
	private void LOFJKAGFCJA()
	{
		DLCJGIFGKPC();
	}

	private void AMPEDGPGMEO()
	{
		MCGIIGOJBKH++;
		if (MCGIIGOJBKH == KBHKKKBPCOD.None)
		{
			HNPDKPBBNJF.CKHGCCLDHFA("MoveNext不应该来到None状态!");
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.DisableInput)
		{
			OEJGAGBOBOE(NMBFAHLNFFF: true);
			AMPEDGPGMEO();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.TalentActiveAnim)
		{
			PCLPBNLHPAA?.ABMEGKGKCHD();
			CDIFDOAEDAL();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.CommonReceive)
		{
			PKBHIAGOEJN();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.ExtraReceive)
		{
			LOJPAGKLLDN();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.RefreshView)
		{
			EEILNMOLAJB();
			AMPEDGPGMEO();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.FocusNextTalent)
		{
			CBEBHBCFFFF();
			AMPEDGPGMEO();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.EnableInput)
		{
			OEJGAGBOBOE(NMBFAHLNFFF: false);
			AMPEDGPGMEO();
		}
		else if (MCGIIGOJBKH == KBHKKKBPCOD.Finish)
		{
			MFLPDLCBNBE();
			MCGIIGOJBKH = KBHKKKBPCOD.None;
		}
	}

	[CompilerGenerated]
	private void NBOJKGAHBIK()
	{
		CNDHHKFFOGA();
	}

	private void MEBHHHNMJON()
	{
		DMLHDLOFHPA?.FCHGPGONDMM(KGLHBNLBMMA: true);
		DMLHDLOFHPA?.KLIBKJKCJHE("FadeIn");
		DMLHDLOFHPA?.OGIOILADOLF();
	}

	[CompilerGenerated]
	private void NOLKEAOIPAG(object BPHHALPPCME)
	{
		IAADGMJOODK();
	}

	public override void LKOLLIOIEBI()
	{
		PCLPBNLHPAA?.LKOLLIOIEBI();
	}

	public override void CADMIGPKNIM()
	{
		HEIOIBOCHLK(false);
	}

	[CompilerGenerated]
	private void PADKPIEKPPA()
	{
		GIKLBEPNAFI();
	}

	public void EDPKEPDGLDJ()
	{
		PCLPBNLHPAA?.KMAAHGAMMAA();
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
	}

	public CPNAHOKGJCG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKAGJBFEGBC = KNLOEPNJDIK;
		PCLPBNLHPAA = null;
		DMLHDLOFHPA = null;
		GCGEHEODLPB = null;
		HODKDDLNHMM = null;
		AIOIINEGKBB();
		BGFIBLPAGKG = false;
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, KAONAEFAAJP, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE5*/;
		});
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Options, ACJMOIHAIAJ, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE5*/;
		});
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Touchpad, GEBIFKLMNLI, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE5*/;
		});
		if (OMOCFJIJDHP)
		{
			EBPOFLJGDIC.LOBPLAJMABN(IIOABMACGMK);
		}
		else
		{
			EBPOFLJGDIC.IJHDOHIDJAF(IIOABMACGMK);
		}
	}

	public override void HEIOIBOCHLK(bool HOMPIEKPIOP = false)
	{
		EBPOFLJGDIC.LOBPLAJMABN(IIOABMACGMK);
		FCHGPGONDMM(true);
		CPMCBPFCNGL(HOMPIEKPIOP);
		MBMGACKIFHK();
		HODKDDLNHMM?.OOBMAFNFHCM();
	}

	public override void IAADGMJOODK(bool NOIAGHPCDMI = false)
	{
		FCHGPGONDMM(false);
		if (PCLPBNLHPAA != null)
		{
			PCLPBNLHPAA?.IAADGMJOODK();
		}
		if (DMLHDLOFHPA != null)
		{
			DMLHDLOFHPA?.IAADGMJOODK();
		}
	}

	[CompilerGenerated]
	private void APLBOAGIHMI()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0x24*/;
	}

	private void CGIKHODDIML()
	{
		MCGIIGOJBKH = KBHKKKBPCOD.None;
		AMPEDGPGMEO();
	}

	[CompilerGenerated]
	private void FECMGFEKIFP()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0x24*/;
	}

	public override void LPGHBBNLIFA(EOICOPLMKAL HFFBNOLPGEK)
	{
		PCLPBNLHPAA?.CPMCBPFCNGL(BGFIBLPAGKG);
		DMLHDLOFHPA?.CPMCBPFCNGL(BGFIBLPAGKG);
		if (DAMDDNBNJMP != HFFBNOLPGEK.IHCHOJFOAAJ)
		{
			DAMDDNBNJMP = (uint)HFFBNOLPGEK.IHCHOJFOAAJ;
			PCLPBNLHPAA?.LPGHBBNLIFA(DAMDDNBNJMP);
			DMLHDLOFHPA?.LPGHBBNLIFA(DAMDDNBNJMP);
			HODKDDLNHMM?.LPGHBBNLIFA(DAMDDNBNJMP);
		}
	}

	private void CDIFDOAEDAL()
	{
		float? num = PCLPBNLHPAA?.KICFJLMHDII("Active_Fx");
		LLJCNKNLIGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num.Value, (object BPHHALPPCME) =>
		{
			AMPEDGPGMEO();
		});
	}

	public override void CGECMKLPJAO()
	{
		DMLHDLOFHPA?.OOBMAFNFHCM();
	}

	public override void HEKGDJBHLCE()
	{
		DMLHDLOFHPA?.OOBMAFNFHCM();
		PCLPBNLHPAA.HEKGDJBHLCE();
	}

	public void LKDFHPMCECM()
	{
		DMLHDLOFHPA?.BFDDPMJEHNA();
	}

	public void OEJGAGBOBOE(bool NMBFAHLNFFF)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1951u, this, NMBFAHLNFFF);
		Singleton<MessageSystemEx>.Instance.SendMessage(1952u, this, !NMBFAHLNFFF);
	}

	private bool KFAIKANGOIK(uint KOKKEMABOMA, uint KKNJLNOCKJM, Action JJKNCOLEFOO)
	{
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		List<Dictionary<string, uint>> nMADCNHILHG = new List<Dictionary<string, uint>>
		{
			new Dictionary<string, uint>
			{
				{ "ItemId", KOKKEMABOMA },
				{ "ItemNum", KKNJLNOCKJM }
			}
		};
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(JJKNCOLEFOO, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, nMADCNHILHG);
		return Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ) != null;
	}

	public override void MHEEICBDOEE()
	{
		if (PCLPBNLHPAA != null)
		{
			PCLPBNLHPAA?.MHEEICBDOEE();
		}
		if (DMLHDLOFHPA != null)
		{
			DMLHDLOFHPA?.MHEEICBDOEE();
		}
		if (GCGEHEODLPB != null)
		{
			GCGEHEODLPB?.MHEEICBDOEE();
		}
		if (HODKDDLNHMM != null)
		{
			HODKDDLNHMM?.MHEEICBDOEE(HBBIHLOGEDB: true);
		}
	}

	private void CPMCBPFCNGL(bool HOMPIEKPIOP)
	{
		BGFIBLPAGKG = HOMPIEKPIOP;
		HNPDKPBBNJF.BOCNBCKMHOI(JDJHPIKOOJL, !BGFIBLPAGKG);
	}

	private void PKBHIAGOEJN()
	{
		if (IEONOMDICHH == 0L)
		{
			AMPEDGPGMEO();
			return;
		}
		long iEONOMDICHH = IEONOMDICHH;
		MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(iEONOMDICHH);
		if (dataById == null)
		{
			AMPEDGPGMEO();
			return;
		}
		IPOOJMGOLIE.ECFNDFJPPAE.CBGHDAKDNPF cBGHDAKDNPF = (IPOOJMGOLIE.ECFNDFJPPAE.CBGHDAKDNPF)dataById.AFIBIPACKNA;
		if (cBGHDAKDNPF == IPOOJMGOLIE.ECFNDFJPPAE.CBGHDAKDNPF.PrivateTalentKey || cBGHDAKDNPF == IPOOJMGOLIE.ECFNDFJPPAE.CBGHDAKDNPF.SPTalent)
		{
			uint jJDBINEHHEK = Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(DAMDDNBNJMP, iEONOMDICHH);
			JANPHCABLFB jANPHCABLFB = Singleton<IPOOJMGOLIE>.Instance.IICGPKODGJF(iEONOMDICHH, jJDBINEHHEK);
			if (KFAIKANGOIK(jANPHCABLFB.HFECNFHCGGM, 1u, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Unknown opcode: 0x24*/;
			}))
			{
				OEJGAGBOBOE(NMBFAHLNFFF: false);
			}
		}
		else
		{
			AMPEDGPGMEO();
		}
	}

	public void EHOIFIDDDDK(long DONIJOKCEHD)
	{
		Singleton<IPOOJMGOLIE>.Instance.OJOPMKHOMGL(DAMDDNBNJMP, POAAELKFHKN: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
		IEONOMDICHH = DONIJOKCEHD;
		CGIKHODDIML();
	}

	public void JHLCHFDPPJE(AOMBBHDCADF LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG != null)
		{
			DMLHDLOFHPA?.ILGLFMHHGEM(LIIAEDJDEMG.MABJBPNMPLK(), LIIAEDJDEMG.CIILIDMFNII(), LIIAEDJDEMG.ELDHIKJAECJ(), LIIAEDJDEMG.NCJHPCFLKJP(), LIIAEDJDEMG.ABDPMACHPCG());
		}
	}

	public void IMKJEHLBPGN()
	{
		PCLPBNLHPAA?.OPGONBCICFD();
		Singleton<MessageSystemEx>.Instance.SendMessage(1950u, this);
	}

	[CompilerGenerated]
	private void LOFDEJLFKEI()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE5*/;
	}

	public void BEGBCDBKMME()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.SquadTalentEquip))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGunTalentAssemblyPanel, new object[2] { DAMDDNBNJMP, false });
		}
		else
		{
			Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29001);
		}
	}

	private void MBMGACKIFHK()
	{
		EOICOPLMKAL hFFBNOLPGEK = ((!BGFIBLPAGKG) ? Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(BarrackHelper.JNODPEICECO.AOGLCINKCFP) : Singleton<JPNCPBHPNLA>.Instance.IKJBAPAJMNH(BarrackHelper.JNODPEICECO.AOGLCINKCFP));
		LPGHBBNLIFA(hFFBNOLPGEK);
		PCLPBNLHPAA?.HEIOIBOCHLK();
		GCGEHEODLPB?.PKBKGFGNFBL((int)DAMDDNBNJMP);
		HODKDDLNHMM?.OOBMAFNFHCM();
	}

	public void GIKLBEPNAFI()
	{
		DMLHDLOFHPA?.KMFGGLPJDGJ();
	}

	public override void PEFPIKNIMCM()
	{
		if (!AJMNEFLMKLE)
		{
			HNAPILFCCJL = false;
			AJMNEFLMKLE = true;
			PCLPBNLHPAA?.IAADGMJOODK();
			DMLHDLOFHPA?.IAADGMJOODK();
			MBMGACKIFHK();
			KNLOEPNJDIK.SetTrigger("Switch");
			if (KDLPKNGOKGJ != null)
			{
				KDLPKNGOKGJ.OFCHJEBIIKP();
				KDLPKNGOKGJ = null;
			}
			KDLPKNGOKGJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				AJMNEFLMKLE = false;
				if (HNAPILFCCJL)
				{
					PEFPIKNIMCM();
				}
			});
		}
		else
		{
			HNAPILFCCJL = true;
		}
	}

	public override Animator HIPIJIIHMJH()
	{
		return KNLOEPNJDIK;
	}

	private void CBEBHBCFFFF()
	{
		PCLPBNLHPAA?.GNFEKMEHKHK();
	}

	private void MFLPDLCBNBE()
	{
		IEONOMDICHH = 0L;
	}
}
