namespace Patch.YIUI.Common
{
	public class VideoBackground : MonoBehaviour
	{
		[Header("Component References")]
		[SerializeField]
		private CriManaMovieControllerForUI movieController;

		[SerializeField]
		private AspectRatioFitter aspectRatioFitter;

		[Tooltip("配置文件相对路径（相对 StreamingAssets）。热更目录(ResPuffer/ResUpdate)有则优先读热更目录，否则读底包。")]
		[SerializeField]
		[Header("Config (JSON)")]
		private string configRelativePath = "VideoConfig/VideoBackgroundConfig.json";

		private const string HotfixVideoDirName = "BackGroudHotfixVideo";

		private const string HotfixVideoDirPrefix = "Video/BackGroudHotfixVideo/";

		[Header("Playback Settings")]
		[SerializeField]
		private bool playOnEnable = true;

		[SerializeField]
		private bool loop = true;

		[Header("Audio Settings (Wwise)")]
		[Tooltip("Enable audio synchronized playback")]
		[SerializeField]
		private bool enableAudio;

		[Header("User Timer (anti frame-catchup)")]
		[Tooltip("启用 CRI User Timer 驱动。开启后主线程卡顿恢复不会出现视频追帧快放；关闭则走 CRI 默认 Audio/System Timer")]
		[SerializeField]
		private bool useUserTimer = true;

		[Tooltip("单帧 deltaTime 上限（秒），用于夹住卡顿恢复瞬间的大跨步，防止视频瞬间跳跃。1/30f=33.3ms 通常够用；0 或负数表示不夹")]
		[SerializeField]
		private float maxDeltaTimePerFrame = 1f / 30f;

		[Tooltip("是否使用 unscaledDeltaTime 推进（推荐 true，避免 Time.timeScale=0 时视频冻死）")]
		[SerializeField]
		private bool useUnscaledTime = true;

		private bool _isInitialized;

		private VideoBackgroundConfig _config;

		private double _userTimeSec;

		private uint _currentPlayingId;

		private HashSet<string> _loadedBanks = new HashSet<string>();

		private VideoAudioConfig _currentAudio;

		private Dictionary<string, uint> _loadedFilePackages = new Dictionary<string, uint>();

		private bool _audioPlayedOnce;

