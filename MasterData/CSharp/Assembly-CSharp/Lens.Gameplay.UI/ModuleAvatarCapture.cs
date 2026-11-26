using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Avatar;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Profiling;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

public class ModuleAvatarCapture : UIModule
{
	private struct PendingCapture
	{
		public string name;

		public byte[] pngData;

		public string uploadKey;

		public bool isPreset;
	}

	private struct CaptureUploadResult
	{
		public string name;

		public string key;

		public bool isPreset;

		public bool success;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass78_0
	{
		public UniTaskCompletionSource<(bool, string)> tcs;

		public string uploadKey;

		internal void _003CuploadOneToCDNAsync_003Eb__0(string key)
		{
			tcs.TrySetResult((true, key));
		}

		internal void _003CuploadOneToCDNAsync_003Eb__1(string msg)
		{
			MJLog.LogError("ModuleAvatarCapture CDN failed, key={0}, error={1}", uploadKey, msg);
			tcs.TrySetResult((false, msg));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CflushPendingUploads_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<PendingCapture> pendingUploads;

		public ModuleAvatarCapture _003C_003E4__this;

		public int generation;

		public List<UniTask<(bool success, string key)>> pendingUploadTasks;

		public bool uploadCDN;

		public int uploadBatchIndex;

		public int memoryDiagnosticRound;

		public List<CaptureUploadResult> uploadResults;

		private (bool success, string key)[] _003CbatchResults_003E5__2;

		private UniTask<(bool success, string key)[]>.Awaiter _003C_003Eu__1;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ModuleAvatarCapture moduleAvatarCapture = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<(bool, string)[]>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				}
				SwitchToMainThreadAwaitable.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e6;
				}
				if (pendingUploads.Count != 0)
				{
					for (int i = 0; i < pendingUploads.Count; i++)
					{
						PendingCapture pendingCapture = pendingUploads.get_Item(i);
						pendingUploadTasks.Add(uploadCDN ? moduleAvatarCapture.uploadOneToCDNAsync(pendingCapture.pngData, pendingCapture.uploadKey) : UniTask.FromResult((true, pendingCapture.uploadKey)));
					}
					long num2 = 0L;
					for (int j = 0; j < pendingUploads.Count; j++)
					{
						num2 += pendingUploads.get_Item(j).pngData?.LongLength ?? 0;
					}
					LogMemoryCheckpoint("PIPELINE_BATCH_" + uploadBatchIndex, memoryDiagnosticRound, generation, pendingUploads.Count, num2);
					awaiter = UniTask.WhenAll(pendingUploadTasks.ToArray()).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0171;
				}
				result = moduleAvatarCapture.IsCaptureActive(generation);
				goto end_IL_000e;
				IL_0171:
				(bool, string)[] result2 = awaiter.GetResult();
				_003CbatchResults_003E5__2 = result2;
				awaiter2 = UniTask.SwitchToMainThread().GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				goto IL_01e6;
				IL_01e6:
				awaiter2.GetResult();
				bool flag = moduleAvatarCapture.IsCaptureActive(generation);
				for (int k = 0; k < pendingUploads.Count; k++)
				{
					PendingCapture value = pendingUploads.get_Item(k);
					(bool, string) tuple = _003CbatchResults_003E5__2[k];
					if (tuple.Item1 & flag)
					{
						moduleAvatarCapture.LocalSavePhoto(tuple.Item2, value.pngData);
					}
					List<CaptureUploadResult> list = uploadResults;
					CaptureUploadResult item = new CaptureUploadResult
					{
						name = value.name,
						key = tuple.Item2,
						isPreset = value.isPreset
					};
					(item.success, _) = tuple;
					list.Add(item);
					value.pngData = null;
					pendingUploads.set_Item(k, value);
				}
				pendingUploads.Clear();
				pendingUploadTasks.Clear();
				result = flag;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbatchResults_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbatchResults_003E5__2 = null;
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
	private struct _003CuploadOneToCDNAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool success, string key)> _003C_003Et__builder;

