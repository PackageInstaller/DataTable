using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Networking;

public class IPEAKAMJFIH : global::IDMLPJNFGGC<IPEAKAMJFIH>
{
	[CompilerGenerated]
	private sealed class EBIDJLHAADP
	{
		public Action<uint> callback;

		public uint phaseId;

		public EBIDJLHAADP()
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

		internal void DFFFDKPCOLG()
		{
			callback?.Invoke(phaseId);
		}
	}

	[CompilerGenerated]
	private sealed class HAHFIBDBHCM
	{
		public IPEAKAMJFIH _003C_003E4__this;

		public Action callback;

		internal void NHHMEPJDCHG(object jsonObj)
		{
			LoggerHelper.Info($">> 平台数据返回:[{jsonObj}]");
			_003C_003E4__this.NDAPLGMFBOL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			try
			{
				if (!(jsonObj is string text))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				LoggerHelper.Info("[RtEvt] json acquired, raw:" + text);
				JsonData jsonData = JsonMapper.ToObject(text).get_Item("Code");
				if (!jsonData.IsInt || jsonData.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
					return;
				}
				_003C_003E4__this.IPOMADEDHPD = callback;
				_003C_003E4__this.EMLNLONLHDK(KOIOGLNOFPH: true);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}

		public HAHFIBDBHCM()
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
	private sealed class LIJFFCLKMKM : IEnumerator<object>, IEnumerator, IDisposable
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
				_ = 2;
				/*Error near IL_0003: Unknown opcode: 0xC7*/;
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
				_ = 2;
				/*Error near IL_0003: Unknown opcode: 0xC7*/;
			}
		}

		[DebuggerHidden]
		public LIJFFCLKMKM(int _003C_003E1__state)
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
				LoggerHelper.Error("[Oss] 下载服务器配置失败！" + _003Cwww_003E5__2.error);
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

	public const int FOIKPADIBCK = 10;

	private uint LNELHJPOFHG;

	private long CHPNAJACCBI;

	private long LNGNBCELHPL;

	private int BKHLENODLIJ;

	private int JGJFLDOKIFL;

	private Dictionary<uint, int> FLOBFIIHNDL = new Dictionary<uint, int>();

	private Dictionary<uint, long> KKCGKNIMMLB = new Dictionary<uint, long>();

	private Dictionary<uint, long> PGOEOCMKPGM = new Dictionary<uint, long>();

	private bool BLEMHENNFOI;

	private uint IANIODDMOEM;

	private uint NDAPLGMFBOL;

	private Action IPOMADEDHPD;

	private HashSet<uint> CPJHAJHAAJJ = new HashSet<uint>();

	private uint ICALFFOMEKL;

	private string LIJMIDLHGOD = "";

	private string CLADHIJOFKB = "";

	private string NHCHNIOBPBC = "";

	private string KJOMFFCELKI = "";

	private const int FLHDEJOAHKM = 6;

	private const int AANLLFPADOO = 2;

	public bool DOHBJNDAPME => BLEMHENNFOI;