		private bool _aspectAdjusted;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(918))
			{
				WrappersManagerImpl.GetPatch(918).__Gen_Wrap_4(this);
			}
			else
			{
				Initialize();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(921))
			{
				WrappersManagerImpl.GetPatch(921).__Gen_Wrap_4(this);
			}
			else if (playOnEnable && _isInitialized)
			{
				PlayForCurrentPeriod();
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(933))
			{
				WrappersManagerImpl.GetPatch(933).__Gen_Wrap_4(this);
			}
			else
			{
				Stop();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(935))
			{
				WrappersManagerImpl.GetPatch(935).__Gen_Wrap_4(this);
			}
			else
			{
				CleanupAudio();
			}
		}

		private void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(919))
			{
				WrappersManagerImpl.GetPatch(919).__Gen_Wrap_4(this);
			}
			else
			{
				if (_isInitialized)
				{
					return;
				}
				if (movieController == null)
				{
					movieController = GetComponent<CriManaMovieControllerForUI>();
				}
				if (!(movieController == null))
				{
					if (useUserTimer)
					{
						movieController.timerType = Player.TimerType.User;
					}
					LoadConfig();
					_isInitialized = true;
				}
			}
		}

		private void LoadConfig()
		{
			if (WrappersManagerImpl.IsPatched(920))
			{
				WrappersManagerImpl.GetPatch(920).__Gen_Wrap_4(this);
				return;
			}
			_config = null;
			try
			{
				string value = PatchPathLayout.ReadText(configRelativePath);
				if (string.IsNullOrEmpty(value))
				{
					UnityEngine.Debug.LogWarning("[VideoBackground] 配置为空或未找到: " + configRelativePath);
					return;
				}
				_config = JsonConvert.DeserializeObject<VideoBackgroundConfig>(value);
				if (_config == null || _config.periods == null || _config.periods.Count == 0)
				{
					UnityEngine.Debug.LogWarning("[VideoBackground] 配置解析为空: " + configRelativePath);
					_config = null;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[VideoBackground] 配置解析异常: " + configRelativePath + ", ex=" + ex.Message);
				_config = null;
			}
		}

		private void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(939))
			{
				WrappersManagerImpl.GetPatch(939).__Gen_Wrap_4(this);
				return;
			}
			CleanupAudio();
			if (movieController != null)
			{
				movieController.Stop();
			}
		}

		public void PlayForCurrentPeriod()
		{
			if (WrappersManagerImpl.IsPatched(922))
			{
				WrappersManagerImpl.GetPatch(922).__Gen_Wrap_4(this);
				return;
			}
			if (!_isInitialized)
			{
				Initialize();
			}
			if (_config == null || _config.periods == null || _config.periods.Count == 0)
			{
				UnityEngine.Debug.LogWarning("[VideoBackground] 无有效配置，跳过播放");
				return;
			}
			VideoPeriodConfig currentPeriod = GetCurrentPeriod();
			if (currentPeriod == null)
			{
				UnityEngine.Debug.LogWarning("[VideoBackground] 未匹配到任何时段，跳过播放");
				return;
			}
			if (TryPickPlayableVideo(currentPeriod, out var url, out var playPath))
			{
				PlayResolved(url, playPath, currentPeriod.audio);
				return;
			}
			foreach (VideoPeriodConfig period in _config.periods)
			{
				if (period != currentPeriod && TryPickPlayableVideo(period, out url, out playPath))
				{
					PlayResolved(url, playPath, period.audio);
					return;
				}
			}
			UnityEngine.Debug.LogWarning("[VideoBackground] 所有时段均无可用视频文件，跳过播放");
		}

		private VideoPeriodConfig GetCurrentPeriod()
		{
			if (WrappersManagerImpl.IsPatched(923))
			{
				return WrappersManagerImpl.GetPatch(923).__Gen_Wrap_170(this);
			}
			TimeSpan localTimeOfDay = LocalTimeUtil.GetLocalTimeOfDay();
			foreach (VideoPeriodConfig period in _config.periods)
			{
				if (period != null && LocalTimeUtil.IsInPeriod(localTimeOfDay, period.startTime, period.endTime))
				{
					return period;
				}
			}
			return _config.periods[0];
		}

		private bool TryPickPlayableVideo(VideoPeriodConfig period, out string url, out string playPath)
		{
			if (WrappersManagerImpl.IsPatched(924))
			{
				return WrappersManagerImpl.GetPatch(924).__Gen_Wrap_171(this, period, out url, out playPath);
			}
			url = null;
			playPath = null;
			if (period == null || period.videos == null || period.videos.Count == 0)
			{
				return false;
			}
			int count = period.videos.Count;
			int num = UnityEngine.Random.Range(0, count);
			for (int i = 0; i < count; i++)
			{
				int index = (num + i) % count;
				string text = period.videos[index];
				if (!string.IsNullOrEmpty(text) && TryResolveVideoPath(text, out var playPath2))
				{
					url = text;
					playPath = playPath2;
					return true;
				}
			}
			return false;
		}

		private void PlayResolved(string url, string playPath, VideoAudioConfig audio)
		{
			if (WrappersManagerImpl.IsPatched(927))
			{
				WrappersManagerImpl.GetPatch(927).__Gen_Wrap_21(this, url, playPath, audio);
			}
			else if (!(movieController == null) && movieController.player != null)
			{
				_audioPlayedOnce = false;
				_aspectAdjusted = false;
				_userTimeSec = 0.0;
				Player player = movieController.player;
				player.SetFile(null, playPath);
				player.SetAudioTrack(Player.AudioTrack.Off);
				player.Loop(loop);
				movieController.Play();
				_currentAudio = audio;
				PlayAudio(audio);
			}
		}

		private static bool TryResolveVideoPath(string url, out string playPath)
		{
			if (WrappersManagerImpl.IsPatched(925))
			{
				return WrappersManagerImpl.GetPatch(925).__Gen_Wrap_54(url, out playPath);
			}
			playPath = null;
			if (string.IsNullOrEmpty(url))
			{
				return false;
			}
			try
			{
				List<string> list = BuildVideoCandidates(url);
				foreach (string item in list)
				{
					string readPath = PatchPathLayout.GetReadPath(item, isAABundle: false, considerStreamingAssets: false);
					if (!string.IsNullOrEmpty(readPath))
					{
						UnityEngine.Debug.Log("[VideoBackground] 命中热更视频: " + readPath);
						playPath = readPath;
						return true;
					}
				}
				foreach (string item2 in list)
				{
					if (PatchPathLayout.FileExists(item2))
					{
						playPath = item2;
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[VideoBackground] 查找视频异常: " + url + ", ex=" + ex.Message);
			}
			return false;
		}

		private static List<string> BuildVideoCandidates(string url)
		{
			if (WrappersManagerImpl.IsPatched(926))
			{
				return WrappersManagerImpl.GetPatch(926).__Gen_Wrap_0(url);
			}
			string text = url.Replace('\\', '/');
			List<string> list = new List<string>(2);
			if (!text.StartsWith("Video/BackGroudHotfixVideo/", StringComparison.OrdinalIgnoreCase))
			{
				string fileName = Path.GetFileName(text);
				if (!string.IsNullOrEmpty(fileName))
				{
					list.Add("Video/BackGroudHotfixVideo/" + fileName);
				}
			}
			list.Add(text);
			return list;
		}

		public void Stop()
		{
			if (WrappersManagerImpl.IsPatched(934))
			{
				WrappersManagerImpl.GetPatch(934).__Gen_Wrap_4(this);
				return;
			}
			StopAudio();
			if (movieController != null)
			{
				movieController.Stop();
			}
		}

		public void Pause()
		{
			if (WrappersManagerImpl.IsPatched(940))
			{
				WrappersManagerImpl.GetPatch(940).__Gen_Wrap_4(this);
			}
			else if (movieController != null && movieController.player != null && movieController.player.status == Player.Status.Playing)
			{
				movieController.Pause(sw: true);
			}
		}

		public void Resume()
		{
			if (WrappersManagerImpl.IsPatched(941))
			{
				WrappersManagerImpl.GetPatch(941).__Gen_Wrap_4(this);
			}
			else if (movieController != null && movieController.player != null && movieController.player.IsPaused())
			{
				movieController.Pause(sw: false);
			}
		}

		public void SetLoop(bool isLoop)
		{
			if (WrappersManagerImpl.IsPatched(942))
			{
				WrappersManagerImpl.GetPatch(942).__Gen_Wrap_103(this, isLoop);
				return;
			}
			loop = isLoop;
			if (movieController != null && movieController.player != null)
			{
				movieController.player.Loop(loop);
			}
		}

		public bool IsPlaying()
		{
			if (WrappersManagerImpl.IsPatched(943))
			{
				return WrappersManagerImpl.GetPatch(943).__Gen_Wrap_14(this);
			}
			if (movieController != null && movieController.player != null)
			{
				return movieController.player.status == Player.Status.Playing;
			}
			return false;
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(944))
			{
				WrappersManagerImpl.GetPatch(944).__Gen_Wrap_4(this);
			}
			else if (!(movieController == null) && movieController.player != null)
			{
				if (useUserTimer)
				{
					DriveUserTimer();
				}
				if (!_aspectAdjusted && movieController.player.status == Player.Status.Playing)
				{
					AdjustDisplayToFitWidth();
				}
			}
		}

		private void DriveUserTimer()
		{
			if (WrappersManagerImpl.IsPatched(945))
			{
				WrappersManagerImpl.GetPatch(945).__Gen_Wrap_4(this);
				return;
			}
			Player player = movieController.player;
			switch (player.status)
			{
			case Player.Status.Dechead:
			case Player.Status.WaitPrep:
			case Player.Status.Prep:
			case Player.Status.StopProcessing:
				player.UpdateWithUserTime(0uL, 1000uL);
				_userTimeSec = 0.0;
				break;
			case Player.Status.Playing:
			{
				float num = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
				if (maxDeltaTimePerFrame > 0f && num > maxDeltaTimePerFrame)
				{
					num = maxDeltaTimePerFrame;
				}
				_userTimeSec += num;
				ulong timeCount = (ulong)(_userTimeSec * 1000000.0);
				player.UpdateWithUserTime(timeCount, 1000000uL);
				break;
			}
			case Player.Status.Ready:
			case Player.Status.ReadyForRendering:
				player.Start();
				break;
			case Player.Status.Stop:
			case Player.Status.PlayEnd:
			case Player.Status.Error:
				_userTimeSec = 0.0;
				break;
			}
		}

		public void ReleaseAudio()
		{
			if (WrappersManagerImpl.IsPatched(947))
			{
				WrappersManagerImpl.GetPatch(947).__Gen_Wrap_4(this);
			}
			else
			{
				CleanupAudio();
			}
		}

		public void ReplayAudio()
		{
			if (WrappersManagerImpl.IsPatched(948))
			{
				WrappersManagerImpl.GetPatch(948).__Gen_Wrap_4(this);
			}
			else if (isActiveAndEnabled && _currentAudio != null)
			{
				_audioPlayedOnce = false;
				PlayAudio(_currentAudio);
			}
		}

		private void PlayAudio(VideoAudioConfig audioConfig)
		{
			if (WrappersManagerImpl.IsPatched(928))
			{
				WrappersManagerImpl.GetPatch(928).__Gen_Wrap_3(this, audioConfig);
			}
			else
			{
				if (!enableAudio || _audioPlayedOnce || !AkSoundEngine.IsInitialized())
				{
					return;
				}
				StopAudio();
				if (audioConfig != null && !string.IsNullOrEmpty(audioConfig.eventName))
				{
					if (!LoadSoundBankIfNeeded(audioConfig.soundBankName))
					{
						UnityEngine.Debug.LogWarning("[VideoBackground] SoundBank load failed: " + audioConfig.soundBankName + ", skip PostEvent");
						return;
					}
					_currentPlayingId = AkSoundEngine.PostEvent(audioConfig.eventName, gameObject);
					_audioPlayedOnce = true;
				}
			}
		}

		private void StopAudio()
		{
			if (WrappersManagerImpl.IsPatched(929))
			{
				WrappersManagerImpl.GetPatch(929).__Gen_Wrap_4(this);
			}
			else if (_currentPlayingId != 0 && AkSoundEngine.IsInitialized())
			{
				AkSoundEngine.StopPlayingID(_currentPlayingId);
				_currentPlayingId = 0u;
			}
		}

		private void CleanupAudio()
		{
			if (WrappersManagerImpl.IsPatched(936))
			{
				WrappersManagerImpl.GetPatch(936).__Gen_Wrap_4(this);
				return;
			}
			StopAudio();
			UnloadSoundBankIfNeeded();
		}

		private bool LoadSoundBankIfNeeded(string bankName)
		{
			if (WrappersManagerImpl.IsPatched(930))
			{
				return WrappersManagerImpl.GetPatch(930).__Gen_Wrap_5(this, bankName);
			}
			if (string.IsNullOrEmpty(bankName))
			{
				return false;
			}
			if (!AkSoundEngine.IsInitialized())
			{
				return false;
			}
			if (_loadedBanks.Contains(bankName))
			{
				return true;
			}
			LoadFilePackageIfExists(bankName);
			AKRESULT aKRESULT = AkSoundEngine.LoadBank(bankName, out var _);
			if (aKRESULT == AKRESULT.AK_Success || aKRESULT == AKRESULT.AK_BankAlreadyLoaded)
			{
				_loadedBanks.Add(bankName);
				return true;
			}
			UnityEngine.Debug.LogWarning($"[VideoBackground] LoadBank failed: {bankName}, Result: {aKRESULT}");
			return false;
		}

		private void UnloadSoundBankIfNeeded()
		{
			if (WrappersManagerImpl.IsPatched(937))
			{
				WrappersManagerImpl.GetPatch(937).__Gen_Wrap_4(this);
			}
			else
			{
				if (_loadedBanks.Count == 0 || !AkSoundEngine.IsInitialized())
				{
					return;
				}
				foreach (string loadedBank in _loadedBanks)
				{
					AkSoundEngine.UnloadBank(loadedBank, IntPtr.Zero);
				}
				_loadedBanks.Clear();
				UnloadAllFilePackages();
			}
		}

		private void LoadFilePackageIfExists(string bankName)
		{
			if (WrappersManagerImpl.IsPatched(931))
			{
				WrappersManagerImpl.GetPatch(931).__Gen_Wrap_3(this, bankName);
			}
			else
			{
				if (string.IsNullOrEmpty(bankName) || !AkSoundEngine.IsInitialized())
				{
					return;
				}
				string text = NormalizeBankName(bankName);
				if (_loadedFilePackages.ContainsKey(text))
				{
					return;
				}
				string text2 = text + ".pck";
				string platformName = AkBasePathGetter.GetPlatformName();
				string text3 = Path.Combine(AkBasePathGetter.DefaultBasePath, platformName, text2);
				if (!PatchPathLayout.FileExists(text3))
				{
					UnityEngine.Debug.LogWarning("[VideoBackground] File Package not found, skip loading: " + text3);
					return;
				}
				uint out_uPackageID = 0u;
				AKRESULT aKRESULT = AkSoundEngine.LoadFilePackage(text2, out out_uPackageID);
				if (aKRESULT == AKRESULT.AK_Success)
				{
					_loadedFilePackages[text] = out_uPackageID;
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[VideoBackground] LoadFilePackage failed: {text2}, Result: {aKRESULT}");
				}
			}
		}

		private void UnloadAllFilePackages()
		{
			if (WrappersManagerImpl.IsPatched(938))
			{
				WrappersManagerImpl.GetPatch(938).__Gen_Wrap_4(this);
			}
			else
			{
				if (_loadedFilePackages.Count == 0)
				{
					return;
				}
				if (!AkSoundEngine.IsInitialized())
				{
					_loadedFilePackages.Clear();
					return;
				}
				foreach (KeyValuePair<string, uint> item in new List<KeyValuePair<string, uint>>(_loadedFilePackages))
				{
					AKRESULT aKRESULT = AkSoundEngine.UnloadFilePackage(item.Value);
					if (aKRESULT != AKRESULT.AK_Success)
					{
						UnityEngine.Debug.LogWarning($"[VideoBackground] UnloadFilePackage failed: {item.Key} (ID: {item.Value}), Result: {aKRESULT}");
					}
				}
				_loadedFilePackages.Clear();
			}
		}

		private static string NormalizeBankName(string bank)
		{
			if (WrappersManagerImpl.IsPatched(932))
			{
				return WrappersManagerImpl.GetPatch(932).__Gen_Wrap_8(bank);
			}
			if (string.IsNullOrEmpty(bank))
			{
				return bank;
			}
			if (bank.Length > ".bnk".Length && bank.EndsWith(".bnk", StringComparison.OrdinalIgnoreCase))
			{
				return bank.Substring(0, bank.Length - ".bnk".Length);
			}
			return bank;
		}

		private void AdjustDisplayToFitWidth()
		{
			if (WrappersManagerImpl.IsPatched(946))
			{
				WrappersManagerImpl.GetPatch(946).__Gen_Wrap_4(this);
			}
			else
			{
				if (movieController == null || movieController.player == null)
				{
					return;
				}
				MovieInfo movieInfo = movieController.player.movieInfo;
				if (movieInfo == null)
				{
					return;
				}
				int width = (int)movieInfo.width;
				int height = (int)movieInfo.height;
				if (width > 0 && height > 0)
				{
					float aspectRatio = (float)width / (float)height;
					if (aspectRatioFitter == null)
					{
						aspectRatioFitter = GetComponent<AspectRatioFitter>();
					}
					if (!(aspectRatioFitter == null))
					{
						aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
						aspectRatioFitter.aspectRatio = aspectRatio;
						_aspectAdjusted = true;
					}
				}
			}
		}
	}
}
