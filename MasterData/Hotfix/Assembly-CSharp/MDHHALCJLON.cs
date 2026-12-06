using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Networking;

public class MDHHALCJLON : global::IDMLPJNFGGC<MDHHALCJLON>
{
	[CompilerGenerated]
	private sealed class GGHDCKFPADB
	{
		public uint actType;

		public MDHHALCJLON _003C_003E4__this;

		internal void GJLLOPOFGJN(object jsonObj)
		{
			LoggerHelper.Info($">>叠高高返回数据:[{jsonObj}]");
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
					return;
				}
				JsonData oFOKKEIHPNI = jsonData.get_Item("data").get_Item("data");
				if (OLNPBKKENJJ.TryGetValue(actType, out var value))
				{
					value.OMLICLNLAED = (uint)_003C_003E4__this.BFGFCHIFGPM(oFOKKEIHPNI, "remain_cnt");
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(_003C_003E4__this.JCMFDADMGFG());
					Singleton<MessageSystemEx>.Instance.SendMessage(value.CNEKOLFJCKP);
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}

		public GGHDCKFPADB()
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
	private sealed class OAPFLGPJEFM : IEnumerator<object>, IEnumerator, IDisposable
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
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				if ((long)/*Error near IL_0006: Stack underflow*/ < (long)(ulong)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				if ((long)/*Error near IL_0006: Stack underflow*/ < (long)(ulong)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OAPFLGPJEFM(int _003C_003E1__state)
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
				LoggerHelper.Info("[_PostRequest] json request data:" + text);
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

	private static Dictionary<uint, KPJBNACKLEF> OLNPBKKENJJ = new Dictionary<uint, KPJBNACKLEF>
	{
		{
			63618u,
			new KPJBNACKLEF
			{
				BJHIGAPDGBP = 63618u,
				DAACMFFDGFC = "mica_h5_elmo_rebuild_api_url",
				NLECGPBNJID = "mica_h5_elmo_rebuild_web_url",
				CNEKOLFJCKP = 42042u,
				IEDGLONJCMJ = 11212u,
				GMMDEAOBKFM = 2u
			}
		},
		{
			610071u,
			new KPJBNACKLEF
			{
				BJHIGAPDGBP = 610071u,
				DAACMFFDGFC = "mica_h5_m200_api_url",
				NLECGPBNJID = "mica_h5_m200_web_url",
				CNEKOLFJCKP = 42043u,
				IEDGLONJCMJ = 11116u,
				GMMDEAOBKFM = 1u
			}
		},
		{
			610073u,
			new KPJBNACKLEF
			{
				BJHIGAPDGBP = 610073u,
				DAACMFFDGFC = "mica_h5_groza_vs_ots14_api_url",
				NLECGPBNJID = "mica_h5_groza_vs_ots14_web_url",
				CNEKOLFJCKP = 42044u,
				IEDGLONJCMJ = 11313u,
				GMMDEAOBKFM = 0u
			}
		},
		{
			64018u,
			new KPJBNACKLEF
			{
				BJHIGAPDGBP = 64018u,
				DAACMFFDGFC = "commander_can_fly_api_url",
				NLECGPBNJID = "commander_can_fly_web_url",
				CNEKOLFJCKP = 42045u,
				IEDGLONJCMJ = 11408u,
				GMMDEAOBKFM = 4u
			}
		}
	};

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

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void HIEEPMPIBJD()
	{
		foreach (KeyValuePair<uint, KPJBNACKLEF> item in OLNPBKKENJJ)
		{
			item.Value.OMLICLNLAED = 0u;
			item.Value.LPMPFIIMOEI = 0u;
		}
	}

	private uint CFOCNGOFLBN()
	{
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null && dataById.PAPJDGEPNMB == 13)
			{
				return dataById.BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	public override void PLHFJANIKPL()
	{
	}

	public void IIGDMHNMBNP(uint BBADBPKMNDA)
	{
		if (BBADBPKMNDA != 0)
		{
			LEBGLEOEPML(BBADBPKMNDA);
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	[IteratorStateMachine(typeof(OAPFLGPJEFM))]
	private IEnumerator HGANEBDMHDF(string FMBBPDFFBOA, JObject HCDCICCMMJF, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OAPFLGPJEFM(0)
		{
			url = FMBBPDFFBOA,
			jData = HCDCICCMMJF,
			callback = JJKNCOLEFOO
		};
	}

	public override void AFKBACPDFDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, DKGLGKBNCFF);
	}

	public void LEBGLEOEPML(uint FAECKHNPKNI)
	{
		GGHDCKFPADB CS_0024_003C_003E8__locals7 = new GGHDCKFPADB();
		CS_0024_003C_003E8__locals7.actType = FAECKHNPKNI;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (!OLNPBKKENJJ.TryGetValue(CS_0024_003C_003E8__locals7.actType, out var value))
		{
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - value.LPMPFIIMOEI <= 1)
		{
			return;
		}
		value.LPMPFIIMOEI = num;
		GOLPBABKKKM(CS_0024_003C_003E8__locals7.actType, (object jsonObj) =>
		{
			LoggerHelper.Info($">>叠高高返回数据:[{jsonObj}]");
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
					JsonData oFOKKEIHPNI = jsonData.get_Item("data").get_Item("data");
					if (OLNPBKKENJJ.TryGetValue(CS_0024_003C_003E8__locals7.actType, out var value2))
					{
						value2.OMLICLNLAED = (uint)CS_0024_003C_003E8__locals7._003C_003E4__this.BFGFCHIFGPM(oFOKKEIHPNI, "remain_cnt");
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(CS_0024_003C_003E8__locals7._003C_003E4__this.JCMFDADMGFG());
						Singleton<MessageSystemEx>.Instance.SendMessage(value2.CNEKOLFJCKP);
					}
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		});
	}

	public string PAOFEICDEED(uint NFOKFNJACEE)
	{
		if (OLNPBKKENJJ.TryGetValue(NFOKFNJACEE, out var value))
		{
			return ClientConfig.GetPlatformUrl(value.DAACMFFDGFC);
		}
		return "";
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, DKGLGKBNCFF);
	}

	public string MALBFOGMGEN()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (OLNPBKKENJJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.OMLICLNLAED;
		}
		return 0u;
	}

	private void GOLPBABKKKM(uint FAECKHNPKNI, Action<object> JJKNCOLEFOO)
	{
		string text = PAOFEICDEED(FAECKHNPKNI);
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			JObject jObject = new JObject();
			jObject.set_Item("game_token", (JToken)MALBFOGMGEN());
			GameRootTypeClass.GetInstance().StartCoroutineSys(HGANEBDMHDF(text, jObject, JJKNCOLEFOO));
		}
	}

	public void CPMBMEMLAML(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, KPJBNACKLEF> item in OLNPBKKENJJ)
		{
			if (item.Value != null && item.Value.IEDGLONJCMJ == IHCHOJFOAAJ)
			{
				if (item.Value.GMMDEAOBKFM != 0)
				{
					OIIOOCMHDAO.KBMNAPPHEIC(item.Value.GMMDEAOBKFM);
				}
				break;
			}
		}
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		LEBGLEOEPML(BBADBPKMNDA);
	}

	public void IACAFPFHHCJ(uint IHCHOJFOAAJ)
	{
		if (OLNPBKKENJJ.TryGetValue(IHCHOJFOAAJ, out var value) && value.GMMDEAOBKFM != 0)
		{
			OIIOOCMHDAO.GHLAAEBKPKE(value.GMMDEAOBKFM, 2u);
		}
	}

	public override void FCJANODCMOJ()
	{
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void PDMONGPIPCG()
	{
	}

	private void DKGLGKBNCFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM && Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			uint num = CFOCNGOFLBN();
			if (num != 0)
			{
				LEBGLEOEPML(num);
			}
		}
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/AmoH5";
	}
}
