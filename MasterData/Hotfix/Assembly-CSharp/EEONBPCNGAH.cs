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
using UnityEngine;
using UnityEngine.Networking;

public class EEONBPCNGAH : global::IDMLPJNFGGC<EEONBPCNGAH>
{
	[CompilerGenerated]
	private sealed class FPLOHGMNGOM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public Action<object> callback;

		private UnityWebRequest _003Cwww_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public FPLOHGMNGOM(int _003C_003E1__state)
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
				if (MFOJJCADFLK.FNGCCMMKDEK(Singlet<PlatformLoginManager>.Instance.Token))
				{
					LoggerHelper.Error("下载服务器配置失败！Token为空！");
					return false;
				}
				string text = new JObject { ["game_token"] = Singlet<PlatformLoginManager>.Instance.Token }.ToString(Formatting.None);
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
				LoggerHelper.Error("下载服务器配置失败！" + _003Cwww_003E5__2.error);
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				return false;
			}
			string text2 = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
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
	private sealed class EKGJABJKFKA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string imageUrl;

		public bool isRaffle;

		public EEONBPCNGAH _003C_003E4__this;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public EKGJABJKFKA(int _003C_003E1__state)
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
			EEONBPCNGAH eEONBPCNGAH = _003C_003E4__this;
			Texture2D content;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!MFOJJCADFLK.FNGCCMMKDEK(imageUrl))
				{
					_003Cwww_003E5__2 = UnityWebRequest.Get(imageUrl);
					_003Cwww_003E5__2.downloadHandler = new DownloadHandlerTexture();
					_003C_003E2__current = _003Cwww_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0094;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0094;
				}
				IL_0094:
				if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
				{
					LoggerHelper.Error("下载服务器图片失败！" + _003Cwww_003E5__2.error);
					_003Cwww_003E5__2.Dispose();
					_003Cwww_003E5__2 = null;
					return false;
				}
				content = DownloadHandlerTexture.GetContent(_003Cwww_003E5__2);
				if (isRaffle)
				{
					eEONBPCNGAH.MMBEGFIGCFN = Sprite.Create(content, new Rect(0f, 0f, content.width, content.height), new Vector2(0.5f, 0.5f));
				}
				else
				{
					eEONBPCNGAH.JPFFFFOEFMA = Sprite.Create(content, new Rect(0f, 0f, content.width, content.height), new Vector2(0.5f, 0.5f));
				}
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				Singleton<MessageSystemEx>.Instance.SendMessage(41611u, null);
				_003Cwww_003E5__2 = null;
				break;
			}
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

	public bool DKAPEHINOAP;

	private string CLADHIJOFKB = "";

	private string NKDJONHNBPB = "";

	private string NLHLNJNGDKI = "";

	private int CPKDMPHPGGB;

	private int CAMEJNNMJJC;

	private int KKGCOJAFILL;

	private int BBKCCMEEPOI;

	private int LOFMAOKHDOB;

	public string IBIIHBCMGNJ = "";

	public Sprite JPFFFFOEFMA;

	private int GEKHGJLNLJF;

	public string PKPPMKLFLMP = "";

	public Sprite MMBEGFIGCFN;

	private uint LNELHJPOFHG;

	private uint OMDNGNIPDAH;

	public const int FLHDEJOAHKM = 6;

	public string ICGDDBANGMJ => NLHLNJNGDKI;

	public int KMKLNPFKCGJ => CPKDMPHPGGB;

	public int ANFADBFCOOO => CAMEJNNMJJC;

	public int ECOHPFMECLJ => KKGCOJAFILL;

	public int OCDINPGGJHF => BBKCCMEEPOI;

	public int LLGCJGNMENN => LOFMAOKHDOB;

	public int NLAEFNOKJHC => GEKHGJLNLJF;

	public string LHFLMKADJDH()
	{
		uint num = PCIEIPDLPGP();
		return $"RETURN_DATA_{num}";
	}

	private void EMLNLONLHDK()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - OMDNGNIPDAH < 6)
		{
			return;
		}
		OMDNGNIPDAH = num;
		string text = BJHJGNGHJOM();
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return;
		}
		GameRootTypeClass.GetInstance().StartCoroutineSys(IOFBMDJEFMM(text, (object DCCCCAHGHOC) =>
		{
			OMDNGNIPDAH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			try
			{
				if (!(DCCCCAHGHOC is string text2))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				JsonData jsonData = JsonMapper.ToObject(text2);
				JsonData jsonData2 = jsonData.get_Item("Code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text2 + "]");
				}
				else
				{
					JsonData oFOKKEIHPNI = jsonData.get_Item("data");
					NLHLNJNGDKI = CAHDGGMMDKF(oFOKKEIHPNI, "code");
					CPKDMPHPGGB = MJIACMNCALN(oFOKKEIHPNI, "player_type");
					CAMEJNNMJJC = MJIACMNCALN(oFOKKEIHPNI, "invite_num");
					KKGCOJAFILL = MJIACMNCALN(oFOKKEIHPNI, "invite_max");
					BBKCCMEEPOI = MJIACMNCALN(oFOKKEIHPNI, "prize_num");
					LOFMAOKHDOB = MJIACMNCALN(oFOKKEIHPNI, "prize_max");
					IBIIHBCMGNJ = CAHDGGMMDKF(oFOKKEIHPNI, "prize_img");
					PKPPMKLFLMP = CAHDGGMMDKF(oFOKKEIHPNI, "item_img");
					GEKHGJLNLJF = MJIACMNCALN(oFOKKEIHPNI, "item_num");
					if (JPFFFFOEFMA == null)
					{
						GameRootTypeClass.GetInstance().StartCoroutineSys(OIJALDMGDBL(IBIIHBCMGNJ, OHPFKNCEPMP: false));
					}
					if (MMBEGFIGCFN == null)
					{
						GameRootTypeClass.GetInstance().StartCoroutineSys(OIJALDMGDBL(PKPPMKLFLMP, OHPFKNCEPMP: true));
					}
					DKAPEHINOAP = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(41610u, null);
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}));
	}

	[CompilerGenerated]
	private void MJGCBEDHDDB(object DCCCCAHGHOC)
	{
		OMDNGNIPDAH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		try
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
			JsonData oFOKKEIHPNI = jsonData.get_Item("data");
			NLHLNJNGDKI = CAHDGGMMDKF(oFOKKEIHPNI, "code");
			CPKDMPHPGGB = MJIACMNCALN(oFOKKEIHPNI, "player_type");
			CAMEJNNMJJC = MJIACMNCALN(oFOKKEIHPNI, "invite_num");
			KKGCOJAFILL = MJIACMNCALN(oFOKKEIHPNI, "invite_max");
			BBKCCMEEPOI = MJIACMNCALN(oFOKKEIHPNI, "prize_num");
			LOFMAOKHDOB = MJIACMNCALN(oFOKKEIHPNI, "prize_max");
			IBIIHBCMGNJ = CAHDGGMMDKF(oFOKKEIHPNI, "prize_img");
			PKPPMKLFLMP = CAHDGGMMDKF(oFOKKEIHPNI, "item_img");
			GEKHGJLNLJF = MJIACMNCALN(oFOKKEIHPNI, "item_num");
			if (JPFFFFOEFMA == null)
			{
				GameRootTypeClass.GetInstance().StartCoroutineSys(OIJALDMGDBL(IBIIHBCMGNJ, OHPFKNCEPMP: false));
			}
			if (MMBEGFIGCFN == null)
			{
				GameRootTypeClass.GetInstance().StartCoroutineSys(OIJALDMGDBL(PKPPMKLFLMP, OHPFKNCEPMP: true));
			}
			DKAPEHINOAP = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(41610u, null);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, JFOBKNPEOGC);
	}

	public uint PCIEIPDLPGP()
	{
		if (LNELHJPOFHG == 0)
		{
			foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
			{
				IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
				if (dataById != null && dataById.PAPJDGEPNMB == 32)
				{
					LNELHJPOFHG = dataById.IHCHOJFOAAJ;
					break;
				}
			}
		}
		return LNELHJPOFHG;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/ReturnEvent";
	}

	public string BJHJGNGHJOM()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(CLADHIJOFKB))
		{
			CLADHIJOFKB = ClientConfig.GetPlatformUrl("reflow_api_url");
			if (MFOJJCADFLK.FNGCCMMKDEK(CLADHIJOFKB))
			{
				ClientConfig.TryRequireOssResUrl();
				return "";
			}
		}
		return CLADHIJOFKB;
	}

	public bool OIHHBFNPPFH()
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(PCIEIPDLPGP());
		if (aBODIJCIPCF == null)
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE(aBODIJCIPCF.INGKKACELNO.ToString(), 0) == 1;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.ReturnEvent;
	}

	private int MJIACMNCALN(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		if (OFOKKEIHPNI == null)
		{
			return 0;
		}
		if (!OFOKKEIHPNI.Contains(JJHIEGJDPCP))
		{
			return 0;
		}
		JsonData jsonData = OFOKKEIHPNI.get_Item(JJHIEGJDPCP);
		if (jsonData.GetJsonType() != JsonType.Int)
		{
			return 0;
		}
		return jsonData.Int;
	}

	public int MFOMDABHONP()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(LHFLMKADJDH() + "_INVITED", 0);
	}

	private void JFOBKNPEOGC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			FCJANODCMOJ();
		}
	}

	[IteratorStateMachine(typeof(FPLOHGMNGOM))]
	private IEnumerator IOFBMDJEFMM(string FMBBPDFFBOA, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FPLOHGMNGOM(0)
		{
			url = FMBBPDFFBOA,
			callback = JJKNCOLEFOO
		};
	}

	[IteratorStateMachine(typeof(EKGJABJKFKA))]
	private IEnumerator OIJALDMGDBL(string NMNAMHAJBJC, bool OHPFKNCEPMP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EKGJABJKFKA(0)
		{
			_003C_003E4__this = this,
			imageUrl = NMNAMHAJBJC,
			isRaffle = OHPFKNCEPMP
		};
	}

	public int DGEBJGFNBJH()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(LHFLMKADJDH() + "_CURR_REWARD_NUM", 0);
	}

	public override void FCJANODCMOJ()
	{
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PCIEIPDLPGP()))
		{
			EMLNLONLHDK();
		}
	}

	public override void HIEEPMPIBJD()
	{
		DKAPEHINOAP = false;
		CLADHIJOFKB = "";
		NKDJONHNBPB = "";
		NLHLNJNGDKI = "";
		CPKDMPHPGGB = 0;
		CAMEJNNMJJC = 0;
		KKGCOJAFILL = 0;
		BBKCCMEEPOI = 0;
		LOFMAOKHDOB = 0;
		IBIIHBCMGNJ = "";
		JPFFFFOEFMA = null;
		GEKHGJLNLJF = 0;
		PKPPMKLFLMP = "";
		MMBEGFIGCFN = null;
		OMDNGNIPDAH = 0u;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, JFOBKNPEOGC);
	}

	public void HDPFONPFPJA(int INBEPFFJIJG)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(LHFLMKADJDH() + "_CURR_REWARD_NUM", INBEPFFJIJG);
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void IMLCGPFBBMJ()
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(PCIEIPDLPGP());
		if (aBODIJCIPCF != null)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(aBODIJCIPCF.INGKKACELNO.ToString(), 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PCIEIPDLPGP()))
		{
			return 0u;
		}
		if (!OIHHBFNPPFH())
		{
			return 1u;
		}
		if (GEKHGJLNLJF > 0)
		{
			return 1u;
		}
		if (MFOMDABHONP() < CAMEJNNMJJC)
		{
			return 1u;
		}
		if (DGEBJGFNBJH() < BBKCCMEEPOI)
		{
			return 1u;
		}
		return 0u;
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

	public void BHGJFLLMHJJ()
	{
	}

	public void GKPOPFBGEHI(int EEBNIKNLLDC)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(LHFLMKADJDH() + "_INVITED", EEBNIKNLLDC);
	}

	public string BNMFKCPBHHB()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(NKDJONHNBPB))
		{
			NKDJONHNBPB = ClientConfig.GetPlatformUrl("reflow_web_url");
			if (MFOJJCADFLK.FNGCCMMKDEK(NKDJONHNBPB))
			{
				ClientConfig.TryRequireOssResUrl();
				return "";
			}
			NKDJONHNBPB = NKDJONHNBPB + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		}
		return NKDJONHNBPB;
	}
}
