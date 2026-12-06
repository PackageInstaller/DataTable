using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using Google.Protobuf.Collections;
using LogEngine;

public class DMPMDBDENML
{
	private sealed class KIIOHPIADFB
	{
		public uint DFNOLPEKFBA;

		public uint FAFFJAMCEKH;

		public OverseaManager.StoreInfoOversea OFEPDLMACCH;

		public OverseaManager.StoreInfoOversea MFCACDDDCIJ;

		public string MFALNFBJNPF;

		public string IADAGOBIFGL;

		public string BIKNJDMJACG;

		public string CBJPFMAPEDA;

		public string JBNGACAFJNH;

		public bool DLENBMKFNGH(uint OPHHKDADOPH, uint GCICMIIFCHK, OverseaManager.StoreInfoOversea ACNMBCHCFHF, OverseaManager.StoreInfoOversea ODBJCDFJAMI)
		{
			if (MFALNFBJNPF != null && DFNOLPEKFBA == OPHHKDADOPH && FAFFJAMCEKH == GCICMIIFCHK && OFEPDLMACCH == ACNMBCHCFHF)
			{
				return MFCACDDDCIJ != ODBJCDFJAMI;
			}
			return true;
		}

		public KIIOHPIADFB()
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

	private struct OPHKKDKLNPP
	{
		public bool IBGIPCPLKML;

		public bool BLFBEGIJPON;

		public uint LJIKGLFJAPD;

		public bool JBGOCDLDCCL;

		public bool NMJEBNAMFEH;

		public long PCBMICMLBCG;

		public bool KCPLMEJMDEE;

		public bool PLJGKFLAALG;

		public long HMICEOFMBLL;
	}

	[CompilerGenerated]
	private sealed class DHECDCJHMLI
	{
		public MFBEAGHDPJH history;

		internal bool ICHJGGIHDBF(DJAEJHDJLKL p)
		{
			return history.PLOJGEPEHHL < p.LIHGKBDLEJN;
		}

		public DHECDCJHMLI()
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

	private readonly LDLDDKKCPLH AGFOOEIJDHF;

	private readonly KHLHEMECDPM ECOFMJGEDOD;

	private OPHKKDKLNPP? NFILEGKCLEB;

	private OPHKKDKLNPP? LPOFKGIIOMN;

	private List<DJAEJHDJLKL> GDCHKJGBIMN;

	private readonly KIIOHPIADFB DOLANPPIFCO = new KIIOHPIADFB();

	private readonly KIIOHPIADFB HOGIGHDHMDN = new KIIOHPIADFB();

	private OverseaManager.StoreInfoOversea NIEKHMGEFIA;

	private OverseaManager.StoreInfoOversea IIKHLDBCBHP;

	private OverseaManager.StoreInfoOversea GBIHLOLDFEI;

	public uint LCHJEDDDPLP => ECOFMJGEDOD.LCHJEDDDPLP;

	public uint OLMPICICJNA => ECOFMJGEDOD.OLMPICICJNA;

	public uint KLKBGNEDFOE
	{
		get
		{
			if (LCHJEDDDPLP == 0)
			{
				OverseaManager.StoreInfoOversea storeInfoOversea = NLCJGFJAGFE();
				if (storeInfoOversea != null)
				{
					return storeInfoOversea.gf_price;
				}
			}
			return CNIPMGOFIBI();
		}
	}

	public uint LJIKGLFJAPD
	{
		get
		{
			try
			{
				uint num = 0u;
				if (ECOFMJGEDOD.ECCLNGMKJJM != 2)
				{
					num = ((ECOFMJGEDOD.ECCLNGMKJJM != 3) ? CNIPMGOFIBI() : MKJFDNLNNMI(HDONKAAPFGN: false));
				}
				else
				{
					foreach (string item in ECOFMJGEDOD.AJNEJEFJBCG)
					{
						uint[] array = CICBDNJLIBA.NFIPLDJNMIJ(item, ':');
						uint num2 = array[1];
						num = array[0];
						if (LCHJEDDDPLP == 0)
						{
							num = IPEPCLAANLL(num);
						}
						if (num2 >= AGFOOEIJDHF.JFJCAGEAKFK + 1)
						{
							break;
						}
					}
				}
				return num;
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
				return 0u;
			}
		}
	}

