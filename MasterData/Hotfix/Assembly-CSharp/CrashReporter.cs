using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Networking;

public class CrashReporter : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AHFIFBFAHMA : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CrashReporter _003C_003E4__this;

		private IList<string> _003CdumpFileList_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CrashReporter crashReporter = _003C_003E4__this;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				_003CdumpFileList_003E5__2 = crashReporter.FGMJBKCKCBJ();
				if (_003CdumpFileList_003E5__2 != null && _003CdumpFileList_003E5__2.Count != 0)
				{
					awaiter = crashReporter.KEOEILEBBKO(_003CdumpFileList_003E5__2.ToList()).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
				if (awaiter.GetResult())
				{
					crashReporter.HCJEJGPLLCO(_003CdumpFileList_003E5__2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class PLEFMFDJFDC
	{
		public IList<string> pathList;

		public string zipPath;

		internal void LICMLNPAHJL()
		{
			IPMDNNDABLG.BDBADONMDIL(pathList, zipPath, 0, string.Empty);
		}

		public PLEFMFDJFDC()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DAJIBOJHNPG : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IList<string> pathList;

		public CrashReporter _003C_003E4__this;

		private PLEFMFDJFDC _003C_003E8__1;

		private string _003Curl_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CrashReporter crashReporter = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00dd;
				}
				_003C_003E8__1 = new PLEFMFDJFDC();
				_003C_003E8__1.pathList = pathList;
				if (_003C_003E8__1.pathList != null && _003C_003E8__1.pathList.Count != 0)
				{
					PlatformSetting.ChannelType channelType = GameRoot.Instance.ChannelType;
					long num2 = DKPKAKAEJLO.IMEHFOJFKKB.PHEBKNPCJGH();
					string arg = GameSettingConfig.GetString("PrevLoginUid");
					_003C_003E8__1.zipPath = crashReporter.MFOHFJPGFFM + $"/Crash{num2}_PrevUid{arg}_{channelType}.zip";
					_003Curl_003E5__2 = crashReporter.INMMLDFOJPH;
					List<string> list = new List<string>();
					LoggerHelper.GetLogFiles(list, 10);
					_003C_003E8__1.pathList.AddRange(list);
					goto IL_00dd;
				}
				result = false;
				goto end_IL_000e;
				IL_00dd:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					TaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01d5;
						}
						awaiter2 = Task.Run(() =>
						{
							IPMDNNDABLG.BDBADONMDIL(_003C_003E8__1.pathList, _003C_003E8__1.zipPath, 0, string.Empty);
						}).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter2.GetResult();
					byte[] dMLAAAJAFLL = File.ReadAllBytes(_003C_003E8__1.zipPath);
					awaiter = crashReporter.CBHANJDDBNA(_003Curl_003E5__2, _003C_003E8__1.zipPath, dMLAAAJAFLL).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01d5;
					IL_01d5:
					awaiter.GetResult();
					result = true;
				}
				catch (Exception ex)
				{
					LoggerHelper.Error("[CrashReporter]\n" + ex);
					result = false;
				}
				finally
				{
					if (num < 0 && File.Exists(_003C_003E8__1.zipPath))
					{
						File.Delete(_003C_003E8__1.zipPath);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PBGICPAJPJA : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string url;

		public string zipFilePath;

		public CrashReporter _003C_003E4__this;

		public byte[] data;

		private UnityWebRequest _003CwebRequest_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CrashReporter crashReporter = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0121;
				}
				if (string.IsNullOrEmpty(url))
				{
					LoggerHelper.Error("[CrashReporter] Post url is empty!");
					result = false;
				}
				else
				{
					FileInfo fileInfo = new FileInfo(zipFilePath);
					if (fileInfo.Exists)
					{
						long nGNMDFDJHKI = (long)(fileInfo.CreationTime - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds;
						long fKEOENLCINC = DKPKAKAEJLO.IMEHFOJFKKB.PHEBKNPCJGH();
						string value = crashReporter.HCLLAEFALIE(fileInfo.Name, nGNMDFDJHKI, fKEOENLCINC);
						WWWForm wWWForm = new WWWForm();
						wWWForm.AddField("type", JMFKALNHAMM.GfCrashLog.ToString());
						wWWForm.AddField("file_time", nGNMDFDJHKI.ToString());
						wWWForm.AddField("t", fKEOENLCINC.ToString());
						wWWForm.AddField("sign", value);
						wWWForm.AddBinaryData("file", data, fileInfo.Name);
						_003CwebRequest_003E5__2 = UnityWebRequest.Post(url, wWWForm);
						goto IL_0121;
					}
					LoggerHelper.Error("[CrashReporter] FileInfo is null!");
					result = false;
				}
				goto end_IL_000e;
				IL_0121:
				try
				{
					UniTask<UnityWebRequest>.Awaiter awaiter;
					if (num != 0)
					{
						IProgress<float> progress = Progress.Create((float x) =>
						{
						});
						awaiter = _003CwebRequest_003E5__2.SendWebRequest().ToUniTask(progress).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					if (_003CwebRequest_003E5__2.isNetworkError || _003CwebRequest_003E5__2.isHttpError)
					{
						LoggerHelper.Error("[CrashReporter] 发送失败!");
						result = false;
					}
					else if (JsonMapper.ToObject(Encoding.UTF8.GetString(_003CwebRequest_003E5__2.downloadHandler.data)).get_Item("code").Int != 0)
					{
						LoggerHelper.Error("[CrashReporter] 发送失败! result code不为0！");
						result = false;
					}
					else
					{
						result = true;
					}
				}
				catch (TimeoutException arg)
				{
					LoggerHelper.Error($"[CrashReporter] 发送超时!  {arg}");
					result = false;
				}
				catch (UnityWebRequestException ex)
				{
					if (ex.Error == "Request timeout")
					{
						LoggerHelper.Error($"[CrashReporter] 发送超时!  {ex}");
						result = false;
					}
					else
					{
						LoggerHelper.Error($"[CrashReporter] 发送失败!  {ex}");
						result = false;
					}
				}
				catch (Exception arg2)
				{
					LoggerHelper.Error($"[CrashReporter] 发送失败!  {arg2}");
					result = false;
				}
				finally
				{
					if (num < 0 && _003CwebRequest_003E5__2 != null)
					{
						((IDisposable)_003CwebRequest_003E5__2).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int POIDHCHBOOP = 10000;

	private const int HIKKMIMGPDD = 10;

	private const string JJHIEGJDPCP = "gf2log";

	private int HOIBEKLOBFE => PGCDLFJOLEL.OOCOIBFDPPE("CrashReportModValue", 1000);

	private string MFOHFJPGFFM => Application.temporaryCachePath + "/Crashes";

	private string INMMLDFOJPH => Singlet<PlatformLoginManager>.Instance.AccountAgent.ReportUrl;

	private void JNPJBFBLNAF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OCCDCJBMPEF();
	}

	private IList<string> FGMJBKCKCBJ()
	{
		if (!Directory.Exists(MFOHFJPGFFM))
		{
			return null;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(MFOHFJPGFFM);
		if (!directoryInfo.Exists)
		{
			return null;
		}
		List<string> list = new List<string>();
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			string text = directoryInfo2.FullName + "/crash.dmp";
			if (PGCDLFJOLEL.OOCOIBFDPPE("CrashReported{0}", text.Replace(':', '_')) != 1 && !directoryInfo2.FullName.EndsWith(".zip"))
			{
				if (!NCNNLANEJBJ(directoryInfo2))
				{
					NICJEFGDBAP(text);
				}
				else
				{
					list.Add(text);
				}
			}
		}
		return list;
	}

	private bool NCNNLANEJBJ(DirectoryInfo NGNGDIDHIGN)
	{
		if (NGNGDIDHIGN == null)
		{
			return false;
		}
		if (Math.Abs(NGNGDIDHIGN.FullName.GetHashCode() % 10000) > HOIBEKLOBFE)
		{
			return false;
		}
		return true;
	}

	private string HCLLAEFALIE(string OICLNGFHCKK, long NGNMDFDJHKI, long FKEOENLCINC)
	{
		return CIFOAHCMNPI.KOEPKIANPDJ(string.Format("{0}_{1}_{2}_{3}_{4}", JMFKALNHAMM.GfCrashLog, OICLNGFHCKK, NGNMDFDJHKI, FKEOENLCINC, "gf2log"));
	}

	private void HCJEJGPLLCO(IList<string> EFENBOJFDOD)
	{
		if (EFENBOJFDOD == null || EFENBOJFDOD.Count == 0)
		{
			return;
		}
		foreach (string item in EFENBOJFDOD)
		{
			NICJEFGDBAP(item);
		}
	}

	private void NICJEFGDBAP(string LJOKKHADJFE)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("CrashReported{0}", 1, LJOKKHADJFE.Replace(':', '_'));
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(GDFCFIOPPGE.OnSetLogReportUrl, MDFNCJGCBND);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GDFCFIOPPGE.OnAgentInitialized, JNPJBFBLNAF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PlatformLoginManagerInitialized, FLPNBPGKGHK);
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(GDFCFIOPPGE.OnSetLogReportUrl, MDFNCJGCBND);
		Singleton<MessageSystemEx>.Instance.AddListener(GDFCFIOPPGE.OnAgentInitialized, JNPJBFBLNAF);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlatformLoginManagerInitialized, FLPNBPGKGHK);
	}

	[AsyncStateMachine(typeof(PBGICPAJPJA))]
	private UniTask<bool> CBHANJDDBNA(string FMBBPDFFBOA, string GPPIGHLELOA, byte[] DMLAAAJAFLL)
	{
		PBGICPAJPJA stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.url = FMBBPDFFBOA;
		stateMachine.zipFilePath = GPPIGHLELOA;
		stateMachine.data = DMLAAAJAFLL;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(DAJIBOJHNPG))]
	private UniTask<bool> KEOEILEBBKO(IList<string> EFENBOJFDOD)
	{
		DAJIBOJHNPG stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.pathList = EFENBOJFDOD;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void FLPNBPGKGHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	[AsyncStateMachine(typeof(AHFIFBFAHMA))]
	private UniTaskVoid OCCDCJBMPEF()
	{
		AHFIFBFAHMA stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void MDFNCJGCBND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LKPKEOCIFAI.NFHGNKKDPII != null)
		{
			int iMBDBDFDNLH = LKPKEOCIFAI.NFHGNKKDPII.OMOBIEDEDIN;
			PGCDLFJOLEL.JLMFMPLFJFL("CrashReportModValue", iMBDBDFDNLH);
		}
	}

	public CrashReporter()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
