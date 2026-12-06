using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class EFEPLNMFCBB : global::IDMLPJNFGGC<EFEPLNMFCBB>
{
	public enum JMAIINANHMI
	{
		Number = 1,
		Percent
	}

	public class HKHKOJCANEC
	{
		public uint JHKAPJMIBFK;

		public uint BDCJPCCFAEL;

		public uint HIMCENGDGKE;

		public uint NAEJIDJEDKH;

		public uint LLNFMBOIJOB;

		public uint EECKKCDCPIO;

		public uint AKNNLIABCEH;

		public HKHKOJCANEC()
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

	public class MDFLMKNINIG
	{
		public uint IILPPJKCLIO;

		public long EEKPIJAHOFK;

		public uint HIMCENGDGKE;

		public uint NAEJIDJEDKH;

		public uint MJIMGKGBCKN;

		public string MOLMKCBPIAH;

		public uint CBLHHMLLKCE;

		public uint FJFJHNBDGDA;

		public uint FNECFFMCLPM;

		public uint JINPGLHPHIN;

		public MDFLMKNINIG()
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

	public enum GMJECEOKGCM
	{
		Easy = 1,
		Medium,
		Hard
	}

	public enum FMHAFFADOIH
	{
		Background,
		HighlightBackground,
		Banner,
		Diagonal
	}

	[CompilerGenerated]
	private sealed class DHNEOCMJGFA
	{
		public EFEPLNMFCBB _003C_003E4__this;

		public uint actId;

		public DHNEOCMJGFA()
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

		internal void EFGOAPIJHLL(object jsonObj)
		{
			LoggerHelper.Info($">>endless tower global rank:[{jsonObj}]");
			try
			{
				if (!(jsonObj is string text))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				LoggerHelper.Info("[RtEvt] json acquired, raw:" + text);
				JsonData jsonData = JsonMapper.ToObject(text);
				JsonData jsonData2 = jsonData.get_Item("Code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
				}
				else
				{
					_003C_003E4__this.BHEIJAMOIPB.set_Item(actId, _003C_003E4__this.DGALCNJLAJB(jsonData.get_Item("data"), "list"));
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class AEJKLPNPNIO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public JObject jData;

		public Action<object> callback;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public AEJKLPNPNIO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (MFOJJCADFLK.FNGCCMMKDEK(url))
				{
					LoggerHelper.Error("[Oss] 链接为空");
					return false;
				}
				string text = jData.ToString(Formatting.None);
				LoggerHelper.Info("[_PostRequest] json request data:" + text + ", url " + url);
				_003Cwww_003E5__2 = UnityWebRequest.Post(url, text);
				_003Cwww_003E5__2.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				_003Cwww_003E5__2.uploadHandler = new UploadHandlerRaw(bytes);
				_003C_003E2__current = _003Cwww_003E5__2.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
			{
				LoggerHelper.Error("[Oss] [Oss] 下载服务器配置失败！" + _003Cwww_003E5__2.error);
				_003Cwww_003E5__2.Dispose();
				return false;
			}
			string text2 = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			LoggerHelper.Info(">> [Oss] 请求平台数据请求已发送 >>>");
			callback?.Invoke(text2);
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

	[CompilerGenerated]
	private sealed class KKCFKBEOCKB
	{
		public EFEPLNMFCBB _003C_003E4__this;

		public uint gunId;

		public KKCFKBEOCKB()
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

		internal void BIIBFPFOAMO(object o)
		{
			_003C_003E4__this.DDFPHIHBBLJ(gunId);
		}
	}

	public const JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP HHAOMBCNEJN = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventEndlessTower;

	public const uint FMGKOEMGIFA = 1u;

	private uint LNELHJPOFHG;

	private Dictionary<uint, HMGNKIMGGFL> CJINCADIHMO = new Dictionary<uint, HMGNKIMGGFL>();

	private Dictionary<uint, uint> ENHABGDGHLF = new Dictionary<uint, uint>();

	private Dictionary<uint, Dictionary<uint, LMCGALJOELI[]>> OPLKJFEEHIN = new Dictionary<uint, Dictionary<uint, LMCGALJOELI[]>>();

	private LMCGALJOELI NGLFLFBDGDD;

	private Dictionary<uint, Dictionary<uint, LHNGMPICPAA[]>> LHODEFPHIJJ = new Dictionary<uint, Dictionary<uint, LHNGMPICPAA[]>>();

	private uint LMJHIOFGGEC;

	public uint LIBDKJANGHH;

	private uint BALKOFJEIDD;

	private Dictionary<uint, HKHKOJCANEC> DNGCPIPGAJN = new Dictionary<uint, HKHKOJCANEC>();

	private Dictionary<uint, HKHKOJCANEC> ANMFMCBLBLL = new Dictionary<uint, HKHKOJCANEC>();

	private List<DGNNDCPHAGO> BHKOIEIPIEI = new List<DGNNDCPHAGO>();

	private Dictionary<uint, List<MDFLMKNINIG>> BHEIJAMOIPB = new Dictionary<uint, List<MDFLMKNINIG>>();

	private static Dictionary<GMJECEOKGCM, Dictionary<FMHAFFADOIH, string>> JMFBGKIGOKA = new Dictionary<GMJECEOKGCM, Dictionary<FMHAFFADOIH, string>>
	{
		[GMJECEOKGCM.Easy] = new Dictionary<FMHAFFADOIH, string>
		{
			[FMHAFFADOIH.Background] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Normal",
			[FMHAFFADOIH.HighlightBackground] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_NormalHL",
			[FMHAFFADOIH.Banner] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_NormalBtn",
			[FMHAFFADOIH.Diagonal] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_NormalPic"
		},
		[GMJECEOKGCM.Medium] = new Dictionary<FMHAFFADOIH, string>
		{
			[FMHAFFADOIH.Background] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Medium",
			[FMHAFFADOIH.HighlightBackground] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_MediumHL",
			[FMHAFFADOIH.Banner] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_MediumBtn",
			[FMHAFFADOIH.Diagonal] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_MediumPic"
		},
		[GMJECEOKGCM.Hard] = new Dictionary<FMHAFFADOIH, string>
		{
			[FMHAFFADOIH.Background] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Hard",
			[FMHAFFADOIH.HighlightBackground] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_HardHL",
			[FMHAFFADOIH.Banner] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_HardBtn",
			[FMHAFFADOIH.Diagonal] = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_HardPic"
		}
	};

	private uint LPMPFIIMOEI;

	private const int IFCGFLJNJCH = 60;

	private Dictionary<uint, uint> KGLPJNJIMLO = new Dictionary<uint, uint>();

	private Dictionary<string, uint> AAGOFPCNGBD = new Dictionary<string, uint>();

	private HashSet<uint> KMCOAHDIDAM = new HashSet<uint>();

	private Dictionary<uint, AJKNCHEJGEA> BANJGDMLCNO = new Dictionary<uint, AJKNCHEJGEA>();

	private static Dictionary<uint, Dictionary<uint, uint>> BHHFMMEDAMM = null;

	private static Dictionary<uint, uint> MOCFPALFGPH;

	public const string BEPNOAIKJIC = "EndlessTower{0}PreciseRank";

	public const string HGDEJGAPENH = "EndlessTower{0}PercentRank";

	public const string CCHDPHGFCLP = "EndlessTower{0}EnterTime";

	public LMCGALJOELI JAMKLKHBAOH => NGLFLFBDGDD;

	private static Dictionary<uint, Dictionary<uint, uint>> AGLGMPLLCGL
	{
		get
		{
			if (BHHFMMEDAMM == null)
			{
				HBLOBPAKOPM();
			}
			return BHHFMMEDAMM;
		}
	}

	private static Dictionary<uint, uint> PEAMIIGMKHG
	{
		get
		{
			if (MOCFPALFGPH == null)
			{
				HBLOBPAKOPM();
			}
			return MOCFPALFGPH;
		}
	}

	private string CAHDGGMMDKF(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < 4)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0025: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			}
		}
		_ = (nint)/*Error near IL_0021: Stack underflow*/;
		/*Error near IL_0021: starg 53 (out-of-bounds)*/;
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void IOAMKAJOKNG(CHCMMJLKBON IHIJNGMLPPK)
	{
		MFPPEPOBNFP(IHIJNGMLPPK.AKNKPAIBMKE);
		if (IHIJNGMLPPK?.LBPOADKAFHA == null)
		{
			return;
		}
		uint num = IHIJNGMLPPK.KPHCPDGPJBC;
		CDENPFPBHJA(num, IHIJNGMLPPK.AKNKPAIBMKE);
		if (!LHODEFPHIJJ.TryGetValue(num, out var value))
		{
			value = new Dictionary<uint, LHNGMPICPAA[]>();
			LHODEFPHIJJ.set_Item(num, value);
		}
		if (!value.TryGetValue(IHIJNGMLPPK.AKNKPAIBMKE, out var value2))
		{
			value2 = new LHNGMPICPAA[LKPKEOCIFAI.DPKOBDGJDNB.MGOOPEMIPCH];
			value.set_Item(IHIJNGMLPPK.AKNKPAIBMKE, value2);
		}
		foreach (LHNGMPICPAA item in IHIJNGMLPPK.LBPOADKAFHA)
		{
			value2[item.IILPPJKCLIO - 1] = item;
		}
		LMJHIOFGGEC = IHIJNGMLPPK.OIPCFENDADF;
		Singleton<MessageSystemEx>.Instance.SendMessage(42252u, this);
	}

	public void DMGJLGKCBJI(HKKODJEFNGN IHIJNGMLPPK)
	{
		if (CJINCADIHMO.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
		{
			CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC).FJAGHJMDNHI = IHIJNGMLPPK.CAIJOAOFJOK;
			Singleton<MessageSystemEx>.Instance.SendMessage(42056u);
		}
	}

	public override void PDMONGPIPCG()
	{
	}

	private void NMJKBNJDCGH(uint GLMHFKJLMDP)
	{
		if (BANJGDMLCNO.TryGetValue(GLMHFKJLMDP, out var value))
		{
			value?.OFCHJEBIIKP();
			BANJGDMLCNO.Remove(GLMHFKJLMDP);
		}
	}

	public bool JICMEOJKLNA(uint BBADBPKMNDA)
	{
		HMGNKIMGGFL hMGNKIMGGFL = FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null || hMGNKIMGGFL.FJAGHJMDNHI)
		{
			return false;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return false;
		}
		return ODDFMJMCLMK(BBADBPKMNDA) >= dataById2.MMHOBJNADHM;
	}

	public void ANLGONAOGJF(uint BBADBPKMNDA, uint INBEPFFJIJG)
	{
		if (OPLKJFEEHIN.TryGetValue(BBADBPKMNDA, out var value) && value.TryGetValue(INBEPFFJIJG, out var value2))
		{
			for (int i = 0; i < value2.Length; i++)
			{
				value2[i] = null;
			}
			NGLFLFBDGDD = null;
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.EndlessTower;
	}

	public static OLHHEFFNOKP BFGEOBCILMO(uint BNKLHGDNEPC, uint INBEPFFJIJG)
	{
		if (AGLGMPLLCGL.TryGetValue(BNKLHGDNEPC, out var value) && value.TryGetValue(INBEPFFJIJG, out var value2))
		{
			return LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(value2);
		}
		LoggerHelper.Error($"GetMissionDataByGroupAndNum failed, missionGroup: {BNKLHGDNEPC}, num: {INBEPFFJIJG}");
		return null;
	}

	public void OLCOANAEKNG(LBMKIDBJIPP IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.ILFMAOACBAK != null)
		{
			CJINCADIHMO.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.ILFMAOACBAK);
			ENHABGDGHLF.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.AGCOHFGBFEL);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/EndlessTower");
			Singleton<MessageSystemEx>.Instance.SendMessage(42051u);
		}
	}

	public uint PBBNFIHKLKC(uint BBADBPKMNDA)
	{
		return (uint)ADAFGHMHMBN(BBADBPKMNDA).Count;
	}

	public List<DGNNDCPHAGO> HJDIJNEDCNP()
	{
		return BHKOIEIPIEI;
	}

	public void PNJDDKMGNKO(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HIAEBNBIJGJ dKMPBDOFJNA = new HIAEBNBIJGJ
		{
			KPHCPDGPJBC = IHCHOJFOAAJ
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void ALPDINOEFCJ(uint BBADBPKMNDA, uint CONEILLICCH, uint JCECOLIPJCB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BDGLNLBFBAG dKMPBDOFJNA = new BDGLNLBFBAG
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			KPGNGBOPEAB = CONEILLICCH,
			BADNHLIGBMF = JCECOLIPJCB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void FNLIMGKMBKM(uint BBADBPKMNDA, uint CHHACEOEBDO, uint CONEILLICCH, uint JCECOLIPJCB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!EADLIJABGKJ(CHHACEOEBDO))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42252u, this);
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		OLLOCKDPPBK dKMPBDOFJNA = new OLLOCKDPPBK
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			AKNKPAIBMKE = CHHACEOEBDO,
			HBHHOAOCLJI = CONEILLICCH,
			JCOIOJHDAJM = JCECOLIPJCB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<uint> ADAFGHMHMBN(uint BBADBPKMNDA)
	{
		List<uint> list = new List<uint>();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return list;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return list;
		}
		FHDKJOPKMKE dataById3 = LKPKEOCIFAI.KMJAKMKAMNJ.GetDataById(dataById2.LKENPCMGGMN);
		if (dataById3 == null || dataById3.BJHIGAPDGBP == null)
		{
			return list;
		}
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			uint num2 = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventEndlessTower, item);
			IFOGAEMDMCK dataById4 = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(item);
			if (dataById4 != null)
			{
				uint num3 = dataById4.JANBCAGKDBA;
				if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(70u, item) != 2 && num2 >= num3)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static long OIDKLDBLBPD(uint JDOAEINPJFL, uint INBEPFFJIJG)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDOAEINPJFL);
		if (dataById == null)
		{
			return 0L;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return 0L;
		}
		OLHHEFFNOKP oLHHEFFNOKP = BFGEOBCILMO(dataById2.FKFPPADFNOP, INBEPFFJIJG);
		if (oLHHEFFNOKP == null)
		{
			return 0L;
		}
		return dataById.INGKKACELNO + oLHHEFFNOKP.EAFGFACGJOP * 60;
	}

	public void OAIDNBMMPAF(FJAALLCDJOJ IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.AFHGCNJJJEK == null)
		{
			return;
		}
		BHKOIEIPIEI.Clear();
		foreach (DGNNDCPHAGO item in IHIJNGMLPPK.AFHGCNJJJEK)
		{
			if (item != null)
			{
				BHKOIEIPIEI.Add(item);
			}
		}
	}

	public void GFAGGNDIFOM(NLIADFJFONF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.KKNPGKGLPOJ != null)
		{
			RolePublicCmdData rolePublicCmdData = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO;
			if (rolePublicCmdData != null && rolePublicCmdData.OJMMBKNFBDC != null)
			{
				rolePublicCmdData.OJMMBKNFBDC.KKNPGKGLPOJ = IHIJNGMLPPK.KKNPGKGLPOJ;
			}
		}
	}

	public static void NOILIBKKKNN(ref List<AKDHKEJHJKH> FBALCCPOKGO)
	{
		if (FBALCCPOKGO == null)
		{
			return;
		}
		FBALCCPOKGO.Sort((AKDHKEJHJKH a, AKDHKEJHJKH b) =>
		{
			if (a == null || b == null)
			{
				LoggerHelper.Error("GetSortedEnemyData find null object!");
				return 0;
			}
			ELCJBMGILCA eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA(a.PBHLHLOBMAD);
			ELCJBMGILCA eLCJBMGILCA2 = HOMJKCMHFCE.JBPLKBONFMA(b.PBHLHLOBMAD);
			if (eLCJBMGILCA == null || eLCJBMGILCA2 == null)
			{
				LoggerHelper.Error($"GetSortedEnemyData failed, enemy id: {a} or {b} not found");
				return 0;
			}
			KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(eLCJBMGILCA.JMMBCAFFMFE);
			KIGIFPPMDJM kIGIFPPMDJM2 = HOMJKCMHFCE.BCAMEMFLENF(eLCJBMGILCA2.JMMBCAFFMFE);
			if (kIGIFPPMDJM == null || kIGIFPPMDJM2 == null)
			{
				LoggerHelper.Error($"GetSortedEnemyData failed, enemy id: {a} or {b} not found");
				return 0;
			}
			if (kIGIFPPMDJM.IILPPJKCLIO != kIGIFPPMDJM2.IILPPJKCLIO)
			{
				return kIGIFPPMDJM2.IILPPJKCLIO.CompareTo(kIGIFPPMDJM.IILPPJKCLIO);
			}
			if (kIGIFPPMDJM.BJHIGAPDGBP != kIGIFPPMDJM2.BJHIGAPDGBP)
			{
				return kIGIFPPMDJM.BJHIGAPDGBP.CompareTo(kIGIFPPMDJM2.BJHIGAPDGBP);
			}
			float value = (float)a.FNLEFMLEHNK / (float)a.BOLNHJPCGLC;
			return ((float)b.FNLEFMLEHNK / (float)b.BOLNHJPCGLC).CompareTo(value);
		});
	}

	public List<LHNGMPICPAA> LMLEOHCAIKP(uint BBADBPKMNDA, uint CHHACEOEBDO)
	{
		if (!LHODEFPHIJJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			return new List<LHNGMPICPAA>();
		}
		if (!value.TryGetValue(CHHACEOEBDO, out var value2))
		{
			return new List<LHNGMPICPAA>();
		}
		List<LHNGMPICPAA> list = value2.Where((LHNGMPICPAA data) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		list.Sort((LHNGMPICPAA a, LHNGMPICPAA b) => a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO));
		return list;
	}

	private long BFGFCHIFGPM(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		if (OFOKKEIHPNI == null)
		{
			return 0L;
		}
		if (!OFOKKEIHPNI.Contains(JJHIEGJDPCP))
		{
			return 0L;
		}
		JsonData jsonData = OFOKKEIHPNI.get_Item(JJHIEGJDPCP);
		return jsonData.GetJsonType() switch
		{
			JsonType.Int => jsonData.Int, 
			JsonType.Long => jsonData.Long, 
			_ => 0L, 
		};
	}

	public bool ONEJMEOFALM(uint BBADBPKMNDA)
	{
		uint num = OFAKLLKGLGI(BBADBPKMNDA);
		if (num == 0)
		{
			return false;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num;
	}

	public void FOKFIFEJJLB(GONOKNHJECH IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.BEHFOALMCCP != null)
		{
			if (!DNGCPIPGAJN.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
			{
				DNGCPIPGAJN.Add(IHIJNGMLPPK.KPHCPDGPJBC, new HKHKOJCANEC());
			}
			HKHKOJCANEC hKHKOJCANEC = DNGCPIPGAJN.get_Item(IHIJNGMLPPK.KPHCPDGPJBC);
			hKHKOJCANEC.JHKAPJMIBFK = IHIJNGMLPPK.BEHFOALMCCP.JFFIKMHLGPB;
			hKHKOJCANEC.BDCJPCCFAEL = ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK != 0) ? ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK + 4) / 5 * 5) : 0u);
			hKHKOJCANEC.HIMCENGDGKE = IHIJNGMLPPK.BEHFOALMCCP.AKNKPAIBMKE;
			hKHKOJCANEC.NAEJIDJEDKH = IHIJNGMLPPK.BEHFOALMCCP.NAEJIDJEDKH;
			hKHKOJCANEC.EECKKCDCPIO = IHIJNGMLPPK.BEHFOALMCCP.JLLBCAKPNIM;
			hKHKOJCANEC.AKNNLIABCEH = IHIJNGMLPPK.BEHFOALMCCP.EBHPKGAKJLB;
			if (IHIJNGMLPPK.LBPOADKAFHA != null && IHIJNGMLPPK.LBPOADKAFHA.Count > 0 && IHIJNGMLPPK.LBPOADKAFHA[0] != null)
			{
				hKHKOJCANEC.LLNFMBOIJOB = IHIJNGMLPPK.LBPOADKAFHA[0].PENDNGNNJIG;
			}
			else
			{
				hKHKOJCANEC.LLNFMBOIJOB = 0u;
			}
		}
	}

	private void FPBEHMPDPKC(uint CHHACEOEBDO, uint CONEILLICCH, uint JCECOLIPJCB)
	{
		AAGOFPCNGBD.set_Item($"{CHHACEOEBDO}_{CONEILLICCH}_{JCECOLIPJCB}", DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public bool OEDNIKCDIDN()
	{
		return KENOIEPMJFP() != 0;
	}

	public uint BDGIBBCAFHH()
	{
		uint num = KENOIEPMJFP();
		if (num == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num)?.BIHHIMKLKGC.KBPCOLMMOPB() ?? 0;
	}

	public override void FCJANODCMOJ()
	{
	}

	public bool EGGPPHPGBEE(uint GLMHFKJLMDP)
	{
		return KMCOAHDIDAM.Contains(GLMHFKJLMDP);
	}

	public List<LMCGALJOELI> NNDDPOHDLIF(uint BBADBPKMNDA, uint CHHACEOEBDO)
	{
		if (!OPLKJFEEHIN.TryGetValue(BBADBPKMNDA, out var value))
		{
			return new List<LMCGALJOELI>();
		}
		if (!value.TryGetValue(CHHACEOEBDO, out var value2))
		{
			return new List<LMCGALJOELI>();
		}
		List<LMCGALJOELI> list = value2.Where((LMCGALJOELI data) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		list.Sort((LMCGALJOELI a, LMCGALJOELI b) => a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO));
		return list;
	}

	public void JBCCNEOHLAM(JDDAPEKKOFH IHIJNGMLPPK)
	{
		if (CJINCADIHMO.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
		{
			CJINCADIHMO.get_Item(IHIJNGMLPPK.KPHCPDGPJBC).PHLDJPJEFPJ = IHIJNGMLPPK.MDOEPDEILIN;
		}
	}

	public void ONBKMJLCKOM(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GDLIMLMLOCP dKMPBDOFJNA = new GDLIMLMLOCP
		{
			KPHCPDGPJBC = IHCHOJFOAAJ
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static OLHHEFFNOKP FGKLKNKENFG(uint BBADBPKMNDA, uint INBEPFFJIJG)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return null;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return null;
		}
		return BFGEOBCILMO(dataById2.FKFPPADFNOP, INBEPFFJIJG);
	}

	public HKHKOJCANEC NAGNFEMFODO(uint JDOAEINPJFL)
	{
		if (ANMFMCBLBLL.TryGetValue(JDOAEINPJFL, out var value))
		{
			return value;
		}
		return null;
	}

	public void DKCMOIBPACN(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FPOIMOANKNM dKMPBDOFJNA = new FPOIMOANKNM
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			CBLFAHJFOJA = 1u
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public HKHKOJCANEC CFEBPAFDIIH(uint JDOAEINPJFL)
	{
		if (DNGCPIPGAJN.TryGetValue(JDOAEINPJFL, out var value))
		{
			return value;
		}
		return null;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		PNJDDKMGNKO(BBADBPKMNDA);
		DCNOMLKMOCC(BBADBPKMNDA);
		DKCMOIBPACN(BBADBPKMNDA);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static uint NEEFPBAAEHJ(uint JDOAEINPJFL)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDOAEINPJFL);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return 0u;
		}
		FHDKJOPKMKE dataById3 = LKPKEOCIFAI.KMJAKMKAMNJ.GetDataById(dataById2.LKENPCMGGMN);
		if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
		{
			return 0u;
		}
		uint num2 = 2147483647u;
		for (int i = 0; i < dataById3.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById3.BJHIGAPDGBP[i];
			num2 = ((num3 < num2) ? num3 : num2);
		}
		return num2;
	}

	public static string HAFOHHCEFDG(uint BBADBPKMNDA, uint OIALAHJEHLH, uint LLHOLOLDGHL)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return string.Empty;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return string.Empty;
		}
		FHOHOJKMEFJ dataById3 = LKPKEOCIFAI.EPBCHONFIMG.GetDataById(dataById2.EDMGAFIHKND);
		if (dataById3 == null || dataById3.BJHIGAPDGBP == null)
		{
			return string.Empty;
		}
		switch (OIALAHJEHLH)
		{
		case 1u:
			foreach (uint item in dataById3.BJHIGAPDGBP)
			{
				HBNPBKKNGHC dataById5 = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(item);
				if (dataById5 != null && dataById5.AHLAFIEFBED == OIALAHJEHLH)
				{
					RepeatedField<uint> repeatedField2 = dataById5.IHGMJOAKGED;
					if (repeatedField2 != null && repeatedField2.Count >= 2 && repeatedField2[0] <= LLHOLOLDGHL && repeatedField2[1] >= LLHOLOLDGHL)
					{
						return dataById5.GPCAEFFCAME;
					}
				}
			}
			break;
		case 2u:
		{
			HBNPBKKNGHC hBNPBKKNGHC = null;
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				HBNPBKKNGHC dataById4 = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(item2);
				if (dataById4 == null || dataById4.AHLAFIEFBED != OIALAHJEHLH)
				{
					continue;
				}
				RepeatedField<uint> repeatedField = dataById4.IHGMJOAKGED;
				if (repeatedField != null && repeatedField.Count >= 1 && repeatedField[0] >= LLHOLOLDGHL)
				{
					if (hBNPBKKNGHC == null)
					{
						hBNPBKKNGHC = dataById4;
					}
					else if (hBNPBKKNGHC.IHGMJOAKGED[0] > repeatedField[0])
					{
						hBNPBKKNGHC = dataById4;
					}
				}
			}
			if (hBNPBKKNGHC != null)
			{
				return hBNPBKKNGHC.GPCAEFFCAME;
			}
			break;
		}
		}
		LoggerHelper.Error($"can not find icon {BBADBPKMNDA} {OIALAHJEHLH} {LLHOLOLDGHL}");
		return string.Empty;
	}

	public static uint BCBLEIONNCE(uint JDOAEINPJFL)
	{
		return (uint)PGCDLFJOLEL.OOCOIBFDPPE($"EndlessTower{JDOAEINPJFL}PreciseRank", 0);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/EndlessTower";
	}

	public void LEBHEPFBBJC()
	{
		CJINCADIHMO.Clear();
		ENHABGDGHLF.Clear();
		OPLKJFEEHIN.Clear();
		LHODEFPHIJJ.Clear();
		KGLPJNJIMLO.Clear();
		AAGOFPCNGBD.Clear();
		BALKOFJEIDD = 0u;
		LIBDKJANGHH = 0u;
	}

	public static void GPPHICLHBEJ(uint JDOAEINPJFL, uint PAPJDGEPNMB)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"EndlessTower{JDOAEINPJFL}PercentRank", (int)PAPJDGEPNMB);
	}

	public void ELBKOLLNKKJ(uint JDOAEINPJFL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			LECFFEAGMHO dKMPBDOFJNA = new LECFFEAGMHO
			{
				KPHCPDGPJBC = JDOAEINPJFL
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void BBKJCKNPFBD(uint BBADBPKMNDA, uint CHHACEOEBDO, uint CONEILLICCH, uint JCECOLIPJCB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!ICHNIJDGJKH(CHHACEOEBDO, CONEILLICCH, JCECOLIPJCB))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42253u, this);
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		FPBEHMPDPKC(CHHACEOEBDO, CONEILLICCH, JCECOLIPJCB);
		OOFCFEKMMNH dKMPBDOFJNA = new OOFCFEKMMNH
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			AKNKPAIBMKE = CHHACEOEBDO,
			HBHHOAOCLJI = CONEILLICCH,
			JCOIOJHDAJM = JCECOLIPJCB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public LMCGALJOELI CICEBFHFLHA(uint BBADBPKMNDA, uint CHHACEOEBDO, int LLHOLOLDGHL)
	{
		if (!OPLKJFEEHIN.TryGetValue(BBADBPKMNDA, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(CHHACEOEBDO, out var value2))
		{
			return null;
		}
		int num = LLHOLOLDGHL - 1;
		if (num < 0 || num >= value2.Length)
		{
			return null;
		}
		return value2[num];
	}

	public void ONABOELMJHO()
	{
		uint num = KENOIEPMJFP();
		if (num == 0)
		{
			LoggerHelper.Info("[EndlessTower] 未找到开放中的活动id");
		}
		else
		{
			CDBCDEGKCPF(num);
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!ONEJMEOFALM(BBADBPKMNDA))
		{
			return 0u;
		}
		uint num = PBBNFIHKLKC(BBADBPKMNDA);
		uint num2 = FEHPEEEEAPN(BBADBPKMNDA);
		uint num3 = MKBJBKLBODP(BBADBPKMNDA);
		return num + num2 + num3;
	}

	public uint AIIMGCIPBAI(uint BBADBPKMNDA)
	{
		if (BBADBPKMNDA == 0)
		{
			return 0u;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = dataById.BIHHIMKLKGC.KBPCOLMMOPB();
		if (num == 0)
		{
			return 0u;
		}
		uint num2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num)?.KGGMGNODPBD ?? 0;
		GKPLEFLJOBL dataById2 = LKPKEOCIFAI.KBGCFGEGLBI.GetDataById(num2);
		if (dataById2 == null)
		{
			return 0u;
		}
		long num3 = dataById.PJGLDKEOBNI;
		uint num4 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num4 < num3)
		{
			return 0u;
		}
		long num5 = num4 - num3;
		uint num6 = 0u;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(item);
			if (dataById3.AONOBFFFPFK <= num5)
			{
				num6 = Math.Max(num6, dataById3.INBEPFFJIJG);
			}
		}
		return num6;
	}

	public uint FEHPEEEEAPN(uint BBADBPKMNDA)
	{
		if (!JICMEOJKLNA(BBADBPKMNDA))
		{
			return 0u;
		}
		return 1u;
	}

	public uint KENOIEPMJFP()
	{
		IONLBPFBHCB iONLBPFBHCB = null;
		if (LNELHJPOFHG != 0)
		{
			iONLBPFBHCB = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(LNELHJPOFHG);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= iONLBPFBHCB.PJGLDKEOBNI && num <= iONLBPFBHCB.DPNEGCDHJHI)
			{
				return LNELHJPOFHG;
			}
			LNELHJPOFHG = 0u;
		}
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			iONLBPFBHCB = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (iONLBPFBHCB != null && iONLBPFBHCB.PAPJDGEPNMB == 43)
			{
				LNELHJPOFHG = item.BJHIGAPDGBP;
				break;
			}
		}
		return LNELHJPOFHG;
	}

	public static void DDDGNKAMJLN(uint JDOAEINPJFL, uint PAPJDGEPNMB)
	{
		Singleton<AGGGDPHMFMI>.Instance.GLNABPFIKNG(JDOAEINPJFL, PAPJDGEPNMB);
	}

	private bool EADLIJABGKJ(uint CHHACEOEBDO)
	{
		if (KGLPJNJIMLO.TryGetValue(CHHACEOEBDO, out var value))
		{
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > value + 60;
		}
		return true;
	}

	public void DLCFFDLCEIL(IAIBNKHGACJ IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.BEHFOALMCCP != null)
		{
			if (!ANMFMCBLBLL.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
			{
				ANMFMCBLBLL.Add(IHIJNGMLPPK.KPHCPDGPJBC, new HKHKOJCANEC());
			}
			HKHKOJCANEC hKHKOJCANEC = ANMFMCBLBLL.get_Item(IHIJNGMLPPK.KPHCPDGPJBC);
			hKHKOJCANEC.JHKAPJMIBFK = IHIJNGMLPPK.BEHFOALMCCP.JFFIKMHLGPB;
			hKHKOJCANEC.BDCJPCCFAEL = ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK != 0) ? ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK + 4) / 5 * 5) : 0u);
			hKHKOJCANEC.HIMCENGDGKE = IHIJNGMLPPK.BEHFOALMCCP.AKNKPAIBMKE;
			hKHKOJCANEC.NAEJIDJEDKH = IHIJNGMLPPK.BEHFOALMCCP.NAEJIDJEDKH;
			hKHKOJCANEC.EECKKCDCPIO = IHIJNGMLPPK.BEHFOALMCCP.JLLBCAKPNIM;
			hKHKOJCANEC.AKNNLIABCEH = IHIJNGMLPPK.BEHFOALMCCP.EBHPKGAKJLB;
		}
	}

	public uint EEBOBBCFABK(uint BBADBPKMNDA)
	{
		HMGNKIMGGFL hMGNKIMGGFL = FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null)
		{
			return 0u;
		}
		if (hMGNKIMGGFL.FOONLJNCPFB == 0)
		{
			uint num = BDGIBBCAFHH();
			CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
			if (dataById == null)
			{
				return 0u;
			}
			GKPLEFLJOBL dataById2 = LKPKEOCIFAI.KBGCFGEGLBI.GetDataById(dataById.KGGMGNODPBD);
			if (dataById2?.BJHIGAPDGBP != null && dataById2.BJHIGAPDGBP.Count > 0)
			{
				return dataById2.BJHIGAPDGBP[0];
			}
			return 0u;
		}
		return hMGNKIMGGFL.FOONLJNCPFB + 1;
	}

	public static bool KFIKNGHEECH(GMJECEOKGCM CNIAKPFKFJF, out Color DEMILDDLMBN)
	{
		switch (CNIAKPFKFJF)
		{
		case GMJECEOKGCM.Easy:
			return ColorUtility.TryParseHtmlString("#1AF0CB", out DEMILDDLMBN);
		case GMJECEOKGCM.Medium:
			return ColorUtility.TryParseHtmlString("#FFF100", out DEMILDDLMBN);
		case GMJECEOKGCM.Hard:
			return ColorUtility.TryParseHtmlString("#E60222", out DEMILDDLMBN);
		default:
			DEMILDDLMBN = Color.white;
			return false;
		}
	}

	public static uint BPCACCFGHPH(uint JDOAEINPJFL)
	{
		return (uint)Singleton<AGGGDPHMFMI>.Instance.OEAEJKBDHMH(JDOAEINPJFL);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FFEFAJANJNP>(AFKDMDMGOAJ.MsgScEventEndlessTowerInfo, GNOJLMKMLBF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FJAALLCDJOJ>(AFKDMDMGOAJ.MsgScEventEndlessTowerHistoryInfo, OAIDNBMMPAF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBMKIDBJIPP>(AFKDMDMGOAJ.MsgScEventEndlessTowerRefresh, OLCOANAEKNG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HKKODJEFNGN>(AFKDMDMGOAJ.MsgScEventEndlessTowerTaskTargetClaim, DMGJLGKCBJI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JDDAPEKKOFH>(AFKDMDMGOAJ.MsgScEventEndlessTowerBatchBuyChallengeCount, JBCCNEOHLAM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JBKJKNJLFNC>(AFKDMDMGOAJ.MsgScEventEndlessTowerDailyRefresh, GLKCHLMHGAI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GONOKNHJECH>(AFKDMDMGOAJ.MsgScEventEndlessTowerMyRank, FOKFIFEJJLB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KAPBOFIHHBN>(AFKDMDMGOAJ.MsgScEventEndlessTowerRank, HPCECPJCKNE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IAIBNKHGACJ>(AFKDMDMGOAJ.MsgScEventEndlessTowerRankGlobal, DLCFFDLCEIL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NLIADFJFONF>(AFKDMDMGOAJ.MsgScEventEndlessTowerBriefRefresh, GFAGGNDIFOM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CHCMMJLKBON>(AFKDMDMGOAJ.MsgScEventEndlessTowerLayerFirstPassInfo, IOAMKAJOKNG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AFBNLMLOALC>(AFKDMDMGOAJ.MsgScEventEndlessTowerQuestLayerFirstPassInfo, GHGAJMJHPDC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, DDMCMABGFLE);
	}

	public void DDFPHIHBBLJ(HashSet<uint> MJBCLIGOCKL)
	{
		foreach (uint item in MJBCLIGOCKL)
		{
			DDFPHIHBBLJ(item);
		}
	}

	public void EJIANHIPGMO()
	{
		BALKOFJEIDD = 0u;
	}

	public void GNJGFEABDLN(uint IHCHOJFOAAJ, HashSet<uint> EGEPAPIPAOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AJKHCNEINDC aJKHCNEINDC = new AJKHCNEINDC
		{
			KPHCPDGPJBC = IHCHOJFOAAJ
		};
		foreach (uint item in EGEPAPIPAOE)
		{
			uint key = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(item);
			if (!aJKHCNEINDC.IFNNPHMHHLF.ContainsKey(key))
			{
				aJKHCNEINDC.IFNNPHMHHLF.Add(key, 1u);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aJKHCNEINDC, JJKNCOLEFOO);
	}

	public static Sprite EKOPNJOADMD(GMJECEOKGCM CNIAKPFKFJF, FMHAFFADOIH DEALDJDLFNI)
	{
		if (!JMFBGKIGOKA.TryGetValue(CNIAKPFKFJF, out var value))
		{
			LoggerHelper.Info($"[EndlessTower] ({CNIAKPFKFJF}) NOT found in _SpriteMap");
			return null;
		}
		if (!value.TryGetValue(DEALDJDLFNI, out var value2))
		{
			LoggerHelper.Info($"[EndlessTower] ({DEALDJDLFNI}) NOT found in spritePathMap of ({CNIAKPFKFJF})");
			return null;
		}
		return APCFNMEIDEM.JKJJINICGJN(value2);
	}

	public uint DJHFLPMBLCJ()
	{
		return BALKOFJEIDD;
	}

	public string EHBINNCAIAK()
	{
		uint num = BDGIBBCAFHH();
		if (num == 0)
		{
			return string.Empty;
		}
		return LKPKEOCIFAI.OICNMJGBONB.GetDataById(num)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
	}

	public void GLKCHLMHGAI(JBKJKNJLFNC IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.ILFMAOACBAK != null)
		{
			CJINCADIHMO.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.ILFMAOACBAK);
			ENHABGDGHLF.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.AGCOHFGBFEL);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/EndlessTower");
			Singleton<MessageSystemEx>.Instance.SendMessage(42052u);
		}
	}

	public static uint AFIOFMDLEAJ(uint JDOAEINPJFL, uint OIALAHJEHLH, uint LLHOLOLDGHL)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDOAEINPJFL);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return 0u;
		}
		FHOHOJKMEFJ dataById3 = LKPKEOCIFAI.EPBCHONFIMG.GetDataById(dataById2.EDMGAFIHKND);
		if (dataById3 == null)
		{
			return 0u;
		}
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			HBNPBKKNGHC dataById4 = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(item);
			if (dataById4 != null && dataById4.AHLAFIEFBED == OIALAHJEHLH)
			{
				if (dataById4.AHLAFIEFBED == 1 && NBIAFDMHEBB(dataById4, LLHOLOLDGHL))
				{
					return item;
				}
				if (dataById4.AHLAFIEFBED == 2 && HMLGGJFHMBM(dataById4, LLHOLOLDGHL))
				{
					return item;
				}
			}
		}
		return 0u;
	}

	public void MGGJMCCDJFH(HashSet<uint> MJBCLIGOCKL)
	{
		foreach (uint item in MJBCLIGOCKL)
		{
			MGGJMCCDJFH(item);
		}
	}

	private void GOLPBABKKKM(uint JDOAEINPJFL, Action<object> JJKNCOLEFOO)
	{
		string text = PAOFEICDEED();
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			JObject jObject = new JObject();
			jObject.set_Item("game_token", (JToken)MALBFOGMGEN());
			jObject.set_Item("id", (JToken)JDOAEINPJFL);
			GameRootTypeClass.GetInstance().StartCoroutineSys(HGANEBDMHDF(text, jObject, JJKNCOLEFOO));
		}
	}

	public uint EJOGNHNMEDB(uint BBADBPKMNDA)
	{
		if (BBADBPKMNDA == 0)
		{
			return 0u;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		uint key = dataById.BIHHIMKLKGC.KBPCOLMMOPB();
		PEAMIIGMKHG.TryGetValue(key, out var value);
		return value;
	}

	public override void HIEEPMPIBJD()
	{
		DOPAKDKACLK();
		LEBHEPFBBJC();
	}

	public void EMEODMBMCJI(uint JDOAEINPJFL)
	{
		DHNEOCMJGFA CS_0024_003C_003E8__locals6 = new DHNEOCMJGFA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.actId = JDOAEINPJFL;
		if (!KBEBLHEANKM.LHPJEEKKJCE())
		{
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - LPMPFIIMOEI <= 5)
		{
			return;
		}
		LPMPFIIMOEI = num;
		GOLPBABKKKM(CS_0024_003C_003E8__locals6.actId, (object jsonObj) =>
		{
			LoggerHelper.Info($">>endless tower global rank:[{jsonObj}]");
			try
			{
				if (!(jsonObj is string text))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				LoggerHelper.Info("[RtEvt] json acquired, raw:" + text);
				JsonData jsonData = JsonMapper.ToObject(text);
				JsonData jsonData2 = jsonData.get_Item("Code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
				}
				else
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.BHEIJAMOIPB.set_Item(CS_0024_003C_003E8__locals6.actId, CS_0024_003C_003E8__locals6._003C_003E4__this.DGALCNJLAJB(jsonData.get_Item("data"), "list"));
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		});
	}

	public bool CBFOOEMCFPF(uint BBADBPKMNDA)
	{
		if (!CJINCADIHMO.ContainsKey(BBADBPKMNDA) || CJINCADIHMO.get_Item(BBADBPKMNDA) == null)
		{
			return false;
		}
		HMGNKIMGGFL hMGNKIMGGFL = CJINCADIHMO.get_Item(BBADBPKMNDA);
		if (hMGNKIMGGFL.PHLDJPJEFPJ == null || hMGNKIMGGFL.PHLDJPJEFPJ.PFHOELLBLBF.Count == 0)
		{
			return true;
		}
		bool result = true;
		foreach (KeyValuePair<uint, HMGNKIMGGFL.EKFBCCKKNHJ.OGBGJMDNONA> item in hMGNKIMGGFL.PHLDJPJEFPJ.PFHOELLBLBF)
		{
			if (item.Value.CEBIILFIKEG != 0)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private static bool HMLGGJFHMBM(HBNPBKKNGHC KJLDMPIDMEC, uint LLHOLOLDGHL)
	{
		HBNPBKKNGHC dataById = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(KJLDMPIDMEC.BJHIGAPDGBP - 1);
		uint num = 0u;
		if (dataById != null && dataById.AHLAFIEFBED == 2 && dataById.IHGMJOAKGED.Count > 0)
		{
			num = dataById.IHGMJOAKGED[0];
		}
		if (LLHOLOLDGHL <= KJLDMPIDMEC.IHGMJOAKGED[0])
		{
			return LLHOLOLDGHL > num;
		}
		return false;
	}

	public static int BECPLPIDOFF(uint GLMHFKJLMDP, uint BBADBPKMNDA)
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		uint num2 = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(num);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0;
		}
		uint num3 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num3);
		if (dataById2 == null)
		{
			return 0;
		}
		uint num4 = dataById2.MKEKHEKLGHP;
		PPJAGEJCPIF dataById3 = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(num3);
		if (dataById3 == null)
		{
			return (int)num4;
		}
		bool flag = false;
		foreach (uint item in dataById3.IDHGHNBOIFI)
		{
			if ((item == num || item == num2) && HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.EventEndlessTower))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return (int)num4;
		}
		return (int)(num4 + dataById3.OMNHFFMDFHJ);
	}

	private static bool NBIAFDMHEBB(HBNPBKKNGHC KJLDMPIDMEC, uint LLHOLOLDGHL)
	{
		if (KJLDMPIDMEC.IHGMJOAKGED.Count > 1 && LLHOLOLDGHL >= KJLDMPIDMEC.IHGMJOAKGED[0])
		{
			return LLHOLOLDGHL <= KJLDMPIDMEC.IHGMJOAKGED[1];
		}
		return false;
	}

	public static bool PNKLPIEPNPL(GMJECEOKGCM CNIAKPFKFJF, out Color DEMILDDLMBN)
	{
		switch (CNIAKPFKFJF)
		{
		case GMJECEOKGCM.Easy:
			return ColorUtility.TryParseHtmlString("#00ffcb", out DEMILDDLMBN);
		case GMJECEOKGCM.Medium:
			return ColorUtility.TryParseHtmlString("#EDDC20", out DEMILDDLMBN);
		case GMJECEOKGCM.Hard:
			return ColorUtility.TryParseHtmlString("#e0021e", out DEMILDDLMBN);
		default:
			DEMILDDLMBN = Color.white;
			return false;
		}
	}

	[IteratorStateMachine(typeof(AEJKLPNPNIO))]
	private IEnumerator HGANEBDMHDF(string FMBBPDFFBOA, JObject HCDCICCMMJF, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AEJKLPNPNIO(0)
		{
			url = FMBBPDFFBOA,
			jData = HCDCICCMMJF,
			callback = JJKNCOLEFOO
		};
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FFEFAJANJNP>(AFKDMDMGOAJ.MsgScEventEndlessTowerInfo, GNOJLMKMLBF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FJAALLCDJOJ>(AFKDMDMGOAJ.MsgScEventEndlessTowerHistoryInfo, OAIDNBMMPAF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBMKIDBJIPP>(AFKDMDMGOAJ.MsgScEventEndlessTowerRefresh, OLCOANAEKNG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HKKODJEFNGN>(AFKDMDMGOAJ.MsgScEventEndlessTowerTaskTargetClaim, DMGJLGKCBJI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JDDAPEKKOFH>(AFKDMDMGOAJ.MsgScEventEndlessTowerBatchBuyChallengeCount, JBCCNEOHLAM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JBKJKNJLFNC>(AFKDMDMGOAJ.MsgScEventEndlessTowerDailyRefresh, GLKCHLMHGAI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GONOKNHJECH>(AFKDMDMGOAJ.MsgScEventEndlessTowerMyRank, FOKFIFEJJLB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAPBOFIHHBN>(AFKDMDMGOAJ.MsgScEventEndlessTowerRank, HPCECPJCKNE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IAIBNKHGACJ>(AFKDMDMGOAJ.MsgScEventEndlessTowerRankGlobal, DLCFFDLCEIL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NLIADFJFONF>(AFKDMDMGOAJ.MsgScEventEndlessTowerBriefRefresh, GFAGGNDIFOM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CHCMMJLKBON>(AFKDMDMGOAJ.MsgScEventEndlessTowerLayerFirstPassInfo, IOAMKAJOKNG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AFBNLMLOALC>(AFKDMDMGOAJ.MsgScEventEndlessTowerQuestLayerFirstPassInfo, GHGAJMJHPDC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, DDMCMABGFLE);
	}

	public uint IHGDLIEPEHN()
	{
		return LMJHIOFGGEC;
	}

	public void CDBCDEGKCPF(uint BBADBPKMNDA)
	{
		if (ONEJMEOFALM(BBADBPKMNDA))
		{
			OIIOOCMHDAO.AMFGFCBLEDG(6u, BBADBPKMNDA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerMainPanel, BBADBPKMNDA);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerRankPanel, BBADBPKMNDA);
		}
	}

	public static bool OADKOHBGDPE(uint GLMHFKJLMDP, uint BBADBPKMNDA)
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		uint num2 = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(num);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		uint num3 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		PPJAGEJCPIF dataById2 = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(num3);
		if (dataById2 == null)
		{
			return false;
		}
		bool result = false;
		foreach (uint item in dataById2.IDHGHNBOIFI)
		{
			if ((item == num || item == num2) && HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.EventEndlessTower))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void GNOJLMKMLBF(FFEFAJANJNP IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.ILFMAOACBAK != null)
		{
			CJINCADIHMO.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.ILFMAOACBAK);
			ENHABGDGHLF.set_Item(IHIJNGMLPPK.ILFMAOACBAK.KPHCPDGPJBC, IHIJNGMLPPK.AGCOHFGBFEL);
			Singleton<MessageSystemEx>.Instance.SendMessage(42250u, this);
		}
	}

	private bool ICHNIJDGJKH(uint CHHACEOEBDO, uint CONEILLICCH, uint JCECOLIPJCB)
	{
		if (AAGOFPCNGBD.TryGetValue($"{CHHACEOEBDO}_{CONEILLICCH}_{JCECOLIPJCB}", out var value))
		{
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > value + 60;
		}
		return true;
	}

	public HMGNKIMGGFL FEDCHJEMBIF(uint IHCHOJFOAAJ)
	{
		if (CJINCADIHMO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		LoggerHelper.Error($"GetEventEndlessTowerData failed, id: {IHCHOJFOAAJ}");
		return null;
	}

	public string MALBFOGMGEN()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	public static string AACBELDIEIP(string OFFJPDGKNDL)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(OFFJPDGKNDL))
		{
			return string.Empty;
		}
		return OFFJPDGKNDL.ToLower() switch
		{
			"us" => "NA", 
			"jp" => "JP", 
			"kr" => "KR", 
			"intl" => "GL", 
			"tw" => "AS", 
			"vn" => "VT", 
			_ => string.Empty, 
		};
	}

	public void GPAMHOCGJKH(uint BBADBPKMNDA)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (LIBDKJANGHH == 0)
		{
			LIBDKJANGHH = num;
		}
		if (num <= LIBDKJANGHH)
		{
			return;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num2 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num2);
		if (dataById2 == null)
		{
			return;
		}
		uint num3 = 86400u;
		uint num4 = (uint)(int)dataById.INGKKACELNO + dataById2.LBPJKPPNHCF * num3;
		if (LIBDKJANGHH < dataById.ONICPOLHFEP && num >= dataById.ONICPOLHFEP)
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(597037), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/EndlessTower");
		}
		else if (LIBDKJANGHH < num4 && num >= num4)
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(597035), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/EndlessTower");
		}
		LIBDKJANGHH = num;
	}

	public uint ODDFMJMCLMK(uint IHCHOJFOAAJ)
	{
		if (ENHABGDGHLF.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		LoggerHelper.Error($"GetEventEndlessTowerServerProgress failed, id: {IHCHOJFOAAJ}");
		return 0u;
	}

	public void MFPPEPOBNFP(uint CHHACEOEBDO, bool BAPMBEOFPLN = false)
	{
		KGLPJNJIMLO.set_Item(CHHACEOEBDO, (!BAPMBEOFPLN) ? DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() : 0u);
	}

	public List<MDFLMKNINIG> CDIJICAELAK(uint JDOAEINPJFL)
	{
		if (BHEIJAMOIPB.TryGetValue(JDOAEINPJFL, out var value))
		{
			return value;
		}
		return null;
	}

	public uint OFAKLLKGLGI(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = dataById.BIHHIMKLKGC.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return 0u;
		}
		return (uint)(int)dataById.PJGLDKEOBNI + dataById2.PBCLAAODMFO * 86400;
	}

	public static uint ODFOFKJPGMC(uint EMOAEIIAJCD)
	{
		return LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD)?.INBEPFFJIJG ?? 0;
	}

	public void HPCECPJCKNE(KAPBOFIHHBN IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.BEHFOALMCCP != null)
		{
			if (!DNGCPIPGAJN.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
			{
				DNGCPIPGAJN.Add(IHIJNGMLPPK.KPHCPDGPJBC, new HKHKOJCANEC());
			}
			HKHKOJCANEC hKHKOJCANEC = DNGCPIPGAJN.get_Item(IHIJNGMLPPK.KPHCPDGPJBC);
			hKHKOJCANEC.JHKAPJMIBFK = IHIJNGMLPPK.BEHFOALMCCP.JFFIKMHLGPB;
			hKHKOJCANEC.BDCJPCCFAEL = ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK != 0) ? ((IHIJNGMLPPK.BEHFOALMCCP.KCNAICPPABK + 4) / 5 * 5) : 0u);
			hKHKOJCANEC.HIMCENGDGKE = IHIJNGMLPPK.BEHFOALMCCP.AKNKPAIBMKE;
			hKHKOJCANEC.NAEJIDJEDKH = IHIJNGMLPPK.BEHFOALMCCP.NAEJIDJEDKH;
			hKHKOJCANEC.EECKKCDCPIO = IHIJNGMLPPK.BEHFOALMCCP.JLLBCAKPNIM;
			hKHKOJCANEC.AKNNLIABCEH = IHIJNGMLPPK.BEHFOALMCCP.EBHPKGAKJLB;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(42053u, IHIJNGMLPPK);
	}

	public static void OCAFBBJOCCJ(uint JDOAEINPJFL, uint LLHOLOLDGHL)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"EndlessTower{JDOAEINPJFL}PreciseRank", (int)LLHOLOLDGHL);
	}

	private List<MDFLMKNINIG> DGALCNJLAJB(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		List<MDFLMKNINIG> list = new List<MDFLMKNINIG>();
		if (OFOKKEIHPNI == null)
		{
			return list;
		}
		if (!OFOKKEIHPNI.Contains(JJHIEGJDPCP))
		{
			return list;
		}
		JsonData jsonData = OFOKKEIHPNI.get_Item(JJHIEGJDPCP);
		if (jsonData.GetJsonType() != JsonType.Array)
		{
			return list;
		}
		foreach (JsonData item2 in (IEnumerable)jsonData)
		{
			MDFLMKNINIG item = new MDFLMKNINIG
			{
				IILPPJKCLIO = (uint)BFGFCHIFGPM(item2, "rank"),
				EEKPIJAHOFK = BFGFCHIFGPM(item2, "uid"),
				HIMCENGDGKE = (uint)BFGFCHIFGPM(item2, "major"),
				NAEJIDJEDKH = (uint)BFGFCHIFGPM(item2, "minor"),
				MJIMGKGBCKN = (uint)BFGFCHIFGPM(item2, "zone"),
				CBLHHMLLKCE = (uint)BFGFCHIFGPM(item2, "level"),
				MOLMKCBPIAH = CAHDGGMMDKF(item2, "nickname"),
				FJFJHNBDGDA = (uint)BFGFCHIFGPM(item2, "avatar"),
				JINPGLHPHIN = (uint)BFGFCHIFGPM(item2, "head_frame_id"),
				FNECFFMCLPM = (uint)BFGFCHIFGPM(item2, "sex")
			};
			list.Add(item);
		}
		return list;
	}

	public string PAOFEICDEED()
	{
		return ClientConfig.GetPlatformUrl("endless_tower_rank_url");
	}

	public void DDFPHIHBBLJ(uint GLMHFKJLMDP)
	{
		NMJKBNJDCGH(GLMHFKJLMDP);
		KMCOAHDIDAM.Remove(GLMHFKJLMDP);
	}

	public void CDENPFPBHJA(uint BBADBPKMNDA, uint INBEPFFJIJG)
	{
		if (LHODEFPHIJJ.TryGetValue(BBADBPKMNDA, out var value) && value.TryGetValue(INBEPFFJIJG, out var value2))
		{
			for (int i = 0; i < value2.Length; i++)
			{
				value2[i] = null;
			}
		}
	}

	public static uint IPLANKDBMEE(uint JDOAEINPJFL)
	{
		return (uint)PGCDLFJOLEL.OOCOIBFDPPE($"EndlessTower{JDOAEINPJFL}PercentRank", 0);
	}

	public void MGGJMCCDJFH(uint GLMHFKJLMDP)
	{
		KKCFKBEOCKB CS_0024_003C_003E8__locals7 = new KKCFKBEOCKB();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.gunId = GLMHFKJLMDP;
		KMCOAHDIDAM.Add(CS_0024_003C_003E8__locals7.gunId);
		NMJKBNJDCGH(CS_0024_003C_003E8__locals7.gunId);
		BANJGDMLCNO.set_Item(CS_0024_003C_003E8__locals7.gunId, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.DDFPHIHBBLJ(CS_0024_003C_003E8__locals7.gunId);
		}));
	}

	public void GHGAJMJHPDC(AFBNLMLOALC IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK?.LBPOADKAFHA == null)
		{
			return;
		}
		uint key = IHIJNGMLPPK.KPHCPDGPJBC;
		if (!OPLKJFEEHIN.TryGetValue(key, out var value))
		{
			value = new Dictionary<uint, LMCGALJOELI[]>();
			OPLKJFEEHIN.set_Item(key, value);
		}
		if (!value.TryGetValue(IHIJNGMLPPK.AKNKPAIBMKE, out var value2))
		{
			value2 = new LMCGALJOELI[LKPKEOCIFAI.DPKOBDGJDNB.MGOOPEMIPCH];
			value.set_Item(IHIJNGMLPPK.AKNKPAIBMKE, value2);
		}
		foreach (LMCGALJOELI item in IHIJNGMLPPK.LBPOADKAFHA)
		{
			value2[item.IILPPJKCLIO - 1] = item;
		}
		NGLFLFBDGDD = IHIJNGMLPPK.CBCONHANHBF;
		Singleton<MessageSystemEx>.Instance.SendMessage(42253u, this, IHIJNGMLPPK);
	}

	public void DCNOMLKMOCC(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AOBFBPMBBJM dKMPBDOFJNA = new AOBFBPMBBJM();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private static void HBLOBPAKOPM()
	{
		BHHFMMEDAMM = new Dictionary<uint, Dictionary<uint, uint>>();
		MOCFPALFGPH = new Dictionary<uint, uint>();
		LKPKEOCIFAI.OGLFOEJHFBN.ForcePreLoadAll();
		foreach (OLHHEFFNOKP item in LKPKEOCIFAI.OGLFOEJHFBN.GetList())
		{
			if (item != null && item.KGGMGNODPBD != 0)
			{
				uint key = item.KGGMGNODPBD;
				if (!BHHFMMEDAMM.TryGetValue(key, out var value))
				{
					value = new Dictionary<uint, uint>();
					BHHFMMEDAMM.Add(key, value);
					MOCFPALFGPH.set_Item(key, 0u);
				}
				if (!value.ContainsKey(item.INBEPFFJIJG))
				{
					value.Add(item.INBEPFFJIJG, item.IHCHOJFOAAJ);
					MOCFPALFGPH.set_Item(key, Math.Max(MOCFPALFGPH.get_Item(key), item.INBEPFFJIJG));
				}
			}
		}
	}

	public void DOPAKDKACLK()
	{
		LNELHJPOFHG = 0u;
	}

	public uint MKBJBKLBODP(uint BBADBPKMNDA)
	{
		uint num = BPCACCFGHPH(BBADBPKMNDA);
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (FEDCHJEMBIF(BBADBPKMNDA) != null)
		{
			uint num3 = EEBOBBCFABK(BBADBPKMNDA);
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
			if (dataById == null)
			{
				return 0u;
			}
			uint num4 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
			if (LKPKEOCIFAI.OICNMJGBONB.GetDataById(num4) == null)
			{
				return 0u;
			}
			OLHHEFFNOKP dataById2 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num3);
			if (dataById2 == null)
			{
				return 0u;
			}
			long num5 = OIDKLDBLBPD(BBADBPKMNDA, dataById2.DLNMMODBIIJ);
			if (num < num5 && num2 >= num5)
			{
				return 1u;
			}
		}
		return 0u;
	}

	public int FGAMJPIOHFI(uint GLMHFKJLMDP, uint BBADBPKMNDA, bool DGDIOIPNKNE = false)
	{
		if (!CJINCADIHMO.ContainsKey(BBADBPKMNDA) || CJINCADIHMO.get_Item(BBADBPKMNDA) == null)
		{
			return 0;
		}
		HMGNKIMGGFL hMGNKIMGGFL = CJINCADIHMO.get_Item(BBADBPKMNDA);
		if (hMGNKIMGGFL.PHLDJPJEFPJ == null)
		{
			hMGNKIMGGFL.PHLDJPJEFPJ = new HMGNKIMGGFL.EKFBCCKKNHJ.BNJHKJCNPPI();
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		int num2 = BECPLPIDOFF(num, BBADBPKMNDA);
		if (hMGNKIMGGFL.PHLDJPJEFPJ.PFHOELLBLBF.ContainsKey(num))
		{
			HMGNKIMGGFL.EKFBCCKKNHJ.OGBGJMDNONA oGBGJMDNONA = hMGNKIMGGFL.PHLDJPJEFPJ.PFHOELLBLBF[num];
			if (oGBGJMDNONA != null)
			{
				num2 -= (int)oGBGJMDNONA.CEBIILFIKEG;
				if (!DGDIOIPNKNE)
				{
					num2 += (int)oGBGJMDNONA.HBDAGFPJBFF;
				}
			}
		}
		if (num2 <= 0)
		{
			return 0;
		}
		return num2;
	}

	private void DDMCMABGFLE(PCOILLAMMGA FJIJPJEHALB)
	{
		BALKOFJEIDD = Math.Max(BALKOFJEIDD, FJIJPJEHALB?.NAEJIDJEDKH ?? 0);
		Singleton<MessageSystemEx>.Instance.SendMessage(42254u, null, BALKOFJEIDD);
	}
}
