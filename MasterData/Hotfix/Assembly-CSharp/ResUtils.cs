using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LitJson;
using LogEngine;
using StaticTable;
using UnityEngine;
using UnityEngine.Networking;

public static class ResUtils
{
	public enum EKOAHJMFEOO
	{
		USE_LeBian,
		Custom_AllRes,
		Custom_SmallPack,
		Custom_Compatible,
		Custom_BackgroundDownload
	}

	public enum HMHJCNKKCLJ
	{
		Table = 2,
		Res = 4,
		Code = 8,
		Binary = 0x10
	}

	public enum BGPNJHHAIDC
	{
		None,
		Downing,
		End
	}

	public enum HALJBLCHNNH
	{
		None,
		Deleted,
		Deleting
	}

	public enum KMEPOBHIEGG
	{
		None,
		Downloading,
		Finish
	}

	public enum APJHBOLHAGN
	{
		Finish,
		SkipDownload
	}

	[CompilerGenerated]
	private sealed class BGMGADIMANI
	{
		public Action<bool> callback;

		public BGMGADIMANI()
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

		internal void PJCKKGCNJII(int preResVersion, bool canUpdate)
		{
			if (canUpdate)
			{
				callback?.Invoke(obj: true);
			}
			else
			{
				callback?.Invoke(GJHFEEPGKFP());
			}
		}
	}