		public string uploadKey;

		public byte[] pngData;

		private _003C_003Ec__DisplayClass78_0 _003C_003E8__1;

		private CancellationTokenSource _003CuploadCancel_003E5__2;

		private (bool, string) _003CuploadResult_003E5__3;

		private UniTask<(bool, string)>.Awaiter _003C_003Eu__1;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(bool, string) result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0065;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass78_0();
				_003C_003E8__1.uploadKey = uploadKey;
				if (pngData != null && pngData.Length != 0)
				{
					_003C_003E8__1.tcs = new UniTaskCompletionSource<(bool, string)>();
					_003CuploadCancel_003E5__2 = new CancellationTokenSource();
					goto IL_0065;
				}
				result = (false, "empty png data");
				goto end_IL_0007;
				IL_0065:
				try
				{
					if ((uint)num > 1u)
					{
						CDNManager.TransferUploadBytesWithCancellation(pngData, _003C_003E8__1.uploadKey, _003CuploadCancel_003E5__2.Token, (string key) =>
						{
							_003C_003E8__1.tcs.TrySetResult((true, key));
						}, (string msg) =>
						{
							MJLog.LogError("ModuleAvatarCapture CDN failed, key={0}, error={1}", _003C_003E8__1.uploadKey, msg);
							_003C_003E8__1.tcs.TrySetResult((false, msg));
						});
					}
					try
					{
						SwitchToMainThreadAwaitable.Awaiter awaiter;
						UniTask<(bool, string)>.Awaiter awaiter2;
						if (num != 0)
						{
							if (num == 1)
							{
								awaiter = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
								goto IL_01ac;
							}
							awaiter2 = _003C_003E8__1.tcs.Task.Timeout(TimeSpan.FromSeconds(12.0), DelayType.Realtime).GetAwaiter();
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
						(bool, string) result2 = awaiter2.GetResult();
						_003CuploadResult_003E5__3 = result2;
						AssertMainThread("uploadOneToCDNAsync.resume");
						awaiter = UniTask.SwitchToMainThread().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01ac;
						IL_01ac:
						awaiter.GetResult();
						result = _003CuploadResult_003E5__3;
					}
					catch (TimeoutException)
					{
						_003CuploadCancel_003E5__2.Cancel();
						MJLog.LogError("ModuleAvatarCapture CDN timeout, key={0}", _003C_003E8__1.uploadKey);
						result = (false, "upload timeout");
					}
				}
				finally
				{
					if (num < 0 && _003CuploadCancel_003E5__2 != null)
					{
						((IDisposable)_003CuploadCancel_003E5__2).Dispose();
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	protected const string CAPTURE = "Capture";

	protected const string ASSET_INFO = "assetInfo";

	protected const string LIGHT_FOR_UI = "LightForUI";

	protected const string HERO_PRESET_CAPTURE = "HeroPresetCapture";

	protected const string CAMERA_CAPTURE = "cameraCapture";

	protected LCaptureContainer m_capture;

	protected AssetsContainer m_assetInfo;

	protected RectTransform m_lightForUi;

	protected LPrefabContainer m_heroPresetCapture;

	protected Camera m_cameraCapture;

	private const string PRESET_URL_NAME = "presetHead";

	private const string PRESET_URL_NAME_M = "presetHead_m";

	private const string PRESET_URL_NAME_F = "presetHead_f";

	private const float CAPTURE_TIMEOUT = 30f;

	private const float SINGLE_UPLOAD_TIMEOUT = 12f;

	private readonly Vector2Int _captureRTCaptureRTSizePC = new Vector2Int(3840, 2160);

	private readonly Vector2Int _captureRTSiCaptureRTSizeMobile = new Vector2Int(2560, 1440);

	private readonly Vector2Int _captureRTSizeRTSizeBase = new Vector2Int(1920, 1080);

	private const int Expansion = 10;

	private static readonly string[] LoadStateNames = new string[1] { "Idle" };

	private static int s_captureGeneration;

	private static int s_memoryDiagnosticRound;

	private static int s_memoryDiagnosticSuccessCount;

	private Vector2Int _finalSize;

	private Vector2 _rtSize;

	private AvatarData m_avatarData;

	private int m_sex;

	private bool m_capturing;

	private string m_presetUrl = "";

	private Dictionary<string, string> m_urlData = new Dictionary<string, string>();

	private AvatarController m_presetAvatarCtrl;

	private HeroTimelineModule m_captureTimeline;

	private TimerComponent m_timer;

	private Transform m_originalParent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_capture = bind.GetComponent<LCaptureContainer>("Capture");
		m_assetInfo = bind.GetComponent<AssetsContainer>("assetInfo");
		m_lightForUi = bind.GetComponent<RectTransform>("LightForUI");
		m_heroPresetCapture = bind.GetComponent<LPrefabContainer>("HeroPresetCapture");
		m_cameraCapture = bind.GetComponent<Camera>("cameraCapture");
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_cameraCapture.SetVolumeFrameworkUpdateMode(VolumeFrameworkUpdateMode.ViaScripting);
		CalculateCaptureRtSize();
		m_cameraCapture.gameObject.ActiveTrans(isActive: false);
	}

	public override void OnShow()
	{
		m_originalParent = gameObject.transform.parent;
		gameObject.transform.parent = null;
		gameObject.transform.position = UIManager.SceneLoadDefaultPosition;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, 0f, gameObject.transform.localPosition.z);
	}

	public override void OnHide()
	{
		if (m_originalParent != null)
		{
			gameObject.transform.parent = m_originalParent;
			m_originalParent = null;
		}
	}

	public override void OnClose()
	{
		if (m_capturing)
		{
			CancelCapture();
		}
	}

	public void StartCapture(AvatarCaptureConfig config, AvatarData avatarData)
	{
		int generation = ++s_captureGeneration;
		m_capturing = true;
		m_avatarData = avatarData.Clone();
		m_sex = m_avatarData.Sex;
		m_presetUrl = "";
		m_urlData.Clear();
		capturePrepare(config, () =>
		{
			doCapture(generation, config).Forget();
		});
		startTimeoutGuard(generation, config);
	}

	public CaptureResult GetCaptureResult()
	{
		return new CaptureResult
		{
			presetUrl = m_presetUrl,
			urlData = new Dictionary<string, string>(m_urlData)
		};
	}

	private void CancelCapture()
	{
		if (m_capturing)
		{
			InvalidateCapture();
			clearTimers();
			if (m_cameraCapture.gameObject.activeSelf)
			{
				revertCapture();
				hideCaptureObjects();
			}
		}
	}

	private void capturePrepare(AvatarCaptureConfig config, Action callback)
	{
		setupCaptureEnvironment();
		if (config.isPreset)
		{
			PreparePresetCha(callback);
		}
		else
		{
			showTimeline(callback);
		}
	}

	private void setupCaptureEnvironment()
	{
		GameTime.ActiveUITimeAgent();
		GameTime.SetVirTimeWithSecond(45359.996f);
		GameSettingUtil.SetCaptureSetting();
		m_capture.ResetRtSizeAndFormat(_rtSize, RenderTextureFormat.ARGB32);
		m_capture.gameObject.ActiveTrans(isActive: true);
		m_cameraCapture.gameObject.ActiveTrans(isActive: true);
	}

	private void CalculateCaptureRtSize()
	{
		Vector2Int vector2Int = (AppConfigManager.IsMobilePlatformForUI ? _captureRTSiCaptureRTSizeMobile : _captureRTCaptureRTSizePC);
		float num = (float)vector2Int.y / (float)_captureRTSizeRTSizeBase.y;
		ModPhotoInfos modPhotoInfos = ((m_assetInfo != null) ? ((ModPhotoInfos)m_assetInfo.Get(0)) : null);
		if (modPhotoInfos != null && modPhotoInfos.Infos != null)
		{
			Rect a = Rect.MinMaxRect(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
			for (int i = 0; i < modPhotoInfos.Infos.Length; i++)
			{
				ModPhotoInfos.PhotoInfo photoInfo = modPhotoInfos.Infos[i];
				Rect rect = new Rect(photoInfo.RectPos, photoInfo.RectSize);
				rect = TransformRectFromLBToCenter(rect, _captureRTSizeRTSizeBase);
				a = CombineRect(a, rect);
			}
			a.size += new Vector2(10f, 10f);
			float num2 = Mathf.Max(Mathf.Abs(a.xMin), Mathf.Abs(a.xMax));
			float num3 = Mathf.Max(Mathf.Abs(a.yMin), Mathf.Abs(a.yMax));
			int x = Mathf.Min(Mathf.FloorToInt(num2 * 2f), _captureRTSizeRTSizeBase.x);
			int y = Mathf.Min(Mathf.FloorToInt(num3 * 2f), _captureRTSizeRTSizeBase.y);
			_finalSize = new Vector2Int(x, y);
			_rtSize = new Vector2((float)_finalSize.x * num, (float)_finalSize.y * num);
		}
		else
		{
			_finalSize = _captureRTSizeRTSizeBase;
			_rtSize = vector2Int;
		}
	}

	private async UniTaskVoid doCapture(int generation, AvatarCaptureConfig captureConfig)
	{
		if (!IsCaptureActive(generation))
		{
			return;
		}
		m_urlData.Clear();
		m_presetUrl = "";
		if (captureConfig.isPreset)
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			if (!IsCaptureActive(generation))
			{
				return;
			}
		}
		List<PendingCapture> pendingUploads = new List<PendingCapture>();
		List<UniTask<(bool success, string key)>> pendingUploadTasks = new List<UniTask<(bool, string)>>();
		List<CaptureUploadResult> uploadResults = new List<CaptureUploadResult>();
		int memoryDiagnosticRound = ++s_memoryDiagnosticRound;
		int uploadBatchIndex = 0;
		ModPhotoInfos oriPhotoInfo = (ModPhotoInfos)m_assetInfo.Get(0);
		if (captureConfig.isPreset)
		{
			string targetConfigName = ((m_sex == 1) ? "presetHead_m" : "presetHead_f");
			ModPhotoInfos.PhotoInfo pInfo = oriPhotoInfo.Infos.First((ModPhotoInfos.PhotoInfo p) => p.Name == targetConfigName);
			discardWarmupShot(pInfo);
			prepareOneShot(pInfo);
			PendingCapture capture = captureOneImmediate(pInfo);
			capture.isPreset = true;
			enqueueCaptureUpload(capture, pendingUploads);
			if (captureConfig.captureAll)
			{
				captureConfig.isPreset = false;
				UniTaskCompletionSource tcs = new UniTaskCompletionSource();
				showTimeline(() =>
				{
					tcs.TrySetResult();
				});
				await tcs.Task;
				if (!IsCaptureActive(generation))
				{
					return;
				}
				ModPhotoInfos.PhotoInfo[] array = oriPhotoInfo.Infos.Where((ModPhotoInfos.PhotoInfo p) => !p.Name.Contains("presetHead")).ToArray();
				discardWarmupShot(array[0]);
				for (int num = 0; num < array.Length; num++)
				{
					prepareOneShot(array[num]);
					capture = captureOneImmediate(array[num]);
					enqueueCaptureUpload(capture, pendingUploads);
				}
			}
		}
		else
		{
			ModPhotoInfos.PhotoInfo[] array2 = oriPhotoInfo.Infos.Where((ModPhotoInfos.PhotoInfo p) => !p.Name.Contains("presetHead")).ToArray();
			discardWarmupShot(array2[0]);
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				prepareOneShot(array2[num2]);
				PendingCapture capture2 = captureOneImmediate(array2[num2]);
				enqueueCaptureUpload(capture2, pendingUploads);
			}
		}
		if (!IsCaptureActive(generation))
		{
			return;
		}
		revertCapture();
		hideCaptureObjects();
		m_capture.ReleaseRenderTexture();
		captureConfig.onCaptureComplete?.Invoke();
		if (!(await flushPendingUploads(pendingUploads, pendingUploadTasks, uploadResults, generation, memoryDiagnosticRound, uploadBatchIndex, captureConfig.uploadCDN)) || !IsCaptureActive(generation))
		{
			return;
		}
		bool flag = uploadResults.All((CaptureUploadResult result) => result.success);
		if (flag)
		{
			for (int num3 = 0; num3 < uploadResults.Count; num3++)
			{
				CaptureUploadResult captureUploadResult = uploadResults.get_Item(num3);
				if (captureUploadResult.isPreset)
				{
					m_presetUrl = captureUploadResult.key;
				}
				else
				{
					m_urlData.set_Item(captureUploadResult.name, captureUploadResult.key);
				}
			}
		}
		endCapture(flag, captureConfig);
		if (flag)
		{
			LogMemoryCheckpoint((++s_memoryDiagnosticSuccessCount) switch
			{
				2 => "C_SECOND_UPLOAD_COMPLETED", 
				1 => "B_FIRST_UPLOAD_COMPLETED", 
				_ => "UPLOAD_COMPLETED", 
			}, memoryDiagnosticRound, generation, 0, 0L);
		}
	}

