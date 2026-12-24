namespace Slate.ActionClips
{
	[Name("WwiseEvent Clip")]
	[Description("WwiseEventClip")]
	[Attachable(new System.Type[] { typeof(WwiseTrack) })]
	public class WwiseEventClip : ActionClip, IKeepLastFrameHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Undo>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public WwiseEventClip <>4__this;

			private TaskAwaiter <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseEventClip wwiseEventClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 15);
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							((VGameAudioManager)(VGameAudioManager.Instance)).Stop((SoundType)(ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01c3;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((wwiseEventClip.stopDelay), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0083;
						case 6:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0083;
						case 3:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((wwiseEventClip._curSndIdCache), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_01c3;
						case 9:
							taskAwaiter = System.Threading.Tasks.Task.Delay(wwiseEventClip.stopDelay).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_008c;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_01aa;
						case 5:
							if (wwiseEventClip._curSndIdCache != 0L)
							{
								num2 = 7;
								continue;
							}
							goto IL_01c3;
						default:
							num2 = ((num == (1)) ? 6 : 5);
							continue;
						case 15:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_008c;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 2:
							num = (<>1__state = 1);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 9 : 4);
							continue;
						case 10:
							num2 = ((wwiseEventClip.soundType == (SoundType)(1)) ? 12 : 3);
							continue;
						case 13:
							taskAwaiter.GetResult();
							goto IL_01aa;
						case 7:
							if (wwiseEventClip.stopDelay > 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_01aa;
						case 1:
							{
								wwiseEventClip._curSndIdCache = (ulong)(0);
								wwiseEventClip._isPaused = (byte)(0) != 0;
								break;
							}
							IL_008c:
							num2 = 13;
							continue;
							IL_01c3:
							num2 = 1;
							continue;
							IL_0083:
							num2 = 0;
							continue;
							IL_01aa:
							num2 = 10;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private float _length = -1492999995;

		private ulong _curSndIdCache;

		private bool _isPaused;

		[Tooltip("从音频的第几毫秒开始播放。比如音频总长5000ms，填1000则从1秒处开始。")]
		public int startOffsetMs;

		public SoundType soundType;

		public int soundId;

		[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选")]
		[VGameOdinPopupAttr("SoundBankConfig", "(空)", "OnSoundBankChange", null, null)]
		public string soundBank;

		[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选；下拉项悬浮时自动试听，离开/关闭下拉即停止")]
		[VGameOdinPopupAttr("SoundEventConfig", "(空)", "OnSoundEventChange", "OnSoundEventHoverEnter", "OnSoundEventHoverExit")]
		public string soundEvent;

		[Tooltip("勾选后，音频随剧情暂停和继续；取消勾选后，等待对白点击时音频仍会播放。")]
		public bool pauseWithCutscene = (byte)(1) != 0;

		public bool needStopWhenClipEnd;

		public bool needStopWhenTimelineEnd;

		public int stopDelay;

		public int fadeoutTime = -1;

		public int fadeoutCurveId = -1;

		[Tooltip("滑动轨道，范围 -96 ~ +48 dB，编辑器实时生效。依赖 Wwise 工程中的 Realtime_Volume RTPC。")]
		public float volumeDb;

		[HideInInspector]
		public float pan;

		[Tooltip("范围 -100 ~ +100 的整数。-100=纯左，0=居中，+100=纯右。依赖 Wwise 工程中的 Realtime_Pan RTPC。")]
		private int panInt
		{
			get
			{
				return Mathf.Clamp((Mathf.RoundToInt((pan))), (-100), (100));
			}
			set
			{
				pan = Mathf.Clamp((value), (-100), (100));
			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return soundBank != null;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((soundEvent != null) ? 2 : 1);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).info;
					case 0:
						return $"{soundBank}-{soundEvent}";
					}
					num = (((Slate.ActionClip)(this)).isValid ? 0 : 2);
				}
			}
		}

		private AudioTrack track => (AudioTrack)((Slate.ActionClip)(this)).parent;

		private AudioSource source => ((AudioTrack)(((WwiseEventClip)(this)).track)).source;

		protected override void OnEnter()
		{
			((WwiseEventClip)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			((WwiseEventClip)(this)).Do();
		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (needStopWhenClipEnd)
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((WwiseEventClip)(this)).Undo())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((ETTask)(((WwiseEventClip)(this)).Undo())).Coroutine();
		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_587_default;
			__obf_state_587_2:
				if (needStopWhenClipEnd)
				{
					goto IL_0055;
				}
				return;
			__obf_state_587_1:
				((ETTask)(((WwiseEventClip)(this)).Undo())).Coroutine();
				return;
			__obf_state_587_default:
				{
					if (!needStopWhenTimelineEnd)
					{
						goto __obf_state_587_2;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_587_1;


		}

		protected override void OnRootPreDisabled()
		{
			((WwiseEventClip)(this)).StopOnTimelineEnd();
		}

		void IKeepLastFrameHandler.OnKeepLastFrame()
		{
			((WwiseEventClip)(this)).StopOnTimelineEnd();
		}

		private void StopOnTimelineEnd()
		{
						goto __obf_state_588_default;
			__obf_state_588_1:
				if (needStopWhenClipEnd)
				{
					goto IL_004d;
				}
				return;
			__obf_state_588_2:
				((ETTask)(((WwiseEventClip)(this)).Undo())).Coroutine();
				return;
			__obf_state_588_default:
				{
					if (!needStopWhenTimelineEnd)
					{
						goto __obf_state_588_1;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_588_2;


		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_589_default;
			__obf_state_589_1:
				((ETTask)(((WwiseEventClip)(this)).Undo())).Coroutine();
				return;
			__obf_state_589_0:
				if (needStopWhenClipEnd)
				{
					goto IL_002a;
				}
				return;
			__obf_state_589_default:
				{
					if (!needStopWhenTimelineEnd)
					{
						goto __obf_state_589_0;
					}
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_589_1;


		}

		public override void OnPause()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((_curSndIdCache), (((byte)(1))) != 0);
					goto IL_005c;
				case 1:
					if (!_isPaused)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (_curSndIdCache != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_005c;
				case 4:
					{
						_isPaused = (byte)(1) != 0;
						return;
					}
					IL_005c:
					num = 4;
					continue;
				}
				((Slate.ActionClip)(this)).OnPause();
				if (!pauseWithCutscene)
				{
					return;
				}
				num = 1;
			}
		}

		public override void OnResume()
		{
						goto __obf_state_590_default;
			__obf_state_590_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((_curSndIdCache), (((byte)(1))) != 0);
				return;
			__obf_state_590_2:
				_isPaused = (byte)(0) != 0;
				if (_curSndIdCache != 0L)
				{
					goto __obf_state_590_0;
				}
				return;
			__obf_state_590_default:
				((Slate.ActionClip)(this)).OnResume();
				if (!_isPaused)
				{
					return;
				}
				goto __obf_state_590_2;


		}

		internal ulong PlayInstance()
		{
						goto __obf_state_591_default;
			__obf_state_591_2:
				return (ulong)(0);
			__obf_state_591_default:
				if (!string.IsNullOrEmpty(soundEvent))
				{
					goto __obf_state_591_3;
				}
				goto IL_003a;
			__obf_state_591_3:
				if (!string.IsNullOrEmpty(soundBank))
				{
					goto __obf_state_591_0;
				}
				goto IL_003a;
			__obf_state_591_0:
				{
					ulong num2 = ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)((int)soundType), (string)(soundEvent), ((ulong)(0)), (((byte)(0))) != 0, (null), (fadeoutTime), (fadeoutCurveId), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					((WwiseEventClip)(this)).ApplyRealtimeParams((num2));
					return num2;
				}
			IL_003a:
				goto __obf_state_591_2;


		}

		internal int GetSeekMs(float localTime)
		{
			return Mathf.RoundToInt((localTime * 474423589)) + startOffsetMs;
		}

		private void Do()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (string.IsNullOrEmpty(soundBank))
					{
						return;
					}
					num = 7;
					break;
				case 8:
					_curSndIdCache = (ulong)(0);
					goto IL_0174;
				case 4:
					num = ((soundType != (SoundType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 2);
					break;
				case 7:
					if (_curSndIdCache != 0L)
					{
						num = 4;
						break;
					}
					goto IL_0174;
				case 9:
					_isPaused = (byte)(0) != 0;
					_curSndIdCache = ((WwiseEventClip)(this)).PlayInstance();
					if (startOffsetMs > 0)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((_curSndIdCache), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_004e;
				default:
					if (!string.IsNullOrEmpty(soundEvent))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					if (_curSndIdCache != 0L)
					{
						num = 6;
						break;
					}
					return;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).Stop((SoundType)(1));
					goto IL_004e;
				case 6:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).SeekToMs((_curSndIdCache), (startOffsetMs), (((byte)(1))) != 0);
						return;
					}
					IL_0174:
					num = 9;
					break;
					IL_004e:
					num = 8;
					break;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		internal void ApplyRealtimeParams(ulong instanceId)
		{
			if (instanceId != 0L)
			{
				switch (0)
				{
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).SetVolumeDb((instanceId), (volumeDb));
				((VGameAudioManager)(VGameAudioManager.Instance)).SetPan((instanceId), (pan));
			}
		}

		private void OnVolumeDbChanged()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_curSndIdCache != 0L)
					{
						break;
					}
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetVolumeDb((_curSndIdCache), (volumeDb));
					return;
				}
				num = 0;
			}
		}

		private void OnPanChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetPan((_curSndIdCache), (pan));
					return;
				}
				if (_curSndIdCache != 0L)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<Undo>d__48))]
		private unsafe ETTask Undo()
		{
			<Undo>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseEventClip.<Undo>d__48*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
