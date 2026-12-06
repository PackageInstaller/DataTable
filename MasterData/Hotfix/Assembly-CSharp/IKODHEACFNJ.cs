using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKODHEACFNJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OGBLFLKAEIE
	{
		public KCGABDGICPG entranceData;

		public IKODHEACFNJ _003C_003E4__this;

		public OGBLFLKAEIE()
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

		internal void FHOEBBBCAEA(object data)
		{
			_003C_003E4__this.HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: false);
			MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(entranceData.FNFIJGALEAC);
			if (dataById != null && dataById.BHOIKAIOJIH != 3)
			{
				_003C_003E4__this.HDFOABMFJGM(entranceData);
			}
		}
	}

	private static readonly int PKCKAIFIAAG = Animator.StringToHash("FadeIn_0");

	private static readonly int GPOGIKPDHFG = Animator.StringToHash("FadeIn_1");

	private static readonly int BGJEJHILPBB = Animator.StringToHash("Sweep");

	private List<KCGABDGICPG> FHHEDCBOIEB = new List<KCGABDGICPG>();

	private List<KCGABDGICPG> MBEFJICPNIG = new List<KCGABDGICPG>();

	private List<GJMOCMIDCCI> BCNIFLIABAJ = new List<GJMOCMIDCCI>();

	private List<JHNFGNHEPPM> OFCJLLBIKCO = new List<JHNFGNHEPPM>();

	private List<BOGAKFGBFMC> OJADHOMAGEO = new List<BOGAKFGBFMC>();

	private bool CJGIMJDDJJN;

	private int JICLOKAALNF = -1;

	private bool LDNDHCBHKFP;

	private AJKNCHEJGEA IHKBPNKPLJO;

	private AJKNCHEJGEA EMHNILLNEAL;

	private AJKNCHEJGEA GEDAPBCPJEA;

	private AJKNCHEJGEA PEBMMEHNDEL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Animator KNLOEPNJDIK;

	private RectTransform HMFCJOEIOIM;

	private RectTransform HPDODBGIHNC;

	private RectTransform LJMBKOMHJJH;

	private RectTransform APBINKHAEAK;

	private RectTransform GJNNLHJPJIA;

	private GFButton MKBJFLACCEF;

	private RectTransform NPOKFDLBOMN;

	private RectTransform LHIEDDILJIH;

	private void HDFOABMFJGM(KCGABDGICPG LCKIJLBGJKO)
	{
		DALANANJKPD dALANANJKPD = Singleton<MGAKAMGODCN>.Instance.GGIPCNNLFNO(LCKIJLBGJKO.IHCHOJFOAAJ);
		if (dALANANJKPD != null && BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
			GKMFGCDEAEG.IGGFIDCFBBO lCHDHKPOFMB = new GKMFGCDEAEG.IGGFIDCFBBO(LCKIJLBGJKO, dataById, dALANANJKPD);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRecentActivitieDialog, lCHDHKPOFMB);
		}
	}

	private void IIINNLFLHPL()
	{
		FHHEDCBOIEB.Clear();
		MBEFJICPNIG.Clear();
		BCNIFLIABAJ.Clear();
		OJADHOMAGEO.Clear();
		OFCJLLBIKCO.Clear();
		JICLOKAALNF = -1;
		LDNDHCBHKFP = false;
	}

	protected override void FALCDMCOLAO()
	{
		CJGIMJDDJJN = true;
		MIPDGMCKCEM();
		CEEJFEFPJLO();
		NJBDCHBBJAM();
		FHKLJDPLEBH();
		LDNDHCBHKFP = false;
		OFCJLLBIKCO.ForEach((JHNFGNHEPPM item) =>
		{
			item.MHEEICBDOEE();
		});
		OFCJLLBIKCO.Clear();
		OJADHOMAGEO.ForEach((BOGAKFGBFMC item) =>
		{
			item.MHEEICBDOEE();
		});
		OJADHOMAGEO.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, NHJDJPPNEJP);
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BLPNPKFEAGG();
	}

	private void PNHBAMPNMHL()
	{
		CEEJFEFPJLO();
		IHKBPNKPLJO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!LDNDHCBHKFP)
			{
				CEEJFEFPJLO();
				OBBAHOMKLNP();
			}
		});
	}

	[CompilerGenerated]
	private void CGNJGFAJCJG(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_0003: Stack underflow*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		BLPNPKFEAGG();
	}

	[CompilerGenerated]
	private void LAJGLGJPHKA(int FBALCCPOKGO)
	{
		if (CJGIMJDDJJN)
		{
			return;
		}
		FCHGPGONDMM(KGLHBNLBMMA: true);
		if (!FBALCCPOKGO.PDGJBGCPCDD())
		{
			return;
		}
		LDNDHCBHKFP = true;
		FHHEDCBOIEB = Singleton<LCHCJLPEHJI>.Instance.PFBMKBOEJLI();
		MBEFJICPNIG = Singleton<MGAKAMGODCN>.Instance.MJIPHCNOMFE(FHHEDCBOIEB);
		JICLOKAALNF = Singleton<MGAKAMGODCN>.Instance.POILMGBGLIL(FHHEDCBOIEB);
		if (FHHEDCBOIEB == null || MBEFJICPNIG == null)
		{
			return;
		}
		HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ThemeActivity);
		if (flag)
		{
			AKHMLPDGDCG();
		}
		if (flag && FHHEDCBOIEB.Count > 0 && JICLOKAALNF != -1)
		{
			OGBLFLKAEIE CS_0024_003C_003E8__locals7 = new OGBLFLKAEIE();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.entranceData = FHHEDCBOIEB.get_Item(JICLOKAALNF);
			if (CS_0024_003C_003E8__locals7.entranceData != null && KNLOEPNJDIK != null)
			{
				int num = 1;
				KNLOEPNJDIK.SetBool(BGJEJHILPBB, value: true);
				KNLOEPNJDIK.SetTrigger(GPOGIKPDHFG);
				num = ((JICLOKAALNF != 0) ? ((int)HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "Sweep")) : ((int)HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "FadeIn_1")));
				MIPDGMCKCEM();
				EMHNILLNEAL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object data) =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: false);
					MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(CS_0024_003C_003E8__locals7.entranceData.FNFIJGALEAC);
					if (dataById != null && dataById.BHOIKAIOJIH != 3)
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.HDFOABMFJGM(CS_0024_003C_003E8__locals7.entranceData);
					}
				});
				HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				KNLOEPNJDIK?.SetTrigger(PKCKAIFIAAG);
			}
		}
		else
		{
			KNLOEPNJDIK?.SetTrigger(PKCKAIFIAAG);
		}
	}

	private void PFKEDILIBIH()
	{
		if (Singleton<FFCPJMPJBKK>.Instance.DAINLKPBGIF)
		{
			NJKEDFPFDIH.CBGJEAMDAKB();
		}
	}

	[CompilerGenerated]
	private void EJHLIKALICH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void AFOGNKGNAJI(GameObject PJIBLJBPEAO)
	{
		BMNPONFDIPF();
	}

	private void BLPNPKFEAGG()
	{
		FLKPBPFFAFL();
		AOJJHGLCNFE();
		LCIBOJIOFHP();
	}

	private void AOJJHGLCNFE()
	{
		BCNIFLIABAJ = Singleton<LCHCJLPEHJI>.Instance.ILMDMPDIOIO();
		int num = 0;
		for (int i = 0; i < BCNIFLIABAJ.Count; i++)
		{
			if (GJGPDDAFGEK.JKLDDACAEPH() || BCNIFLIABAJ.get_Item(i).BJHIGAPDGBP != 1)
			{
				BOGAKFGBFMC bOGAKFGBFMC;
				if (num >= OJADHOMAGEO.Count)
				{
					bOGAKFGBFMC = new BOGAKFGBFMC(HPDODBGIHNC.GetComponent<ScrollListChild>().GHHMGPGKEBD());
					OJADHOMAGEO.Add(bOGAKFGBFMC);
				}
				else
				{
					bOGAKFGBFMC = OJADHOMAGEO.get_Item(num);
				}
				bOGAKFGBFMC.AGHHMENBCAK(IDJOLHPECMD: true);
				bOGAKFGBFMC.PKBKGFGNFBL(BCNIFLIABAJ.get_Item(i), EBPOFLJGDIC.JOGCAHGFLCN(APBINKHAEAK));
				num++;
			}
		}
		for (int j = num; j < OJADHOMAGEO.Count; j++)
		{
			OJADHOMAGEO.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void LHPGHKBDLKA()
	{
		NJBDCHBBJAM();
		if (Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG())
		{
			return;
		}
		long num = Singleton<LCHCJLPEHJI>.Instance.LIIFAMDCGII();
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num3 = math.max(0L, num - num2);
		GEDAPBCPJEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num3, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		});
	}

	[CompilerGenerated]
	private void EOIKOFPKCNM(object BPHHALPPCME)
	{
		if (!LDNDHCBHKFP)
		{
			CEEJFEFPJLO();
			OBBAHOMKLNP();
		}
	}

	private void NHJDJPPNEJP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[(double)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.927568392522689E-67;
		/*Error near IL_000f: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void LJBEFLOEFBJ(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_0003: Stack underflow*/;
	}

	private void AKHMLPDGDCG()
	{
		if (MBEFJICPNIG == null || LJMBKOMHJJH == null)
		{
			return;
		}
		for (int i = 0; i < MBEFJICPNIG.Count; i++)
		{
			JHNFGNHEPPM jHNFGNHEPPM;
			if (i >= OFCJLLBIKCO.Count)
			{
				ScrollListChild scrollListChild = LJMBKOMHJJH?.GetComponent<ScrollListChild>();
				if (scrollListChild == null)
				{
					return;
				}
				jHNFGNHEPPM = new JHNFGNHEPPM(scrollListChild.GHHMGPGKEBD());
				OFCJLLBIKCO.Add(jHNFGNHEPPM);
			}
			else
			{
				jHNFGNHEPPM = OFCJLLBIKCO.get_Item(i);
			}
			jHNFGNHEPPM.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			jHNFGNHEPPM.PKBKGFGNFBL(MBEFJICPNIG.get_Item(i), i, JDBFAPAGNHC, EBPOFLJGDIC.JOGCAHGFLCN(APBINKHAEAK));
			jHNFGNHEPPM.OOBMAFNFHCM();
			jHNFGNHEPPM.ANGPHOMKLEL((int OFIODIIEEBC) =>
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[(double)/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7.927568392522689E-67;
				/*Error near IL_000f: Read out of bounds.*/;
			});
		}
		for (int num = MBEFJICPNIG.Count; num < OFCJLLBIKCO.Count; num++)
		{
			OFCJLLBIKCO.get_Item(num).IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLPNPKFEAGG();
	}

	private void FLKPBPFFAFL()
	{
		FCHGPGONDMM(KGLHBNLBMMA: false);
		PNHBAMPNMHL();
		Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionActivityThematic, (int FBALCCPOKGO) =>
		{
			if (!CJGIMJDDJJN)
			{
				FCHGPGONDMM(KGLHBNLBMMA: true);
				if (FBALCCPOKGO.PDGJBGCPCDD())
				{
					LDNDHCBHKFP = true;
					FHHEDCBOIEB = Singleton<LCHCJLPEHJI>.Instance.PFBMKBOEJLI();
					MBEFJICPNIG = Singleton<MGAKAMGODCN>.Instance.MJIPHCNOMFE(FHHEDCBOIEB);
					JICLOKAALNF = Singleton<MGAKAMGODCN>.Instance.POILMGBGLIL(FHHEDCBOIEB);
					if (FHHEDCBOIEB != null && MBEFJICPNIG != null)
					{
						HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: false);
						bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ThemeActivity);
						if (flag)
						{
							AKHMLPDGDCG();
						}
						if (flag && FHHEDCBOIEB.Count > 0 && JICLOKAALNF != -1)
						{
							OGBLFLKAEIE CS_0024_003C_003E8__locals7 = new OGBLFLKAEIE();
							CS_0024_003C_003E8__locals7._003C_003E4__this = this;
							CS_0024_003C_003E8__locals7.entranceData = FHHEDCBOIEB.get_Item(JICLOKAALNF);
							if (CS_0024_003C_003E8__locals7.entranceData != null && KNLOEPNJDIK != null)
							{
								int num = 1;
								KNLOEPNJDIK.SetBool(BGJEJHILPBB, value: true);
								KNLOEPNJDIK.SetTrigger(GPOGIKPDHFG);
								num = ((JICLOKAALNF != 0) ? ((int)HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "Sweep")) : ((int)HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "FadeIn_1")));
								MIPDGMCKCEM();
								EMHNILLNEAL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object data) =>
								{
									CS_0024_003C_003E8__locals7._003C_003E4__this.HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: false);
									MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(CS_0024_003C_003E8__locals7.entranceData.FNFIJGALEAC);
									if (dataById != null && dataById.BHOIKAIOJIH != 3)
									{
										CS_0024_003C_003E8__locals7._003C_003E4__this.HDFOABMFJGM(CS_0024_003C_003E8__locals7.entranceData);
									}
								});
								HMFCJOEIOIM.KJKHOEOBEPE(JLDANEKNAAH: true);
							}
							else
							{
								KNLOEPNJDIK?.SetTrigger(PKCKAIFIAAG);
							}
						}
						else
						{
							KNLOEPNJDIK?.SetTrigger(PKCKAIFIAAG);
						}
					}
				}
			}
		});
	}

	private void CEEJFEFPJLO()
	{
		if (IHKBPNKPLJO != null)
		{
			IHKBPNKPLJO.OFCHJEBIIKP();
			IHKBPNKPLJO = null;
		}
	}

	private void JDBFAPAGNHC(int JFDBEBMJNEE)
	{
		DALANANJKPD dALANANJKPD = OFCJLLBIKCO.get_Item(JFDBEBMJNEE).ODKDDHEANAM();
		if (dALANANJKPD != null)
		{
			uint bBADBPKMNDA = dALANANJKPD.IHCHOJFOAAJ;
			Singleton<LCHCJLPEHJI>.Instance.OBBKBPCKKBI(bBADBPKMNDA);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IIINNLFLHPL();
		LHPGHKBDLKA();
		GLJHJNHBBKD();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKBJFLACCEF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BMNPONFDIPF();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, NHJDJPPNEJP);
	}

	private void GLJHJNHBBKD()
	{
		FHKLJDPLEBH();
		if (Singleton<AccountNetCmdHandler>.Instance.AAKHFCJBCFP(KOPMICJCOBG.Darkov) || !FFCPJMPJBKK.AFAJDBHNIDM() || Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML != 0)
		{
			return;
		}
		long num = MHJIIPMGNOD.MNBEBIHGHMP();
		long num2 = math.max(0L, num - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		PEBMMEHNDEL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		});
	}

	[CompilerGenerated]
	private void OLPOCPFPALP(int OFIODIIEEBC)
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[(double)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.927568392522689E-67;
		/*Error near IL_000f: Read out of bounds.*/;
	}

	private void NJBDCHBBJAM()
	{
		GEDAPBCPJEA?.OFCHJEBIIKP();
		GEDAPBCPJEA = null;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLPNPKFEAGG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		HPDODBGIHNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightContent");
		LJMBKOMHJJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftContent");
		APBINKHAEAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHintContainer_GoTo");
		GJNNLHJPJIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EggHunt");
		MKBJFLACCEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_EggHunt");
		NPOKFDLBOMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EggRedPoint");
		LHIEDDILJIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_EggRedPoint");
	}

	public IKODHEACFNJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		IMMLLBMFILL = true;
	}

	private void FHKLJDPLEBH()
	{
		PEBMMEHNDEL?.OFCHJEBIIKP();
		PEBMMEHNDEL = null;
	}

	private void BMNPONFDIPF()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void LCIBOJIOFHP()
	{
		bool flag = Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG();
		flag &= EDHAMJHELMD.IMEHFOJFKKB.CJMBDNHFPDL();
		GJNNLHJPJIA.KJKHOEOBEPE(flag);
		LHIEDDILJIH.KJKHOEOBEPE(PNOCAGFGFKB.PLFFGBENOPN());
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MIPDGMCKCEM()
	{
		if (EMHNILLNEAL != null)
		{
			EMHNILLNEAL.OFCHJEBIIKP();
			EMHNILLNEAL = null;
		}
	}
}