	private static void LogMemoryCheckpoint(string stage, int round, int generation, int pngCount, long pngBytes)
	{
		_ = $"[CaptureMemory] stage={stage}, round={round}, generation={generation}, pngCount={pngCount}, pngMiB={(double)pngBytes / 1048576.0:F2}, gcMiB={(double)GC.GetTotalMemory(forceFullCollection: false) / 1048576.0:F2}, monoUsedMiB={(double)Profiler.GetMonoUsedSizeLong() / 1048576.0:F2}, monoHeapMiB={(double)Profiler.GetMonoHeapSizeLong() / 1048576.0:F2}, totalAllocatedMiB={(double)Profiler.GetTotalAllocatedMemoryLong() / 1048576.0:F2}, totalReservedMiB={(double)Profiler.GetTotalReservedMemoryLong() / 1048576.0:F2}, totalUnusedReservedMiB={(double)Profiler.GetTotalUnusedReservedMemoryLong() / 1048576.0:F2}";
	}

	private void endCapture(bool success, AvatarCaptureConfig config)
	{
		AssertMainThread("endCapture");
		clearTimers();
		if (m_cameraCapture.gameObject.activeSelf)
		{
			revertCapture();
			hideCaptureObjects();
		}
		m_capturing = false;
		if (success)
		{
			config.onUploadComplete?.Invoke(GetCaptureResult());
		}
		else
		{
			config.onCaptureFail?.Invoke("capture failed");
		}
	}

