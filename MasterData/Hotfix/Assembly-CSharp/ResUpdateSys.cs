using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using ICSharpCode.SharpZipLib.GZip;
using LogEngine;
using MICASDK;
using StaticTable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ResUpdateSys : global::MMAJNENNFBA<ResUpdateSys>
{
	public enum DAOEPPJPCAD
	{
		eLoading,
		eFinish,
		eDownloading,
		eStaticFinish,
		eAllFinish,
		eFailed,
		eUnPack,
		eNone
	}

	public delegate void DBHDBIKGOGL(DAOEPPJPCAD DCNCKLOKFJM, string CBJNHMPKKCN, float CJKIMHCCNEJ = 0f);

	private struct HNJGKJFIOLA
	{
		public string FPOLCPFAICH;

		public List<string> OMJCKFPMAPK;

		public MessageSystemEx KHOMPLFJMGN;
	}

	[CompilerGenerated]
	private sealed class EPEIEPAHLJC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ResUpdateSys _003C_003E4__this;

		public bool updateRedPoint;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - /*Error near IL_0002: ldloc 1 (out-of-bounds)*/))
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - /*Error near IL_0002: ldloc 1 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EPEIEPAHLJC(int _003C_003E1__state)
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
			ResUpdateSys resUpdateSys = _003C_003E4__this;
			switch (num)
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
				string uri = "";
				if (GameRoot.Instance.LoginServerType == -1)
				{
					switch (GameRoot.Instance.AdapterPlatform)
					{
					case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
						uri = ClientConfig.PostUrl + "&game_channel_id=" + resUpdateSys.DONKGDDELLN() + "&type_id=1&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
						break;
					case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
						uri = ClientConfig.PostUrl + "&game_channel_id=" + resUpdateSys.DONKGDDELLN() + "&type_id=3&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType) + "&sub_id=" + Singlet<PlatformLoginManager>.Instance.GetADChannelID;
						break;
					case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
						uri = ClientConfig.PostUrl + "&game_channel_id=" + resUpdateSys.DONKGDDELLN() + "&type_id=4&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
						break;
					}
				}
				else
				{
					uri = $"{ClientConfig.PostUrl}&t={DateTime.Now.Ticks}&language={Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType)}&sub_id={Singlet<PlatformLoginManager>.Instance.GetADChannelID}";
				}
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
				_003Cwww_003E5__2 = null;
				LoggerHelper.Info("公告数据为空！");
				FMEBAMIBCNF.EAANAPDFJFL(null);
				return false;
			}
			FMEBAMIBCNF.EAANAPDFJFL(_003Cwww_003E5__2.downloadHandler.text);
			if (updateRedPoint)
			{
				FMEBAMIBCNF.IMONNPPJILH();
				Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "Notice");
			}
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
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
	private sealed class CHLLKGIOFJI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - /*Error near IL_0004: Stack underflow*/))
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - /*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CHLLKGIOFJI(int _003C_003E1__state)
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
				string uri = string.Empty;
				if (GameRoot.Instance.LoginServerType == -1)
				{
					switch (GameRoot.Instance.AdapterPlatform)
					{
					case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
						uri = ClientConfig.BannerUrl + "&game_channel_id=5&type_id=2&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
						break;
					case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
						uri = ClientConfig.BannerUrl + "&game_channel_id=5&type_id=3&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType) + "&sub_id=" + Singlet<PlatformLoginManager>.Instance.GetADChannelID;
						break;
					case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
						uri = ClientConfig.BannerUrl + "&game_channel_id=5&type_id=4&language=" + Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType);
						break;
					}
				}
				else
				{
					uri = $"{ClientConfig.BannerUrl}&t={DateTime.Now.Ticks}&language={Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType)}&sub_id={Singlet<PlatformLoginManager>.Instance.GetADChannelID}";
				}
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
				_003Cwww_003E5__2 = null;
				LoggerHelper.Info("Banner数据为空！");
				FMEBAMIBCNF.PFFPCEBAJIB(null);
				return false;
			}
			FMEBAMIBCNF.PFFPCEBAJIB(_003Cwww_003E5__2.downloadHandler.text);
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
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
	private sealed class IFDGMGLBNCJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 219 (out-of-bounds)*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 219 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public IFDGMGLBNCJ(int _003C_003E1__state)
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
				string uri = ClientConfig.PosterUrl + "&t=" + DateTime.Now.Ticks;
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
				_003Cwww_003E5__2 = null;
				LoggerHelper.Info("海报数据为空！");
				FMEBAMIBCNF.FIOGLNFJCJM(null);
				return false;
			}
			FMEBAMIBCNF.FIOGLNFJCJM(_003Cwww_003E5__2.downloadHandler.text);
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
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
	private sealed class LNCNBKOOBGD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ResUpdateSys _003C_003E4__this;

		private UnityWebRequest _003Cwww_003E5__2;

		private MemoryStream _003Cms_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003Cms_003E5__3 != null)
			{
				((IDisposable)_003Cms_003E5__3).Dispose();
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public LNCNBKOOBGD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				ResUpdateSys resUpdateSys = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					string text = GameSettingConfig.GetString("StcTableVersion");
					string stcTableVersion = ClientConfig.StcTableVersion;
					bool flag = ResUtils.BBLFNDLGGAL();
					if (text.Equals(stcTableVersion) && !flag)
					{
						resUpdateSys.MNMCPGNPPGD = DAOEPPJPCAD.eFinish;
						resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eStaticFinish, "表格解压完毕！");
						resUpdateSys.CLFBMCNPKPA();
						return false;
					}
					string text2 = FFHMEDHDOCG.OGBCKEJADFL() + "/" + FFHMEDHDOCG.BFDNFOCGAEL("stc_pb.zip");
					LoggerHelper.Info("下载platform.xml,路径： " + text2);
					resUpdateSys.MNMCPGNPPGD = DAOEPPJPCAD.eLoading;
					resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eLoading, "正在下载PB文件...");
					_003Cwww_003E5__2 = UnityWebRequest.Get(text2);
					_003Cwww_003E5__2.SendWebRequest();
					goto IL_0111;
				}
				case 1:
					_003C_003E1__state = -1;
					goto IL_0111;
				case 2:
					{
						_003C_003E1__state = -3;
						CFLOAMBEKHM();
						_003Cms_003E5__3 = null;
						_003Cwww_003E5__2.Dispose();
						_003Cwww_003E5__2 = null;
						return false;
					}
					IL_0111:
					if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
					{
						_003Cwww_003E5__2.Dispose();
						_003Cwww_003E5__2 = null;
						LoggerHelper.Error("下载静态数据失败！");
						resUpdateSys.MNMCPGNPPGD = DAOEPPJPCAD.eFailed;
						resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eFailed, "表格数据下载失败！");
						return false;
					}
					resUpdateSys.MNMCPGNPPGD = DAOEPPJPCAD.eLoading;
					resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eLoading, "正在加载表格文件...");
					_003Cms_003E5__3 = new MemoryStream(_003Cwww_003E5__2.downloadHandler.data);
					_003C_003E1__state = -3;
					_003C_003E2__current = JLFKBNFNEBD.NGDKFMNEADC(_003Cms_003E5__3, FFHMEDHDOCG.DDEILPGDLMM(), resUpdateSys.CGCHDNBNBEC);
					_003C_003E1__state = 2;
					return true;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}
	}

	[CompilerGenerated]
	private sealed class NMDFOOICIHL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<string> files;

		public ResUpdateSys _003C_003E4__this;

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
		public NMDFOOICIHL(int _003C_003E1__state)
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
			ResUpdateSys resUpdateSys = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			if (files == null)
			{
				LoggerHelper.Error("解压静态PB失败！");
				resUpdateSys.MNMCPGNPPGD = DAOEPPJPCAD.eFailed;
				resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eFailed, "表格解压失败");
				return false;
			}
			HNJGKJFIOLA hNJGKJFIOLA = default;
			hNJGKJFIOLA.FPOLCPFAICH = FFHMEDHDOCG.DDEILPGDLMM();
			hNJGKJFIOLA.OMJCKFPMAPK = files;
			hNJGKJFIOLA.KHOMPLFJMGN = Singleton<MessageSystemEx>.Instance;
			ThreadPool.QueueUserWorkItem((object obj) =>
			{
				HNJGKJFIOLA hNJGKJFIOLA2 = (HNJGKJFIOLA)obj;
				string fPOLCPFAICH = hNJGKJFIOLA2.FPOLCPFAICH;
				List<string> oMJCKFPMAPK = hNJGKJFIOLA2.OMJCKFPMAPK;
				MessageSystemEx kHOMPLFJMGN = hNJGKJFIOLA2.KHOMPLFJMGN;
				for (int i = 0; i < oMJCKFPMAPK.Count; i++)
				{
					using Stream stream = new FileStream(fPOLCPFAICH + oMJCKFPMAPK.get_Item(i), FileMode.Open);
					List<byte> list = ListPool<byte>.Get();
					int num2 = 4096;
					FBKDIGGMDFP.GBAPCDCLAOH<byte> gBAPCDCLAOH = FBKDIGGMDFP.DJAIDPDLEAI<byte>(num2);
					Stream stream2 = new GZipInputStream(stream, num2);
					int num3 = 0;
					int num4 = 0;
					while ((num3 = stream2.Read(gBAPCDCLAOH.DNKINNAGKKE, 0, num2)) > 0)
					{
						list.AddRange(gBAPCDCLAOH.DNKINNAGKKE);
						num4 += num3;
					}
					stream.Position = 0L;
					stream.Write(list.ToArray(), 0, num4);
					stream.Flush();
					stream.Close();
					ListPool<byte>.Release(list);
					gBAPCDCLAOH.Dispose();
				}
				kHOMPLFJMGN.SendMessage(32000u, null);
			}, hNJGKJFIOLA);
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
	private sealed class HLPBEGAPJNE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ResUpdateSys _003C_003E4__this;

		private uint _003Cversion_003E5__2;

		private UnityWebRequest _003Cwww_003E5__3;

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
		public HLPBEGAPJNE(int _003C_003E1__state)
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
			ResUpdateSys resUpdateSys = _003C_003E4__this;
			string[] array2;
			string lOFOELMBDBM;
			string uri;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				string text = resUpdateSys.EJOJFPJEDKD + "Version.txt";
				resUpdateSys.ONGIMKJOKBL.Clear();
				if (KBEBLHEANKM.FNDHHNMBBIP(text))
				{
					using FileStream stream = new FileStream(text, FileMode.Open);
					using StreamReader streamReader = new StreamReader(stream);
					streamReader.BaseStream.Position = 0L;
					string text2 = null;
					while ((text2 = streamReader.ReadLine()) != null)
					{
						string[] array = text2.Split(FOLNGIKNDAM.MGNBHHBDMLM);
						if (array.Length == 4)
						{
							NEKKDAPIFPA mBDPGGCDIIP = (NEKKDAPIFPA)BGAHCCKEKPJ.BKPHHALIIGF(array[3]);
							string key = HPMMEJDKJFO.EKFDMLBGKIG(array[0]);
							resUpdateSys.ONGIMKJOKBL.set_Item(key, new HPMMEJDKJFO(array[0], array[1], array[2], mBDPGGCDIIP, array[3]));
						}
					}
				}
				resUpdateSys.GHPCAIFAGFP.Clear();
				resUpdateSys.CJNENJLBCBK.Clear();
				_003Cversion_003E5__2 = (uint)ClientConfig.ResForceVersion;
				string eOCPOCCCNLL = ClientConfig.ResVersion.ToString();
				string text3 = ResUpdateConfig.OHANFMNNFOF(_003Cversion_003E5__2) + "Current_AB_Version.txt";
				uri = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.BFDNFOCGAEL(FFHMEDHDOCG.MKPLGHLIBOA + text3, null, eOCPOCCCNLL);
				_003Cwww_003E5__3 = UnityWebRequest.Get(uri);
				_003Cwww_003E5__3.SendWebRequest();
				goto IL_017e;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_017e;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_02ee;
				}
				IL_02ee:
				if (!_003Cwww_003E5__3.isDone)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (!string.IsNullOrEmpty(_003Cwww_003E5__3.error) || _003Cwww_003E5__3.downloadHandler.data.Length == 0)
				{
					MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(101L), LanguageDataManager.Instance.GetLanguageStringContent(107L) + "Origin_AB_Version.txt:" + _003Cwww_003E5__3.error);
					_003Cwww_003E5__3.Dispose();
					_003Cwww_003E5__3 = null;
					return false;
				}
				array2 = _003Cwww_003E5__3.downloadHandler.text.Split(FOLNGIKNDAM.AMCLHIDDLND);
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Trim('\r').Split(FOLNGIKNDAM.MGNBHHBDMLM);
					if (array3.Length == 4)
					{
						string key2 = HPMMEJDKJFO.EKFDMLBGKIG(array3[0]);
						resUpdateSys.GHPCAIFAGFP.set_Item(key2, new HPMMEJDKJFO(array3[0], array3[1], array3[2], NEKKDAPIFPA.eVerState_None, array3[3]));
					}
					else if (array3.Length == 1 && !string.IsNullOrEmpty(array3[0]))
					{
						resUpdateSys.DCFAHOMFEDB = int.Parse(array3[0]);
					}
				}
				_003Cwww_003E5__3.Dispose();
				_003Cwww_003E5__3 = null;
				break;
				IL_017e:
				if (!_003Cwww_003E5__3.isDone)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (!string.IsNullOrEmpty(_003Cwww_003E5__3.error) || _003Cwww_003E5__3.downloadHandler.data.Length == 0)
				{
					MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(101L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, null, null, -100, KACPKCJKEIC: false);
					_003Cwww_003E5__3.Dispose();
					_003Cwww_003E5__3 = null;
					return false;
				}
				array2 = _003Cwww_003E5__3.downloadHandler.text.Split(FOLNGIKNDAM.AMCLHIDDLND);
				for (int j = 0; j < array2.Length; j++)
				{
					string[] array4 = array2[j].Trim('\r').Split(FOLNGIKNDAM.MGNBHHBDMLM);
					if (array4.Length == 4)
					{
						string key3 = HPMMEJDKJFO.EKFDMLBGKIG(array4[0]);
						resUpdateSys.CJNENJLBCBK.set_Item(key3, new HPMMEJDKJFO(array4[0], array4[1], array4[2], NEKKDAPIFPA.eVerState_None, array4[3]));
					}
				}
				_003Cwww_003E5__3.Dispose();
				_003Cwww_003E5__3 = null;
				if (!resUpdateSys.FGNFKLDIGFC)
				{
					break;
				}
				lOFOELMBDBM = ResUpdateConfig.OHANFMNNFOF(_003Cversion_003E5__2) + "Origin_AB_Version.txt";
				uri = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.MKPLGHLIBOA + FFHMEDHDOCG.BFDNFOCGAEL(lOFOELMBDBM);
				_003Cwww_003E5__3 = UnityWebRequest.Get(uri);
				_003Cwww_003E5__3.SendWebRequest();
				goto IL_02ee;
			}
			if (!Directory.Exists(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA))
			{
				Directory.CreateDirectory(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA);
			}
			resUpdateSys.FOHKKJLOPFB(Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL);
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
	private sealed class ONGJDDHKAPA
	{
		public int voiceLanguage;

		public Action callback;

		public CEMMFAGMBBM downloadVoiceHandler;

		public Action _003C_003E9__3;

		internal void KJMIACCGIKJ(object obj)
		{
			Action jJKNCOLEFOO = () =>
			{
				Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << voiceLanguage;
				callback?.Invoke();
				downloadVoiceHandler.GCOIBHGFMOC();
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUpdatePanel, downloadVoiceHandler, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			downloadVoiceHandler.FDPDAKJBCLF(jJKNCOLEFOO);
		}

		internal void EGNHCEALAKB()
		{
			Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << voiceLanguage;
			callback?.Invoke();
			downloadVoiceHandler.GCOIBHGFMOC();
		}

		internal void ANGHCIEJBBP(object o)
		{
			downloadVoiceHandler.GCOIBHGFMOC();
		}

		public ONGJDDHKAPA()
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
	private sealed class NCGOMLGHFIF
	{
		public ResUpdateSys _003C_003E4__this;

		public int voiceLanguage;

		public Action callback;

		internal void CPJGHAABGAC(object obj)
		{
			if (CriWareAudioController.IMEHFOJFKKB != null)
			{
				CriWareAudioController.IMEHFOJFKKB.characterSource.BGEOHDGJPOC();
			}
			CriWareAudioController.JDBMEMIBOGP();
			Directory.Delete(_003C_003E4__this.ONBGJKMJBCM(voiceLanguage), recursive: true);
			Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC &= int.MaxValue - (1 << voiceLanguage);
			callback?.Invoke();
		}

		public NCGOMLGHFIF()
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
	private sealed class MKMNBNMHDNM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - (float)/*Error near IL_0003: Stack underflow*/))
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ - (float)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MKMNBNMHDNM(int _003C_003E1__state)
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
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<DownloadSys>.Instance.IHNJJBLICLP();
				return false;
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
	private sealed class KJEECNIHFNO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ResUpdateSys _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/- unchecked((uint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/- unchecked((uint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		public KJEECNIHFNO(int _003C_003E1__state)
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
			ResUpdateSys resUpdateSys = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Singleton<DownloadSys>.Instance.PACENJGELAL();
				Singleton<DownloadSys>.Instance.DJDHLGCODGM(resUpdateSys.KHBICHEJAAD, resUpdateSys.FNPCINGOKNP);
				if (resUpdateSys.FNPCINGOKNP > 1048576)
				{
					resUpdateSys.BLLJPNLMLDE = true;
				}
				goto IL_0092;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0092;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00dd;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_022d;
				}
				IL_0092:
				if (!resUpdateSys.KHBICHEJAAD.JIDNMPFPDJG)
				{
					DNJBEJGCEKM message = new DNJBEJGCEKM(40005u, resUpdateSys);
					Singleton<MessageSystemEx>.Instance.SendMessage(message);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (resUpdateSys.KHBICHEJAAD.EAHGOMDHCEI)
				{
					return false;
				}
				Singleton<DownloadSys>.Instance.MJJIHFMJLKP(resUpdateSys.POKKGFDILFD);
				goto IL_00dd;
				IL_00dd:
				if (!Singleton<DownloadSys>.Instance.FIKELKBLIEF())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (!resUpdateSys.KHBICHEJAAD.AFBHPBNOHIE)
				{
					resUpdateSys.MBKMOJOJCHF.Clear();
					foreach (KeyValuePair<string, HPMMEJDKJFO> item in resUpdateSys.ONGIMKJOKBL)
					{
						if (item.Value.AKNJKOFMJOE == NEKKDAPIFPA.eVerState_DownLoad && !resUpdateSys.MBKMOJOJCHF.Contains(item.Value.CIIINPEKOPE))
						{
							resUpdateSys.MBKMOJOJCHF.Add(item.Value.CIIINPEKOPE);
						}
					}
					foreach (string item2 in resUpdateSys.KMFHMCGMOAG)
					{
						if (!resUpdateSys.MBKMOJOJCHF.Contains(item2))
						{
							resUpdateSys.MBKMOJOJCHF.Add(item2);
						}
					}
					if (resUpdateSys.MBKMOJOJCHF.Count > 0)
					{
						Singleton<DownloadSys>.Instance.PACENJGELAL();
						Singleton<DownloadSys>.Instance.PDFKAIAHBFM(resUpdateSys.MBKMOJOJCHF, resUpdateSys.FMMMBEBAHLP, resUpdateSys.LHHHFELBFJF, resUpdateSys.KNHEKOKNLGG);
					}
					else
					{
						resUpdateSys.KNHEKOKNLGG();
					}
					goto IL_022d;
				}
				MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(101L), LanguageDataManager.Instance.GetLanguageStringContent(108L));
				resUpdateSys.NFJBPFNHMAP = DAOEPPJPCAD.eUnPack;
				resUpdateSys.PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eUnPack, "下载所需资源完毕！开始解压");
				ClientConfig.RecordCacheResVersion();
				return false;
				IL_022d:
				if (!Singleton<DownloadSys>.Instance.COABGMBIADE())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				resUpdateSys.EACIBICAIIM();
				Singleton<DownloadSys>.Instance.KNPLAMCIIIA();
				return false;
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
	private sealed class FMDNLEGMEFK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ResUpdateSys _003C_003E4__this;

		private AsyncOperationHandle<IResourceLocator> _003CinitAsync_003E5__2;

		private AsyncOperationHandle<List<string>> _003CcheckUpdate_003E5__3;

		private IEnumerable _003Cdsa_003E5__4;

		private AsyncOperationHandle<long> _003CdownloadSizeAsync_003E5__5;

		private AsyncOperationHandle<List<IResourceLocator>> _003CupdateCatalogs_003E5__6;

		private AsyncOperationHandle _003CdownloadDependenciesAsync_003E5__7;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/- Unsafe.Read<object>(unchecked((void*)(nint)/*Error near IL_0003: Stack underflow*/)))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/- Unsafe.Read<object>(unchecked((void*)(nint)/*Error near IL_0003: Stack underflow*/)))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		public FMDNLEGMEFK(int _003C_003E1__state)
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
			ResUpdateSys resUpdateSys = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CinitAsync_003E5__2 = Addressables.InitializeAsync(autoReleaseHandle: false);
				_003C_003E2__current = _003CinitAsync_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003CcheckUpdate_003E5__3 = Addressables.CheckForCatalogUpdates(autoReleaseHandle: false);
				_003C_003E2__current = _003CcheckUpdate_003E5__3;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Cdsa_003E5__4 = null;
				if (_003CcheckUpdate_003E5__3.Result.Count != 0)
				{
					_003CupdateCatalogs_003E5__6 = Addressables.UpdateCatalogs(_003CcheckUpdate_003E5__3.Result, autoReleaseHandle: false);
					_003C_003E2__current = _003CupdateCatalogs_003E5__6;
					_003C_003E1__state = 3;
					return true;
				}
				_003Cdsa_003E5__4 = _003CinitAsync_003E5__2.Result.Keys.Where((object s) =>
				{
					//IL_0003: Invalid comparison between Unknown and I
					//IL_0009: Invalid comparison between Unknown and I4
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0008: Stack underflow*/ <= (nint)(nuint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000e: Stack underflow*/ <= 6)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0011: Stack underflow*/* /*Error near IL_0011: Stack underflow*/;
					/*Error near IL_0011: Read out of bounds.*/;
				}).ToArray();
				goto IL_0175;
			case 3:
				_003C_003E1__state = -1;
				_003Cdsa_003E5__4 = _003CupdateCatalogs_003E5__6.Result.get_Item(0).Keys.Where((object s) =>
				{
					//IL_0003: Invalid comparison between Unknown and I
					//IL_0009: Invalid comparison between Unknown and I4
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0008: Stack underflow*/ <= (nint)(nuint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000e: Stack underflow*/ <= 6)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0011: Stack underflow*/* /*Error near IL_0011: Stack underflow*/;
					/*Error near IL_0011: Read out of bounds.*/;
				}).ToArray();
				_003CupdateCatalogs_003E5__6 = default;
				goto IL_0175;
			case 4:
			{
				_003C_003E1__state = -1;
				long result = _003CdownloadSizeAsync_003E5__5.Result;
				UnityEngine.Debug.LogError($"Need DownloadSize : {result}");
				Addressables.Release(_003CdownloadSizeAsync_003E5__5);
				if (result > 0)
				{
					_003CdownloadDependenciesAsync_003E5__7 = Addressables.DownloadDependenciesAsync(_003Cdsa_003E5__4, Addressables.MergeMode.Union);
					Singleton<DownloadSys>.Instance.PFGELIJBIBP(_003CdownloadDependenciesAsync_003E5__7);
					_003C_003E2__current = _003CdownloadDependenciesAsync_003E5__7;
					_003C_003E1__state = 5;
					return true;
				}
				break;
			}
			case 5:
				{
					_003C_003E1__state = -1;
					Addressables.Release(_003CdownloadDependenciesAsync_003E5__7);
					_003CdownloadDependenciesAsync_003E5__7 = default;
					break;
				}
				IL_0175:
				_003CdownloadSizeAsync_003E5__5 = Addressables.GetDownloadSizeAsync(_003Cdsa_003E5__4);
				_003C_003E2__current = _003CdownloadSizeAsync_003E5__5;
				_003C_003E1__state = 4;
				return true;
			}
			resUpdateSys.EACIBICAIIM();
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

	public string EJOJFPJEDKD = FFHMEDHDOCG.AFCJHBHEIOE();

	private DBHDBIKGOGL PMGEGBACKCE;

	private long FNPCINGOKNP;

	[CompilerGenerated]
	private DAOEPPJPCAD KHMDBNHAFNM__BackingField = DAOEPPJPCAD.eNone;

	[CompilerGenerated]
	private DAOEPPJPCAD LCJONFOMKJD__BackingField = DAOEPPJPCAD.eNone;

	private readonly List<string> DJPAAENMBPH = new List<string>();

	private readonly List<string> KMFHMCGMOAG = new List<string>();

	private readonly FJNGGLNOJLE KHBICHEJAAD = new FJNGGLNOJLE();

	private readonly List<string> MBKMOJOJCHF = new List<string>();

	private Dictionary<string, HPMMEJDKJFO> ONGIMKJOKBL = new Dictionary<string, HPMMEJDKJFO>();

	private readonly Dictionary<string, HPMMEJDKJFO> GHPCAIFAGFP = new Dictionary<string, HPMMEJDKJFO>();

	private readonly Dictionary<string, HPMMEJDKJFO> CJNENJLBCBK = new Dictionary<string, HPMMEJDKJFO>();

	private readonly Dictionary<string, HPMMEJDKJFO> POKPMNNIBNJ = new Dictionary<string, HPMMEJDKJFO>();

	private bool INHNEFFNNMO;

	private int DCFAHOMFEDB;

	public bool ALCGNIEFOID;

	private readonly object EFOODDLPBJO = new object();

	private bool AGJEGNIKCNC;

	public const string MBKFLNBKDKK = "Current_AB_Version.txt";

	public const string BBJNMBNNAFM = "Origin_AB_Version.txt";

	public const string IKJBGEPPACF = "Version.txt";

	private const string GHEEMBCKGPC = "PreAssetBundlePackVersion.txt";

	private bool BLLJPNLMLDE;

	public DAOEPPJPCAD NFJBPFNHMAP
	{
		[CompilerGenerated]
		get
		{
			return KHMDBNHAFNM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHMDBNHAFNM__BackingField = value;
		}
	}

	public DAOEPPJPCAD MNMCPGNPPGD
	{
		[CompilerGenerated]
		get
		{
			return LCJONFOMKJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCJONFOMKJD__BackingField = value;
		}
	}

	public long FDCMJANPHEF
	{
		get
		{
			return FNPCINGOKNP;
		}
		set
		{
			FNPCINGOKNP = value;
		}
	}

	public bool FGNFKLDIGFC => INHNEFFNNMO;

	public bool IJIDOKGHBAP => AGJEGNIKCNC;

	private void CGCHDNBNBEC(JLFKBNFNEBD.CECPENCICKD CLPIBAHMDDP, object DMLAAAJAFLL)
	{
		switch (CLPIBAHMDDP)
		{
		case JLFKBNFNEBD.CECPENCICKD.eBeginErr:
			MNMCPGNPPGD = DAOEPPJPCAD.eFailed;
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eFailed, "开始解压PB文件失败");
			break;
		case JLFKBNFNEBD.CECPENCICKD.eUnpackErr:
			MNMCPGNPPGD = DAOEPPJPCAD.eFailed;
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eFailed, "解压PB文件失败");
			break;
		case JLFKBNFNEBD.CECPENCICKD.eProcess:
			MNMCPGNPPGD = DAOEPPJPCAD.eLoading;
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eLoading, "表格解压中...");
			break;
		case JLFKBNFNEBD.CECPENCICKD.eFinish:
			GameRoot.Instance.StartCoroutineSys(FJPNGJNNGDI((List<string>)DMLAAAJAFLL));
			GameSettingConfig.SetString("StcTableVersion", ClientConfig.StcTableVersion);
			break;
		}
	}

	private void KNHEKOKNLGG()
	{
		GameRoot.Instance.StartCoroutine(Singleton<DownloadSys>.Instance.GFMONMNLFKJ());
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eUnPack, "验证资源完整性！", 1f);
	}

	public void MMEPFGBGDLI()
	{
		LKPKEOCIFAI.GCOIBHGFMOC();
		LKPKEOCIFAI.PIHOIOOGINC();
		LanguageDataManager.Instance.GCOIBHGFMOC();
		AGJEGNIKCNC = false;
	}

	private bool JHGKGBCKJJO(bool JAFJDFKPBJH = true)
	{
		bool result = false;
		if (JAFJDFKPBJH)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, HPMMEJDKJFO> item in ONGIMKJOKBL)
			{
				if (!CJNENJLBCBK.ContainsKey(item.Key))
				{
					string fBIHLBMACFJ = EJOJFPJEDKD + item.Value.CIIINPEKOPE;
					if (KBEBLHEANKM.FNDHHNMBBIP(fBIHLBMACFJ))
					{
						KBEBLHEANKM.MJDJGCKFIPP(fBIHLBMACFJ);
					}
					string fBIHLBMACFJ2 = EJOJFPJEDKD + item.Value.BBGPDNGGENH.Replace(".gf", ".ab");
					if (KBEBLHEANKM.FNDHHNMBBIP(fBIHLBMACFJ2))
					{
						KBEBLHEANKM.MJDJGCKFIPP(fBIHLBMACFJ2);
					}
					ONGIMKJOKBL.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_Delete;
					list.Add(item.Key);
					result = true;
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (ONGIMKJOKBL.ContainsKey(list.get_Item(i)) && ONGIMKJOKBL.get_Item(list.get_Item(i)).AKNJKOFMJOE == NEKKDAPIFPA.eVerState_Delete)
				{
					ONGIMKJOKBL.Remove(list.get_Item(i));
				}
			}
			list.Clear();
		}
		return result;
	}

	public bool DHMKOKJDKDJ()
	{
		if (IOFHDGMCFIB())
		{
			return GKAMHAMKFCN();
		}
		return false;
	}

	[IteratorStateMachine(typeof(MKMNBNMHDNM))]
	private IEnumerator FDPMNDILNJI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MKMNBNMHDNM(0);
	}

	[IteratorStateMachine(typeof(LNCNBKOOBGD))]
	private IEnumerator BHPFLAAMCDF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LNCNBKOOBGD(0)
		{
			_003C_003E4__this = this
		};
	}

	public void LoadStaticTablePB(bool force = false)
	{
		if (!(!AGJEGNIKCNC | force))
		{
			return;
		}
		_ = (float)GC.GetTotalMemory(forceFullCollection: false) / 1048576f;
		bool fAIPBHIEHGC = false;
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM(), fAIPBHIEHGC);
		HOMJKCMHFCE.OGBDKFPOIJN();
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			if (GameSettingConfig.GetInt("LanguageTypeKey", -1) == -1)
			{
				LanguageDataManager.Instance.GOKENNHLHMN(DMKMMCGGAKC.VT_VI);
			}
			else
			{
				LanguageDataManager.Instance.GOKENNHLHMN(GameRoot.Instance.LanguageType);
			}
		}
		else
		{
			LanguageDataManager.Instance.GOKENNHLHMN(GameRoot.Instance.LanguageType);
		}
		DMAIBPDOCDD.DEBCBGEGIBJ?.IBCPGJKHAOP();
		AGJEGNIKCNC = true;
		_ = (float)GC.GetTotalMemory(forceFullCollection: false) / 1048576f;
	}

	private void FMMMBEBAHLP(string OICLNGFHCKK, float CJKIMHCCNEJ)
	{
		DNJBEJGCEKM message = new DNJBEJGCEKM(40004u, this, OICLNGFHCKK + CJKIMHCCNEJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(message);
	}

	private void EACIBICAIIM()
	{
		if (FGNFKLDIGFC)
		{
			foreach (DMKMMCGGAKC value in Enum.GetValues(typeof(DMKMMCGGAKC)))
			{
				Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << (int)value;
			}
		}
		DNJBEJGCEKM message = new DNJBEJGCEKM(40002u, this);
		Singleton<MessageSystemEx>.Instance.SendMessage(message);
		NFJBPFNHMAP = DAOEPPJPCAD.eFinish;
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eAllFinish, "所有资源准备完毕！");
		Resources.UnloadUnusedAssets();
		EOPCPEGJJOK();
	}

	private bool GKAMHAMKFCN()
	{
		if (ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			return NFJBPFNHMAP == DAOEPPJPCAD.eFinish;
		}
		if (ResUpdateConfig.Instance.GCHENPEGCJB)
		{
			return NFJBPFNHMAP == DAOEPPJPCAD.eFinish;
		}
		return true;
	}

	public void GECIMDDILEI()
	{
		foreach (KeyValuePair<string, HPMMEJDKJFO> item in ONGIMKJOKBL)
		{
			item.Value.AKNJKOFMJOE = NEKKDAPIFPA.eVerState_UnPackOK;
		}
		EAKOELFGMKL();
		KHBICHEJAAD.GGMBBFPLMHH();
		PlayerPrefs.SetInt("IsNotFirstTime", 1);
		PlayerPrefs.Save();
		INHNEFFNNMO = false;
	}

	public void NIKLJILNBKJ(int JMEIJPMFFPG, Action JJKNCOLEFOO)
	{
		NCGOMLGHFIF CS_0024_003C_003E8__locals8 = new NCGOMLGHFIF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.voiceLanguage = JMEIJPMFFPG;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		MessageBox.BPCBNHFGCLI(HOMJKCMHFCE.OEFJKLGKDEC(104057), HOMJKCMHFCE.CEKDGPMKOLP(104058, HOMJKCMHFCE.OEFJKLGKDEC(104039 + CS_0024_003C_003E8__locals8.voiceLanguage)), HOMJKCMHFCE.OEFJKLGKDEC(104059), null, (object obj) =>
		{
			if (CriWareAudioController.IMEHFOJFKKB != null)
			{
				CriWareAudioController.IMEHFOJFKKB.characterSource.BGEOHDGJPOC();
			}
			CriWareAudioController.JDBMEMIBOGP();
			Directory.Delete(CS_0024_003C_003E8__locals8._003C_003E4__this.ONBGJKMJBCM(CS_0024_003C_003E8__locals8.voiceLanguage), recursive: true);
			Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC &= int.MaxValue - (1 << CS_0024_003C_003E8__locals8.voiceLanguage);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}, null);
	}

	[IteratorStateMachine(typeof(KJEECNIHFNO))]
	private IEnumerator MPKHEKHMEHM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KJEECNIHFNO(0)
		{
			_003C_003E4__this = this
		};
	}

	public void DKCOLMBDFIK(DBHDBIKGOGL PJOEPJLIBJB)
	{
		string fBIHLBMACFJ = EJOJFPJEDKD + "Version.txt";
		INHNEFFNNMO = !KBEBLHEANKM.FNDHHNMBBIP(fBIHLBMACFJ);
		INHNEFFNNMO = !KBEBLHEANKM.FNDHHNMBBIP(fBIHLBMACFJ);
		PMGEGBACKCE = PJOEPJLIBJB;
		LKPKEOCIFAI.GCOIBHGFMOC();
		LKPKEOCIFAI.PIHOIOOGINC();
		LanguageDataManager.Instance.GCOIBHGFMOC();
		AGJEGNIKCNC = false;
		NFJBPFNHMAP = DAOEPPJPCAD.eNone;
	}

	private void EOPCPEGJJOK()
	{
		Singleton<DownloadSys>.Instance.GGMBBFPLMHH();
		KHBICHEJAAD.GGMBBFPLMHH();
		MBKMOJOJCHF.Clear();
		KMFHMCGMOAG.Clear();
		ONGIMKJOKBL.Clear();
		GHPCAIFAGFP.Clear();
	}

	private void HODGNCEABMH(int DAMHLNJLCPB)
	{
		uint resForceVersion = (uint)ClientConfig.ResForceVersion;
		string arg = FFHMEDHDOCG.MKPLGHLIBOA + ResUpdateConfig.OHANFMNNFOF(resForceVersion) + "AllResource";
		for (int i = 0; i < DAMHLNJLCPB; i++)
		{
			string item = $"{arg}{i}.gf";
			DJPAAENMBPH.Add(item);
		}
	}

	private void BCMKDBGNHEA()
	{
		Singleton<DownloadSys>.Instance.DKKNIPCLNGP();
	}

	private void HCHPFOPEPFM()
	{
		GameRoot.Instance.StartCoroutineSys(MPKHEKHMEHM());
	}

	[Conditional("UNITY_EDITOR")]
	public void OHGNNHGGFJD()
	{
		string text = FFHMEDHDOCG.DDEILPGDLMM() + "_" + DebugCenter.Instance.BackupTableVersion;
		if (!Directory.Exists(text))
		{
			UnityEngine.Debug.LogError("路径不存在! path: " + text);
			return;
		}
		ENJFPJKNDBM(text, FFHMEDHDOCG.DDEILPGDLMM());
		GameSettingConfig.SetString("StcTableVersion", DebugCenter.Instance.BackupTableVersion.ToString());
	}

	public void NCBAGFNEIGM(int JMEIJPMFFPG, Action JJKNCOLEFOO)
	{
		ONGJDDHKAPA CS_0024_003C_003E8__locals14 = new ONGJDDHKAPA();
		CS_0024_003C_003E8__locals14.voiceLanguage = JMEIJPMFFPG;
		CS_0024_003C_003E8__locals14.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals14.downloadVoiceHandler = new CEMMFAGMBBM();
		CS_0024_003C_003E8__locals14.downloadVoiceHandler.LPGHBBNLIFA();
		long num = CS_0024_003C_003E8__locals14.downloadVoiceHandler.JPCLPFHCANI(CS_0024_003C_003E8__locals14.voiceLanguage);
		if (num == 0L)
		{
			HCHPFOPEPFM();
			Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << CS_0024_003C_003E8__locals14.voiceLanguage;
			CS_0024_003C_003E8__locals14.callback?.Invoke();
			return;
		}
		string jEDEDILFJAK = num / 1048576 + " MB";
		MessageBox.BPCBNHFGCLI(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.CEKDGPMKOLP(104056, jEDEDILFJAK), (Action)(() =>
		{
		}), (object obj) =>
		{
			Action jJKNCOLEFOO = () =>
			{
				Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << CS_0024_003C_003E8__locals14.voiceLanguage;
				CS_0024_003C_003E8__locals14.callback?.Invoke();
				CS_0024_003C_003E8__locals14.downloadVoiceHandler.GCOIBHGFMOC();
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUpdatePanel, CS_0024_003C_003E8__locals14.downloadVoiceHandler, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			CS_0024_003C_003E8__locals14.downloadVoiceHandler.FDPDAKJBCLF(jJKNCOLEFOO);
		}, (object o) =>
		{
			CS_0024_003C_003E8__locals14.downloadVoiceHandler.GCOIBHGFMOC();
		});
	}

	[Conditional("UNITY_EDITOR")]
	public void DAOFEGPJJPC(string BLGLBIDGNHI = null)
	{
		if (string.IsNullOrEmpty(BLGLBIDGNHI))
		{
			BLGLBIDGNHI = DebugCenter.Instance.TableAddress;
		}
		string text = BLGLBIDGNHI + "/xml";
		_ = BLGLBIDGNHI + "/parsetool/";
		if (Directory.Exists(text + ".idea"))
		{
			new DirectoryInfo(text + ".idea").Delete(recursive: true);
		}
		string dGDACDCAAPM = BLGLBIDGNHI + "/parsetool/tmp/bytes";
		string jPKKICFJBGJ = EJOJFPJEDKD + "Table/";
		ENJFPJKNDBM(dGDACDCAAPM, jPKKICFJBGJ);
		MNMCPGNPPGD = DAOEPPJPCAD.eFinish;
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eStaticFinish, "表格加载完毕！");
	}

	private void LHHHFELBFJF(string FBIHLBMACFJ, float LOBBOAHCMON)
	{
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eUnPack, "下载所需资源完毕！正在解压(2/2)：" + LOBBOAHCMON.ToString("P"), LOBBOAHCMON);
	}

	[IteratorStateMachine(typeof(EPEIEPAHLJC))]
	private IEnumerator DAJKCJJGACE(bool BHCIFAKBNFI = false)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EPEIEPAHLJC(0)
		{
			_003C_003E4__this = this,
			updateRedPoint = BHCIFAKBNFI
		};
	}

	private void GAEJFDGGKOL(object CDEPJCBIHMP)
	{
		FNPCINGOKNP = 0L;
		EOPCPEGJJOK();
	}

	private string DONKGDDELLN()
	{
		return Singlet<PlatformLoginManager>.Instance.AccountAgent.ChannelId;
	}

	private void BNFFFKJFFHF(object CDEPJCBIHMP)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUpdatePanel, CDEPJCBIHMP, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		Singleton<ResUpdateSys>.Instance.HCHPFOPEPFM();
	}

	private void DJFAGEGKHFM()
	{
		LoggerHelper.Info("重新下载缓存");
		MNMCPGNPPGD = DAOEPPJPCAD.eLoading;
		NFJBPFNHMAP = DAOEPPJPCAD.eNone;
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eLoading, "正在下载表格文件...");
	}

	public void BIDFLBHNBJB()
	{
		LoggerHelper.Info("清除所有缓存");
		INHNEFFNNMO = true;
		IKDNOFOOPBA();
		BCMKDBGNHEA();
		EOPCPEGJJOK();
		string eJOJFPJEDKD = EJOJFPJEDKD;
		try
		{
			FileSystemInfo[] fileSystemInfos = new DirectoryInfo(eJOJFPJEDKD).GetFileSystemInfos();
			foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
			{
				if (fileSystemInfo is DirectoryInfo)
				{
					new DirectoryInfo(fileSystemInfo.FullName).Delete(recursive: true);
				}
				else
				{
					File.Delete(fileSystemInfo.FullName);
				}
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("清除缓存失败:" + ex.Message);
		}
		DJFAGEGKHFM();
	}

	public void PNMLHBLHILO()
	{
		LKPKEOCIFAI.GCOIBHGFMOC();
		LKPKEOCIFAI.PIHOIOOGINC();
		LanguageDataManager.Instance.GCOIBHGFMOC();
		AGJEGNIKCNC = false;
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eLoading, "正在下载表格文件...");
	}

	private static void AHNKFEPFEKO(object CDEPJCBIHMP)
	{
	}

	private void EHILOKDPICL()
	{
		GameRoot.Instance.StartCoroutineSys(INOKNIIPCGA());
	}

	public static void DAEPGDGIDII(object CDEPJCBIHMP)
	{
		Application.Quit();
	}

	private void POKKGFDILFD(string FBIHLBMACFJ, float LOBBOAHCMON)
	{
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eUnPack, "下载所需资源完毕！正在解压(1/2)：" + LOBBOAHCMON.ToString("P"), LOBBOAHCMON);
	}

	public void OAJGLAIMIFD()
	{
		GameRoot.Instance.StartCoroutineSys(MNJOKEBBIOI());
	}

	private bool BLMLJHDBOJK()
	{
		return KBEBLHEANKM.KLBPDDKEIKG(FFHMEDHDOCG.DDEILPGDLMM());
	}

	private bool PELCLKOKBKI(int JMEIJPMFFPG, string OICLNGFHCKK)
	{
		if (OICLNGFHCKK.Contains(string.Format("{0}-Voice-{1}", FFHMEDHDOCG.FLHMOPDKOMF().Replace("/", "-"), (DMKMMCGGAKC)JMEIJPMFFPG)))
		{
			if (!OICLNGFHCKK.Contains($"_{(DMKMMCGGAKC)JMEIJPMFFPG}_acb.gf"))
			{
				return OICLNGFHCKK.Contains($"_{(DMKMMCGGAKC)JMEIJPMFFPG}_awb.gf");
			}
			return true;
		}
		return false;
	}

	private void ENJFPJKNDBM(string DGDACDCAAPM, string JPKKICFJBGJ)
	{
		try
		{
			if (!Directory.Exists(JPKKICFJBGJ))
			{
				Directory.CreateDirectory(JPKKICFJBGJ);
			}
			string[] directories = Directory.GetDirectories(DGDACDCAAPM, "*", SearchOption.AllDirectories);
			for (int i = 0; i < directories.Length; i++)
			{
				Directory.CreateDirectory(directories[i].Replace(DGDACDCAAPM, JPKKICFJBGJ));
			}
			directories = Directory.GetFiles(DGDACDCAAPM, "*.*", SearchOption.AllDirectories);
			foreach (string obj in directories)
			{
				File.Copy(obj, obj.Replace(DGDACDCAAPM, JPKKICFJBGJ), overwrite: true);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("文件拷贝失败，失败原因：" + ex.Message);
		}
	}

	public void KGKCFHPDOCO()
	{
		GameRoot.Instance.StartCoroutine(DAJKCJJGACE(BHCIFAKBNFI: true));
		GameRoot.Instance.StartCoroutine(JLPKDFKLJJM());
	}

	[IteratorStateMachine(typeof(NMDFOOICIHL))]
	public IEnumerator FJPNGJNNGDI(List<string> DEAPGBKDKFD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NMDFOOICIHL(0)
		{
			_003C_003E4__this = this,
			files = DEAPGBKDKFD
		};
	}

	private void MDLNEIKGLBP(Dictionary<string, HPMMEJDKJFO> BAOMMNLINGM)
	{
		foreach (KeyValuePair<string, HPMMEJDKJFO> item in BAOMMNLINGM)
		{
			if (ONGIMKJOKBL.ContainsKey(item.Key))
			{
				if (!ONGIMKJOKBL.get_Item(item.Key).OCJCCLNALOH.Equals(item.Value.OCJCCLNALOH))
				{
					ONGIMKJOKBL.get_Item(item.Key).OCJCCLNALOH = item.Value.OCJCCLNALOH;
					ONGIMKJOKBL.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
					ONGIMKJOKBL.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
					ONGIMKJOKBL.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
				}
				else if (ONGIMKJOKBL.get_Item(item.Key).AKNJKOFMJOE == NEKKDAPIFPA.eVerState_None)
				{
					ONGIMKJOKBL.get_Item(item.Key).OCJCCLNALOH = item.Value.OCJCCLNALOH;
					ONGIMKJOKBL.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
					ONGIMKJOKBL.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
					ONGIMKJOKBL.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
				}
				else
				{
					string oNECLGPFCNG = EJOJFPJEDKD + item.Value.CIIINPEKOPE;
					bool flag = Singleton<JIHMNDGPNMF>.Instance.PADJFNPOCDL(oNECLGPFCNG);
					bool flag2 = Singleton<JIHMNDGPNMF>.Instance.KFDFEMMCGDH(item.Key, item.Value.OCJCCLNALOH);
					if (!flag && !flag2)
					{
						ONGIMKJOKBL.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
						ONGIMKJOKBL.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
						ONGIMKJOKBL.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
					}
				}
				ONGIMKJOKBL.get_Item(item.Key).CIIINPEKOPE = item.Value.CIIINPEKOPE;
			}
			else
			{
				ONGIMKJOKBL.set_Item(item.Key, new HPMMEJDKJFO(item.Value.CIIINPEKOPE, item.Value.OCJCCLNALOH, item.Value.LHCFGPOEDJO.ToString(), NEKKDAPIFPA.eVerState_None, item.Value.JFDADDCINKK));
			}
		}
	}

	public void CCGIHMIOHHI(string LJOKKHADJFE, string[] INMEINFMLPO, NEKKDAPIFPA MBDPGGCDIIP)
	{
		string key = HPMMEJDKJFO.EKFDMLBGKIG(LJOKKHADJFE);
		if (ONGIMKJOKBL.ContainsKey(key))
		{
			ONGIMKJOKBL.get_Item(key).AKNJKOFMJOE = MBDPGGCDIIP;
			EAKOELFGMKL();
			return;
		}
		if (!LJOKKHADJFE.Contains("AllResource"))
		{
			LoggerHelper.Info("切换version状态错误");
			return;
		}
		for (int i = 0; i < INMEINFMLPO.Length; i++)
		{
			string text = INMEINFMLPO[i].Replace(".ab", ".gf");
			string key2 = FFHMEDHDOCG.MKPLGHLIBOA + text;
			if (!POKPMNNIBNJ.ContainsKey(key2) && ONGIMKJOKBL.ContainsKey(key2))
			{
				ONGIMKJOKBL.get_Item(key2).AKNJKOFMJOE = MBDPGGCDIIP;
			}
		}
		EAKOELFGMKL();
	}

	private void PKGNMDOBGHD(bool GJNONNLBMBE)
	{
		try
		{
			Type type = Type.GetType("TableHelperBase");
			if (type == null)
			{
				Console.WriteLine("未找到 TableHelperBase 类型");
				return;
			}
			FieldInfo field = type.GetField("s_ForcePreLoad", BindingFlags.Static | BindingFlags.NonPublic);
			if (field == null)
			{
				Console.WriteLine("未找到 s_ForcePreLoad 属性");
				return;
			}
			if (!field.IsPublic)
			{
				Console.WriteLine("isLogOpen 属性是只读的");
			}
			field.SetValue(null, GJNONNLBMBE);
			Console.WriteLine("成功设置 LogU.isLogOpen = true");
		}
		catch (Exception ex)
		{
			Console.WriteLine("设置属性时发生错误: " + ex.Message);
		}
	}

	public void LFADFCDOLMD()
	{
		PMGEGBACKCE = null;
	}

	public void JBJCKNELCIN()
	{
		MNMCPGNPPGD = DAOEPPJPCAD.eNone;
	}

	private bool IOFHDGMCFIB()
	{
		return MNMCPGNPPGD == DAOEPPJPCAD.eFinish;
	}

	private void EAKOELFGMKL()
	{
		lock (DownloadSys.LNJJNCINMPG)
		{
			string path = EJOJFPJEDKD + "Version.txt";
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			using FileStream fileStream = new FileStream(path, FileMode.Create);
			using StreamWriter streamWriter = new StreamWriter(fileStream);
			foreach (KeyValuePair<string, HPMMEJDKJFO> item in ONGIMKJOKBL)
			{
				HPMMEJDKJFO value = item.Value;
				int aKNJKOFMJOE = (int)value.AKNJKOFMJOE;
				string value2 = value.CIIINPEKOPE + "#" + value.OCJCCLNALOH + "#" + value.LHCFGPOEDJO + "#" + aKNJKOFMJOE;
				streamWriter.WriteLine(value2);
			}
			streamWriter.Close();
			fileStream.Close();
		}
	}

	public void HJNODPCGDKE(string BLGLBIDGNHI, DMKMMCGGAKC GGJODPLAGIM, CancellationToken FLJLLILPOHI, bool KOIOGLNOFPH = false)
	{
		if (!(!AGJEGNIKCNC | KOIOGLNOFPH))
		{
			return;
		}
		bool fAIPBHIEHGC = false;
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return;
		}
		LKPKEOCIFAI.LBMFBKMKOMM(BLGLBIDGNHI, fAIPBHIEHGC);
		if (!FLJLLILPOHI.IsCancellationRequested)
		{
			HOMJKCMHFCE.OGBDKFPOIJN();
			if (!FLJLLILPOHI.IsCancellationRequested)
			{
				LanguageDataManager.Instance.GOKENNHLHMN(GGJODPLAGIM);
				AGJEGNIKCNC = true;
			}
		}
	}

	public void INCANLEPHFL()
	{
		MNMCPGNPPGD = DAOEPPJPCAD.eFinish;
		PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eStaticFinish, "表格解压完毕！");
		LoggerHelper.Info("表格解压完毕");
		CLFBMCNPKPA();
		lock (EFOODDLPBJO)
		{
			ALCGNIEFOID = false;
		}
	}

	public bool KENHLCCPDEP(int JMEIJPMFFPG)
	{
		if (Directory.Exists(ONBGJKMJBCM(JMEIJPMFFPG)))
		{
			return (Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC & (1 << JMEIJPMFFPG)) > 0;
		}
		return false;
	}

	public static void AFOPPHKBFDJ(object IPODINLBFGB)
	{
		if (GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.IOS && (GameRoot.Instance.LoginServerType == 0 || GameRoot.Instance.LoginServerType == 5))
		{
			ClientTools.OpenURL(IPODINLBFGB.ToString());
		}
		Application.Quit();
	}

	private void FOHKKJLOPFB(int JMEIJPMFFPG)
	{
		FNPCINGOKNP = 0L;
		bool flag = false;
		flag = JHGKGBCKJJO();
		Dictionary<string, HPMMEJDKJFO> dictionary = (FGNFKLDIGFC ? GHPCAIFAGFP : CJNENJLBCBK);
		Dictionary<string, HPMMEJDKJFO> dictionary2;
		if (FGNFKLDIGFC)
		{
			dictionary2 = new Dictionary<string, HPMMEJDKJFO>();
			if (ClientConfig.CacheResVersion == null || ClientConfig.CacheResVersion != ClientConfig.ResVersion)
			{
				flag = true;
			}
		}
		else
		{
			dictionary2 = ONGIMKJOKBL;
		}
		foreach (KeyValuePair<string, HPMMEJDKJFO> item in dictionary)
		{
			if (dictionary2.ContainsKey(item.Key))
			{
				if (!dictionary2.get_Item(item.Key).OCJCCLNALOH.Equals(item.Value.OCJCCLNALOH))
				{
					dictionary2.get_Item(item.Key).OCJCCLNALOH = item.Value.OCJCCLNALOH;
					dictionary2.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
					dictionary2.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
					dictionary2.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
					flag = true;
				}
				else if (dictionary2.get_Item(item.Key).AKNJKOFMJOE == NEKKDAPIFPA.eVerState_None)
				{
					dictionary2.get_Item(item.Key).OCJCCLNALOH = item.Value.OCJCCLNALOH;
					dictionary2.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
					dictionary2.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
					dictionary2.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
					flag = true;
				}
				else
				{
					string oNECLGPFCNG = EJOJFPJEDKD + item.Value.CIIINPEKOPE;
					bool flag2 = Singleton<JIHMNDGPNMF>.Instance.PADJFNPOCDL(oNECLGPFCNG);
					bool flag3 = Singleton<JIHMNDGPNMF>.Instance.KFDFEMMCGDH(item.Key, item.Value.OCJCCLNALOH);
					if (!flag2 && !flag3)
					{
						dictionary2.get_Item(item.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
						dictionary2.get_Item(item.Key).LHCFGPOEDJO = item.Value.LHCFGPOEDJO.ToString();
						dictionary2.get_Item(item.Key).JFDADDCINKK = item.Value.JFDADDCINKK;
					}
				}
				dictionary2.get_Item(item.Key).CIIINPEKOPE = item.Value.CIIINPEKOPE;
			}
			else
			{
				dictionary2.set_Item(item.Key, new HPMMEJDKJFO(item.Value.CIIINPEKOPE, item.Value.OCJCCLNALOH, item.Value.LHCFGPOEDJO.ToString(), NEKKDAPIFPA.eVerState_None, item.Value.JFDADDCINKK));
				if (ClientConfig.CacheResVersion == null || ClientConfig.CacheResVersion != ClientConfig.ResVersion)
				{
					flag = true;
				}
			}
		}
		if (!FGNFKLDIGFC)
		{
			EAKOELFGMKL();
		}
		if (FGNFKLDIGFC)
		{
			foreach (KeyValuePair<string, HPMMEJDKJFO> item2 in dictionary2)
			{
				long num = BGAHCCKEKPJ.OFGKCACBFKM(item2.Value.LHCFGPOEDJO);
				FNPCINGOKNP += num;
			}
			int dCFAHOMFEDB = DCFAHOMFEDB;
			HODGNCEABMH(dCFAHOMFEDB);
			foreach (string item3 in DJPAAENMBPH)
			{
				string pHLNAIOKPBH = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.BFDNFOCGAEL(item3, null, ClientConfig.BaseVersionPath);
				string text = EJOJFPJEDKD + item3.Replace(ClientConfig.BaseVersionPath + "/", "");
				string fBIHLBMACFJ = item3.Replace(ClientConfig.BaseVersionPath + "/", "");
				string text2 = text.Replace('\\', '/') + ".temp";
				if (flag)
				{
					KBEBLHEANKM.MJDJGCKFIPP(text);
					KBEBLHEANKM.MJDJGCKFIPP(text2);
				}
				long num2 = 0L;
				if (KBEBLHEANKM.FNDHHNMBBIP(text))
				{
					FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
					num2 = fileStream.Length;
					fileStream.Close();
					fileStream.Dispose();
					FNPCINGOKNP -= num2;
					Singleton<DownloadSys>.Instance.OKCOGKOFOGJ(fBIHLBMACFJ);
					continue;
				}
				if (KBEBLHEANKM.FNDHHNMBBIP(text2))
				{
					FileStream fileStream2 = new FileStream(text2, FileMode.Open, FileAccess.Read);
					num2 = fileStream2.Length;
					fileStream2.Close();
					fileStream2.Dispose();
				}
				FNPCINGOKNP -= num2;
				text = EJOJFPJEDKD + item3.Replace(ClientConfig.BaseVersionPath + "/", "");
				PPLCDHEFCKC gEAALJFOAAD = new PPLCDHEFCKC(item3, pHLNAIOKPBH, text, FDKMOCAIOJL, string.Empty, HHCMOEJOBGL: true);
				KHBICHEJAAD.EMJDKLOHPCE(gEAALJFOAAD);
			}
			KMFHMCGMOAG.Clear();
			foreach (KeyValuePair<string, HPMMEJDKJFO> item4 in CJNENJLBCBK)
			{
				string jFDADDCINKK = item4.Value.JFDADDCINKK;
				if (dictionary2.ContainsKey(item4.Key))
				{
					if (dictionary2.get_Item(item4.Key).OCJCCLNALOH != item4.Value.OCJCCLNALOH)
					{
						dictionary2.get_Item(item4.Key).OCJCCLNALOH = item4.Value.OCJCCLNALOH;
						dictionary2.get_Item(item4.Key).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_None;
						dictionary2.get_Item(item4.Key).LHCFGPOEDJO = item4.Value.LHCFGPOEDJO.ToString();
						POKPMNNIBNJ.set_Item(item4.Key, item4.Value);
						string pHLNAIOKPBH2 = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.BFDNFOCGAEL(item4.Value.CIIINPEKOPE, null, jFDADDCINKK);
						long num3 = BGAHCCKEKPJ.OFGKCACBFKM(item4.Value.LHCFGPOEDJO);
						string cLGOIOEBBPA = EJOJFPJEDKD + item4.Value.CIIINPEKOPE;
						PPLCDHEFCKC pPLCDHEFCKC = new PPLCDHEFCKC(item4.Value.CIIINPEKOPE, pHLNAIOKPBH2, cLGOIOEBBPA, FDKMOCAIOJL, item4.Value.OCJCCLNALOH);
						pPLCDHEFCKC.JPNFFLIBLCK = (ulong)num3;
						KHBICHEJAAD.EMJDKLOHPCE(pPLCDHEFCKC);
						FNPCINGOKNP += num3;
						KMFHMCGMOAG.Add(item4.Value.CIIINPEKOPE);
					}
					dictionary2.get_Item(item4.Key).CIIINPEKOPE = item4.Value.CIIINPEKOPE;
				}
				else
				{
					dictionary2.set_Item(item4.Key, new HPMMEJDKJFO(item4.Value.CIIINPEKOPE, item4.Value.OCJCCLNALOH, item4.Value.LHCFGPOEDJO.ToString(), NEKKDAPIFPA.eVerState_None, item4.Value.JFDADDCINKK));
					POKPMNNIBNJ.set_Item(item4.Key, item4.Value);
					string pHLNAIOKPBH3 = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.BFDNFOCGAEL(item4.Value.CIIINPEKOPE, null, jFDADDCINKK);
					long num4 = BGAHCCKEKPJ.OFGKCACBFKM(item4.Value.LHCFGPOEDJO);
					string cLGOIOEBBPA2 = EJOJFPJEDKD + item4.Value.CIIINPEKOPE;
					PPLCDHEFCKC pPLCDHEFCKC2 = new PPLCDHEFCKC(item4.Value.CIIINPEKOPE, pHLNAIOKPBH3, cLGOIOEBBPA2, FDKMOCAIOJL, item4.Value.OCJCCLNALOH);
					pPLCDHEFCKC2.JPNFFLIBLCK = (ulong)num4;
					KHBICHEJAAD.EMJDKLOHPCE(pPLCDHEFCKC2);
					FNPCINGOKNP += num4;
					KMFHMCGMOAG.Add(item4.Value.CIIINPEKOPE);
				}
			}
			ONGIMKJOKBL = dictionary2;
		}
		else
		{
			foreach (KeyValuePair<string, HPMMEJDKJFO> item5 in ONGIMKJOKBL)
			{
				string jFDADDCINKK2 = item5.Value.JFDADDCINKK;
				if (item5.Value.AKNJKOFMJOE == NEKKDAPIFPA.eVerState_None && (!MILJIJHKOLK(item5.Value.CIIINPEKOPE) || (MILJIJHKOLK(item5.Value.CIIINPEKOPE) && GEFKLIDAGAF(JMEIJPMFFPG, item5.Value.CIIINPEKOPE))))
				{
					POKPMNNIBNJ.set_Item(item5.Key, item5.Value);
					string pHLNAIOKPBH4 = FFHMEDHDOCG.BHKBIAFDOHM() + FFHMEDHDOCG.BFDNFOCGAEL(item5.Value.CIIINPEKOPE, null, jFDADDCINKK2);
					long num5 = BGAHCCKEKPJ.OFGKCACBFKM(item5.Value.LHCFGPOEDJO);
					string cLGOIOEBBPA3 = EJOJFPJEDKD + item5.Value.CIIINPEKOPE;
					PPLCDHEFCKC pPLCDHEFCKC3 = new PPLCDHEFCKC(item5.Value.CIIINPEKOPE, pHLNAIOKPBH4, cLGOIOEBBPA3, FDKMOCAIOJL, item5.Value.OCJCCLNALOH, HHCMOEJOBGL: true);
					pPLCDHEFCKC3.JPNFFLIBLCK = (ulong)num5;
					KHBICHEJAAD.EMJDKLOHPCE(pPLCDHEFCKC3);
					FNPCINGOKNP += num5;
				}
			}
		}
		if (FNPCINGOKNP == 0L)
		{
			HCHPFOPEPFM();
		}
		else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
		{
			string arg = FNPCINGOKNP / 1048576 + " MB";
			MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(13L), string.Format(LanguageDataManager.Instance.GetLanguageStringContent(9L), arg), null, CIJIKBNANLK, AHNKFEPFEKO, 0);
		}
		else
		{
			HCHPFOPEPFM();
		}
	}

	private void FDKMOCAIOJL(PPLCDHEFCKC OCHCFNECHMJ)
	{
		string text = HPMMEJDKJFO.EKFDMLBGKIG(OCHCFNECHMJ.NPKPEKBGICJ);
		if (text.Contains("AllResource"))
		{
			if (OCHCFNECHMJ.PMONIKDOOBB)
			{
				Singleton<DownloadSys>.Instance.OKCOGKOFOGJ(OCHCFNECHMJ.NPKPEKBGICJ);
			}
		}
		else if (ONGIMKJOKBL.ContainsKey(text))
		{
			if (OCHCFNECHMJ.NPKPEKBGICJ.EndsWith(".gf"))
			{
				ONGIMKJOKBL.get_Item(text).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_DownLoad;
			}
			else
			{
				ONGIMKJOKBL.get_Item(text).AKNJKOFMJOE = NEKKDAPIFPA.eVerState_UnPackOK;
			}
			EAKOELFGMKL();
			if (OCHCFNECHMJ.NPKPEKBGICJ.EndsWith(".gf") && OCHCFNECHMJ.PMONIKDOOBB)
			{
				Singleton<DownloadSys>.Instance.OKCOGKOFOGJ(ONGIMKJOKBL.get_Item(text).CIIINPEKOPE);
			}
		}
		else
		{
			NFJBPFNHMAP = DAOEPPJPCAD.eFailed;
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eFailed, "下载资源，错误");
		}
	}

	public void DownloadUpdatePostData(object data = null)
	{
		GameRoot.Instance.StartCoroutine(DAJKCJJGACE());
		GameRoot.Instance.StartCoroutine(BHIEONDDGAG());
		GameRoot.Instance.StartCoroutine(JLPKDFKLJJM());
	}

	[IteratorStateMachine(typeof(IFDGMGLBNCJ))]
	private IEnumerator BHIEONDDGAG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IFDGMGLBNCJ(0);
	}

	public void EPCKKJIFDGG(object AAIHONDHEGA)
	{
		GameRoot.Instance.StartCoroutineSys(BHPFLAAMCDF());
	}

	private string ONBGJKMJBCM(int JMEIJPMFFPG)
	{
		string text = FFHMEDHDOCG.FLHMOPDKOMF();
		return JMEIJPMFFPG switch
		{
			0 => EJOJFPJEDKD + FFHMEDHDOCG.MKPLGHLIBOA + text + "/Voice/CN", 
			1 => EJOJFPJEDKD + FFHMEDHDOCG.MKPLGHLIBOA + text + "/Voice/JP", 
			2 => EJOJFPJEDKD + FFHMEDHDOCG.MKPLGHLIBOA + text + "/Voice/EN", 
			_ => string.Empty, 
		};
	}

	private static void CIJIKBNANLK(object CDEPJCBIHMP)
	{
		Singleton<ResUpdateSys>.Instance.HCHPFOPEPFM();
	}

	[IteratorStateMachine(typeof(HLPBEGAPJNE))]
	private IEnumerator MNJOKEBBIOI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HLPBEGAPJNE(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(CHLLKGIOFJI))]
	private IEnumerator JLPKDFKLJJM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CHLLKGIOFJI(0);
	}

	public string CFOBDNNBOLE()
	{
		return DONKGDDELLN();
	}

	public bool IEIICBKDNND()
	{
		lock (EFOODDLPBJO)
		{
			return ALCGNIEFOID;
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void BPILAEMGCCE()
	{
		CLFBMCNPKPA();
	}

	[CompilerGenerated]
	[IteratorStateMachine(typeof(FMDNLEGMEFK))]
	private IEnumerator INOKNIIPCGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FMDNLEGMEFK(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void AOLIBMFIGEL()
	{
		IKDNOFOOPBA();
		BCMKDBGNHEA();
	}

	private void IKDNOFOOPBA()
	{
		Singleton<DownloadSys>.Instance.ELOHLHLJEOE();
	}

	private bool MILJIJHKOLK(string OICLNGFHCKK)
	{
		return OICLNGFHCKK.Contains(FFHMEDHDOCG.FLHMOPDKOMF().Replace("/", "-") + "-Voice-");
	}

	public void CLFBMCNPKPA()
	{
		if (ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eDownloading, "开始下载资源！");
		}
		else if (ResUpdateConfig.Instance.GCHENPEGCJB)
		{
			PMGEGBACKCE?.Invoke(DAOEPPJPCAD.eDownloading, "开始下载资源！");
			OAJGLAIMIFD();
		}
	}

	private bool GEFKLIDAGAF(int JMEIJPMFFPG, string OICLNGFHCKK)
	{
		if ((Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC & (1 << JMEIJPMFFPG)) > 0)
		{
			if (OICLNGFHCKK.Contains(string.Format("{0}-Voice-{1}", FFHMEDHDOCG.FLHMOPDKOMF().Replace("/", "-"), (DMKMMCGGAKC)JMEIJPMFFPG)))
			{
				if (!OICLNGFHCKK.Contains($"_{(DMKMMCGGAKC)JMEIJPMFFPG}_acb.gf"))
				{
					return OICLNGFHCKK.Contains($"_{(DMKMMCGGAKC)JMEIJPMFFPG}_awb.gf");
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public void GEMMPDFGANE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		lock (EFOODDLPBJO)
		{
			ALCGNIEFOID = true;
		}
	}
}
