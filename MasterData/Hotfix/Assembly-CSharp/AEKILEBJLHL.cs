using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AEKILEBJLHL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AGPMBAHBFHL
	{
		public ulong EMJMOHIDDJA;

		public AGPMBAHBFHL()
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

	[CompilerGenerated]
	private sealed class FNNEOLPDLEO
	{
		public ICPCBDPEDKK config;

		public FNNEOLPDLEO()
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

		internal void FKNCIJFMGHM()
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(config.OIAPNLFMIFI), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		}
	}

	private int BGAJGGOBLJE;

	private int BMPKCLILELG;

	private int DGOJBKCGICE;

	private Action JOALLDKCEAP;

	private Dictionary<uint, int> DGAEHPOHFGB = new Dictionary<uint, int>();

	private List<HPDMEPJCNLA> DGPBKKPKOJA = new List<HPDMEPJCNLA>();

	private const string GKGFOIJPCPB = "UIChrTalentCopyPanel_DAILY_TIP";

	private ulong OIMLIDCNIDP;

	private PBABGDFGAPJ FLDBPICLFHF;

	private bool DOLKAGJKPDN;

	private bool IOGPOLAANAM;

	private AJKNCHEJGEA IEFDNPMLLKP;

	private AJKNCHEJGEA ILOHFKDKJNM;

	private List<IHDCBJHIIHP> KPINCEIOENO = new List<IHDCBJHIIHP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Image DAAFDIPNBBK;

	private Text GMNEKAACJNL;

	private ScrollListChild KOAOKFEEHHA;

	private UIRichText JMCCHBGLAMG;

	private TextFit JJJPPAPCHFJ;

	private Button DBBKKHGINEH;

	private Button DCKPLANBEOG;

	private Text JGBJHBFFBFN;

	private RectTransform JFEBOGNBENF;

	private RectTransform FGGHEICOCFN;

	private RectTransform KOHKHIFGGOE;

	private Button IMMJGMBKNAO;

	private Image JJPMNPFHKEI;

	private Image LGGDANDHMGF;

	private RectTransform IKGKFHPCBGH;

	private RectTransform DEEJGLCOMNK;

	private ScrollListChild CMKHPLFKDHE;

	private Button NLHEFBAELJH;

	private GFButton KCALLPGJFFH;

	private int BNIIGANIBNH => BMPKCLILELG - DGOJBKCGICE;

	private void AGMEIKEFGGA(GameObject BPHHALPPCME)
	{
		BGAJGGOBLJE = math.max(1, BGAJGGOBLJE - 1);
		EOEJLHABBGE();
	}

	private void LBAEMDGFIPI()
	{
		DBBKKHGINEH.interactable = BGAJGGOBLJE > 1;
		DCKPLANBEOG.interactable = BGAJGGOBLJE < BNIIGANIBNH;
	}

	[CompilerGenerated]
	private void PBGMGICIHGM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void JAECLGGPAPF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is List<ulong> { Count: >=2 } list))
		{
			return;
		}
		NGANFOFHBGE(list.get_Item(1));
		IEFDNPMLLKP?.OFCHJEBIIKP();
		IEFDNPMLLKP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!DOLKAGJKPDN)
			{
				OOBMAFNFHCM();
			}
		});
	}

	private void HKHFOKDAFLM(List<uint> HDJPMNJCJJJ)
	{
		int num = 0;
		for (int i = 0; i < HDJPMNJCJJJ.Count; i++)
		{
			if (i >= DGPBKKPKOJA.Count)
			{
				DGPBKKPKOJA.Add(new HPDMEPJCNLA(CMKHPLFKDHE.GHHMGPGKEBD()));
			}
			HPDMEPJCNLA hPDMEPJCNLA = DGPBKKPKOJA.get_Item(i);
			uint num2 = HDJPMNJCJJJ.get_Item(i);
			int oAOGNLALFOE = DGAEHPOHFGB.get_Item(num2);
			hPDMEPJCNLA.PKBKGFGNFBL(num2, oAOGNLALFOE);
			hPDMEPJCNLA.GFLBMHNJPDB(IDJOLHPECMD: true);
			num++;
		}
		for (int j = num; j < DGPBKKPKOJA.Count; j++)
		{
			DGPBKKPKOJA.get_Item(j).GFLBMHNJPDB(IDJOLHPECMD: false);
		}
	}

	private void LOJDFEGLCFM()
	{
		JGBJHBFFBFN.IADCEMBKBHK(BGAJGGOBLJE.ToString());
	}

	private void OKODPEFJPOI(GameObject BPHHALPPCME)
	{
		if (FLDBPICLFHF == null)
		{
			return;
		}
		int num = BNGMAKOMKFF.AEKNNCKDMDN;
		if (Singleton<IPOOJMGOLIE>.Instance.JIMMPCFMKIA.Count + BGAJGGOBLJE > num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(197012));
			return;
		}
		foreach (KeyValuePair<uint, int> item in DGAEHPOHFGB)
		{
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.Key, MDNIILLFDAD: false, 0L);
			int value = item.Value;
			if (num2 < value)
			{
				NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(item.Key), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
				return;
			}
		}
		string text = FLDBPICLFHF.GBPEAPADEMG.MEKKFELAGEI.EFBNCCHMFCE;
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(197008, BGAJGGOBLJE, text);
		MessageBox.CEBEEOFFCCD("UIChrTalentCopyPanel_DAILY_TIP", fCMKJABEDAA, () =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				int bGAJGGOBLJE = BGAJGGOBLJE;
				for (int i = 0; i < bGAJGGOBLJE; i++)
				{
					Singleton<IPOOJMGOLIE>.Instance.OBAEMHAOJLN(OIMLIDCNIDP);
					IOGPOLAANAM = true;
				}
			}
		});
	}

	[CompilerGenerated]
	private void FDFOHBKKIPJ(GameObject BPHHALPPCME)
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

	private void NGANFOFHBGE(ulong ONEGDLJLMMF)
	{
		if (!IOGPOLAANAM || FLDBPICLFHF == null)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = FLDBPICLFHF.PLFBHDDCCFG;
		List<CPCHHGOFGPK.DFADGOHHMJC> list = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		(uint, int, int, ulong)[] array = new (uint, int, int, ulong)[1] { (FLDBPICLFHF.KOKKEMABOMA, BGAJGGOBLJE, oIJFLKHENML.LLHOLOLDGHL, ONEGDLJLMMF) };
		for (int i = 0; i < array.Length; i++)
		{
			var (iMBDBDFDNLH, iMBDBDFDNLH2, oCIDOHDCKOC, iMBDBDFDNLH3) = array[i];
			list.Add(new CPCHHGOFGPK.DFADGOHHMJC
			{
				FFHELMIJJNE = new PGCEMCDNEJI
				{
					HFECNFHCGGM = iMBDBDFDNLH,
					MBDABOECGJH = (uint)iMBDBDFDNLH2,
					DADPFNOEOJC = iMBDBDFDNLH3
				},
				OCIDOHDCKOC = oCIDOHDCKOC
			});
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0007: Stack underflow*/ <= 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		})
		{
			NBGJBKAKGMN = list
		};
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		IOGPOLAANAM = false;
	}

	private void AGGDJGJELPD()
	{
		if (FLDBPICLFHF != null)
		{
			Sprite iFECOKPIPNB = APCFNMEIDEM.NKNPPPJIJLH(FLDBPICLFHF.KOKKEMABOMA);
			JJPMNPFHKEI.NOKAKOLECDM(iFECOKPIPNB);
			LGGDANDHMGF.NOKAKOLECDM(iFECOKPIPNB);
		}
	}

	public AEKILEBJLHL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM is AGPMBAHBFHL aGPMBAHBFHL)
		{
			OIMLIDCNIDP = aGPMBAHBFHL.EMJMOHIDDJA;
		}
	}

	private void JCKKJLPDFHI()
	{
		if (FLDBPICLFHF != null)
		{
			BGAJGGOBLJE = 1;
			DGOJBKCGICE = Singleton<IPOOJMGOLIE>.Instance.HBMJNAPLJLG(OIMLIDCNIDP);
			BMPKCLILELG = (int)IPOOJMGOLIE.DPEDHEMHCJA(FLDBPICLFHF.KOKKEMABOMA);
			bool flag = BNIIGANIBNH > 0;
			IKGKFHPCBGH.KJKHOEOBEPE(flag);
			JFEBOGNBENF.KJKHOEOBEPE(flag);
			DEEJGLCOMNK.KJKHOEOBEPE(flag);
			KOHKHIFGGOE.KJKHOEOBEPE(!flag);
			if (flag)
			{
				EOEJLHABBGE();
			}
		}
	}

	private void JGKPHNKGNCO()
	{
		if (FLDBPICLFHF != null)
		{
			uint num = FLDBPICLFHF.GBPEAPADEMG.OOOMLDFDAFD;
			if (num == 0)
			{
				JMCCHBGLAMG.IADCEMBKBHK(string.Empty);
			}
			else
			{
				string fCMKJABEDAA = EOICOPLMKAL.JGDNDCLHBNO(num, null, new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L));
				JMCCHBGLAMG.IADCEMBKBHK(fCMKJABEDAA);
			}
			UIRichText jMCCHBGLAMG = JMCCHBGLAMG;
			bool? flag;
			if ((object)jMCCHBGLAMG == null)
			{
				flag = null;
			}
			else
			{
				string text = jMCCHBGLAMG.text;
				flag = ((text != null) ? new bool?(MFOJJCADFLK.FNGCCMMKDEK(text)) : ((bool?)null));
			}
			bool flag2 = flag ?? true;
			JMCCHBGLAMG.KJKHOEOBEPE(!flag2);
		}
	}

	private void FJADDAGHCEE()
	{
		FLDBPICLFHF = Singleton<IPOOJMGOLIE>.Instance.CEOCDAPKNGM(OIMLIDCNIDP);
		if (FLDBPICLFHF == null)
		{
			LoggerHelper.Error($"[Talent Copy] 找不到传入的共键数据, uid[{OIMLIDCNIDP}]");
		}
	}

	private void GBIFJOGDEPN(GameObject BPHHALPPCME)
	{
		BGAJGGOBLJE = math.min(BNIIGANIBNH, BGAJGGOBLJE + 1);
		EOEJLHABBGE();
	}

	private void DCHBLNIKGNN()
	{
		FNNEOLPDLEO CS_0024_003C_003E8__locals8 = new FNNEOLPDLEO();
		if (FLDBPICLFHF == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.config = LKPKEOCIFAI.AFLIEBEAILG.GetDataById(FLDBPICLFHF.KOKKEMABOMA);
		if (CS_0024_003C_003E8__locals8.config == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = CS_0024_003C_003E8__locals8.config.OGIGEEMGELC;
		List<uint> list = new List<uint>();
		DGAEHPOHFGB.Clear();
		for (int i = 0; i < BGAJGGOBLJE; i++)
		{
			int num = DGOJBKCGICE + i;
			if (num < repeatedField.Count)
			{
				int num2 = (int)repeatedField[num];
				if (!DGAEHPOHFGB.ContainsKey(CS_0024_003C_003E8__locals8.config.OIAPNLFMIFI))
				{
					list.Add(CS_0024_003C_003E8__locals8.config.OIAPNLFMIFI);
					DGAEHPOHFGB.Add(CS_0024_003C_003E8__locals8.config.OIAPNLFMIFI, num2);
				}
				else
				{
					DGAEHPOHFGB.get_Item(CS_0024_003C_003E8__locals8.config.OIAPNLFMIFI) += num2;
				}
			}
			else
			{
				LoggerHelper.Error($"[Talent Copy] 找不到次数对应消耗资源. id[{FLDBPICLFHF.KOKKEMABOMA}], " + $"curr[{num}={DGOJBKCGICE}+{BGAJGGOBLJE}]/cost_count[{repeatedField.Count}]");
			}
		}
		HKHFOKDAFLM(list);
		JOALLDKCEAP = () =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals8.config.OIAPNLFMIFI), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		};
	}

	private void EOEJLHABBGE()
	{
		DCHBLNIKGNN();
		LBAEMDGFIPI();
		LOJDFEGLCFM();
	}

	private void GDAGKPKHHNM()
	{
		MLMKNPCIAIB(38003u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK.NGKDJOAJPGD is List<ulong> { Count: >=2 } list)
			{
				NGANFOFHBGE(list.get_Item(1));
				IEFDNPMLLKP?.OFCHJEBIIKP();
				IEFDNPMLLKP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
				{
					if (!DOLKAGJKPDN)
					{
						OOBMAFNFHCM();
					}
				});
			}
		});
		MLMKNPCIAIB(5000u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			ILOHFKDKJNM?.OFCHJEBIIKP();
			ILOHFKDKJNM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				if (!DOLKAGJKPDN)
				{
					DCHBLNIKGNN();
				}
			});
		});
		MLMKNPCIAIB(1957u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	[CompilerGenerated]
	private void PCBHLJLCKNI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ILOHFKDKJNM?.OFCHJEBIIKP();
		ILOHFKDKJNM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!DOLKAGJKPDN)
			{
				DCHBLNIKGNN();
			}
		});
	}

	private void NOGMBEJEMPA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(IMMJGMBKNAO).onClick = OKODPEFJPOI;
		ButtonEventTriggerListener.GMBACJEEACH(DBBKKHGINEH).onClick = AGMEIKEFGGA;
		ButtonEventTriggerListener.GMBACJEEACH(DCKPLANBEOG).onClick = GBIFJOGDEPN;
		ButtonEventTriggerListener.GMBACJEEACH(KCALLPGJFFH).onClick = (GameObject BPHHALPPCME) =>
		{
			JOALLDKCEAP?.Invoke();
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FGGHEICOCFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJADDAGHCEE();
		NOGMBEJEMPA();
		GDAGKPKHHNM();
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void JHLNAIHOGCH(object BPHHALPPCME)
	{
		if (!DOLKAGJKPDN)
		{
			OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void JHAGLANLPGL()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			int bGAJGGOBLJE = BGAJGGOBLJE;
			for (int i = 0; i < bGAJGGOBLJE; i++)
			{
				Singleton<IPOOJMGOLIE>.Instance.OBAEMHAOJLN(OIMLIDCNIDP);
				IOGPOLAANAM = true;
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DOLKAGJKPDN = true;
		IEFDNPMLLKP?.OFCHJEBIIKP();
		IEFDNPMLLKP = null;
		ILOHFKDKJNM?.OFCHJEBIIKP();
		ILOHFKDKJNM = null;
		foreach (IHDCBJHIIHP item in KPINCEIOENO)
		{
			item.MHEEICBDOEE();
		}
		KPINCEIOENO.Clear();
		foreach (HPDMEPJCNLA item2 in DGPBKKPKOJA)
		{
			item2.MHEEICBDOEE();
		}
		DGPBKKPKOJA.Clear();
	}

	[CompilerGenerated]
	private void AKELKHHBLDF(object BPHHALPPCME)
	{
		if (!DOLKAGJKPDN)
		{
			DCHBLNIKGNN();
		}
	}

	[CompilerGenerated]
	private void KBNDPKCADHE(GameObject BPHHALPPCME)
	{
		JOALLDKCEAP?.Invoke();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		AGGDJGJELPD();
		BKNACKFFPFC();
		JCKKJLPDFHI();
	}

	private void BKNACKFFPFC()
	{
		if (FLDBPICLFHF != null)
		{
			NDODIDCKCDK nDODIDCKCDK = FLDBPICLFHF.GBPEAPADEMG;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FLDBPICLFHF.KOKKEMABOMA);
			DCLHIBHKHKB.IADCEMBKBHK(nDODIDCKCDK.MEKKFELAGEI.EFBNCCHMFCE);
			POLLHGLNHMB.IADCEMBKBHK(nDODIDCKCDK.HMBHHBPCHIP.EFBNCCHMFCE);
			if (DAAFDIPNBBK != null)
			{
				DAAFDIPNBBK.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.IILPPJKCLIO);
			}
			int num = Singleton<IPOOJMGOLIE>.Instance.HBMJNAPLJLG(OIMLIDCNIDP);
			uint num2 = IPOOJMGOLIE.DPEDHEMHCJA(FLDBPICLFHF.KOKKEMABOMA);
			GMNEKAACJNL.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(197005, $"{num}/{num2}"));
			KIJLLIGIJNB();
			JGKPHNKGNCO();
			JJJPPAPCHFJ.IADCEMBKBHK(dataById.HPIFBBHAPHL.EFBNCCHMFCE);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		DAAFDIPNBBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgQualityLine");
		GMNEKAACJNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CopyCount");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		JMCCHBGLAMG = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_SkillDesc");
		JJJPPAPCHFJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_TalentDesc");
		DBBKKHGINEH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LeftArrow");
		DCKPLANBEOG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RightArrow");
		JGBJHBFFBFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CopyNum");
		JFEBOGNBENF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostRoot");
		FGGHEICOCFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostGrpTemplate");
		KOHKHIFGGOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Full");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Copy");
		JJPMNPFHKEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TalentIconFront");
		LGGDANDHMGF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TalentIconBack");
		IKGKFHPCBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCopyTimes");
		DEEJGLCOMNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCopy");
		CMKHPLFKDHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCost");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		KCALLPGJFFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpConsume");
	}

	private void KIJLLIGIJNB()
	{
		if (FLDBPICLFHF == null)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = FLDBPICLFHF.PLFBHDDCCFG;
		uint num = Singleton<IPOOJMGOLIE>.Instance.CEKHPEDKAAK((uint)oIJFLKHENML.LLHOLOLDGHL);
		uint lOCPFFJHBNF = Singleton<IPOOJMGOLIE>.Instance.NAKFFPPMLNA((uint)oIJFLKHENML.LLHOLOLDGHL);
		uint num2 = 0u;
		for (int i = 0; i < num; i++)
		{
			if (num2 >= KPINCEIOENO.Count)
			{
				KPINCEIOENO.Add(new IHDCBJHIIHP(KOAOKFEEHHA.GHHMGPGKEBD()));
			}
			IHDCBJHIIHP iHDCBJHIIHP = KPINCEIOENO.get_Item((int)num2);
			if (i >= FLDBPICLFHF.KFPPJIJGNHI.Count || !FLDBPICLFHF.KFPPJIJGNHI.get_Item(i).PLHNNENAHCJ)
			{
				iHDCBJHIIHP.PKBKGFGNFBL(null);
			}
			else
			{
				iHDCBJHIIHP.PKBKGFGNFBL(FLDBPICLFHF.KFPPJIJGNHI.get_Item(i), null, lOCPFFJHBNF);
			}
			iHDCBJHIIHP.JNPPEMAIADP(HAGLNLAFGNA: false);
			iHDCBJHIIHP.FEKDBIGBBKB(IDJOLHPECMD: false);
			iHDCBJHIIHP.LLPNBDKBKPO(IDJOLHPECMD: true);
			iHDCBJHIIHP.DFIHHOBJANE(null);
			iHDCBJHIIHP.PBKIGMIJOPD(null);
			iHDCBJHIIHP.LLMEDCPAGGF(IDJOLHPECMD: false);
			iHDCBJHIIHP.FJCKNDEFDKB();
			num2++;
		}
		for (uint num3 = num2; num3 < KPINCEIOENO.Count; num3++)
		{
			KPINCEIOENO.get_Item((int)num3).BNMIMODLHDJ();
		}
	}
}