	private void startTimeoutGuard(int generation, AvatarCaptureConfig config)
	{
		m_timer.AddTimerOnce("allTimeout", (float deltaTime) =>
		{
			if (IsCaptureActive(generation))
			{
				InvalidateCapture();
				endCapture(success: false, config);
			}
		}, 30f);
	}

	private void clearTimers()
	{
		m_timer.RemoveTimer("allTimeout");
	}

	private void hideCaptureObjects()
	{
		m_cameraCapture.gameObject.ActiveTrans(isActive: false);
		m_heroPresetCapture.gameObject.ActiveTrans(isActive: false);
		m_capture.gameObject.ActiveTrans(isActive: false);
	}

	private bool IsCaptureActive(int generation)
	{
		if (m_capturing)
		{
			return generation == s_captureGeneration;
		}
		return false;
	}

	private void InvalidateCapture()
	{
		s_captureGeneration++;
		m_capturing = false;
	}

	private static void AssertMainThread(string api)
	{
		int managedThreadId = Thread.CurrentThread.ManagedThreadId;
		if (managedThreadId != PlayerLoopHelper.MainThreadId)
		{
			MJLog.LogError("ModuleAvatarCapture {0} called on worker thread {1}, main thread is {2}", api, managedThreadId, Thread.CurrentThread.ManagedThreadId);
		}
	}