	public uint PEADMHHFIIH
	{
		get
		{
			try
			{
				uint num = 0u;
				if (ECOFMJGEDOD.NHNJCNKMKBO != 2)
				{
					num = ((ECOFMJGEDOD.NHNJCNKMKBO != 3) ? MLOBLCNLMEO() : MKJFDNLNNMI(HDONKAAPFGN: true));
				}
				else
				{
					foreach (string item in ECOFMJGEDOD.AAFDFKIKKDG)
					{
						uint[] array = CICBDNJLIBA.NFIPLDJNMIJ(item, ':');
						uint num2 = array[1];
						num = array[0];
						if (OLMPICICJNA == 0)
						{
							num = IPEPCLAANLL(num);
						}
						if (num2 >= AGFOOEIJDHF.JFJCAGEAKFK + 1)
						{
							break;
						}
					}
				}
				return num;
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
				return 0u;
			}
		}
	}

	public int MAPFEHMDONG
	{
		get
		{
			if (LCHJEDDDPLP != 0)
			{
				return 1;
			}
			if (OLMPICICJNA != 0)
			{
				return 2;
			}
			return 0;
		}
	}

	public uint IFANALMEKFA
	{
		get
		{
			if (LCHJEDDDPLP != 0)
			{
				return LJIKGLFJAPD;
			}
			if (OLMPICICJNA != 0)
			{
				return PEADMHHFIIH;
			}
			return 0u;
		}
	}

	public int ELIGLPGFDFI
	{
		get
		{
			if (LCHJEDDDPLP != 0 && OLMPICICJNA != 0)
			{
				return 2;
			}
			return 0;
		}
	}

	public uint MFMOOPBPMFL
	{
		get
		{
			if (LCHJEDDDPLP != 0 && OLMPICICJNA != 0)
			{
				return PEADMHHFIIH;
			}
			return 0u;
		}
	}

	public int LDMHOOMDIIM
	{
		get
		{
			if (LCHJEDDDPLP == 0 && ECOFMJGEDOD.MHHGJHNNILF != 0)
			{
				return 1;
			}
			if (OLMPICICJNA == 0 && ECOFMJGEDOD.NOJDGBNOPFB != 0)
			{
				return 2;
			}
			return 0;
		}
	}

	public uint GAFHLCJEKJE
	{
		get
		{
			if (LCHJEDDDPLP == 0 && ECOFMJGEDOD.MHHGJHNNILF != 0)
			{
				return LJIKGLFJAPD;
			}
			if (OLMPICICJNA == 0 && ECOFMJGEDOD.NOJDGBNOPFB != 0)
			{
				return PEADMHHFIIH;
			}
			return 0u;
		}
	}

	private bool HPIFGGBGAKC
	{
		get
		{
			if (LCHJEDDDPLP != 0)
			{
				if (OLMPICICJNA == 0)
				{
					return OBEKMJGNOBK;
				}
				return false;
			}
			return JOPFAHLGKHJ;
		}
	}

	public bool JOPFAHLGKHJ
	{
		get
		{
			if (ECCLNGMKJJM == 3)
			{
				return PMLMKDMFCGI(HDONKAAPFGN: false) != 0;
			}
			return false;
		}
	}

	public bool OBEKMJGNOBK
	{
		get
		{
			if (NHNJCNKMKBO == 3)
			{
				return PMLMKDMFCGI(HDONKAAPFGN: true) != 0;
			}
			return false;
		}
	}

	public string KDGKKGHHEIN
	{
		get
		{
			int num = PMLMKDMFCGI(HDONKAAPFGN: false);
			if (num > 0)
			{
				TimeSpan lFKBGHAIOAA = TimeSpan.FromSeconds(num);
				return Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA);
			}
			return string.Empty;
		}
	}

	public string BNHKCGFHEPN
	{
		get
		{
			int num = PMLMKDMFCGI(HDONKAAPFGN: true);
			if (num > 0)
			{
				TimeSpan lFKBGHAIOAA = TimeSpan.FromSeconds(num);
				return Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA);
			}
			return string.Empty;
		}
	}

	public uint ECCLNGMKJJM => ECOFMJGEDOD.ECCLNGMKJJM;

