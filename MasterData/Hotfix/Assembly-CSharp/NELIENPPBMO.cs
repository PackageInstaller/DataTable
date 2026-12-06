using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NELIENPPBMO
{
	[CompilerGenerated]
	private sealed class NDLAFNKPBJL
	{
		public NELIENPPBMO _003C_003E4__this;

		public Action cb;

		internal void HCGDNKAIAJB(int no)
		{
			if (no == -1000001)
			{
				_003C_003E4__this.AJODFALIEEA(DEBMFDAAHFJ: true);
				cb?.Invoke();
			}
			else
			{
				cb?.Invoke();
			}
		}

		public NDLAFNKPBJL()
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
	private sealed class JOAGJGLNCJL
	{
		public NELIENPPBMO _003C_003E4__this;

		public uint costumeCode;

		public bool showPositiveString;

		public Dictionary<uint, uint> resChoosenType2GroupId;

		public Action netCb;

		public Action clickCb;

		public JOAGJGLNCJL()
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

		internal void INMGDMFFNJG(int no)
		{
			if (no == -1000001)
			{
				_003C_003E4__this.DBHLMBCLJCE = costumeCode;
				_003C_003E4__this.AJODFALIEEA(showPositiveString);
				_003C_003E4__this.LKHACBGNPEJ(resChoosenType2GroupId);
				netCb?.Invoke();
				clickCb?.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class KGCMAIKMGOH
	{
		public LDLDDKKCPLH goodsData;

		public NELIENPPBMO _003C_003E4__this;

		public KGCMAIKMGOH()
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

		internal void BFMJAHFGOCP()
		{
			DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(_003C_003E4__this.LLJHKLCNPBL.IHCHOJFOAAJ, goodsData.LCHJEDDDPLP)
			{
				LMGINPCJAEN = true,
				KJLALOAAHME = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
		}
	}

	private EOICOPLMKAL BHADJBBLBDL;

	private uint DBHLMBCLJCE;

	private int GBFDGLCHEBG;

	private Dictionary<uint, uint> FOLMKLGNBIH = new Dictionary<uint, uint>();

	private string JHNGLIJLIGM;

	private BIEKJCNGBCH DGGKDFCFHMI;

	private List<MMGFMPFIBOA> BHICFJHDIHK = new List<MMGFMPFIBOA>();

	private MMGFMPFIBOA ALMDNHMKFNE;

	private List<LPOKFKHMMPO> JFGHKKFGCHE = new List<LPOKFKHMMPO>();

	private OOEDOMCFFAM LLJHKLCNPBL;

	private bool MEPGPGCCPBD;

	private List<DKEPKGECFJH> PDNEBBJGLFG = new List<DKEPKGECFJH>();

	private Dictionary<uint, uint> MJDKIGLPFCL;

	private Dictionary<uint, uint> PBJHPCDLICA;

	private bool FNOIHDAFKJE;

	private bool DEJLMCOHIEM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform ACBMDCAFENA;

	private Animation EEDNBGAEAAL;

	private Button JKPKFGPMCCI;

	private Button FGGHGIMHKCE;

	private Button GHDMDAPFCCB;

	private RectTransform EDMDHJHMHJP;

	private RectTransform LIIOEBKLBJB;

	private Button MJIMIPMMFCP;

	private Text PJOOPJLKHHJ;

	private void KHGKBDNDFKA(uint IFCDCOBONHF)
	{
		if (ALMDNHMKFNE == null)
		{
			return;
		}
		LPOKFKHMMPO lPOKFKHMMPO = ALMDNHMKFNE.GPLAOLGPMPM();
		lPOKFKHMMPO.NBJEJPIKNFM = IFCDCOBONHF;
		uint num = lPOKFKHMMPO.DJJLILLNKDF;
		for (int i = 0; i < JFGHKKFGCHE.Count; i++)
		{
			if (JFGHKKFGCHE.get_Item(i).DJJLILLNKDF == num)
			{
				JFGHKKFGCHE.get_Item(i).NBJEJPIKNFM = IFCDCOBONHF;
				break;
			}
		}
	}

	private void IPLFEMMKGHO()
	{
		DODAPPHGNNN();
		bool flag = JAIEIHPFGKG();
		if (MEPGPGCCPBD)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(!flag);
			ACBMDCAFENA.KJKHOEOBEPE(flag);
			LIIOEBKLBJB.KJKHOEOBEPE(JLDANEKNAAH: false);
			DEJLMCOHIEM = ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF == BHADJBBLBDL.DECHLBKEAOK;
			FNOIHDAFKJE = !DEJLMCOHIEM;
			if (flag)
			{
				LPOKFKHMMPO lPOKFKHMMPO = ALMDNHMKFNE.GPLAOLGPMPM();
				MJDKIGLPFCL = LLJHKLCNPBL.CLNBDIDKEEM(lPOKFKHMMPO.NBJEJPIKNFM);
				DBHLMBCLJCE = MJDKIGLPFCL.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
				if (FOLMKLGNBIH.TryGetValue(ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF, out var value))
				{
					PBJHPCDLICA = new Dictionary<uint, uint>(LLJHKLCNPBL.CLNBDIDKEEM(value));
					FNOIHDAFKJE = FNOIHDAFKJE || value != DBHLMBCLJCE;
				}
				else
				{
					PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
					FOLMKLGNBIH.set_Item(ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF, DBHLMBCLJCE);
				}
				APELJKBLLED();
			}
		}
		else
		{
			ACBMDCAFENA.KJKHOEOBEPE(JLDANEKNAAH: false);
			OBOEPKHJEBJ.KJKHOEOBEPE(!flag);
			LIIOEBKLBJB.KJKHOEOBEPE(flag);
		}
	}

	private uint DNPHECICBGF(bool KDGDMMJAFJI = true, Action FKENPAOPLDI = null, Action EEEHEFOFAMO = null)
	{
		JOAGJGLNCJL CS_0024_003C_003E8__locals31 = new JOAGJGLNCJL();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.netCb = FKENPAOPLDI;
		CS_0024_003C_003E8__locals31.clickCb = EEEHEFOFAMO;
		CS_0024_003C_003E8__locals31.showPositiveString = false;
		LPOKFKHMMPO lPOKFKHMMPO = ALMDNHMKFNE.GPLAOLGPMPM();
		MJDKIGLPFCL = LLJHKLCNPBL.CLNBDIDKEEM(lPOKFKHMMPO.NBJEJPIKNFM);
		CS_0024_003C_003E8__locals31.resChoosenType2GroupId = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item3 in MJDKIGLPFCL)
		{
			uint key = item3.Key;
			uint value = item3.Value;
			if (PBJHPCDLICA != null && PBJHPCDLICA.ContainsKey(key))
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key));
				if (dataById != null)
				{
					if (dataById.HPIFEMHEEMJ == 1)
					{
						if (PBJHPCDLICA.get_Item(key) != value)
						{
							CS_0024_003C_003E8__locals31.showPositiveString = true;
						}
						CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, PBJHPCDLICA.get_Item(key));
						continue;
					}
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
					if (dataById2 == null)
					{
						CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, value);
						continue;
					}
					if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0 && PBJHPCDLICA.get_Item(key) != value)
					{
						CS_0024_003C_003E8__locals31.showPositiveString = true;
					}
					if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
					{
						CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, PBJHPCDLICA.get_Item(key));
					}
					else
					{
						CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, value);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, value);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals31.resChoosenType2GroupId.set_Item(key, value);
			}
		}
		CS_0024_003C_003E8__locals31.costumeCode = CS_0024_003C_003E8__locals31.resChoosenType2GroupId.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
		(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(BHADJBBLBDL.OMPKIALFHKL);
		uint item = tuple.Item1;
		uint item2 = tuple.Item2;
		uint num = BHADJBBLBDL.GPACFMHGKKJ;
		if (item == LLJHKLCNPBL.BJHIGAPDGBP)
		{
			num = item2;
		}
		if (CS_0024_003C_003E8__locals31.costumeCode != num)
		{
			if (KDGDMMJAFJI)
			{
				_ = LLJHKLCNPBL.AFALBEJNOGK;
				Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(LLJHKLCNPBL.AFALBEJNOGK, LLJHKLCNPBL.BJHIGAPDGBP, CS_0024_003C_003E8__locals31.costumeCode, (int no) =>
				{
					if (no == -1000001)
					{
						CS_0024_003C_003E8__locals31._003C_003E4__this.DBHLMBCLJCE = CS_0024_003C_003E8__locals31.costumeCode;
						CS_0024_003C_003E8__locals31._003C_003E4__this.AJODFALIEEA(CS_0024_003C_003E8__locals31.showPositiveString);
						CS_0024_003C_003E8__locals31._003C_003E4__this.LKHACBGNPEJ(CS_0024_003C_003E8__locals31.resChoosenType2GroupId);
						CS_0024_003C_003E8__locals31.netCb?.Invoke();
						CS_0024_003C_003E8__locals31.clickCb?.Invoke();
					}
				}, HNDLIBMKPFL: true);
			}
			else
			{
				CS_0024_003C_003E8__locals31.clickCb?.Invoke();
			}
		}
		else
		{
			DBHLMBCLJCE = CS_0024_003C_003E8__locals31.costumeCode;
			AJODFALIEEA(CS_0024_003C_003E8__locals31.showPositiveString);
			LKHACBGNPEJ(CS_0024_003C_003E8__locals31.resChoosenType2GroupId);
			CS_0024_003C_003E8__locals31.clickCb?.Invoke();
		}
		return CS_0024_003C_003E8__locals31.costumeCode;
	}

	private void AGBIEHDPONB(int JFDBEBMJNEE, MMGFMPFIBOA PCGBNNLGDDF)
	{
		if (JFGHKKFGCHE.Count <= JFDBEBMJNEE)
		{
			PCGBNNLGDDF.NGEAKPCEBBH();
			PCGBNNLGDDF.AMMIGFJMANB(JFFBEPDOIGE: false);
			PCGBNNLGDDF.IOBCMOPFMEE(IDJOLHPECMD: false);
			return;
		}
		LPOKFKHMMPO lPOKFKHMMPO = JFGHKKFGCHE.get_Item(JFDBEBMJNEE);
		PCGBNNLGDDF.FPCIHOJEGJP(IDJOLHPECMD: false);
		PCGBNNLGDDF.AMMIGFJMANB(JFFBEPDOIGE: true);
		PCGBNNLGDDF.PJBKOJGDLMI(JFDBEBMJNEE, lPOKFKHMMPO);
		PCGBNNLGDDF.PBAPOINLKED(lPOKFKHMMPO.DJJLILLNKDF == LLJHKLCNPBL.BJHIGAPDGBP);
		PCGBNNLGDDF.PPCLPDHBEPJ(MPPHEHFFMKC);
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), lPOKFKHMMPO.DJJLILLNKDF);
		PCGBNNLGDDF.IOBCMOPFMEE(num <= 0);
	}

	private void FKHCAEOLGDE()
	{
		FNOIHDAFKJE = true;
		DEJLMCOHIEM = true;
		if (MJDKIGLPFCL == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in MJDKIGLPFCL)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (PBJHPCDLICA.TryGetValue(key, out var value2) && value2 != value)
			{
				DEJLMCOHIEM = false;
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key));
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
				if (dataById2 != null && (PBJHPCDLICA.get_Item(key) == value || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) == 0))
				{
					FNOIHDAFKJE = false;
					break;
				}
			}
		}
	}

	public void CADMIGPKNIM()
	{
		AGBIEHDPONB(GBFDGLCHEBG, ALMDNHMKFNE);
		BCJJIPCBBEC(ALMDNHMKFNE);
	}

	private void FOOKPONNEOM()
	{
		foreach (DKEPKGECFJH item in PDNEBBJGLFG)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf)
			{
				if (MJDKIGLPFCL != null)
				{
					item.LPLBCCPPDCB(MJDKIGLPFCL);
				}
				if (PBJHPCDLICA != null && PBJHPCDLICA.TryGetValue(item.KEMMIJMOFMM, out var value))
				{
					item.OJCEFIDPFID(value);
				}
				item.NBHDKLKGGIJ();
			}
		}
	}

	private void DHKANLEIBBF(Action PJOEPJLIBJB = null)
	{
		NDLAFNKPBJL CS_0024_003C_003E8__locals8 = new NDLAFNKPBJL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.cb = PJOEPJLIBJB;
		if (!FNOIHDAFKJE)
		{
			CS_0024_003C_003E8__locals8.cb?.Invoke();
		}
		else if (ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF != BHADJBBLBDL.DECHLBKEAOK)
		{
			uint jACONMNICNN = ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF;
			uint jFFCBKFJCGF = ALMDNHMKFNE.GPLAOLGPMPM().NBJEJPIKNFM;
			if (JAIEIHPFGKG())
			{
				jFFCBKFJCGF = DNPHECICBGF(KDGDMMJAFJI: false);
			}
			_ = BHADJBBLBDL.OMPKIALFHKL;
			Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(BHADJBBLBDL.OMPKIALFHKL, jACONMNICNN, jFFCBKFJCGF, (int no) =>
			{
				if (no == -1000001)
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.AJODFALIEEA(DEBMFDAAHFJ: true);
					CS_0024_003C_003E8__locals8.cb?.Invoke();
				}
				else
				{
					CS_0024_003C_003E8__locals8.cb?.Invoke();
				}
			}, HNDLIBMKPFL: true);
		}
		else if (JAIEIHPFGKG())
		{
			DNPHECICBGF(KDGDMMJAFJI: true, null, CS_0024_003C_003E8__locals8.cb);
		}
		else
		{
			CS_0024_003C_003E8__locals8.cb?.Invoke();
		}
	}

	public void LNGDOGGOGPE(BIEKJCNGBCH FDGJBKFAAHI)
	{
		DGGKDFCFHMI = FDGJBKFAAHI;
	}

	private void DODAPPHGNNN()
	{
		JKPKFGPMCCI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		FGGHGIMHKCE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		GHDMDAPFCCB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJIMIPMMFCP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		EDMDHJHMHJP.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!MEPGPGCCPBD)
		{
			switch (FPPNJLAHMNC.DKHJPPIBPFM(LLJHKLCNPBL))
			{
			case OPJOLOFPLIJ.Purchase:
				JKPKFGPMCCI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				GHDMDAPFCCB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			case OPJOLOFPLIJ.JumpTo:
			case OPJOLOFPLIJ.SkinBargainActivity:
				FGGHGIMHKCE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			case OPJOLOFPLIJ.UnlockTips:
				EDMDHJHMHJP.KJKHOEOBEPE(JLDANEKNAAH: true);
				PJOOPJLKHHJ.text = LLJHKLCNPBL.FCLBPDKILHA.EFBNCCHMFCE;
				break;
			}
		}
	}

	private void LGHNBLLOLKN(GameObject PJIBLJBPEAO)
	{
		if (MEPGPGCCPBD)
		{
			ANPJKHEHOBH.PNOFIBBOFJM pNOFIBBOFJM = new ANPJKHEHOBH.PNOFIBBOFJM(BHADJBBLBDL, LLJHKLCNPBL, null, ReplaceableModel.NCAMMDGGFNF.Fight, ReplaceableModel.JGNODIPFEKB.Barrack);
			pNOFIBBOFJM.BHFMBDJADCM = true;
			pNOFIBBOFJM.CDEJOMMPKLC = true;
			ABNNCPJHHMN oGPFOJIEJMD = new ABNNCPJHHMN(LLJHKLCNPBL.AHIMLLJCLLP, pNOFIBBOFJM);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIStoreAppearancePartChangePanel);
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), LLJHKLCNPBL.IHCHOJFOAAJ);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LLJHKLCNPBL.ICEADEAOIJM);
		if (lDLDDKKCPLH != null && lDLDDKKCPLH.PJCOINFBAFE && num == 0)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)lDLDDKKCPLH.KMDJNEJNOAM);
		}
		else if (lDLDDKKCPLH.NHNONCOPGKP)
		{
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = LLJHKLCNPBL.AHIMLLJCLLP,
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes,
				OPKMALFJPLH = LLJHKLCNPBL.IHCHOJFOAAJ
			};
			FGOOMGOBHMK oGPFOJIEJMD2 = new FGOOMGOBHMK(LLJHKLCNPBL.AHIMLLJCLLP, jKDLNFGCMHA);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD2);
		}
		else
		{
			PDOCNHDPILG.LMNJKPJOPIG(260048);
		}
	}

	private int BAPPOIICHEK(LPOKFKHMMPO EPKAPFGDHLC, LPOKFKHMMPO JEOBKKJDPFE)
	{
		if (EPKAPFGDHLC.DJJLILLNKDF == JEOBKKJDPFE.DJJLILLNKDF)
		{
			return 0;
		}
		if (EPKAPFGDHLC.DJJLILLNKDF == LLJHKLCNPBL.BJHIGAPDGBP)
		{
			return -1;
		}
		if (JEOBKKJDPFE.DJJLILLNKDF == LLJHKLCNPBL.BJHIGAPDGBP)
		{
			return 1;
		}
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), EPKAPFGDHLC.DJJLILLNKDF);
		int value = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), JEOBKKJDPFE.DJJLILLNKDF);
		int num2 = -num.CompareTo(value);
		if (num2 != 0)
		{
			return num2;
		}
		return EPKAPFGDHLC.DJJLILLNKDF.CompareTo(JEOBKKJDPFE.DJJLILLNKDF);
	}

	private void KKCJBAPDPAF()
	{
		int num = Mathf.Max(JFGHKKFGCHE.Count, 6);
		for (int i = 0; i < num; i++)
		{
			MMGFMPFIBOA mMGFMPFIBOA = null;
			if (i >= BHICFJHDIHK.Count)
			{
				MMGFMPFIBOA item = new MMGFMPFIBOA(FAALMOIFKAC.GHHMGPGKEBD());
				BHICFJHDIHK.Add(item);
			}
			mMGFMPFIBOA = BHICFJHDIHK.get_Item(i);
			mMGFMPFIBOA.AGHHMENBCAK(IDJOLHPECMD: true);
			AGBIEHDPONB(i, mMGFMPFIBOA);
		}
	}

	private void LMEEJILCIEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GKIMLBAJPDC();
	}

	private void GKIMLBAJPDC()
	{
		if (DGGKDFCFHMI == null)
		{
			return;
		}
		JFGHKKFGCHE.Clear();
		PCODPEIDJAH pCODPEIDJAH = BHADJBBLBDL.GOPBIHCCKAD;
		LLJHKLCNPBL = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BHADJBBLBDL.DECHLBKEAOK);
		foreach (uint item2 in pCODPEIDJAH.AAJCEDDLHAD)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item2);
			if (dataById != null && dataById.PIOBOGADHPF())
			{
				uint iMBDBDFDNLH = 0u;
				if (DGGKDFCFHMI.ODIOMGCMBHK.DJJLILLNKDF == item2)
				{
					iMBDBDFDNLH = DGGKDFCFHMI.ODIOMGCMBHK.NBJEJPIKNFM;
				}
				LPOKFKHMMPO item = new LPOKFKHMMPO
				{
					OMPKIALFHKL = BHADJBBLBDL.OMPKIALFHKL,
					DJJLILLNKDF = item2,
					NBJEJPIKNFM = iMBDBDFDNLH
				};
				JFGHKKFGCHE.Add(item);
			}
		}
		JFGHKKFGCHE.Sort(BAPPOIICHEK);
		uint num = 0u;
		if (ALMDNHMKFNE != null)
		{
			num = ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF;
			ALMDNHMKFNE.CBIPHMHCHHI(AEGBDPPNNHC: false);
			ALMDNHMKFNE.LIDNPNPIMKE(IDJOLHPECMD: false);
			ALMDNHMKFNE.BNJCOFCCMEC(IDJOLHPECMD: false);
			ALMDNHMKFNE = null;
		}
		KKCJBAPDPAF();
		int num2 = 0;
		for (int i = 0; i < JFGHKKFGCHE.Count; i++)
		{
			if (JFGHKKFGCHE.get_Item(i).DJJLILLNKDF == num)
			{
				num2 = i;
				break;
			}
		}
		MPPHEHFFMKC(num2, BHICFJHDIHK.get_Item(num2));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BCJJIPCBBEC(MMGFMPFIBOA DMLAAAJAFLL)
	{
		uint iHCHOJFOAAJ = DMLAAAJAFLL.GPLAOLGPMPM().DJJLILLNKDF;
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), iHCHOJFOAAJ);
		MEPGPGCCPBD = num > 0;
		if (ALMDNHMKFNE != null)
		{
			uint iHCHOJFOAAJ2 = ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF;
			int num2 = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), iHCHOJFOAAJ2);
			ALMDNHMKFNE.CBIPHMHCHHI(AEGBDPPNNHC: false);
			ALMDNHMKFNE.LIDNPNPIMKE(num2 > 0 && num <= 0);
			ALMDNHMKFNE.BNJCOFCCMEC(IDJOLHPECMD: false);
			if (MEPGPGCCPBD)
			{
				for (int i = 0; i < BHICFJHDIHK.Count; i++)
				{
					BHICFJHDIHK.get_Item(i).LIDNPNPIMKE(num2 > 0 && num <= 0);
					BHICFJHDIHK.get_Item(i).BNJCOFCCMEC(IDJOLHPECMD: false);
				}
			}
		}
		ALMDNHMKFNE = DMLAAAJAFLL;
		ALMDNHMKFNE?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		ALMDNHMKFNE?.LIDNPNPIMKE(MEPGPGCCPBD);
		ALMDNHMKFNE?.BNJCOFCCMEC(IDJOLHPECMD: true);
		if (ALMDNHMKFNE != null)
		{
			LLJHKLCNPBL = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF);
		}
		IPLFEMMKGHO();
	}

	private void APELJKBLLED()
	{
		Transform transform = EMDFAECEFCL.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(LLJHKLCNPBL.BJHIGAPDGBP);
		if (dataById == null)
		{
			LoggerHelper.Error($"UIStoreAppearancePartChangePanel partsTypeListData == null clothId: {LLJHKLCNPBL.BJHIGAPDGBP}");
			return;
		}
		foreach (uint item in dataById.LGEEEPBGCFA)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? EMDFAECEFCL.GHHMGPGKEBD() : transform.GetChild(num));
			DKEPKGECFJH dKEPKGECFJH = null;
			if (num < PDNEBBJGLFG.Count)
			{
				dKEPKGECFJH = PDNEBBJGLFG.get_Item(num);
			}
			else
			{
				dKEPKGECFJH = new DKEPKGECFJH(transform2);
				PDNEBBJGLFG.Add(dKEPKGECFJH);
			}
			dKEPKGECFJH.PKBKGFGNFBL(new DKEPKGECFJH.EMBNGMEBMNF(item, null, MLAEJJNBIAI: true, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lobby, MJDKIGLPFCL.get_Item(item), LLJHKLCNPBL, DKEPKGECFJH.NBDAOFAIOJN.Lobby));
			dKEPKGECFJH.BIAOPJMJOEO(CFHIPHDPNFF);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	private void LKHACBGNPEJ(Dictionary<uint, uint> KLJMJBGMFHN)
	{
		MJDKIGLPFCL = new Dictionary<uint, uint>(KLJMJBGMFHN);
		PBJHPCDLICA = new Dictionary<uint, uint>(KLJMJBGMFHN);
		if (ALMDNHMKFNE != null && LLJHKLCNPBL != null)
		{
			uint num = KLJMJBGMFHN.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
			KHGKBDNDFKA(num);
			FOLMKLGNBIH.set_Item(ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF, num);
		}
		FOOKPONNEOM();
		FKHCAEOLGDE();
		KKCJBAPDPAF();
	}

	private void MPPHEHFFMKC(int JFDBEBMJNEE, MMGFMPFIBOA DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && !DMLAAAJAFLL.ACICCCDGLIF)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			BCJJIPCBBEC(DMLAAAJAFLL);
		}
	}

	private void CFHIPHDPNFF(DKEPKGECFJH OIAPNLFMIFI)
	{
		PBJHPCDLICA.set_Item(OIAPNLFMIFI.KEMMIJMOFMM, OIAPNLFMIFI.KICKMLOIBBM);
		HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(OIAPNLFMIFI.KICKMLOIBBM);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) > 0 && FOLMKLGNBIH.TryGetValue(LLJHKLCNPBL.IHCHOJFOAAJ, out var value))
		{
			Dictionary<uint, uint> dictionary = LLJHKLCNPBL.CLNBDIDKEEM(value);
			dictionary.set_Item(OIAPNLFMIFI.KEMMIJMOFMM, OIAPNLFMIFI.KICKMLOIBBM);
			uint value2 = dictionary.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
			FOLMKLGNBIH.set_Item(LLJHKLCNPBL.IHCHOJFOAAJ, value2);
		}
		FKHCAEOLGDE();
		NAJCMPBHMDB();
	}

	private void EDHMHIMEOGE()
	{
		FOOKPONNEOM();
		NAJCMPBHMDB();
		FKHCAEOLGDE();
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1173u, LMEEJILCIEE);
		for (int i = 0; i < PDNEBBJGLFG.Count; i++)
		{
			PDNEBBJGLFG.get_Item(i).MHEEICBDOEE();
		}
	}

	private void FBMMEMIOLNK(GameObject PJIBLJBPEAO)
	{
		uint iHCHOJFOAAJ = LLJHKLCNPBL.OOPANDENJAG;
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)iHCHOJFOAAJ);
	}

	private void AJODFALIEEA(bool DEBMFDAAHFJ)
	{
		NCICKHMMJKO();
		FKHCAEOLGDE();
		KKCJBAPDPAF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		ACBMDCAFENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrList");
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
		JKPKFGPMCCI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Gotostore");
		FGGHGIMHKCE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Activity");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		EDMDHJHMHJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpNone");
		LIIOEBKLBJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpLock");
		MJIMIPMMFCP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BuyPart");
		PJOOPJLKHHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Locked");
	}

	public void BAJLNLEKDNB(Action PJOEPJLIBJB = null)
	{
		DHKANLEIBBF(PJOEPJLIBJB);
	}

	public void LMGCMGJHMHP()
	{
		BNBIEELLEML.LMGCMGJHMHP(JHNGLIJLIGM, FOLMKLGNBIH);
	}

	private void NCICKHMMJKO()
	{
		uint num = BHADJBBLBDL.OMPKIALFHKL;
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num) != null)
		{
			GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(num);
			if (gPDCPOHFKPD != null && gPDCPOHFKPD.LCGJGHODNLB == ALMDNHMKFNE.GPLAOLGPMPM().DJJLILLNKDF)
			{
				gPDCPOHFKPD.GACCJPBCPPL(DBHLMBCLJCE);
			}
		}
	}

	private void LNIJFNCICPH(GameObject PJIBLJBPEAO)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item in PBJHPCDLICA)
		{
			if (Singleton<KDNAIFILDIH>.Instance.HNIHCHKJOIN(LLJHKLCNPBL.BJHIGAPDGBP, item.Value))
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		if (dictionary.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(520038));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartBuyDialog, new EJIIAHGEFFA.DBBHCABHBCO(dictionary, MLAEJJNBIAI: true, LLJHKLCNPBL, () =>
			{
			}, EDHMHIMEOGE, KJPLNAKJMBF));
		}
	}

	private void NAJCMPBHMDB()
	{
		if (PBJHPCDLICA == null)
		{
			return;
		}
		bool jLDANEKNAAH = false;
		foreach (KeyValuePair<uint, uint> item in PBJHPCDLICA)
		{
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item.Value);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) == 0)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		JKPKFGPMCCI.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
		MJIMIPMMFCP.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void KJPLNAKJMBF(bool IBDDEPCJOAK)
	{
		if (IBDDEPCJOAK)
		{
			foreach (KeyValuePair<uint, uint> item in PBJHPCDLICA)
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item.Value);
				Singleton<KDNAIFILDIH>.Instance.HCHIGKHMPAI(LLJHKLCNPBL.BJHIGAPDGBP, dataById.HFECNFHCGGM);
			}
			DNPHECICBGF(KDGDMMJAFJI: true, IPLFEMMKGHO);
		}
		else
		{
			IPLFEMMKGHO();
		}
	}

	private void IPNFKGMIGKJ()
	{
		GKIMLBAJPDC();
		IPLFEMMKGHO();
	}

	public NELIENPPBMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(JKPKFGPMCCI).onClick = LGHNBLLOLKN;
		MHCKECCEIAH.DCCGIKDBLPO(FGGHGIMHKCE).onClick = FBMMEMIOLNK;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = LPKIPLPDFGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MJIMIPMMFCP).onClick = LNIJFNCICPH;
		JHNGLIJLIGM = string.Format(BNBIEELLEML.OLPHGHFLCMI, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
		FOLMKLGNBIH = BNBIEELLEML.JMIIOBNMBLC(PlayerPrefs.GetString(JHNGLIJLIGM, ""));
		Singleton<MessageSystemEx>.Instance.AddListener(1173u, LMEEJILCIEE);
	}

	private bool JAIEIHPFGKG()
	{
		if (LLJHKLCNPBL == null)
		{
			LoggerHelper.Error("ReplaceableModel IsReplaceParts _clothesData == null");
			return false;
		}
		if (LLJHKLCNPBL.JAIEIHPFGKG != 1)
		{
			return false;
		}
		if (LLJHKLCNPBL.PGFBCNEONGP == 1)
		{
			return false;
		}
		return true;
	}

	public void LANGPACDPED(EOICOPLMKAL HFFBNOLPGEK)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		EEDNBGAEAAL.Play();
		BHADJBBLBDL = HFFBNOLPGEK;
		if (BHADJBBLBDL != null)
		{
			IPNFKGMIGKJ();
			BAJLNLEKDNB();
		}
	}

	private void LPKIPLPDFGJ(GameObject PJIBLJBPEAO)
	{
		if (LLJHKLCNPBL.ICEADEAOIJM == 0)
		{
			return;
		}
		KGCMAIKMGOH CS_0024_003C_003E8__locals6 = new KGCMAIKMGOH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.goodsData = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LLJHKLCNPBL.ICEADEAOIJM);
		if (CS_0024_003C_003E8__locals6.goodsData != null)
		{
			Singleton<OILGONAIODM>.Instance.GEFPKEPPIGD(CS_0024_003C_003E8__locals6.goodsData, () =>
			{
				DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals6._003C_003E4__this.LLJHKLCNPBL.IHCHOJFOAAJ, CS_0024_003C_003E8__locals6.goodsData.LCHJEDDDPLP)
				{
					LMGINPCJAEN = true,
					KJLALOAAHME = true
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
			});
		}
	}
}
