namespace Patch
{
	public class SplashUI : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <PlaySequence>d__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SplashUI <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <PlaySequence>d__18(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				SplashUI splashUI = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					UnityEngine.Debug.Log("[SplashUI] Start splash sequence");
					if (splashUI.splashImage != null)
					{
						splashUI.splashImage.gameObject.SetActive(value: false);
					}
					if (splashUI.splashWarning != null)
					{
						splashUI.splashWarning.gameObject.SetActive(value: false);
					}
					if (splashUI.canvasGroup != null)
					{
						splashUI.canvasGroup.alpha = 1f;
					}
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (!string.IsNullOrEmpty(splashUI.videoPath))
					{
						<>2__current = splashUI.PlayVideo();
						<>1__state = 2;
						return true;
					}
					goto IL_00d7;
				case 2:
					<>1__state = -1;
					goto IL_00d7;
				case 3:
					<>1__state = -1;
					goto IL_010d;
				case 4:
					{
						<>1__state = -1;
						break;
					}
					IL_00d7:
					if (splashUI.splashImage != null)
					{
						<>2__current = splashUI.ShowImage(splashUI.splashImage, splashUI.splashImageDisplayTime);
						<>1__state = 3;
						return true;
					}
					goto IL_010d;
					IL_010d:
					if (splashUI.splashWarning != null)
					{
						<>2__current = splashUI.ShowImage(splashUI.splashWarning, splashUI.splashWarningDisplayTime);
						<>1__state = 4;
						return true;
					}
					break;
				}
				UnityEngine.Debug.Log("[SplashUI] Splash sequence complete");
				splashUI.UnloadFilePackage();
				splashUI.onComplete?.Invoke();
				splashUI.Cleanup();
				UnityEngine.Object.Destroy(splashUI.gameObject);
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
		private sealed class <PlayVideo>d__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SplashUI <>4__this;

