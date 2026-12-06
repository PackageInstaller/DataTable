using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AIBAAPGJFJA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EJGAIDCPGGM
	{
		public List<uint> gunSortList;

		public EJGAIDCPGGM()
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

		internal int PBCGFEFDDIN(IFDEINKBFDD x, IFDEINKBFDD y)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(x.KOPEKKOAHAD);
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(y.KOPEKKOAHAD);
			if (eOICOPLMKAL == null && eOICOPLMKAL2 != null)
			{
				return 1;
			}
			if (eOICOPLMKAL != null && eOICOPLMKAL2 == null)
			{
				return -1;
			}
			int num = Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(y.KOPEKKOAHAD).CompareTo(Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(x.KOPEKKOAHAD));
			if (num != 0)
			{
				return num;
			}
			int num2 = Singleton<COGHNFFEMCF>.Instance.CPIHPIMHCJP(y.KOPEKKOAHAD).CompareTo(Singleton<COGHNFFEMCF>.Instance.CPIHPIMHCJP(x.KOPEKKOAHAD));
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = gunSortList.IndexOf(x.KOPEKKOAHAD);
			int num4 = gunSortList.IndexOf(y.KOPEKKOAHAD);
			if (num3 == -1 && num4 == -1)
			{
				return 0;
			}
			if (num3 == -1)
			{
				return 1;
			}
			if (num4 == -1)
			{
				return -1;
			}
			return num4.CompareTo(num3);
		}
	}

	[CompilerGenerated]
	private sealed class JICJIHDAKCD
	{
		public AIBAAPGJFJA _003C_003E4__this;

		public int indexSelect;

		public JICJIHDAKCD()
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

		internal void CEAHBBFJBOF(object obj)
		{
			CenterOnChild component = _003C_003E4__this.PLJEDFJFMII.transform.parent.parent.GetComponent<CenterOnChild>();
			if (component != null)
			{
				component.OGJIHCFKCNO(indexSelect);
				_003C_003E4__this.LNOHEOJHFCJ(indexSelect);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MLEOECKOGBK
	{
		public DHOJPCCNEOG item;

		public AIBAAPGJFJA _003C_003E4__this;

		public GEHCGJHFGJE.OFGMPOPKMIK param;

		internal void PJLKEAAIDPJ()
		{
			_003C_003E4__this.IIONGMDNNCC(param.GLMHFKJLMDP);
		}

		internal void LPONPJFLDGN()
		{
			_003C_003E4__this.IIONGMDNNCC(param.GLMHFKJLMDP);
		}

		public MLEOECKOGBK()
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

		internal void EKGBHCOMFBL(uint payType)
		{
			PGDABCFBEGJ CS_0024_003C_003E8__locals6 = new PGDABCFBEGJ();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.payType = payType;
			if (!Singleton<COGHNFFEMCF>.Instance.KBEPLPLPNDL(item.MJIOEDAMNJH.BBHADLCJJBB))
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(900621), null, (object d) =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.IBDPDFBAEGP(CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.item.OMPKIALFHKL, CS_0024_003C_003E8__locals6.payType);
				});
			}
			else
			{
				_003C_003E4__this.IBDPDFBAEGP(item.OMPKIALFHKL, CS_0024_003C_003E8__locals6.payType);
			}
		}

		internal void PPIKBDLMCAA()
		{
			_003C_003E4__this.IIONGMDNNCC(param.GLMHFKJLMDP);
		}
	}

	[CompilerGenerated]
	private sealed class PGDABCFBEGJ
	{
		public uint payType;

		public MLEOECKOGBK CS_0024_003C_003E8__locals1;

		public PGDABCFBEGJ()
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

		internal void DNJJADMPNGJ(object d)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.IBDPDFBAEGP(CS_0024_003C_003E8__locals1.item.OMPKIALFHKL, payType);
		}
	}

	[CompilerGenerated]
	private sealed class LIMHMBEIPAL
	{
		public AIBAAPGJFJA _003C_003E4__this;

		public uint gunId;

		internal void AOGILNPMFGM(int ret)
		{
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					_ = (int)unchecked((nuint)checked((nint)/*Error near IL_0003: Stack underflow*/));
					/*Error near IL_0004: Unknown opcode: 0xC1*/;
				}
				if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0019: stloc 55 (out-of-bounds)*/;
				if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0022: Stack underflow*/ <= /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0027: Not a type handle*/;
			}
		}

		public LIMHMBEIPAL()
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

		internal void NHEJBGLMHCB(int ret)
		{
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					_ = (int)unchecked((nuint)checked((nint)/*Error near IL_0003: Stack underflow*/));
					/*Error near IL_0004: Unknown opcode: 0xC1*/;
				}
				if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0019: stloc 55 (out-of-bounds)*/;
				if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0022: Stack underflow*/ <= /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0027: Not a type handle*/;
			}
		}
	}

	private List<DHOJPCCNEOG> GKJENAGNCJE = new List<DHOJPCCNEOG>();

	private List<AKBPICANAKD> ILFAGGCENAA = new List<AKBPICANAKD>();

	private List<KEHOBHMOAII> PMECEMJGJLN = new List<KEHOBHMOAII>();

	private List<IFDEINKBFDD> CFGKGAEFJNA = new List<IFDEINKBFDD>();

	private List<OJOMBBPEAGF> JDJGCJPNFKP = new List<OJOMBBPEAGF>();

	private List<int> HIBKDJPAJJJ = new List<int>();

	private uint DOCHGPKIEIH;

	private uint GMDNMDHMKPM;

	private int DCMHJBJEOCN;

	private const string KMKEJDAKOLK = "EnableEndAsmrToQuitGame";

	private bool AOOAOGICJHL;

	private AJKNCHEJGEA LIKMPCPKANB;

	private string NKAMLLGEMNM = "";

	private string IJMGODIEHOH = "";

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild PLJEDFJFMII;

	private ScrollListChild MKGFMCJGJAE;

	private ScrollListChild CAGOOGALKNF;

	private SuperGridScrollerController NNFLLKFHBFP;

	private RectTransform EOPNBNLBOEJ;

	private GFButton COFGFDLACGJ;

	private ScrollRect EOOEAKLKFFK;

	private ScrollRect JCFJELMPNKC;

	private RectTransform HHNPECOBHKF;

	private RectTransform OOLPOFCGFFB;

	private RectTransform PNDGCKADKNL;

	private RectTransform KOENKMMEHKF;

	private Animator NGDMINAMOMD;

	private Animator JPEJBKAJDJM;

	private Animator IACNBKGFAIL;

	private Animator FOEOLFMKMOJ;

	private CanvasGroup EDFEBLJJHDB;

	private CanvasGroup EKBKOKHIBEO;

	private CanvasGroup AAKNIDHPGGP;

	private CanvasGroup EGGLLFNOBMA;

	private RectTransform AMPFNLKFBNL;

	private RectTransform KFABMAKICCH;

	private RectTransform PAECPLKGGAK;

	private RectTransform PAJDGCEBFNO;

	private int BBGBHCGEOJP()
	{
		for (int i = 0; i < CFGKGAEFJNA.Count; i++)
		{
			if (Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(CFGKGAEFJNA.get_Item(i).KOPEKKOAHAD))
			{
				return i;
			}
		}
		return 0;
	}

	private void DBOFKIEBGDI(uint GLMHFKJLMDP)
	{
		AJNMOEOAKHG();
		DHOJPCCNEOG cHLOOJCBMLD = JHHGFLILAGD(GLMHFKJLMDP);
		CLADADELILG(cHLOOJCBMLD);
	}

	private DHOJPCCNEOG JHHGFLILAGD(uint AJOLKBDEEKI)
	{
		for (int i = 0; i < GKJENAGNCJE.Count; i++)
		{
			if (GKJENAGNCJE.get_Item(i) != null && GKJENAGNCJE.get_Item(i).OMPKIALFHKL == AJOLKBDEEKI)
			{
				return GKJENAGNCJE.get_Item(i);
			}
		}
		return null;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FIGDMDNLEAF();
	}

	protected override void HEIOIBOCHLK()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		base.HEIOIBOCHLK();
	}

	private void LHONFPJNNMK()
	{
		for (int i = 0; i < JDJGCJPNFKP.Count; i++)
		{
			if (ILFAGGCENAA.Count > i)
			{
				ILFAGGCENAA.get_Item(i).PKBKGFGNFBL(JDJGCJPNFKP.get_Item(i), FILPLEFGBCM);
			}
		}
	}

	private void JICNEMENKGI()
	{
		int count = ILFAGGCENAA.Count;
		float iMBDBDFDNLH = 1f;
		if (count > 0)
		{
			int num = PMBMOGKFEHA(GMDNMDHMKPM);
			iMBDBDFDNLH = (float)(count - num) * 1f / (float)count;
		}
		NNFLLKFHBFP.ABIEAFHLELM = iMBDBDFDNLH;
	}

	private void MHACCJMAHDA(KEHOBHMOAII CHLOOJCBMLD)
	{
		for (int i = 0; i < PMECEMJGJLN.Count; i++)
		{
			PMECEMJGJLN.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: true);
		}
		CHLOOJCBMLD.ABDJHMBFMBN(NGADOECMJMP: false);
		DCMHJBJEOCN = CHLOOJCBMLD.LNPALEMIPEB;
	}

	private void PKGGFBKHGJG()
	{
		EOPNBNLBOEJ.KJKHOEOBEPE(AOOAOGICJHL);
	}

	private unsafe void FEEFGDIOMCD()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.NOLCIDDCPGL(DOCHGPKIEIH);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CIGCGOPKLDN(GMDNMDHMKPM);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CNOGCICNGBH(DCMHJBJEOCN);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.FMNGPNEHGKO(AOOAOGICJHL);
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ALMDFNGMAJH, KLDJMLMACHB.Asmr);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: true);
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.333f, () =>
		{
			_ = *(uint*)7;
			/*Error near IL_0002: Invalid branch target*/;
		}, Ease.Linear, EECHJBEKAJE: false);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 0);
	}

	private void LPFIEHKAMEI()
	{
		HHNPECOBHKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		OOLPOFCGFFB.KJKHOEOBEPE(JLDANEKNAAH: false);
		AMPFNLKFBNL.KJKHOEOBEPE(JLDANEKNAAH: false);
		KFABMAKICCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNDGCKADKNL.KJKHOEOBEPE(JLDANEKNAAH: false);
		KOENKMMEHKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		PAECPLKGGAK.KJKHOEOBEPE(JLDANEKNAAH: false);
		PAJDGCEBFNO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void NOBJCPKKCJJ(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void FILPLEFGBCM(AKBPICANAKD CHLOOJCBMLD)
	{
		FILPLEFGBCM(CHLOOJCBMLD, FLAMEJAMMIM: false);
	}

	private void OCBBOHJMAHD()
	{
		for (int i = 0; i < HIBKDJPAJJJ.Count; i++)
		{
			KEHOBHMOAII kEHOBHMOAII = null;
			if (PMECEMJGJLN.Count > i)
			{
				kEHOBHMOAII = PMECEMJGJLN.get_Item(i);
			}
			else
			{
				kEHOBHMOAII = new KEHOBHMOAII(MKGFMCJGJAE.GHHMGPGKEBD());
				PMECEMJGJLN.Add(kEHOBHMOAII);
			}
			kEHOBHMOAII.PKBKGFGNFBL(HIBKDJPAJJJ.get_Item(i), MHACCJMAHDA);
		}
	}

	private void ILDNHBLNJJD(int BHAAKMGJOMC)
	{
		CFGKGAEFJNA.Clear();
		foreach (uint item in JDJGCJPNFKP.get_Item(BHAAKMGJOMC).GHCJAJHFNLD)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.LobbyAsmrGun))
			{
				CFGKGAEFJNA.Add(LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(item));
			}
		}
		GNBDCIDOEOL();
	}

	private void LJLBHHHFHMC(uint AGKADOCAFLD)
	{
		LHONFPJNNMK();
		AKBPICANAKD aKBPICANAKD = CJJHOMGHECB(AGKADOCAFLD);
		if (aKBPICANAKD != null)
		{
			GMDNMDHMKPM = AGKADOCAFLD;
			aKBPICANAKD.ABDJHMBFMBN(NGADOECMJMP: false);
		}
	}

	private void CNBGDDMMGDB()
	{
		JDJGCJPNFKP.Sort((OJOMBBPEAGF x, OJOMBBPEAGF y) => x.FDKMFJFIDEI.CompareTo(y.FDKMFJFIDEI));
	}

	private void FCIKANBDICL(Vector2 HIBJHKBGELE)
	{
		FFHGPIMDHOF();
	}

	private void IBDPDFBAEGP(uint GLMHFKJLMDP, uint KBNNPFBJMDN)
	{
		LIMHMBEIPAL CS_0024_003C_003E8__locals3 = new LIMHMBEIPAL();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.gunId = GLMHFKJLMDP;
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(CS_0024_003C_003E8__locals3.gunId);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.BBHADLCJJBB);
		checked
		{
			if (KBNNPFBJMDN == 2)
			{
				JDJKFDGCPJN jIKMHHMOFHD = lDLDDKKCPLH.HMOKBLLDINC();
				Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(lDLDDKKCPLH.IHCHOJFOAAJ, (int ret) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						_ = (int)unchecked((nuint)checked((nint)/*Error near IL_0003: Stack underflow*/));
						/*Error near IL_0004: Unknown opcode: 0xC1*/;
					}
					if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0019: stloc 55 (out-of-bounds)*/;
					if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0022: Stack underflow*/ <= /*Error near IL_0022: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0027: Not a type handle*/;
				}, jIKMHHMOFHD);
				return;
			}
			JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.EKBNLNNDDCP();
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(jDJKFDGCPJN.ODKBAMLOAGJ, 0L);
			if (num < jDJKFDGCPJN.EPGNAMCNAKN)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(unchecked(jDJKFDGCPJN.EPGNAMCNAKN - num));
				return;
			}
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(lDLDDKKCPLH.IHCHOJFOAAJ, jDJKFDGCPJN.ODKBAMLOAGJ, jDJKFDGCPJN.EPGNAMCNAKN, 1u, null, (int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					_ = (int)unchecked((nuint)checked((nint)/*Error near IL_0003: Stack underflow*/));
					/*Error near IL_0004: Unknown opcode: 0xC1*/;
				}
				if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0019: stloc 55 (out-of-bounds)*/;
				if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0022: Stack underflow*/ <= /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0027: Not a type handle*/;
			});
		}
	}

	private void CLADADELILG(DHOJPCCNEOG CHLOOJCBMLD)
	{
		CLADADELILG(CHLOOJCBMLD, FLAMEJAMMIM: false);
	}

	public AIBAAPGJFJA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private AKBPICANAKD CJJHOMGHECB(uint IDMPEAHPPAE)
	{
		for (int i = 0; i < ILFAGGCENAA.Count; i++)
		{
			if (ILFAGGCENAA.get_Item(i) != null && ILFAGGCENAA.get_Item(i).EJOEJOKBFHH == IDMPEAHPPAE)
			{
				return ILFAGGCENAA.get_Item(i);
			}
		}
		return null;
	}

	private int GDBGJNCPLCD(uint AJOLKBDEEKI)
	{
		for (int i = 0; i < CFGKGAEFJNA.Count; i++)
		{
			if (CFGKGAEFJNA.get_Item(i).KOPEKKOAHAD == AJOLKBDEEKI)
			{
				return i;
			}
		}
		return 0;
	}

	private void CIBHKKGJLFC()
	{
		IBHCOAFOJMJ();
		BGFEIFEDMPD();
		KDHEIGEDALA();
		OCBBOHJMAHD();
		PKGGFBKHGJG();
	}

	private void JIKMOCKCICP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			uint dOCHGPKIEIH = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			DOCHGPKIEIH = dOCHGPKIEIH;
			DBOFKIEBGDI(DOCHGPKIEIH);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LNOHEOJHFCJ(int LAHCNHCNEJI)
	{
		float num = 0.3f;
		CenterOnChild component = PLJEDFJFMII.transform.parent.parent.GetComponent<CenterOnChild>();
		if (component != null)
		{
			num = component.ItemYOffset;
		}
		for (int i = 0; i < GKJENAGNCJE.Count; i++)
		{
			_ = GKJENAGNCJE.get_Item(i).IIOABMACGMK.position;
			DHOJPCCNEOG dHOJPCCNEOG = GKJENAGNCJE.get_Item(i);
			dHOJPCCNEOG?.ICHHAKAJLBP().DOMoveY(dHOJPCCNEOG.BJAGIFNPHGP().y - (float)Mathf.Abs(i - LAHCNHCNEJI) * num, 0.3f);
		}
	}

	private int JGLGGECLCGP()
	{
		for (int i = 0; i < JDJGCJPNFKP.Count; i++)
		{
			if (Singleton<COGHNFFEMCF>.Instance.MNJLMKCHJGG(JDJGCJPNFKP.get_Item(i).FDKMFJFIDEI))
			{
				return i;
			}
		}
		return 0;
	}

	private void KDHEIGEDALA()
	{
		foreach (DHOJPCCNEOG item in GKJENAGNCJE)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < CFGKGAEFJNA.Count; i++)
		{
			DHOJPCCNEOG dHOJPCCNEOG = null;
			if (GKJENAGNCJE.Count > i)
			{
				dHOJPCCNEOG = GKJENAGNCJE.get_Item(i);
			}
			else
			{
				dHOJPCCNEOG = new DHOJPCCNEOG(PLJEDFJFMII.GHHMGPGKEBD());
				GKJENAGNCJE.Add(dHOJPCCNEOG);
			}
			dHOJPCCNEOG.AGHHMENBCAK(IDJOLHPECMD: true);
			dHOJPCCNEOG.PKBKGFGNFBL(CFGKGAEFJNA.get_Item(i), CLADADELILG);
		}
		CLADADELILG(GKJENAGNCJE.get_Item(0), FLAMEJAMMIM: true);
		EOOEAKLKFFK.enabled = true;
		if (CFGKGAEFJNA.Count <= 1)
		{
			EOOEAKLKFFK.enabled = false;
		}
		EOOEAKLKFFK.normalizedPosition = Vector2.zero;
		EOOEAKLKFFK.onValueChanged.AddListener(FCIKANBDICL);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MEKACOJJFEG()
	{
		for (int i = 0; i < ILFAGGCENAA.Count; i++)
		{
			ILFAGGCENAA.get_Item(i).CIDLCCCDLBH();
		}
	}

	private void IBHCOAFOJMJ()
	{
		GKJENAGNCJE.Clear();
		ILFAGGCENAA.Clear();
		DOCHGPKIEIH = 0u;
		GMDNMDHMKPM = 0u;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		OJOMBBPEAGF iAFDJEGAPCB = JDJGCJPNFKP.get_Item(JFDBEBMJNEE);
		((AKBPICANAKD)FDMMKGKDJHI.DMLAAAJAFLL).PKBKGFGNFBL(iAFDJEGAPCB, FILPLEFGBCM);
	}

	private void IIONGMDNNCC(uint GLMHFKJLMDP)
	{
	}

	private void AJNMOEOAKHG()
	{
		for (int i = 0; i < CFGKGAEFJNA.Count; i++)
		{
			if (GKJENAGNCJE.Count > i)
			{
				GKJENAGNCJE.get_Item(i).PKBKGFGNFBL(CFGKGAEFJNA.get_Item(i), CLADADELILG);
			}
		}
	}

	public bool FFHGPIMDHOF()
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < GKJENAGNCJE.Count; i++)
		{
			if (GKJENAGNCJE.get_Item(i).IGPOECLGNMN() == 1)
			{
				flag = true;
			}
			else if (GKJENAGNCJE.get_Item(i).IGPOECLGNMN() == 2)
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			if (HHNPECOBHKF.gameObject != null && HHNPECOBHKF.gameObject.activeSelf)
			{
				NGDMINAMOMD.SetTrigger("FadeIn");
			}
			else
			{
				HHNPECOBHKF.KJKHOEOBEPE(flag);
			}
			NKAMLLGEMNM = "FadeIn";
		}
		else
		{
			NKAMLLGEMNM = "FadeOut";
			NGDMINAMOMD.SetTrigger("FadeOut");
		}
		if (flag2)
		{
			if (OOLPOFCGFFB.gameObject != null && OOLPOFCGFFB.gameObject.activeSelf)
			{
				JPEJBKAJDJM.SetTrigger("FadeIn");
			}
			else
			{
				OOLPOFCGFFB.KJKHOEOBEPE(flag2);
			}
			IJMGODIEHOH = "FadeIn";
		}
		else
		{
			IJMGODIEHOH = "FadeOut";
			JPEJBKAJDJM.SetTrigger("FadeOut");
		}
		return true;
	}

	private void MEDLAEBJLDO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		for (int i = 0; i < GKJENAGNCJE.Count; i++)
		{
			if (num >= GKJENAGNCJE.Count)
			{
				break;
			}
			if (num == i)
			{
				GKJENAGNCJE.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: false);
				Singleton<COGHNFFEMCF>.Instance.DELMMHJEOLO(DOCHGPKIEIH);
				Singleton<COGHNFFEMCF>.Instance.OLBAKJKFDJI(DOCHGPKIEIH);
				JHHGFLILAGD(DOCHGPKIEIH).CIDLCCCDLBH();
				DOCHGPKIEIH = GKJENAGNCJE.get_Item(i).OMPKIALFHKL;
			}
			else
			{
				GKJENAGNCJE.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: true);
			}
		}
		LNOHEOJHFCJ(num);
		MEKACOJJFEG();
	}

	public static List<uint> CGNGGDFNEIJ(IList<IFDEINKBFDD> JEIPDPLKBEM)
	{
		List<uint> list = new List<uint>();
		foreach (IFDEINKBFDD item in JEIPDPLKBEM)
		{
			list.Add(item.OMPKIALFHKL);
		}
		return list;
	}

	private void FILPLEFGBCM(AKBPICANAKD CHLOOJCBMLD, bool FLAMEJAMMIM)
	{
		for (int i = 0; i < ILFAGGCENAA.Count; i++)
		{
			ILFAGGCENAA.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: true);
			if (!FLAMEJAMMIM && GMDNMDHMKPM == ILFAGGCENAA.get_Item(i).EJOEJOKBFHH)
			{
				Singleton<COGHNFFEMCF>.Instance.AIIHCNLPMEA(GMDNMDHMKPM);
				ILFAGGCENAA.get_Item(i).CIDLCCCDLBH();
			}
		}
		int bHAAKMGJOMC = 0;
		for (int j = 0; j < JDJGCJPNFKP.Count; j++)
		{
			if (JDJGCJPNFKP.get_Item(j).EJOEJOKBFHH == CHLOOJCBMLD.EJOEJOKBFHH)
			{
				bHAAKMGJOMC = j;
				break;
			}
		}
		GMDNMDHMKPM = CHLOOJCBMLD.EJOEJOKBFHH;
		CHLOOJCBMLD.ABDJHMBFMBN(NGADOECMJMP: false);
		ILDNHBLNJJD(bHAAKMGJOMC);
		KDHEIGEDALA();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HGBJMBGFFMM(GameObject PJIBLJBPEAO)
	{
		AOOAOGICJHL = !AOOAOGICJHL;
		EOPNBNLBOEJ.KJKHOEOBEPE(AOOAOGICJHL);
		PlayerPrefs.SetInt("EnableEndAsmrToQuitGame", AOOAOGICJHL ? 1 : 0);
	}

	private void HHKEOJIFMNO()
	{
		LPFIEHKAMEI();
		JDJGCJPNFKP.Clear();
		LKPKEOCIFAI.HFHLFPFBNEK.ForcePreLoadAll();
		foreach (OJOMBBPEAGF item in LKPKEOCIFAI.HFHLFPFBNEK.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.FDKMFJFIDEI, HOMJKCMHFCE.AMIMOHLAOML.LobbyAsmrScene))
			{
				JDJGCJPNFKP.Add(LKPKEOCIFAI.HFHLFPFBNEK.GetDataById(item.FDKMFJFIDEI));
			}
		}
		HIBKDJPAJJJ.Clear();
		string[] array = LKPKEOCIFAI.IHMIGPPBMCB.ICEKCMGNAFI.Split(',');
		foreach (string s in array)
		{
			HIBKDJPAJJJ.Add(int.Parse(s));
		}
		CNBGDDMMGDB();
		GMDNMDHMKPM = JDJGCJPNFKP.get_Item(0).FDKMFJFIDEI;
		ILDNHBLNJJD(0);
		AOOAOGICJHL = PlayerPrefs.GetInt("EnableEndAsmrToQuitGame", 0) > 0;
	}

	private int PMBMOGKFEHA(uint IDMPEAHPPAE)
	{
		for (int i = 0; i < ILFAGGCENAA.Count; i++)
		{
			if (ILFAGGCENAA.get_Item(i).EJOEJOKBFHH == IDMPEAHPPAE)
			{
				return i;
			}
		}
		return 0;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PLJEDFJFMII = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentChr");
		MKGFMCJGJAE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTimeList");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		NNFLLKFHBFP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpSceneList");
		EOPNBNLBOEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgChoose");
		COFGFDLACGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgChoose");
		EOOEAKLKFFK = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRectChr");
		JCFJELMPNKC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRectScene");
		HHNPECOBHKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransChrNewLeft");
		OOLPOFCGFFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransChrNewRight");
		PNDGCKADKNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransSceneNewLeft");
		KOENKMMEHKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransSceneNewRight");
		NGDMINAMOMD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimatorChrNewLeft");
		JPEJBKAJDJM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimatorChrNewRight");
		IACNBKGFAIL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimatorSceneNewLeft");
		FOEOLFMKMOJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimatorSceneNewRight");
		EDFEBLJJHDB = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroupChrLeft");
		EKBKOKHIBEO = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroupChrRight");
		AAKNIDHPGGP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroupSceneLeft");
		EGGLLFNOBMA = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroupSceneRight");
		AMPFNLKFBNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTipL");
		KFABMAKICCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTipR");
		PAECPLKGGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTipL_1");
		PAJDGCEBFNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTipR_1");
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = NOBJCPKKCJJ;
		MHCKECCEIAH.DCCGIKDBLPO(COFGFDLACGJ).onClick = HGBJMBGFFMM;
		MLMKNPCIAIB(41324u, MEDLAEBJLDO);
	}

	private void GNBDCIDOEOL()
	{
		EJGAIDCPGGM CS_0024_003C_003E8__locals4 = new EJGAIDCPGGM();
		CS_0024_003C_003E8__locals4.gunSortList = new List<uint>();
		foreach (OJOMBBPEAGF item in JDJGCJPNFKP)
		{
			if (item.FDKMFJFIDEI == GMDNMDHMKPM)
			{
				CS_0024_003C_003E8__locals4.gunSortList = new List<uint>(item.GHCJAJHFNLD);
			}
		}
		CFGKGAEFJNA.Sort((IFDEINKBFDD x, IFDEINKBFDD y) =>
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(x.KOPEKKOAHAD);
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(y.KOPEKKOAHAD);
			if (eOICOPLMKAL == null && eOICOPLMKAL2 != null)
			{
				return 1;
			}
			if (eOICOPLMKAL != null && eOICOPLMKAL2 == null)
			{
				return -1;
			}
			int num = Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(y.KOPEKKOAHAD).CompareTo(Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(x.KOPEKKOAHAD));
			if (num != 0)
			{
				return num;
			}
			int num2 = Singleton<COGHNFFEMCF>.Instance.CPIHPIMHCJP(y.KOPEKKOAHAD).CompareTo(Singleton<COGHNFFEMCF>.Instance.CPIHPIMHCJP(x.KOPEKKOAHAD));
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = CS_0024_003C_003E8__locals4.gunSortList.IndexOf(x.KOPEKKOAHAD);
			int num4 = CS_0024_003C_003E8__locals4.gunSortList.IndexOf(y.KOPEKKOAHAD);
			if (num3 == -1 && num4 == -1)
			{
				return 0;
			}
			if (num3 == -1)
			{
				return 1;
			}
			return (num4 == -1) ? (-1) : num4.CompareTo(num3);
		});
	}

	public static List<uint> CGNGGDFNEIJ(IList<OJOMBBPEAGF> FJLHDIFMEGL)
	{
		List<uint> list = new List<uint>();
		foreach (OJOMBBPEAGF item in FJLHDIFMEGL)
		{
			list.Add(item.EJOEJOKBFHH);
		}
		return list;
	}

	private void AIJFPPFGKEO()
	{
		int num = JGLGGECLCGP();
		if (ILFAGGCENAA.Count > num)
		{
			FILPLEFGBCM(ILFAGGCENAA.get_Item(num), FLAMEJAMMIM: true);
		}
		if (PMECEMJGJLN.Count > 0)
		{
			MHACCJMAHDA(PMECEMJGJLN.get_Item(0));
		}
	}

	private void CLADADELILG(DHOJPCCNEOG CHLOOJCBMLD, bool FLAMEJAMMIM)
	{
		JICJIHDAKCD CS_0024_003C_003E8__locals7 = new JICJIHDAKCD();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (CHLOOJCBMLD.BOAHBDADKAJ && CHLOOJCBMLD.FMBBBMOGKDM())
		{
			Singleton<COGHNFFEMCF>.Instance.DELMMHJEOLO(CHLOOJCBMLD.OMPKIALFHKL);
			CHLOOJCBMLD.CIDLCCCDLBH();
			MEKACOJJFEG();
			CJDCEJCNAHE(CHLOOJCBMLD);
			return;
		}
		if (CHLOOJCBMLD.BOAHBDADKAJ && CHLOOJCBMLD.AMMJFAPAHIL())
		{
			CHLOOJCBMLD.CIDLCCCDLBH();
			MEKACOJJFEG();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800610));
			return;
		}
		if (CHLOOJCBMLD.BOAHBDADKAJ)
		{
			Singleton<COGHNFFEMCF>.Instance.DELMMHJEOLO(CHLOOJCBMLD.OMPKIALFHKL);
			Singleton<COGHNFFEMCF>.Instance.OLBAKJKFDJI(CHLOOJCBMLD.OMPKIALFHKL);
			CHLOOJCBMLD.CIDLCCCDLBH();
			MEKACOJJFEG();
			Singleton<COGHNFFEMCF>.Instance.DMPKKPBBBNO(CHLOOJCBMLD.OMPKIALFHKL, FEEFGDIOMCD);
			return;
		}
		for (int i = 0; i < GKJENAGNCJE.Count; i++)
		{
			GKJENAGNCJE.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: true);
			if (!FLAMEJAMMIM && DOCHGPKIEIH == GKJENAGNCJE.get_Item(i).OMPKIALFHKL)
			{
				Singleton<COGHNFFEMCF>.Instance.DELMMHJEOLO(DOCHGPKIEIH);
				Singleton<COGHNFFEMCF>.Instance.OLBAKJKFDJI(DOCHGPKIEIH);
				GKJENAGNCJE.get_Item(i).CIDLCCCDLBH();
				MEKACOJJFEG();
			}
		}
		CS_0024_003C_003E8__locals7.indexSelect = 0;
		for (int j = 0; j < CFGKGAEFJNA.Count; j++)
		{
			if (CFGKGAEFJNA.get_Item(j).KOPEKKOAHAD == CHLOOJCBMLD.OMPKIALFHKL)
			{
				CS_0024_003C_003E8__locals7.indexSelect = j;
				break;
			}
		}
		Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CHLOOJCBMLD.OMPKIALFHKL);
		CHLOOJCBMLD.ABDJHMBFMBN(NGADOECMJMP: false);
		DOCHGPKIEIH = CHLOOJCBMLD.OMPKIALFHKL;
		LIKMPCPKANB?.OFCHJEBIIKP();
		LIKMPCPKANB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object obj) =>
		{
			CenterOnChild component = CS_0024_003C_003E8__locals7._003C_003E4__this.PLJEDFJFMII.transform.parent.parent.GetComponent<CenterOnChild>();
			if (component != null)
			{
				component.OGJIHCFKCNO(CS_0024_003C_003E8__locals7.indexSelect);
				CS_0024_003C_003E8__locals7._003C_003E4__this.LNOHEOJHFCJ(CS_0024_003C_003E8__locals7.indexSelect);
			}
		});
	}

	private void CJDCEJCNAHE(DHOJPCCNEOG OIAPNLFMIFI)
	{
		MLEOECKOGBK CS_0024_003C_003E8__locals28 = new MLEOECKOGBK();
		CS_0024_003C_003E8__locals28.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals28._003C_003E4__this = this;
		CS_0024_003C_003E8__locals28.param = new GEHCGJHFGJE.OFGMPOPKMIK();
		CS_0024_003C_003E8__locals28.param.GLMHFKJLMDP = CS_0024_003C_003E8__locals28.item.OMPKIALFHKL;
		CS_0024_003C_003E8__locals28.param.KBNNPFBJMDN = 2u;
		CS_0024_003C_003E8__locals28.param.FGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(800620);
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DOCHGPKIEIH);
		OJOMBBPEAGF dataById2 = LKPKEOCIFAI.HFHLFPFBNEK.GetDataById(GMDNMDHMKPM);
		CS_0024_003C_003E8__locals28.param.JMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(800607, dataById.NKJEENJHGMG.EFBNCCHMFCE, dataById2.IIJBODGJBOG.EFBNCCHMFCE);
		CS_0024_003C_003E8__locals28.param.HOGJIIKOOPL = (uint payType) =>
		{
			PGDABCFBEGJ CS_0024_003C_003E8__locals31 = new PGDABCFBEGJ();
			CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals28;
			CS_0024_003C_003E8__locals31.payType = payType;
			if (!Singleton<COGHNFFEMCF>.Instance.KBEPLPLPNDL(CS_0024_003C_003E8__locals28.item.MJIOEDAMNJH.BBHADLCJJBB))
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(900621), null, (object d) =>
				{
					CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.IBDPDFBAEGP(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.item.OMPKIALFHKL, CS_0024_003C_003E8__locals31.payType);
				});
			}
			else
			{
				CS_0024_003C_003E8__locals28._003C_003E4__this.IBDPDFBAEGP(CS_0024_003C_003E8__locals28.item.OMPKIALFHKL, CS_0024_003C_003E8__locals31.payType);
			}
		};
		CS_0024_003C_003E8__locals28.param.AIBNFEKMOOA = () =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.IIONGMDNNCC(CS_0024_003C_003E8__locals28.param.GLMHFKJLMDP);
		};
		CS_0024_003C_003E8__locals28.param.MJGBAMNKGOK = () =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.IIONGMDNNCC(CS_0024_003C_003E8__locals28.param.GLMHFKJLMDP);
		};
		CS_0024_003C_003E8__locals28.param.BIICKPLMPCK = () =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.IIONGMDNNCC(CS_0024_003C_003E8__locals28.param.GLMHFKJLMDP);
		};
		CS_0024_003C_003E8__locals28.item.CIDLCCCDLBH();
		MEKACOJJFEG();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMRDoubleCheckDialog, CS_0024_003C_003E8__locals28.param);
	}

	private void BGFEIFEDMPD()
	{
		NNFLLKFHBFP.FNDPOPNPFMI = KFPHNKPNIPP;
		NNFLLKFHBFP.PLPAJEHLGFB = IBKHNIKNMJB;
		List<uint> iMMMFJKCAHE = CGNGGDFNEIJ(JDJGCJPNFKP);
		NNFLLKFHBFP.EIIEDBELKHI(iMMMFJKCAHE);
		NNFLLKFHBFP.NDHGHLJMJKB = JDJGCJPNFKP.Count;
		NNFLLKFHBFP.OOBMAFNFHCM();
		NNFLLKFHBFP.PJLNOJGLAJF += (List<LoopGridViewItem> BPNAMLNEDMJ) =>
		{
			AIJFPPFGKEO();
			JICNEMENKGI();
		};
		JCFJELMPNKC.enabled = true;
		if (JDJGCJPNFKP.Count <= 1)
		{
			JCFJELMPNKC.enabled = false;
		}
	}

	public void FIGDMDNLEAF()
	{
		if (NKAMLLGEMNM == "FadeOut" && EDFEBLJJHDB.alpha == 0f)
		{
			HHNPECOBHKF.KJKHOEOBEPE(JLDANEKNAAH: false);
			EDFEBLJJHDB.alpha = 1f;
		}
		if (IJMGODIEHOH == "FadeOut" && EKBKOKHIBEO.alpha == 0f)
		{
			OOLPOFCGFFB.KJKHOEOBEPE(JLDANEKNAAH: false);
			EKBKOKHIBEO.alpha = 1f;
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		AKBPICANAKD item = (AKBPICANAKD)(FJBGLHBOJJI.DMLAAAJAFLL = new AKBPICANAKD(FJBGLHBOJJI.HEBBAPGFALO));
		ILFAGGCENAA.Add(item);
	}

	[CompilerGenerated]
	private void IAJJPDHMPPL(List<LoopGridViewItem> BPNAMLNEDMJ)
	{
		AIJFPPFGKEO();
		JICNEMENKGI();
	}

	private void GLBLLKEEIEC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			uint gMDNMDHMKPM = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			GMDNMDHMKPM = gMDNMDHMKPM;
			LJLBHHHFHMC(GMDNMDHMKPM);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		HHKEOJIFMNO();
		CIBHKKGJLFC();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (AKBPICANAKD item in ILFAGGCENAA)
		{
			Singleton<COGHNFFEMCF>.Instance.AIIHCNLPMEA(item.EJOEJOKBFHH);
		}
		foreach (DHOJPCCNEOG item2 in GKJENAGNCJE)
		{
			item2.MHEEICBDOEE();
		}
		GKJENAGNCJE.Clear();
		foreach (AKBPICANAKD item3 in ILFAGGCENAA)
		{
			item3.MHEEICBDOEE();
		}
		ILFAGGCENAA.Clear();
		foreach (KEHOBHMOAII item4 in PMECEMJGJLN)
		{
			item4.MHEEICBDOEE();
		}
		PMECEMJGJLN.Clear();
		CFGKGAEFJNA.Clear();
		JDJGCJPNFKP.Clear();
		HIBKDJPAJJJ.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: false);
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void JBGFNIKMEJL(uint GLMHFKJLMDP)
	{
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		DHOJPCCNEOG dHOJPCCNEOG = JHHGFLILAGD(GLMHFKJLMDP);
		dHOJPCCNEOG.PKBKGFGNFBL(dHOJPCCNEOG.MJIOEDAMNJH, CLADADELILG);
		dHOJPCCNEOG.EDJMGGBGAOM();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260409));
	}
}
