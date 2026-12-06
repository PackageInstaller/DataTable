using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLHIDLMNHFE
{
	[CompilerGenerated]
	private sealed class DGPILAKNEAM
	{
		public int cost;

		public MLHIDLMNHFE _003C_003E4__this;

		public DGPILAKNEAM()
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

		internal void MILFMEIPHEI()
		{
			if (cost > 0 && _003C_003E4__this.AFIJLFEJIAP.LEMMOOEPCDK(_003C_003E4__this.CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM) < cost)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(597080));
				return;
			}
			_003C_003E4__this.AFIJLFEJIAP.NDMKPANMPDN((int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001 && _003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket)
				{
					_003C_003E4__this.LNOFDMHOPCB();
					Singleton<MessageSystemEx>.Instance.SendMessage(43018u, null);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class KGBFEDMALGI
	{
		public MLHIDLMNHFE _003C_003E4__this;

		public int count;

		public FPMEMJGMAJF _003C_003E9__3;

		public Action _003C_003E9__2;

		internal void BKGJEHKNOCM()
		{
			_003C_003E4__this.AFIJLFEJIAP.NHABFPCCDOO(_003C_003E4__this.CKFJIEDLGHC, count, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeIn");
					_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeOut");
					_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeOut");
					_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeIn");
					uint cKFJIEDLGHC = _003C_003E4__this.CKFJIEDLGHC;
					List<uint> lBMKLJBAIOE = _003C_003E4__this.LBMKLJBAIOE;
					_003C_003E4__this.GBBPOMKLLHP();
					uint pAPJDGEPNMB = ((_003C_003E4__this.LOOMHNNCLAL != null) ? _003C_003E4__this.LOOMHNNCLAL.FILEGIMMGKF : 0u);
					_003C_003E4__this.LBMKLJBAIOE = GOKBKCFFLBP(lBMKLJBAIOE, _003C_003E4__this.GHBFNGJIIHJ(pAPJDGEPNMB));
					_003C_003E4__this.CKFJIEDLGHC = (_003C_003E4__this.LBMKLJBAIOE.Contains(cKFJIEDLGHC) ? cKFJIEDLGHC : 0u);
					_003C_003E4__this.DGCPPIEOFKP.NDHGHLJMJKB = _003C_003E4__this.LBMKLJBAIOE.Count;
					_003C_003E4__this.DGCPPIEOFKP.OOBMAFNFHCM();
					if (_003C_003E4__this.CKFJIEDLGHC != 0)
					{
						int num = _003C_003E4__this.LBMKLJBAIOE.IndexOf(_003C_003E4__this.CKFJIEDLGHC);
						if (num >= 0 && !_003C_003E4__this.DGCPPIEOFKP.NFPCBJLKFBL(num))
						{
							_003C_003E4__this.DGCPPIEOFKP.CHMBEHKCGJE(num, IBNEEGGFFAD: false);
						}
						_003C_003E4__this.ONACPJFHKGB(_003C_003E4__this.CKFJIEDLGHC);
					}
					else
					{
						_003C_003E4__this.KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
						_003C_003E4__this.IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(43008u, null);
				}
			});
		}

		internal void MLIBPPAOHKA(GameObject o)
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (_003C_003E4__this.KEDFCMEOGBH)
			{
				_003C_003E4__this.LDOMBAGFDJC();
				return;
			}
			string text = "";
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(_003C_003E4__this.CKFJIEDLGHC);
			if (dataById == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
			{
				return;
			}
			if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
			{
				for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
				{
					uint num = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
					uint num2 = (uint)MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[i]);
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
					if (dataById2 != null)
					{
						num2 *= (uint)count;
						text += $"{num2}{dataById2.MOLMKCBPIAH.EFBNCCHMFCE}";
						if (i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count - 1)
						{
							text += ",";
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
				{
					uint num3 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
					uint num4 = (uint)MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.IDJKLDNOAAA.DNKINNAGKKE[j]);
					OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
					if (dataById3 != null)
					{
						num4 *= (uint)count;
						text += $"{num4}{dataById3.MOLMKCBPIAH.EFBNCCHMFCE}";
						if (j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count - 1)
						{
							text += ",";
						}
					}
				}
			}
			MessageBox.IDEHOODMEJI("ESStoreBuy", HOMJKCMHFCE.OEFJKLGKDEC(2010013, text), () =>
			{
				_003C_003E4__this.AFIJLFEJIAP.NHABFPCCDOO(_003C_003E4__this.CKFJIEDLGHC, count, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
						_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeIn");
						_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeOut");
						_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeOut");
						_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeIn");
						uint cKFJIEDLGHC = _003C_003E4__this.CKFJIEDLGHC;
						List<uint> lBMKLJBAIOE = _003C_003E4__this.LBMKLJBAIOE;
						_003C_003E4__this.GBBPOMKLLHP();
						uint pAPJDGEPNMB = ((_003C_003E4__this.LOOMHNNCLAL != null) ? _003C_003E4__this.LOOMHNNCLAL.FILEGIMMGKF : 0u);
						_003C_003E4__this.LBMKLJBAIOE = GOKBKCFFLBP(lBMKLJBAIOE, _003C_003E4__this.GHBFNGJIIHJ(pAPJDGEPNMB));
						_003C_003E4__this.CKFJIEDLGHC = (_003C_003E4__this.LBMKLJBAIOE.Contains(cKFJIEDLGHC) ? cKFJIEDLGHC : 0u);
						_003C_003E4__this.DGCPPIEOFKP.NDHGHLJMJKB = _003C_003E4__this.LBMKLJBAIOE.Count;
						_003C_003E4__this.DGCPPIEOFKP.OOBMAFNFHCM();
						if (_003C_003E4__this.CKFJIEDLGHC != 0)
						{
							int num5 = _003C_003E4__this.LBMKLJBAIOE.IndexOf(_003C_003E4__this.CKFJIEDLGHC);
							if (num5 >= 0 && !_003C_003E4__this.DGCPPIEOFKP.NFPCBJLKFBL(num5))
							{
								_003C_003E4__this.DGCPPIEOFKP.CHMBEHKCGJE(num5, IBNEEGGFFAD: false);
							}
							_003C_003E4__this.ONACPJFHKGB(_003C_003E4__this.CKFJIEDLGHC);
						}
						else
						{
							_003C_003E4__this.KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
							_003C_003E4__this.IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
						}
						Singleton<MessageSystemEx>.Instance.SendMessage(43008u, null);
					}
				});
			}, null, GAMGJNIMBJF: true);
		}

		public KGBFEDMALGI()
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

		internal void DAGMOKCJCMC(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeIn");
			_003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeOut");
			_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeOut");
			_003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeIn");
			uint cKFJIEDLGHC = _003C_003E4__this.CKFJIEDLGHC;
			List<uint> lBMKLJBAIOE = _003C_003E4__this.LBMKLJBAIOE;
			_003C_003E4__this.GBBPOMKLLHP();
			uint pAPJDGEPNMB = ((_003C_003E4__this.LOOMHNNCLAL != null) ? _003C_003E4__this.LOOMHNNCLAL.FILEGIMMGKF : 0u);
			_003C_003E4__this.LBMKLJBAIOE = GOKBKCFFLBP(lBMKLJBAIOE, _003C_003E4__this.GHBFNGJIIHJ(pAPJDGEPNMB));
			_003C_003E4__this.CKFJIEDLGHC = (_003C_003E4__this.LBMKLJBAIOE.Contains(cKFJIEDLGHC) ? cKFJIEDLGHC : 0u);
			_003C_003E4__this.DGCPPIEOFKP.NDHGHLJMJKB = _003C_003E4__this.LBMKLJBAIOE.Count;
			_003C_003E4__this.DGCPPIEOFKP.OOBMAFNFHCM();
			if (_003C_003E4__this.CKFJIEDLGHC != 0)
			{
				int num = _003C_003E4__this.LBMKLJBAIOE.IndexOf(_003C_003E4__this.CKFJIEDLGHC);
				if (num >= 0 && !_003C_003E4__this.DGCPPIEOFKP.NFPCBJLKFBL(num))
				{
					_003C_003E4__this.DGCPPIEOFKP.CHMBEHKCGJE(num, IBNEEGGFFAD: false);
				}
				_003C_003E4__this.ONACPJFHKGB(_003C_003E4__this.CKFJIEDLGHC);
			}
			else
			{
				_003C_003E4__this.KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
				_003C_003E4__this.IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(43008u, null);
		}

		internal void PPONPGHKOLC(GameObject o)
		{
			if (_003C_003E4__this.KEDFCMEOGBH)
			{
				_003C_003E4__this.LDOMBAGFDJC();
				return;
			}
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(_003C_003E4__this.CKFJIEDLGHC);
			if (dataById == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
			{
				return;
			}
			if (dataById.HGDBDGCDPJF == 1)
			{
				uint num = dataById.IDJKLDNOAAA.OMLJOLDNBOE[0];
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				if (dataById2 != null)
				{
					if (_003C_003E4__this.DHHOFHECHDO)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010016, dataById2.MOLMKCBPIAH.EFBNCCHMFCE));
					}
					else if (_003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBlackmarket)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002046));
					}
					else
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010035));
					}
				}
			}
			else if (dataById.HGDBDGCDPJF == 2)
			{
				if (_003C_003E4__this.DHHOFHECHDO)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010034));
				}
				else if (_003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBlackmarket)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002046));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010035));
				}
			}
		}
	}

	private ScrollListChild DFODLJMGCHH;

	private Dictionary<uint, GILJBOABHEI> OKNFAMEKGGH = new Dictionary<uint, GILJBOABHEI>();

	private IIHJOOOFPJD KAAGAHCGANB;

	private JJOMLLLFHJG BALEFBAKCKI;

	private RectTransform DIAAICBBCJB;

	private RectTransform KGNMKEDOBIM;

	private RectTransform IOCLOPGHKIP;

	private RectTransform GNFHEGJOLAO;

	private RectTransform HKHEJODOBPB;

	private Action<Transform, uint> IPCDPBOCCBJ;

	private List<uint> MBJMFGFDLAE = new List<uint>();

	private List<uint> GAHIGFNBIKF = new List<uint>();

	private List<uint> JLEGFMMMJAD = new List<uint>();

	private List<uint> EEENFGCCOBA = new List<uint>();

	private List<uint> IOJGKFDLPHD = new List<uint>();

	private List<uint> NOONOFHNLGN = new List<uint>();

	private ALBNDPJILAF AFIJLFEJIAP;

	private EEDOPBBPJBL.KIGMJCFDANM CGMDBEEJCFK;

	private uint IHACEAKINNP = 1u;

	private ComScreenItemV2ESOutsideStore EBBIPMOILFB;

	public uint CKFJIEDLGHC;

	private NDFEHHOFCFB IBLPMEFEFNJ;

	private long BBNBDAFLEJE;

	private long OHIEDPFMGDJ;

	private bool OEOKNAMNIOP;

	private long HMLCNEAJDIL;

	private bool FBFPIFDDHLH;

	private List<uint> LBMKLJBAIOE = new List<uint>();

	private GILJBOABHEI LOOMHNNCLAL;

	private bool DHHOFHECHDO;

	private bool KEDFCMEOGBH;

	private bool IMIOKGLNDGP;

	private uint CBEBODBJBOA;

	private int JMOECOKADLL;

	private string NBNCOCKNHGI = "ESStoreBuy";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController DGCPPIEOFKP;

	private ScrollListChild KOCBNKNKOKE;

	private Button DIPLBHKBAPA;

	private Button EABOBFCEOPF;

	private RectTransform BIFBDIONEEM;

	private RectTransform OHKMBHIGNEL;

	private RectTransform DEFCFBIDAHH;

	private Text PMCMJHGAMNF;

	private Text NEDICNIANNC;

	private ScrollListChild CNODDLCPOEL;

	private RectTransform IBJOCGEIPMH;

	private Animator OCGDGOAECLG;

	private RectTransform BIADDINIJDP;

	private RectTransform EMFBHFFAOBC;

	private GFButton LDCNPBDAFHA;

	private Text LGNJNCJGGEG;

	private Text LCMCGJHCCIL;

	private Image KCBMAMGEONB;

	private Text NMKAEOOJCOO;

	private RectTransform MACDDBDGMIM;

	private GFButton FMGDAABHLHA;

	private RectTransform PJMFLLBOAAN;

	private Text LNBAMEDBDHJ;

	private GFButton KHFNHKIBFEF;

	private Button CKPHHHHKFII;

	private Button CGLDHKGDKLH;

	private Image HLFPKEDGPNN;

	private Text POLLHGLNHMB;

	private RectTransform KMFAKKBEEPD;

	private ScrollListChild KKNFAEHGLGF;

	private bool PFKMBHLCNGA
	{
		get
		{
			if (AFIJLFEJIAP != null)
			{
				return AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket;
			}
			return false;
		}
	}

	private bool PHOCKDLIOMD => IHACEAKINNP == 2;

	private void MLMNAAPKNAK()
	{
		PJMFLLBOAAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FBFPIFDDHLH = false;
	}

	private void HHIDBGMBKAF()
	{
		if (CGMDBEEJCFK.CMMIDOMAAOA)
		{
			NMKAEOOJCOO.text = CGMDBEEJCFK.PBBEGHOAFHI.LFONCMEPMGN();
		}
	}

	private uint MEKJMDKBLMC()
	{
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CKFJIEDLGHC);
		if (dataById == null || dataById.HGDBDGCDPJF != 1)
		{
			return 0u;
		}
		if (dataById.IDJKLDNOAAA == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
		{
			return 0u;
		}
		return dataById.IDJKLDNOAAA.OMLJOLDNBOE[0];
	}

	private void LDOMBAGFDJC()
	{
		if (IMIOKGLNDGP)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010059, PFADNBHLOPK(Singleton<MHJIIPMGNOD>.Instance.HFMGFOPCGAN())));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010062, PFADNBHLOPK(Singleton<MHJIIPMGNOD>.Instance.JCOMLMOEGEJ())));
		}
	}

	private void KFAAIBKIACA()
	{
		foreach (KeyValuePair<uint, GILJBOABHEI> item in OKNFAMEKGGH)
		{
			uint key = item.Key;
			GILJBOABHEI value = item.Value;
			List<uint> list = GHBFNGJIIHJ(key);
			if (value == null)
			{
				continue;
			}
			value.LIECKMJFODD(FMDHHEJLPML: false);
			foreach (uint item2 in list)
			{
				if (AFIJLFEJIAP.NDDICFEMDKO(item2))
				{
					value.LIECKMJFODD(FMDHHEJLPML: true);
					break;
				}
			}
		}
	}

	public void ONACPJFHKGB(uint EONGALBBLOO)
	{
		if (KAAGAHCGANB == null)
		{
			KAAGAHCGANB = new IIHJOOOFPJD(KOCBNKNKOKE.GHHMGPGKEBD(), new MMPKIAHMKAK(AFIJLFEJIAP));
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		if (dataById != null && dataById.MBDABOECGJH.OMLJOLDNBOE.Count != 0)
		{
			uint iMBDBDFDNLH = dataById.MBDABOECGJH.OMLJOLDNBOE[0];
			uint iMBDBDFDNLH2 = dataById.MBDABOECGJH.DNKINNAGKKE[0];
			NJEDNGHNLKB oIAPNLFMIFI = new NJEDNGHNLKB
			{
				LPPNHNIELOA = iMBDBDFDNLH,
				PLOJGEPEHHL = (int)iMBDBDFDNLH2
			};
			IIHJOOOFPJD.DNPAJFIGKFA bLBAOLKJKLI = new IIHJOOOFPJD.DNPAJFIGKFA
			{
				DLPNOHGPCCJ = AFIJLFEJIAP.HECOJIFEGPF,
				LBDGPDDJFGL = EONGALBBLOO,
				MDGMOALONOI = EEENFGCCOBA.Contains(EONGALBBLOO)
			};
			KAAGAHCGANB.PKBKGFGNFBL(oIAPNLFMIFI, IIHJOOOFPJD.FDODPNKJOIB.ShopBuy, bLBAOLKJKLI);
		}
	}

	public void JLLMAJENLAN(int CCFNJIAIHMB)
	{
		BIFBDIONEEM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		DEFCFBIDAHH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CKFJIEDLGHC);
		if (dataById == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
		{
			return;
		}
		bool flag = AFIJLFEJIAP.IHPOEEJPHML(CKFJIEDLGHC);
		IBJOCGEIPMH.EJIOKCJNFOL(!flag);
		if (flag)
		{
			return;
		}
		if (dataById.HGDBDGCDPJF == 1)
		{
			DEFCFBIDAHH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			HLFPKEDGPNN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(dataById.IDJKLDNOAAA.OMLJOLDNBOE[0]));
			int num = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.IDJKLDNOAAA.DNKINNAGKKE[0]) * CCFNJIAIHMB;
			int num2 = 0;
			int num3 = AFIJLFEJIAP.LEMMOOEPCDK(dataById.IDJKLDNOAAA.OMLJOLDNBOE[0]);
			bool flag2 = num3 >= num;
			if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
			{
				num2 = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[0]) * CCFNJIAIHMB;
				flag2 = num3 >= num2;
			}
			if (flag2)
			{
				if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					PMCMJHGAMNF.EJIOKCJNFOL(JMIBAFKJDJF: true);
					num2 = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[0]) * CCFNJIAIHMB;
					PMCMJHGAMNF.text = num.ToString();
					NEDICNIANNC.text = $"{num3}/{num2}";
				}
				else
				{
					NEDICNIANNC.text = $"{num3}/{num}";
					PMCMJHGAMNF.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
			}
			else
			{
				PMCMJHGAMNF.EJIOKCJNFOL(JMIBAFKJDJF: false);
				if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					num2 = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[0]) * CCFNJIAIHMB;
					NEDICNIANNC.text = $"<color=#ca280d>{num3}</color>/{num2}";
				}
				else
				{
					NEDICNIANNC.text = $"<color=#ca280d>{num3}</color>/{num}";
				}
			}
		}
		else
		{
			if (dataById.HGDBDGCDPJF != 2)
			{
				return;
			}
			BIFBDIONEEM.EJIOKCJNFOL(JMIBAFKJDJF: true);
			foreach (Transform item in CNODDLCPOEL.transform)
			{
				if (item.gameObject.activeSelf)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
			if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
			{
				for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
				{
					uint kOKKEMABOMA = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
					int iNBEPFFJIJG = (int)dataById.CBGNFEICFLJ.DNKINNAGKKE[i] * CCFNJIAIHMB;
					new NDFEHHOFCFB.NEIPJHHKEKC(CNODDLCPOEL.GHHMGPGKEBD(), AFIJLFEJIAP).PKBKGFGNFBL(kOKKEMABOMA, (uint)iNBEPFFJIJG, i == 0, KENGOHGLJCN: true);
				}
			}
			else
			{
				for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
				{
					uint kOKKEMABOMA2 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
					int iNBEPFFJIJG2 = (int)dataById.IDJKLDNOAAA.DNKINNAGKKE[j] * CCFNJIAIHMB;
					new NDFEHHOFCFB.NEIPJHHKEKC(CNODDLCPOEL.GHHMGPGKEBD(), AFIJLFEJIAP).PKBKGFGNFBL(kOKKEMABOMA2, (uint)iNBEPFFJIJG2, j == 0, KENGOHGLJCN: true);
				}
			}
		}
	}

	[CompilerGenerated]
	private void PBBBFHPNLCL(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001 && AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket)
		{
			LNOFDMHOPCB();
			Singleton<MessageSystemEx>.Instance.SendMessage(43018u, null);
		}
	}

	public void LKOLLIOIEBI()
	{
		if (CGMDBEEJCFK == null || !IIOABMACGMK.gameObject.activeInHierarchy)
		{
			return;
		}
		EAGKBDHPNLO();
		HHIDBGMBKAF();
		BIDIMGLMAMB();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (HMLCNEAJDIL == 0L || BBNBDAFLEJE == 0L)
		{
			HMLCNEAJDIL = num;
		}
		else
		{
			if (HMLCNEAJDIL >= num)
			{
				return;
			}
			HMLCNEAJDIL = num;
			if (num < BBNBDAFLEJE || OEOKNAMNIOP || OHIEDPFMGDJ == BBNBDAFLEJE)
			{
				return;
			}
			OHIEDPFMGDJ = BBNBDAFLEJE;
			OEOKNAMNIOP = true;
			AFIJLFEJIAP.JDDNKMJFFLL((int FBALCCPOKGO) =>
			{
				OEOKNAMNIOP = false;
				if (FBALCCPOKGO != -1000001)
				{
					OHIEDPFMGDJ = 0L;
				}
				else
				{
					EGHAADOGAPH();
					NCLAMCCFCJD();
					ONACPJFHKGB(CKFJIEDLGHC);
				}
			});
		}
	}

	private void MPNKJNFCICE(List<uint> APOCEFEPLFD)
	{
		if (PFKMBHLCNGA && !(EBBIPMOILFB == null))
		{
			EBBIPMOILFB.AMKKJPIGCHE(APOCEFEPLFD, GMPAEDEJLOF, HINLOJLPJCB);
		}
	}

	private void HFGHOEOFEME(uint FILEGIMMGKF)
	{
		if (!(POLLHGLNHMB == null))
		{
			if (FILEGIMMGKF == 0)
			{
				POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016004);
				return;
			}
			FDHPGANCBJC dataById = LKPKEOCIFAI.AHLAIPGBLII.GetDataById(FILEGIMMGKF, ignoreEmpty: true);
			POLLHGLNHMB.text = ((dataById != null && dataById.MOLMKCBPIAH != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
	}

	[CompilerGenerated]
	private void FPBACOCKCGP(GameObject BPHHALPPCME)
	{
		DGPILAKNEAM CS_0024_003C_003E8__locals11 = new DGPILAKNEAM();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		int num = AFIJLFEJIAP.KPGJPGAHDMG();
		int num2 = CGMDBEEJCFK.PBBEGHOAFHI.FLJIBJPOFDB;
		if (num2 <= num)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(2010042));
			return;
		}
		string text = "";
		CS_0024_003C_003E8__locals11.cost = CGMDBEEJCFK.PBBEGHOAFHI.GGFPDCFEFPB(num);
		if (CS_0024_003C_003E8__locals11.cost == 0)
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2010044), num2 - num);
		}
		else
		{
			string arg = HOMJKCMHFCE.OMFPOKKFHHO(CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM)?.LOFOELMBDBM.EFBNCCHMFCE ?? string.Empty;
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2010043), CS_0024_003C_003E8__locals11.cost, arg, num2 - num);
		}
		MessageBox.IDEHOODMEJI("ESStoreRefresh", text, () =>
		{
			if (CS_0024_003C_003E8__locals11.cost > 0 && CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.LEMMOOEPCDK(CS_0024_003C_003E8__locals11._003C_003E4__this.CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM) < CS_0024_003C_003E8__locals11.cost)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(597080));
			}
			else
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.NDMKPANMPDN((int FBALCCPOKGO) =>
				{
					if (FBALCCPOKGO == -1000001 && CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket)
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.LNOFDMHOPCB();
						Singleton<MessageSystemEx>.Instance.SendMessage(43018u, null);
					}
				});
			}
		}, null, GAMGJNIMBJF: true);
	}

	private Button PINIFOOOEAA()
	{
		if (!PHOCKDLIOMD)
		{
			return DIPLBHKBAPA;
		}
		return CKPHHHHKFII;
	}

	private bool GMPAEDEJLOF(uint EONGALBBLOO)
	{
		return EEENFGCCOBA.Contains(EONGALBBLOO);
	}

	private void BMLOKDCNFPJ(List<uint> IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		for (int num = IMJEPJKHLDA.Count - 1; num >= 0; num--)
		{
			uint num2 = IMJEPJKHLDA.get_Item(num);
			if (AFIJLFEJIAP.IHPOEEJPHML(num2))
			{
				EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num2, ignoreEmpty: true);
				if (dataById != null)
				{
					IMJEPJKHLDA.RemoveAt(num);
					if (dataById.MANKKAENDCP == 1)
					{
						IOJGKFDLPHD.Add(num2);
					}
					else
					{
						NOONOFHNLGN.Add(num2);
					}
				}
			}
		}
	}

	private void GKLPKLPOHPA()
	{
		if (!(EBBIPMOILFB != null) && !(KKNFAEHGLGF == null))
		{
			EBBIPMOILFB = Singleton<NNHAJKKJGGJ>.Instance.DCGMJAPOOAB(KKNFAEHGLGF.gameObject, null, CEODALBLBCJ, IIOABMACGMK.gameObject);
		}
	}

	private bool HINLOJLPJCB(uint EONGALBBLOO)
	{
		if (AFIJLFEJIAP != null)
		{
			return AFIJLFEJIAP.IHPOEEJPHML(EONGALBBLOO);
		}
		return false;
	}

	private void CEODALBLBCJ()
	{
		if (!PFKMBHLCNGA || LOOMHNNCLAL == null || DGCPPIEOFKP == null)
		{
			return;
		}
		bool flag = EBBIPMOILFB != null && EBBIPMOILFB.ECNJIKJPOMN();
		uint cKFJIEDLGHC = CKFJIEDLGHC;
		LBMKLJBAIOE = GHBFNGJIIHJ(LOOMHNNCLAL.FILEGIMMGKF);
		if (flag)
		{
			CKFJIEDLGHC = ((LBMKLJBAIOE.Count > 0) ? LBMKLJBAIOE.get_Item(0) : 0u);
		}
		else
		{
			CKFJIEDLGHC = ((cKFJIEDLGHC != 0 && LBMKLJBAIOE.Contains(cKFJIEDLGHC)) ? cKFJIEDLGHC : 0u);
		}
		IBLPMEFEFNJ?.OCJHPGDFPFE(FMDHHEJLPML: false);
		IBLPMEFEFNJ = null;
		DGCPPIEOFKP.NDHGHLJMJKB = LBMKLJBAIOE.Count;
		DGCPPIEOFKP.OOBMAFNFHCM();
		if (CKFJIEDLGHC == 0)
		{
			if (flag)
			{
				KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
				IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			return;
		}
		int num = LBMKLJBAIOE.IndexOf(CKFJIEDLGHC);
		if (flag)
		{
			if (!EEENFGCCOBA.Contains(CKFJIEDLGHC))
			{
				AFIJLFEJIAP.MHGHCBFCGMA(CKFJIEDLGHC, 1);
			}
			KFAAIBKIACA();
			ONACPJFHKGB(CKFJIEDLGHC);
			if (EEENFGCCOBA.Contains(CKFJIEDLGHC))
			{
				IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			if (num >= 0)
			{
				DGCPPIEOFKP.CHMBEHKCGJE(num, IBNEEGGFFAD: false);
			}
		}
		else if (num >= 0 && !DGCPPIEOFKP.NFPCBJLKFBL(num))
		{
			DGCPPIEOFKP.CHMBEHKCGJE(num, IBNEEGGFFAD: false);
		}
	}

	private void AELOGJELKDB()
	{
		if (KHFNHKIBFEF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(KHFNHKIBFEF).onClick = (GameObject BPHHALPPCME) =>
			{
				IPCDPBOCCBJ?.Invoke(KHFNHKIBFEF.transform, MEKJMDKBLMC());
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = (GameObject BPHHALPPCME) =>
		{
			DGPILAKNEAM CS_0024_003C_003E8__locals11 = new DGPILAKNEAM();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			int num = AFIJLFEJIAP.KPGJPGAHDMG();
			int num2 = CGMDBEEJCFK.PBBEGHOAFHI.FLJIBJPOFDB;
			if (num2 <= num)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(2010042));
			}
			else
			{
				string text = "";
				CS_0024_003C_003E8__locals11.cost = CGMDBEEJCFK.PBBEGHOAFHI.GGFPDCFEFPB(num);
				if (CS_0024_003C_003E8__locals11.cost == 0)
				{
					text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2010044), num2 - num);
				}
				else
				{
					string arg = HOMJKCMHFCE.OMFPOKKFHHO(CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM)?.LOFOELMBDBM.EFBNCCHMFCE ?? string.Empty;
					text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2010043), CS_0024_003C_003E8__locals11.cost, arg, num2 - num);
				}
				MessageBox.IDEHOODMEJI("ESStoreRefresh", text, () =>
				{
					if (CS_0024_003C_003E8__locals11.cost > 0 && CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.LEMMOOEPCDK(CS_0024_003C_003E8__locals11._003C_003E4__this.CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM) < CS_0024_003C_003E8__locals11.cost)
					{
						PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(597080));
					}
					else
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.NDMKPANMPDN((int FBALCCPOKGO) =>
						{
							if (FBALCCPOKGO == -1000001 && CS_0024_003C_003E8__locals11._003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket)
							{
								CS_0024_003C_003E8__locals11._003C_003E4__this.LNOFDMHOPCB();
								Singleton<MessageSystemEx>.Instance.SendMessage(43018u, null);
							}
						});
					}
				}, null, GAMGJNIMBJF: true);
			}
		};
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < LBMKLJBAIOE.Count && OIAPNLFMIFI.DMLAAAJAFLL is NDFEHHOFCFB nDFEHHOFCFB)
		{
			nDFEHHOFCFB.PKBKGFGNFBL(LBMKLJBAIOE.get_Item(JFDBEBMJNEE), ENBLLELIKIH, EEENFGCCOBA.Contains(LBMKLJBAIOE.get_Item(JFDBEBMJNEE)));
			bool flag = nDFEHHOFCFB.LBDGPDDJFGL == CKFJIEDLGHC;
			nDFEHHOFCFB.OCJHPGDFPFE(flag);
			if (flag)
			{
				IBLPMEFEFNJ = nDFEHHOFCFB;
			}
		}
	}

	private void NKAKMPLECBP()
	{
		bool flag = PFKMBHLCNGA && PJIOJKIHFNO();
		KMFAKKBEEPD.KJKHOEOBEPE(flag);
		if (flag)
		{
			GKLPKLPOHPA();
			EBBIPMOILFB.LPAGPEOFIOA(!PHOCKDLIOMD);
		}
	}

	private void FAKGFOONFOE()
	{
		DIPLBHKBAPA.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EABOBFCEOPF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		CKPHHHHKFII.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		CGLDHKGDKLH.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private bool PJIOJKIHFNO()
	{
		if (AFIJLFEJIAP == null)
		{
			return false;
		}
		if (BALEFBAKCKI != null && BALEFBAKCKI.IHGDNGKAEBP == 2)
		{
			return AFIJLFEJIAP.JENHBCEPDHA();
		}
		if (IHACEAKINNP == 2)
		{
			return AFIJLFEJIAP.JENHBCEPDHA();
		}
		return AFIJLFEJIAP.PAELEOGPPFH();
	}

	private void EGHAADOGAPH()
	{
		List<LoopGridViewItem> list = DGCPPIEOFKP?.MPMPDFCPKKC();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (!(loopGridViewItem == null))
			{
				PLPAJEHLGFB(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}

	public void ENBLLELIKIH(uint EONGALBBLOO, NDFEHHOFCFB BBMNEBPFMPL)
	{
		IBLPMEFEFNJ?.OCJHPGDFPFE(FMDHHEJLPML: false);
		IBLPMEFEFNJ = BBMNEBPFMPL;
		IBLPMEFEFNJ?.OCJHPGDFPFE(FMDHHEJLPML: true);
		if (!EEENFGCCOBA.Contains(EONGALBBLOO))
		{
			AFIJLFEJIAP.MHGHCBFCGMA(EONGALBBLOO, 1);
		}
		KFAAIBKIACA();
		CKFJIEDLGHC = EONGALBBLOO;
		ONACPJFHKGB(CKFJIEDLGHC);
		if (EEENFGCCOBA.Contains(EONGALBBLOO))
		{
			IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	private void LEPPDNCLONN(List<uint> APOCEFEPLFD)
	{
		if (APOCEFEPLFD == null)
		{
			return;
		}
		for (int num = APOCEFEPLFD.Count - 1; num >= 0; num--)
		{
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(APOCEFEPLFD.get_Item(num), ignoreEmpty: true);
			if (dataById == null || dataById.FDGABANLGJB != IHACEAKINNP)
			{
				APOCEFEPLFD.RemoveAt(num);
			}
		}
	}

	private Button MMAEONHGIEE()
	{
		if (!PHOCKDLIOMD)
		{
			return EABOBFCEOPF;
		}
		return CGLDHKGDKLH;
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		NDFEHHOFCFB iMBDBDFDNLH = new NDFEHHOFCFB(OIAPNLFMIFI.HEBBAPGFALO, AFIJLFEJIAP);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void OBJLGCCFKAJ(GameObject BPHHALPPCME)
	{
		if (!(AFIJLFEJIAP is DCGFOECLONF))
		{
			return;
		}
		EEDOPBBPJBL.KIGMJCFDANM cGMDBEEJCFK = CGMDBEEJCFK;
		if (cGMDBEEJCFK != null && cGMDBEEJCFK.CMMIDOMAAOA)
		{
			if (PJMFLLBOAAN.gameObject.activeSelf)
			{
				MLMNAAPKNAK();
				return;
			}
			LNBAMEDBDHJ.text = CGMDBEEJCFK.PBBEGHOAFHI.MKNDMNLBAIC();
			PJMFLLBOAAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(PJMFLLBOAAN);
			FBFPIFDDHLH = true;
		}
	}

	public void HAFKPIKMHGI()
	{
		if (DFODLJMGCHH == null)
		{
			return;
		}
		foreach (Transform item in DFODLJMGCHH.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		GBBPOMKLLHP();
		OKNFAMEKGGH.Clear();
		GILJBOABHEI gILJBOABHEI = new GILJBOABHEI(DFODLJMGCHH.GHHMGPGKEBD());
		gILJBOABHEI.PKBKGFGNFBL(GILJBOABHEI.JBCLMJENGKK.Buy, 0u, OICBBCENBPF);
		OKNFAMEKGGH.Add(0u, gILJBOABHEI);
		LKPKEOCIFAI.AHLAIPGBLII.ForcePreLoadAll();
		List<FDHPGANCBJC> list = new List<FDHPGANCBJC>(LKPKEOCIFAI.AHLAIPGBLII.GetList());
		list.Sort((FDHPGANCBJC a, FDHPGANCBJC b) => a.HDLBLNMJEIF.CompareTo(b.HDLBLNMJEIF));
		foreach (FDHPGANCBJC item2 in list)
		{
			if (GHBFNGJIIHJ(item2.IHCHOJFOAAJ).Count != 0)
			{
				GILJBOABHEI gILJBOABHEI2 = new GILJBOABHEI(DFODLJMGCHH.GHHMGPGKEBD());
				gILJBOABHEI2.PKBKGFGNFBL(GILJBOABHEI.JBCLMJENGKK.Buy, item2.IHCHOJFOAAJ, OICBBCENBPF);
				gILJBOABHEI2.OCJHPGDFPFE(AEGBDPPNNHC: false);
				OKNFAMEKGGH.Add(item2.IHCHOJFOAAJ, gILJBOABHEI2);
			}
		}
		LOOMHNNCLAL = null;
		OICBBCENBPF(0u);
	}

	[CompilerGenerated]
	private void MINJOPFMLJA(GameObject BPHHALPPCME)
	{
		IPCDPBOCCBJ?.Invoke(KHFNHKIBFEF.transform, MEKJMDKBLMC());
	}

	public void OJBDEANINHD()
	{
		if (JMOECOKADLL > 0 && CKFJIEDLGHC != 0 && !(IIOABMACGMK == null) && IIOABMACGMK.gameObject.activeSelf)
		{
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CKFJIEDLGHC);
			if (dataById != null && dataById.HGDBDGCDPJF == 1 && dataById.IDJKLDNOAAA != null && dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count != 0 && dataById.IDJKLDNOAAA.OMLJOLDNBOE[0] == 1)
			{
				KILBMMBEPDL(JMOECOKADLL);
			}
		}
	}

	private void GBBPOMKLLHP()
	{
		AFIJLFEJIAP.CCONJEFHOBD(out GAHIGFNBIKF, out JLEGFMMMJAD, out IOJGKFDLPHD);
		LEPPDNCLONN(GAHIGFNBIKF);
		LEPPDNCLONN(JLEGFMMMJAD);
		OOKBKFOJHJF();
		LEPPDNCLONN(IOJGKFDLPHD);
		OIHBOALFIDN();
	}

	public void HIBECECNPBA(int CCFNJIAIHMB)
	{
		KGBFEDMALGI CS_0024_003C_003E8__locals42 = new KGBFEDMALGI();
		CS_0024_003C_003E8__locals42._003C_003E4__this = this;
		CS_0024_003C_003E8__locals42.count = CCFNJIAIHMB;
		MHCKECCEIAH.DCCGIKDBLPO(MMAEONHGIEE()).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				if (CS_0024_003C_003E8__locals42._003C_003E4__this.KEDFCMEOGBH)
				{
					CS_0024_003C_003E8__locals42._003C_003E4__this.LDOMBAGFDJC();
				}
				else
				{
					string text = "";
					EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC);
					if (dataById != null && dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count != 0)
					{
						if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
						{
							for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
							{
								uint num = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
								uint num2 = (uint)MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[i]);
								OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
								if (dataById2 != null)
								{
									num2 *= (uint)CS_0024_003C_003E8__locals42.count;
									text += $"{num2}{dataById2.MOLMKCBPIAH.EFBNCCHMFCE}";
									if (i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count - 1)
									{
										text += ",";
									}
								}
							}
						}
						else
						{
							for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
							{
								uint num3 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
								uint num4 = (uint)MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.IDJKLDNOAAA.DNKINNAGKKE[j]);
								OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
								if (dataById3 != null)
								{
									num4 *= (uint)CS_0024_003C_003E8__locals42.count;
									text += $"{num4}{dataById3.MOLMKCBPIAH.EFBNCCHMFCE}";
									if (j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count - 1)
									{
										text += ",";
									}
								}
							}
						}
						MessageBox.IDEHOODMEJI("ESStoreBuy", HOMJKCMHFCE.OEFJKLGKDEC(2010013, text), () =>
						{
							CS_0024_003C_003E8__locals42._003C_003E4__this.AFIJLFEJIAP.NHABFPCCDOO(CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC, CS_0024_003C_003E8__locals42.count, (int ret) =>
							{
								if (ret == -1000001)
								{
									Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
									CS_0024_003C_003E8__locals42._003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeIn");
									CS_0024_003C_003E8__locals42._003C_003E4__this.OCGDGOAECLG.ResetTrigger("FadeOut");
									CS_0024_003C_003E8__locals42._003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeOut");
									CS_0024_003C_003E8__locals42._003C_003E4__this.OCGDGOAECLG.SetTrigger("FadeIn");
									uint cKFJIEDLGHC = CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC;
									List<uint> lBMKLJBAIOE = CS_0024_003C_003E8__locals42._003C_003E4__this.LBMKLJBAIOE;
									CS_0024_003C_003E8__locals42._003C_003E4__this.GBBPOMKLLHP();
									uint pAPJDGEPNMB = ((CS_0024_003C_003E8__locals42._003C_003E4__this.LOOMHNNCLAL != null) ? CS_0024_003C_003E8__locals42._003C_003E4__this.LOOMHNNCLAL.FILEGIMMGKF : 0u);
									CS_0024_003C_003E8__locals42._003C_003E4__this.LBMKLJBAIOE = GOKBKCFFLBP(lBMKLJBAIOE, CS_0024_003C_003E8__locals42._003C_003E4__this.GHBFNGJIIHJ(pAPJDGEPNMB));
									CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC = (CS_0024_003C_003E8__locals42._003C_003E4__this.LBMKLJBAIOE.Contains(cKFJIEDLGHC) ? cKFJIEDLGHC : 0u);
									CS_0024_003C_003E8__locals42._003C_003E4__this.DGCPPIEOFKP.NDHGHLJMJKB = CS_0024_003C_003E8__locals42._003C_003E4__this.LBMKLJBAIOE.Count;
									CS_0024_003C_003E8__locals42._003C_003E4__this.DGCPPIEOFKP.OOBMAFNFHCM();
									if (CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC != 0)
									{
										int num5 = CS_0024_003C_003E8__locals42._003C_003E4__this.LBMKLJBAIOE.IndexOf(CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC);
										if (num5 >= 0 && !CS_0024_003C_003E8__locals42._003C_003E4__this.DGCPPIEOFKP.NFPCBJLKFBL(num5))
										{
											CS_0024_003C_003E8__locals42._003C_003E4__this.DGCPPIEOFKP.CHMBEHKCGJE(num5, IBNEEGGFFAD: false);
										}
										CS_0024_003C_003E8__locals42._003C_003E4__this.ONACPJFHKGB(CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC);
									}
									else
									{
										CS_0024_003C_003E8__locals42._003C_003E4__this.KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
										CS_0024_003C_003E8__locals42._003C_003E4__this.IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
									}
									Singleton<MessageSystemEx>.Instance.SendMessage(43008u, null);
								}
							});
						}, null, GAMGJNIMBJF: true);
					}
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(PINIFOOOEAA()).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals42._003C_003E4__this.KEDFCMEOGBH)
			{
				CS_0024_003C_003E8__locals42._003C_003E4__this.LDOMBAGFDJC();
			}
			else
			{
				EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CS_0024_003C_003E8__locals42._003C_003E4__this.CKFJIEDLGHC);
				if (dataById != null && dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count != 0)
				{
					if (dataById.HGDBDGCDPJF == 1)
					{
						uint num = dataById.IDJKLDNOAAA.OMLJOLDNBOE[0];
						OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
						if (dataById2 != null)
						{
							if (CS_0024_003C_003E8__locals42._003C_003E4__this.DHHOFHECHDO)
							{
								PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010016, dataById2.MOLMKCBPIAH.EFBNCCHMFCE));
							}
							else if (CS_0024_003C_003E8__locals42._003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBlackmarket)
							{
								PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002046));
							}
							else
							{
								PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010035));
							}
						}
					}
					else if (dataById.HGDBDGCDPJF == 2)
					{
						if (CS_0024_003C_003E8__locals42._003C_003E4__this.DHHOFHECHDO)
						{
							PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010034));
						}
						else if (CS_0024_003C_003E8__locals42._003C_003E4__this.AFIJLFEJIAP.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBlackmarket)
						{
							PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002046));
						}
						else
						{
							PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010035));
						}
					}
				}
			}
		};
	}

	private void OIHBOALFIDN()
	{
		NOONOFHNLGN.Clear();
		BMLOKDCNFPJ(GAHIGFNBIKF);
		BMLOKDCNFPJ(JLEGFMMMJAD);
		BMLOKDCNFPJ(IOJGKFDLPHD);
	}

	[CompilerGenerated]
	private void LDAKJAPJFAH(int FBALCCPOKGO)
	{
		OEOKNAMNIOP = false;
		if (FBALCCPOKGO != -1000001)
		{
			OHIEDPFMGDJ = 0L;
			return;
		}
		EGHAADOGAPH();
		NCLAMCCFCJD();
		ONACPJFHKGB(CKFJIEDLGHC);
	}

	private void OICBBCENBPF(uint FILEGIMMGKF)
	{
		if (!OKNFAMEKGGH.ContainsKey(FILEGIMMGKF))
		{
			return;
		}
		GILJBOABHEI gILJBOABHEI = OKNFAMEKGGH.get_Item(FILEGIMMGKF);
		if (gILJBOABHEI == null)
		{
			return;
		}
		if (LOOMHNNCLAL != null && LOOMHNNCLAL.FILEGIMMGKF != 0 && LBMKLJBAIOE != null)
		{
			foreach (uint item in LBMKLJBAIOE)
			{
				if (!EEENFGCCOBA.Contains(item))
				{
					AFIJLFEJIAP.MHGHCBFCGMA(item, 1);
				}
			}
		}
		KFAAIBKIACA();
		LOOMHNNCLAL?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		gILJBOABHEI.OCJHPGDFPFE(AEGBDPPNNHC: true);
		LOOMHNNCLAL = gILJBOABHEI;
		HFGHOEOFEME(FILEGIMMGKF);
		GBBPOMKLLHP();
		LBMKLJBAIOE = GHBFNGJIIHJ(FILEGIMMGKF);
		CKFJIEDLGHC = 0u;
		DGCPPIEOFKP.NDHGHLJMJKB = LBMKLJBAIOE.Count;
		DGCPPIEOFKP.OOBMAFNFHCM();
		KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
		IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void FJIKJLHJPHK()
	{
		bool flag = PJIOJKIHFNO();
		DIAAICBBCJB.KJKHOEOBEPE(flag);
		KGNMKEDOBIM.KJKHOEOBEPE(flag);
		BIADDINIJDP.KJKHOEOBEPE(!flag);
		IOCLOPGHKIP.KJKHOEOBEPE(flag);
		GNFHEGJOLAO.KJKHOEOBEPE(flag);
		HKHEJODOBPB.KJKHOEOBEPE(flag);
	}

	public void MHEEICBDOEE()
	{
		MLMNAAPKNAK();
		EBBIPMOILFB?.MHEEICBDOEE();
		EBBIPMOILFB = null;
		KAAGAHCGANB?.MHEEICBDOEE();
	}

	private int PFADNBHLOPK(int IEJJMGCHINH)
	{
		int num = (int)CBEBODBJBOA - IEJJMGCHINH;
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public void KILBMMBEPDL(int CCFNJIAIHMB)
	{
		JMOECOKADLL = CCFNJIAIHMB;
		if (!IIOABMACGMK.gameObject.activeSelf)
		{
			return;
		}
		if (CCFNJIAIHMB == 0)
		{
			LoggerHelper.Error("buy count can not be zero");
			return;
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CKFJIEDLGHC);
		if (dataById == null)
		{
			return;
		}
		if (EEENFGCCOBA.Contains(CKFJIEDLGHC))
		{
			IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		IBJOCGEIPMH.EJIOKCJNFOL(JMIBAFKJDJF: true);
		FAKGFOONFOE();
		bool flag = (int)AFIJLFEJIAP.HBOOPOFGGDN(CKFJIEDLGHC) >= CCFNJIAIHMB;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int i = 0; i < dataById.MBDABOECGJH.OMLJOLDNBOE.Count; i++)
		{
			uint key = dataById.MBDABOECGJH.OMLJOLDNBOE[i];
			uint num = dataById.MBDABOECGJH.DNKINNAGKKE[i] * (uint)CCFNJIAIHMB;
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, num);
			}
			else
			{
				dictionary.get_Item(key) += num;
			}
		}
		KEDFCMEOGBH = false;
		IMIOKGLNDGP = false;
		CBEBODBJBOA = 0u;
		if (AFIJLFEJIAP.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket && DNGPEKOHODC.PNLCNPLFCBN(CKFJIEDLGHC, out var KELHCAPDOEJ))
		{
			CBEBODBJBOA = KELHCAPDOEJ.JOANNCCKMFO * (uint)CCFNJIAIHMB;
			int cBEBODBJBOA = (int)CBEBODBJBOA;
			IMIOKGLNDGP = Singleton<MHJIIPMGNOD>.Instance.HFMGFOPCGAN() < cBEBODBJBOA;
			bool flag2 = Singleton<MHJIIPMGNOD>.Instance.JCOMLMOEGEJ() < cBEBODBJBOA;
			KEDFCMEOGBH = IMIOKGLNDGP | flag2;
			DHHOFHECHDO = !KEDFCMEOGBH;
			if (KEDFCMEOGBH)
			{
				flag = false;
			}
		}
		else if (!AFIJLFEJIAP.HFMECIPLIPH(dictionary))
		{
			flag = false;
			DHHOFHECHDO = false;
		}
		else
		{
			DHHOFHECHDO = true;
		}
		if (flag)
		{
			MMAEONHGIEE().transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
		else
		{
			PINIFOOOEAA().transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
		HIBECECNPBA(CCFNJIAIHMB);
		JLLMAJENLAN(CCFNJIAIHMB);
	}

	private void JGJGBDCLCLK()
	{
		MLMNAAPKNAK();
		MHCKECCEIAH.DCCGIKDBLPO(FMGDAABHLHA).onClick = (GameObject BPHHALPPCME) =>
		{
			if (AFIJLFEJIAP is DCGFOECLONF)
			{
				EEDOPBBPJBL.KIGMJCFDANM cGMDBEEJCFK = CGMDBEEJCFK;
				if (cGMDBEEJCFK != null && cGMDBEEJCFK.CMMIDOMAAOA)
				{
					if (PJMFLLBOAAN.gameObject.activeSelf)
					{
						MLMNAAPKNAK();
					}
					else
					{
						LNBAMEDBDHJ.text = CGMDBEEJCFK.PBBEGHOAFHI.MKNDMNLBAIC();
						PJMFLLBOAAN.KJKHOEOBEPE(JLDANEKNAAH: true);
						LayoutRebuilder.ForceRebuildLayoutImmediate(PJMFLLBOAAN);
						FBFPIFDDHLH = true;
					}
				}
			}
		};
	}

	public void NCLAMCCFCJD()
	{
		BBNBDAFLEJE = 0L;
		List<uint> list = GHBFNGJIIHJ(0u);
		for (int i = 0; i < list.Count; i++)
		{
			uint eONGALBBLOO = list.get_Item(i);
			long num = AFIJLFEJIAP.JCJGBCIJCKJ(eONGALBBLOO);
			if (num != 0L)
			{
				if (BBNBDAFLEJE == 0L)
				{
					BBNBDAFLEJE = num;
				}
				else
				{
					BBNBDAFLEJE = ((BBNBDAFLEJE > num) ? num : BBNBDAFLEJE);
				}
			}
		}
		LoggerHelper.Info($"next update time: {BBNBDAFLEJE}");
	}

	private void BIDIMGLMAMB()
	{
		List<LoopGridViewItem> list = DGCPPIEOFKP?.MPMPDFCPKKC();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				(list.get_Item(i)?.DMLAAAJAFLL as NDFEHHOFCFB)?.LKOLLIOIEBI();
			}
		}
	}

	private List<uint> GHBFNGJIIHJ(uint PAPJDGEPNMB)
	{
		List<uint> list = new List<uint>();
		if (PAPJDGEPNMB == 0)
		{
			List<uint> list2 = new List<uint>(MBJMFGFDLAE).Concat(GAHIGFNBIKF).Concat(JLEGFMMMJAD).Concat(IOJGKFDLPHD)
				.Concat(EEENFGCCOBA)
				.Concat(NOONOFHNLGN)
				.ToList();
			MPNKJNFCICE(list2);
			return list2;
		}
		foreach (uint item in MBJMFGFDLAE)
		{
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item);
			if (dataById != null && dataById.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item);
			}
		}
		foreach (uint item2 in GAHIGFNBIKF)
		{
			EFIPACGJHDK dataById2 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item2);
			if (dataById2 != null && dataById2.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item2);
			}
		}
		foreach (uint item3 in JLEGFMMMJAD)
		{
			EFIPACGJHDK dataById3 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item3);
			if (dataById3 != null && dataById3.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item3);
			}
		}
		foreach (uint item4 in IOJGKFDLPHD)
		{
			EFIPACGJHDK dataById4 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item4);
			if (dataById4 != null && dataById4.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item4);
			}
		}
		foreach (uint item5 in EEENFGCCOBA)
		{
			EFIPACGJHDK dataById5 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item5);
			if (dataById5 != null && dataById5.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item5);
			}
		}
		foreach (uint item6 in NOONOFHNLGN)
		{
			EFIPACGJHDK dataById6 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(item6);
			if (dataById6 != null && dataById6.OJDAEIBCNAJ == PAPJDGEPNMB)
			{
				list.Add(item6);
			}
		}
		MPNKJNFCICE(list);
		return list;
	}

	public void LNOFDMHOPCB()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010041));
		OOBMAFNFHCM(CGMDBEEJCFK, BALEFBAKCKI, IHACEAKINNP);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		MLMNAAPKNAK();
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD)
		{
			DIAAICBBCJB.KJKHOEOBEPE(JLDANEKNAAH: true);
			KGNMKEDOBIM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public MLHIDLMNHFE(Transform IIHMKDNGOAA, ScrollListChild IOKOFOKLOAG, JJOMLLLFHJG BALEFBAKCKI, RectTransform DIAAICBBCJB, RectTransform KGNMKEDOBIM, ALBNDPJILAF AFIJLFEJIAP, Action<Transform, uint> IPCDPBOCCBJ = null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.AFIJLFEJIAP = AFIJLFEJIAP;
		this.IPCDPBOCCBJ = IPCDPBOCCBJ;
		DFODLJMGCHH = IOKOFOKLOAG;
		this.BALEFBAKCKI = BALEFBAKCKI;
		this.DIAAICBBCJB = DIAAICBBCJB;
		this.KGNMKEDOBIM = KGNMKEDOBIM;
		IOCLOPGHKIP = IBJOCGEIPMH;
		GNFHEGJOLAO = IIHMKDNGOAA.Find("GrpLeft") as RectTransform;
		HKHEJODOBPB = IIHMKDNGOAA.Find("GrpRight") as RectTransform;
		AELOGJELKDB();
		JGJGBDCLCLK();
		FJIKJLHJPHK();
		NKAKMPLECBP();
		if (PJIOJKIHFNO())
		{
			SuperGridScrollerController dGCPPIEOFKP = DGCPPIEOFKP;
			dGCPPIEOFKP.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
			SuperGridScrollerController dGCPPIEOFKP2 = DGCPPIEOFKP;
			dGCPPIEOFKP2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		KOCBNKNKOKE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDetails");
		DIPLBHKBAPA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuyDisabled");
		EABOBFCEOPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuyNormal");
		BIFBDIONEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemCost");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		DEFCFBIDAHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCurrencyCost");
		PMCMJHGAMNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyBeforeCost");
		NEDICNIANNC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNewCost");
		CNODDLCPOEL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemsCost");
		IBJOCGEIPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bottom");
		OCGDGOAECLG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESOutsideStoreBuyContentItem");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		EMFBHFFAOBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Refresh");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refresh");
		LGNJNCJGGEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTimes");
		LCMCGJHCCIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshCost");
		KCBMAMGEONB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RefreshItem");
		NMKAEOOJCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Countdown");
		MACDDBDGMIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnDetails");
		FMGDAABHLHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TimeDetails");
		PJMFLLBOAAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeTips");
		LNBAMEDBDHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeTips");
		KHFNHKIBFEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon");
		CKPHHHHKFII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExchangeDisabled");
		CGLDHKGDKLH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExchangeNormal");
		HLFPKEDGPNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MoneyIcon");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		KMFAKKBEEPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSort");
		KKNFAEHGLGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
	}

	private void OOKBKFOJHJF()
	{
		EEENFGCCOBA.Clear();
		HashSet<uint> hashSet = new HashSet<uint>();
		FLFONCGKEAI(hashSet, MBJMFGFDLAE);
		FLFONCGKEAI(hashSet, GAHIGFNBIKF);
		FLFONCGKEAI(hashSet, JLEGFMMMJAD);
		FLFONCGKEAI(hashSet, IOJGKFDLPHD);
		LJOKDJJNAAG dataById = LKPKEOCIFAI.JANIOHJLLAP.GetDataById((uint)AFIJLFEJIAP.HECOJIFEGPF, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (hashSet.Contains(num))
			{
				continue;
			}
			EFIPACGJHDK dataById2 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num, ignoreEmpty: true);
			if (dataById2 != null && dataById2.IEIAINGGHNF)
			{
				EIOJAJFJBPG eIOJAJFJBPG = Singleton<MHJIIPMGNOD>.Instance.DHPNGEOECGD(num);
				if (eIOJAJFJBPG == null || eIOJAJFJBPG.BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsRemoved)
				{
					EEENFGCCOBA.Add(num);
					hashSet.Add(num);
				}
			}
		}
		LEPPDNCLONN(EEENFGCCOBA);
	}

	public void OOBMAFNFHCM(EEDOPBBPJBL.KIGMJCFDANM CGMDBEEJCFK, JJOMLLLFHJG BALEFBAKCKI = null, uint IHACEAKINNP = 0u)
	{
		MLMNAAPKNAK();
		this.CGMDBEEJCFK = CGMDBEEJCFK;
		if (IHACEAKINNP != 0)
		{
			this.IHACEAKINNP = IHACEAKINNP;
		}
		if (BALEFBAKCKI != null)
		{
			this.BALEFBAKCKI = BALEFBAKCKI;
		}
		FJIKJLHJPHK();
		NKAKMPLECBP();
		if (PJIOJKIHFNO())
		{
			if (KAAGAHCGANB == null)
			{
				KAAGAHCGANB = new IIHJOOOFPJD(KOCBNKNKOKE.GHHMGPGKEBD(), new MMPKIAHMKAK(AFIJLFEJIAP));
			}
			OHIEDPFMGDJ = 0L;
			HAFKPIKMHGI();
			NCLAMCCFCJD();
			ODCOCPJBAOL();
		}
	}

	private static List<uint> GOKBKCFFLBP(List<uint> KIBFHNMMGFJ, List<uint> ADIMEPLKPKB)
	{
		if (ADIMEPLKPKB == null)
		{
			return new List<uint>();
		}
		if (KIBFHNMMGFJ == null || KIBFHNMMGFJ.Count == 0)
		{
			return ADIMEPLKPKB;
		}
		HashSet<uint> hashSet = new HashSet<uint>(ADIMEPLKPKB);
		List<uint> list = new List<uint>(ADIMEPLKPKB.Count);
		for (int i = 0; i < KIBFHNMMGFJ.Count; i++)
		{
			uint item = KIBFHNMMGFJ.get_Item(i);
			if (hashSet.Contains(item))
			{
				list.Add(item);
			}
		}
		if (list.Count == ADIMEPLKPKB.Count)
		{
			return list;
		}
		HashSet<uint> hashSet2 = new HashSet<uint>(list);
		for (int j = 0; j < ADIMEPLKPKB.Count; j++)
		{
			if (!hashSet2.Contains(ADIMEPLKPKB.get_Item(j)))
			{
				list.Add(ADIMEPLKPKB.get_Item(j));
			}
		}
		return list;
	}

	public void ODCOCPJBAOL()
	{
		if (CGMDBEEJCFK == null)
		{
			return;
		}
		bool flag = CGMDBEEJCFK.ANNECPHMPBB;
		EMFBHFFAOBC.KJKHOEOBEPE(flag);
		bool flag2 = AFIJLFEJIAP is DCGFOECLONF && CGMDBEEJCFK.CMMIDOMAAOA;
		MACDDBDGMIM.KJKHOEOBEPE(flag2);
		if (!flag2)
		{
			MLMNAAPKNAK();
		}
		if (flag)
		{
			int num = AFIJLFEJIAP.KPGJPGAHDMG();
			int num2 = CGMDBEEJCFK.PBBEGHOAFHI.FLJIBJPOFDB;
			int num3 = Mathf.Max(0, num2 - num);
			LGNJNCJGGEG.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(2010039)} ({num3})";
			int mBPAGFMMEDB = ((num3 > 0) ? num : ((num2 > 0) ? (num2 - 1) : 0));
			int num4 = CGMDBEEJCFK.PBBEGHOAFHI.GGFPDCFEFPB(mBPAGFMMEDB);
			bool flag3 = num <= num2;
			LCMCGJHCCIL.text = ((num4 == 0) ? HOMJKCMHFCE.OEFJKLGKDEC(2010040) : num4.ToString());
			if (flag3)
			{
				KCBMAMGEONB.NOKAKOLECDM(APCFNMEIDEM.JDOODAFMHIC(CGMDBEEJCFK.PBBEGHOAFHI.BFJLACHNEHM));
			}
			KCBMAMGEONB.transform.parent.KJKHOEOBEPE(flag3);
			bool flag4 = CGMDBEEJCFK.CMMIDOMAAOA;
			if (flag4)
			{
				NMKAEOOJCOO.text = CGMDBEEJCFK.PBBEGHOAFHI.LFONCMEPMGN();
			}
			NMKAEOOJCOO.KJKHOEOBEPE(flag4);
		}
	}

	private void EAGKBDHPNLO()
	{
		if (FBFPIFDDHLH)
		{
			FBFPIFDDHLH = false;
		}
		else if (PJMFLLBOAAN.gameObject.activeSelf && Input.GetMouseButtonUp(0) && !RectTransformUtility.RectangleContainsScreenPoint(PJMFLLBOAAN, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera) && !RectTransformUtility.RectangleContainsScreenPoint(MACDDBDGMIM, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera))
		{
			MLMNAAPKNAK();
		}
	}

	private static void FLFONCGKEAI(HashSet<uint> AJMCLIAFNIB, List<uint> APOCEFEPLFD)
	{
		if (APOCEFEPLFD != null)
		{
			for (int i = 0; i < APOCEFEPLFD.Count; i++)
			{
				AJMCLIAFNIB.Add(APOCEFEPLFD.get_Item(i));
			}
		}
	}
}