			private Player <player>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <PlayVideo>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				SplashUI splashUI = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
				}
				else
				{
					<>1__state = -1;
					if (splashUI.movieController == null)
					{
						return false;
					}
					splashUI._videoFinished = false;
					splashUI._aspectAdjusted = false;
					<player>5__2 = splashUI.movieController.player;
					<player>5__2.SetFile(null, splashUI.videoPath);
					<player>5__2.SetAudioTrack(Player.AudioTrack.Off);
					splashUI.movieController.Play();
					splashUI.PlayAudio();
				}
				Player.Status status = <player>5__2.status;
				if (!splashUI._aspectAdjusted && status == Player.Status.Playing)
				{
					splashUI.AdjustDisplayToFitWidth();
				}
				switch (status)
				{
				case Player.Status.Error:
					UnityEngine.Debug.LogError("[SplashUI] CRI video playback error");
					break;
				default:
					<>2__current = null;
					<>1__state = 1;
					return true;
				case Player.Status.Stop:
				case Player.Status.PlayEnd:
					break;
				}
				splashUI.StopAudio();
				splashUI.movieController.Stop();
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
		private sealed class <ShowImage>d__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public Image image;

			public SplashUI <>4__this;

			public float displayTime;

			private CanvasGroup <imageCanvasGroup>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ShowImage>d__22(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				SplashUI splashUI = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					UnityEngine.Debug.Log("[SplashUI] Show splash image: " + image.name);
					<imageCanvasGroup>5__2 = image.GetComponent<CanvasGroup>();
					if (<imageCanvasGroup>5__2 == null)
					{
						<imageCanvasGroup>5__2 = image.gameObject.AddComponent<CanvasGroup>();
					}
					<imageCanvasGroup>5__2.alpha = 0f;
					image.gameObject.SetActive(value: true);
					<>2__current = <imageCanvasGroup>5__2.DOFade(1f, splashUI.fadeInDuration).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					<>2__current = new WaitForSecondsRealtime(displayTime);
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					<>2__current = <imageCanvasGroup>5__2.DOFade(0f, splashUI.fadeOutDuration).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
					<>1__state = 3;
					return true;
				case 3:
					<>1__state = -1;
					image.gameObject.SetActive(value: false);
					UnityEngine.Debug.Log("[SplashUI] Splash image display complete: " + image.name);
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

		[Header("Component References")]
		[SerializeField]
		private CriManaMovieControllerForUI movieController;

		[SerializeField]
		private AspectRatioFitter aspectRatioFitter;

		[SerializeField]
		private Image splashImage;

		[SerializeField]
		private Image splashWarning;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[Header("Video Config")]
		[SerializeField]
		private string videoPath = "Video/TencentS.usm";

		private float splashImageDisplayTime = 1.5f;

		private float splashWarningDisplayTime = 1.5f;

		private float fadeInDuration = 0.5f;

		private float fadeOutDuration = 0.5f;

		private const string AUDIO_BANK_NAME = "init_audio";

		private const string AUDIO_EVENT_NAME = "Play_logo_tencent";

		public System.Action onComplete;

		private bool _videoFinished;

		private uint _currentPlayingId;

		private bool _bankLoaded;

		private uint _filePackageId;

		private bool _aspectAdjusted;

		public void StartSequence()
		{
			if (WrappersManagerImpl.IsPatched(861))
			{
				WrappersManagerImpl.GetPatch(861).__Gen_Wrap_4(this);
			}
			else
			{
				StartCoroutine(PlaySequence());
			}
		}

		[IteratorStateMachine(typeof(<PlaySequence>d__18))]
		private IEnumerator PlaySequence()
		{
			if (WrappersManagerImpl.IsPatched(862))
			{
				return WrappersManagerImpl.GetPatch(862).__Gen_Wrap_22(this);
			}
			return new <PlaySequence>d__18(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<PlayVideo>d__19))]
		private IEnumerator PlayVideo()
		{
			if (WrappersManagerImpl.IsPatched(866))
			{
				return WrappersManagerImpl.GetPatch(866).__Gen_Wrap_22(this);
			}
			return new <PlayVideo>d__19(0)
			{
				<>4__this = this
			};
		}

		private void AdjustDisplayToFitWidth()
		{
			if (WrappersManagerImpl.IsPatched(874))
			{
				WrappersManagerImpl.GetPatch(874).__Gen_Wrap_4(this);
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
					float num = (float)width / (float)height;
					if (aspectRatioFitter == null && movieController.target != null)
					{
						aspectRatioFitter = movieController.target.GetComponent<AspectRatioFitter>();
					}
					if (!(aspectRatioFitter == null))
					{
						aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
						aspectRatioFitter.aspectRatio = num;
						_aspectAdjusted = true;
						UnityEngine.Debug.Log($"[SplashUI] Adjust video aspect: {width}x{height}, aspect={num:F4}");
					}
				}
			}
		}

		[IteratorStateMachine(typeof(<ShowImage>d__22))]
		private IEnumerator ShowImage(Image image, float displayTime)
		{
			if (WrappersManagerImpl.IsPatched(878))
			{
				return WrappersManagerImpl.GetPatch(878).__Gen_Wrap_167(this, image, displayTime);
			}
			return new <ShowImage>d__22(0)
			{
				<>4__this = this,
				image = image,
				displayTime = displayTime
			};
		}

		private void PlayAudio()
		{
			if (WrappersManagerImpl.IsPatched(870))
			{
				WrappersManagerImpl.GetPatch(870).__Gen_Wrap_4(this);
				return;
			}
			if (!AkSoundEngine.IsInitialized())
			{
				UnityEngine.Debug.LogWarning("[SplashUI] Wwise not initialized, skip audio playback");
				return;
			}
			StopAudio();
			LoadSoundBank();
			_currentPlayingId = AkSoundEngine.PostEvent("Play_logo_tencent", gameObject);
			UnityEngine.Debug.Log(string.Format("[SplashUI] Play audio: {0}, PlayingId: {1}", "Play_logo_tencent", _currentPlayingId));
		}

		private void StopAudio()
		{
			if (WrappersManagerImpl.IsPatched(871))
			{
				WrappersManagerImpl.GetPatch(871).__Gen_Wrap_4(this);
			}
			else if (_currentPlayingId != 0 && AkSoundEngine.IsInitialized())
			{
				AkSoundEngine.StopPlayingID(_currentPlayingId);
				_currentPlayingId = 0u;
				UnityEngine.Debug.Log("[SplashUI] Stop audio playback");
			}
		}

		private void LoadSoundBank()
		{
			if (WrappersManagerImpl.IsPatched(872))
			{
				WrappersManagerImpl.GetPatch(872).__Gen_Wrap_4(this);
			}
			else if (!_bankLoaded && AkSoundEngine.IsInitialized())
			{
				LoadFilePackageIfExists();
				AKRESULT aKRESULT = AkSoundEngine.LoadBank("init_audio", out var _);
				if (aKRESULT == AKRESULT.AK_Success || aKRESULT == AKRESULT.AK_BankAlreadyLoaded)
				{
					_bankLoaded = true;
					UnityEngine.Debug.Log("[SplashUI] Sound Bank loaded: init_audio");
				}
				else
				{
					UnityEngine.Debug.LogWarning(string.Format("[SplashUI] Sound Bank load failed: {0}, Result: {1}", "init_audio", aKRESULT));
				}
			}
		}

		private void UnloadSoundBank()
		{
			if (WrappersManagerImpl.IsPatched(891))
			{
				WrappersManagerImpl.GetPatch(891).__Gen_Wrap_4(this);
			}
			else if (_bankLoaded && AkSoundEngine.IsInitialized())
			{
				AkSoundEngine.UnloadBank("init_audio", IntPtr.Zero);
				_bankLoaded = false;
				UnityEngine.Debug.Log("[SplashUI] Sound Bank unloaded: init_audio");
			}
		}

		private void CleanupAudio()
		{
			if (WrappersManagerImpl.IsPatched(887))
			{
				WrappersManagerImpl.GetPatch(887).__Gen_Wrap_4(this);
				return;
			}
			StopAudio();
			UnloadFilePackage();
		}

		private void LoadFilePackageIfExists()
		{
			if (WrappersManagerImpl.IsPatched(873))
			{
				WrappersManagerImpl.GetPatch(873).__Gen_Wrap_4(this);
			}
			else
			{
				if (_filePackageId != 0)
				{
					return;
				}
				string text = "init_audio.pck";
				string text2 = Path.Combine(AkBasePathGetter.DefaultBasePath, AkBasePathGetter.GetPlatformName(), text);
				if (!PatchPathLayout.FileExists(text2))
				{
					UnityEngine.Debug.LogWarning("[SplashUI] File Package not found, skip loading: " + text2);
					return;
				}
				AKRESULT aKRESULT = AkSoundEngine.LoadFilePackage(text, out var out_uPackageID);
				if (aKRESULT == AKRESULT.AK_Success)
				{
					_filePackageId = out_uPackageID;
					UnityEngine.Debug.Log($"[SplashUI] File Package loaded: {text} (ID: {out_uPackageID})");
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[SplashUI] LoadFilePackage failed: {text}, Result: {aKRESULT}");
				}
			}
		}

		private void UnloadFilePackage()
		{
			if (WrappersManagerImpl.IsPatched(885))
			{
				WrappersManagerImpl.GetPatch(885).__Gen_Wrap_4(this);
			}
			else
			{
				if (_filePackageId == 0)
				{
					return;
				}
				uint filePackageId = _filePackageId;
				_filePackageId = 0u;
				if (AkSoundEngine.IsInitialized())
				{
					AKRESULT aKRESULT = AkSoundEngine.UnloadFilePackage(filePackageId);
					if (aKRESULT != AKRESULT.AK_Success)
					{
						UnityEngine.Debug.LogWarning($"[SplashUI] UnloadFilePackage failed: ID={filePackageId}, Result: {aKRESULT}");
					}
				}
			}
		}

		private void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(886))
			{
				WrappersManagerImpl.GetPatch(886).__Gen_Wrap_4(this);
				return;
			}
			CleanupAudio();
			if (movieController != null)
			{
				movieController.Stop();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(892))
			{
				WrappersManagerImpl.GetPatch(892).__Gen_Wrap_4(this);
			}
			else
			{
				Cleanup();
			}
		}
	}
}
