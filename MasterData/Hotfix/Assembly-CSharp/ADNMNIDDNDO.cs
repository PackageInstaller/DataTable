using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADNMNIDDNDO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NHINBHKKBOE
	{
		public uint savedChapterId;

		public NHINBHKKBOE()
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

		internal bool IDIAMKFDDNH(ICBLPFMDILP data)
		{
			return data.LIBJHDKCLGM.IHCHOJFOAAJ == savedChapterId;
		}
	}

	[CompilerGenerated]
	private sealed class KOMJECCPKCI
	{
		public ADNMNIDDNDO _003C_003E4__this;

		public ICBLPFMDILP trainingData;

		public FPMEMJGMAJF _003C_003E9__1;

		public KOMJECCPKCI()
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

		internal void AAOHIGHIJGJ(int errCode)
		{
			_003C_003E4__this.PEAFEEFPEJF = false;
			if (!_003C_003E4__this.BDMIKEEGEHP && _003C_003E4__this.BFNMHCFDELN != APPKLJPNHMB.Close && errCode == -1000001)
			{
				_003C_003E4__this.BLNADMDHGNK(HICEAAFAMKO: false);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		}
	}

	[CompilerGenerated]
	private sealed class MILGAHCDBAO
	{
		public MJHJCPICCOD rewardItem;

		public KOMJECCPKCI CS_0024_003C_003E8__locals1;

		internal void FCCLGGBKIEC()
		{
			if (CPCHHGOFGPK.NADKMOPHAHO() || CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals1.trainingData.ANCLLGMIGPE && !CS_0024_003C_003E8__locals1.trainingData.EDLALKJILIH)
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF = true;
				Singleton<MHJIIPMGNOD>.Instance.MAOJEJBBIJA(CS_0024_003C_003E8__locals1.trainingData.LIBJHDKCLGM.IHCHOJFOAAJ, (int errCode) =>
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF = false;
					if (!CS_0024_003C_003E8__locals1._003C_003E4__this.BDMIKEEGEHP && CS_0024_003C_003E8__locals1._003C_003E4__this.BFNMHCFDELN != APPKLJPNHMB.Close && errCode == -1000001)
					{
						CS_0024_003C_003E8__locals1._003C_003E4__this.BLNADMDHGNK(HICEAAFAMKO: false);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
				});
			}
			else
			{
				rewardItem.MFHKLOCOCCF();
			}
		}

		public MILGAHCDBAO()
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

	private uint GGMPHBEOCKO;

	private uint PBNOFMOFHPM;

	private List<ICBLPFMDILP> JNAGIFEPNGE = new List<ICBLPFMDILP>();

	private List<KCMLJBAPMNI> OMLJOHJFHPC = new List<KCMLJBAPMNI>();

	private List<BJLOHGEHBEO> JCBLJBKOEJE = new List<BJLOHGEHBEO>();

	private BJLOHGEHBEO PPHLOGCAHID;

	private int JBBCIDPFHLM;

	private List<MJHJCPICCOD> NAAICPFGKHL = new List<MJHJCPICCOD>();

	private bool PEAFEEFPEJF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GLKEKILMFFN;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Image KNGEOLAIADA;

	private Animator KNLOEPNJDIK;

	private Text MDPHBEDHNFI;

	private Text ANMAALFOGFO;

	private Text DPEHCGAOFJL;

	private ScrollListChild BKILDOFOPMC;

	private RectTransform AMCEGDLMKLJ;

	private Text JNOIGDCEIOJ;

	private RectTransform GNOOOKHNMEK;

	private RectTransform MEENFGNBAJI;

	private RectTransform LPAOCGMMMPE;

	private void JANJCJEIHJC(BJLOHGEHBEO OIAPNLFMIFI)
	{
		if (PPHLOGCAHID != null && PPHLOGCAHID.CAOPKFPIPMF.LIBJHDKCLGM.IHCHOJFOAAJ != OIAPNLFMIFI.CAOPKFPIPMF.LIBJHDKCLGM.IHCHOJFOAAJ)
		{
			ICBLPFMDILP cAOPKFPIPMF = PPHLOGCAHID.CAOPKFPIPMF;
			cAOPKFPIPMF.GFMADPDFNEA();
			foreach (KCMLJBAPMNI item in cAOPKFPIPMF.CLHLBNJCDHJ)
			{
				item.GFMADPDFNEA();
			}
			PPHLOGCAHID.JMIMJLGFKGJ();
		}
		PPHLOGCAHID?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		PPHLOGCAHID = OIAPNLFMIFI;
		JBBCIDPFHLM = OIAPNLFMIFI.COHJFBELDEE;
		PPHLOGCAHID.NKKEJDKGIKJ(GFDABLKFBKG: true);
		PPHLOGCAHID.JMIMJLGFKGJ();
		BHBIMILJFPN();
		MKMNLDBPLNB();
	}

	private void BHBIMILJFPN()
	{
		OMLJOHJFHPC.Clear();
		ICBLPFMDILP iCBLPFMDILP = PPHLOGCAHID?.CAOPKFPIPMF;
		AMCEGDLMKLJ.KJKHOEOBEPE(iCBLPFMDILP != null && !iCBLPFMDILP.FNLGCMJABCJ);
		JNOIGDCEIOJ.text = ((iCBLPFMDILP == null) ? string.Empty : iCBLPFMDILP.LIBJHDKCLGM.BFMLOLHOLPC.EFBNCCHMFCE);
		if (iCBLPFMDILP != null)
		{
			OMLJOHJFHPC.AddRange(iCBLPFMDILP.CLHLBNJCDHJ);
		}
		OMLJOHJFHPC.Sort(CAHOMKLNLPG);
		CMKMNMPAKDE.NDHGHLJMJKB = OMLJOHJFHPC.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void MKMNLDBPLNB()
	{
		KOMJECCPKCI kOMJECCPKCI = new KOMJECCPKCI();
		kOMJECCPKCI._003C_003E4__this = this;
		foreach (MJHJCPICCOD item in NAAICPFGKHL)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		kOMJECCPKCI.trainingData = PPHLOGCAHID?.CAOPKFPIPMF;
		if (kOMJECCPKCI.trainingData == null)
		{
			ANMAALFOGFO.text = string.Empty;
			DPEHCGAOFJL.text = string.Empty;
			return;
		}
		uint num = 0u;
		uint num2 = 0u;
		foreach (KCMLJBAPMNI item2 in OMLJOHJFHPC)
		{
			if (item2.ANCLLGMIGPE)
			{
				num++;
			}
			num2++;
		}
		ANMAALFOGFO.text = $"<color=#ff6637>{num}</color>/{num2}";
		bool flag = kOMJECCPKCI.trainingData.ANCLLGMIGPE && !kOMJECCPKCI.trainingData.EDLALKJILIH;
		List<uint> list = kOMJECCPKCI.trainingData.LIBJHDKCLGM.MJAKNLBDCNN.Keys.ToList();
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			MILGAHCDBAO CS_0024_003C_003E8__locals20 = new MILGAHCDBAO();
			CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = kOMJECCPKCI;
			if (i < NAAICPFGKHL.Count)
			{
				CS_0024_003C_003E8__locals20.rewardItem = NAAICPFGKHL.get_Item(i);
			}
			else
			{
				CS_0024_003C_003E8__locals20.rewardItem = new MJHJCPICCOD(BKILDOFOPMC.GHHMGPGKEBD());
				NAAICPFGKHL.Add(CS_0024_003C_003E8__locals20.rewardItem);
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(i));
			CS_0024_003C_003E8__locals20.rewardItem.AGBIEHDPONB(dataById, (int)CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.trainingData.LIBJHDKCLGM.MJAKNLBDCNN[list.get_Item(i)], 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
			{
				if (!CPCHHGOFGPK.NADKMOPHAHO() && !CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF)
				{
					if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.trainingData.ANCLLGMIGPE && !CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.trainingData.EDLALKJILIH)
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF = true;
						Singleton<MHJIIPMGNOD>.Instance.MAOJEJBBIJA(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.trainingData.LIBJHDKCLGM.IHCHOJFOAAJ, (int errCode) =>
						{
							CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.PEAFEEFPEJF = false;
							if (!CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.BDMIKEEGEHP && CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.BFNMHCFDELN != APPKLJPNHMB.Close && errCode == -1000001)
							{
								CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.BLNADMDHGNK(HICEAAFAMKO: false);
								Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
							}
						});
					}
					else
					{
						CS_0024_003C_003E8__locals20.rewardItem.MFHKLOCOCCF();
					}
				}
			}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			CS_0024_003C_003E8__locals20.rewardItem.LIECKMJFODD(flag);
			CS_0024_003C_003E8__locals20.rewardItem.FJMNGEOGJKF(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.trainingData.EDLALKJILIH);
			CS_0024_003C_003E8__locals20.rewardItem.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		if (kOMJECCPKCI.trainingData.EDLALKJILIH)
		{
			DPEHCGAOFJL.text = HOMJKCMHFCE.OEFJKLGKDEC(2023008);
		}
		else if (flag)
		{
			DPEHCGAOFJL.text = HOMJKCMHFCE.OEFJKLGKDEC(2023007);
		}
		else
		{
			DPEHCGAOFJL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2023006));
		}
	}

	private void HJKMNAKMCLP(bool HICEAAFAMKO = true)
	{
		JNAGIFEPNGE = Singleton<MHJIIPMGNOD>.Instance.DOBBAMGDGAL();
		foreach (BJLOHGEHBEO item in JCBLJBKOEJE)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < JNAGIFEPNGE.Count; i++)
		{
			BJLOHGEHBEO bJLOHGEHBEO;
			if (i < JCBLJBKOEJE.Count)
			{
				bJLOHGEHBEO = JCBLJBKOEJE.get_Item(i);
			}
			else
			{
				bJLOHGEHBEO = new BJLOHGEHBEO(GLKEKILMFFN.GHHMGPGKEBD());
				JCBLJBKOEJE.Add(bJLOHGEHBEO);
			}
			bJLOHGEHBEO.PKBKGFGNFBL(JNAGIFEPNGE.get_Item(i), i, JANJCJEIHJC);
			bJLOHGEHBEO.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (JNAGIFEPNGE.Count == 0)
		{
			PPHLOGCAHID?.NKKEJDKGIKJ(GFDABLKFBKG: false);
			PPHLOGCAHID = null;
			JBBCIDPFHLM = 0;
			BHBIMILJFPN();
			MKMNLDBPLNB();
			return;
		}
		if (HICEAAFAMKO || JBBCIDPFHLM < 0 || JBBCIDPFHLM >= JNAGIFEPNGE.Count)
		{
			NHINBHKKBOE CS_0024_003C_003E8__locals2 = new NHINBHKKBOE();
			object cEGOMBCLFEM;
			int jBBCIDPFHLM;
			if (HICEAAFAMKO && (cEGOMBCLFEM = MMCIMBBDCPD.CEGOMBCLFEM) is uint)
			{
				CS_0024_003C_003E8__locals2.savedChapterId = (uint)cEGOMBCLFEM;
				jBBCIDPFHLM = JNAGIFEPNGE.FindIndex((ICBLPFMDILP data) => data.LIBJHDKCLGM.IHCHOJFOAAJ == CS_0024_003C_003E8__locals2.savedChapterId);
			}
			else
			{
				jBBCIDPFHLM = -1;
			}
			JBBCIDPFHLM = jBBCIDPFHLM;
			if (JBBCIDPFHLM < 0)
			{
				JBBCIDPFHLM = JNAGIFEPNGE.FindIndex((ICBLPFMDILP data) => data.ANCLLGMIGPE && !data.EDLALKJILIH);
			}
			if (JBBCIDPFHLM < 0)
			{
				JBBCIDPFHLM = JNAGIFEPNGE.FindIndex((ICBLPFMDILP data) => data.CLHLBNJCDHJ.Exists((KCMLJBAPMNI stage) => stage.FNLGCMJABCJ && !stage.ANCLLGMIGPE));
			}
			if (JBBCIDPFHLM < 0)
			{
				JBBCIDPFHLM = JNAGIFEPNGE.FindIndex((ICBLPFMDILP data) => !data.FNLGCMJABCJ);
			}
			if (JBBCIDPFHLM < 0)
			{
				JBBCIDPFHLM = 0;
			}
		}
		JANJCJEIHJC(JCBLJBKOEJE.get_Item(JBBCIDPFHLM));
	}

	private void BLNADMDHGNK(bool HICEAAFAMKO = true)
	{
		GGMPHBEOCKO = Singleton<MHJIIPMGNOD>.Instance.BILHNMNPLDC();
		PBNOFMOFHPM = Singleton<MHJIIPMGNOD>.Instance.PMILOEKDMMM();
		FOGKKGBCBNB();
		HJKMNAKMCLP(HICEAAFAMKO);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		MDNLKJDEOON iMBDBDFDNLH = new MDNLKJDEOON(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLNADMDHGNK(HICEAAFAMKO: false);
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(FGJMJLMDPGG);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		((MDNLKJDEOON)OIAPNLFMIFI.DMLAAAJAFLL).PKBKGFGNFBL(OMLJOHJFHPC.get_Item(JFDBEBMJNEE), APGJKEMDMFI);
	}

	[CompilerGenerated]
	private void NMFNDAKOFED(object BPHHALPPCME)
	{
		Singleton<MHJIIPMGNOD>.Instance.KNNDPBHAFFD();
		FOGKKGBCBNB();
	}

	private void HJOMJBKODMC()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
		MLMKNPCIAIB(GKOJEFOGDGD.OnExplorationUpdate, JECMLABHODC);
		MLMKNPCIAIB(6001u, JECMLABHODC);
		MLMKNPCIAIB(6003u, GPGPEGBEEJH);
	}

	private void FGJMJLMDPGG()
	{
		if (BDMIKEEGEHP || BFNMHCFDELN != APPKLJPNHMB.Show || !Singleton<MHJIIPMGNOD>.Instance.MLOBILMLLLL())
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.JJCOOJMGHFA = true;
		PBNOFMOFHPM = Singleton<MHJIIPMGNOD>.Instance.PMILOEKDMMM();
		PDOCNHDPILG.NJNJDLKGOJN(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103417), PBNOFMOFHPM));
		JMNKAHAFJKC(2f, (object BPNAMLNEDMJ) =>
		{
			KNLOEPNJDIK.SetTrigger("LvUp");
			JMNKAHAFJKC(8f / 15f, (object BPHHALPPCME) =>
			{
				Singleton<MHJIIPMGNOD>.Instance.KNNDPBHAFFD();
				FOGKKGBCBNB();
			});
		});
	}

	private void JECMLABHODC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BLNADMDHGNK(HICEAAFAMKO: false);
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(FGJMJLMDPGG);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void APGJKEMDMFI(MDNLKJDEOON OIAPNLFMIFI)
	{
		PPHLOGCAHID.JMIMJLGFKGJ();
		MLNLDKKCBGJ bLBAOLKJKLI = MLNLDKKCBGJ.KJBNPGBHPKG(OIAPNLFMIFI.MGEDJKBDPMG.LIBJHDKCLGM.IHCHOJFOAAJ, Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NNLNCDFHMCM);
		DMAIBPDOCDD.MHLBKMBMMJI.IMLKELKHNCB(bLBAOLKJKLI, GJAIBGFACOO: true);
	}

	private void FOGKKGBCBNB()
	{
		int num;
		uint num2;
		if (!Singleton<MHJIIPMGNOD>.Instance.MLOBILMLLLL())
		{
			num = (Singleton<MHJIIPMGNOD>.Instance.JJCOOJMGHFA ? 1 : 0);
			if (num == 0)
			{
				num2 = PBNOFMOFHPM;
				goto IL_002a;
			}
		}
		else
		{
			num = 1;
		}
		num2 = GGMPHBEOCKO;
		goto IL_002a;
		IL_002a:
		uint num3 = num2;
		if (num3 == 0)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2023003);
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2023002);
		}
		string text = "";
		text = ((num == 0) ? Singleton<MHJIIPMGNOD>.Instance.MFOCMMHCBEA() : Singleton<MHJIIPMGNOD>.Instance.MLCPPCMGLPD());
		KNGEOLAIADA.sprite = APCFNMEIDEM.CJNGONEAOEM("Training", text);
		MEENFGNBAJI.KJKHOEOBEPE(num3 == 0);
		LPAOCGMMMPE.KJKHOEOBEPE(num3 != 0);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		BLNADMDHGNK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK(HICEAAFAMKO: false);
	}

	public ADNMNIDDNDO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		HJGPCDGAALJ(PPHLOGCAHID?.CAOPKFPIPMF.LIBJHDKCLGM.IHCHOJFOAAJ);
	}

	[CompilerGenerated]
	private void DOHPFCCJLOI(object BPNAMLNEDMJ)
	{
		KNLOEPNJDIK.SetTrigger("LvUp");
		JMNKAHAFJKC(8f / 15f, (object BPHHALPPCME) =>
		{
			Singleton<MHJIIPMGNOD>.Instance.KNNDPBHAFFD();
			FOGKKGBCBNB();
		});
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is uint num && num == 84)
		{
			BLNADMDHGNK(HICEAAFAMKO: false);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GLKEKILMFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTop");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ANMAALFOGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BoxNum");
		DPEHCGAOFJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BoxText");
		BKILDOFOPMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BoxGrpItem");
		AMCEGDLMKLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockText");
		JNOIGDCEIOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockText");
		GNOOOKHNMEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS");
		MEENFGNBAJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpZero");
		LPAOCGMMMPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLevel");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MHJIIPMGNOD>.Instance.JJCOOJMGHFA = false;
	}

	private int CAHOMKLNLPG(KCMLJBAPMNI ACCGGGPIHAM, KCMLJBAPMNI FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.FNLGCMJABCJ != FMDHHEJLPML.FNLGCMJABCJ)
		{
			if (!ACCGGGPIHAM.FNLGCMJABCJ)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM.ANCLLGMIGPE != FMDHHEJLPML.ANCLLGMIGPE)
		{
			if (!ACCGGGPIHAM.ANCLLGMIGPE)
			{
				return -1;
			}
			return 1;
		}
		return ACCGGGPIHAM.LIBJHDKCLGM.IHCHOJFOAAJ.CompareTo(FMDHHEJLPML.LIBJHDKCLGM.IHCHOJFOAAJ);
	}
}