	[CompilerGenerated]
	private sealed class NAHNPBCNFIO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<int> callback;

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
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
			}
		}

		[DebuggerHidden]
		public NAHNPBCNFIO(int _003C_003E1__state)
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
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				string uri = ClientConfig.ReqResUrl + "&t=" + DateTime.Now.Ticks;
				_003Cwww_003E5__2 = UnityWebRequest.Get(uri);
				_003Cwww_003E5__2.SendWebRequest();
				break;
			}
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
				_003Cwww_003E5__2.Dispose();
				callback?.Invoke(0);
				return false;
			}
			string text = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			int obj = 0;
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					JsonData jsonData = JsonMapper.ToObject(text).get_Item("data").get_Item("PreDownloadResVersion");
					if (jsonData != null)
					{
						obj = jsonData.Int;
					}
				}
			}
			catch (Exception)
			{
			}
			callback?.Invoke(obj);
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
	private sealed class LDMMJFHJEKB
	{
		public Action<int, bool> callBack;

		public LDMMJFHJEKB()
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

		internal void EKLHNKHHCFJ(int preResVersion)
		{
			bool arg = GPPIEKLLEGG(preResVersion);
			callBack?.Invoke(preResVersion, arg);
		}
	}

	private static bool GAPOLINMBDG;

	public static string GCIEDNMFHND = "0";

	public static string CEILOCIKAFC = "0";

	public static bool JKNJNCPPHFL;

	public static EKOAHJMFEOO LPFGDLLICLH = EKOAHJMFEOO.Custom_AllRes;

	public static bool JOANPPBCFOH = false;

	public static bool MKCFABHIPHI = false;

	public static bool PNNALBIAHDM = false;

	public static string EOIHAILPIJJ = "DeleteCriwareVoice";

	public static string KLFAIGOGECA = "DeleteBarrackAnim";

	public static string GCHAHOAKLCP = "DeleteStoryChapter";

	public static string PPEBNENEPAH = "AutoDeleteStoryChapter";

	public static string ANGNFCIMLPC = "AutoDeletePastTimeLimitChapterKey";

	public static string CGCMFKDBFJI = "Version_Ex1.bin";

	public static string CBDKFDBOFKE = "DownloadVoiceState";

	public static string CKOOIGLPLAL = "PreDownloadResVersion";

	public static int BBHNAIEALAD = 0;

	public static bool MNEAMPHDGCL = false;

	public static bool OFPOMFIEMHO = false;

	public static bool LCPOMFCJBPK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static void PDMNIFOLHCD(HALJBLCHNNH DCNCKLOKFJM)
	{
		GameSettingConfig.SetInt(KLFAIGOGECA, (int)DCNCKLOKFJM);
	}

	public static bool FDFCDIPGPNF(string LPDEJPJJGNE)
	{
		List<string> list = KEDDAJKHPEF();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return list.Contains(LPDEJPJJGNE);
	}

	public static bool BDHJAKNLDDJ()
	{
		if (LPFGDLLICLH == EKOAHJMFEOO.USE_LeBian)
		{
			return KFJBADPFJEA();
		}
		if (LPFGDLLICLH == EKOAHJMFEOO.Custom_SmallPack)
		{
			return OMOALGMEKJC();
		}
		return false;
	}

	public static bool FAIJBBDDMPC(string OICLNGFHCKK, DDDLCOPCDDI HCKINKFIMJM)
	{
		if (HCKINKFIMJM == null)
		{
			return false;
		}
		if (GameSettingConfig.GetInt(KLFAIGOGECA) != 0)
		{
			List<string> list = HCKINKFIMJM.AMKCKOJFGLI();
			string[] array = OICLNGFHCKK.Split('/');
			if (array.Length == 2 && list.Contains(array[1]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool KFJBADPFJEA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void JDGMAGAEMFP(string OICLNGFHCKK, APJHBOLHAGN DCNCKLOKFJM)
	{
		string attr = string.Empty;
		if (OICLNGFHCKK.StartsWith("JP", StringComparison.Ordinal))
		{
			attr = CBDKFDBOFKE + 1;
		}
		else if (OICLNGFHCKK.StartsWith("KR", StringComparison.Ordinal))
		{
			attr = CBDKFDBOFKE + 2;
		}
		else if (OICLNGFHCKK.StartsWith("CN", StringComparison.Ordinal))
		{
			attr = CBDKFDBOFKE + 0;
		}
		if (GameSettingConfig.GetInt(attr) != (int)DCNCKLOKFJM)
		{
			GameSettingConfig.SetInt(attr, (int)DCNCKLOKFJM);
		}
	}

	public static void HPPIBFHOGOO(int DCNCKLOKFJM)
	{
		GameSettingConfig.SetInt(PPEBNENEPAH, DCNCKLOKFJM);
	}

	[IteratorStateMachine(typeof(NAHNPBCNFIO))]
	public static IEnumerator HLAEGMBHMHK(Action<int> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NAHNPBCNFIO(0)
		{
			callback = JJKNCOLEFOO
		};
	}

	public static bool GIDIEEGAFIH(string KHJGKCLDAFM, string CLGOIOEBBPA)
	{
		if (string.IsNullOrEmpty(KHJGKCLDAFM))
		{
			return false;
		}
		if (KHJGKCLDAFM.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
		{
			string[] array = KHJGKCLDAFM.Split(':');
			if (array.Length != 2)
			{
				return false;
			}
			string path = Path.Combine(CLGOIOEBBPA, array[0]);
			if (!File.Exists(path))
			{
				return false;
			}
			if (!long.TryParse(array[1], out var result))
			{
				return false;
			}
			try
			{
				using FileStream fileStream = File.OpenRead(path);
				long length = fileStream.Length;
				if (result != length)
				{
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		return true;
	}

	public static bool GAIEHAJJFDC()
	{
		if (GameSettingConfig.GetInt("BackgroundDownload") == 2)
		{
			return true;
		}
		return false;
	}

	public static bool GJHFEEPGKFP()
	{
		if (AMCEDIBOBLD())
		{
			return true;
		}
		if (CEGHPLBEHPP().Count != 0)
		{
			return true;
		}
		List<string> list = KEDDAJKHPEF();
		if (list != null && list.Count > 0)
		{
			return true;
		}
		return false;
	}

	public static void BOODEJGGHLB()
	{
		string title = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(64L).NHIJNFCHPLL);
		string content = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(260265L).NHIJNFCHPLL);
		MessageBox.ShowTopMessageBox(title, content, null, (object obj) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0007: Stack underflow*/ > (/*Error near IL_0002: Stack underflow*/ & 3))
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_000a: Stack underflow*/ != ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}, null, -100, showCancelButton: false);
	}

	public static bool LIBOACOGEDH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static string IAMMFOCFIFE()
	{
		int major = ClientConfig.ClientVersion.Major;
		int minor = ClientConfig.ClientVersion.Minor;
		int client = ClientConfig.ClientVersion.Client;
		string gCIEDNMFHND = GCIEDNMFHND;
		int code = ClientConfig.ResVersion.Code;
		return $"{major}.{minor}.{client}.{gCIEDNMFHND}.{code}";
	}

	public static bool DEHNAOMANPC(List<OKEHCODINGJ> FINDPKFBIKK)
	{
		if (!OOMNFNAKDCN())
		{
			return true;
		}
		bool result = true;
		foreach (OKEHCODINGJ item in FINDPKFBIKK)
		{
			if (JBFDNHAOHCH(item) != HALJBLCHNNH.None)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static HALJBLCHNNH JBFDNHAOHCH(OKEHCODINGJ BFPGEPIOIEP)
	{
		string text = GameSettingConfig.GetString(GCHAHOAKLCP);
		if (string.IsNullOrEmpty(text))
		{
			return HALJBLCHNNH.None;
		}
		string[] source = text.Split(';');
		if (!string.IsNullOrEmpty(BFPGEPIOIEP.OFEDDAGDKCK) && source.Contains(BFPGEPIOIEP.OFEDDAGDKCK))
		{
			return HALJBLCHNNH.Deleted;
		}
		if (!string.IsNullOrEmpty(BFPGEPIOIEP.DOBALGKGNCM) && source.Contains(BFPGEPIOIEP.DOBALGKGNCM))
		{
			return HALJBLCHNNH.Deleted;
		}
		return HALJBLCHNNH.None;
	}

	public static APJHBOLHAGN HMHAHCPCAGL(int LEMFLOLEKCJ)
	{
		return (APJHBOLHAGN)GameSettingConfig.GetInt(CBDKFDBOFKE + LEMFLOLEKCJ);
	}

	public static bool LICEGJMOEDD(uint JBNLGMDCFFI)
	{
		if (!OOMNFNAKDCN())
		{
			return true;
		}
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById != null)
		{
			uint item = dataById.MGKMNPILIHJ;
			foreach (OKEHCODINGJ item2 in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
			{
				if (item2.OJKIBICLLHK.Contains(item))
				{
					if (JBFDNHAOHCH(item2) != HALJBLCHNNH.None)
					{
						return false;
					}
					break;
				}
			}
		}
		return true;
	}

	public static int GHMFKDKJHMB()
	{
		return GameSettingConfig.GetInt(ANGNFCIMLPC);
	}

	public static bool GKKNBNCDMJP()
	{
		if (BIJMABGGMLO())
		{
			return true;
		}
		if (OGPNCKGPGKO())
		{
			return true;
		}
		if (HINKOMFKEFD(HFDANDHOJAN: false))
		{
			return true;
		}
		if (FAGCAHAMJMP())
		{
			return true;
		}
		return false;
	}

	public static bool OEDEGHBNDHD(string KMLIJMOLDBD)
	{
		List<string> list = LPCHPJABBJC();
		bool result = false;
		foreach (string item in list)
		{
			if (KMLIJMOLDBD.StartsWith(item))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool KHKMIMCKGOI(string OICLNGFHCKK)
	{
		if (OICLNGFHCKK.StartsWith("JP", StringComparison.Ordinal) || OICLNGFHCKK.StartsWith("KR", StringComparison.Ordinal) || OICLNGFHCKK.StartsWith("CN", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	public static List<DMKMMCGGAKC> CEGHPLBEHPP()
	{
		List<DMKMMCGGAKC> list = new List<DMKMMCGGAKC>();
		if (NFDOFMFDMBG(0) != HALJBLCHNNH.None)
		{
			list.Add(DMKMMCGGAKC.CN);
		}
		if (NFDOFMFDMBG(1) != HALJBLCHNNH.None)
		{
			list.Add(DMKMMCGGAKC.JA_JP);
		}
		if (NFDOFMFDMBG(2) != HALJBLCHNNH.None)
		{
			list.Add(DMKMMCGGAKC.KO_KR);
		}
		return list;
	}

	public static void BBGNGFCPDHP(int DCNCKLOKFJM)
	{
		GameSettingConfig.SetInt(ANGNFCIMLPC, DCNCKLOKFJM);
	}

	public static bool NPEHJKNKKEA(bool CFHHHAOOJAL)
	{
		if (CFHHHAOOJAL)
		{
			if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB() || KECMOMBLHJL.DDKKIEHMBEG)
			{
				return false;
			}
			return true;
		}
		if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB() || KECMOMBLHJL.DDKKIEHMBEG || !(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI))
		{
			return false;
		}
		return true;
	}

	public static bool PKMENJKDGGG(int LEMFLOLEKCJ)
	{
		if (GameSettingConfig.GetInt(EOIHAILPIJJ + LEMFLOLEKCJ) == 0)
		{
			if (HMHAHCPCAGL(LEMFLOLEKCJ) == APJHBOLHAGN.SkipDownload)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static void GPPIEKLLEGG(Action<int, bool> LBMGENDDBAI)
	{
		LDMMJFHJEKB CS_0024_003C_003E8__locals2 = new LDMMJFHJEKB();
		CS_0024_003C_003E8__locals2.callBack = LBMGENDDBAI;
		GameRoot.Instance.StartCoroutineSys(HLAEGMBHMHK((int preResVersion) =>
		{
			bool arg = GPPIEKLLEGG(preResVersion);
			CS_0024_003C_003E8__locals2.callBack?.Invoke(preResVersion, arg);
		}));
	}

	public static HALJBLCHNNH CFFKNBEKIKM()
	{
		return (HALJBLCHNNH)GameSettingConfig.GetInt(KLFAIGOGECA);
	}

	public static bool PGMMPLOMAHH()
	{
		if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
		{
			return true;
		}
		return false;
	}

	public static string JOGKGHGHEOG()
	{
		int major = ClientConfig.ClientVersion.Major;
		int minor = ClientConfig.ClientVersion.Minor;
		int client = ClientConfig.ClientVersion.Client;
		string cEILOCIKAFC = CEILOCIKAFC;
		int res = ClientConfig.ResVersion.Res;
		return $"{major}.{minor}.{client}.{cEILOCIKAFC}.{res}";
	}

	public static void LBFEOLIAHPE(MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD, ulong MICLJJNHJEA)
	{
		string arg = PAPCJAMLOBH(MICLJJNHJEA);
		string content = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104303), arg);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, GJLMBIAACPN, BJCDOJOJFDD);
	}

	public static string FCNBJEIGJLK(float GMLNMKJCLGK)
	{
		float num = GMLNMKJCLGK / 1024f / 1024f;
		if (num < 1f)
		{
			return $"{Mathf.CeilToInt(num * 1024f)}KB/S";
		}
		if (num < 1024f)
		{
			return $"{Mathf.CeilToInt(num)}MB/S";
		}
		return $"{Mathf.CeilToInt(num)}GB/S";
	}

	public static bool OOMNFNAKDCN()
	{
		return ResUpdateConfig.Instance.updateSource == HEJCIMGNHCH.E_Addressable_RemoteAB;
	}

	public static bool FAGCAHAMJMP()
	{
		if (ClientConfig.BinaryVersion == null)
		{
			return false;
		}
		if (ResUpdateConfig.Instance.updateSource != HEJCIMGNHCH.E_Addressable_RemoteAB)
		{
			return false;
		}
		string text = GameSettingConfig.GetString("DownlodBinaryData");
		string value = ClientConfig.BinaryVersion.ToString();
		bool flag = JPKJIPCMDHA(HMHJCNKKCLJ.Binary);
		if (text.Equals(value) & flag)
		{
			return false;
		}
		return true;
	}

	public static bool GCIHJECFOAD(string GDOKHMHOCKH)
	{
		string text = GameSettingConfig.GetString(GDOKHMHOCKH);
		string value = JOGKGHGHEOG();
		bool flag = JPKJIPCMDHA(HMHJCNKKCLJ.Res);
		if (text.Equals(value) & flag)
		{
			return false;
		}
		return true;
	}

	public static bool GBCBLINHMPO()
	{
		if (!OOMNFNAKDCN())
		{
			return false;
		}
		string path = CJKFDPLKFIL();
		if (!Directory.Exists(path))
		{
			return false;
		}
		int num = 0;
		try
		{
			string[] array = GameSettingConfig.GetString(CKOOIGLPLAL, "0:0)").Split(':');
			if (array.Length == 2)
			{
				num = array[0].BGEHJPHGIKO();
			}
			if (num != 0 && ClientConfig.ResVersion.Res >= num)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		if (num == 0 && Directory.GetFiles(path, "*", SearchOption.AllDirectories).Length != 0)
		{
			return true;
		}
		return false;
	}

	public static bool JPDAPBAGOOJ(OKEHCODINGJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		if (OIAPNLFMIFI.ACFFDNHHDGH == 0L || OIAPNLFMIFI.EIDLLAIHCCC == 0L)
		{
			return true;
		}
		if (OIAPNLFMIFI.ACFFDNHHDGH > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() || OIAPNLFMIFI.EIDLLAIHCCC < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			return false;
		}
		return true;
	}

	public static bool HMMDDEJBLCE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool OMOALGMEKJC()
	{
		if (GHGIILHEKGI())
		{
			return true;
		}
		return false;
	}

	public static HALJBLCHNNH NFDOFMFDMBG(int LEMFLOLEKCJ)
	{
		return (HALJBLCHNNH)GameSettingConfig.GetInt(EOIHAILPIJJ + LEMFLOLEKCJ);
	}

	public static bool GHGIILHEKGI()
	{
		if (LPFGDLLICLH == EKOAHJMFEOO.Custom_Compatible)
		{
			return false;
		}
		return GCIHJECFOAD("CacheResVersion");
	}

	public static bool JEIECDHIJAK(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ == 0)
		{
			return true;
		}
		AKDKJKAILNF dataById = LKPKEOCIFAI.AIPELNJKMBO.GetDataById(PAPNJOHELJJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		uint item = dataById.MGKMNPILIHJ;
		foreach (OKEHCODINGJ item2 in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
		{
			if (item2.OJKIBICLLHK.Contains(item))
			{
				if (JBFDNHAOHCH(item2) != HALJBLCHNNH.None)
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public static List<string> KEDDAJKHPEF()
	{
		if (!OOMNFNAKDCN())
		{
			return null;
		}
		string text = GameSettingConfig.GetString(GCHAHOAKLCP);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		List<string> list = text.Split(';').ToList();
		try
		{
			LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
			List<string> list2 = new List<string>();
			foreach (OKEHCODINGJ item2 in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
			{
				if (item2.PAPJDGEPNMB != 4)
				{
					if (!string.IsNullOrEmpty(item2.OFEDDAGDKCK))
					{
						list2.Add(item2.OFEDDAGDKCK);
					}
					if (!string.IsNullOrEmpty(item2.DOBALGKGNCM))
					{
						list2.Add(item2.DOBALGKGNCM);
					}
				}
			}
			bool flag = false;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				string item = list.get_Item(num);
				if (!list2.Contains(item))
				{
					list.RemoveAt(num);
					flag = true;
				}
			}
			if (flag)
			{
				string text2 = string.Empty;
				foreach (string item3 in list)
				{
					if (!MFOJJCADFLK.FNGCCMMKDEK(item3))
					{
						text2 = text2 + item3 + ";";
					}
				}
				GameSettingConfig.SetString(GCHAHOAKLCP, text2);
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static bool OGPNCKGPGKO()
	{
		if (!OOMNFNAKDCN())
		{
			return false;
		}
		if (LPFGDLLICLH == EKOAHJMFEOO.Custom_Compatible)
		{
			return false;
		}
		if (OFPOMFIEMHO || GCIHJECFOAD("CacheResVersion"))
		{
			return true;
		}
		return false;
	}

	public static void FGEGOENLNND(DMKMMCGGAKC LEMFLOLEKCJ, HALJBLCHNNH DCNCKLOKFJM)
	{
		GameSettingConfig.SetInt(EOIHAILPIJJ + (int)LEMFLOLEKCJ, (int)DCNCKLOKFJM);
	}

	public static void CKECBFIMIAE(OKEHCODINGJ OIAPNLFMIFI, HALJBLCHNNH DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM == HALJBLCHNNH.None)
		{
			string text = GameSettingConfig.GetString(GCHAHOAKLCP);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			List<string> list = text.Split(';').ToList();
			if (!string.IsNullOrEmpty(OIAPNLFMIFI.OFEDDAGDKCK) && list.Contains(OIAPNLFMIFI.OFEDDAGDKCK))
			{
				list.Remove(OIAPNLFMIFI.OFEDDAGDKCK);
			}
			if (!string.IsNullOrEmpty(OIAPNLFMIFI.DOBALGKGNCM) && list.Contains(OIAPNLFMIFI.DOBALGKGNCM))
			{
				list.Remove(OIAPNLFMIFI.DOBALGKGNCM);
			}
			string text2 = string.Empty;
			foreach (string item in list)
			{
				if (!MFOJJCADFLK.FNGCCMMKDEK(item))
				{
					text2 = text2 + item + ";";
				}
			}
			GameSettingConfig.SetString(GCHAHOAKLCP, text2);
			return;
		}
		List<string> list2 = GameSettingConfig.GetString(GCHAHOAKLCP).Split(';').ToList();
		if (!string.IsNullOrEmpty(OIAPNLFMIFI.OFEDDAGDKCK) && !list2.Contains(OIAPNLFMIFI.OFEDDAGDKCK))
		{
			list2.Add(OIAPNLFMIFI.OFEDDAGDKCK);
		}
		if (!string.IsNullOrEmpty(OIAPNLFMIFI.DOBALGKGNCM) && !list2.Contains(OIAPNLFMIFI.DOBALGKGNCM))
		{
			list2.Add(OIAPNLFMIFI.DOBALGKGNCM);
		}
		string text3 = string.Empty;
		foreach (string item2 in list2)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(item2))
			{
				text3 = text3 + item2 + ";";
			}
		}
		GameSettingConfig.SetString(GCHAHOAKLCP, text3);
	}

	public static bool EGPAAEHCNBF()
	{
		if (!AMCEDIBOBLD())
		{
			return true;
		}
		if (CEGHPLBEHPP().Count == 0)
		{
			return true;
		}
		List<string> list = KEDDAJKHPEF();
		if (list == null || list.Count == 0)
		{
			return true;
		}
		LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
		foreach (OKEHCODINGJ item in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
		{
			if (item.PAPJDGEPNMB != 4 && ((item.PAPJDGEPNMB != 3 && item.PAPJDGEPNMB != 2 && item.PAPJDGEPNMB != 1) || JPDAPBAGOOJ(item)) && JBFDNHAOHCH(item) == HALJBLCHNNH.None)
			{
				return true;
			}
		}
		return false;
	}

	public static bool JPKJIPCMDHA(HMHJCNKKCLJ GEGHENLENEF)
	{
		return ((uint)GameSettingConfig.GetInt("PhaseUpdatFinish") & (uint)GEGHENLENEF) == 0;
	}

	public static bool PCLCDMJEBFB(string OICLNGFHCKK)
	{
		switch (Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL)
		{
		case 1:
			if (OICLNGFHCKK.StartsWith("JP", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 2:
			if (OICLNGFHCKK.StartsWith("KR", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 0:
			if (OICLNGFHCKK.StartsWith("CN", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static bool AMCEDIBOBLD()
	{
		if (GameSettingConfig.GetInt(KLFAIGOGECA) != 0)
		{
			return true;
		}
		return false;
	}

	public static string PAPCJAMLOBH(ulong MICLJJNHJEA)
	{
		float num = (float)MICLJJNHJEA / 1024f;
		if (num < 1024f)
		{
			return $"{num:N1}KB";
		}
		float num2 = num / 1024f;
		if (num2 < 1024f)
		{
			return $"{num2:N1}MB";
		}
		float num3 = num2 / 1024f;
		if (num3 < 1024f)
		{
			return $"{num3:N1}GB";
		}
		float num4 = num3 / 1024f;
		return $"{num4:N1}TB";
	}

	public static List<string> LPCHPJABBJC()
	{
		List<string> list = new List<string>();
		if (NFDOFMFDMBG(0) != HALJBLCHNNH.None)
		{
			list.Add("CN");
		}
		if (NFDOFMFDMBG(1) != HALJBLCHNNH.None)
		{
			list.Add("JP");
		}
		if (NFDOFMFDMBG(2) != HALJBLCHNNH.None)
		{
			list.Add("KR");
		}
		return list;
	}

	public static string GetGetClientVersion()
	{
		string text = ClientConfig.ClientVersion.Major.ToString();
		string text2 = ClientConfig.ClientVersion.Minor.ToString();
		string text3 = ClientConfig.ClientVersion.Client.ToString();
		string text4 = GameSettingConfig.GetString("CacheResVersion", "0");
		string text5 = GameSettingConfig.GetString("CodeResVersion", "0");
		string text6 = GameSettingConfig.GetString("DownlodBinaryData", "0");
		if (string.IsNullOrEmpty(text4))
		{
			text4 = ClientConfig.ClientVersion.Res.ToString();
		}
		else
		{
			string[] array = text4.Split('.');
			text4 = ((array.Length != 5) ? "0" : array[4]);
		}
		if (string.IsNullOrEmpty(text5))
		{
			text5 = ClientConfig.ClientVersion.Code.ToString();
		}
		else
		{
			string[] array2 = text5.Split('.');
			text5 = ((array2.Length != 5) ? "0" : array2[4]);
		}
		if (string.IsNullOrEmpty(text6))
		{
			text6 = "0";
		}
		else
		{
			string[] array3 = text6.Split('.');
			text6 = ((array3.Length != 4) ? "0" : array3[3]);
		}
		return text + "." + text2 + "." + text3 + "." + text5 + "." + text4 + "." + text6;
	}

	public static string CJKFDPLKFIL()
	{
		return Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA.TrimEnd('/') + "_PreDownloadRes");
	}

	public static void MMJKOOIKFBA(HMHJCNKKCLJ GEGHENLENEF, bool DCNCKLOKFJM)
	{
		int num = GameSettingConfig.GetInt("PhaseUpdatFinish");
		int num2 = 0;
		foreach (object value in Enum.GetValues(typeof(HMHJCNKKCLJ)))
		{
			if ((HMHJCNKKCLJ)value == GEGHENLENEF)
			{
				if (!DCNCKLOKFJM)
				{
					num2 |= (int)GEGHENLENEF;
				}
			}
			else
			{
				num2 |= num & (int)value;
			}
		}
		GameSettingConfig.SetInt("PhaseUpdatFinish", num2);
	}

	public static KMEPOBHIEGG POLCJAFBJDB(int KOICKEOAEEA)
	{
		string text = GameSettingConfig.GetString(CKOOIGLPLAL, "0:0)");
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return KMEPOBHIEGG.None;
		}
		string[] array = text.Split(':');
		if (array.Length == 2)
		{
			int num = array[0].BGEHJPHGIKO();
			int result = array[1].BGEHJPHGIKO();
			if (KOICKEOAEEA > num)
			{
				return KMEPOBHIEGG.None;
			}
			if (KOICKEOAEEA == num)
			{
				return (KMEPOBHIEGG)result;
			}
			return KMEPOBHIEGG.None;
		}
		return KMEPOBHIEGG.None;
	}

	public static bool GPPIEKLLEGG(int BIDCOJIFAPD)
	{
		if (BIDCOJIFAPD == 0 || ClientConfig.ResVersion.Res >= BIDCOJIFAPD)
		{
			return false;
		}
		if (POLCJAFBJDB(BIDCOJIFAPD) != KMEPOBHIEGG.Finish)
		{
			return true;
		}
		return false;
	}

	public static void HEMKCAPNJHH()
	{
		if (GAPOLINMBDG)
		{
			return;
		}
		try
		{
			string path = "BuiltIn.cfg";
			if (!BetterStreamingAssets.FileExists(path))
			{
				return;
			}
			JKNJNCPPHFL = true;
			string[] array = BetterStreamingAssets.ReadAllLines(path);
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string[] array2 = text.Split('=');
				if (array2.Length != 2)
				{
					continue;
				}
				int result2;
				if (text.Contains("SmallPackagMode"))
				{
					string text2 = array2[1];
					if (!text2.Equals("Lebian"))
					{
						if (text2.Equals("Custom_Small_Package_1"))
						{
							LPFGDLLICLH = EKOAHJMFEOO.Custom_AllRes;
						}
						else if (!text2.Equals("Custom_Small_Package_2") && text2.Equals("Custom_Small_Package_3"))
						{
							LPFGDLLICLH = EKOAHJMFEOO.Custom_Compatible;
						}
					}
				}
				else if (text.Contains("ResVersion"))
				{
					if (int.TryParse(array2[1], out var result))
					{
						CEILOCIKAFC = result.ToString();
					}
				}
				else if (text.Contains("CodeVersion") && int.TryParse(array2[1], out result2))
				{
					GCIEDNMFHND = result2.ToString();
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(" InitBuiltIndCfg Error " + ex.Message);
		}
		finally
		{
			GAPOLINMBDG = true;
		}
	}

	public static bool BBLFNDLGGAL(bool HFDANDHOJAN = true)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool BIJMABGGMLO()
	{
		string text = GameSettingConfig.GetString("CodeResVersion", "0");
		string text2 = IAMMFOCFIFE();
		bool flag = ResUpdateConfig.Instance.updateSource == HEJCIMGNHCH.E_Addressable_RemoteAB;
		bool flag2 = JPKJIPCMDHA(HMHJCNKKCLJ.Code);
		if (!flag)
		{
			return false;
		}
		if (!flag2)
		{
			return true;
		}
		if (string.Equals(text, text2))
		{
			return false;
		}
		string[] array = text.Split('.');
		if (array.Length != 5)
		{
			return true;
		}
		try
		{
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			string text3 = array[3];
			int num4 = int.Parse(array[4]);
			if (num == ClientConfig.ClientVersion.Major && num2 == ClientConfig.ClientVersion.Minor && num3 == ClientConfig.ClientVersion.Client && num4 == ClientConfig.ResVersion.Code && text3 == "0" && GCIEDNMFHND != "0")
			{
				GameSettingConfig.SetString("CodeResVersion", text2);
				return false;
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("Code Compare Error: " + ex.Message);
		}
		return true;
	}

	public static void JDGMAGAEMFP(int LEMFLOLEKCJ, APJHBOLHAGN DCNCKLOKFJM)
	{
		string attr = CBDKFDBOFKE + LEMFLOLEKCJ;
		if (GameSettingConfig.GetInt(attr) != (int)DCNCKLOKFJM)
		{
			GameSettingConfig.SetInt(attr, (int)DCNCKLOKFJM);
		}
	}

	public static bool JEIECDHIJAK(HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (!OOMNFNAKDCN())
		{
			return true;
		}
		if (PLIAKPIMEOB == null)
		{
			return true;
		}
		return JEIECDHIJAK(PLIAKPIMEOB.IHCHOJFOAAJ);
	}

	public static int ICDAKPLEGLB()
	{
		return GameSettingConfig.GetInt(PPEBNENEPAH);
	}

	public static void LDFLAPFAGKJ(int CIKJEHLNBCI, KMEPOBHIEGG DCNCKLOKFJM)
	{
		GameSettingConfig.SetString(CKOOIGLPLAL, $"{CIKJEHLNBCI}:{(int)DCNCKLOKFJM}");
	}

	public static bool HINKOMFKEFD(bool HFDANDHOJAN = true)
	{
		string text = GameSettingConfig.GetString("StcTableVersion");
		string stcTableVersion = ClientConfig.StcTableVersion;
		bool flag = BBLFNDLGGAL(HFDANDHOJAN);
		if (HMMDDEJBLCE())
		{
			return false;
		}
		bool flag2 = JPKJIPCMDHA(HMHJCNKKCLJ.Table);
		if ((text.Equals(stcTableVersion) && !flag) & flag2)
		{
			return false;
		}
		return true;
	}

	public static void GJHFEEPGKFP(Action<bool> JJKNCOLEFOO)
	{
		BGMGADIMANI bGMGADIMANI = new BGMGADIMANI();
		bGMGADIMANI.callback = JJKNCOLEFOO;
		GPPIEKLLEGG((int preResVersion, bool canUpdate) =>
		{
			if (canUpdate)
			{
				bGMGADIMANI.callback?.Invoke(obj: true);
			}
			else
			{
				bGMGADIMANI.callback?.Invoke(GJHFEEPGKFP());
			}
		});
	}

	public static HALJBLCHNNH JBFDNHAOHCH(uint JBNLGMDCFFI)
	{
		LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
		List<OKEHCODINGJ> list = LKPKEOCIFAI.OOBIKNFMOIL.GetList();
		OKEHCODINGJ oKEHCODINGJ = null;
		foreach (OKEHCODINGJ item in list)
		{
			if (item.KHGIFNELEKF.Contains(JBNLGMDCFFI))
			{
				oKEHCODINGJ = item;
				break;
			}
		}
		if (oKEHCODINGJ == null)
		{
			return HALJBLCHNNH.None;
		}
		return JBFDNHAOHCH(oKEHCODINGJ);
	}
}
