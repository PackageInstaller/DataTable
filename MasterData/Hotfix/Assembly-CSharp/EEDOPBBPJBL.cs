using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEDOPBBPJBL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CNHCPFBCBGF
	{
		private Transform AFJHICHHJHH;

		private AJKNCHEJGEA CCIHPDDOAAO;

		public CNHCPFBCBGF(Transform IIHMKDNGOAA)
		{
			if (IIHMKDNGOAA == null)
			{
				return;
			}
			AFJHICHHJHH = IIHMKDNGOAA;
			CCIHPDDOAAO?.OFCHJEBIIKP();
			CCIHPDDOAAO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object BPHHALPPCME) =>
			{
				if (AFJHICHHJHH != null)
				{
					UnityEngine.Object.Destroy(AFJHICHHJHH.gameObject);
				}
			});
		}

		[CompilerGenerated]
		private void MEMKGJNDNJP(object BPHHALPPCME)
		{
			if (AFJHICHHJHH != null)
			{
				UnityEngine.Object.Destroy(AFJHICHHJHH.gameObject);
			}
		}
	}

	public class GECIEENLMAO
	{
		private Text PHBJALFFGDL;

		private Text HBPMHIMPNMI;

		private Image HOFCDIINLMJ;

		private Image KCPLNICGOOB;

		private Transform AFJHICHHJHH;

		private AJKNCHEJGEA CCIHPDDOAAO;

		public GECIEENLMAO(Transform IIHMKDNGOAA)
		{
			if (!(IIHMKDNGOAA == null))
			{
				AFJHICHHJHH = IIHMKDNGOAA;
				PHBJALFFGDL = IIHMKDNGOAA.Find("GrpLayout/Text_Position")?.GetComponent<Text>();
				HBPMHIMPNMI = IIHMKDNGOAA.Find("GrpLayout/Text_Name")?.GetComponent<Text>();
				HOFCDIINLMJ = IIHMKDNGOAA.Find("GrpIcon/Img_Icon")?.GetComponent<Image>();
				KCPLNICGOOB = IIHMKDNGOAA.Find("GrpIcon/Img_QualityColor")?.GetComponent<Image>();
			}
		}

		[CompilerGenerated]
		private void BILNDKEKBPH(object BPHHALPPCME)
		{
			if (AFJHICHHJHH != null)
			{
				UnityEngine.Object.Destroy(AFJHICHHJHH.gameObject);
			}
		}

		public void PKBKGFGNFBL(string HIBJHKBGELE, string OIAPNLFMIFI, uint KOKKEMABOMA)
		{
			if (AFJHICHHJHH == null)
			{
				return;
			}
			if (PHBJALFFGDL != null)
			{
				PHBJALFFGDL.text = HIBJHKBGELE;
			}
			if (HBPMHIMPNMI != null)
			{
				HBPMHIMPNMI.text = OIAPNLFMIFI;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			if (dataById != null)
			{
				if (HOFCDIINLMJ != null)
				{
					HOFCDIINLMJ.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
				}
				if (KCPLNICGOOB != null)
				{
					KCPLNICGOOB.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
				}
			}
			CCIHPDDOAAO?.OFCHJEBIIKP();
			CCIHPDDOAAO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object BPHHALPPCME) =>
			{
				if (AFJHICHHJHH != null)
				{
					UnityEngine.Object.Destroy(AFJHICHHJHH.gameObject);
				}
			});
		}
	}

	public enum DFEGCBCEDJL
	{
		None,
		StoreCoin,
		RefreshItem
	}

	public class KHEKKIGBBLK
	{
		public KDIDNGECNOF JEBDKCMNPJG;

		public DDLLACOCJJM HECOJIFEGPF;

		public ALBNDPJILAF IJIHFAIJOJO;

		public KIGMJCFDANM ADKCKDPGBCL;

		public KKLOEGKCENM IHHJKGEPLHP;

		public static KHEKKIGBBLK OMJCOOGGPJB()
		{
			return CBPPBBIJIFP(KDIDNGECNOF.Buy, 0uL);
		}

		public void GCOIBHGFMOC()
		{
			IJIHFAIJOJO?.GCOIBHGFMOC();
		}

		public static KHEKKIGBBLK CBPPBBIJIFP(KDIDNGECNOF JEBDKCMNPJG, ulong EHOIEKDFFOL = 0uL, HJIDLMLOJGF DCCECIJFEDD = HJIDLMLOJGF.Bag, DDLLACOCJJM DLPNOHGPCCJ = DDLLACOCJJM.DarkovStoreBaseshop, ALBNDPJILAF AFIJLFEJIAP = null)
		{
			KHEKKIGBBLK kHEKKIGBBLK = new KHEKKIGBBLK();
			kHEKKIGBBLK.JEBDKCMNPJG = JEBDKCMNPJG;
			kHEKKIGBBLK.HECOJIFEGPF = DLPNOHGPCCJ;
			kHEKKIGBBLK.IJIHFAIJOJO = AFIJLFEJIAP ?? new KKKMJCINPID(DLPNOHGPCCJ);
			kHEKKIGBBLK.ADKCKDPGBCL = new KIGMJCFDANM();
			kHEKKIGBBLK.IHHJKGEPLHP = new KKLOEGKCENM
			{
				EHOIEKDFFOL = EHOIEKDFFOL,
				OIKBFMLJKEL = -1,
				DCCECIJFEDD = DCCECIJFEDD,
				EOJNKOPLEMK = new EHLIFMEMBKL.GLCNKGFBKEO[3]
				{
					EHLIFMEMBKL.GLCNKGFBKEO.Bag,
					EHLIFMEMBKL.GLCNKGFBKEO.Repo,
					EHLIFMEMBKL.GLCNKGFBKEO.AttachmentRepo
				}
			};
			return kHEKKIGBBLK;
		}

		private KHEKKIGBBLK()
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

		public static KHEKKIGBBLK PIPJGLEGJNE(uint PEPGCNDOOGP)
		{
			KHEKKIGBBLK kHEKKIGBBLK = new KHEKKIGBBLK();
			kHEKKIGBBLK.JEBDKCMNPJG = KDIDNGECNOF.Buy;
			kHEKKIGBBLK.HECOJIFEGPF = DDLLACOCJJM.DarkovStoreBlackmarket;
			DCGFOECLONF dCGFOECLONF = (DCGFOECLONF)(kHEKKIGBBLK.IJIHFAIJOJO = new DCGFOECLONF(PEPGCNDOOGP));
			kHEKKIGBBLK.IHHJKGEPLHP = new KKLOEGKCENM
			{
				EHOIEKDFFOL = 0uL,
				DCCECIJFEDD = HJIDLMLOJGF.Bag,
				EOJNKOPLEMK = new EHLIFMEMBKL.GLCNKGFBKEO[1]
			};
			kHEKKIGBBLK.ADKCKDPGBCL = new KIGMJCFDANM
			{
				PBBEGHOAFHI = new EJKNMBIDMPF
				{
					GGMHCKOAKEI = dCGFOECLONF.GGMHCKOAKEI,
					BFJLACHNEHM = dCGFOECLONF.BFJLACHNEHM,
					NMOJOECFLHG = new List<int>(dCGFOECLONF.NMOJOECFLHG)
				}
			};
			kHEKKIGBBLK.ADKCKDPGBCL.PBBEGHOAFHI.JEHJEOCPAOJ(LKPKEOCIFAI.PBKDJDIEMAG.KMIKGPGGFLG);
			return kHEKKIGBBLK;
		}

		public bool ECHBKFOPDGK(KDIDNGECNOF PAPJDGEPNMB)
		{
			uint item = 1u;
			switch (PAPJDGEPNMB)
			{
			case KDIDNGECNOF.Buy:
				item = 1u;
				break;
			case KDIDNGECNOF.Sell:
				item = 2u;
				break;
			case KDIDNGECNOF.Exchange:
				item = 3u;
				break;
			}
			return LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)HECOJIFEGPF).IBHMLFGHPGM.Contains(item);
		}

		public void LPGHBBNLIFA()
		{
			IJIHFAIJOJO?.LPGHBBNLIFA();
		}
	}

	public class KIGMJCFDANM
	{
		public EJKNMBIDMPF PBBEGHOAFHI;

		public bool ANNECPHMPBB => PBBEGHOAFHI != null;

		public bool CMMIDOMAAOA
		{
			get
			{
				if (PBBEGHOAFHI != null && PBBEGHOAFHI.GGMHCKOAKEI != 0)
				{
					return PBBEGHOAFHI.DCJJNAGCLAB;
				}
				return false;
			}
		}

		public KIGMJCFDANM()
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

	public class KKLOEGKCENM
	{
		public ulong EHOIEKDFFOL;

		public int OIKBFMLJKEL = -1;

		public HJIDLMLOJGF DCCECIJFEDD;

		public EHLIFMEMBKL.GLCNKGFBKEO[] EOJNKOPLEMK;

		public EHLIFMEMBKL.GLCNKGFBKEO[] HIADAANKPDK()
		{
			if (EOJNKOPLEMK == null)
			{
				EOJNKOPLEMK = new EHLIFMEMBKL.GLCNKGFBKEO[3]
				{
					EHLIFMEMBKL.GLCNKGFBKEO.Bag,
					EHLIFMEMBKL.GLCNKGFBKEO.Repo,
					EHLIFMEMBKL.GLCNKGFBKEO.AttachmentRepo
				};
			}
			return EOJNKOPLEMK;
		}
	}

	public class EJKNMBIDMPF
	{
		public uint GGMHCKOAKEI;

		public uint BFJLACHNEHM;

		public List<int> NMOJOECFLHG;

		private readonly List<int> CDFJCPPLFEL = new List<int>();

		public int FLJIBJPOFDB
		{
			get
			{
				if (NMOJOECFLHG == null)
				{
					return 0;
				}
				return NMOJOECFLHG.Count;
			}
		}

		public bool DCJJNAGCLAB => CDFJCPPLFEL.Count > 0;

		public int GGFPDCFEFPB(int MBPAGFMMEDB)
		{
			if (NMOJOECFLHG == null)
			{
				return 0;
			}
			if (MBPAGFMMEDB < 0 || MBPAGFMMEDB >= NMOJOECFLHG.Count)
			{
				return 0;
			}
			return NMOJOECFLHG.get_Item(MBPAGFMMEDB);
		}

		public long GMEFGEMOJNG(long IMOAPLKEEPN, long APKOOBMBNFH)
		{
			foreach (int item in CDFJCPPLFEL)
			{
				long num = APKOOBMBNFH + item;
				if (num > IMOAPLKEEPN)
				{
					return num;
				}
			}
			if (!DCJJNAGCLAB)
			{
				return 0L;
			}
			return APKOOBMBNFH + 86400 + CDFJCPPLFEL.get_Item(0);
		}

		public void JEHJEOCPAOJ(IEnumerable<string> OHOBGIGFMNL)
		{
			CDFJCPPLFEL.Clear();
			if (OHOBGIGFMNL == null)
			{
				return;
			}
			foreach (string item2 in OHOBGIGFMNL)
			{
				if (string.IsNullOrWhiteSpace(item2))
				{
					continue;
				}
				string[] array = item2.Split(',');
				foreach (string text in array)
				{
					if (!DateTime.TryParseExact(text.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
					{
						LoggerHelper.Error("Invalid blackstore refresh time: " + text);
						continue;
					}
					int item = result.Hour * 3600 + result.Minute * 60;
					if (!CDFJCPPLFEL.Contains(item))
					{
						CDFJCPPLFEL.Add(item);
					}
				}
			}
			CDFJCPPLFEL.Sort();
		}

		public string LFONCMEPMGN()
		{
			if (!DCJJNAGCLAB)
			{
				return string.Empty;
			}
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num2 = GMEFGEMOJNG(num, NJLJGIPKOMP.CMICHFAEINJ());
			TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Max(0L, num2 - num));
			string arg = $"{(int)timeSpan.TotalHours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2029011), arg);
		}

		public string MKNDMNLBAIC()
		{
			IEnumerable<string> values = CDFJCPPLFEL.Select((int seconds) => $"<color=#f06034>{seconds / 3600:00}:{seconds % 3600 / 60:00}</color>");
			string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2029012), string.Join("、", values));
			return "·" + text + "\n·" + HOMJKCMHFCE.OEFJKLGKDEC(2029013);
		}
	}

	public enum KDIDNGECNOF
	{
		Sell,
		Buy,
		Exchange
	}

	[CompilerGenerated]
	private sealed class OIDCFLHPPNJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EEDOPBBPJBL _003C_003E4__this;

		private float _003Ctime_003E5__2;

		private float _003Ct_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF1*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF1*/;
			}
		}

		[DebuggerHidden]
		public OIDCFLHPPNJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			EEDOPBBPJBL eEDOPBBPJBL = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 = 1.5f;
				eEDOPBBPJBL.BGJMOOGMKMO();
				_003Ct_003E5__3 = 0f;
				break;
			case 2:
				_003C_003E1__state = -1;
				_003Ct_003E5__3 += Time.deltaTime / _003Ctime_003E5__2;
				break;
			}
			if (_003Ct_003E5__3 < 1f)
			{
				int num2 = Mathf.FloorToInt(Mathf.Lerp(eEDOPBBPJBL.KHCIAPCBKNM, eEDOPBBPJBL.NPGEFGNGLDJ, _003Ct_003E5__3));
				eEDOPBBPJBL.CLNLEHGEHMG?.BFIMKEGFBBE(num2);
				int lNMBPJHDCHD = eEDOPBBPJBL.NPGEFGNGLDJ - num2;
				if (eEDOPBBPJBL.CLNLEHGEHMG != null)
				{
					eEDOPBBPJBL.CLNLEHGEHMG.PLCJHPDECLE(lNMBPJHDCHD);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			eEDOPBBPJBL.CEBCIPAAMJI();
			eEDOPBBPJBL.CLNLEHGEHMG?.CCABMKCOLBF();
			eEDOPBBPJBL.CLNLEHGEHMG?.BFIMKEGFBBE(eEDOPBBPJBL.NPGEFGNGLDJ);
			eEDOPBBPJBL.CLNLEHGEHMG = null;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private List<JJOMLLLFHJG> JKLHAPMKFEP = new List<JJOMLLLFHJG>();

	private MLHIDLMNHFE MKPIAIDOCEA;

	private EHLIFMEMBKL DFKFFDFHHIO;

	private readonly List<BMPGGNDGGME> DIFJELOOLDB = new List<BMPGGNDGGME>();

	private BMPGGNDGGME CLNLEHGEHMG;

	private DFEGCBCEDJL KNFMNMKGMNL;

	private uint EHGDLHNOHOL;

	private KHEKKIGBBLK GCEMMBPAAFA;

	private KDIDNGECNOF COMFBOCJFNO = KDIDNGECNOF.Buy;

	private bool AOCNHEHDKMM;

	private AJKNCHEJGEA JKGAGOFOPFO;

	private bool EJDJIMJBHJH;

	private bool BCEPAMIAPHI;

	private bool JGAOGBHOBOC;

	private bool MPDNMGLFCLL;

	private float GLKMMCAHFHH;

	private bool MGDMCBELJMN;

	private bool GBELEPCHKDE;

	private bool CMFMDMPNLPD;

	private bool KEJCJNBMAKA;

	private bool NBMJBCABJFN;

	private bool OAMBGHKFLNP;

	private bool DHPPPKIGPGH;

	private float LLLJELEAPBB;

	private int KHCIAPCBKNM;

	private int NPGEFGNGLDJ;

	private Coroutine PMAMPOEKKFO;

	private const int NDFMGGGFBGC = 9701027;

	private bool OALKCNIFJJI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private ScrollListChild LNDIJMBMJPH;

	private ScrollListChild AMAHDBENEAF;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild DFODLJMGCHH;

	private RectTransform NFLPAFFDGEF;

	private Text HFIEJGPNPLO;

	private ScrollListChild AKNHBMGFMBM;

	private ScrollListChild KNDMMDMNODI;

	private RectTransform JJCGIKMOGBP;

	private RectTransform MJCBPAGKFCB;

	private RectTransform DIMLIJFIFFP;

	private Text IMODPNGMFEG;

	private GFButton EDFHLFKLBHA;

	private Text MDPHBEDHNFI;

	private ScrollListChild BAMBFKHDJBE;

	private Button OANLBIBGGAI;

	private void IMEANGNBOMM()
	{
		MDPHBEDHNFI.KJKHOEOBEPE(GCEMMBPAAFA.HECOJIFEGPF != DDLLACOCJJM.DarkovStoreBlackmarket);
		if (GCEMMBPAAFA.ECHBKFOPDGK(KDIDNGECNOF.Exchange))
		{
			JJOMLLLFHJG jJOMLLLFHJG = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
			jJOMLLLFHJG.PKBKGFGNFBL(2, HOMJKCMHFCE.OEFJKLGKDEC(2018065), "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Exchange", HBJMHOHCLGO);
			jJOMLLLFHJG.NEKENOLFAJM(!BICFILGBOCB(KDIDNGECNOF.Exchange));
			jJOMLLLFHJG.JDOPPIJILLP(IDJOLHPECMD: false);
			OAGKAANECBN(jJOMLLLFHJG, KDIDNGECNOF.Exchange);
			JKLHAPMKFEP.Add(jJOMLLLFHJG);
		}
		if (GCEMMBPAAFA.ECHBKFOPDGK(KDIDNGECNOF.Sell))
		{
			JJOMLLLFHJG jJOMLLLFHJG2 = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
			jJOMLLLFHJG2.PKBKGFGNFBL(0, HOMJKCMHFCE.OEFJKLGKDEC(2010003), "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Sell", HBJMHOHCLGO);
			jJOMLLLFHJG2.NEKENOLFAJM(!BICFILGBOCB(KDIDNGECNOF.Sell));
			jJOMLLLFHJG2.JDOPPIJILLP(IDJOLHPECMD: false);
			JKLHAPMKFEP.Add(jJOMLLLFHJG2);
		}
		if (GCEMMBPAAFA.ECHBKFOPDGK(KDIDNGECNOF.Buy))
		{
			JJOMLLLFHJG jJOMLLLFHJG3 = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
			jJOMLLLFHJG3.PKBKGFGNFBL(1, HOMJKCMHFCE.OEFJKLGKDEC(2010002), "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Buy", HBJMHOHCLGO);
			jJOMLLLFHJG3.NEKENOLFAJM(!BICFILGBOCB(KDIDNGECNOF.Buy));
			jJOMLLLFHJG3.JDOPPIJILLP(IDJOLHPECMD: false);
			OAGKAANECBN(jJOMLLLFHJG3, KDIDNGECNOF.Buy);
			JKLHAPMKFEP.Add(jJOMLLLFHJG3);
		}
		EJDJIMJBHJH = true;
		JGAOGBHOBOC = !(GCEMMBPAAFA.IJIHFAIJOJO is DCGFOECLONF);
		GLKMMCAHFHH = Time.realtimeSinceStartup + 15f;
		GCEMMBPAAFA.IJIHFAIJOJO.JDDNKMJFFLL((int MMHFEIOMJCP) =>
		{
			if (!KEJCJNBMAKA && !BDMIKEEGEHP && EJDJIMJBHJH)
			{
				MPDNMGLFCLL = MMHFEIOMJCP != -1000001;
				BCEPAMIAPHI = !MPDNMGLFCLL;
			}
		});
	}

	private void GFJLDLKKJLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null || !(DKMPBDOFJNA.PGLIFEADPLM is MHJIIPMGNOD.GBFDIEAMEFD { FBEPNMGECPC: not null } gBFDIEAMEFD))
		{
			return;
		}
		UnityEngine.Debug.Log("===== 开始平铺打印 allChangeMap =====");
		int num = 0;
		foreach (KeyValuePair<HJIDLMLOJGF, Dictionary<uint, int>> item in gBFDIEAMEFD.FBEPNMGECPC)
		{
			_ = item.Key;
			Dictionary<uint, int> value = item.Value;
			if (value == null || value.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, int> item2 in value)
			{
				_ = item2.Key;
				_ = item2.Value;
				num++;
			}
		}
		if (gBFDIEAMEFD.IIBJFOOIEIK)
		{
			return;
		}
		if (gBFDIEAMEFD.FBEPNMGECPC.ContainsKey(HJIDLMLOJGF.Bag))
		{
			Dictionary<uint, int> dictionary = gBFDIEAMEFD.FBEPNMGECPC.get_Item(HJIDLMLOJGF.Bag);
			if (dictionary != null)
			{
				foreach (KeyValuePair<uint, int> item3 in dictionary)
				{
					uint key = item3.Key;
					int value2 = item3.Value;
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
					if (dataById != null && value2 > 0)
					{
						new GECIEENLMAO(AKNHBMGFMBM.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2010020), $"{dataById.MOLMKCBPIAH.EFBNCCHMFCE}×{value2}", key);
					}
				}
			}
		}
		if (gBFDIEAMEFD.FBEPNMGECPC.ContainsKey(HJIDLMLOJGF.Repo))
		{
			Dictionary<uint, int> dictionary2 = gBFDIEAMEFD.FBEPNMGECPC.get_Item(HJIDLMLOJGF.Repo);
			if (dictionary2 != null)
			{
				foreach (KeyValuePair<uint, int> item4 in dictionary2)
				{
					uint key2 = item4.Key;
					int value3 = item4.Value;
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key2);
					if (dataById2 != null && value3 > 0)
					{
						new GECIEENLMAO(AKNHBMGFMBM.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2010021), $"{dataById2.MOLMKCBPIAH.EFBNCCHMFCE}×{value3}", key2);
					}
				}
			}
		}
		if (gBFDIEAMEFD.AIFFEIFKNGC == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item5 in gBFDIEAMEFD.AIFFEIFKNGC)
		{
			uint key3 = item5.Key;
			int value4 = item5.Value;
			if (value4 > 0 && !MIFLIFNOADM(key3))
			{
				OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key3);
				if (dataById3 != null)
				{
					new GECIEENLMAO(AKNHBMGFMBM.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2010020), $"{dataById3.MOLMKCBPIAH.EFBNCCHMFCE}×{value4}", key3);
				}
			}
		}
	}

	private void OAGKAANECBN(JJOMLLLFHJG OIAPNLFMIFI, KDIDNGECNOF IEILGMKCPBD)
	{
		if (OIAPNLFMIFI != null && GCEMMBPAAFA != null && GCEMMBPAAFA.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBaseshop)
		{
			switch (IEILGMKCPBD)
			{
			case KDIDNGECNOF.Buy:
				OIAPNLFMIFI.FNHOIPPPNIL("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy/BuyTab");
				break;
			case KDIDNGECNOF.Exchange:
				OIAPNLFMIFI.FNHOIPPPNIL("ESMainPanelRedRoot/ESMainPanel_Science/StoreExchange");
				break;
			}
		}
	}

	public void NNIOFINELBJ()
	{
		JHLNDJAEJNH();
		DBBKOFGCNGE();
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void DKHIDOJNGKG()
	{
		if (CMFMDMPNLPD || !NBMJBCABJFN || !OAMBGHKFLNP)
		{
			return;
		}
		NBMJBCABJFN = false;
		NNIOFINELBJ();
		if (COMFBOCJFNO == KDIDNGECNOF.Buy || COMFBOCJFNO == KDIDNGECNOF.Exchange)
		{
			if (DHPPPKIGPGH)
			{
				MKPIAIDOCEA?.OOBMAFNFHCM(GCEMMBPAAFA.ADKCKDPGBCL, null, NOGABIIJMPM(COMFBOCJFNO));
			}
			else
			{
				MKPIAIDOCEA?.ODCOCPJBAOL();
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		ICLMADHLNIP();
		JOOHNMJBOCH();
		MKPIAIDOCEA?.LKOLLIOIEBI();
		if (AOCNHEHDKMM)
		{
			AOCNHEHDKMM = false;
		}
		else if (Input.GetMouseButtonUp(0) && KNFMNMKGMNL != DFEGCBCEDJL.None && !RectTransformUtility.RectangleContainsScreenPoint(NFLPAFFDGEF.GetComponent<RectTransform>(), Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera))
		{
			OCFLIMJLOND(DFEGCBCEDJL.None);
		}
	}

	private void JJHJNKICIJO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NNIOFINELBJ();
		MKPIAIDOCEA?.OJBDEANINHD();
	}

	private void ODGDAKDNFAD(Transform POOJHEPMEFP, uint LJLDMCJFLKF)
	{
		if (!PCMGGMPLEOL(LJLDMCJFLKF))
		{
			OCFLIMJLOND(DFEGCBCEDJL.StoreCoin, POOJHEPMEFP, LAPJCMCNLNE: true, LJLDMCJFLKF);
		}
	}

	private void NFMPFOKFGNE()
	{
		if (PMAMPOEKKFO != null || CLNLEHGEHMG != null)
		{
			CEBCIPAAMJI();
			if (PMAMPOEKKFO != null)
			{
				GameRoot.Instance.OFDOEHKHDFF(PMAMPOEKKFO);
				PMAMPOEKKFO = null;
			}
			CLNLEHGEHMG?.CCABMKCOLBF();
			CLNLEHGEHMG = null;
		}
	}

	public void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(EDFHLFKLBHA).onClick = (GameObject BPHHALPPCME) =>
		{
			uint kOKKEMABOMA = 1u;
			if (!PCMGGMPLEOL(kOKKEMABOMA))
			{
				OCFLIMJLOND(DFEGCBCEDJL.RefreshItem);
			}
		};
		bool flag = GCEMMBPAAFA != null && GCEMMBPAAFA.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBaseshop;
		OANLBIBGGAI.KJKHOEOBEPE(flag);
		if (flag)
		{
			MHCKECCEIAH.DCCGIKDBLPO(OANLBIBGGAI).onClick = (GameObject o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			};
		}
	}

	private void DBBKOFGCNGE()
	{
		bool flag = ((GCEMMBPAAFA != null) ? LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)GCEMMBPAAFA.HECOJIFEGPF, ignoreEmpty: true) : null)?.BANIDOMLFJJ ?? false;
		if (flag)
		{
			uint kOKKEMABOMA = 1u;
			int num = GCEMMBPAAFA.IJIHFAIJOJO.LEMMOOEPCDK(kOKKEMABOMA);
			IMODPNGMFEG.text = num.ToString();
		}
		DIMLIJFIFFP.KJKHOEOBEPE(flag);
	}

	private void GEEDLCDHOOH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.PGLIFEADPLM != null && DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			uint cCFNJIAIHMB = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			ulong eBPECFDFKJL = (ulong)DKMPBDOFJNA.NGKDJOAJPGD;
			DFKFFDFHHIO?.GEEDLCDHOOH(cCFNJIAIHMB, eBPECFDFKJL);
		}
	}

	private void HHPOAICJMEJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GCEMMBPAAFA.IJIHFAIJOJO is DCGFOECLONF)
		{
			MGDMCBELJMN = true;
			bool gBELEPCHKDE = GBELEPCHKDE;
			object obj;
			bool flag = default;
			int num;
			if ((obj = DKMPBDOFJNA.PGLIFEADPLM) is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			GBELEPCHKDE = (byte)((gBELEPCHKDE ? 1u : 0u) | ((uint)num & (flag ? 1u : 0u))) != 0;
		}
	}

	protected override void FGIGFEIJEMG()
	{
		base.FGIGFEIJEMG();
		NNIOFINELBJ();
		DFKFFDFHHIO?.FGIGFEIJEMG();
		if (COMFBOCJFNO == KDIDNGECNOF.Buy || COMFBOCJFNO == KDIDNGECNOF.Exchange)
		{
			MKPIAIDOCEA?.OOBMAFNFHCM(GCEMMBPAAFA?.ADKCKDPGBCL, null, NOGABIIJMPM(COMFBOCJFNO));
		}
	}

	[IteratorStateMachine(typeof(OIDCFLHPPNJ))]
	private IEnumerator NHCNBNIJOED()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OIDCFLHPPNJ(0)
		{
			_003C_003E4__this = this
		};
	}

	private bool PCMGGMPLEOL(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null || MHJIIPMGNOD.CMGHOEPFCMF((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB))
		{
			return false;
		}
		if (KNFMNMKGMNL != DFEGCBCEDJL.None)
		{
			OCFLIMJLOND(DFEGCBCEDJL.None);
		}
		NLMJDPDDGON.JLKLAKGIIAK(oIJFLKHENML, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		return true;
	}

	private void JOOHNMJBOCH()
	{
		if (KEJCJNBMAKA || EJDJIMJBHJH || !MGDMCBELJMN || CMFMDMPNLPD || NBMJBCABJFN || Time.realtimeSinceStartup < LLLJELEAPBB)
		{
			return;
		}
		DHPPPKIGPGH = GBELEPCHKDE;
		MGDMCBELJMN = false;
		GBELEPCHKDE = false;
		CMFMDMPNLPD = true;
		NBMJBCABJFN = true;
		OAMBGHKFLNP = false;
		GCEMMBPAAFA.IJIHFAIJOJO.JDDNKMJFFLL((int MMHFEIOMJCP) =>
		{
			CMFMDMPNLPD = false;
			if (!KEJCJNBMAKA)
			{
				if (MMHFEIOMJCP != -1000001)
				{
					NBMJBCABJFN = false;
					MGDMCBELJMN = true;
					GBELEPCHKDE |= DHPPPKIGPGH;
					LLLJELEAPBB = Time.realtimeSinceStartup + 2f;
				}
				else
				{
					DKHIDOJNGKG();
				}
			}
		});
	}

	private void OPCLJJFNNKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NNIOFINELBJ();
		if (GCEMMBPAAFA.HECOJIFEGPF == DDLLACOCJJM.DarkovStoreBlackmarket)
		{
			MKPIAIDOCEA?.LNOFDMHOPCB();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ODGDAKDNFAD(Transform POOJHEPMEFP)
	{
		OCFLIMJLOND(DFEGCBCEDJL.StoreCoin, POOJHEPMEFP, LAPJCMCNLNE: true, MHJIIPMGNOD.EFLHGEEMCOH());
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		LNDIJMBMJPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuyItem");
		AMAHDBENEAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSellItem");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		DFODLJMGCHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftTab");
		NFLPAFFDGEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CurrencyTips");
		HFIEJGPNPLO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyTips");
		AKNHBMGFMBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuySuccess");
		KNDMMDMNODI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSellSuccess");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		MJCBPAGKFCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeftTab");
		DIMLIJFIFFP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Diamond");
		IMODPNGMFEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiamondCount");
		EDFHLFKLBHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Diamond");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BAMBFKHDJBE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLayout");
		OANLBIBGGAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAdd");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JHLNDJAEJNH()
	{
		NFMPFOKFGNE();
		if (BAMBFKHDJBE == null)
		{
			return;
		}
		Transform childItem = BAMBFKHDJBE.childItem;
		for (int i = 0; i < DIFJELOOLDB.Count; i++)
		{
			Transform transform = DIFJELOOLDB.get_Item(i)?.IIOABMACGMK;
			if (!(transform == null) && !(transform == childItem))
			{
				BAMBFKHDJBE.HPHCNHJIOMP(transform);
			}
		}
		DIFJELOOLDB.Clear();
		if (GCEMMBPAAFA == null)
		{
			return;
		}
		AKPIIEGOPBJ dataById = LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)GCEMMBPAAFA.HECOJIFEGPF, ignoreEmpty: true);
		if (dataById?.HIJNKOPLMHA == null)
		{
			return;
		}
		for (int j = 0; j < dataById.HIJNKOPLMHA.Count; j++)
		{
			uint num = dataById.HIJNKOPLMHA[j];
			Transform transform2 = BAMBFKHDJBE.JBJILGPFMHJ();
			if (!(transform2 == null) && !(transform2 == childItem))
			{
				BMPGGNDGGME bMPGGNDGGME = new BMPGGNDGGME(transform2);
				int cCFNJIAIHMB = GCEMMBPAAFA.IJIHFAIJOJO.LEMMOOEPCDK(num);
				bMPGGNDGGME.PKBKGFGNFBL(num, cCFNJIAIHMB, INEMPHJAMHD);
				DIFJELOOLDB.Add(bMPGGNDGGME);
			}
		}
	}

	private static uint NOGABIIJMPM(KDIDNGECNOF GGFKMNJJDLE)
	{
		if (GGFKMNJJDLE != KDIDNGECNOF.Exchange)
		{
			return 1u;
		}
		return 2u;
	}

	private void CEBCIPAAMJI()
	{
		if (OALKCNIFJJI)
		{
			OALKCNIFJJI = false;
			CGBMGEDJEOK.BGDBJAEOCMN(9701027);
		}
	}

	private void BGJMOOGMKMO()
	{
		if (!OALKCNIFJJI)
		{
			OALKCNIFJJI = true;
			CGBMGEDJEOK.GIHGGCIHBLK(9701027);
		}
	}

	private void ICLMADHLNIP()
	{
		if (KEJCJNBMAKA || BDMIKEEGEHP || !EJDJIMJBHJH || !Singleton<KOOODOBOGBA>.Instance.EPANJDPGPJI())
		{
			return;
		}
		if (MPDNMGLFCLL || Time.realtimeSinceStartup >= GLKMMCAHFHH)
		{
			EJDJIMJBHJH = false;
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(304));
			OBBAHOMKLNP();
		}
		else
		{
			if (!BCEPAMIAPHI || !JGAOGBHOBOC)
			{
				return;
			}
			EJDJIMJBHJH = false;
			NNIOFINELBJ();
			int num = (int)JCPIEMIMMOK(GCEMMBPAAFA?.JEBDKCMNPJG ?? KDIDNGECNOF.Buy);
			JJOMLLLFHJG jJOMLLLFHJG = null;
			for (int i = 0; i < JKLHAPMKFEP.Count; i++)
			{
				if (JKLHAPMKFEP.get_Item(i) != null && JKLHAPMKFEP.get_Item(i).IHGDNGKAEBP == num)
				{
					jJOMLLLFHJG = JKLHAPMKFEP.get_Item(i);
					break;
				}
			}
			if (jJOMLLLFHJG != null)
			{
				HBJMHOHCLGO(jJOMLLLFHJG);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		KEJCJNBMAKA = true;
		if (GCEMMBPAAFA.IJIHFAIJOJO is DCGFOECLONF dCGFOECLONF)
		{
			dCGFOECLONF.BCANCFLLKEO -= CELKCAHEGEG;
		}
		base.FALCDMCOLAO();
		NFMPFOKFGNE();
		GCEMMBPAAFA?.GCOIBHGFMOC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(43007u, KILBMMBEPDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43008u, FDAFICMOJCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43010u, CIIKDABHPKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43009u, GFJLDLKKJLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43011u, GEEDLCDHOOH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43018u, OPCLJJFNNKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43019u, HHPOAICJMEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, JJHJNKICIJO);
		MKPIAIDOCEA?.MHEEICBDOEE();
		DFKFFDFHHIO?.MHEEICBDOEE();
	}

	private void CIIKDABHPKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null)
		{
			return;
		}
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		if (num != 0)
		{
			if (PMAMPOEKKFO != null)
			{
				GameRoot.Instance.OFDOEHKHDFF(PMAMPOEKKFO);
				PMAMPOEKKFO = null;
				CLNLEHGEHMG?.CCABMKCOLBF();
				CEBCIPAAMJI();
			}
			uint num2 = MHJIIPMGNOD.EFLHGEEMCOH();
			CLNLEHGEHMG = CGBLIICOIDC(num2);
			int num3 = GCEMMBPAAFA.IJIHFAIJOJO.LEMMOOEPCDK(num2);
			int num4 = num3 - num;
			if (CLNLEHGEHMG != null)
			{
				CLNLEHGEHMG.BFIMKEGFBBE(num4);
				CLNLEHGEHMG.PLCJHPDECLE(num3 - num4);
			}
			KHCIAPCBKNM = num4;
			NPGEFGNGLDJ = num3;
			PMAMPOEKKFO = GameRoot.Instance.StartCoroutineSys(NHCNBNIJOED());
			new CNHCPFBCBGF(KNDMMDMNODI.GHHMGPGKEBD());
		}
	}

	private KDIDNGECNOF JCPIEMIMMOK(KDIDNGECNOF LMLDEIDEMNE)
	{
		if (BICFILGBOCB(LMLDEIDEMNE))
		{
			return LMLDEIDEMNE;
		}
		if (BICFILGBOCB(KDIDNGECNOF.Buy))
		{
			return KDIDNGECNOF.Buy;
		}
		if (BICFILGBOCB(KDIDNGECNOF.Sell))
		{
			return KDIDNGECNOF.Sell;
		}
		if (BICFILGBOCB(KDIDNGECNOF.Exchange))
		{
			return KDIDNGECNOF.Exchange;
		}
		return LMLDEIDEMNE;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		NNIOFINELBJ();
		MKPIAIDOCEA?.OJBDEANINHD();
	}

	[CompilerGenerated]
	private void HOKPKCKCOKD(object BPNAMLNEDMJ)
	{
		NFLPAFFDGEF.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JKGAGOFOPFO = null;
	}

	private void OCFLIMJLOND(DFEGCBCEDJL PAPJDGEPNMB, Transform NLBIGEJAMJI = null, bool LAPJCMCNLNE = false, uint LJLDMCJFLKF = 0u)
	{
		bool flag = PAPJDGEPNMB != DFEGCBCEDJL.StoreCoin || LJLDMCJFLKF == 0 || LJLDMCJFLKF == EHGDLHNOHOL;
		if (PAPJDGEPNMB == DFEGCBCEDJL.None || ((KNFMNMKGMNL == PAPJDGEPNMB) & flag))
		{
			AOCNHEHDKMM = false;
			Animator component = NFLPAFFDGEF.GetComponent<Animator>();
			component?.ResetTrigger("FadeIn");
			component?.ResetTrigger("FadeOut");
			component?.SetTrigger("FadeOut");
			JKGAGOFOPFO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object BPNAMLNEDMJ) =>
			{
				NFLPAFFDGEF.EJIOKCJNFOL(JMIBAFKJDJF: false);
				JKGAGOFOPFO = null;
			});
			KNFMNMKGMNL = DFEGCBCEDJL.None;
			EHGDLHNOHOL = 0u;
			return;
		}
		if (JKGAGOFOPFO != null)
		{
			JKGAGOFOPFO.CMDIPCEEPHO();
			JKGAGOFOPFO = null;
			Animator component2 = NFLPAFFDGEF.GetComponent<Animator>();
			component2?.ResetTrigger("FadeIn");
			component2?.ResetTrigger("FadeOut");
			component2?.SetTrigger("FadeIn");
		}
		else
		{
			NFLPAFFDGEF.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
		KNFMNMKGMNL = PAPJDGEPNMB;
		Transform transform = NLBIGEJAMJI;
		switch (PAPJDGEPNMB)
		{
		case DFEGCBCEDJL.StoreCoin:
			EHGDLHNOHOL = LJLDMCJFLKF;
			if (LJLDMCJFLKF != 0)
			{
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LJLDMCJFLKF);
				if (dataById2 != null)
				{
					HFIEJGPNPLO.text = dataById2.BDMPMGPJDOH.EFBNCCHMFCE;
				}
			}
			break;
		case DFEGCBCEDJL.RefreshItem:
		{
			if (transform == null)
			{
				transform = EDFHLFKLBHA.transform;
			}
			uint num = 1u;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById != null)
			{
				HFIEJGPNPLO.text = dataById.BDMPMGPJDOH.EFBNCCHMFCE;
			}
			break;
		}
		}
		AOCNHEHDKMM = true;
		LJJOEOBCKCO(transform, LAPJCMCNLNE);
	}

	[CompilerGenerated]
	private void PLHKLMNBEEE(GameObject BPHHALPPCME)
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

	private void KILBMMBEPDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			int cCFNJIAIHMB = (int)DKMPBDOFJNA.PGLIFEADPLM;
			MKPIAIDOCEA?.KILBMMBEPDL(cCFNJIAIHMB);
			DFKFFDFHHIO?.BEIHPEOKFFE(cCFNJIAIHMB);
		}
	}

	public EEDOPBBPJBL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		GCEMMBPAAFA = BLBAOLKJKLI.CEGOMBCLFEM as KHEKKIGBBLK;
		if (GCEMMBPAAFA == null)
		{
			GCEMMBPAAFA = KHEKKIGBBLK.OMJCOOGGPJB();
		}
		GCEMMBPAAFA.LPGHBBNLIFA();
	}

	private void LJJOEOBCKCO(Transform IEELGIJIDAL, bool LAPJCMCNLNE = false)
	{
		if (IEELGIJIDAL == null || NFLPAFFDGEF == null)
		{
			return;
		}
		RectTransform component = NFLPAFFDGEF.GetComponent<RectTransform>();
		RectTransform component2 = IEELGIJIDAL.GetComponent<RectTransform>();
		if (!(component == null) && !(component2 == null))
		{
			Canvas.ForceUpdateCanvases();
			Vector3[] array = new Vector3[4];
			Vector3[] array2 = new Vector3[4];
			component2.GetWorldCorners(array);
			component.GetWorldCorners(array2);
			float x = array[0].x - array2[0].x;
			float y = 0f;
			if (LAPJCMCNLNE)
			{
				y = array[1].y - array2[0].y;
			}
			component.position += new Vector3(x, y, 0f);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void INEMPHJAMHD(uint LJLDMCJFLKF, Transform POOJHEPMEFP)
	{
		if (!JIEOFBLCKNE() || !PCMGGMPLEOL(LJLDMCJFLKF))
		{
			OCFLIMJLOND(DFEGCBCEDJL.StoreCoin, POOJHEPMEFP, LAPJCMCNLNE: false, LJLDMCJFLKF);
		}
	}

	private bool JIEOFBLCKNE()
	{
		if (COMFBOCJFNO != KDIDNGECNOF.Buy)
		{
			return COMFBOCJFNO == KDIDNGECNOF.Exchange;
		}
		return true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (GCEMMBPAAFA.IJIHFAIJOJO is DCGFOECLONF dCGFOECLONF)
		{
			dCGFOECLONF.BCANCFLLKEO += CELKCAHEGEG;
		}
		IMEANGNBOMM();
		NNIOFINELBJ();
		DLOFEACKEEJ();
		Singleton<MessageSystemEx>.Instance.AddListener(43007u, KILBMMBEPDL);
		Singleton<MessageSystemEx>.Instance.AddListener(43008u, FDAFICMOJCP);
		Singleton<MessageSystemEx>.Instance.AddListener(43010u, CIIKDABHPKP);
		Singleton<MessageSystemEx>.Instance.AddListener(43009u, GFJLDLKKJLK);
		Singleton<MessageSystemEx>.Instance.AddListener(43011u, GEEDLCDHOOH);
		Singleton<MessageSystemEx>.Instance.AddListener(43018u, OPCLJJFNNKP);
		Singleton<MessageSystemEx>.Instance.AddListener(43019u, HHPOAICJMEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, JJHJNKICIJO);
		Singleton<FFCPJMPJBKK>.Instance.AEFFMGLDKKJ();
	}

	private bool BICFILGBOCB(KDIDNGECNOF IEILGMKCPBD)
	{
		ALBNDPJILAF aLBNDPJILAF = GCEMMBPAAFA?.IJIHFAIJOJO;
		if (aLBNDPJILAF == null)
		{
			return true;
		}
		return IEILGMKCPBD switch
		{
			KDIDNGECNOF.Buy => aLBNDPJILAF.PAELEOGPPFH(), 
			KDIDNGECNOF.Sell => aLBNDPJILAF.NAJEJFKNOED(), 
			KDIDNGECNOF.Exchange => aLBNDPJILAF.JENHBCEPDHA(), 
			_ => true, 
		};
	}

	[CompilerGenerated]
	private void BFKPCKHLNGE(int MMHFEIOMJCP)
	{
		CMFMDMPNLPD = false;
		if (!KEJCJNBMAKA)
		{
			if (MMHFEIOMJCP != -1000001)
			{
				NBMJBCABJFN = false;
				MGDMCBELJMN = true;
				GBELEPCHKDE |= DHPPPKIGPGH;
				LLLJELEAPBB = Time.realtimeSinceStartup + 2f;
			}
			else
			{
				DKHIDOJNGKG();
			}
		}
	}

	private void FDAFICMOJCP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NFMPFOKFGNE();
		NNIOFINELBJ();
	}

	[CompilerGenerated]
	private void CFCIBOBBJAO(int MMHFEIOMJCP)
	{
		if (!KEJCJNBMAKA && !BDMIKEEGEHP && EJDJIMJBHJH)
		{
			MPDNMGLFCLL = MMHFEIOMJCP != -1000001;
			BCEPAMIAPHI = !MPDNMGLFCLL;
		}
	}

	private void HBJMHOHCLGO(JJOMLLLFHJG GBHEEMBOAEC)
	{
		if (EJDJIMJBHJH || KEJCJNBMAKA || BDMIKEEGEHP || GBHEEMBOAEC == null)
		{
			return;
		}
		if (GBHEEMBOAEC.KAFLLCPOOEE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC((GBHEEMBOAEC.IHGDNGKAEBP == 2) ? 2010050 : 2010049));
			return;
		}
		int iHGDNGKAEBP = GBHEEMBOAEC.IHGDNGKAEBP;
		for (int i = 0; i < JKLHAPMKFEP.Count; i++)
		{
			JKLHAPMKFEP.get_Item(i)?.NKKEJDKGIKJ(JKLHAPMKFEP.get_Item(i) != null && JKLHAPMKFEP.get_Item(i).IHGDNGKAEBP == iHGDNGKAEBP);
		}
		COMFBOCJFNO = (KDIDNGECNOF)iHGDNGKAEBP;
		MKPIAIDOCEA?.AGHHMENBCAK(IDJOLHPECMD: false);
		DFKFFDFHHIO?.AGHHMENBCAK(IDJOLHPECMD: false);
		switch (COMFBOCJFNO)
		{
		case KDIDNGECNOF.Buy:
		case KDIDNGECNOF.Exchange:
			if (MKPIAIDOCEA == null)
			{
				MKPIAIDOCEA = new MLHIDLMNHFE(LNDIJMBMJPH.GHHMGPGKEBD(), DFODLJMGCHH, GBHEEMBOAEC, JJCGIKMOGBP, MJCBPAGKFCB, GCEMMBPAAFA.IJIHFAIJOJO, ODGDAKDNFAD);
			}
			MKPIAIDOCEA.AGHHMENBCAK(IDJOLHPECMD: true);
			MKPIAIDOCEA.OOBMAFNFHCM(GCEMMBPAAFA.ADKCKDPGBCL, GBHEEMBOAEC, NOGABIIJMPM(COMFBOCJFNO));
			break;
		case KDIDNGECNOF.Sell:
			if (DFKFFDFHHIO == null)
			{
				DFKFFDFHHIO = new EHLIFMEMBKL(AMAHDBENEAF.GHHMGPGKEBD(), DFODLJMGCHH, JJCGIKMOGBP, MJCBPAGKFCB, GCEMMBPAAFA.IJIHFAIJOJO, ODGDAKDNFAD);
			}
			DFKFFDFHHIO.AGHHMENBCAK(IDJOLHPECMD: true);
			DFKFFDFHHIO.OOBMAFNFHCM(GCEMMBPAAFA?.IHHJKGEPLHP);
			break;
		}
	}

	private bool MIFLIFNOADM(uint LJLDMCJFLKF)
	{
		if (GCEMMBPAAFA == null)
		{
			return false;
		}
		AKPIIEGOPBJ dataById = LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)GCEMMBPAAFA.HECOJIFEGPF, ignoreEmpty: true);
		if (dataById?.HIJNKOPLMHA == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.HIJNKOPLMHA.Count; i++)
		{
			if (dataById.HIJNKOPLMHA[i] == LJLDMCJFLKF)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void DJHPNOMCIID(GameObject BPHHALPPCME)
	{
		uint kOKKEMABOMA = 1u;
		if (!PCMGGMPLEOL(kOKKEMABOMA))
		{
			OCFLIMJLOND(DFEGCBCEDJL.RefreshItem);
		}
	}

	private BMPGGNDGGME CGBLIICOIDC(uint LJLDMCJFLKF)
	{
		for (int i = 0; i < DIFJELOOLDB.Count; i++)
		{
			if (DIFJELOOLDB.get_Item(i) != null && DIFJELOOLDB.get_Item(i).EKIIACNJKHG == LJLDMCJFLKF)
			{
				return DIFJELOOLDB.get_Item(i);
			}
		}
		return null;
	}

	private void CELKCAHEGEG()
	{
		if (!KEJCJNBMAKA)
		{
			if (EJDJIMJBHJH)
			{
				JGAOGBHOBOC = true;
			}
			if (NBMJBCABJFN)
			{
				OAMBGHKFLNP = true;
				DKHIDOJNGKG();
			}
		}
	}
}
