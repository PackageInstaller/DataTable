using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;
using XLua;

namespace Azur.Gameplay.UI;

public static class UIPerformanceAutoCollect
{
	public sealed class UIPerfAutoSpecialItemContext
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenWithStandardUIManagerAsync_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public UIPerfAutoSpecialItemContext _003C_003E4__this;

			public UIOptions options;

			private UniTask<(bool timedOut, bool ok)>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				UIPerfAutoSpecialItemContext uIPerfAutoSpecialItemContext = _003C_003E4__this;
				bool result;
				try
				{
					UniTask<(bool, bool)>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = OpenWithStandardUIManagerCoreAsync(uIPerfAutoSpecialItemContext.PageName, options, uIPerfAutoSpecialItemContext.OpenTimeoutSec, uIPerfAutoSpecialItemContext.CancellationToken).GetAwaiter();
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
					var (flag, flag2) = awaiter.GetResult();
					if (flag)
					{
						TryClosePage(uIPerfAutoSpecialItemContext.PageName, uIPerfAutoSpecialItemContext.IgnoreCloseAnim);
						result = false;
					}
					else
					{
						result = flag2;
					}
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

		public JObject Item { get; set; }

		public string PageName { get; set; }

		public float OpenTimeoutSec { get; set; }

		public bool IgnoreCloseAnim { get; set; }

		public CancellationToken CancellationToken { get; set; }

		public string ClosePageName { get; set; }

		[AsyncStateMachine(typeof(_003COpenWithStandardUIManagerAsync_003Ed__24))]
		public UniTask<bool> OpenWithStandardUIManagerAsync(UIOptions options)
		{
			_003COpenWithStandardUIManagerAsync_003Ed__24 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.options = options;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAutomationConfigAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(string jsonText, string resumeConfigKey)> _003C_003Et__builder;

		public CancellationToken ct;

		private string _003Cwritable_003E5__2;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(string, string) result;
			try
			{
				UniTask<string>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026c;
				}
				string text = Path.Combine(Application.streamingAssetsPath, "UIPerformanceAutoCollectTemp.json");
				_003Cwritable_003E5__2 = WritableOverrideConfigPath;
				if (Application.isEditor)
				{
					if (!string.IsNullOrEmpty(ConfigPath))
					{
						try
						{
							if (!File.Exists(ConfigPath))
							{
								goto end_IL_0045;
							}
							string item = File.ReadAllText(ConfigPath);
							string fullPath = Path.GetFullPath(ConfigPath);
							result = (item, fullPath);
							goto end_IL_0007;
							end_IL_0045:;
						}
						catch (Exception)
						{
						}
					}
					if (!File.Exists(text))
					{
						goto IL_009a;
					}
					try
					{
						result = (File.ReadAllText(text), BundledResumeConfigKey);
					}
					catch (Exception)
					{
						goto IL_009a;
					}
				}
				else
				{
					try
					{
						if (!File.Exists(_003Cwritable_003E5__2))
						{
							goto end_IL_016c;
						}
						result = (File.ReadAllText(_003Cwritable_003E5__2), ConfigPath = Path.GetFullPath(_003Cwritable_003E5__2));
						goto end_IL_0007;
						end_IL_016c:;
					}
					catch (Exception)
					{
					}
					if (!string.IsNullOrEmpty(ConfigPath))
					{
						try
						{
							if (!File.Exists(ConfigPath))
							{
								goto end_IL_01b6;
							}
							string item2 = File.ReadAllText(ConfigPath);
							string fullPath2 = Path.GetFullPath(ConfigPath);
							result = (item2, fullPath2);
							goto end_IL_0007;
							end_IL_01b6:;
						}
						catch (Exception)
						{
						}
					}
					if (!File.Exists(text))
					{
						goto IL_020b;
					}
					try
					{
						result = (File.ReadAllText(text), BundledResumeConfigKey);
					}
					catch (Exception)
					{
						goto IL_020b;
					}
				}
				goto end_IL_0007;
				IL_00fb:
				string result2 = awaiter.GetResult();
				if (!string.IsNullOrEmpty(result2))
				{
					result = (result2, BundledResumeConfigKey);
				}
				else
				{
					try
					{
						if (!File.Exists(_003Cwritable_003E5__2))
						{
							goto end_IL_0120;
						}
						result = (File.ReadAllText(_003Cwritable_003E5__2), ConfigPath = Path.GetFullPath(_003Cwritable_003E5__2));
						goto end_IL_0007;
						end_IL_0120:;
					}
					catch (Exception)
					{
					}
					result = (null, null);
				}
				goto end_IL_0007;
				IL_020b:
				awaiter = LoadStreamingAssetsTextWithWebRequestAsync(text, ct).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_026c;
				IL_009a:
				awaiter = LoadStreamingAssetsTextWithWebRequestAsync(text, ct).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00fb;
				IL_026c:
				string result3 = awaiter.GetResult();
				result = (string.IsNullOrEmpty(result3) ? (null, null) : (result3, BundledResumeConfigKey));
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cwritable_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cwritable_003E5__2 = null;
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
	private struct _003CLoadStreamingAssetsTextWithWebRequestAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public string bundledPath;

		public CancellationToken ct;

		private UnityWebRequest _003Creq_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			string result;
			try
			{
				try
				{
					if (num != 0)
					{
						_003Creq_003E5__2 = UnityWebRequest.Get(bundledPath);
					}
					try
					{
						UniTask<UnityWebRequest>.Awaiter awaiter;
						if (num != 0)
						{
							_003Creq_003E5__2.downloadHandler = new DownloadHandlerBuffer();
							awaiter = _003Creq_003E5__2.SendWebRequest().WithCancellation(ct).GetAwaiter();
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
						if (_003Creq_003E5__2.result != UnityWebRequest.Result.Success)
						{
							MJLog.LogError("[UIPerfAuto] UnityWebRequest 读取失败: {0} — {1}", bundledPath, _003Creq_003E5__2.error, ELogModule.UIMgr);
							result = null;
						}
						else
						{
							result = _003Creq_003E5__2.downloadHandler.text;
						}
					}
					finally
					{
						if (num < 0 && _003Creq_003E5__2 != null)
						{
							((IDisposable)_003Creq_003E5__2).Dispose();
						}
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					MJLog.LogError("[UIPerfAuto] 异步读取 StreamingAssets 异常: {0}", ex2.Message, ELogModule.UIMgr);
					result = null;
				}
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
	private struct _003COpenWithStandardUIManagerCoreAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool timedOut, bool ok)> _003C_003Et__builder;

		public string pageName;

		public UIOptions uo;

		public float openTimeoutSec;

		public CancellationToken ct;

		private UniTask<(bool IsTimeout, bool Result)>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(bool, bool) result;
			try
			{
				UniTask<(bool, bool)>.Awaiter awaiter;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> utcs = new UniTaskCompletionSource<bool>();
					UIManager.Open(pageName, uo, (bool b) =>
					{
						utcs.TrySetResult(b);
					}, ignoreQueue: true);
					awaiter = utcs.Task.TimeoutWithoutException(TimeSpan.FromSeconds(openTimeoutSec)).AttachExternalCancellation(ct).GetAwaiter();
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
				result = awaiter.GetResult();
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

	public const string WindowsPerfDataDirectory = "D:\\UI性能数据";

	public const string ConfigFileName = "UIPerformanceAutoCollectTemp.json";

	private const bool DefaultIgnoreCloseTransition = false;

	private const bool DefaultOpenIgnoreQueue = true;

	private const bool DefaultAutoEnableCollectingOnStart = true;

	public const string ReferenceConfigFileName = "UIPerformanceAutoCollectReference.json";

	private static readonly Dictionary<string, Type> CSharpOptionsWhitelist = new Dictionary<string, Type>
	{
		["PageGachaInfoOptions"] = typeof(PageGachaInfoOptions),
		["PageHomeScienceMainOptions"] = typeof(PageHomeScienceMainOptions),
		["PageHomeScienceEnterOptions"] = typeof(PageHomeScienceEnterOptions),
		["PageGachaOptions"] = typeof(PageGachaOptions),
		["WorldMapLvUIOptions"] = typeof(WorldMapLvUIOptions),
		["PageAbbysRewardsTipOptions"] = typeof(PageAbbysRewardsTipOptions),
		["HomePetMgrOption"] = typeof(HomePetMgrOption),
		["pageAbbysBuffInfoOption"] = typeof(pageAbbysBuffInfoOption),
		["PageCommonTipParams"] = typeof(PageCommonTipParams)
	};

	public static readonly string[] CSharpOptionsWhitelistShortNames = new string[9] { "PageGachaInfoOptions", "PageHomeScienceMainOptions", "PageHomeScienceEnterOptions", "PageGachaOptions", "WorldMapLvUIOptions", "PageAbbysRewardsTipOptions", "HomePetMgrOption", "pageAbbysBuffInfoOption", "PageCommonTipParams" };

	public const string LuaOptionsManualConfirmMarker = "需人工确认";

	public const string ProgressFileName = "UIPerformanceAutoCollectProgress.json";

	private static string s_cachedPerfDataDirectory;

	public static string ConfigPath = GetDefaultConfigPath();

	private static string s_sessionId;

	private static string s_sessionCsvPath;

	public static string StatusLine = "";

	private static CancellationTokenSource s_cts;

	private static readonly Dictionary<string, Func<UIPerfAutoSpecialItemContext, UniTask<bool>>> s_specialHandlers = new Dictionary<string, Func<UIPerfAutoSpecialItemContext, UniTask<bool>>>(StringComparer.Ordinal);

	public static string PerfDataDirectory
	{
		get
		{
			if (s_cachedPerfDataDirectory != null)
			{
				return s_cachedPerfDataDirectory;
			}
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				s_cachedPerfDataDirectory = Application.persistentDataPath;
				return s_cachedPerfDataDirectory;
			}
			try
			{
				Directory.CreateDirectory("D:\\UI性能数据");
				s_cachedPerfDataDirectory = "D:\\UI性能数据";
			}
			catch (Exception)
			{
				s_cachedPerfDataDirectory = Path.Combine(Application.persistentDataPath, "UI性能数据");
			}
			return s_cachedPerfDataDirectory;
		}
	}

	public static string WritableOverrideConfigPath => Path.Combine(Application.persistentDataPath, "UIPerformanceAutoCollectTemp.json");

	public static string BundledResumeConfigKey => "streamingassets:UIPerformanceAutoCollectTemp.json";

	public static string CurrentSessionCsvPath => s_sessionCsvPath;

	public static bool IsRunning { get; private set; }

	private static string GetDefaultConfigPath()
	{
		return Path.Combine(Application.streamingAssetsPath, "UIPerformanceAutoCollectTemp.json");
	}

	public static string ResolveConfigFilePath(out string errorMessage)
	{
		errorMessage = null;
		string text = Path.Combine(Application.streamingAssetsPath, "UIPerformanceAutoCollectTemp.json");
		string writableOverrideConfigPath = WritableOverrideConfigPath;
		if (Application.isEditor)
		{
			if (!string.IsNullOrEmpty(ConfigPath) && File.Exists(ConfigPath))
			{
				return ConfigPath;
			}
			if (File.Exists(text))
			{
				ConfigPath = text;
				return text;
			}
			if (File.Exists(writableOverrideConfigPath))
			{
				ConfigPath = Path.GetFullPath(writableOverrideConfigPath);
				return ConfigPath;
			}
		}
		else
		{
			if (File.Exists(writableOverrideConfigPath))
			{
				ConfigPath = Path.GetFullPath(writableOverrideConfigPath);
				return ConfigPath;
			}
			if (!string.IsNullOrEmpty(ConfigPath) && File.Exists(ConfigPath))
			{
				return ConfigPath;
			}
			if (File.Exists(text))
			{
				ConfigPath = text;
				return text;
			}
		}
		errorMessage = "未找到配置文件 UIPerformanceAutoCollectTemp.json。可将模板推到可写路径：\n" + writableOverrideConfigPath + "\n或放在工程 Assets/StreamingAssets/ 并打进包体：\n" + text;
		return null;
	}

	private static string StripUtf8Bom(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (text.get_Chars(0) != '\ufeff')
		{
			return text;
		}
		return text.Substring(1);
	}

	[AsyncStateMachine(typeof(_003CLoadAutomationConfigAsync_003Ed__21))]
	private static UniTask<(string jsonText, string resumeConfigKey)> LoadAutomationConfigAsync(CancellationToken ct)
	{
		_003CLoadAutomationConfigAsync_003Ed__21 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<(string, string)>.Create();
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadStreamingAssetsTextWithWebRequestAsync_003Ed__22))]
	private static UniTask<string> LoadStreamingAssetsTextWithWebRequestAsync(string bundledPath, CancellationToken ct)
	{
		_003CLoadStreamingAssetsTextWithWebRequestAsync_003Ed__22 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		stateMachine.bundledPath = bundledPath;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void TrySeedWritableTemplateIfMissing(string jsonTextUtf8NoBom)
	{
		if (string.IsNullOrEmpty(jsonTextUtf8NoBom))
		{
			return;
		}
		try
		{
			string writableOverrideConfigPath = WritableOverrideConfigPath;
			if (!File.Exists(writableOverrideConfigPath))
			{
				string directoryName = Path.GetDirectoryName(writableOverrideConfigPath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(writableOverrideConfigPath, jsonTextUtf8NoBom, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool ResumeConfigPathsMatch(string saved, string current)
	{
		if (string.IsNullOrEmpty(saved) || string.IsNullOrEmpty(current))
		{
			return false;
		}
		if (string.Equals(saved, current, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		try
		{
			string fullPath = Path.GetFullPath(WritableOverrideConfigPath);
			if (string.Equals(saved, BundledResumeConfigKey, StringComparison.OrdinalIgnoreCase) && string.Equals(current, fullPath, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (string.Equals(current, BundledResumeConfigKey, StringComparison.OrdinalIgnoreCase) && string.Equals(saved, fullPath, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			string fullPath2 = Path.GetFullPath(Path.Combine(Application.streamingAssetsPath, "UIPerformanceAutoCollectTemp.json"));
			if (string.Equals(saved, BundledResumeConfigKey, StringComparison.OrdinalIgnoreCase) && string.Equals(current, fullPath2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (string.Equals(current, BundledResumeConfigKey, StringComparison.OrdinalIgnoreCase) && string.Equals(saved, fullPath2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		catch
		{
		}
		if (string.Equals(current, BundledResumeConfigKey, StringComparison.OrdinalIgnoreCase) && saved.EndsWith("UIPerformanceAutoCollectTemp.json", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static void EnsureUIPerformanceInfrastructureReady()
	{
		_ = UIPerformanceMgr.Instance;
		_ = UIPerformanceCollecter.Instance;
		RegisterPageForPerfAuto();
	}

	private static float ResolveSettleIdleSeconds(JObject root)
	{
		JToken? jToken = root.get_Item("settleIdleSeconds");
		if (jToken == null)
		{
			return 10f;
		}
		return jToken.Value<float>();
	}

	private static string GetProgressFilePath()
	{
		return Path.Combine(Application.persistentDataPath, "UIPerformanceAutoCollectProgress.json");
	}

	private static string ComputeItemsSignature(JArray items)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(items.ToString(Formatting.None));
		return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", "");
	}

	public static void ClearResumeProgress()
	{
		try
		{
			string progressFilePath = GetProgressFilePath();
			if (File.Exists(progressFilePath))
			{
				File.Delete(progressFilePath);
			}
		}
		catch (Exception)
		{
		}
	}

	private static JObject LoadResumeProgressOrNull()
	{
		string progressFilePath = GetProgressFilePath();
		if (!File.Exists(progressFilePath))
		{
			return null;
		}
		try
		{
			return JObject.Parse(StripUtf8Bom(File.ReadAllText(progressFilePath)));
		}
		catch
		{
			return null;
		}
	}

	private static int TryGetResumeStartIndex(JObject resumeProgress, string resumeConfigKey, JArray items, bool resumeEnabled)
	{
		if (!resumeEnabled || items == null || items.Count == 0 || resumeProgress == null)
		{
			return 0;
		}
		try
		{
			JToken? jToken = resumeProgress.get_Item("configPath");
			if (!ResumeConfigPathsMatch((jToken != null) ? jToken.Value<string>() : null, resumeConfigKey))
			{
				return 0;
			}
			string b = ComputeItemsSignature(items);
			JToken? jToken2 = resumeProgress.get_Item("itemsSignature");
			if (!string.Equals((jToken2 != null) ? jToken2.Value<string>() : null, b, StringComparison.Ordinal))
			{
				return 0;
			}
			JToken? jToken3 = resumeProgress.get_Item("nextItemIndex");
			int num = ((jToken3 != null) ? jToken3.Value<int>() : 0);
			if (num < 0)
			{
				num = 0;
			}
			if (num >= items.Count)
			{
				ClearResumeProgress();
				return 0;
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	private static void SaveResumeProgress(string resumeConfigKey, JArray items, int nextItemIndex, bool resumeEnabled)
	{
		if (!resumeEnabled || items == null)
		{
			return;
		}
		try
		{
			JObject jObject = new JObject
			{
				["configPath"] = resumeConfigKey,
				["itemsSignature"] = ComputeItemsSignature(items),
				["nextItemIndex"] = nextItemIndex,
				["savedAtUtc"] = DateTime.UtcNow.ToString("o")
			};
			if (!string.IsNullOrEmpty(s_sessionId))
			{
				jObject.set_Item("sessionId", (JToken)s_sessionId);
				jObject.set_Item("sessionCsvPath", (JToken)s_sessionCsvPath);
			}
			File.WriteAllText(GetProgressFilePath(), jObject.ToString(Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		}
		catch (Exception)
		{
		}
	}

	private static void WriteSessionCsvHeader(string path)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(path, "UIName,UID,最低fps,平均fps,统计总时间,实例化耗时,preOpen逻辑耗时,点击到显示总时间" + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	private static void InitSessionAutoCsv(JObject resumeProgress, string resumeConfigKey, JArray items, bool resumeEnabled, bool autoCollect, bool autoExportSessionCsv)
	{
		s_sessionId = null;
		s_sessionCsvPath = null;
		if (!autoExportSessionCsv || !autoCollect)
		{
			return;
		}
		try
		{
			if (!resumeEnabled)
			{
				s_sessionId = Guid.NewGuid().ToString("N");
				s_sessionCsvPath = Path.Combine(PerfDataDirectory, "UIPerfAuto_" + s_sessionId + ".csv");
				WriteSessionCsvHeader(s_sessionCsvPath);
				return;
			}
			string b = ComputeItemsSignature(items);
			if (resumeProgress != null)
			{
				JToken? jToken = resumeProgress.get_Item("configPath");
				if (ResumeConfigPathsMatch((jToken != null) ? jToken.Value<string>() : null, resumeConfigKey))
				{
					JToken? jToken2 = resumeProgress.get_Item("itemsSignature");
					if (string.Equals((jToken2 != null) ? jToken2.Value<string>() : null, b, StringComparison.Ordinal) && resumeProgress.get_Item("sessionId") != null)
					{
						JToken? jToken3 = resumeProgress.get_Item("sessionCsvPath");
						if (!string.IsNullOrEmpty((jToken3 != null) ? jToken3.Value<string>() : null))
						{
							s_sessionId = resumeProgress.get_Item("sessionId").Value<string>();
							s_sessionCsvPath = resumeProgress.get_Item("sessionCsvPath").Value<string>();
							if (!File.Exists(s_sessionCsvPath))
							{
								WriteSessionCsvHeader(s_sessionCsvPath);
							}
							return;
						}
					}
				}
			}
			s_sessionId = Guid.NewGuid().ToString("N");
			s_sessionCsvPath = Path.Combine(PerfDataDirectory, "UIPerfAuto_" + s_sessionId + ".csv");
			WriteSessionCsvHeader(s_sessionCsvPath);
		}
		catch (Exception)
		{
		}
	}

	public static void Start()
	{
		if (!IsRunning)
		{
			RunAsync(s_cts = new CancellationTokenSource()).Forget();
		}
	}

	public static void Stop()
	{
		s_cts?.Cancel();
	}

	private static void TryClosePage(string pageName, bool ignoreCloseAnim)
	{
		try
		{
			if (!string.IsNullOrEmpty(pageName))
			{
				UIManager.Close(pageName, null, null, ignoreCloseAnim);
			}
		}
		catch (Exception)
		{
		}
	}

	[AsyncStateMachine(typeof(_003COpenWithStandardUIManagerCoreAsync_003Ed__48))]
	private static UniTask<(bool timedOut, bool ok)> OpenWithStandardUIManagerCoreAsync(string pageName, UIOptions uo, float openTimeoutSec, CancellationToken ct)
	{
		_003COpenWithStandardUIManagerCoreAsync_003Ed__48 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, bool)>.Create();
		stateMachine.pageName = pageName;
		stateMachine.uo = uo;
		stateMachine.openTimeoutSec = openTimeoutSec;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool IsRunBudgetExhausted(float maxTotalRunSec, float runStartTime)
	{
		if (maxTotalRunSec <= 0f)
		{
			return false;
		}
		return Time.realtimeSinceStartup - runStartTime >= maxTotalRunSec;
	}

	private static async UniTask DelayWithinRunBudget(float seconds, float maxTotalRunSec, float runStartTime, CancellationToken ct)
	{
		if (seconds <= 0f)
		{
			return;
		}
		if (maxTotalRunSec <= 0f)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(seconds), ignoreTimeScale: false, PlayerLoopTiming.Update, ct);
			return;
		}
		float num = Time.realtimeSinceStartup - runStartTime;
		float num2 = maxTotalRunSec - num;
		if (!(num2 <= 0f))
		{
			float num3 = Mathf.Min(seconds, num2);
			if (num3 > 0f)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(num3), ignoreTimeScale: false, PlayerLoopTiming.Update, ct);
			}
		}
	}

	private static string FormatMaxRunHint(float maxTotalRunSec)
	{
		if (maxTotalRunSec <= 0f)
		{
			return "";
		}
		return $"{maxTotalRunSec:F0}s（约 {maxTotalRunSec / 60f:F1} 分钟）";
	}

	private static async UniTask WaitForPerfCacheIncrementAsync(int countBefore, CancellationToken ct, float timeoutSeconds = 3f)
	{
		float start = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - start < timeoutSeconds)
		{
			ct.ThrowIfCancellationRequested();
			if (UIPerformanceMgr.Instance.CacheDataCount > countBefore)
			{
				break;
			}
			await UniTask.Yield(PlayerLoopTiming.Update, ct);
		}
	}

	private static async UniTaskVoid RunAsync(CancellationTokenSource cancellationTokenSource)
	{
		CancellationToken ct = cancellationTokenSource.Token;
		IsRunning = true;
		StatusLine = "加载配置...";
		string resumeConfigKey = null;
		JArray items = null;
		bool resumeEnabled = true;
		int interruptItemIndex = 0;
		try
		{
			string text2;
			string text;
			(text, text2) = await LoadAutomationConfigAsync(ct);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				string text3 = Path.Combine(Application.streamingAssetsPath, "UIPerformanceAutoCollectTemp.json");
				StatusLine = "未找到或无法读取配置文件 UIPerformanceAutoCollectTemp.json。可写入（真机优先）：\n" + WritableOverrideConfigPath + "\n或包内：\n" + text3;
				MJLog.LogError("[UIPerfAuto] {0}", StatusLine, ELogModule.UIMgr);
				return;
			}
			resumeConfigKey = text2;
			text = StripUtf8Bom(text);
			if (string.IsNullOrWhiteSpace(text))
			{
				StatusLine = "配置文件无有效内容（空文件或仅 BOM）。请检查可写路径或包内模板：\n" + WritableOverrideConfigPath;
				MJLog.LogError("[UIPerfAuto] {0}", StatusLine, ELogModule.UIMgr);
				return;
			}
			JObject jObject;
			try
			{
				jObject = JObject.Parse(text);
			}
			catch (Exception ex)
			{
				StatusLine = "配置文件 JSON 解析失败: " + ex.Message;
				MJLog.LogError("[UIPerfAuto] {0}\n可写路径：{1}", StatusLine, WritableOverrideConfigPath, ELogModule.UIMgr);
				return;
			}
			TrySeedWritableTemplateIfMissing(text);
			float settleIdle = ResolveSettleIdleSeconds(jObject);
			JToken? jToken = jObject.get_Item("waitAfterOpenBeforeCloseSeconds");
			float waitAfterOpen = ((jToken != null) ? jToken.Value<float>() : 10.5f);
			JToken? jToken2 = jObject.get_Item("openTimeoutSeconds");
			float openTimeoutSec = ((jToken2 != null) ? jToken2.Value<float>() : 120f);
			JToken? jToken3 = jObject.get_Item("maxTotalRunSeconds");
			float maxTotalRunSec = ((jToken3 != null) ? jToken3.Value<float>() : 0f);
			bool ignoreCloseAnim = false;
			bool autoCollect = true;
			JToken? jToken4 = jObject.get_Item("resumeProgressEnabled");
			resumeEnabled = jToken4 == null || jToken4.Value<bool>();
			if (!resumeEnabled)
			{
				ClearResumeProgress();
			}
			items = jObject.get_Item("items") as JArray;
			if (items == null || items.Count == 0)
			{
				StatusLine = "配置中 items 为空";
				ClearResumeProgress();
				return;
			}
			JObject resumeProgress = LoadResumeProgressOrNull();
			int num = TryGetResumeStartIndex(resumeProgress, resumeConfigKey, items, resumeEnabled);
			interruptItemIndex = num;
			if (num > 0)
			{
				StatusLine = $"断点续跑：从第 {num + 1}/{items.Count} 项开始";
			}
			JToken? jToken5 = jObject.get_Item("autoExportSessionCsv");
			bool autoExportSessionCsv = jToken5 == null || jToken5.Value<bool>();
			InitSessionAutoCsv(resumeProgress, resumeConfigKey, items, resumeEnabled, autoCollect, autoExportSessionCsv);
			if (!string.IsNullOrEmpty(s_sessionCsvPath))
			{
				string text4 = "会话 CSV：" + s_sessionCsvPath;
				StatusLine = ((num > 0) ? $"断点续跑：从第 {num + 1}/{items.Count} 项开始\n{text4}" : text4);
			}
			EnsureUIPerformanceInfrastructureReady();
			if (autoCollect)
			{
				UIPerformanceMgr.Instance.IsCollecting = true;
			}
			float runStart = Time.realtimeSinceStartup;
			bool stoppedByRunBudget = false;
			bool skipPreOpenIdle = false;
			for (int i = num; i < items.Count; i++)
			{
				interruptItemIndex = i;
				ct.ThrowIfCancellationRequested();
				if (IsRunBudgetExhausted(maxTotalRunSec, runStart))
				{
					SaveResumeProgress(resumeConfigKey, items, i, resumeEnabled);
					StatusLine = $"已达总时长上限 {FormatMaxRunHint(maxTotalRunSec)}，已停止（下次从第 {i + 1} 项继续，共 {items.Count} 项）";
					stoppedByRunBudget = true;
					break;
				}
				SaveResumeProgress(resumeConfigKey, items, i, resumeEnabled);
				if (!(items.get_Item(i) is JObject item))
				{
					SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
					continue;
				}
				JToken? jToken6 = item.get_Item("pageName");
				string pageName = ((jToken6 != null) ? jToken6.Value<string>() : null);
				if (string.IsNullOrEmpty(pageName))
				{
					StatusLine = $"第{i}项缺少 pageName";
					SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
					continue;
				}
				bool useSpecial = TryGetSpecialHandler(pageName, out var specialHandler);
				UIOptions uo = null;
				if (!useSpecial)
				{
					uo = BuildUIOptions(item);
				}
				if (!UIManager.GetPageConfig(pageName, useSpecial ? null : uo).isValid)
				{
					StatusLine = "无效 pageName: " + pageName;
					await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
					skipPreOpenIdle = true;
					SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
					continue;
				}
				if (!skipPreOpenIdle)
				{
					StatusLine = $"静置 {settleIdle:F1}s → ({i + 1}/{items.Count}) {pageName}";
					await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
					if (IsRunBudgetExhausted(maxTotalRunSec, runStart))
					{
						SaveResumeProgress(resumeConfigKey, items, i, resumeEnabled);
						StatusLine = "已达总时长上限 " + FormatMaxRunHint(maxTotalRunSec) + "，未打开 " + pageName + "（下次从该项继续）";
						stoppedByRunBudget = true;
						break;
					}
				}
				int perfCountBeforeItem = UIPerformanceMgr.Instance.CacheDataCount;
				string closeName;
				if (useSpecial)
				{
					StatusLine = "打开(专用) " + pageName;
					UIPerfAutoSpecialItemContext ctx = new UIPerfAutoSpecialItemContext
					{
						Item = item,
						PageName = pageName,
						OpenTimeoutSec = openTimeoutSec,
						IgnoreCloseAnim = ignoreCloseAnim,
						CancellationToken = ct
					};
					bool flag;
					try
					{
						flag = await specialHandler(ctx);
					}
					catch (Exception)
					{
						flag = false;
					}
					if (!flag)
					{
						StatusLine = "专用逻辑失败: " + pageName;
						await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
						skipPreOpenIdle = true;
						SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
						continue;
					}
					closeName = (string.IsNullOrEmpty(ctx.ClosePageName) ? pageName : ctx.ClosePageName);
				}
				else
				{
					StatusLine = "打开 " + pageName;
					var (flag2, flag3) = await OpenWithStandardUIManagerCoreAsync(pageName, uo, openTimeoutSec, ct);
					if (flag2)
					{
						StatusLine = "打开超时，跳过: " + pageName;
						TryClosePage(pageName, ignoreCloseAnim);
						await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
						skipPreOpenIdle = true;
						SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
						continue;
					}
					if (!flag3)
					{
						StatusLine = $"打开失败，静置 {settleIdle:F1}s";
						await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
						skipPreOpenIdle = true;
						SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
						continue;
					}
					closeName = pageName;
				}
				StatusLine = $"等待 {waitAfterOpen:F1}s（与 FPS 统计时长对齐）→ 关闭 {closeName}";
				await DelayWithinRunBudget(waitAfterOpen, maxTotalRunSec, runStart, ct);
				StatusLine = "关闭 " + closeName;
				TryClosePage(closeName, ignoreCloseAnim);
				StatusLine = $"静置 {settleIdle:F1}s（已完成 {i + 1}/{items.Count}）";
				await DelayWithinRunBudget(settleIdle, maxTotalRunSec, runStart, ct);
				skipPreOpenIdle = true;
				if (autoCollect)
				{
					await WaitForPerfCacheIncrementAsync(perfCountBeforeItem, ct);
				}
				if ((autoCollect & autoExportSessionCsv) && !string.IsNullOrEmpty(s_sessionCsvPath))
				{
					UIPerformanceMgr instance = UIPerformanceMgr.Instance;
					if (instance.CacheDataCount > perfCountBeforeItem)
					{
						instance.AppendCsvRowsSince(perfCountBeforeItem, s_sessionCsvPath);
					}
				}
				SaveResumeProgress(resumeConfigKey, items, i + 1, resumeEnabled);
				specialHandler = null;
			}
			if (!stoppedByRunBudget)
			{
				ClearResumeProgress();
				StatusLine = "自动化已全部跑完";
			}
		}
		catch (OperationCanceledException)
		{
			if (resumeEnabled && items != null && !string.IsNullOrEmpty(resumeConfigKey))
			{
				SaveResumeProgress(resumeConfigKey, items, interruptItemIndex, resumeEnabled);
				StatusLine = $"已手动停止（续跑已保存，下次从第 {interruptItemIndex + 1} 项继续）";
			}
			else
			{
				StatusLine = "已手动停止";
			}
		}
		catch (Exception ex4)
		{
			StatusLine = "异常: " + ex4.Message;
			MJLog.LogException(ex4, ELogModule.UIMgr);
		}
		finally
		{
			IsRunning = false;
			cancellationTokenSource.Dispose();
			if (s_cts == cancellationTokenSource)
			{
				s_cts = null;
			}
			s_sessionId = null;
			s_sessionCsvPath = null;
		}
	}

	private static void CancelCurrentRun()
	{
		CancellationTokenSource cancellationTokenSource = s_cts;
		s_cts = null;
		cancellationTokenSource?.Cancel();
		IsRunning = false;
	}

	private static UIOptions BuildUIOptions(JObject item)
	{
		JToken jToken = item.get_Item("csharpOptions");
		if (jToken != null && jToken.Type != JTokenType.Null && TryDeserializeCSharpOptions(jToken, out var options) && options != null)
		{
			return options;
		}
		return BuildLuaOptions(item.get_Item("options"));
	}

	public static bool TryDeserializeWhitelistCSharpOptions(JToken token, out UIOptions options)
	{
		return TryDeserializeCSharpOptions(token, out options);
	}

	private static bool TryDeserializeCSharpOptions(JToken token, out UIOptions options)
	{
		options = null;
		if (!(token is JObject jObject))
		{
			return false;
		}
		JToken? jToken = jObject.get_Item("type");
		string text = ((jToken != null) ? jToken.Value<string>() : null);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!CSharpOptionsWhitelist.TryGetValue(text, out var value))
		{
			return false;
		}
		JObject jObject2 = new JObject();
		foreach (JProperty item in jObject.Properties())
		{
			if (!(item.Name == "type"))
			{
				jObject2.set_Item(item.Name, item.Value);
			}
		}
		try
		{
			options = (UIOptions)JsonConvert.DeserializeObject(jObject2.ToString(), value);
			return options != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static UIOptions BuildLuaOptions(JToken optToken)
	{
		if (optToken == null || optToken.Type == JTokenType.Null)
		{
			return null;
		}
		if (optToken.Type == JTokenType.String && string.Equals(optToken.Value<string>(), "需人工确认", StringComparison.Ordinal))
		{
			return null;
		}
		if (optToken is JObject { HasValues: false })
		{
			return null;
		}
		try
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			if (optToken is JObject jo)
			{
				ApplyJObjectToLuaTable(luaOptions.table, jo);
			}
			return luaOptions;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void ApplyJObjectToLuaTable(LuaTable t, JObject jo)
	{
		foreach (JProperty item in jo.Properties())
		{
			SetLuaValue(t, item.Name, item.Value);
		}
	}

	private static void SetLuaValue(LuaTable t, string key, JToken token)
	{
		switch (token.Type)
		{
		case JTokenType.Object:
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			ApplyJObjectToLuaTable(luaTable, (JObject)token);
			t.Set(key, luaTable);
			break;
		}
		case JTokenType.Array:
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			JArray jArray = (JArray)token;
			for (int i = 0; i < jArray.Count; i++)
			{
				SetLuaValueAtIndex(luaTable2, i + 1, jArray.get_Item(i));
			}
			t.Set(key, luaTable2);
			break;
		}
		case JTokenType.Integer:
			t.Set(key, token.Value<long>());
			break;
		case JTokenType.Float:
			t.Set(key, token.Value<double>());
			break;
		case JTokenType.Boolean:
			t.Set(key, token.Value<bool>());
			break;
		case JTokenType.String:
		{
			string text = token.Value<string>();
			if (!string.Equals(text, "需人工确认", StringComparison.Ordinal))
			{
				t.Set(key, text);
			}
			break;
		}
		default:
			t.Set(key, token.ToString());
			break;
		case JTokenType.Null:
			break;
		}
	}

	private static void SetLuaValueAtIndex(LuaTable t, int index, JToken token)
	{
		switch (token.Type)
		{
		case JTokenType.Object:
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			ApplyJObjectToLuaTable(luaTable, (JObject)token);
			t.Set(index, luaTable);
			break;
		}
		case JTokenType.Array:
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			JArray jArray = (JArray)token;
			for (int i = 0; i < jArray.Count; i++)
			{
				SetLuaValueAtIndex(luaTable2, i + 1, jArray.get_Item(i));
			}
			t.Set(index, luaTable2);
			break;
		}
		case JTokenType.Integer:
			t.Set(index, token.Value<long>());
			break;
		case JTokenType.Float:
			t.Set(index, token.Value<double>());
			break;
		case JTokenType.Boolean:
			t.Set(index, token.Value<bool>());
			break;
		case JTokenType.String:
		{
			string text = token.Value<string>();
			if (!string.Equals(text, "需人工确认", StringComparison.Ordinal))
			{
				t.Set(index, text);
			}
			break;
		}
		default:
			t.Set(index, token.ToString());
			break;
		case JTokenType.Null:
			break;
		}
	}

	public static void RegisterSpecialHandler(string pageName, Func<UIPerfAutoSpecialItemContext, UniTask<bool>> handler)
	{
		if (!string.IsNullOrEmpty(pageName) && handler != null)
		{
			s_specialHandlers.set_Item(pageName, handler);
		}
	}

	public static void UnregisterSpecialHandler(string pageName)
	{
		if (!string.IsNullOrEmpty(pageName))
		{
			s_specialHandlers.Remove(pageName);
		}
	}

	public static void RegisterPageForPerfAuto()
	{
		RegisterSpecialHandler("pageCommonCutIn", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CRegisterPageForPerfAuto_003Eb__65_0_003Ed))] (UIPerfAutoSpecialItemContext ctx) =>
		{
			_003C_003Ec._003C_003CRegisterPageForPerfAuto_003Eb__65_0_003Ed stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine.ctx = ctx;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		});
		RegisterSpecialHandler("pagePlayerDetailInfo", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CRegisterPageForPerfAuto_003Eb__65_1_003Ed))] (UIPerfAutoSpecialItemContext ctx) =>
		{
			_003C_003Ec._003C_003CRegisterPageForPerfAuto_003Eb__65_1_003Ed stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine.ctx = ctx;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		});
	}

	private static bool TryGetSpecialHandler(string pageName, out Func<UIPerfAutoSpecialItemContext, UniTask<bool>> handler)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			handler = null;
			return false;
		}
		return s_specialHandlers.TryGetValue(pageName, out handler);
	}
}
