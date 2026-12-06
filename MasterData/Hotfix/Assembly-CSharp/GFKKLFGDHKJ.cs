using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFKKLFGDHKJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class FLPDHKBOBJM
	{
		public GFKKLFGDHKJ _003C_003E4__this;

		public Action<AKBJJOPGJOK.AGEPFBEOGBL> updateRefresh;

		internal void JEECKANEBDE(object go)
		{
			BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
			if (bAKBBBODGCM == null)
			{
				LoggerHelper.Error("[UpdateCountDownTime] pvpMatchInfo is null!");
				return;
			}
			uint fBHLJBJPJOP = bAKBBBODGCM.FBHLJBJPJOP;
			if (fBHLJBJPJOP >= LKPKEOCIFAI.HJEOEEHIBHG.KCNJFFLPPHB)
			{
				updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.AllFree);
				_003C_003E4__this.DHIAAJDBJLA();
			}
			else if (fBHLJBJPJOP == 0)
			{
				updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.NoFree);
			}
			else
			{
				updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.HasFree);
			}
		}

		internal void ACHNDPMEFFI(AKBJJOPGJOK.AGEPFBEOGBL refreshState)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(_003C_003E4__this.OJDLNJKGLLL, refreshState == AKBJJOPGJOK.AGEPFBEOGBL.AllFree || refreshState == AKBJJOPGJOK.AGEPFBEOGBL.HasFree);
			HNPDKPBBNJF.BOCNBCKMHOI(_003C_003E4__this.OFGHFKALHKF, refreshState == AKBJJOPGJOK.AGEPFBEOGBL.NoFree);
			HNPDKPBBNJF.BOCNBCKMHOI(_003C_003E4__this.AEAEMNGPIFA, refreshState != AKBJJOPGJOK.AGEPFBEOGBL.AllFree);
			uint num = LKPKEOCIFAI.HJEOEEHIBHG.GPBDKEKICPB;
			BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
			if (bAKBBBODGCM == null)
			{
				LoggerHelper.Error("[UpdateCountDownTime] pvpMatchInfo is null!");
				return;
			}
			_003C_003E4__this.OJDLNJKGLLL.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(60013)} {bAKBBBODGCM.FBHLJBJPJOP}/{LKPKEOCIFAI.HJEOEEHIBHG.KCNJFFLPPHB}";
			_003C_003E4__this.EHJJHDDOCPM.text = $"{num}";
			_003C_003E4__this.EHJJHDDOCPM.color = ((Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u) < num) ? OGHFECDKBND.PKGCJACBLPD : OGHFECDKBND.AJGLLNPBLFN);
			if (refreshState != AKBJJOPGJOK.AGEPFBEOGBL.AllFree)
			{
				long num2 = bAKBBBODGCM.EOCHAFELIPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num2 > 0)
				{
					_003C_003E4__this.AEAEMNGPIFA.text = MHCKECCEIAH.ELMDPFFCAJH(num2) + HOMJKCMHFCE.OEFJKLGKDEC(120023);
				}
				else
				{
					_003C_003E4__this.AEAEMNGPIFA.text = MHCKECCEIAH.ELMDPFFCAJH(0f) + HOMJKCMHFCE.OEFJKLGKDEC(120023);
					bAKBBBODGCM.LJGJMGCPGCG();
					_003C_003E4__this.FCFPOEDBJBM();
				}
			}
			_003C_003E4__this.EPLOHABFLLP();
		}

		public FLPDHKBOBJM()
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

	private bool JHEEFBEDFBN = true;

	private bool NFLFKMMHGFE;

	private bool AKDCDBBMJIM;

	private AJKNCHEJGEA POMJAFHMFNI;

	private long MAKKLLBOEPG;

	private AJKNCHEJGEA AIADBBKIPIO;

	private bool KIPNKDLIONI;

	private bool IACDKEDCDKC;

	private AJKNCHEJGEA FIEAHECHBOJ;

	private uint KBJFHBOPDOC;

	private AJKNCHEJGEA DPJLLDGCNLP;

	private Text LGDNHIGLBJC;

	private UITemplate FNJCKHAJMCD;

	private uint INLBDGOOIAL;

	private AJKNCHEJGEA PMPINNAAJJC;

	private string AGLGCOMINCM = string.Empty;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EHJJHDDOCPM;

	private Text AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Button OMBLGEKENFA;

	private Button LDCNPBDAFHA;

	private ScrollListChild OLKFKLLECGD;

	private RectTransform OFGHFKALHKF;

	private RectTransform JLMJABOGPAE;

	private Image GCLAMIDCKEG;

	private ScrollListChild APDELJLGFOP;

	private RectTransform PGBNCNMOOAG;

	private RectTransform GMJGMENDLDL;

	private RectTransform HCCCMKBBEIF;

	private RectTransform LGHFKPGBAFC;

	private Text CNABCGOLNKK;

	private GFButton BNMCHNNHJDE;

	private Text OJDLNJKGLLL;

	private Animator KNLOEPNJDIK;

	private GrabScreen MGHEEDMCHNN;

	private RectTransform FADLIAOMDFA;

	private void KLGOKMANFMP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CMGAGHBADBM();
	}

	private void GMPOAHBKOKA(GameObject PJIBLJBPEAO)
	{
		if (IACDKEDCDKC || !JHEEFBEDFBN)
		{
			return;
		}
		BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
		if (bAKBBBODGCM == null)
		{
			return;
		}
		JHEEFBEDFBN = false;
		uint fBHLJBJPJOP = bAKBBBODGCM.FBHLJBJPJOP;
		uint num = LKPKEOCIFAI.HJEOEEHIBHG.GPBDKEKICPB;
		if (fBHLJBJPJOP == 0)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(1L);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(201, dataById.LOFOELMBDBM.EFBNCCHMFCE, num);
			if (Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u) < num)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(108059, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				return;
			}
			MessageBox.FJCKNDEFDKB(fCMKJABEDAA, (object BPHHALPPCME) =>
			{
				Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: true, () =>
				{
					JHEEFBEDFBN = true;
				});
			}, (object BPHHALPPCME) =>
			{
				JHEEFBEDFBN = true;
			});
		}
		else
		{
			NOHBEMBBDBO();
			Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: false, () =>
			{
				JHEEFBEDFBN = true;
			});
		}
	}

	private void EPLOHABFLLP()
	{
		if (!(LGDNHIGLBJC == null))
		{
			if (IACDKEDCDKC && INLBDGOOIAL >= 0)
			{
				LGDNHIGLBJC.text = $"{INLBDGOOIAL}{HOMJKCMHFCE.OEFJKLGKDEC(50)}";
				INLBDGOOIAL--;
			}
			else
			{
				INLBDGOOIAL = 0u;
				LGDNHIGLBJC.text = AGLGCOMINCM;
			}
		}
	}

	[CompilerGenerated]
	private void PBELEOCPBIO(object PJIBLJBPEAO)
	{
		MAKKLLBOEPG--;
		if (MAKKLLBOEPG <= 0)
		{
			if (POMJAFHMFNI != null)
			{
				POMJAFHMFNI.OFCHJEBIIKP();
				POMJAFHMFNI = null;
			}
			DLCNPABAFMP();
		}
	}

	[CompilerGenerated]
	private void HNGDBGPHGHJ(object BPHHALPPCME)
	{
		Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: true, () =>
		{
			JHEEFBEDFBN = true;
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CLHHJIBBKCM();
		NFLFKMMHGFE = !Singleton<IPEDFCLPJCD>.Instance.PFMNDNAEFAH;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (NFLFKMMHGFE)
		{
			DLCNPABAFMP();
			return;
		}
		if (!Singleton<IPEDFCLPJCD>.Instance.AOHJJAPNLAD)
		{
			Singleton<IPEDFCLPJCD>.Instance.PCCIIENIGPA();
		}
		else
		{
			CMGAGHBADBM();
		}
		IMIGOFNPDKE();
		EPKMIGLGJPG();
		Singleton<AccountNetCmdHandler>.Instance.LGKODDCCNKH(AccountNetCmdHandler.GAOFFMFLDNB.PVP);
	}

	private void IHFIENHAHKM(uint KOKKEMABOMA, int PCGGPJCJDNJ)
	{
		if (Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(KOKKEMABOMA) < PCGGPJCJDNJ)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108059), dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
		}
		else
		{
			Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: true, null);
		}
	}

	private void CLHHJIBBKCM()
	{
		if (Singleton<IPEDFCLPJCD>.Instance.CJCGGAPONAF())
		{
			Singleton<IPEDFCLPJCD>.Instance.BMDHGJDOGKL(FAEBCMAKKCJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(OLKFKLLECGD, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(OLKFKLLECGD, ECACABAAFDJ: true);
		}
	}

	private void GDBFKAADLNB()
	{
		if (PMPINNAAJJC != null)
		{
			PMPINNAAJJC.OFCHJEBIIKP();
			PMPINNAAJJC = null;
		}
	}

	public void NLHMKJNIIGL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KNLOEPNJDIK.SetBool("Receive", value: false);
		KNICHJCHODK();
		CNABCGOLNKK.text = HOMJKCMHFCE.OEFJKLGKDEC(120165);
		HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(HCCCMKBBEIF.transform.parent, ECACABAAFDJ: false);
	}

	private void DHIAAJDBJLA()
	{
		if (FIEAHECHBOJ != null)
		{
			FIEAHECHBOJ.OFCHJEBIIKP();
			FIEAHECHBOJ = null;
		}
	}

	private void IMIGOFNPDKE()
	{
		MFKKJDLJJIF();
		FCFPOEDBJBM();
		BJLFKADONHF();
		KNLOEPNJDIK.SetBool("Receive", value: false);
		NLHMKJNIIGL(null);
	}

	private void NOHBEMBBDBO()
	{
		if (!(LGDNHIGLBJC == null))
		{
			IACDKEDCDKC = true;
			INLBDGOOIAL = LKPKEOCIFAI.HJEOEEHIBHG.OINGBNLHNCP;
			PMPINNAAJJC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(INLBDGOOIAL, (object PJIBLJBPEAO) =>
			{
				IACDKEDCDKC = false;
				INLBDGOOIAL = 0u;
				LGDNHIGLBJC.text = AGLGCOMINCM;
			});
		}
	}

	private void FCFPOEDBJBM()
	{
		FLPDHKBOBJM fLPDHKBOBJM = new FLPDHKBOBJM();
		fLPDHKBOBJM._003C_003E4__this = this;
		fLPDHKBOBJM.updateRefresh = (AKBJJOPGJOK.AGEPFBEOGBL refreshState) =>
		{
			HNPDKPBBNJF.BOCNBCKMHOI(fLPDHKBOBJM._003C_003E4__this.OJDLNJKGLLL, refreshState == AKBJJOPGJOK.AGEPFBEOGBL.AllFree || refreshState == AKBJJOPGJOK.AGEPFBEOGBL.HasFree);
			HNPDKPBBNJF.BOCNBCKMHOI(fLPDHKBOBJM._003C_003E4__this.OFGHFKALHKF, refreshState == AKBJJOPGJOK.AGEPFBEOGBL.NoFree);
			HNPDKPBBNJF.BOCNBCKMHOI(fLPDHKBOBJM._003C_003E4__this.AEAEMNGPIFA, refreshState != AKBJJOPGJOK.AGEPFBEOGBL.AllFree);
			uint num = LKPKEOCIFAI.HJEOEEHIBHG.GPBDKEKICPB;
			BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
			if (bAKBBBODGCM == null)
			{
				LoggerHelper.Error("[UpdateCountDownTime] pvpMatchInfo is null!");
			}
			else
			{
				fLPDHKBOBJM._003C_003E4__this.OJDLNJKGLLL.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(60013)} {bAKBBBODGCM.FBHLJBJPJOP}/{LKPKEOCIFAI.HJEOEEHIBHG.KCNJFFLPPHB}";
				fLPDHKBOBJM._003C_003E4__this.EHJJHDDOCPM.text = $"{num}";
				fLPDHKBOBJM._003C_003E4__this.EHJJHDDOCPM.color = ((Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u) < num) ? OGHFECDKBND.PKGCJACBLPD : OGHFECDKBND.AJGLLNPBLFN);
				if (refreshState != AKBJJOPGJOK.AGEPFBEOGBL.AllFree)
				{
					long num2 = bAKBBBODGCM.EOCHAFELIPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					if (num2 > 0)
					{
						fLPDHKBOBJM._003C_003E4__this.AEAEMNGPIFA.text = MHCKECCEIAH.ELMDPFFCAJH(num2) + HOMJKCMHFCE.OEFJKLGKDEC(120023);
					}
					else
					{
						fLPDHKBOBJM._003C_003E4__this.AEAEMNGPIFA.text = MHCKECCEIAH.ELMDPFFCAJH(0f) + HOMJKCMHFCE.OEFJKLGKDEC(120023);
						bAKBBBODGCM.LJGJMGCPGCG();
						fLPDHKBOBJM._003C_003E4__this.FCFPOEDBJBM();
					}
				}
				fLPDHKBOBJM._003C_003E4__this.EPLOHABFLLP();
			}
		};
		Action<object> action = (object go) =>
		{
			BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
			if (bAKBBBODGCM == null)
			{
				LoggerHelper.Error("[UpdateCountDownTime] pvpMatchInfo is null!");
			}
			else
			{
				uint fBHLJBJPJOP = bAKBBBODGCM.FBHLJBJPJOP;
				if (fBHLJBJPJOP >= LKPKEOCIFAI.HJEOEEHIBHG.KCNJFFLPPHB)
				{
					fLPDHKBOBJM.updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.AllFree);
					fLPDHKBOBJM._003C_003E4__this.DHIAAJDBJLA();
				}
				else if (fBHLJBJPJOP == 0)
				{
					fLPDHKBOBJM.updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.NoFree);
				}
				else
				{
					fLPDHKBOBJM.updateRefresh(AKBJJOPGJOK.AGEPFBEOGBL.HasFree);
				}
			}
		};
		action(null);
		DHIAAJDBJLA();
		uint jJPNBBMLPBG = LKPKEOCIFAI.HJEOEEHIBHG.DPNICDKKJBA;
		FIEAHECHBOJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, action, null, (int)jJPNBBMLPBG);
	}

	private void KNICHJCHODK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = GMPOAHBKOKA;
	}

	private void OMPFMLOLHKJ()
	{
		if (AIADBBKIPIO != null)
		{
			AIADBBKIPIO.OFCHJEBIIKP();
			AIADBBKIPIO = null;
		}
	}

	private void DLCNPABAFMP()
	{
		NFLFKMMHGFE = true;
		if (!AKDCDBBMJIM)
		{
			AKDCDBBMJIM = true;
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(120203), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DHIAAJDBJLA();
		GDBFKAADLNB();
		FEHIIDEGPHM();
		OMPFMLOLHKJ();
		AKDCDBBMJIM = false;
		ACMCHACHCNM();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1606u, KLGOKMANFMP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, NLHMKJNIIGL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, PHDBCIJIEEO);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		DHIAAJDBJLA();
		GDBFKAADLNB();
		FEHIIDEGPHM();
		OMPFMLOLHKJ();
	}

	[CompilerGenerated]
	private void KJPPLPIJKPL()
	{
		JHEEFBEDFBN = true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JHEEFBEDFBN = true;
		KIPNKDLIONI = false;
		IACDKEDCDKC = false;
		KBJFHBOPDOC = LKPKEOCIFAI.HJEOEEHIBHG.GJMNODANGGG;
		FNJCKHAJMCD = LDCNPBDAFHA.transform.GetComponent<UITemplate>();
		if (FNJCKHAJMCD == null || FNJCKHAJMCD.Texts.Length == 0)
		{
			LoggerHelper.Error("[OnInit] mBtn_Refresh miss component UITemplate!");
			return;
		}
		LGDNHIGLBJC = FNJCKHAJMCD.Texts[0];
		INLBDGOOIAL = LKPKEOCIFAI.HJEOEEHIBHG.GJMNODANGGG;
		AGLGCOMINCM = HOMJKCMHFCE.OEFJKLGKDEC(901057);
		Singleton<MessageSystemEx>.Instance.AddListener(1606u, KLGOKMANFMP);
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, NLHMKJNIIGL);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, PHDBCIJIEEO);
		if (LDCNPBDAFHA != null)
		{
			Transform transform = LDCNPBDAFHA.transform.Find("Root/GrpText/BtnKey_PS");
			if (transform != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, LDCNPBDAFHA, transform.GetComponent<RectTransform>());
			}
		}
	}

	private void CMGAGHBADBM(bool GGPDOJHOJNA = true)
	{
		_ = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
		LoggerHelper.Info("this.isAllComplete =============" + KIPNKDLIONI);
		if (!GGPDOJHOJNA)
		{
			if (KIPNKDLIONI)
			{
				PDOCNHDPILG.LKIEPGNONHF(HOMJKCMHFCE.OEFJKLGKDEC(120059));
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(901060));
			}
		}
		KIPNKDLIONI = false;
		CLHHJIBBKCM();
		HEOGMHCMIDN();
		FCFPOEDBJBM();
	}

	private void HEOGMHCMIDN()
	{
		BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
		if (bAKBBBODGCM == null)
		{
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(JLMJABOGPAE, ECACABAAFDJ: true);
		EJPGKPFOGBN[] dCMLOCOKJAC = bAKBBBODGCM.DCMLOCOKJAC;
		if (dCMLOCOKJAC == null)
		{
			return;
		}
		RectTransform component = APDELJLGFOP.GetComponent<RectTransform>();
		for (int i = 0; i < dCMLOCOKJAC.Length; i++)
		{
			GameObject gameObject = null;
			if (i < component.childCount)
			{
				gameObject = component.GetChild(i).gameObject;
			}
			EJPGKPFOGBN dMLAAAJAFLL = dCMLOCOKJAC[i];
			GBBKJNOOGGE gBBKJNOOGGE = new GBBKJNOOGGE(gameObject?.transform, component.transform);
			gBBKJNOOGGE.PKBKGFGNFBL(dMLAAAJAFLL, AKBJJOPGJOK.DBLCICNOKPI.Challenge, i + 1);
			int pLEIOACGPIF = AKBJJOPGJOK.DEBDOJCNKLP(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, i);
			gBBKJNOOGGE.MFKIADIGBEN(pLEIOACGPIF);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
	}

	[CompilerGenerated]
	private void NHJNHKFKIHE(object PJIBLJBPEAO)
	{
		IACDKEDCDKC = false;
		INLBDGOOIAL = 0u;
		LGDNHIGLBJC.text = AGLGCOMINCM;
	}

	private void BJLFKADONHF()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(FADLIAOMDFA, ECACABAAFDJ: false);
	}

	[CompilerGenerated]
	private void OEAHJHMGGGB(object BPHHALPPCME)
	{
		JHEEFBEDFBN = true;
	}

	private void EPKMIGLGJPG()
	{
		ACMCHACHCNM();
		MAKKLLBOEPG = Singleton<IPEDFCLPJCD>.Instance.LJNDBIKCIFK;
		int jJPNBBMLPBG = (int)MAKKLLBOEPG + 1;
		if (MAKKLLBOEPG <= 0)
		{
			DLCNPABAFMP();
			return;
		}
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object PJIBLJBPEAO) =>
		{
			MAKKLLBOEPG--;
			if (MAKKLLBOEPG <= 0)
			{
				if (POMJAFHMFNI != null)
				{
					POMJAFHMFNI.OFCHJEBIIKP();
					POMJAFHMFNI = null;
				}
				DLCNPABAFMP();
			}
		}, null, jJPNBBMLPBG);
	}

	public GFKKLFGDHKJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Refresh");
		OLKFKLLECGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrp_List");
		OFGHFKALHKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostNum");
		JLMJABOGPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefresh");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
		PGBNCNMOOAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Effect");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LGHFKPGBAFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostNum");
		CNABCGOLNKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Victories");
		BNMCHNNHJDE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RewardItem");
		OJDLNJKGLLL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FreeTimes");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MGHEEDMCHNN = EBPOFLJGDIC.GMBACJEEACH<GrabScreen>("mGrabScreen_Root");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DHIAAJDBJLA();
		GDBFKAADLNB();
		FEHIIDEGPHM();
		OMPFMLOLHKJ();
	}

	private void ACMCHACHCNM()
	{
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	private void MFKKJDLJJIF()
	{
		BAKBBBODGCM bAKBBBODGCM = Singleton<IPEDFCLPJCD>.Instance.BAKBBBODGCM;
		if (bAKBBBODGCM == null)
		{
			Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: false, null);
			return;
		}
		OMPFMLOLHKJ();
		if (bAKBBBODGCM.OCHDENMMBOI)
		{
			KIPNKDLIONI = true;
			AIADBBKIPIO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object go) =>
			{
				Singleton<IPEDFCLPJCD>.Instance.HALKKIJECLP(HLCKFMHLOPI: false, null);
			});
		}
	}

	private void PHDBCIJIEEO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JHEEFBEDFBN = false;
	}

	private void FEHIIDEGPHM()
	{
		if (DPJLLDGCNLP != null)
		{
			DPJLLDGCNLP.OFCHJEBIIKP();
			DPJLLDGCNLP = null;
		}
	}

	[CompilerGenerated]
	private void KGJFEFHAFAG()
	{
		JHEEFBEDFBN = true;
	}
}