	public uint NHNJCNKMKBO => ECOFMJGEDOD.NHNJCNKMKBO;

	public bool EHINOHHGOFB
	{
		get
		{
			if (ECOFMJGEDOD != null && ECOFMJGEDOD.ECCLNGMKJJM == 2)
			{
				return true;
			}
			return false;
		}
	}

	public List<DJAEJHDJLKL> ANOFPGHHNDE
	{
		get
		{
			if (GDCHKJGBIMN == null)
			{
				GDCHKJGBIMN = CKNEGKJPHNK();
			}
			return GDCHKJGBIMN;
		}
	}

	public uint BNCPBHHOGKP
	{
		get
		{
			DHECDCJHMLI CS_0024_003C_003E8__locals5 = new DHECDCJHMLI();
			CS_0024_003C_003E8__locals5.history = Singleton<OILGONAIODM>.Instance.GKODIPMBEDL(AGFOOEIJDHF.LCHEENAAGGA + "#" + AGFOOEIJDHF.IHCHOJFOAAJ);
			if (CS_0024_003C_003E8__locals5.history == null)
			{
				CS_0024_003C_003E8__locals5.history = new MFBEAGHDPJH();
			}
			if (EHINOHHGOFB)
			{
				DJAEJHDJLKL dJAEJHDJLKL = ANOFPGHHNDE.FirstOrDefault((DJAEJHDJLKL p) => CS_0024_003C_003E8__locals5.history.PLOJGEPEHHL < p.LIHGKBDLEJN);
				if (dJAEJHDJLKL != null)
				{
					return dJAEJHDJLKL.LIHGKBDLEJN - CS_0024_003C_003E8__locals5.history.PLOJGEPEHHL;
				}
			}
			return 0u;
		}
	}

	private void EDDOBAEACEE(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN, uint DFNOLPEKFBA, uint FAFFJAMCEKH, OverseaManager.StoreInfoOversea OFEPDLMACCH, OverseaManager.StoreInfoOversea MFCACDDDCIJ)
	{
		LIIAEDJDEMG.DFNOLPEKFBA = DFNOLPEKFBA;
		LIIAEDJDEMG.FAFFJAMCEKH = FAFFJAMCEKH;
		LIIAEDJDEMG.OFEPDLMACCH = OFEPDLMACCH;
		LIIAEDJDEMG.MFCACDDDCIJ = MFCACDDDCIJ;
		LIIAEDJDEMG.MFALNFBJNPF = CLFOFIIKOFJ(HDONKAAPFGN);
		LIIAEDJDEMG.IADAGOBIFGL = JEFOFDEPLFG(LIIAEDJDEMG, HDONKAAPFGN);
		LIIAEDJDEMG.BIKNJDMJACG = BAFPAFENFPH(LIIAEDJDEMG, HDONKAAPFGN);
		LIIAEDJDEMG.CBJPFMAPEDA = CHKEMNNIPJA(LIIAEDJDEMG, HDONKAAPFGN);
		LIIAEDJDEMG.JBNGACAFJNH = GIBJDKMACCH(LIIAEDJDEMG, HDONKAAPFGN);
	}

