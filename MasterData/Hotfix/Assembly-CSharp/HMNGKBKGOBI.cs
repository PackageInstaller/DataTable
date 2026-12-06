using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class HMNGKBKGOBI : EONNKIDADAH
{
	[CompilerGenerated]
	private sealed class EJPCDJEEICO : IEnumerator<object>, IEnumerator, IDisposable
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
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			}
		}

		[DebuggerHidden]
		public EJPCDJEEICO(int _003C_003E1__state)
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
				LoggerHelper.Info("url: " + url + " para: " + text);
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

	private uint OHFFLGFLCEO = 5u;

	private bool OAKDFAHNGNK;

	private string GBPKDIANKIL;

	private uint IANIODDMOEM;

	private const int FLHDEJOAHKM = 5;

	[IteratorStateMachine(typeof(EJPCDJEEICO))]
	private IEnumerator HGANEBDMHDF(string FMBBPDFFBOA, JObject HCDCICCMMJF, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EJPCDJEEICO(0)
		{
			url = FMBBPDFFBOA,
			jData = HCDCICCMMJF,
			callback = JJKNCOLEFOO
		};
	}

	protected override bool HPEKGOLDKMC()
	{
		base.HPEKGOLDKMC();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool result = false;
		if (MGOMLMNJBOA() && PlayerPrefs.GetInt(DIOJNKKBDNB()) != 1)
		{
			PlayerPrefs.SetInt(DIOJNKKBDNB(), 1);
			AMJLOGNJABH?.SetInteger("Lock", 1);
			result = true;
		}
		else
		{
			GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
			AMJLOGNJABH?.SetInteger("Lock", (num < FEAGEMNHLIM) ? 2 : 0);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > KEBMMDLKJJG)
			{
				AMJLOGNJABH.SetInteger("Lock", 3);
			}
		}
		if (num - IANIODDMOEM < 5)
		{
			return result;
		}
		IANIODDMOEM = num;
		string platformUrlAutoReq = ClientConfig.GetPlatformUrlAutoReq(GBPKDIANKIL);
		JObject jObject = new JObject();
		jObject.set_Item("game_token", (JToken)Singlet<PlatformLoginManager>.Instance.Token);
		GameRootTypeClass.GetInstance().StartCoroutineSys(HGANEBDMHDF(platformUrlAutoReq, jObject, (object DCCCCAHGHOC) =>
		{
			if (!(DCCCCAHGHOC is string text))
			{
				throw new Exception("Acquired data CANNOT convert to json.");
			}
			JsonData jsonData = JsonMapper.ToObject(text);
			JsonData jsonData2 = jsonData.get_Item("Code");
			if (!jsonData2.IsInt || jsonData2.Int != 0)
			{
				LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
				return;
			}
			try
			{
				int num2 = jsonData.get_Item("data").get_Item("data").get_Item("remain_cnt")
					.Int;
				OAKDFAHNGNK = num2 >= 1;
				JKKICAIJMFE.KJKHOEOBEPE(HIIEBPJCGFN());
			}
			catch (Exception)
			{
				LoggerHelper.Error("数据错误 [" + text + "]");
				throw;
			}
		}));
		return result;
	}

	protected override void HPOMOPFMMLA()
	{
		Singleton<MDHHALCJLON>.Instance.CPMBMEMLAML(FFEKBIMOLKK);
		string platformUrl = ClientConfig.GetPlatformUrl(BLFOEJILJML.KHPHBMHEKFE);
		if (platformUrl == null)
		{
			ClientConfig.TryRequireOssResUrl();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		OIIOOCMHDAO.AMFGFCBLEDG(OHFFLGFLCEO);
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
	}

	protected override bool GMGDHOOCDEN()
	{
		return OAKDFAHNGNK;
	}

	public HMNGKBKGOBI(uint IHCHOJFOAAJ, uint OHFFLGFLCEO = 5u, string GBPKDIANKIL = "h5levasitup_api_url")
		: base(IHCHOJFOAAJ)
	{
		this.OHFFLGFLCEO = OHFFLGFLCEO;
		this.GBPKDIANKIL = GBPKDIANKIL;
	}

	protected unsafe override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((object)/*Error near IL_0006: Stack underflow*/ != this)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)(nint)(/*Error near IL_0007: Stack underflow*/ * /*Error near IL_0007: Stack underflow*/);
		/*Error near IL_0008: Invalid calli metadata token*/;
	}

	[CompilerGenerated]
	private void MJMGDJOEJGM(object DCCCCAHGHOC)
	{
		if (!(DCCCCAHGHOC is string text))
		{
			throw new Exception("Acquired data CANNOT convert to json.");
		}
		JsonData jsonData = JsonMapper.ToObject(text);
		JsonData jsonData2 = jsonData.get_Item("Code");
		if (!jsonData2.IsInt || jsonData2.Int != 0)
		{
			LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
			return;
		}
		try
		{
			int num = jsonData.get_Item("data").get_Item("data").get_Item("remain_cnt")
				.Int;
			OAKDFAHNGNK = num >= 1;
			JKKICAIJMFE.KJKHOEOBEPE(HIIEBPJCGFN());
		}
		catch (Exception)
		{
			LoggerHelper.Error("数据错误 [" + text + "]");
			throw;
		}
	}
}
