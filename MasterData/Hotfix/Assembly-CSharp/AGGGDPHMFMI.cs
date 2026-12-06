using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class AGGGDPHMFMI : Singleton<AGGGDPHMFMI>
{
	[CompilerGenerated]
	private sealed class BANIKFEAFOK
	{
		public AGGGDPHMFMI _003C_003E4__this;

		public bool needTomorrowRefresh;

		internal void DJKPFEDKLHM(object o)
		{
			_003C_003E4__this.DKMMIGFOINO = null;
			if (needTomorrowRefresh)
			{
				_003C_003E4__this.PLHFJANIKPL();
			}
			else
			{
				_003C_003E4__this.KIKMDEMJPLI(HDHHDNACNBA: true);
			}
		}

		public BANIKFEAFOK()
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
	private sealed class CMJNIDBPCOK
	{
		public AGGGDPHMFMI _003C_003E4__this;

		public bool syncLocal;

		internal void NHPMOPGCOMM(string jsonStr)
		{
			if (jsonStr == null)
			{
				return;
			}
			try
			{
				JsonData jsonData = JsonMapper.ToObject(jsonStr);
				JsonData jsonData2 = jsonData.get_Item("Code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("[BPTeam] H5 返回非0 Code: " + jsonStr);
					return;
				}
				int num = jsonData.get_Item("data").get_Item("party_status").Int;
				int num2 = jsonData.get_Item("data").get_Item("active_status").Int;
				long aOJNGCDLOPL = jsonData.get_Item("data").get_Item("status_last_update_time").Long;
				_003C_003E4__this.LEMCNFHCOEH = num == 1;
				_003C_003E4__this.JGHGHENEFBM = num2 == 1;
				_003C_003E4__this.AOJNGCDLOPL = aOJNGCDLOPL;
				_003C_003E4__this.NJMHMIIEFHG = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(42303u, null);
				if (syncLocal)
				{
					_003C_003E4__this.JAELJEKGDDP();
				}
				_003C_003E4__this.GJDHCJDGABH(NKBNNLJBDCN.BPTeam);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[BPTeam] H5 数据解析失败 [{jsonStr}] {arg}");
			}
		}

		public CMJNIDBPCOK()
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
	private sealed class AMKJCAJADJL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public JObject jData;

		public Action<string> callback;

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
				/*Error near IL_0002: Unknown opcode: 0xCB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCB*/;
			}
		}

		[DebuggerHidden]
		public AMKJCAJADJL(int _003C_003E1__state)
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
				if (string.IsNullOrEmpty(url))
				{
					LoggerHelper.Error("[BPTeam] H5 url 为空");
					return false;
				}
				string text = jData.ToString(Formatting.None);
				LoggerHelper.Info("[BPTeam] H5 url: " + url + " para: " + text);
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
				LoggerHelper.Error("[BPTeam] H5 请求失败 " + _003Cwww_003E5__2.error);
				_003Cwww_003E5__2.Dispose();
				return false;
			}
			string text2 = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			LoggerHelper.Info(">> [BPTeam] H5 请求已发送 >>>");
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

	private Dictionary<uint, ABODIJCIPCF> FLDDIHDMHEE = new Dictionary<uint, ABODIJCIPCF>(20);

	private Dictionary<uint, ABODIJCIPCF> AHNDCEOILGJ = new Dictionary<uint, ABODIJCIPCF>(20);

	private List<ABODIJCIPCF> IFMCKAEJAAJ = new List<ABODIJCIPCF>(20);

	private HashSet<NDDJIBALIAH> OALAPNKOPEA = new HashSet<NDDJIBALIAH>();

	private Dictionary<uint, NDDJIBALIAH> NEJFDHHMKPF = new Dictionary<uint, NDDJIBALIAH>(20);

	private readonly Dictionary<uint, NDNNJNFBIOM> HGEAIBLIPJP = new Dictionary<uint, NDNNJNFBIOM>(20);

	public const int PIJPHLBHCNI = 0;

	public const int JBMPFLAJBKF = 1;

	public const int NFPOEJJGENI = 2;

	private AJKNCHEJGEA DKMMIGFOINO;

	private AJKNCHEJGEA JPPDNFEBNAB;

	private AJKNCHEJGEA DAHEKPAEJIC;

	public RepeatedField<uint> JJHDGILECMH;

	private List<int> JIHPAHIMDMC = new List<int>();

	private HashSet<uint> GOLLKHAFLKM = new HashSet<uint>();

	private const uint NHNKMBPDIMJ = 5u;

	public HPGFGHDACOG MCHJIMPCOEK;

	private const string DBCKGBGOHLK = "mica_h5_duo_bp_api_url";

	private bool LEMCNFHCOEH;

	private bool JGHGHENEFBM;

	private long AOJNGCDLOPL;

	private bool NJMHMIIEFHG;

	private bool IJINLIGNOGP;

	private AJKNCHEJGEA OOAENPDIHLN;

	public bool FFAKDLIJIMO => LEMCNFHCOEH;

	public bool JBNOKKLAKGD => JGHGHENEFBM;

	public long FDOPKGELEDJ => AOJNGCDLOPL;

	public bool GMIOIHFKOLO(uint BBADBPKMNDA, uint HFBHECCHPEO)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.BLAJJHJCIAG != null)
		{
			return JDHHNMBCNJM(value.BLAJJHJCIAG.NAIGMAKKKDG, HFBHECCHPEO);
		}
		return false;
	}

	public List<ABODIJCIPCF> LMACIOENOHB(int LCHEENAAGGA)
	{
		List<ABODIJCIPCF> list = MGPFDIJGPCG();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			uint num2 = list.get_Item(num).BJHIGAPDGBP;
			if (LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num2).NDDMKBJGGBJ != LCHEENAAGGA)
			{
				list.RemoveAt(num);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void CDAILPGFNCP(object BPHHALPPCME)
	{
		EGMGMDELJJN();
		FGIDAKKNNOA();
	}

	public void BNAMMDPDIOP(uint BBADBPKMNDA, uint GLGHKGNINCF)
	{
		if (BBADBPKMNDA != 0 && GLGHKGNINCF != 0 && !KKMCNBDHGBJ(BBADBPKMNDA, GLGHKGNINCF))
		{
			NDNNJNFBIOM nDNNJNFBIOM = LGGDGOOGPPJ(BBADBPKMNDA);
			if (nDNNJNFBIOM.KOEODCJFJFN == null)
			{
				nDNNJNFBIOM.KOEODCJFJFN = new PFBMJKKPOLK();
			}
			nDNNJNFBIOM.KOEODCJFJFN.EJMGLGCOBCN.Add(GLGHKGNINCF);
			NDNNJNFBIOM nDNNJNFBIOM2 = new NDNNJNFBIOM();
			nDNNJNFBIOM2.KOEODCJFJFN = new PFBMJKKPOLK();
			nDNNJNFBIOM2.KOEODCJFJFN.EJMGLGCOBCN.Add(GLGHKGNINCF);
			BCBMLJECONE(BBADBPKMNDA, nDNNJNFBIOM2);
			DDAHJKGDEJH(BBADBPKMNDA);
		}
	}

	public void LMNLENEMPIG(uint BBADBPKMNDA, long NKLOIOMOEEO)
	{
		if (FLDDIHDMHEE.TryGetValue(BBADBPKMNDA, out var value))
		{
			value.ONICPOLHFEP = NKLOIOMOEEO;
		}
	}

	public void JAELJEKGDDP()
	{
		JLGKNCAFNKA("Team", LEMCNFHCOEH);
		JLGKNCAFNKA("Buy", JGHGHENEFBM);
		BDJDNABCNIJ(AOJNGCDLOPL);
	}

	public void FINJEMAGMDD(uint BBADBPKMNDA, long LMPKNNDBFFF)
	{
		if (BBADBPKMNDA != 0)
		{
			NDNNJNFBIOM nDNNJNFBIOM = LGGDGOOGPPJ(BBADBPKMNDA);
			if (nDNNJNFBIOM.BLAJJHJCIAG == null)
			{
				nDNNJNFBIOM.BLAJJHJCIAG = new DLMEEOCOEFM();
			}
			if (nDNNJNFBIOM.BLAJJHJCIAG.LHJFJJAMNIH != LMPKNNDBFFF)
			{
				nDNNJNFBIOM.BLAJJHJCIAG.LHJFJJAMNIH = LMPKNNDBFFF;
				NDNNJNFBIOM nDNNJNFBIOM2 = new NDNNJNFBIOM();
				nDNNJNFBIOM2.BLAJJHJCIAG = new DLMEEOCOEFM
				{
					LHJFJJAMNIH = LMPKNNDBFFF
				};
				BCBMLJECONE(BBADBPKMNDA, nDNNJNFBIOM2);
				DDAHJKGDEJH(BBADBPKMNDA);
			}
		}
	}

	public void CBIOEBBOBEL(uint BBADBPKMNDA, int PBINKFAFJLM)
	{
		if (BBADBPKMNDA != 0 && PBINKFAFJLM >= 0 && PBINKFAFJLM < 32 && !PHLDKILCHMB(BBADBPKMNDA, PBINKFAFJLM))
		{
			uint num = (uint)(1 << PBINKFAFJLM);
			LGGDGOOGPPJ(BBADBPKMNDA).DIAOCBNCOLB |= num;
			BCBMLJECONE(BBADBPKMNDA, new NDNNJNFBIOM
			{
				DIAOCBNCOLB = num
			});
			DDAHJKGDEJH(BBADBPKMNDA);
		}
	}

	private void JLGKNCAFNKA(string NGKJKFEJOLI, bool IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(JCFNGNNLHAP(NGKJKFEJOLI), IMBDBDFDNLH ? 1 : 0);
	}

	public void KBEFPIEFFDN(string CJNGNFKPNBF)
	{
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ActivityShowingIds", CJNGNFKPNBF);
	}

	public void PKLFJJDGHPC(uint CPEGLACECJN)
	{
		bool pKMOHDBCJKO = false;
		if (Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK != null)
		{
			pKMOHDBCJKO = LEMCNFHCOEH && JGHGHENEFBM && Singleton<AGGGDPHMFMI>.Instance.MCHJIMPCOEK.CBLHHMLLKCE == HPGFGHDACOG.CENILLOGPNH.JBGEKJBDPAJ.None;
		}
		Singleton<AGGGDPHMFMI>.Instance.LPALNMHNKAE(CPEGLACECJN, pKMOHDBCJKO, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(42301u, null);
			}
		});
	}

	private void AJHOEOHMCIC(GMNPEAPANPE IHIJNGMLPPK)
	{
	}

	public void HIEEPMPIBJD()
	{
		FLDDIHDMHEE.Clear();
		AHNDCEOILGJ.Clear();
		HGEAIBLIPJP.Clear();
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			item.Value.HIEEPMPIBJD();
		}
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		if (JPPDNFEBNAB != null)
		{
			JPPDNFEBNAB.OFCHJEBIIKP();
			JPPDNFEBNAB = null;
		}
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
			DAHEKPAEJIC = null;
		}
		if (JIHPAHIMDMC.Count > 0)
		{
			JIHPAHIMDMC.Clear();
		}
		OOAENPDIHLN?.OFCHJEBIIKP();
		OOAENPDIHLN = null;
		IJINLIGNOGP = false;
		MCHJIMPCOEK = null;
		LEMCNFHCOEH = false;
		JGHGHENEFBM = false;
		AOJNGCDLOPL = 0L;
		NJMHMIIEFHG = false;
	}

	private void DBIBKFLJOBK(GIOPELCKPLJ FJIJPJEHALB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1401u, null, null);
		KIKMDEMJPLI(HDHHDNACNBA: true);
	}

	private void PDMONGPIPCG()
	{
		OALAPNKOPEA.Clear();
		GENGOEOPJHB(OALAPNKOPEA);
		foreach (NDDJIBALIAH item in OALAPNKOPEA)
		{
			item.PDMONGPIPCG();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1416u, null);
	}

	[CompilerGenerated]
	private void AFJKNLGCOPB(object BPNAMLNEDMJ)
	{
		IJINLIGNOGP = false;
	}

	public void OFPCPLKAOGN(uint BBADBPKMNDA, uint HFBHECCHPEO)
	{
		if (BBADBPKMNDA != 0 && HFBHECCHPEO != 0 && !KKGKDMGANIP(BBADBPKMNDA, HFBHECCHPEO))
		{
			NDNNJNFBIOM nDNNJNFBIOM = LGGDGOOGPPJ(BBADBPKMNDA);
			if (nDNNJNFBIOM.NKOAIOIFDGG == null)
			{
				nDNNJNFBIOM.NKOAIOIFDGG = new BFBHGBACPNM();
			}
			nDNNJNFBIOM.NKOAIOIFDGG.NAIGMAKKKDG.Add(HFBHECCHPEO);
			NDNNJNFBIOM nDNNJNFBIOM2 = new NDNNJNFBIOM();
			nDNNJNFBIOM2.NKOAIOIFDGG = new BFBHGBACPNM();
			nDNNJNFBIOM2.NKOAIOIFDGG.NAIGMAKKKDG.Add(HFBHECCHPEO);
			BCBMLJECONE(BBADBPKMNDA, nDNNJNFBIOM2);
			DDAHJKGDEJH(BBADBPKMNDA);
		}
	}

	private NDDJIBALIAH INILBIKLBNB(string JOKMLKMJMFD)
	{
		if (NEJFDHHMKPF == null)
		{
			return null;
		}
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			if (item.Value.JCMFDADMGFG() == JOKMLKMJMFD)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void GLNABPFIKNG(uint BBADBPKMNDA, long LMPKNNDBFFF)
	{
		if (BBADBPKMNDA != 0)
		{
			NDNNJNFBIOM nDNNJNFBIOM = LGGDGOOGPPJ(BBADBPKMNDA);
			if (nDNNJNFBIOM.IKPHJOHAFBD == null)
			{
				nDNNJNFBIOM.IKPHJOHAFBD = new EGGGLHILBBH();
			}
			if (nDNNJNFBIOM.IKPHJOHAFBD.LHJFJJAMNIH != LMPKNNDBFFF)
			{
				nDNNJNFBIOM.IKPHJOHAFBD.LHJFJJAMNIH = LMPKNNDBFFF;
				NDNNJNFBIOM nDNNJNFBIOM2 = new NDNNJNFBIOM();
				nDNNJNFBIOM2.IKPHJOHAFBD = new EGGGLHILBBH
				{
					LHJFJJAMNIH = LMPKNNDBFFF
				};
				BCBMLJECONE(BBADBPKMNDA, nDNNJNFBIOM2);
				DDAHJKGDEJH(BBADBPKMNDA);
			}
		}
	}

	public long MHLMOEBFOCN(uint BBADBPKMNDA)
	{
		return HMJBLFCBCGG(BBADBPKMNDA)?.ONICPOLHFEP ?? 0;
	}

	public uint[] ACDBAAPEGLC(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(dataById.DCKHJEPAPOG))
		{
			return null;
		}
		string[] array = dataById.DCKHJEPAPOG.Split(',');
		if (array.Length == 0)
		{
			return null;
		}
		uint[] array2 = new uint[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = uint.Parse(array[i]);
		}
		return array2;
	}

	public void GJDHCJDGABH(NKBNNLJBDCN NFOKFNJACEE)
	{
		NDDJIBALIAH nDDJIBALIAH = ICPAFLOAAMG(NFOKFNJACEE);
		if (nDDJIBALIAH != null)
		{
			string text = nDDJIBALIAH.JCMFDADMGFG();
			if (!string.IsNullOrEmpty(text))
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
			}
		}
	}

	public void LPALNMHNKAE(uint IHCHOJFOAAJ, bool PKMOHDBCJKO = false, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!IJINLIGNOGP)
		{
			PHCJCNLNJBF pHCJCNLNJBF = new PHCJCNLNJBF();
			pHCJCNLNJBF.KPHCPDGPJBC = IHCHOJFOAAJ;
			pHCJCNLNJBF.MKPACAAIOON = PKMOHDBCJKO;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pHCJCNLNJBF, JJKNCOLEFOO);
			IJINLIGNOGP = true;
			OOAENPDIHLN?.OFCHJEBIIKP();
			OOAENPDIHLN = null;
			OOAENPDIHLN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object BPNAMLNEDMJ) =>
			{
				IJINLIGNOGP = false;
			});
		}
	}

	public void OFIDHBJGEJO(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		GMMOMOGADAN(BBADBPKMNDA, PAPNJOHELJJ, KDKLBKHGLCN, (NDNNJNFBIOM cache, uint id) =>
		{
			if (cache.DDOLBPDKLFN == null)
			{
				cache.DDOLBPDKLFN = new KJACFHILIML();
			}
			cache.DDOLBPDKLFN.MEKILAIFELI.Add(id);
		}, (uint id) =>
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.DDOLBPDKLFN = new KJACFHILIML();
			nDNNJNFBIOM.DDOLBPDKLFN.MEKILAIFELI.Add(id);
			return nDNNJNFBIOM;
		});
	}

	public bool PHOPGFDJIBC(int LCHEENAAGGA)
	{
		List<ABODIJCIPCF> list = LMACIOENOHB(LCHEENAAGGA);
		for (int i = 0; i < list.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = list.get_Item(i);
			if (HIIEBPJCGFN(aBODIJCIPCF.BJHIGAPDGBP))
			{
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(AMKJCAJADJL))]
	private IEnumerator PCHGDABLGJD(string FMBBPDFFBOA, JObject HCDCICCMMJF, Action<string> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AMKJCAJADJL(0)
		{
			url = FMBBPDFFBOA,
			jData = HCDCICCMMJF,
			callback = JJKNCOLEFOO
		};
	}

	private static string JCFNGNNLHAP(string NGKJKFEJOLI)
	{
		return Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_BPTeamH5_" + NGKJKFEJOLI;
	}

	public bool PBPHJCLIGCK()
	{
		bool num = LEMCNFHCOEH != DOKKIBEAAHC("Team") || JGHGHENEFBM != DOKKIBEAAHC("Buy");
		bool flag = NJMHMIIEFHG && AOJNGCDLOPL != ADHNKCKGAOH();
		return num | flag;
	}

	private void GENGOEOPJHB(HashSet<NDDJIBALIAH> OAAONBENDMJ)
	{
		if (OAAONBENDMJ == null)
		{
			return;
		}
		OAAONBENDMJ.Clear();
		IFMCKAEJAAJ.Clear();
		MGPFDIJGPCG(IFMCKAEJAAJ);
		foreach (ABODIJCIPCF item in IFMCKAEJAAJ)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null)
			{
				NDDJIBALIAH nDDJIBALIAH = ICPAFLOAAMG(dataById.PAPJDGEPNMB);
				if (nDDJIBALIAH != null)
				{
					OAAONBENDMJ.Add(nDDJIBALIAH);
				}
			}
		}
	}

	public bool OEDNIKCDIDN(ABODIJCIPCF DMLAAAJAFLL)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag = num < DMLAAAJAFLL.ONICPOLHFEP && num >= DMLAAAJAFLL.INGKKACELNO;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(DMLAAAJAFLL.BJHIGAPDGBP);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.JJKCHAGBLND != 0)
		{
			flag = flag && Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.JJKCHAGBLND);
		}
		NDDJIBALIAH nDDJIBALIAH = ICPAFLOAAMG(dataById.PAPJDGEPNMB);
		if (nDDJIBALIAH != null)
		{
			flag = (flag || nDDJIBALIAH.MNDOCNPDAIJ(DMLAAAJAFLL.BJHIGAPDGBP)) && !nDDJIBALIAH.EAHDCDDPDIF(DMLAAAJAFLL.BJHIGAPDGBP);
		}
		return flag;
	}

	private void HJONIBBFIBI(LOLNOCIHJCD BPNAMLNEDMJ)
	{
		MCHJIMPCOEK = BPNAMLNEDMJ.GNFCOGGNDKE;
		GJDHCJDGABH(NKBNNLJBDCN.BPTeam);
	}

	private NDNNJNFBIOM LGGDGOOGPPJ(uint BBADBPKMNDA)
	{
		if (!HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) || value == null)
		{
			value = new NDNNJNFBIOM();
			HGEAIBLIPJP.set_Item(BBADBPKMNDA, value);
		}
		return value;
	}

	private void MGENKLLCIHB(JKIIJJEHKII IHIJNGMLPPK)
	{
		HGEAIBLIPJP.Clear();
		if (IHIJNGMLPPK?.DFGMFOHMBBI != null)
		{
			foreach (KeyValuePair<uint, NDNNJNFBIOM> item in IHIJNGMLPPK.DFGMFOHMBBI)
			{
				HGEAIBLIPJP.set_Item(item.Key, item.Value.Clone());
			}
		}
		OBPOMBJDNOF();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Result/Checked");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss");
		if (Singleton<MKEEOCNKMMM>.Instance != null)
		{
			Singleton<MKEEOCNKMMM>.Instance.KMFCOKBMHOE();
		}
	}

	public bool GBHNBGLFHAO(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.OILFOMOCDLP != null)
		{
			return JDHHNMBCNJM(value.OILFOMOCDLP.MEKILAIFELI, PAPNJOHELJJ);
		}
		return false;
	}

	public void JDJFGMNDJPJ(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		GMMOMOGADAN(BBADBPKMNDA, PAPNJOHELJJ, GBHNBGLFHAO, (NDNNJNFBIOM cache, uint id) =>
		{
			if (cache.OILFOMOCDLP == null)
			{
				cache.OILFOMOCDLP = new CGPPKFLFFKO();
			}
			cache.OILFOMOCDLP.MEKILAIFELI.Add(id);
		}, (uint id) =>
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.OILFOMOCDLP = new CGPPKFLFFKO();
			nDNNJNFBIOM.OILFOMOCDLP.MEKILAIFELI.Add(id);
			return nDNNJNFBIOM;
		});
	}

	public bool NELAAJMDCCF(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.JDAGDLKAOOG != null)
		{
			return JDHHNMBCNJM(value.JDAGDLKAOOG.MEKILAIFELI, PAPNJOHELJJ);
		}
		return false;
	}

	public bool KKGKDMGANIP(uint BBADBPKMNDA, uint HFBHECCHPEO)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.NKOAIOIFDGG != null)
		{
			return JDHHNMBCNJM(value.NKOAIOIFDGG.NAIGMAKKKDG, HFBHECCHPEO);
		}
		return false;
	}

	public void KIKMDEMJPLI(bool HDHHDNACNBA = false, bool GIKPFGHJPDO = true)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(30001u))
		{
			return;
		}
		if (GIKPFGHJPDO)
		{
			FLDDIHDMHEE.Clear();
			AHNDCEOILGJ.Clear();
		}
		Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionOperation);
		if (HDHHDNACNBA)
		{
			JHLEMFNGLEK();
			foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
			{
				item.Value.FCJANODCMOJ();
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41608u, null);
	}

	private void FGIDAKKNNOA()
	{
		if (JPPDNFEBNAB != null)
		{
			JPPDNFEBNAB.OFCHJEBIIKP();
			JPPDNFEBNAB = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(num);
		uint num2 = 0u;
		num2 = (((long)dateTime.Hour < 5L) ? (NJLJGIPKOMP.CMICHFAEINJ() + 18000) : (NJLJGIPKOMP.MLKPLLMDONJ() + 18000));
		num2 += (uint)UnityEngine.Random.Range(2, 5);
		uint num3 = num2 - num;
		PDMONGPIPCG();
		JPPDNFEBNAB = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num3, (object BPHHALPPCME) =>
		{
			JPPDNFEBNAB = null;
			FGIDAKKNNOA();
		});
	}

	public uint KENOIEPMJFP(NKBNNLJBDCN PAPJDGEPNMB)
	{
		foreach (KeyValuePair<uint, ABODIJCIPCF> item in FLDDIHDMHEE)
		{
			if (OEDNIKCDIDN(item.Value))
			{
				IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.Key, ignoreEmpty: true);
				if (dataById != null && dataById.PAPJDGEPNMB == (uint)PAPJDGEPNMB)
				{
					return item.Key;
				}
			}
		}
		return 0u;
	}

	public AGGGDPHMFMI()
	{
		LDNJCGIJOEO(Singleton<MLNAEGGEIGI>.Instance);
		LDNJCGIJOEO(Singleton<OENPCAKBCGK>.Instance);
		LDNJCGIJOEO(Singleton<JGFHCLCHJPI>.Instance);
		LDNJCGIJOEO(Singleton<OKFGMLFEPHC>.Instance);
		LDNJCGIJOEO(Singleton<OAFHAKMMDCN>.Instance);
		LDNJCGIJOEO(Singleton<MKEEOCNKMMM>.Instance);
		LDNJCGIJOEO(Singleton<DKLFMKBIOFE>.Instance);
		LDNJCGIJOEO(Singleton<BMOCEHBGGKJ>.Instance);
		LDNJCGIJOEO(Singleton<BBPJJENEAJN>.Instance);
		LDNJCGIJOEO(Singleton<OLAAHHGJKIH>.Instance);
		LDNJCGIJOEO(Singleton<IKELCDMKBDH>.Instance);
		LDNJCGIJOEO(Singleton<BJLPFAMDLFN>.Instance);
		LDNJCGIJOEO(Singleton<ALCNHHJBKMM>.Instance);
		LDNJCGIJOEO(Singleton<IELGJANLMHK>.Instance);
		LDNJCGIJOEO(Singleton<JALCBCMCHPM>.Instance);
		LDNJCGIJOEO(Singleton<FMGKANMIAHD>.Instance);
		LDNJCGIJOEO(Singleton<JEFAJDDPMFO>.Instance);
		LDNJCGIJOEO(Singleton<GHMAFHFFKNN>.Instance);
		LDNJCGIJOEO(Singleton<EJIIEGCBHND>.Instance);
		LDNJCGIJOEO(Singleton<LPLPFHDNJHM>.Instance);
		LDNJCGIJOEO(Singleton<JKOBBBKOBKC>.Instance);
		LDNJCGIJOEO(Singleton<MMDKDKCBNDC>.Instance);
		LDNJCGIJOEO(Singleton<DFPIPJGBAHF>.Instance);
		LDNJCGIJOEO(Singleton<KPJKINEKOFP>.Instance);
		LDNJCGIJOEO(Singleton<NJBABNLMHMB>.Instance);
		LDNJCGIJOEO(Singleton<GAGOEMAOEOB>.Instance);
		LDNJCGIJOEO(Singleton<DPOEAGPDNJG>.Instance);
		LDNJCGIJOEO(Singleton<OMPNKEBMMJI>.Instance);
		LDNJCGIJOEO(Singleton<BNDNAEHHCIL>.Instance);
		LDNJCGIJOEO(Singleton<HLBFBBGALKB>.Instance);
		LDNJCGIJOEO(Singleton<FJBGPIFAOAH>.Instance);
		LDNJCGIJOEO(Singleton<EEONBPCNGAH>.Instance);
		LDNJCGIJOEO(Singleton<JDMIMBJNLIC>.Instance);
		LDNJCGIJOEO(Singleton<ICCELDAJMKK>.Instance);
		LDNJCGIJOEO(Singleton<IPEAKAMJFIH>.Instance);
		LDNJCGIJOEO(Singleton<OCBCFICHHNP>.Instance);
		LDNJCGIJOEO(Singleton<LFKMGDBADNM>.Instance);
		LDNJCGIJOEO(Singleton<DJPFBGFCPHG>.Instance);
		LDNJCGIJOEO(Singleton<BNCAOIBMLMO>.Instance);
		LDNJCGIJOEO(Singleton<MDHHALCJLON>.Instance);
		LDNJCGIJOEO(Singleton<EFEPLNMFCBB>.Instance);
		LDNJCGIJOEO(Singleton<EAKKKCLKLJF>.Instance);
		LDNJCGIJOEO(Singleton<GOKOBBNPNPB>.Instance);
		LDNJCGIJOEO(Singleton<KILCFJOMFKF>.Instance);
		LDNJCGIJOEO(Singleton<GDBHHGIPIMC>.Instance);
		LDNJCGIJOEO(Singleton<KILCFJOMFKF>.Instance);
		LDNJCGIJOEO(Singleton<OJAEDCJKMFN>.Instance);
		LDNJCGIJOEO(Singleton<CAJOFAFDGAI>.Instance);
		LDNJCGIJOEO(Singleton<HFBHNEIJHPG>.Instance);
	}

	public void MLMDHLPOLHD()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "OperationDayOpen";
		EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
		DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		string value = eHIMLDNAFOP.KOEPFFMKOGI + "_" + eHIMLDNAFOP.DIABDOHFGNK + "_" + eHIMLDNAFOP.HKGOGPJKHJK;
		PlayerPrefs.SetString(key, value);
	}

	public bool PIKMNEDMNAK(uint FFKOCPJABGH)
	{
		return PHLDKILCHMB(FFKOCPJABGH, 0);
	}

	private void BDJDNABCNIJ(long LMPKNNDBFFF)
	{
		PlayerPrefs.SetString(JCFNGNNLHAP("StatusLastUpdateTime"), LMPKNNDBFFF.ToString());
	}

	private void AHHLOJLFPGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint)
		{
			uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			if (num != 0 && num == 30001)
			{
				KIKMDEMJPLI(HDHHDNACNBA: true);
			}
		}
	}

	public void MGPJNNCOMOE()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<int> list = new List<int>();
		for (int i = 0; i < IFMCKAEJAAJ.Count; i++)
		{
			stringBuilder.Append(IFMCKAEJAAJ.get_Item(i).BJHIGAPDGBP);
			if (i != IFMCKAEJAAJ.Count - 1)
			{
				stringBuilder.Append('_');
			}
			list.Add((int)IFMCKAEJAAJ.get_Item(i).BJHIGAPDGBP);
		}
		KBEFPIEFFDN(stringBuilder.ToString());
		JIHPAHIMDMC = list;
	}

	private NDDJIBALIAH ICPAFLOAAMG(uint PAPJDGEPNMB)
	{
		if (NEJFDHHMKPF.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GGNKKAAMGOG()
	{
		string text = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "OperationDayOpen", "");
		if (text == "")
		{
			return true;
		}
		string[] array = text.Split('_');
		if (array.Length != 3)
		{
			return true;
		}
		EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
		DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (array[0] == Convert.ToString(eHIMLDNAFOP.KOEPFFMKOGI) && array[1] == Convert.ToString(eHIMLDNAFOP.DIABDOHFGNK) && array[2] == Convert.ToString(eHIMLDNAFOP.HKGOGPJKHJK))
		{
			return false;
		}
		return true;
	}

	public bool KKMCNBDHGBJ(uint BBADBPKMNDA, uint GLGHKGNINCF)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.KOEODCJFJFN != null)
		{
			return JDHHNMBCNJM(value.KOEODCJFJFN.EJMGLGCOBCN, GLGHKGNINCF);
		}
		return false;
	}

	private static bool FCINBKPDPBP(RepeatedField<uint> CJNGNFKPNBF, uint IHCHOJFOAAJ)
	{
		if (CJNGNFKPNBF == null)
		{
			return false;
		}
		List<uint> list = new List<uint>(CJNGNFKPNBF.Count);
		bool flag = false;
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			if (CJNGNFKPNBF[i] == IHCHOJFOAAJ)
			{
				flag = true;
			}
			else
			{
				list.Add(CJNGNFKPNBF[i]);
			}
		}
		if (!flag)
		{
			return false;
		}
		CJNGNFKPNBF.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			CJNGNFKPNBF.Add(list.get_Item(j));
		}
		return true;
	}

	public bool AGANGBMGGCI(uint BBADBPKMNDA)
	{
		if (!OEDNIKCDIDN(BBADBPKMNDA))
		{
			return false;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		return ICPAFLOAAMG(dataById.PAPJDGEPNMB)?.KKEACBCCELD(BBADBPKMNDA) ?? false;
	}

	public bool BNBPICGOBLD(uint CGGKNFBOJOM)
	{
		if (CGGKNFBOJOM == LMJGNPFOAGK.OEILEEOHFNO)
		{
			return LMJGNPFOAGK.HIIEBPJCGFN();
		}
		if (CGGKNFBOJOM == LNDFCONBBBG.OEILEEOHFNO)
		{
			return LNDFCONBBBG.HIIEBPJCGFN();
		}
		if (CGGKNFBOJOM == GKDBHGODLOK.OEILEEOHFNO)
		{
			return GKDBHGODLOK.HIIEBPJCGFN();
		}
		return false;
	}

	public List<ABODIJCIPCF> MGPFDIJGPCG(List<ABODIJCIPCF> ECNFCOOPEAB = null)
	{
		if (ECNFCOOPEAB == null)
		{
			ECNFCOOPEAB = new List<ABODIJCIPCF>(20);
		}
		ECNFCOOPEAB.Clear();
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
		{
			return ECNFCOOPEAB;
		}
		foreach (KeyValuePair<uint, ABODIJCIPCF> item in FLDDIHDMHEE)
		{
			ABODIJCIPCF value = item.Value;
			if (OEDNIKCDIDN(value))
			{
				ECNFCOOPEAB.Add(value);
			}
		}
		ECNFCOOPEAB.Sort(IICEDKDOMJE);
		return ECNFCOOPEAB;
	}

	public void CIJAENNICKN(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		GMMOMOGADAN(BBADBPKMNDA, PAPNJOHELJJ, NELAAJMDCCF, (NDNNJNFBIOM cache, uint id) =>
		{
			if (cache.JDAGDLKAOOG == null)
			{
				cache.JDAGDLKAOOG = new FAJJKCIHFPE();
			}
			cache.JDAGDLKAOOG.MEKILAIFELI.Add(id);
		}, (uint id) =>
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.JDAGDLKAOOG = new FAJJKCIHFPE();
			nDNNJNFBIOM.JDAGDLKAOOG.MEKILAIFELI.Add(id);
			return nDNNJNFBIOM;
		});
	}

	public void LPGHBBNLIFA()
	{
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			item.Value.AFKBACPDFDO();
			string text = item.Value.JCMFDADMGFG();
			if (!string.IsNullOrEmpty(text))
			{
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(text, ICJDFFKBJHI);
			}
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, AHHLOJLFPGH);
		Singleton<MessageSystemEx>.Instance.AddListener(6006u, ECLMGHGIMMH);
		Singleton<MessageSystemEx>.Instance.AddListener(5009u, GJJHAMAANBE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GIOPELCKPLJ>(AFKDMDMGOAJ.MsgScOperationActivityRefresh, DBIBKFLJOBK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EELHEPHCKGF>(AFKDMDMGOAJ.MsgScActicityResetStart, KIKMDEMJPLI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LOLNOCIHJCD>(AFKDMDMGOAJ.MsgScActivityBpTeamInfo, HJONIBBFIBI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IAILHMPAHKA>(AFKDMDMGOAJ.MsgScActivityBpTeamPickReward, DKKJJOIAOJF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JKIIJJEHKII>(AFKDMDMGOAJ.MsgScOpActivityRedDotInfo, MGENKLLCIHB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GMNPEAPANPE>(AFKDMDMGOAJ.MsgScOpActivityRedDotClick, AJHOEOHMCIC);
		IJINLIGNOGP = false;
	}

	public string HGCEPDBHAHE()
	{
		return PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ActivityShowingIds", "");
	}

	public void OBPOMBJDNOF()
	{
		if (NEJFDHHMKPF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			string text = item.Value.JCMFDADMGFG();
			if (!string.IsNullOrEmpty(text))
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
			}
		}
	}

	public bool JPLPHIABJOC(uint BBADBPKMNDA, uint PCBGAALPLEI)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.FNBPNBPBPOC != null)
		{
			return JDHHNMBCNJM(value.FNBPNBPBPOC.KOOMKCOAADE, PCBGAALPLEI);
		}
		return false;
	}

	public bool EJJELDCAJDM()
	{
		MGPFDIJGPCG(IFMCKAEJAAJ);
		bool flag = GGNKKAAMGOG();
		for (int i = 0; i < IFMCKAEJAAJ.Count; i++)
		{
			if (!JIHPAHIMDMC.Contains((int)IFMCKAEJAAJ.get_Item(i).BJHIGAPDGBP) & flag)
			{
				return true;
			}
		}
		return false;
	}

	public void KJPBDPFOAFN(uint BBADBPKMNDA, uint HFBHECCHPEO)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.BLAJJHJCIAG != null && FCINBKPDPBP(value.BLAJJHJCIAG.NAIGMAKKKDG, HFBHECCHPEO))
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.BLAJJHJCIAG = value.BLAJJHJCIAG.Clone();
			BCBMLJECONE(BBADBPKMNDA, nDNNJNFBIOM);
			DDAHJKGDEJH(BBADBPKMNDA);
		}
	}

	private void BCBMLJECONE(uint BBADBPKMNDA, NDNNJNFBIOM LNMBPJHDCHD)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new AJNNMHIGGIH
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			DFGMFOHMBBI = LNMBPJHDCHD
		});
	}

	public void ODEHIGGPCFF(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DFMEMEADAKO dFMEMEADAKO = new DFMEMEADAKO();
		dFMEMEADAKO.KPHCPDGPJBC = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dFMEMEADAKO, JJKNCOLEFOO);
	}

	private static bool JDHHNMBCNJM(RepeatedField<uint> CJNGNFKPNBF, uint IHCHOJFOAAJ)
	{
		if (CJNGNFKPNBF == null)
		{
			return false;
		}
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			if (CJNGNFKPNBF[i] == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	private void GMMOMOGADAN(uint BBADBPKMNDA, uint IHCHOJFOAAJ, Func<uint, uint, bool> PKAIOMJEPOG, Action<NDNNJNFBIOM, uint> DGAEEOGPKBI, Func<uint, NDNNJNFBIOM> FHJIEFDJADI)
	{
		if (BBADBPKMNDA != 0 && IHCHOJFOAAJ != 0 && !PKAIOMJEPOG(BBADBPKMNDA, IHCHOJFOAAJ))
		{
			DGAEEOGPKBI(LGGDGOOGPPJ(BBADBPKMNDA), IHCHOJFOAAJ);
			BCBMLJECONE(BBADBPKMNDA, FHJIEFDJADI(IHCHOJFOAAJ));
			DDAHJKGDEJH(BBADBPKMNDA);
		}
	}

	public bool JOOBFFIAAOM(uint BBADBPKMNDA)
	{
		if (!FLDDIHDMHEE.TryGetValue(BBADBPKMNDA, out var value))
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < value.ONICPOLHFEP)
		{
			return num >= value.INGKKACELNO;
		}
		return false;
	}

	public void PLHFJANIKPL()
	{
		KIKMDEMJPLI();
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			item.Value.PLHFJANIKPL();
		}
	}

	private void FDLBBBNDNOO(RepeatedField<ABODIJCIPCF> PKJBBKMCMGK, Dictionary<uint, ABODIJCIPCF> IJJJIHNBIBN)
	{
		if (PKJBBKMCMGK == null || IJJJIHNBIBN == null)
		{
			return;
		}
		for (int i = 0; i < PKJBBKMCMGK.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = PKJBBKMCMGK[i];
			if (FLDDIHDMHEE.ContainsKey(aBODIJCIPCF.BJHIGAPDGBP) || AHNDCEOILGJ.ContainsKey(aBODIJCIPCF.BJHIGAPDGBP))
			{
				LoggerHelper.Error($"SC_PlanActivity协议收到重复的运营活动数据, ActivityID: {aBODIJCIPCF.BJHIGAPDGBP}");
				continue;
			}
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP);
			if (dataById == null)
			{
				LoggerHelper.Error($"SC_PlanActivity协议收到无效的运营活动数据，表格中查不到, ActivityID: {aBODIJCIPCF.BJHIGAPDGBP}");
			}
			else if (dataById.BDOACHPHOKE == 0)
			{
				IJJJIHNBIBN.Add(aBODIJCIPCF.BJHIGAPDGBP, aBODIJCIPCF);
			}
		}
	}

	public bool PHLDKILCHMB(uint BBADBPKMNDA, int PBINKFAFJLM)
	{
		if (PBINKFAFJLM < 0 || PBINKFAFJLM >= 32 || !HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) || value == null)
		{
			return false;
		}
		return (value.DIAOCBNCOLB & (uint)(1 << PBINKFAFJLM)) != 0;
	}

	public uint FOMCDLLHKEN()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HBFFGAMFOJC.GetDataById(50L)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (OEDNIKCDIDN(repeatedField[i]))
				{
					return repeatedField[i];
				}
			}
		}
		return 0u;
	}

	private void EGMGMDELJJN()
	{
		BANIKFEAFOK CS_0024_003C_003E8__locals7 = new BANIKFEAFOK();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
		{
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = NJLJGIPKOMP.MLKPLLMDONJ();
		long num3 = long.MaxValue;
		foreach (KeyValuePair<uint, ABODIJCIPCF> item in FLDDIHDMHEE)
		{
			if (num < item.Value.ONICPOLHFEP)
			{
				num3 = Math.Min(num3, item.Value.ONICPOLHFEP);
			}
		}
		foreach (KeyValuePair<uint, ABODIJCIPCF> item2 in AHNDCEOILGJ)
		{
			num3 = Math.Min(num3, item2.Value.INGKKACELNO);
		}
		CS_0024_003C_003E8__locals7.needTomorrowRefresh = num3 >= num2;
		long num4 = (CS_0024_003C_003E8__locals7.needTomorrowRefresh ? num2 : num3);
		if (num4 < num)
		{
			num4 = num;
		}
		num4 += UnityEngine.Random.Range(2, 6);
		uint num5 = (uint)(num4 - num);
		DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num5, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.DKMMIGFOINO = null;
			if (CS_0024_003C_003E8__locals7.needTomorrowRefresh)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.PLHFJANIKPL();
			}
			else
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.KIKMDEMJPLI(HDHHDNACNBA: true);
			}
		});
	}

	public bool KDKLBKHGLCN(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		if (HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) && value?.DDOLBPDKLFN != null)
		{
			return JDHHNMBCNJM(value.DDOLBPDKLFN.MEKILAIFELI, PAPNJOHELJJ);
		}
		return false;
	}

	private void KIKMDEMJPLI(EELHEPHCKGF BPNAMLNEDMJ)
	{
		KIKMDEMJPLI();
	}

	private void LDNJCGIJOEO(NDDJIBALIAH AGLJOIPPNHK)
	{
		NKBNNLJBDCN key = AGLJOIPPNHK.BBEDDENLMAH();
		NEJFDHHMKPF.set_Item((uint)key, AGLJOIPPNHK);
	}

	private int IICEDKDOMJE(ABODIJCIPCF EBDLLKNICDG, ABODIJCIPCF DOKMJKKAPKB)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(EBDLLKNICDG.BJHIGAPDGBP);
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(DOKMJKKAPKB.BJHIGAPDGBP);
		if (!NEJFDHHMKPF.TryGetValue(dataById.PAPJDGEPNMB, out var value) || !NEJFDHHMKPF.TryGetValue(dataById2.PAPJDGEPNMB, out var value2))
		{
			if (NEJFDHHMKPF.TryGetValue(dataById.PAPJDGEPNMB, out var value3) && value3.KKEACBCCELD(EBDLLKNICDG.BJHIGAPDGBP))
			{
				return 1;
			}
			if (NEJFDHHMKPF.TryGetValue(dataById2.PAPJDGEPNMB, out var value4) && value4.KKEACBCCELD(DOKMJKKAPKB.BJHIGAPDGBP))
			{
				return -1;
			}
			if (dataById.IEHIOEDNFAH != dataById2.IEHIOEDNFAH)
			{
				return (int)(dataById2.IEHIOEDNFAH - dataById.IEHIOEDNFAH);
			}
			return (int)(dataById.IHCHOJFOAAJ - dataById2.IHCHOJFOAAJ);
		}
		bool flag = value.KKEACBCCELD(EBDLLKNICDG.BJHIGAPDGBP);
		bool flag2 = value2.KKEACBCCELD(DOKMJKKAPKB.BJHIGAPDGBP);
		if (flag == flag2)
		{
			if (dataById.IEHIOEDNFAH != dataById2.IEHIOEDNFAH)
			{
				return (int)(dataById2.IEHIOEDNFAH - dataById.IEHIOEDNFAH);
			}
			return (int)(dataById.IHCHOJFOAAJ - dataById2.IHCHOJFOAAJ);
		}
		if (flag)
		{
			return 1;
		}
		return -1;
	}

	public void DDAHJKGDEJH(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById != null)
		{
			GJDHCJDGABH((NKBNNLJBDCN)dataById.PAPJDGEPNMB);
		}
	}

	public void DHANMJGGAFN()
	{
		foreach (KeyValuePair<uint, NDDJIBALIAH> item in NEJFDHHMKPF)
		{
			item.Value.NNMHNLKPCHP();
			string text = item.Value.JCMFDADMGFG();
			if (!string.IsNullOrEmpty(text))
			{
				Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(text);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GIOPELCKPLJ>(AFKDMDMGOAJ.MsgScOperationActivityRefresh, DBIBKFLJOBK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JKIIJJEHKII>(AFKDMDMGOAJ.MsgScOpActivityRedDotInfo, MGENKLLCIHB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GMNPEAPANPE>(AFKDMDMGOAJ.MsgScOpActivityRedDotClick, AJHOEOHMCIC);
	}

	[CompilerGenerated]
	private void PPODFLGNHJG(object BPHHALPPCME)
	{
		JPPDNFEBNAB = null;
		FGIDAKKNNOA();
	}

	private void NJGPNKECPHM(uint GMFDGLLPILG)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(30001u))
		{
			return;
		}
		LDMJBONLMJO dataById = LKPKEOCIFAI.DDAGMNJIIKM.GetDataById(GMFDGLLPILG, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count <= 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num);
			if (!list.Contains(dataById2.PAPJDGEPNMB))
			{
				list.Add(dataById2.PAPJDGEPNMB);
			}
		}
		KIKMDEMJPLI();
		for (int j = 0; j < list.Count; j++)
		{
			uint key = list.get_Item(j);
			NEJFDHHMKPF.get_Item(key).FCJANODCMOJ();
		}
	}

	private int ICJDFFKBJHI(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		NDDJIBALIAH nDDJIBALIAH = INILBIKLBNB(CBJNHMPKKCN.LAIGGDHAOMK);
		if (nDDJIBALIAH == null)
		{
			UnityEngine.Debug.LogError($"OperationActivity Imp Not Found: {CBJNHMPKKCN.LAIGGDHAOMK}");
			return 0;
		}
		uint num = (uint)nDDJIBALIAH.BBEDDENLMAH();
		IFMCKAEJAAJ.Clear();
		MGPFDIJGPCG(IFMCKAEJAAJ);
		int num2 = 0;
		for (int i = 0; i < IFMCKAEJAAJ.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = IFMCKAEJAAJ.get_Item(i);
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP);
			if (dataById != null && dataById.PAPJDGEPNMB == num && HIIEBPJCGFN(aBODIJCIPCF.BJHIGAPDGBP))
			{
				num2++;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1380u, null);
		return num2;
	}

	public void LCEFPAPGPII(uint BBADBPKMNDA, uint PCBGAALPLEI)
	{
		GMMOMOGADAN(BBADBPKMNDA, PCBGAALPLEI, JPLPHIABJOC, (NDNNJNFBIOM cache, uint id) =>
		{
			if (cache.FNBPNBPBPOC == null)
			{
				cache.FNBPNBPBPOC = new BPEDLJIAMGE();
			}
			cache.FNBPNBPBPOC.KOOMKCOAADE.Add(id);
		}, (uint id) =>
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.FNBPNBPBPOC = new BPEDLJIAMGE();
			nDNNJNFBIOM.FNBPNBPBPOC.KOOMKCOAADE.Add(id);
			return nDNNJNFBIOM;
		});
	}

	public void KLAKDJGJFOE(uint BBADBPKMNDA, uint HFBHECCHPEO)
	{
		GMMOMOGADAN(BBADBPKMNDA, HFBHECCHPEO, GMIOIHFKOLO, (NDNNJNFBIOM cache, uint id) =>
		{
			if (cache.BLAJJHJCIAG == null)
			{
				cache.BLAJJHJCIAG = new DLMEEOCOEFM();
			}
			cache.BLAJJHJCIAG.NAIGMAKKKDG.Add(id);
		}, (uint id) =>
		{
			NDNNJNFBIOM nDNNJNFBIOM = new NDNNJNFBIOM();
			nDNNJNFBIOM.BLAJJHJCIAG = new DLMEEOCOEFM();
			nDNNJNFBIOM.BLAJJHJCIAG.NAIGMAKKKDG.Add(id);
			return nDNNJNFBIOM;
		});
	}

	public bool HDHOOMDLGGJ(uint BBADBPKMNDA)
	{
		if (JJHDGILECMH == null)
		{
			return false;
		}
		foreach (uint item in JJHDGILECMH)
		{
			if (item == BBADBPKMNDA)
			{
				return true;
			}
		}
		return false;
	}

	private bool DOKKIBEAAHC(string NGKJKFEJOLI)
	{
		return PlayerPrefs.GetInt(JCFNGNNLHAP(NGKJKFEJOLI), 0) == 1;
	}

	public long MAKEIPNKBHG(uint BBADBPKMNDA)
	{
		if (!HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) || value?.BLAJJHJCIAG == null)
		{
			return 0L;
		}
		return value.BLAJJHJCIAG.LHJFJJAMNIH;
	}

	public void JHLEMFNGLEK()
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new JEMBAEFDAEI());
	}

	public bool OEDNIKCDIDN(uint BBADBPKMNDA)
	{
		if (!FLDDIHDMHEE.TryGetValue(BBADBPKMNDA, out var value))
		{
			return false;
		}
		return OEDNIKCDIDN(value);
	}

	public void ELGLELLDFOG()
	{
		Singleton<EEONBPCNGAH>.Instance.FCJANODCMOJ();
		Singleton<IPEAKAMJFIH>.Instance.FCJANODCMOJ();
	}

	public long OEAEJKBDHMH(uint BBADBPKMNDA)
	{
		if (!HGEAIBLIPJP.TryGetValue(BBADBPKMNDA, out var value) || value?.IKPHJOHAFBD == null)
		{
			return 0L;
		}
		return value.IKPHJOHAFBD.LHJFJJAMNIH;
	}

	public ABODIJCIPCF HMJBLFCBCGG(uint IHCHOJFOAAJ)
	{
		if (FLDDIHDMHEE.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		if (AHNDCEOILGJ.TryGetValue(IHCHOJFOAAJ, out value))
		{
			return value;
		}
		return null;
	}

	private long ADHNKCKGAOH()
	{
		if (!long.TryParse(PlayerPrefs.GetString(JCFNGNNLHAP("StatusLastUpdateTime"), "0"), out var result))
		{
			return 0L;
		}
		return result;
	}

	private void GJJHAMAANBE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KIKMDEMJPLI(HDHHDNACNBA: true);
	}

	private NDDJIBALIAH ICPAFLOAAMG(NKBNNLJBDCN PAPJDGEPNMB)
	{
		return ICPAFLOAAMG((uint)PAPJDGEPNMB);
	}

	public void GJOGBMFPBPL(AHEBENACDJF PPNAPAGLOLK)
	{
		if (PPNAPAGLOLK.NLCEOGLCJCH != 6)
		{
			return;
		}
		FLDDIHDMHEE.Clear();
		AHNDCEOILGJ.Clear();
		AHEBENACDJF aHEBENACDJF = Singleton<LCHCJLPEHJI>.Instance.LDJKJCIJNKE(EAOCDGOHLLM.PlanFunctionOperation);
		if (aHEBENACDJF == null)
		{
			return;
		}
		FDLBBBNDNOO(aHEBENACDJF.OOODJBMJMJI, FLDDIHDMHEE);
		FDLBBBNDNOO(aHEBENACDJF.LFMMFFJKAGN, AHNDCEOILGJ);
		JJHDGILECMH = aHEBENACDJF.JJHDGILECMH;
		OBPOMBJDNOF();
		if (Singleton<MKEEOCNKMMM>.Instance != null)
		{
			Singleton<MKEEOCNKMMM>.Instance.KMFCOKBMHOE();
		}
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
			DAHEKPAEJIC = null;
		}
		DAHEKPAEJIC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(3f, (object BPHHALPPCME) =>
		{
			EGMGMDELJJN();
			FGIDAKKNNOA();
		});
		if (JIHPAHIMDMC.Count == 0)
		{
			string text = HGCEPDBHAHE();
			if (text != "")
			{
				string[] array = text.Split('_');
				if (array.Length != 0)
				{
					for (int num = 0; num < array.Length; num++)
					{
						JIHPAHIMDMC.Add(Convert.ToInt32(array[num]));
					}
				}
			}
		}
		GOLLKHAFLKM.Clear();
		for (int num2 = 0; num2 < aHEBENACDJF.OOODJBMJMJI.Count; num2++)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aHEBENACDJF.OOODJBMJMJI[num2].BJHIGAPDGBP);
			if (dataById != null)
			{
				GOLLKHAFLKM.Add(dataById.PAPJDGEPNMB);
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(30001u))
		{
			foreach (uint item in GOLLKHAFLKM)
			{
				if (NEJFDHHMKPF.TryGetValue(item, out var value))
				{
					value.FCJANODCMOJ();
				}
			}
			if (JJHDGILECMH != null)
			{
				for (int num3 = 0; num3 < JJHDGILECMH.Count; num3++)
				{
					IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aHEBENACDJF.OOODJBMJMJI[num3].BJHIGAPDGBP);
					if (dataById2 != null && NEJFDHHMKPF.TryGetValue(dataById2.PAPJDGEPNMB, out var value2))
					{
						value2.COOBIHKCEOJ(JJHDGILECMH[num3]);
					}
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41307u, null);
	}

	private void DKKJJOIAOJF(IAILHMPAHKA BPNAMLNEDMJ)
	{
		GJDHCJDGABH(NKBNNLJBDCN.BPTeam);
	}

	public bool MPFMAJLCFGE()
	{
		IFMCKAEJAAJ.Clear();
		MGPFDIJGPCG(IFMCKAEJAAJ);
		return IFMCKAEJAAJ.Count > 0;
	}

	public void FANOEBMMBEK(uint FFKOCPJABGH)
	{
		CBIOEBBOBEL(FFKOCPJABGH, 0);
	}

	public void NNJMKEEIBMA(bool HIJEFPEKGKG = false)
	{
		CMJNIDBPCOK CS_0024_003C_003E8__locals9 = new CMJNIDBPCOK();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.syncLocal = HIJEFPEKGKG;
		string platformUrlAutoReq = ClientConfig.GetPlatformUrlAutoReq("mica_h5_duo_bp_api_url");
		JObject jObject = new JObject();
		jObject.set_Item("game_token", (JToken)Singlet<PlatformLoginManager>.Instance.Token);
		GameRootTypeClass.GetInstance().StartCoroutineSys(PCHGDABLGJD(platformUrlAutoReq, jObject, (string jsonStr) =>
		{
			if (jsonStr == null)
			{
				return;
			}
			try
			{
				JsonData jsonData = JsonMapper.ToObject(jsonStr);
				JsonData jsonData2 = jsonData.get_Item("Code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("[BPTeam] H5 返回非0 Code: " + jsonStr);
				}
				else
				{
					int num = jsonData.get_Item("data").get_Item("party_status").Int;
					int num2 = jsonData.get_Item("data").get_Item("active_status").Int;
					long aOJNGCDLOPL = jsonData.get_Item("data").get_Item("status_last_update_time").Long;
					CS_0024_003C_003E8__locals9._003C_003E4__this.LEMCNFHCOEH = num == 1;
					CS_0024_003C_003E8__locals9._003C_003E4__this.JGHGHENEFBM = num2 == 1;
					CS_0024_003C_003E8__locals9._003C_003E4__this.AOJNGCDLOPL = aOJNGCDLOPL;
					CS_0024_003C_003E8__locals9._003C_003E4__this.NJMHMIIEFHG = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(42303u, null);
					if (CS_0024_003C_003E8__locals9.syncLocal)
					{
						CS_0024_003C_003E8__locals9._003C_003E4__this.JAELJEKGDDP();
					}
					CS_0024_003C_003E8__locals9._003C_003E4__this.GJDHCJDGABH(NKBNNLJBDCN.BPTeam);
				}
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[BPTeam] H5 数据解析失败 [{jsonStr}] {arg}");
			}
		}));
	}

	private void ECLMGHGIMMH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null)
		{
			LoggerHelper.Error("OnAchievementComplete message is null");
			return;
		}
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			LoggerHelper.Error("OnAchievementComplete Content is null");
			return;
		}
		if (FLDDIHDMHEE == null)
		{
			LoggerHelper.Error("OnAchievementComplete m_ActivityList is null");
			return;
		}
		if (LKPKEOCIFAI.BKAONBFOOPJ == null)
		{
			LoggerHelper.Error("OnAchievementComplete listActivityListDatas is null");
			return;
		}
		uint num = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
		foreach (KeyValuePair<uint, ABODIJCIPCF> item in FLDDIHDMHEE)
		{
			uint key = item.Key;
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(key);
			if (dataById == null)
			{
				LoggerHelper.Error("ActivityList表找不到对应的数据：" + key);
			}
			else if (dataById.KHIJMKPBOGI == num)
			{
				DDAHJKGDEJH(key);
			}
		}
		NJGPNKECPHM(num);
	}

	public bool HIIEBPJCGFN(uint BBADBPKMNDA)
	{
		if (!OEDNIKCDIDN(BBADBPKMNDA))
		{
			return false;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		NDDJIBALIAH nDDJIBALIAH = ICPAFLOAAMG(dataById.PAPJDGEPNMB);
		if (nDDJIBALIAH != null && nDDJIBALIAH.KKEACBCCELD(BBADBPKMNDA))
		{
			return false;
		}
		if (!PIKMNEDMNAK(BBADBPKMNDA))
		{
			return true;
		}
		if (nDDJIBALIAH != null)
		{
			return nDDJIBALIAH.FIHBBJAHPIM(BBADBPKMNDA) != 0;
		}
		return false;
	}
}
