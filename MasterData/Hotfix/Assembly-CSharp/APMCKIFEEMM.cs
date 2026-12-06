using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APMCKIFEEMM
{
	public class ELCPGOEBELE
	{
		[CompilerGenerated]
		private sealed class HDGNJBMCIBP
		{
			public Action<NAEGHKDNIMK> callback;

			public NAEGHKDNIMK idx;

			internal void IONALCKIEOG(GameObject go)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020027);
				callback?.Invoke(idx);
			}

			public HDGNJBMCIBP()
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

		public Transform IIOABMACGMK;

		public Text DCLHIBHKHKB;

		public NAEGHKDNIMK OGDJMLEPNMA;

		public GFButton LGIJLGKEHGO;

		public Transform MNIMDPJAEFF;

		public Text ALECGJNLLNK;

		public ELCPGOEBELE(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			DCLHIBHKHKB = IIHMKDNGOAA.Find("GrpLayout/Text_Name").GetComponent<Text>();
			LGIJLGKEHGO = IIHMKDNGOAA.GetComponent<GFButton>();
			MNIMDPJAEFF = IIHMKDNGOAA.Find("GrpLayout/Trans_SelNum");
			ALECGJNLLNK = IIHMKDNGOAA.Find("GrpLayout/Trans_SelNum/Text_Num").GetComponent<Text>();
		}

		public void PKBKGFGNFBL(NAEGHKDNIMK OGDJMLEPNMA, Action<NAEGHKDNIMK> JJKNCOLEFOO)
		{
			HDGNJBMCIBP CS_0024_003C_003E8__locals7 = new HDGNJBMCIBP();
			CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
			CS_0024_003C_003E8__locals7.idx = OGDJMLEPNMA;
			if (!(DCLHIBHKHKB == null))
			{
				this.OGDJMLEPNMA = CS_0024_003C_003E8__locals7.idx;
				if (CS_0024_003C_003E8__locals7.idx == NAEGHKDNIMK.Bag)
				{
					DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016002);
				}
				else if (CS_0024_003C_003E8__locals7.idx == NAEGHKDNIMK.AttachmentRepo)
				{
					DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(2021015);
				}
				else
				{
					DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016003);
				}
				MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: false);
				MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject go) =>
				{
					CGBMGEDJEOK.GIHGGCIHBLK(1020027);
					CS_0024_003C_003E8__locals7.callback?.Invoke(CS_0024_003C_003E8__locals7.idx);
				};
			}
		}

		public void NKKEJDKGIKJ(NAEGHKDNIMK OGDJMLEPNMA)
		{
			LGIJLGKEHGO.interactable = this.OGDJMLEPNMA != OGDJMLEPNMA;
		}

		public void EOKNLCFCHHI(int INBEPFFJIJG)
		{
			MNIMDPJAEFF.KJKHOEOBEPE(INBEPFFJIJG > 0);
			ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		}
	}

	public enum NAEGHKDNIMK
	{
		Bag,
		Repo,
		AttachmentRepo
	}

	public struct GIJNEECDFKB
	{
		public MHJIIPMGNOD.LIPHEECJHFF LIIAEDJDEMG;

		public int CCFNJIAIHMB;
	}

	[CompilerGenerated]
	private sealed class BAEPBLHMKNG
	{
		public APMCKIFEEMM _003C_003E4__this;

		public int index;

		public CKCFMAAMCKC data;

		public BAEPBLHMKNG()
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

		internal void LPIHDCPGEPE(CKCFMAAMCKC o)
		{
			if (_003C_003E4__this.KCKNJPGCGPO.get_Item(index).LIIAEDJDEMG != null && _003C_003E4__this.KCKNJPGCGPO.get_Item(index).LIIAEDJDEMG.BBIPLPPPFFN != null && _003C_003E4__this.KCKNJPGCGPO.get_Item(index).LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				NJEDNGHNLKB oIAPNLFMIFI = _003C_003E4__this.KCKNJPGCGPO.get_Item(index).LIIAEDJDEMG.BBIPLPPPFFN;
				if (!Singleton<MHJIIPMGNOD>.Instance.BHMPNGPGICN(oIAPNLFMIFI))
				{
					int num = Singleton<MHJIIPMGNOD>.Instance.JAKNNKIEINK(oIAPNLFMIFI);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2016028, num));
					return;
				}
				if (_003C_003E4__this.LGHEHHLICOH(_003C_003E4__this.KCKNJPGCGPO.get_Item(index), out var _))
				{
					_003C_003E4__this.ONACPJFHKGB(index);
					return;
				}
				data.NHLDJLPAAAP(HKFCBABODJJ: true);
				data.JPBFDHKMANG(_003C_003E4__this.KCKNJPGCGPO.get_Item(index).LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG, 1u);
				_003C_003E4__this.CJBBINCAKED.Add(new GIJNEECDFKB
				{
					LIIAEDJDEMG = _003C_003E4__this.KCKNJPGCGPO.get_Item(index),
					CCFNJIAIHMB = 1
				});
				_003C_003E4__this.EOEDJAKPDKB();
				_003C_003E4__this.IPJPAEIELIM();
				_003C_003E4__this.ONACPJFHKGB(index);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GJJPHNIBOFA
	{
		public GOHMINAOAOF VARIABLE;

		public APMCKIFEEMM _003C_003E4__this;

		public GJJPHNIBOFA()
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

		internal void NLLOPGILGCM()
		{
			_003C_003E4__this.OICBBCENBPF(VARIABLE.IHCHOJFOAAJ);
		}
	}

	private NAEGHKDNIMK NKKCFMJDIBA;

	private uint NLPILKLNBHB;

	private List<ELCPGOEBELE> OKPLFIEIIFJ = new List<ELCPGOEBELE>();

	private List<FOAFPJAKBOK> OPDGBAONPKL = new List<FOAFPJAKBOK>();

	private List<MHJIIPMGNOD.LIPHEECJHFF> KCKNJPGCGPO = new List<MHJIIPMGNOD.LIPHEECJHFF>();

	private IIHJOOOFPJD KAAGAHCGANB;

	private List<GIJNEECDFKB> CJBBINCAKED = new List<GIJNEECDFKB>();

	private List<CBCGPNPIKAL> IPAHAPFCOOF = new List<CBCGPNPIKAL>();

	private ComScreenItemV2ESDecompose DEHEFBAMMLN;

	private ComScreenItemV2ESDecomposeQuickSelect HJFFKGALLIE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EPMPLPGCNAN;

	private RectTransform OLNINAMODGP;

	private RectTransform NPDJKABGFOL;

	private ScrollListChild CEMOKBKNCON;

	private Button FFMKDNNFBBH;

	private RectTransform KIHJEJEMBHA;

	private Component OMKHJKKKEJD;

	private ScrollListChild DFODLJMGCHH;

	private RectTransform GJMDOHFJFNC;

	private SuperGridScrollerController HNLFPGCFDHA;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild KOCBNKNKOKE;

	private RectTransform JJCGIKMOGBP;

	private GFButton FEPDFBIILOA;

	private GFButton HONOAHFJHBI;

	private Text NKENJGLABDJ;

	private RectTransform JJGICLFADDA;

	private RectTransform IHHLKNKHNCH;

	private Button OJMKLPFNPGO;

	private RectTransform LPEKIJFCABE;

	private RectTransform BIADDINIJDP;

	private RectTransform GNFHEGJOLAO;

	private RectTransform OHKMBHIGNEL;

	private RectTransform PHIJCOMPJDD;

	private RectTransform AMLBPPMBDJG;

	private Text POLLHGLNHMB;

	public APMCKIFEEMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FJIKJLHJPHK();
		if (Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH())
		{
			KALMPPANKPA();
			LGOHPMEMAEA();
			CJGDHKHIICA();
			HNLFPGCFDHA.FNDPOPNPFMI = FNANMLEHKGM;
			HNLFPGCFDHA.PLPAJEHLGFB = KFJLLEGNJFH;
		}
	}

	public void ONACPJFHKGB(int OGDJMLEPNMA)
	{
		if (KAAGAHCGANB == null)
		{
			KAAGAHCGANB = new IIHJOOOFPJD(KOCBNKNKOKE.GHHMGPGKEBD(), new GMJFGFBCAMH());
		}
		if (OGDJMLEPNMA < 0 || OGDJMLEPNMA >= KCKNJPGCGPO.Count)
		{
			KAAGAHCGANB.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.Decompose);
			return;
		}
		JIBNNNKHFIB lIIAEDJDEMG = KCKNJPGCGPO.get_Item(OGDJMLEPNMA).LIIAEDJDEMG;
		if (lIIAEDJDEMG == null || lIIAEDJDEMG.BBIPLPPPFFN == null || lIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0 || lIIAEDJDEMG.BBIPLPPPFFN.PLOJGEPEHHL == 0)
		{
			KAAGAHCGANB.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.Decompose);
		}
		else
		{
			KAAGAHCGANB.PKBKGFGNFBL(lIIAEDJDEMG.BBIPLPPPFFN, IIHJOOOFPJD.FDODPNKJOIB.Decompose, null);
		}
	}

	public void OOBMAFNFHCM()
	{
		FJIKJLHJPHK();
		if (Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH())
		{
			CJBBINCAKED.Clear();
			AGOKPEHJKJG();
			KGLAKJPCAEL();
			IPJPAEIELIM();
			ONACPJFHKGB(-1);
		}
	}

	private void NHOFCCEMPGK(GameObject PJIBLJBPEAO)
	{
		if (KCKNJPGCGPO == null || KCKNJPGCGPO.Count == 0)
		{
			return;
		}
		int kBKPDLKEFFC = PBBMEIPGCLC();
		int num = 0;
		for (int i = 0; i < KCKNJPGCGPO.Count; i++)
		{
			MHJIIPMGNOD.LIPHEECJHFF lIIAEDJDEMG = KCKNJPGCGPO.get_Item(i);
			if (GCDPNEAGMIC(lIIAEDJDEMG, kBKPDLKEFFC) && !LGHEHHLICOH(lIIAEDJDEMG, out var _))
			{
				NJEDNGHNLKB nJEDNGHNLKB = lIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN;
				CJBBINCAKED.Add(new GIJNEECDFKB
				{
					LIIAEDJDEMG = lIIAEDJDEMG,
					CCFNJIAIHMB = nJEDNGHNLKB.PLOJGEPEHHL
				});
				num++;
			}
		}
		if (num > 0)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220077));
			EOEDJAKPDKB();
			IPJPAEIELIM();
			HNLFPGCFDHA.OOBMAFNFHCM();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2016027));
		}
	}

	private void PCCDJODHHBP()
	{
		if (IJCDLKEBHKG() && !(DEHEFBAMMLN == null))
		{
			KCKNJPGCGPO = (DEHEFBAMMLN.FNOOFEDENDP() as List<MHJIIPMGNOD.LIPHEECJHFF>) ?? KCKNJPGCGPO;
			MNCKMCIDAGP();
		}
	}

	public void HBJMHOHCLGO(NAEGHKDNIMK OGDJMLEPNMA)
	{
		NKKCFMJDIBA = OGDJMLEPNMA;
		foreach (ELCPGOEBELE item in OKPLFIEIIFJ)
		{
			item.NKKEJDKGIKJ(OGDJMLEPNMA);
		}
		FCFMOMLLKHN();
		OICBBCENBPF(NLPILKLNBHB);
	}

	private void ONHOJMCJBDJ()
	{
		PAMDEGMEKAI();
	}

	private void LILKMONOCOM()
	{
		List<MHJIIPMGNOD.LIPHEECJHFF> list = Singleton<MHJIIPMGNOD>.Instance.IJDACKEDNOL(PKIEJKEKPPM(), NLPILKLNBHB);
		IKLJHKJBIOF();
		if (IJCDLKEBHKG() && DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.JGEDLLCEHIL(KGAPDEDCOPE());
			DEHEFBAMMLN.ELJBEGGFCNM(list);
			DEHEFBAMMLN.LGCNDICBEGJ();
			KCKNJPGCGPO = (DEHEFBAMMLN.FNOOFEDENDP() as List<MHJIIPMGNOD.LIPHEECJHFF>) ?? list;
		}
		else
		{
			KCKNJPGCGPO = list;
		}
		MNCKMCIDAGP();
	}

	private void KFJLLEGNJFH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BAEPBLHMKNG CS_0024_003C_003E8__locals39 = new BAEPBLHMKNG();
		CS_0024_003C_003E8__locals39._003C_003E4__this = this;
		CS_0024_003C_003E8__locals39.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals39.index < 0 || CS_0024_003C_003E8__locals39.index >= KCKNJPGCGPO.Count)
		{
			return;
		}
		CS_0024_003C_003E8__locals39.data = OIAPNLFMIFI.DMLAAAJAFLL as CKCFMAAMCKC;
		if (CS_0024_003C_003E8__locals39.data == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals39.data.KBGFKBENPFD(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index));
		uint NADOJKECFLI = 0u;
		bool flag = LGHEHHLICOH(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index), out NADOJKECFLI);
		CS_0024_003C_003E8__locals39.data.NHLDJLPAAAP(flag);
		if (flag && KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG != null && KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN != null)
		{
			CS_0024_003C_003E8__locals39.data.JPBFDHKMANG(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG, NADOJKECFLI);
		}
		CS_0024_003C_003E8__locals39.data.BLIEONLPDPM((CKCFMAAMCKC o) =>
		{
			if (CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG != null && CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN != null && CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				NJEDNGHNLKB oIAPNLFMIFI = CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN;
				uint NADOJKECFLI2;
				if (!Singleton<MHJIIPMGNOD>.Instance.BHMPNGPGICN(oIAPNLFMIFI))
				{
					int num = Singleton<MHJIIPMGNOD>.Instance.JAKNNKIEINK(oIAPNLFMIFI);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2016028, num));
				}
				else if (CS_0024_003C_003E8__locals39._003C_003E4__this.LGHEHHLICOH(CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index), out NADOJKECFLI2))
				{
					CS_0024_003C_003E8__locals39._003C_003E4__this.ONACPJFHKGB(CS_0024_003C_003E8__locals39.index);
				}
				else
				{
					CS_0024_003C_003E8__locals39.data.NHLDJLPAAAP(HKFCBABODJJ: true);
					CS_0024_003C_003E8__locals39.data.JPBFDHKMANG(CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index).LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG, 1u);
					CS_0024_003C_003E8__locals39._003C_003E4__this.CJBBINCAKED.Add(new GIJNEECDFKB
					{
						LIIAEDJDEMG = CS_0024_003C_003E8__locals39._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals39.index),
						CCFNJIAIHMB = 1
					});
					CS_0024_003C_003E8__locals39._003C_003E4__this.EOEDJAKPDKB();
					CS_0024_003C_003E8__locals39._003C_003E4__this.IPJPAEIELIM();
					CS_0024_003C_003E8__locals39._003C_003E4__this.ONACPJFHKGB(CS_0024_003C_003E8__locals39.index);
				}
			}
		});
	}

	private CBCGPNPIKAL ADJIFNKMMKP(int JFDBEBMJNEE)
	{
		if (IPAHAPFCOOF.Count <= JFDBEBMJNEE)
		{
			IPAHAPFCOOF.Add(new CBCGPNPIKAL(CEMOKBKNCON.GHHMGPGKEBD()));
		}
		return IPAHAPFCOOF.get_Item(JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void MLIENLBGHIC()
	{
		OICBBCENBPF(0u);
	}

	private static void LBNNOEMLIEK(Dictionary<uint, uint> DECAGDKJDGM, CMEANPILAEG ADLMBONPCGK, uint CCFNJIAIHMB)
	{
		if (ADLMBONPCGK?.KPBJICKPPDG == null || CCFNJIAIHMB == 0)
		{
			return;
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = ADLMBONPCGK.KPBJICKPPDG;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count && i < jHCFGJPMEPJ.DNKINNAGKKE.Count; i++)
		{
			uint key = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint num = jHCFGJPMEPJ.DNKINNAGKKE[i] * CCFNJIAIHMB;
			if (DECAGDKJDGM.ContainsKey(key))
			{
				DECAGDKJDGM.get_Item(key) += num;
			}
			else
			{
				DECAGDKJDGM.set_Item(key, num);
			}
		}
	}

	private HJIDLMLOJGF PKIEJKEKPPM()
	{
		return GBEOEFOEOHG(NKKCFMJDIBA);
	}

	public void MJMFLBMPDBH(ulong EBPECFDFKJL, int CCFNJIAIHMB)
	{
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0 && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG == EBPECFDFKJL)
			{
				if (CCFNJIAIHMB <= 0)
				{
					CJBBINCAKED.RemoveAt(i);
					break;
				}
				GIJNEECDFKB value = CJBBINCAKED.get_Item(i);
				value.CCFNJIAIHMB = CCFNJIAIHMB;
				CJBBINCAKED.set_Item(i, value);
				break;
			}
		}
		foreach (LoopGridViewItem item in HNLFPGCFDHA.MPMPDFCPKKC())
		{
			if (item.DMLAAAJAFLL is CKCFMAAMCKC { FEGHKMHMHPE: not null } cKCFMAAMCKC && cKCFMAAMCKC.FEGHKMHMHPE.MEGFONCMLPG == EBPECFDFKJL)
			{
				cKCFMAAMCKC.JPBFDHKMANG(EBPECFDFKJL, (uint)CCFNJIAIHMB);
				if (CCFNJIAIHMB <= 0)
				{
					cKCFMAAMCKC.NHLDJLPAAAP(HKFCBABODJJ: false);
					ONACPJFHKGB(-1);
				}
			}
		}
		EOEDJAKPDKB();
		IPJPAEIELIM();
	}

	private void MJFIDMOMEDK(Dictionary<uint, uint> DECAGDKJDGM, NJEDNGHNLKB OIAPNLFMIFI, int CCFNJIAIHMB)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.LPPNHNIELOA != 0 && CCFNJIAIHMB > 0)
		{
			CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
			LBNNOEMLIEK(DECAGDKJDGM, dataById, (uint)CCFNJIAIHMB);
			OOJNNOPGANP(DECAGDKJDGM, OIAPNLFMIFI);
		}
	}

	private void AENPKEODFAB()
	{
		Dictionary<uint, uint> dictionary = BIGJJONPBGP();
		bool flag = dictionary.Count > 0;
		foreach (CBCGPNPIKAL item in IPAHAPFCOOF)
		{
			item?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		NPDJKABGFOL.EJIOKCJNFOL(flag);
		OLNINAMODGP.EJIOKCJNFOL(!flag);
		if (flag)
		{
			List<uint> list = new List<uint>(dictionary.Keys);
			list.Sort((uint a, uint b) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b);
				int value = dataById?.IILPPJKCLIO ?? 0;
				int num3 = (dataById2?.IILPPJKCLIO ?? 0).CompareTo(value);
				return (num3 != 0) ? num3 : a.CompareTo(b);
			});
			for (int num = 0; num < list.Count; num++)
			{
				uint num2 = list.get_Item(num);
				CBCGPNPIKAL cBCGPNPIKAL = ADJIFNKMMKP(num);
				cBCGPNPIKAL.AGHHMENBCAK(IDJOLHPECMD: true);
				cBCGPNPIKAL.PKBKGFGNFBL(num2, dictionary.get_Item(num2));
			}
		}
	}

	private static HJIDLMLOJGF GBEOEFOEOHG(NAEGHKDNIMK OGDJMLEPNMA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (2 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private int PBBMEIPGCLC()
	{
		if (HJFFKGALLIE == null)
		{
			return 5;
		}
		int sortId = HJFFKGALLIE.SortId;
		if (sortId <= 0)
		{
			return 5;
		}
		return sortId;
	}

	public void EKNNPBIMELD(ulong EBPECFDFKJL)
	{
		MJMFLBMPDBH(EBPECFDFKJL, 0);
	}

	public void EOEDJAKPDKB()
	{
		foreach (FOAFPJAKBOK item in OPDGBAONPKL)
		{
			if (item.IMOJDBGBFMP == 0)
			{
				item.EOKNLCFCHHI(CJBBINCAKED.Count);
				continue;
			}
			GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(item.IMOJDBGBFMP, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			uint num = 0u;
			for (int i = 0; i < CJBBINCAKED.Count; i++)
			{
				if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
				{
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA);
					if (dataById2 != null && dataById.GAIODEHAMFI.Contains((uint)dataById2.NLCEOGLCJCH))
					{
						num++;
					}
				}
			}
			item.EOKNLCFCHHI((int)num);
		}
		foreach (ELCPGOEBELE item2 in OKPLFIEIIFJ)
		{
			uint num2 = 0u;
			for (int j = 0; j < CJBBINCAKED.Count; j++)
			{
				if (CJBBINCAKED.get_Item(j).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(j).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(j).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0 && LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CJBBINCAKED.get_Item(j).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA) != null && CJBBINCAKED.get_Item(j).LIIAEDJDEMG.PAPJDGEPNMB == GBEOEFOEOHG(item2.OGDJMLEPNMA))
				{
					num2++;
				}
			}
			item2.EOKNLCFCHHI((int)num2);
		}
	}

	private void EMDFGMDFJJJ()
	{
		bool flag = CJBBINCAKED.Count > 0;
		FFMKDNNFBBH.transform.parent.KJKHOEOBEPE(flag);
		KIHJEJEMBHA.KJKHOEOBEPE(!flag);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNone");
		NPDJKABGFOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostContent");
		CEMOKBKNCON = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CostContent");
		FFMKDNNFBBH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Decompose");
		KIHJEJEMBHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DecomposeDisabled");
		OMKHJKKKEJD = EBPOFLJGDIC.GMBACJEEACH<Component>("mSuperGridScrollerController_GrpCostList");
		DFODLJMGCHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftTab");
		GJMDOHFJFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LefttabContent");
		HNLFPGCFDHA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRightList");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		KOCBNKNKOKE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDetails");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		FEPDFBIILOA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BottomChoose");
		HONOAHFJHBI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BottomDecomposeList");
		NKENJGLABDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BottomNum");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		IHHLKNKHNCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreen1");
		OJMKLPFNPGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnQuickSelect");
		LPEKIJFCABE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreen2");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		PHIJCOMPJDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom_1");
		AMLBPPMBDJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTab");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
	}

	private bool KGAPDEDCOPE()
	{
		if (NLPILKLNBHB != 3)
		{
			return NLPILKLNBHB == 5;
		}
		return true;
	}

	private void IKLJHKJBIOF()
	{
		if (!(DEHEFBAMMLN == null))
		{
			bool flag = IJCDLKEBHKG();
			IHHLKNKHNCH.KJKHOEOBEPE(flag);
			DEHEFBAMMLN.KJKHOEOBEPE(flag);
			if (!flag)
			{
				DEHEFBAMMLN.mBtn_Close?.onClick.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private void FFPKPFAGNKJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ
			{
				HDELJFCBLNC = 2016023
			};
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			OOBMAFNFHCM();
		}
	}

	private bool GCDPNEAGMIC(MHJIIPMGNOD.LIPHEECJHFF LIIAEDJDEMG, int KBKPDLKEFFC)
	{
		if (LIIAEDJDEMG.LIIAEDJDEMG == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return false;
		}
		if (LIIAEDJDEMG.PAPJDGEPNMB == HJIDLMLOJGF.Bag && LIIAEDJDEMG.LIIAEDJDEMG.AEKKIFDNCHB)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null || dataById.LLHOLOLDGHL > KBKPDLKEFFC)
		{
			return false;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.BHMPNGPGICN(LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN))
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void GOOOGCEECBE(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideDecomposeDetailsDialog, CJBBINCAKED);
	}

	[CompilerGenerated]
	private void OOMDICKAOFI(GameObject BPHHALPPCME)
	{
		JJCGIKMOGBP.KJKHOEOBEPE(JLDANEKNAAH: false);
		PAMDEGMEKAI();
	}

	private void FJIKJLHJPHK()
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH();
		BIADDINIJDP.KJKHOEOBEPE(!flag);
		GNFHEGJOLAO.KJKHOEOBEPE(flag);
		OHKMBHIGNEL.KJKHOEOBEPE(flag);
		PHIJCOMPJDD.KJKHOEOBEPE(flag);
		AMLBPPMBDJG.KJKHOEOBEPE(flag);
	}

	public void AGOKPEHJKJG()
	{
		foreach (Transform item in DFODLJMGCHH.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		OPDGBAONPKL.Clear();
		OPDGBAONPKL.Add(new FOAFPJAKBOK(DFODLJMGCHH.GHHMGPGKEBD()));
		OPDGBAONPKL.get_Item(0).PKBKGFGNFBL(0u, () =>
		{
			OICBBCENBPF(0u);
		});
		using (List<GOHMINAOAOF>.Enumerator enumerator2 = LKPKEOCIFAI.KBEKDFCICLP.GetList().GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				GJJPHNIBOFA CS_0024_003C_003E8__locals6 = new GJJPHNIBOFA();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.VARIABLE = enumerator2.Current;
				if (CS_0024_003C_003E8__locals6.VARIABLE.JJCIMPDFNFE)
				{
					FOAFPJAKBOK fOAFPJAKBOK = new FOAFPJAKBOK(DFODLJMGCHH.GHHMGPGKEBD());
					OPDGBAONPKL.Add(fOAFPJAKBOK);
					fOAFPJAKBOK.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.VARIABLE.IHCHOJFOAAJ, () =>
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals6.VARIABLE.IHCHOJFOAAJ);
					});
				}
			}
		}
		FCFMOMLLKHN();
	}

	public void PAMDEGMEKAI()
	{
		CJBBINCAKED.Clear();
		EOEDJAKPDKB();
		IPJPAEIELIM();
		HNLFPGCFDHA.OOBMAFNFHCM();
		ONACPJFHKGB(-1);
	}

	private void POKIABAALLH(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		if (CJBBINCAKED.Count == 0)
		{
			return;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.HFMECIPLIPH(BIGJJONPBGP()))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2016026));
			return;
		}
		List<MHJIIPMGNOD.EDHILMPLMFF> list = new List<MHJIIPMGNOD.EDHILMPLMFF>();
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			GIJNEECDFKB gIJNEECDFKB = CJBBINCAKED.get_Item(i);
			if (gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG != null && gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				list.Add(new MHJIIPMGNOD.EDHILMPLMFF
				{
					PAPJDGEPNMB = gIJNEECDFKB.LIIAEDJDEMG.PAPJDGEPNMB,
					EBPECFDFKJL = gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
					DJAICNKPIGO = gIJNEECDFKB.LIIAEDJDEMG.DJAICNKPIGO,
					CCFNJIAIHMB = (uint)gIJNEECDFKB.CCFNJIAIHMB
				});
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.CJGBMPKPBGJ(list, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ
				{
					HDELJFCBLNC = 2016023
				};
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				OOBMAFNFHCM();
			}
		});
	}

	private bool IJCDLKEBHKG()
	{
		return true;
	}

	public void KGLAKJPCAEL()
	{
		foreach (Transform item in ACFMFOBCFFI.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		OKPLFIEIIFJ.Clear();
		ELCPGOEBELE eLCPGOEBELE = new ELCPGOEBELE(ACFMFOBCFFI.GHHMGPGKEBD());
		eLCPGOEBELE.PKBKGFGNFBL(NAEGHKDNIMK.Bag, HBJMHOHCLGO);
		OKPLFIEIIFJ.Add(eLCPGOEBELE);
		ELCPGOEBELE eLCPGOEBELE2 = new ELCPGOEBELE(ACFMFOBCFFI.GHHMGPGKEBD());
		eLCPGOEBELE2.PKBKGFGNFBL(NAEGHKDNIMK.Repo, HBJMHOHCLGO);
		OKPLFIEIIFJ.Add(eLCPGOEBELE2);
		ELCPGOEBELE eLCPGOEBELE3 = new ELCPGOEBELE(ACFMFOBCFFI.GHHMGPGKEBD());
		eLCPGOEBELE3.PKBKGFGNFBL(NAEGHKDNIMK.AttachmentRepo, HBJMHOHCLGO);
		OKPLFIEIIFJ.Add(eLCPGOEBELE3);
		HBJMHOHCLGO(NKKCFMJDIBA);
	}

	private Dictionary<uint, uint> BIGJJONPBGP()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			GIJNEECDFKB gIJNEECDFKB = CJBBINCAKED.get_Item(i);
			if (gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG != null && gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				MJFIDMOMEDK(dictionary, gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN, gIJNEECDFKB.CCFNJIAIHMB);
			}
		}
		return dictionary;
	}

	private void CJGDHKHIICA()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKDNNFBBH).onClick = POKIABAALLH;
		EMDFGMDFJJJ();
	}

	private void HFGHOEOFEME()
	{
		if (!(POLLHGLNHMB == null))
		{
			if (NLPILKLNBHB == 0)
			{
				POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016004);
				return;
			}
			GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(NLPILKLNBHB, ignoreEmpty: true);
			POLLHGLNHMB.text = ((dataById != null && dataById.MOLMKCBPIAH != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
	}

	private void MNCKMCIDAGP()
	{
		HNLFPGCFDHA.NDHGHLJMJKB = KCKNJPGCGPO.Count;
		HNLFPGCFDHA.OOBMAFNFHCM();
		EPMPLPGCNAN.EJIOKCJNFOL(KCKNJPGCGPO.Count == 0);
		JJGICLFADDA.EJIOKCJNFOL(KCKNJPGCGPO.Count > 0);
		ONACPJFHKGB(-1);
	}

	public void IPJPAEIELIM()
	{
		JJCGIKMOGBP.KJKHOEOBEPE(CJBBINCAKED.Count > 0);
		NKENJGLABDJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2016021) + " " + CJBBINCAKED.Count;
		MHCKECCEIAH.DCCGIKDBLPO(FEPDFBIILOA).onClick = (GameObject BPHHALPPCME) =>
		{
			JJCGIKMOGBP.KJKHOEOBEPE(JLDANEKNAAH: false);
			PAMDEGMEKAI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HONOAHFJHBI).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideDecomposeDetailsDialog, CJBBINCAKED);
		};
		AENPKEODFAB();
		EMDFGMDFJJJ();
	}

	public void MHEEICBDOEE()
	{
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
		if (HJFFKGALLIE != null)
		{
			HJFFKGALLIE.MHEEICBDOEE();
			HJFFKGALLIE = null;
		}
	}

	private void FNANMLEHKGM(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (int)/*Error near IL_0009: Stack underflow*/;
		if ((int)/*Error near IL_000c: Stack underflow*/ < (int)(uint)/*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void GAPKPIENGOP(ulong EBPECFDFKJL, int CCFNJIAIHMB)
	{
		MJMFLBMPDBH(EBPECFDFKJL, CCFNJIAIHMB);
	}

	public void OICBBCENBPF(uint OGDJMLEPNMA)
	{
		NLPILKLNBHB = OGDJMLEPNMA;
		foreach (FOAFPJAKBOK item in OPDGBAONPKL)
		{
			item.NKKEJDKGIKJ(OGDJMLEPNMA);
		}
		HFGHOEOFEME();
		LILKMONOCOM();
	}

	private void KALMPPANKPA()
	{
		if (!(DEHEFBAMMLN != null))
		{
			DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.IBAFAPOLKLM(IHHLKNKHNCH.gameObject, KCKNJPGCGPO, PCCDJODHHBP);
			DEHEFBAMMLN.mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: false);
			DEHEFBAMMLN.IsDown = false;
			IKLJHKJBIOF();
		}
	}

	private void OOJNNOPGANP(Dictionary<uint, uint> DECAGDKJDGM, NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count != 0 && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
		{
			CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0], ignoreEmpty: true);
			LBNNOEMLIEK(DECAGDKJDGM, dataById, 1u);
		}
	}

	public bool LGHEHHLICOH(MHJIIPMGNOD.LIPHEECJHFF LIIAEDJDEMG, out uint NADOJKECFLI)
	{
		NADOJKECFLI = 0u;
		if (LIIAEDJDEMG.LIIAEDJDEMG == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return false;
		}
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0 && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG == LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG)
			{
				NADOJKECFLI = (uint)CJBBINCAKED.get_Item(i).CCFNJIAIHMB;
				return true;
			}
		}
		return false;
	}

	private void LGOHPMEMAEA()
	{
		if (!(HJFFKGALLIE != null))
		{
			HJFFKGALLIE = Singleton<NNHAJKKJGGJ>.Instance.LFJBECLJHKP(LPEKIJFCABE.gameObject, ComScreenItemV2ESDecomposeQuickSelect.PENOBAFEBLN(), ONHOJMCJBDJ);
			HJFFKGALLIE.IsDown = false;
			MHCKECCEIAH.DCCGIKDBLPO(OJMKLPFNPGO).onClick = NHOFCCEMPGK;
		}
	}

	private void FCFMOMLLKHN()
	{
		if (!Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH())
		{
			AMLBPPMBDJG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		HJIDLMLOJGF pAPJDGEPNMB = PKIEJKEKPPM();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < OPDGBAONPKL.Count; i++)
		{
			FOAFPJAKBOK fOAFPJAKBOK = OPDGBAONPKL.get_Item(i);
			bool flag3 = Singleton<MHJIIPMGNOD>.Instance.IJDACKEDNOL(pAPJDGEPNMB, fOAFPJAKBOK.IMOJDBGBFMP).Count > 0;
			fOAFPJAKBOK.AGHHMENBCAK(flag3);
			if (flag3)
			{
				flag = true;
				if (fOAFPJAKBOK.IMOJDBGBFMP == NLPILKLNBHB)
				{
					flag2 = true;
				}
			}
		}
		AMLBPPMBDJG.KJKHOEOBEPE(flag);
		if (flag && !flag2)
		{
			NLPILKLNBHB = 0u;
		}
	}
}
