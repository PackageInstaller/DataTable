using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class BPDMDHFJILB
{
	[CompilerGenerated]
	private sealed class HLKPLPBEJNE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RequestData req;

		public BPDMDHFJILB _003C_003E4__this;

		public KLMKIFEIBDA REQ_TYPE;

		private UnityWebRequest _003Cuwr_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public HLKPLPBEJNE(int _003C_003E1__state)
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
			BPDMDHFJILB bPDMDHFJILB = _003C_003E4__this;
			string text3;
			string value;
			string text2;
			byte[] bytes;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				typeof(JsonSerializerSettings).GetMethod("set_NullValueHandling").Invoke(jsonSerializerSettings, new object[1] { NullValueHandling.Ignore });
				text3 = JsonConvert.SerializeObject(req, Formatting.None, jsonSerializerSettings);
				UnityEngine.Debug.Log("AppsFlyer json: " + text3);
				value = bPDMDHFJILB.APNIAPEIKCK(text3, bPDMDHFJILB.IDHLOACLGDH);
				KLMKIFEIBDA kLMKIFEIBDA = REQ_TYPE;
				KLMKIFEIBDA num3 = kLMKIFEIBDA - 100;
				if (num3 > (KLMKIFEIBDA)2uL)
				{
					goto IL_0138;
				}
				switch ((uint)num3)
				{
				case 0u:
					break;
				case 1u:
					goto IL_00dc;
				case 2u:
					goto IL_010a;
				default:
					goto IL_0138;
				}
				text2 = (bPDMDHFJILB.NMCMFAOGHKC ? ("https://sandbox-events.appsflyer.com/v1.0/c2s/first_open/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO) : ("https://events.appsflyer.com/v1.0/c2s/first_open/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO));
				goto IL_013b;
			}
			case 1:
				{
					_003C_003E1__state = -1;
					KLMKIFEIBDA kLMKIFEIBDA = REQ_TYPE;
					KLMKIFEIBDA num2 = kLMKIFEIBDA - 100;
					if (num2 <= (KLMKIFEIBDA)2uL)
					{
						switch ((uint)num2)
						{
						case 0u:
							UnityEngine.Debug.Log("Request type: FIRST_OPEN_REQUEST");
							break;
						case 1u:
							UnityEngine.Debug.Log("Request type: SESSION_REQUEST");
							PlayerPrefs.SetInt("af_counter", bPDMDHFJILB.MPMHJPAHJFN);
							break;
						case 2u:
							UnityEngine.Debug.Log("Request type: INAPP_EVENT_REQUEST");
							break;
						}
					}
					UnityEngine.Debug.Log("Is success: " + _003Cuwr_003E5__2.isDone);
					UnityEngine.Debug.Log("Response Code: " + _003Cuwr_003E5__2.responseCode);
					string text = _003Cuwr_003E5__2.responseCode.ToString();
					if (_003Cuwr_003E5__2.isNetworkError || _003Cuwr_003E5__2.isHttpError)
					{
						UnityEngine.Debug.Log("Error While Sending: " + _003Cuwr_003E5__2.error);
					}
					else if (text == "202" || text == "200")
					{
						switch (REQ_TYPE)
						{
						case KLMKIFEIBDA.FIRST_OPEN_REQUEST:
						case KLMKIFEIBDA.SESSION_REQUEST:
							bPDMDHFJILB.MPMHJPAHJFN++;
							PlayerPrefs.SetInt("af_counter", bPDMDHFJILB.MPMHJPAHJFN);
							break;
						}
					}
					else
					{
						UnityEngine.Debug.Log("error: " + _003Cuwr_003E5__2.error);
						if (!bPDMDHFJILB.NMCMFAOGHKC)
						{
							UnityEngine.Debug.Log("Please try to send the request to 'sandbox-events.appsflyer.com' instead of 'events.appsflyer.com' in order to debug.");
						}
						else
						{
							UnityEngine.Debug.Log("error detail: " + _003Cuwr_003E5__2.downloadHandler.text);
						}
					}
					_003Cuwr_003E5__2.Dispose();
					return false;
				}
				IL_013b:
				UnityEngine.Debug.Log("AppsFlyer url: " + text2);
				_003Cuwr_003E5__2 = new UnityWebRequest(text2, "POST");
				bytes = new UTF8Encoding().GetBytes(text3);
				_003Cuwr_003E5__2.uploadHandler = new UploadHandlerRaw(bytes);
				_003Cuwr_003E5__2.downloadHandler = new DownloadHandlerBuffer();
				_003Cuwr_003E5__2.SetRequestHeader("Content-Type", "application/json");
				_003Cuwr_003E5__2.SetRequestHeader("Authorization", value);
				_003Cuwr_003E5__2.SetRequestHeader("user-agent", "UnityGamesLauncher/ (" + SystemInfo.operatingSystem.Replace("(", "").Replace(")", "") + ")");
				_003C_003E2__current = _003Cuwr_003E5__2.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
				IL_00dc:
				text2 = (bPDMDHFJILB.NMCMFAOGHKC ? ("https://sandbox-events.appsflyer.com/v1.0/c2s/session/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO) : ("https://events.appsflyer.com/v1.0/c2s/session/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO));
				goto IL_013b;
				IL_0138:
				text2 = null;
				goto IL_013b;
				IL_010a:
				text2 = (bPDMDHFJILB.NMCMFAOGHKC ? ("https://sandbox-events.appsflyer.com/v1.0/c2s/inapp/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO) : ("https://events.appsflyer.com/v1.0/c2s/inapp/app/nativepc/" + bPDMDHFJILB.DPDDCKCKPEO));
				goto IL_013b;
			}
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
	private readonly string FEEOHAEOHGP__BackingField;

	[CompilerGenerated]
	private readonly string NDNBJGJMAIK__BackingField;

	[CompilerGenerated]
	private readonly bool DLABLNELOFA__BackingField;

	[CompilerGenerated]
	private List<string> FFNELPDBIMH__BackingField;

	[CompilerGenerated]
	private int MGANINCOBHI__BackingField;

	[CompilerGenerated]
	private readonly string MLLFENECCDB__BackingField;

	[CompilerGenerated]
	private string NJJCHPJCAKM__BackingField;

	[CompilerGenerated]
	private bool BNDCGNMCEJG__BackingField;

	[CompilerGenerated]
	private readonly MonoBehaviour BOMPCIAFBDB__BackingField;

	private string IDHLOACLGDH
	{
		[CompilerGenerated]
		get
		{
			return FEEOHAEOHGP__BackingField;
		}
	}

	private string DPDDCKCKPEO
	{
		[CompilerGenerated]
		get
		{
			return NDNBJGJMAIK__BackingField;
		}
	}

	private bool NMCMFAOGHKC
	{
		[CompilerGenerated]
		get
		{
			return DLABLNELOFA__BackingField;
		}
	}

	private List<string> FBLAMHGGKIB
	{
		[CompilerGenerated]
		get
		{
			return FFNELPDBIMH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FFNELPDBIMH__BackingField = value;
		}
	}

	private int MPMHJPAHJFN
	{
		[CompilerGenerated]
		get
		{
			return MGANINCOBHI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MGANINCOBHI__BackingField = value;
		}
	}

	private string PIMMOJGBGAD
	{
		[CompilerGenerated]
		get
		{
			return MLLFENECCDB__BackingField;
		}
	}

	private string DNBIDLDDMFN
	{
		[CompilerGenerated]
		get
		{
			return NJJCHPJCAKM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NJJCHPJCAKM__BackingField = value;
		}
	}

	private bool CDADJGDCBGG
	{
		[CompilerGenerated]
		get
		{
			return BNDCGNMCEJG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BNDCGNMCEJG__BackingField = value;
		}
	}

	private MonoBehaviour COAFHLEADCK
	{
		[CompilerGenerated]
		get
		{
			return BOMPCIAFBDB__BackingField;
		}
	}

	public void JEHEPIAIDOC(string DNBIDLDDMFN)
	{
		if (!CDADJGDCBGG)
		{
			UnityEngine.Debug.LogWarning("Cannot set CustomerUserID while the SDK has started.");
			return;
		}
		UnityEngine.Debug.Log("Customer User ID has been set");
		this.DNBIDLDDMFN = DNBIDLDDMFN;
	}

	public void ELLLNANKIGA(List<string> FBLAMHGGKIB)
	{
		this.FBLAMHGGKIB = FBLAMHGGKIB;
	}

	public bool KBFOIKAAMEA(string IPKAPGCLKJA)
	{
		bool flag = false;
		DateTime creationTime = Directory.GetCreationTime(Application.dataPath);
		DateTime t = DateTime.Parse(IPKAPGCLKJA);
		return DateTime.Compare(creationTime, t) < 0;
	}

	public void NIGIJDKGHLH(List<string> FBLAMHGGKIB)
	{
		this.FBLAMHGGKIB = FBLAMHGGKIB;
		UnityEngine.Debug.Log("Sharing filter for partners has been set");
	}

	public void OFCHJEBIIKP()
	{
		CDADJGDCBGG = true;
		UnityEngine.Debug.LogWarning("Appsflyer SDK has been stopped.");
	}

	public BPDMDHFJILB(string IDHLOACLGDH, string DPDDCKCKPEO, MonoBehaviour COAFHLEADCK, bool NMCMFAOGHKC = false)
	{
		DLABLNELOFA__BackingField = NMCMFAOGHKC;
		FEEOHAEOHGP__BackingField = IDHLOACLGDH;
		NDNBJGJMAIK__BackingField = DPDDCKCKPEO;
		BOMPCIAFBDB__BackingField = COAFHLEADCK;
		FBLAMHGGKIB = null;
		CDADJGDCBGG = true;
		MPMHJPAHJFN = PlayerPrefs.GetInt("af_counter");
		MLLFENECCDB__BackingField = PlayerPrefs.GetString("af_device_id");
		if (string.IsNullOrEmpty(PIMMOJGBGAD))
		{
			MLLFENECCDB__BackingField = ADHKOHJEKMM();
			PlayerPrefs.SetString("af_device_id", PIMMOJGBGAD);
		}
		UnityEngine.Debug.Log("af_device_id: " + PIMMOJGBGAD);
	}

	public void Start(bool GDHPGBOPJCL = false)
	{
		CDADJGDCBGG = false;
		RequestData hJPLCHPCNGH = CCFBIMHBDKL();
		KLMKIFEIBDA iALJFCNHKDI = (KLMKIFEIBDA)((MPMHJPAHJFN < 2 && !GDHPGBOPJCL) ? 100 : 101);
		COAFHLEADCK.StartCoroutine(FHBAEKEIHFA(hJPLCHPCNGH, iALJFCNHKDI));
	}

	private RequestData CCFBIMHBDKL()
	{
		DeviceIDs deviceIDs = new DeviceIDs
		{
			type = "custom",
			value = PIMMOJGBGAD
		};
		DeviceIDs[] device_ids = new DeviceIDs[1] { deviceIDs };
		string operatingSystem = SystemInfo.operatingSystem;
		operatingSystem = DMNBCNDDAPN(operatingSystem);
		return new RequestData
		{
			timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString(),
			device_os_version = operatingSystem,
			device_model = SystemInfo.deviceModel,
			app_version = "1.0.0",
			device_ids = device_ids,
			request_id = ADHKOHJEKMM(),
			limit_ad_tracking = false,
			customer_user_id = DNBIDLDDMFN,
			sharing_filter = FBLAMHGGKIB
		};
	}

	private static string DMNBCNDDAPN(string CMPLAFPPHEH)
	{
		if (CMPLAFPPHEH.IndexOf(" (") > -1)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Replace(" (", "");
		}
		if (CMPLAFPPHEH.IndexOf("(") > -1)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Replace("(", "");
		}
		if (CMPLAFPPHEH.IndexOf(")") > -1)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Replace(")", "");
		}
		if (CMPLAFPPHEH.IndexOf("%20") > -1)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Replace("%20", "-");
		}
		if (CMPLAFPPHEH.IndexOf(" ") > -1)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Replace(" ", "-");
		}
		CMPLAFPPHEH = Regex.Replace(CMPLAFPPHEH, "[^0-9.+-]", "");
		if (CMPLAFPPHEH.IndexOf("-") == 0)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Substring(1, CMPLAFPPHEH.Length - 1);
		}
		if (CMPLAFPPHEH.Length > 23)
		{
			CMPLAFPPHEH = CMPLAFPPHEH.Substring(0, 23);
		}
		return CMPLAFPPHEH;
	}

	private string ADHKOHJEKMM()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((uint[])/*Error near IL_0002: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	public string OKKIECDGNIB()
	{
		return PIMMOJGBGAD;
	}

	[IteratorStateMachine(typeof(HLKPLPBEJNE))]
	private IEnumerator FHBAEKEIHFA(RequestData HJPLCHPCNGH, KLMKIFEIBDA IALJFCNHKDI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HLKPLPBEJNE(0)
		{
			_003C_003E4__this = this,
			req = HJPLCHPCNGH,
			REQ_TYPE = IALJFCNHKDI
		};
	}

	private string APNIAPEIKCK(string DKMPBDOFJNA, string OGMEJDCIMCO)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(OGMEJDCIMCO);
		byte[] bytes2 = uTF8Encoding.GetBytes(DKMPBDOFJNA);
		return BitConverter.ToString(new HMACSHA256(bytes).ComputeHash(bytes2)).Replace("-", "").ToLower();
	}

	public void FFHOIDNKHCD(string OBDIMOACNBE, Dictionary<string, object> CAELEMBMPHP, Dictionary<string, object> HHNKIBJJDHO = null)
	{
		if (CDADJGDCBGG)
		{
			UnityEngine.Debug.LogWarning("Cannot send LogEvent, the Appsflyer SDK is stopped");
			return;
		}
		RequestData requestData = CCFBIMHBDKL();
		requestData.event_name = OBDIMOACNBE;
		requestData.event_parameters = CAELEMBMPHP;
		requestData.event_custom_parameters = HHNKIBJJDHO;
		KLMKIFEIBDA iALJFCNHKDI = KLMKIFEIBDA.INAPP_EVENT_REQUEST;
		COAFHLEADCK.StartCoroutine(FHBAEKEIHFA(requestData, iALJFCNHKDI));
	}
}