	public void PreparePresetCha(Action callback, AvatarData avatarData = null, bool bActive = true)
	{
		LPrefabContainer heroPresetCapture = m_heroPresetCapture;
		heroPresetCapture.gameObject.ActiveTrans(isActive: true);
		if (avatarData != null)
		{
			m_avatarData = avatarData;
		}
		if (m_presetAvatarCtrl == null)
		{
			createPresetAvatar(heroPresetCapture);
		}
		else
		{
			AvatarData avatarData2 = m_avatarData.Clone();
			avatarData2.ClearClothes();
			m_presetAvatarCtrl.SetAvatarData(avatarData2);
		}
		heroPresetCapture.prefab.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		m_heroPresetCapture.gameObject.ActiveTrans(bActive);
		callback?.Invoke();
	}

	private bool needRecreatePresetAvatar()
	{
		if (m_presetAvatarCtrl != null)
		{
			return m_presetAvatarCtrl.AvatarData != m_avatarData;
		}
		return true;
	}

	private void createPresetAvatar(LPrefabContainer presetHero)
	{
		string prefabName = TDGameTable.QueryString((m_sex == 1) ? ConstType.AVATAR_PREFAB_PATH_MALE : ConstType.AVATAR_PREFAB_PATH_FEMALE);
		presetHero.prefabName = prefabName;
		presetHero.euler = Vector3.zero;
		ModelControl component = presetHero.prefab.GetComponent<ModelControl>();
		BiologyAvatar component2 = component.transform.GetChild(0).GetComponent<BiologyAvatar>();
		component2.isSync = true;
		component2.UsePreviewLevel();
		PlayableAnimator component3 = component2.GetComponent<PlayableAnimator>();
		component3.Play("Idle");
		component3.speed = 0f;
		AvatarData avatarData = m_avatarData.Clone();
		avatarData.ClearClothes();
		m_presetAvatarCtrl = AzurWorld.avatarMgr.SetAvatarUIPreviewWithLoadStateNames(component, avatarData, getDefaultHeroId(), LoadStateNames);
	}