	public string KNGMDNBHOLK()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		return DOLANPPIFCO.JBNGACAFJNH;
	}

	public string NPAELKKBLIA()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		if (!JOPFAHLGKHJ)
		{
			return DOLANPPIFCO.BIKNJDMJACG;
		}
		return DOLANPPIFCO.JBNGACAFJNH;
	}

	public string ODIHEEMDEGB()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		return DOLANPPIFCO.MFALNFBJNPF;
	}

	public string NMCICDOJFAP()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		return HOGIGHDHMDN.JBNGACAFJNH;
	}

	public uint IMAMHKMCNIG(uint ODKBAMLOAGJ)
	{
		if (ODKBAMLOAGJ == LCHJEDDDPLP)
		{
			return LJIKGLFJAPD;
		}
		if (ODKBAMLOAGJ == OLMPICICJNA)
		{
			return PEADMHHFIIH;
		}
		return uint.MaxValue;
	}

	private string CLFOFIIKOFJ(bool HDONKAAPFGN)
	{
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = GKENPJEOBPA();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.gf_symbol;
			}
			PEOLMPPNEDF dataById = LKPKEOCIFAI.EHIKNANJDPB.GetDataById(HDONKAAPFGN ? ECOFMJGEDOD.NOJDGBNOPFB : ECOFMJGEDOD.MHHGJHNNILF);
			if (dataById == null)
			{
				return string.Empty;
			}
			return dataById.HKPAHFPAMPI;
		}
		return "";
	}

	public string MELLLFFCNLI()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		return HOGIGHDHMDN.MFALNFBJNPF;
	}

	public string EBPAKPNIJJE()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		return DOLANPPIFCO.BIKNJDMJACG;
	}

	public bool PMAJEKFNKMI(uint ODKBAMLOAGJ)
	{
		if (ODKBAMLOAGJ != LCHJEDDDPLP)
		{
			return ODKBAMLOAGJ == OLMPICICJNA;
		}
		return true;
	}

	private string JEFOFDEPLFG(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN)
	{
		double num = LIIAEDJDEMG.DFNOLPEKFBA;
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = NLCJGFJAGFE();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.displayPriceWoSymbol;
			}
			num *= 0.01;
		}
		return LDLDDKKCPLH.IGMCFFLDIOC(num);
	}

	private string GIBJDKMACCH(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN)
	{
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = DPOECFECOAN();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.displayPrice;
			}
		}
		double num = LIIAEDJDEMG.FAFFJAMCEKH;
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			num *= 0.01;
		}
		return LIIAEDJDEMG.MFALNFBJNPF + " " + LDLDDKKCPLH.IGMCFFLDIOC(num);
	}

	private bool MALLEPFCPHP(bool HDONKAAPFGN)
	{
		if (!HDONKAAPFGN)
		{
			return LCHJEDDDPLP == 0;
		}
		return OLMPICICJNA == 0;
	}

	public uint MLOBLCNLMEO()
	{
		if (ECOFMJGEDOD.OLMPICICJNA == 0)
		{
			return IPEPCLAANLL(ECOFMJGEDOD.NOJDGBNOPFB);
		}
		return ECOFMJGEDOD.BGLPIOOPCEL;
	}

	private string CHKEMNNIPJA(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN)
	{
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = DPOECFECOAN();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.displayPriceWoSymbol;
			}
		}
		double num = LIIAEDJDEMG.FAFFJAMCEKH;
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			num *= 0.01;
		}
		return LDLDDKKCPLH.IGMCFFLDIOC(num);
	}

	private static uint IPEPCLAANLL(uint IKBAODLGNIG)
	{
		PEOLMPPNEDF dataById = LKPKEOCIFAI.EHIKNANJDPB.GetDataById(IKBAODLGNIG, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.Error($"GetPriceRangeImpl failed, priceRange: {IKBAODLGNIG}");
			return 0u;
		}
		return dataById.IAFBGHFNOMM;
	}

	public JDJKFDGCPJN HMOKBLLDINC()
	{
		return LEHHJEMPGGJ(LDMHOOMDIIM);
	}

	public JDJKFDGCPJN BPPHBOBFPNJ(int JFDBEBMJNEE)
	{
		return LEHHJEMPGGJ(JFDBEBMJNEE);
	}

	public JDJKFDGCPJN HPMPLIADEDJ(uint KBNNPFBJMDN)
	{
		if (LCHJEDDDPLP == KBNNPFBJMDN)
		{
			return LEHHJEMPGGJ(1);
		}
		if (OLMPICICJNA == KBNNPFBJMDN)
		{
			return LEHHJEMPGGJ(2);
		}
		return null;
	}

	public OverseaManager.StoreInfoOversea DPOECFECOAN()
	{
		if (GBIHLOLDFEI == null)
		{
			GBIHLOLDFEI = Singleton<OverseaManager>.Instance.KPMMHGAODOD(AGFOOEIJDHF.IHCHOJFOAAJ, POGDFJJMMEA: true);
		}
		return GBIHLOLDFEI;
	}

	public string KPMPIFBHACK()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		return DOLANPPIFCO.IADAGOBIFGL;
	}

	public OverseaManager.StoreInfoOversea NLCJGFJAGFE()
	{
		if (IIKHLDBCBHP == null)
		{
			IIKHLDBCBHP = Singleton<OverseaManager>.Instance.KPMMHGAODOD(AGFOOEIJDHF.IHCHOJFOAAJ, POGDFJJMMEA: false);
		}
		return IIKHLDBCBHP;
	}

	private void PGHFODPPAIA(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN)
	{
		uint num;
		uint num2;
		if (HDONKAAPFGN ? (ECOFMJGEDOD.NHNJCNKMKBO == 2) : (ECOFMJGEDOD.ECCLNGMKJJM == 2))
		{
			num = (num2 = (HDONKAAPFGN ? PEADMHHFIIH : LJIKGLFJAPD));
		}
		else
		{
			num = (HDONKAAPFGN ? JJMGJFMBPPG() : KLKBGNEDFOE);
			num2 = (HDONKAAPFGN ? BOCFKOCJPNI() : DDJABGDAOKF());
		}
		bool flag = MALLEPFCPHP(HDONKAAPFGN);
		OverseaManager.StoreInfoOversea storeInfoOversea = (flag ? NLCJGFJAGFE() : null);
		OverseaManager.StoreInfoOversea storeInfoOversea2 = (flag ? DPOECFECOAN() : null);
		if (LIIAEDJDEMG.DLENBMKFNGH(num, num2, storeInfoOversea, storeInfoOversea2))
		{
			EDDOBAEACEE(LIIAEDJDEMG, HDONKAAPFGN, num, num2, storeInfoOversea, storeInfoOversea2);
		}
	}

	public string MDMAIPBEIOH()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		if (!OBEKMJGNOBK)
		{
			return HOGIGHDHMDN.BIKNJDMJACG;
		}
		return HOGIGHDHMDN.JBNGACAFJNH;
	}

	private List<DJAEJHDJLKL> CKNEGKJPHNK()
	{
		uint iHCHOJFOAAJ = AGFOOEIJDHF.IHCHOJFOAAJ;
		List<DJAEJHDJLKL> list = new List<DJAEJHDJLKL>();
		uint oILCAEAKEGO = 1u;
		if (ECOFMJGEDOD.ECCLNGMKJJM == 2)
		{
			foreach (string item in ECOFMJGEDOD.AJNEJEFJBCG)
			{
				int[] array = CICBDNJLIBA.KPHHGDBFBEB(item, ':');
				int num = array[1];
				LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
				DJAEJHDJLKL dJAEJHDJLKL = new DJAEJHDJLKL();
				dJAEJHDJLKL.OILCAEAKEGO = oILCAEAKEGO;
				if (num > 0)
				{
					dJAEJHDJLKL.LIHGKBDLEJN = (uint)num;
				}
				else
				{
					dJAEJHDJLKL.LIHGKBDLEJN = 0u;
				}
				dJAEJHDJLKL.LJIKGLFJAPD = array[0];
				dJAEJHDJLKL.FNPLEGONLHE = lDLDDKKCPLH.LCHJEDDDPLP;
				list.Add(dJAEJHDJLKL);
				oILCAEAKEGO = (uint)(num + 1);
			}
		}
		return list;
	}

	public string DHOAIKPCDIK()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		if (!JOPFAHLGKHJ)
		{
			return DOLANPPIFCO.IADAGOBIFGL;
		}
		return DOLANPPIFCO.CBJPFMAPEDA;
	}

	public string DBIMJEGODAN()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		return HOGIGHDHMDN.CBJPFMAPEDA;
	}

	private uint BLOACJKHFJJ(OPHKKDKLNPP CMGLDOCGDEA, bool HDONKAAPFGN)
	{
		if (!CMGLDOCGDEA.BLFBEGIJPON)
		{
			throw new FormatException($"goods(id:{ECOFMJGEDOD.IHCHOJFOAAJ}) discount price args invalid");
		}
		uint num = CMGLDOCGDEA.LJIKGLFJAPD;
		if (HDONKAAPFGN ? (OLMPICICJNA == 0) : (LCHJEDDDPLP == 0))
		{
			num = IPEPCLAANLL(num);
		}
		return num;
	}

	public OverseaManager.StoreInfoOversea GKENPJEOBPA()
	{
		if (NIEKHMGEFIA == null)
		{
			NIEKHMGEFIA = Singleton<OverseaManager>.Instance.KPMMHGAODOD(AGFOOEIJDHF.IHCHOJFOAAJ, HPIFGGBGAKC);
		}
		return NIEKHMGEFIA;
	}

	public JDJKFDGCPJN EKBNLNNDDCP()
	{
		return LEHHJEMPGGJ(MAPFEHMDONG);
	}

	public uint BOCFKOCJPNI()
	{
		if (OLMPICICJNA == 0)
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = DPOECFECOAN();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.gf_price;
			}
		}
		if (ECOFMJGEDOD.NHNJCNKMKBO == 3)
		{
			RepeatedField<string> repeatedField = ((ECOFMJGEDOD.OLMPICICJNA == 0) ? ECOFMJGEDOD.LNIFAKCNHHG : ECOFMJGEDOD.AAFDFKIKKDG);
			if (repeatedField.Length > 0)
			{
				uint num = uint.Parse(repeatedField[0]);
				if (OLMPICICJNA == 0)
				{
					num = IPEPCLAANLL(num);
				}
				return num;
			}
		}
		return MLOBLCNLMEO();
	}

	private OPHKKDKLNPP PACGEAGJPDK(bool HDONKAAPFGN)
	{
		OPHKKDKLNPP result = default;
		RepeatedField<string> repeatedField;
		if (HDONKAAPFGN)
		{
			repeatedField = ((ECOFMJGEDOD.OLMPICICJNA == 0) ? ECOFMJGEDOD.LNIFAKCNHHG : ECOFMJGEDOD.AAFDFKIKKDG);
		}
		else
		{
			repeatedField = ((ECOFMJGEDOD.LCHJEDDDPLP == 0) ? ECOFMJGEDOD.LFCFKHMEFBE : ECOFMJGEDOD.AJNEJEFJBCG);
		}
		result.IBGIPCPLKML = repeatedField.Length > 0;
		if (result.IBGIPCPLKML)
		{
			result.BLFBEGIJPON = uint.TryParse(repeatedField[0], out result.LJIKGLFJAPD);
		}
		if (repeatedField.Length > 2)
		{
			result.JBGOCDLDCCL = true;
			try
			{
				result.PCBMICMLBCG = CGAFAKFNDJI(repeatedField[1], repeatedField[2]);
				result.NMJEBNAMFEH = true;
			}
			catch (Exception)
			{
			}
		}
		if (repeatedField.Length > 4)
		{
			result.KCPLMEJMDEE = true;
			try
			{
				result.HMICEOFMBLL = CGAFAKFNDJI(repeatedField[3], repeatedField[4]);
				result.PLJGKFLAALG = true;
			}
			catch (Exception)
			{
			}
		}
		return result;
	}

	public DMPMDBDENML(LDLDDKKCPLH AGFOOEIJDHF, KHLHEMECDPM ECOFMJGEDOD)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
		this.ECOFMJGEDOD = ECOFMJGEDOD;
	}

	private string BAFPAFENFPH(KIIOHPIADFB LIIAEDJDEMG, bool HDONKAAPFGN)
	{
		double num = LIIAEDJDEMG.DFNOLPEKFBA;
		if (MALLEPFCPHP(HDONKAAPFGN))
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = NLCJGFJAGFE();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.displayPrice;
			}
			num *= 0.01;
		}
		return LIIAEDJDEMG.MFALNFBJNPF + " " + LDLDDKKCPLH.IGMCFFLDIOC(num);
	}

	private int PMLMKDMFCGI(bool HDONKAAPFGN)
	{
		if ((HDONKAAPFGN ? ECOFMJGEDOD.NHNJCNKMKBO : ECOFMJGEDOD.ECCLNGMKJJM) != 3)
		{
			return 0;
		}
		OPHKKDKLNPP oPHKKDKLNPP = CPOBAFBLNAE(HDONKAAPFGN);
		if (!oPHKKDKLNPP.IBGIPCPLKML || !oPHKKDKLNPP.BLFBEGIJPON)
		{
			return 0;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (oPHKKDKLNPP.JBGOCDLDCCL)
		{
			if (!oPHKKDKLNPP.NMJEBNAMFEH)
			{
				return -1;
			}
			if ((uint)oPHKKDKLNPP.PCBMICMLBCG > num)
			{
				return 0;
			}
		}
		if (oPHKKDKLNPP.KCPLMEJMDEE)
		{
			if (!oPHKKDKLNPP.PLJGKFLAALG)
			{
				return -1;
			}
			if ((int)oPHKKDKLNPP.HMICEOFMBLL < num)
			{
				return 0;
			}
			return (int)oPHKKDKLNPP.HMICEOFMBLL - (int)num;
		}
		return -1;
	}

	public string OMBCFOGBHMF()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		return HOGIGHDHMDN.IADAGOBIFGL;
	}

	private uint MKJFDNLNNMI(bool HDONKAAPFGN)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OPHKKDKLNPP cMGLDOCGDEA = CPOBAFBLNAE(HDONKAAPFGN);
		if (cMGLDOCGDEA.JBGOCDLDCCL)
		{
			if (!cMGLDOCGDEA.NMJEBNAMFEH)
			{
				throw new FormatException($"goods(id:{ECOFMJGEDOD.IHCHOJFOAAJ}) discount start time invalid");
			}
			if (cMGLDOCGDEA.KCPLMEJMDEE)
			{
				if (!cMGLDOCGDEA.PLJGKFLAALG)
				{
					throw new FormatException($"goods(id:{ECOFMJGEDOD.IHCHOJFOAAJ}) discount close time invalid");
				}
				if (cMGLDOCGDEA.HMICEOFMBLL > num && num >= cMGLDOCGDEA.PCBMICMLBCG)
				{
					return BLOACJKHFJJ(cMGLDOCGDEA, HDONKAAPFGN);
				}
				if (HDONKAAPFGN ? (OLMPICICJNA == 0) : (LCHJEDDDPLP == 0))
				{
					if (!HDONKAAPFGN)
					{
						return CNIPMGOFIBI();
					}
					return MLOBLCNLMEO();
				}
				return KLKBGNEDFOE;
			}
			return 0u;
		}
		return BLOACJKHFJJ(cMGLDOCGDEA, HDONKAAPFGN);
	}

	public string ANHMKIFMJGM()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		return HOGIGHDHMDN.BIKNJDMJACG;
	}

	private OPHKKDKLNPP CPOBAFBLNAE(bool HDONKAAPFGN)
	{
		if (HDONKAAPFGN)
		{
			if (!LPOFKGIIOMN.HasValue)
			{
				LPOFKGIIOMN = PACGEAGJPDK(HDONKAAPFGN: true);
			}
			return LPOFKGIIOMN.Value;
		}
		if (!NFILEGKCLEB.HasValue)
		{
			NFILEGKCLEB = PACGEAGJPDK(HDONKAAPFGN: false);
		}
		return NFILEGKCLEB.Value;
	}

	private static long CGAFAKFNDJI(string IJJEMNECEBM, string FMFCNDCEEOD)
	{
		DateTime dateTime = DateTime.ParseExact($"{IJJEMNECEBM} {FMFCNDCEEOD}", "yyyyMMdd HH:mm:ss", null);
		DateTime dateTime2 = DKPKAKAEJLO.IMEHFOJFKKB.EOGHMCKBMEI();
		return (long)(dateTime - dateTime2).TotalSeconds;
	}

	private JDJKFDGCPJN LEHHJEMPGGJ(int IAEHKIADDMF)
	{
		JDJKFDGCPJN jDJKFDGCPJN = new JDJKFDGCPJN();
		switch (IAEHKIADDMF)
		{
		case 1:
			jDJKFDGCPJN.CFACBHFGIJJ = LCHJEDDDPLP != 0 || ECOFMJGEDOD.MHHGJHNNILF != 0;
			if (jDJKFDGCPJN.CFACBHFGIJJ)
			{
				PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
				jDJKFDGCPJN.ODKBAMLOAGJ = LCHJEDDDPLP;
				jDJKFDGCPJN.DFNOLPEKFBA = DOLANPPIFCO.DFNOLPEKFBA;
				jDJKFDGCPJN.FAFFJAMCEKH = DOLANPPIFCO.FAFFJAMCEKH;
				jDJKFDGCPJN.PBLEOLLEPFM = DOLANPPIFCO.IADAGOBIFGL;
				jDJKFDGCPJN.HBJAPAPCCEB = DOLANPPIFCO.CBJPFMAPEDA;
				jDJKFDGCPJN.IMBGCEDBICP = DOLANPPIFCO.JBNGACAFJNH;
				jDJKFDGCPJN.BKBECLHOGIM = DOLANPPIFCO.BIKNJDMJACG;
				jDJKFDGCPJN.OBDBANPCDHI = JOPFAHLGKHJ;
				jDJKFDGCPJN.NKNAFABDNAP = DOLANPPIFCO.MFALNFBJNPF;
			}
			break;
		case 2:
			jDJKFDGCPJN.CFACBHFGIJJ = OLMPICICJNA != 0 || ECOFMJGEDOD.NOJDGBNOPFB != 0;
			if (jDJKFDGCPJN.CFACBHFGIJJ)
			{
				PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
				jDJKFDGCPJN.ODKBAMLOAGJ = OLMPICICJNA;
				jDJKFDGCPJN.DFNOLPEKFBA = HOGIGHDHMDN.DFNOLPEKFBA;
				jDJKFDGCPJN.FAFFJAMCEKH = HOGIGHDHMDN.FAFFJAMCEKH;
				jDJKFDGCPJN.PBLEOLLEPFM = HOGIGHDHMDN.IADAGOBIFGL;
				jDJKFDGCPJN.BKBECLHOGIM = HOGIGHDHMDN.BIKNJDMJACG;
				jDJKFDGCPJN.HBJAPAPCCEB = HOGIGHDHMDN.CBJPFMAPEDA;
				jDJKFDGCPJN.IMBGCEDBICP = HOGIGHDHMDN.JBNGACAFJNH;
				jDJKFDGCPJN.OBDBANPCDHI = OBEKMJGNOBK;
				jDJKFDGCPJN.NKNAFABDNAP = HOGIGHDHMDN.MFALNFBJNPF;
			}
			break;
		default:
			jDJKFDGCPJN.CFACBHFGIJJ = false;
			break;
		}
		return jDJKFDGCPJN;
	}

	public string MBPJGOAIBLE()
	{
		PGHFODPPAIA(HOGIGHDHMDN, HDONKAAPFGN: true);
		if (!OBEKMJGNOBK)
		{
			return HOGIGHDHMDN.IADAGOBIFGL;
		}
		return HOGIGHDHMDN.CBJPFMAPEDA;
	}

	public string HEEPHMHJDIK()
	{
		PGHFODPPAIA(DOLANPPIFCO, HDONKAAPFGN: false);
		return DOLANPPIFCO.CBJPFMAPEDA;
	}

	private uint CNIPMGOFIBI()
	{
		if (ECOFMJGEDOD.LCHJEDDDPLP == 0)
		{
			return IPEPCLAANLL(ECOFMJGEDOD.MHHGJHNNILF);
		}
		return ECOFMJGEDOD.IAFBGHFNOMM;
	}

	public uint DDJABGDAOKF()
	{
		if (LCHJEDDDPLP == 0)
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = DPOECFECOAN();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.gf_price;
			}
		}
		if (ECOFMJGEDOD.ECCLNGMKJJM == 3)
		{
			RepeatedField<string> repeatedField = ((ECOFMJGEDOD.LCHJEDDDPLP == 0) ? ECOFMJGEDOD.LFCFKHMEFBE : ECOFMJGEDOD.AJNEJEFJBCG);
			if (repeatedField.Length > 0)
			{
				if (uint.TryParse(repeatedField[0], out var result))
				{
					if (LCHJEDDDPLP == 0)
					{
						return IPEPCLAANLL(result);
					}
					return result;
				}
				LoggerHelper.Error($"配置错误，商品(id:{ECOFMJGEDOD.IHCHOJFOAAJ})的价格无法转化，请检查配置");
				return uint.MaxValue;
			}
		}
		return KLKBGNEDFOE;
	}

	public uint JJMGJFMBPPG()
	{
		if (OLMPICICJNA == 0)
		{
			OverseaManager.StoreInfoOversea storeInfoOversea = NLCJGFJAGFE();
			if (storeInfoOversea != null)
			{
				return storeInfoOversea.gf_price;
			}
		}
		return MLOBLCNLMEO();
	}
}
