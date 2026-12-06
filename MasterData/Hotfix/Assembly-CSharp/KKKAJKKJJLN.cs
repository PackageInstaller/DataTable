using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKKAJKKJJLN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class INCBPDDHCNC
	{
		public EOICOPLMKAL EOICOPLMKAL;

		public INCBPDDHCNC()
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
	private sealed class INILIPKGLNK
	{
		public KKKAJKKJJLN _003C_003E4__this;

		public uint costumeCode;

		public bool showPositiveString;

		public Dictionary<uint, uint> resChoosenType2GroupId;

		internal void INMGDMFFNJG(int no)
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			if (no == -1000001)
			{
				_003C_003E4__this.DBHLMBCLJCE = costumeCode;
				_003C_003E4__this.AJODFALIEEA(showPositiveString);
				_003C_003E4__this.LKHACBGNPEJ(resChoosenType2GroupId);
			}
		}

		public INILIPKGLNK()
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

	private EOICOPLMKAL BHADJBBLBDL;

	private uint DBHLMBCLJCE;

	private List<MECHCKFJFIH> BHICFJHDIHK = new List<MECHCKFJFIH>();

	private MECHCKFJFIH ALMDNHMKFNE;

	private List<OOEDOMCFFAM> BNPPBJKCNFC = new List<OOEDOMCFFAM>();

	private List<LPOKFKHMMPO> JFGHKKFGCHE = new List<LPOKFKHMMPO>();

	private OOEDOMCFFAM LLJHKLCNPBL;

	private List<DKEPKGECFJH> PDNEBBJGLFG = new List<DKEPKGECFJH>();

	private Dictionary<uint, uint> MJDKIGLPFCL;

	private Dictionary<uint, uint> PBJHPCDLICA;

	private bool FNOIHDAFKJE;

	private bool DEJLMCOHIEM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform ACBMDCAFENA;

	private RectTransform ELOACBFFLGO;

	private Text POLLHGLNHMB;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < PDNEBBJGLFG.Count; i++)
		{
			PDNEBBJGLFG.get_Item(i).MHEEICBDOEE();
		}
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
		foreach (uint item in dataById.LGEEEPBGCFA.ToList())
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
			dKEPKGECFJH.PKBKGFGNFBL(new DKEPKGECFJH.EMBNGMEBMNF(item, null, MLAEJJNBIAI: true, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lobby, MJDKIGLPFCL.get_Item(item), LLJHKLCNPBL));
			dKEPKGECFJH.BIAOPJMJOEO(CFHIPHDPNFF);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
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

	private void AGBIEHDPONB(int JFDBEBMJNEE, MECHCKFJFIH PCGBNNLGDDF)
	{
		LPOKFKHMMPO lPOKFKHMMPO = JFGHKKFGCHE.get_Item(JFDBEBMJNEE);
		PCGBNNLGDDF.PJBKOJGDLMI(lPOKFKHMMPO);
		PCGBNNLGDDF.PBAPOINLKED(lPOKFKHMMPO.DJJLILLNKDF == LLJHKLCNPBL.BJHIGAPDGBP);
		PCGBNNLGDDF.PPCLPDHBEPJ(MPPHEHFFMKC);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public KKKAJKKJJLN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is INCBPDDHCNC iNCBPDDHCNC)
		{
			BHADJBBLBDL = iNCBPDDHCNC.EOICOPLMKAL;
		}
	}

	private void MPPHEHFFMKC(MECHCKFJFIH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			BCJJIPCBBEC(DMLAAAJAFLL);
		}
	}

	[CompilerGenerated]
	private uint FOHCOGCBDKN(OOEDOMCFFAM MDLJCPCEJCM)
	{
		if (MDLJCPCEJCM.IHCHOJFOAAJ == LLJHKLCNPBL.BJHIGAPDGBP)
		{
			return 0u;
		}
		return MDLJCPCEJCM.IHCHOJFOAAJ;
	}

	private void BCJJIPCBBEC(MECHCKFJFIH DMLAAAJAFLL)
	{
		ALMDNHMKFNE?.CBIPHMHCHHI(AEGBDPPNNHC: false);
		ALMDNHMKFNE = DMLAAAJAFLL;
		ALMDNHMKFNE?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		if (ALMDNHMKFNE != null)
		{
			LLJHKLCNPBL = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(ALMDNHMKFNE.ODIOMGCMBHK.DJJLILLNKDF);
		}
		IPLFEMMKGHO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		if (null != POLLHGLNHMB && BHADJBBLBDL != null)
		{
			POLLHGLNHMB.text = BHADJBBLBDL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private void KKCJBAPDPAF()
	{
		if (BNPPBJKCNFC == null || BNPPBJKCNFC.Count == 0)
		{
			return;
		}
		JFGHKKFGCHE = new List<LPOKFKHMMPO>();
		foreach (OOEDOMCFFAM item2 in BNPPBJKCNFC)
		{
			LPOKFKHMMPO item = new LPOKFKHMMPO
			{
				OMPKIALFHKL = BHADJBBLBDL.OMPKIALFHKL,
				DJJLILLNKDF = item2.IHCHOJFOAAJ,
				NBJEJPIKNFM = 0u
			};
			JFGHKKFGCHE.Add(item);
		}
		if (JFGHKKFGCHE == null || JFGHKKFGCHE.Count == 0)
		{
			return;
		}
		BHICFJHDIHK = new List<MECHCKFJFIH>();
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		int count = JFGHKKFGCHE.Count;
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < count; i++)
		{
			Transform transform2 = null;
			transform2 = ((i >= transform.childCount) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(i));
			if (!(null == transform2))
			{
				MECHCKFJFIH mECHCKFJFIH = new MECHCKFJFIH(transform2);
				mECHCKFJFIH.AGHHMENBCAK(IDJOLHPECMD: true);
				AGBIEHDPONB(i, mECHCKFJFIH);
				BHICFJHDIHK.Add(mECHCKFJFIH);
			}
		}
	}

	private void IMGHLAAAHKD(bool CNNFNHEDIBM)
	{
		ELOACBFFLGO.KJKHOEOBEPE(CNNFNHEDIBM);
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(!CNNFNHEDIBM);
	}

	[CompilerGenerated]
	private void CMGOJNBDHEA(GameObject PJIBLJBPEAO)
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

	private void GKIMLBAJPDC()
	{
		BNPPBJKCNFC.Clear();
		PCODPEIDJAH pCODPEIDJAH = BHADJBBLBDL.GOPBIHCCKAD;
		LLJHKLCNPBL = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BHADJBBLBDL.DECHLBKEAOK);
		foreach (uint item in pCODPEIDJAH.AAJCEDDLHAD)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
			if (dataById != null)
			{
				if (dataById.GCGALJKGBCI == 1)
				{
					BNPPBJKCNFC.Add(dataById);
				}
				else if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), item) > 0)
				{
					BNPPBJKCNFC.Add(dataById);
				}
			}
		}
		BNPPBJKCNFC = BNPPBJKCNFC.OrderBy((OOEDOMCFFAM MDLJCPCEJCM) => (MDLJCPCEJCM.IHCHOJFOAAJ != LLJHKLCNPBL.BJHIGAPDGBP) ? MDLJCPCEJCM.IHCHOJFOAAJ : 0u).ToList();
		KKCJBAPDPAF();
		MPPHEHFFMKC(BHICFJHDIHK.get_Item(0));
	}

	private void CFHIPHDPNFF(DKEPKGECFJH OIAPNLFMIFI)
	{
		PBJHPCDLICA.set_Item(OIAPNLFMIFI.KEMMIJMOFMM, OIAPNLFMIFI.KICKMLOIBBM);
		FKHCAEOLGDE();
	}

	private void LKHACBGNPEJ(Dictionary<uint, uint> KLJMJBGMFHN)
	{
		MJDKIGLPFCL = new Dictionary<uint, uint>(KLJMJBGMFHN);
		FKHCAEOLGDE();
		KKCJBAPDPAF();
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
		return true;
	}

	[CompilerGenerated]
	private void GOGPDHOOHNJ(int ONIFPOFFDEJ)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (ONIFPOFFDEJ == -1000001)
		{
			AJODFALIEEA(DEBMFDAAHFJ: true);
		}
	}

	private void AJODFALIEEA(bool DEBMFDAAHFJ)
	{
		if (DEBMFDAAHFJ)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(520033));
		}
		NCICKHMMJKO();
		FKHCAEOLGDE();
		KKCJBAPDPAF();
	}

	private void IPLFEMMKGHO()
	{
		bool flag = JAIEIHPFGKG();
		ACBMDCAFENA.KJKHOEOBEPE(flag);
		OBOEPKHJEBJ.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			DEJLMCOHIEM = ALMDNHMKFNE.ODIOMGCMBHK.DJJLILLNKDF == BHADJBBLBDL.DECHLBKEAOK;
			FNOIHDAFKJE = !DEJLMCOHIEM;
			IMGHLAAAHKD(DEJLMCOHIEM);
			return;
		}
		LPOKFKHMMPO lPOKFKHMMPO = ALMDNHMKFNE.ODIOMGCMBHK;
		MJDKIGLPFCL = LLJHKLCNPBL.CLNBDIDKEEM(lPOKFKHMMPO.NBJEJPIKNFM);
		DBHLMBCLJCE = MJDKIGLPFCL.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
		PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
		APELJKBLLED();
		IMGHLAAAHKD(CNNFNHEDIBM: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		ACBMDCAFENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrList");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IPNFKGMIGKJ();
	}

	[CompilerGenerated]
	private void KDGGECEICBM(GameObject PJIBLJBPEAO)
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

	private void NCICKHMMJKO()
	{
		uint num = BHADJBBLBDL.OMPKIALFHKL;
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num) == null)
		{
			return;
		}
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(num);
		if (gPDCPOHFKPD != null)
		{
			if (gPDCPOHFKPD.LCGJGHODNLB != ALMDNHMKFNE.ODIOMGCMBHK.DJJLILLNKDF)
			{
				gPDCPOHFKPD.BGEOHDGJPOC();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.Lobby, num, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE.transform);
			}
			else
			{
				gPDCPOHFKPD.GACCJPBCPPL(DBHLMBCLJCE);
			}
		}
	}

	private void IPNFKGMIGKJ()
	{
		GKIMLBAJPDC();
		IPLFEMMKGHO();
	}

	private void DHKANLEIBBF()
	{
		if (!FNOIHDAFKJE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810031));
			return;
		}
		if (JAIEIHPFGKG())
		{
			DNPHECICBGF();
			return;
		}
		uint jACONMNICNN = ALMDNHMKFNE.ODIOMGCMBHK.DJJLILLNKDF;
		uint jFFCBKFJCGF = ALMDNHMKFNE.ODIOMGCMBHK.NBJEJPIKNFM;
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(BHADJBBLBDL.OMPKIALFHKL, jACONMNICNN, jFFCBKFJCGF, (int ONIFPOFFDEJ) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			if (ONIFPOFFDEJ == -1000001)
			{
				AJODFALIEEA(DEBMFDAAHFJ: true);
			}
		});
	}

	private void FKHCAEOLGDE()
	{
		FNOIHDAFKJE = true;
		DEJLMCOHIEM = true;
		if (MJDKIGLPFCL != null)
		{
			foreach (KeyValuePair<uint, uint> item in MJDKIGLPFCL)
			{
				uint key = item.Key;
				uint value = item.Value;
				if (PBJHPCDLICA.get_Item(key) != value)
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
		IMGHLAAAHKD(DEJLMCOHIEM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void CEFDIPBGJGE(GameObject PJIBLJBPEAO)
	{
		DHKANLEIBBF();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DHKANLEIBBF();
		};
	}

	private void DNPHECICBGF()
	{
		INILIPKGLNK CS_0024_003C_003E8__locals24 = new INILIPKGLNK();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.showPositiveString = false;
		CS_0024_003C_003E8__locals24.resChoosenType2GroupId = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item in MJDKIGLPFCL)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (PBJHPCDLICA.ContainsKey(key))
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key));
				if (dataById.HPIFEMHEEMJ == 1)
				{
					if (PBJHPCDLICA.get_Item(key) != value)
					{
						CS_0024_003C_003E8__locals24.showPositiveString = true;
					}
					CS_0024_003C_003E8__locals24.resChoosenType2GroupId.set_Item(key, PBJHPCDLICA.get_Item(key));
					continue;
				}
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
				if (dataById2 == null)
				{
					CS_0024_003C_003E8__locals24.resChoosenType2GroupId.set_Item(key, value);
					continue;
				}
				if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0 && PBJHPCDLICA.get_Item(key) != value)
				{
					CS_0024_003C_003E8__locals24.showPositiveString = true;
				}
				if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
				{
					CS_0024_003C_003E8__locals24.resChoosenType2GroupId.set_Item(key, PBJHPCDLICA.get_Item(key));
				}
				else
				{
					CS_0024_003C_003E8__locals24.resChoosenType2GroupId.set_Item(key, value);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals24.resChoosenType2GroupId.set_Item(key, value);
			}
		}
		CS_0024_003C_003E8__locals24.costumeCode = CS_0024_003C_003E8__locals24.resChoosenType2GroupId.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
		uint num = BHADJBBLBDL.GPACFMHGKKJ;
		if (CS_0024_003C_003E8__locals24.costumeCode != num)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(LLJHKLCNPBL.AFALBEJNOGK, LLJHKLCNPBL.BJHIGAPDGBP, CS_0024_003C_003E8__locals24.costumeCode, (int no) =>
			{
				CS_0024_003C_003E8__locals24._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				if (no == -1000001)
				{
					CS_0024_003C_003E8__locals24._003C_003E4__this.DBHLMBCLJCE = CS_0024_003C_003E8__locals24.costumeCode;
					CS_0024_003C_003E8__locals24._003C_003E4__this.AJODFALIEEA(CS_0024_003C_003E8__locals24.showPositiveString);
					CS_0024_003C_003E8__locals24._003C_003E4__this.LKHACBGNPEJ(CS_0024_003C_003E8__locals24.resChoosenType2GroupId);
				}
			});
		}
		else
		{
			DBHLMBCLJCE = CS_0024_003C_003E8__locals24.costumeCode;
			AJODFALIEEA(CS_0024_003C_003E8__locals24.showPositiveString);
			LKHACBGNPEJ(CS_0024_003C_003E8__locals24.resChoosenType2GroupId);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