	private void showTimeline(Action callback)
	{
		m_heroPresetCapture.gameObject.ActiveTrans(isActive: false);
		int defaultHeroId = getDefaultHeroId();
		string timelinePath = getTimelinePath(defaultHeroId);
		destroyTimeline();
		m_captureTimeline = new HeroTimelineModule();
		HeroTimelineModule timeline = m_captureTimeline;
		timeline.InitScreenshotTimeline(timelinePath, defaultHeroId, m_avatarData, () =>
		{
			if (m_captureTimeline != timeline)
			{
				callback?.Invoke();
			}
			else
			{
				timeline.SetRootPosition(new Vector3(400f, 0f, 400f));
				PlayableDirector activePlayableDirector = timeline.GetActivePlayableDirector();
				if (activePlayableDirector != null)
				{
					activePlayableDirector.extrapolationMode = DirectorWrapMode.Hold;
				}
				invokeTimelineReady(timeline, callback).Forget();
			}
		});
	}

	private async UniTaskVoid invokeTimelineReady(HeroTimelineModule timeline, Action callback)
	{
		if (getTimelineAvatar(timeline)?.avatarController == null)
		{
			MJLog.LogError("ModuleAvatarCapture timeline avatar controller is null after timeline initialization");
			callback?.Invoke();
		}
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		if (m_captureTimeline != timeline || !isTimelineAvatarReady(timeline))
		{
			MJLog.LogError("ModuleAvatarCapture timeline not the same or timeline is not ready");
			callback?.Invoke();
			return;
		}
		BiologyAvatar timelineAvatar = getTimelineAvatar(timeline);
		timelineAvatar.customMaterialModel.UpdateMatParamDict();
		timelineAvatar.boneModel.UpdateBone();
		timeline.GetActivePlayableDirector()?.Evaluate();
		timelineAvatar.faceDirectionModel.OnLateUpdate();
		await UniTask.DelayFrame(2);
		callback?.Invoke();
	}