	public uint PCIEIPDLPGP()
	{
		if (LNELHJPOFHG != 0)
		{
			return LNELHJPOFHG;
		}
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null && dataById.PAPJDGEPNMB == 37)
			{
				LNELHJPOFHG = dataById.IHCHOJFOAAJ;
				break;
			}
		}
		return LNELHJPOFHG;
	}

	public static string CHHIIJMLDOD()
	{
		return "-";
	}

	[CompilerGenerated]
	private void EBFLJEMGFPL(object DCCCCAHGHOC)
	{
		LoggerHelper.Info($">>平台数据返回:[{DCCCCAHGHOC}]");
		IANIODDMOEM = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		try
		{
			if (!(DCCCCAHGHOC is string text))
			{
				throw new Exception("Acquired data CANNOT convert to json.");
			}
			LoggerHelper.Info("[RtEvt] json acquired, raw:" + text);
			JsonData jsonData = JsonMapper.ToObject(text);
			JsonData jsonData2 = jsonData.get_Item("Code");
			if (!jsonData2.IsInt || jsonData2.Int != 0)
			{
				LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
				return;
			}
			JsonData jsonData3 = jsonData.get_Item("data");
			CHPNAJACCBI = BFGFCHIFGPM(jsonData3, "has_num");
			LNGNBCELHPL = BFGFCHIFGPM(jsonData3, "total_num");
			BKHLENODLIJ = (int)BFGFCHIFGPM(jsonData3, "ticket_num");
			JGJFLDOKIFL = (int)BFGFCHIFGPM(jsonData3, "total_ticket_num");
			FLOBFIIHNDL.Clear();
			KKCGKNIMMLB.Clear();
			PGOEOCMKPGM.Clear();
			foreach (JsonData item in (IEnumerable)jsonData3.get_Item("task_show"))
			{
				uint key = (uint)BFGFCHIFGPM(item, "id");
				int value = (int)BFGFCHIFGPM(item, "num");
				FLOBFIIHNDL.set_Item(key, value);
			}
			foreach (JsonData item2 in (IEnumerable)jsonData3.get_Item("vote_show"))
			{
				uint key2 = (uint)BFGFCHIFGPM(item2, "id");
				long value2 = BFGFCHIFGPM(item2, "num");
				long value3 = BFGFCHIFGPM(item2, "user_num");
				KKCGKNIMMLB.set_Item(key2, value2);
				PGOEOCMKPGM.set_Item(key2, value3);
			}
			BLEMHENNFOI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(42020u, this);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
			if (IPOMADEDHPD != null)
			{
				IPOMADEDHPD();
				IPOMADEDHPD = null;
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public bool LGEJDPNIBMK()
	{
		return BKHLENODLIJ > 0;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public long GBLIKAILDAG()
	{
		return CHPNAJACCBI;
	}

	public void FJDDHFFDAGL(uint AMBEGJFIDFJ, int NNKCDGBGHOM, Action JJKNCOLEFOO = null)
	{
		if (AMBEGJFIDFJ != 0 && NNKCDGBGHOM > 0)
		{
			HINHHAGHBND(AMBEGJFIDFJ, NNKCDGBGHOM, JJKNCOLEFOO);
		}
	}

	public long EBECFOKDHMP(uint AMBEGJFIDFJ)
	{
		if (!PGOEOCMKPGM.TryGetValue(AMBEGJFIDFJ, out var value))
		{
			return 0L;
		}
		return value;
	}

	public void PNPMKEKEMDF()
	{
		string text = CIJDGAJMNNO();
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(593014));
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		OIIOOCMHDAO.AMFGFCBLEDG(2u, PCIEIPDLPGP());
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(text))
		{
			HELGKFALMAF.FJCKNDEFDKB(text, DBCBNIIACHO.OutSourceURL);
		}
	}

	public string CIJDGAJMNNO()
	{
		KJOMFFCELKI = ClientConfig.GetPlatformUrl("raffle_web_url");
		if (!MFOJJCADFLK.FNGCCMMKDEK(KJOMFFCELKI))
		{
			return KJOMFFCELKI + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(MALBFOGMGEN());
		}
		ClientConfig.TryRequireOssResUrl();
		return "";
	}

	public int GJKBMNKADOB()
	{
		return BKHLENODLIJ;
	}

	private void GOLPBABKKKM(Action<object> JJKNCOLEFOO)
	{
		string text = BJHJGNGHJOM();
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(MALBFOGMGEN()))
			{
				LoggerHelper.Error("[Oss] 下载服务器配置失败！Token为空！");
				return;
			}
			JObject jObject = new JObject();
			jObject.set_Item("game_token", (JToken)MALBFOGMGEN());
			GameRootTypeClass.GetInstance().StartCoroutineSys(HGANEBDMHDF(text, jObject, JJKNCOLEFOO));
		}
	}

	public uint GHPIDHILCPA()
	{
		if (LNELHJPOFHG == 0)
		{
			return 0u;
		}
		uint num = (LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(LNELHJPOFHG)?.KJOHMJAAJAD ?? 0) * 3600;
		long num2 = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.INGKKACELNO ?? 0;
		if (num == 0 || num2 == 0L)
		{
			return 0u;
		}
		return (uint)(int)num2 + num;
	}

	public override void NNMHNLKPCHP()
	{
	}

	public string BJHJGNGHJOM()
	{
		string text = KBIGNHDMNJH();
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return "";
		}
		CLADHIJOFKB = text + "/game/info";
		return CLADHIJOFKB;
	}

	public static void HOABBFBJDMA(MGIJNOJKAHI DMLAAAJAFLL, Action<uint> JJKNCOLEFOO)
	{
		EBIDJLHAADP CS_0024_003C_003E8__locals4 = new EBIDJLHAADP();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		if (Singleton<IPEAKAMJFIH>.Instance.GJKBMNKADOB() <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260521));
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			CS_0024_003C_003E8__locals4.phaseId = DMLAAAJAFLL.IHCHOJFOAAJ;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISakuraLotteryVoteDialog, new KKHJIBKEAMF.ECKGGLAEEJH
			{
				MDOEPDEILIN = DMLAAAJAFLL,
				EKNGGLBKLLF = () =>
				{
					CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4.phaseId);
				}
			});
		}
	}

	public long JLOPGGPIGBM()
	{
		return LNGNBCELHPL;
	}

	public void CPMNGIBEBCE()
	{
		CHPNAJACCBI = 114L;
		LNGNBCELHPL = 514L;
		BKHLENODLIJ = 810;
		JGJFLDOKIFL = 1919;
		LKPKEOCIFAI.FAPJEDJJJEP.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.FAPJEDJJJEP.Count; i++)
		{
			MGIJNOJKAHI dataByIndex = LKPKEOCIFAI.FAPJEDJJJEP.GetDataByIndex(i);
			KKCGKNIMMLB.set_Item(dataByIndex.IHCHOJFOAAJ, (long)(i * 10));
			PGOEOCMKPGM.set_Item(dataByIndex.IHCHOJFOAAJ, (long)i);
		}
		BLEMHENNFOI = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(42020u, this);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
	}

	private string MALBFOGMGEN()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	public override void HIEEPMPIBJD()
	{
		BLEMHENNFOI = false;
		LNELHJPOFHG = 0u;
		CHPNAJACCBI = 0L;
		LNGNBCELHPL = 0L;
		BKHLENODLIJ = 0;
		JGJFLDOKIFL = 0;
		FLOBFIIHNDL.Clear();
		PGOEOCMKPGM.Clear();
		KKCGKNIMMLB.Clear();
		LIJMIDLHGOD = "";
		CLADHIJOFKB = "";
		NHCHNIOBPBC = "";
		KJOMFFCELKI = "";
		IANIODDMOEM = 0u;
		NDAPLGMFBOL = 0u;
		IPOMADEDHPD = null;
	}

	private void EMLNLONLHDK(bool KOIOGLNOFPH = false)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (!KOIOGLNOFPH && num - IANIODDMOEM < 6)
		{
			return;
		}
		IANIODDMOEM = num;
		GOLPBABKKKM((object DCCCCAHGHOC) =>
		{
			LoggerHelper.Info($">>平台数据返回:[{DCCCCAHGHOC}]");
			IANIODDMOEM = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			try
			{
				if (!(DCCCCAHGHOC is string text))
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
					JsonData jsonData3 = jsonData.get_Item("data");
					CHPNAJACCBI = BFGFCHIFGPM(jsonData3, "has_num");
					LNGNBCELHPL = BFGFCHIFGPM(jsonData3, "total_num");
					BKHLENODLIJ = (int)BFGFCHIFGPM(jsonData3, "ticket_num");
					JGJFLDOKIFL = (int)BFGFCHIFGPM(jsonData3, "total_ticket_num");
					FLOBFIIHNDL.Clear();
					KKCGKNIMMLB.Clear();
					PGOEOCMKPGM.Clear();
					foreach (JsonData item in (IEnumerable)jsonData3.get_Item("task_show"))
					{
						uint key = (uint)BFGFCHIFGPM(item, "id");
						int value = (int)BFGFCHIFGPM(item, "num");
						FLOBFIIHNDL.set_Item(key, value);
					}
					foreach (JsonData item2 in (IEnumerable)jsonData3.get_Item("vote_show"))
					{
						uint key2 = (uint)BFGFCHIFGPM(item2, "id");
						long value2 = BFGFCHIFGPM(item2, "num");
						long value3 = BFGFCHIFGPM(item2, "user_num");
						KKCGKNIMMLB.set_Item(key2, value2);
						PGOEOCMKPGM.set_Item(key2, value3);
					}
					BLEMHENNFOI = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(42020u, this);
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
					if (IPOMADEDHPD != null)
					{
						IPOMADEDHPD();
						IPOMADEDHPD = null;
					}
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		});
	}

	public long HCDGEMMFNOH(uint AMBEGJFIDFJ, HashSet<uint> AJMCLIAFNIB)
	{
		if (AJMCLIAFNIB.Contains(AMBEGJFIDFJ))
		{
			LoggerHelper.Error($"Phase id {AMBEGJFIDFJ} 父子关系可能存在循环，请检查配置或逻辑");
			return 0L;
		}
		AJMCLIAFNIB.Add(AMBEGJFIDFJ);
		long value = 0L;
		if (OKOBCKHLBCM(AMBEGJFIDFJ))
		{
			foreach (uint item in OHEMNEDLAAM(AMBEGJFIDFJ))
			{
				value += HCDGEMMFNOH(item, AJMCLIAFNIB);
			}
			return value;
		}
		if (!KKCGKNIMMLB.TryGetValue(AMBEGJFIDFJ, out value))
		{
			return 0L;
		}
		return value;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (GOGEODBKPGJ(BBADBPKMNDA))
		{
			return 1u;
		}
		if (LGEJDPNIBMK())
		{
			return 1u;
		}
		return 0u;
	}

	private void HINHHAGHBND(uint IPOKBIOPPHJ, int ANDDHDLBHEC, Action JJKNCOLEFOO = null)
	{
		HAHFIBDBHCM CS_0024_003C_003E8__locals6 = new HAHFIBDBHCM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - NDAPLGMFBOL < 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390238));
			return;
		}
		NDAPLGMFBOL = num;
		PNNGJDDABNH(IPOKBIOPPHJ, ANDDHDLBHEC, (object jsonObj) =>
		{
			LoggerHelper.Info($">> 平台数据返回:[{jsonObj}]");
			CS_0024_003C_003E8__locals6._003C_003E4__this.NDAPLGMFBOL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			try
			{
				if (!(jsonObj is string text))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				LoggerHelper.Info("[RtEvt] json acquired, raw:" + text);
				JsonData jsonData = JsonMapper.ToObject(text).get_Item("Code");
				if (!jsonData.IsInt || jsonData.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
				}
				else
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.IPOMADEDHPD = CS_0024_003C_003E8__locals6.callback;
					CS_0024_003C_003E8__locals6._003C_003E4__this.EMLNLONLHDK(KOIOGLNOFPH: true);
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		});
	}

	public override void AFKBACPDFDO()
	{
	}

	public override void PDMONGPIPCG()
	{
	}

	public int GFDIEMNFLJJ()
	{
		return JGJFLDOKIFL;
	}

	public static List<uint> OHEMNEDLAAM(uint AMBEGJFIDFJ)
	{
		List<uint> list = new List<uint>();
		IIKNGIJCJPD dataById = LKPKEOCIFAI.JCOPBKMKEIK.GetDataById(AMBEGJFIDFJ, ignoreEmpty: true);
		if (dataById == null || !(dataById.BJHIGAPDGBP?.Count > 0))
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			list.Add(item);
		}
		return list;
	}

	private void PNNGJDDABNH(uint IPOKBIOPPHJ, int ANDDHDLBHEC, Action<object> JJKNCOLEFOO)
	{
		string text = MNPFNPBFICB();
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(MALBFOGMGEN()))
			{
				LoggerHelper.Error("[Oss] 下载服务器配置失败！Token为空！");
				return;
			}
			JObject jObject = new JObject();
			jObject.set_Item("game_token", (JToken)MALBFOGMGEN());
			jObject.set_Item("vote_id", (JToken)IPOKBIOPPHJ);
			jObject.set_Item("vote_num", (JToken)ANDDHDLBHEC);
			GameRootTypeClass.GetInstance().StartCoroutineSys(HGANEBDMHDF(text, jObject, JJKNCOLEFOO));
		}
	}

	public override void FCJANODCMOJ()
	{
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PCIEIPDLPGP()))
		{
			EMLNLONLHDK();
		}
	}

	public long HCDGEMMFNOH(uint AMBEGJFIDFJ)
	{
		CPJHAJHAAJJ.Clear();
		return HCDGEMMFNOH(AMBEGJFIDFJ, CPJHAJHAAJJ);
	}

	[IteratorStateMachine(typeof(LIJFFCLKMKM))]
	private IEnumerator HGANEBDMHDF(string FMBBPDFFBOA, JObject HCDCICCMMJF, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LIJFFCLKMKM(0)
		{
			url = FMBBPDFFBOA,
			jData = HCDCICCMMJF,
			callback = JJKNCOLEFOO
		};
	}

	public int IAGFAKLHOJO(uint HNPMAKOFEGO)
	{
		if (FLOBFIIHNDL.TryGetValue(HNPMAKOFEGO, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool GOGEODBKPGJ(uint BBADBPKMNDA)
	{
		LNBPNCBKEPI dataById = LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		return CHPNAJACCBI >= dataById.CEILICJGPNB;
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

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void DKGLGKBNCFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			FCJANODCMOJ();
		}
	}

	public string MNPFNPBFICB()
	{
		string text = KBIGNHDMNJH();
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return "";
		}
		NHCHNIOBPBC = text + "/game/vote";
		return NHCHNIOBPBC;
	}

	public string KBIGNHDMNJH()
	{
		LIJMIDLHGOD = ClientConfig.GetPlatformUrl("raffle_api_url");
		if (!MFOJJCADFLK.FNGCCMMKDEK(LIJMIDLHGOD))
		{
			return LIJMIDLHGOD;
		}
		ClientConfig.TryRequireOssResUrl();
		return "";
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool OKOBCKHLBCM(uint AMBEGJFIDFJ)
	{
		IIKNGIJCJPD dataById = LKPKEOCIFAI.JCOPBKMKEIK.GetDataById(AMBEGJFIDFJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.BJHIGAPDGBP?.Count > 0;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/LotteryV2";
	}
}