	private static bool isTimelineAvatarReady(HeroTimelineModule timeline)
	{
		BiologyAvatar timelineAvatar = getTimelineAvatar(timeline);
		if (timelineAvatar != null)
		{
			return timelineAvatar.part.IsAllLoaded();
		}
		return false;
	}

	private static BiologyAvatar getTimelineAvatar(HeroTimelineModule timeline)
	{
		return (timeline?.GetHandle(EAssetType.Actor)?.Asset as GameObject)?.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
	}

	private void destroyTimeline()
	{
		m_captureTimeline?.Destroy();
		m_captureTimeline = null;
	}

	private int getDefaultHeroId()
	{
		int intVal = TDGameTable.GetData("AVATAR_HERO_ID_MALE").intVal;
		int intVal2 = TDGameTable.GetData("AVATAR_HERO_ID_FEMALE").intVal;
		if (m_sex != 1)
		{
			return intVal2;
		}
		return intVal;
	}

	private string getTimelinePath(int heroId)
	{
		string[] uiperform = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroId).uiperform;
		return ((uiperform != null && uiperform.Length != 0) ? uiperform[0] : string.Empty) + "_2";
	}

	private Rect TransformRectFromLBToCenter(Rect rect, Vector2 space)
	{
		rect.center -= space * 0.5f;
		return rect;
	}

	private Rect TransformRectFromCenterToLB(Rect rect, Vector2 space)
	{
		rect.center += space * 0.5f;
		return rect;
	}

	private Rect CombineRect(Rect a, Rect b)
	{
		return Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
	}

	private void discardWarmupShot(ModPhotoInfos.PhotoInfo pInfo)
	{
		prepareOneShot(pInfo);
		captureOneImmediate(pInfo, record: false);
	}

	private Rect getCaptureRect(ModPhotoInfos.PhotoInfo pInfo)
	{
		Rect rect = buildCaptureRect(pInfo);
		rect = TransformRectFromLBToCenter(rect, _captureRTSizeRTSizeBase);
		rect = TransformRectFromCenterToLB(rect, _finalSize);
		return alignCaptureRectToPixels(rect);
	}

	private PendingCapture captureOneImmediate(ModPhotoInfos.PhotoInfo pInfo, bool record = true)
	{
		Rect rect = buildCaptureRect(pInfo);
		rect = TransformRectFromLBToCenter(rect, _captureRTSizeRTSizeBase);
		rect = TransformRectFromCenterToLB(rect, _finalSize);
		rect = alignCaptureRectToPixels(rect);
		refreshCaptureVolumeStack();
		Texture2D texture2D = CameraCaptureUtil.CaptureFrameToTexture2DWithBlit(m_cameraCapture, _finalSize, rect);
		texture2D.name = "ModuleAvatarCapture";
		if (!record)
		{
			AssetManager.Instance.DestroyNewAsset(texture2D);
			return default;
		}
		byte[] pngData = texture2D.EncodeToPNG();
		string uploadKey = "project-3/playerdata/face/" + buildUploadKey(pInfo.Name);
		AssetManager.Instance.DestroyNewAsset(texture2D);
		return new PendingCapture
		{
			name = pInfo.Name,
			pngData = pngData,
			uploadKey = uploadKey,
			isPreset = false
		};
	}

	private void refreshCaptureVolumeStack()
	{
		m_cameraCapture.UpdateVolumeStack();
		ExponentialHeightFogVolume exponentialHeightFogVolume = m_cameraCapture.GetUniversalAdditionalCameraData().volumeStack?.GetComponent<ExponentialHeightFogVolume>();
		if (exponentialHeightFogVolume != null)
		{
			exponentialHeightFogVolume.enable.value = false;
		}
	}

	private void prepareOneShot(ModPhotoInfos.PhotoInfo pInfo)
	{
		RectTransform component = m_cameraCapture.GetComponent<RectTransform>();
		if (m_sex == 1)
		{
			component.localPosition = pInfo.CameraPosMale;
			component.eulerAngles = pInfo.CameraRotMale;
		}
		else
		{
			component.localPosition = pInfo.CameraPosFemale;
			component.eulerAngles = pInfo.CameraRotFemale;
		}
	}

	private Rect buildCaptureRect(ModPhotoInfos.PhotoInfo pInfo)
	{
		return new Rect(pInfo.RectPos.x, pInfo.RectPos.y, pInfo.RectSize.x, pInfo.RectSize.y);
	}

	private Rect alignCaptureRectToPixels(Rect rect)
	{
		int num = Mathf.Min(Mathf.CeilToInt(rect.width), _finalSize.x);
		int num2 = Mathf.Min(Mathf.CeilToInt(rect.height), _finalSize.y);
		int num3 = Mathf.Clamp(Mathf.FloorToInt(rect.x), 0, _finalSize.x - num);
		int num4 = Mathf.Clamp(Mathf.FloorToInt(rect.y), 0, _finalSize.y - num2);
		return new Rect(num3, num4, num, num2);
	}

	private void enqueueCaptureUpload(PendingCapture capture, List<PendingCapture> pendingUploads)
	{
		pendingUploads.Add(capture);
	}

	[AsyncStateMachine(typeof(_003CflushPendingUploads_003Ed__77))]
	private UniTask<bool> flushPendingUploads(List<PendingCapture> pendingUploads, List<UniTask<(bool success, string key)>> pendingUploadTasks, List<CaptureUploadResult> uploadResults, int generation, int memoryDiagnosticRound, int uploadBatchIndex, bool uploadCDN)
	{
		_003CflushPendingUploads_003Ed__77 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.pendingUploads = pendingUploads;
		stateMachine.pendingUploadTasks = pendingUploadTasks;
		stateMachine.uploadResults = uploadResults;
		stateMachine.generation = generation;
		stateMachine.memoryDiagnosticRound = memoryDiagnosticRound;
		stateMachine.uploadBatchIndex = uploadBatchIndex;
		stateMachine.uploadCDN = uploadCDN;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CuploadOneToCDNAsync_003Ed__78))]
	private UniTask<(bool success, string key)> uploadOneToCDNAsync(byte[] pngData, string uploadKey)
	{
		_003CuploadOneToCDNAsync_003Ed__78 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, string)>.Create();
		stateMachine.pngData = pngData;
		stateMachine.uploadKey = uploadKey;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private string buildUploadKey(string imgType)
	{
		int num = LuaShitManager.GetTable("L_PlayerStore").DoFunc<int>("getPlayerId");
		return num + "_" + imgType + "_" + HttpManager.ConvertDataTime();
	}

	private void LocalSavePhoto(string uploadKey, byte[] pngData)
	{
		PhotoManager.SaveImageBytesByPath(GetHeadTexFilePath(uploadKey), pngData);
	}

	public string GetHeadTexFilePath(string name)
	{
		string text = "";
		string[] array = name.Split('_');
		if (array.Length >= 2)
		{
			text = Application.persistentDataPath + "/photo/head/" + array[1];
		}
		return text + "/" + name + ".png";
	}

	public void DeleteLocalPhotos(IEnumerable<string> photoUrls)
	{
		if (photoUrls == null)
		{
			return;
		}
		foreach (string photoUrl in photoUrls)
		{
			if (!string.IsNullOrEmpty(photoUrl))
			{
				PhotoManager.DeleteFile(GetHeadTexFilePath(photoUrl));
			}
		}
	}

	private void revertCapture()
	{
		AssertMainThread("revertCapture");
		destroyTimeline();
		if (m_presetAvatarCtrl != null)
		{
			AzurWorld.avatarMgr.ReleaseAvatarController(m_presetAvatarCtrl);
			m_presetAvatarCtrl = null;
		}
		GameTime.InactiveUITimeAgent();
		GameSettingUtil.RevertCaptureSetting();
	}
}
