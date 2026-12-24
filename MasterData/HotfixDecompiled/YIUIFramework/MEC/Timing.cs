namespace MEC
{
	public class Timing : MonoBehaviour
	{
		private struct ProcessIndex : IEquatable<ProcessIndex>
		{
			public Segment seg;

			public int i;

			[IDTag(0)]
			public bool Equals(ProcessIndex other)
			{
				if (WrappersManagerImpl.IsPatched(499))
				{
					return WrappersManagerImpl.GetPatch(499).__Gen_Wrap_161(ref this, other);
				}
				if (seg == other.seg)
				{
					return i == other.i;
				}
				return false;
			}

			[IDTag(1)]
			public override bool Equals(object other)
			{
				if (WrappersManagerImpl.IsPatched(500))
				{
					return WrappersManagerImpl.GetPatch(500).__Gen_Wrap_162(ref this, other);
				}
				if (other is ProcessIndex)
				{
					return Equals((ProcessIndex)other);
				}
				return false;
			}

			public static bool operator ==(ProcessIndex a, ProcessIndex b)
			{
				if (WrappersManagerImpl.IsPatched(501))
				{
					return WrappersManagerImpl.GetPatch(501).__Gen_Wrap_163(a, b);
				}
				if (a.seg == b.seg)
				{
					return a.i == b.i;
				}
				return false;
			}

			public static bool operator !=(ProcessIndex a, ProcessIndex b)
			{
				if (WrappersManagerImpl.IsPatched(502))
				{
					return WrappersManagerImpl.GetPatch(502).__Gen_Wrap_163(a, b);
				}
				if (a.seg == b.seg)
				{
					return a.i != b.i;
				}
				return true;
			}

			public override int GetHashCode()
			{
				if (WrappersManagerImpl.IsPatched(503))
				{
					return WrappersManagerImpl.GetPatch(503).__Gen_Wrap_164(ref this);
				}
				return (int)(seg - 4) * 306783378 + i;
			}

			public bool <>iFixBaseProxy_Equals(object P0)
			{
				return base.Equals(P0);
			}

			public int <>iFixBaseProxy_GetHashCode()
			{
				return base.GetHashCode();
			}
		}

		[CompilerGenerated]
		private sealed class <_CallContinuously>d__330 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			public float period;

			public GameObject gObject;

			public Action action;

			float IEnumerator<float>.Current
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
			public <_CallContinuously>d__330(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					break;
				case 1:
					<>1__state = -1;
					if ((object)gObject == null || (gObject != null && gObject.activeInHierarchy))
					{
						action();
					}
					break;
				}
				if ((object)gObject == null || gObject != null)
				{
					<>2__current = timing.WaitForSecondsOnInstance(period);
					<>1__state = 1;
					return true;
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

		[CompilerGenerated]
		private sealed class <_DelayedCall>d__308 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			public float delay;

			public GameObject cancelWith;

			public Action action;

			float IEnumerator<float>.Current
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
			public <_DelayedCall>d__308(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = timing.WaitForSecondsOnInstance(delay);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if ((object)cancelWith == null || cancelWith != null)
					{
						action();
					}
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
		private sealed class <_EOFPump>d__129 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public Timing <>4__this;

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
			public <_EOFPump>d__129(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					break;
				case 1:
				{
					<>1__state = -1;
					if (OnPreExecute != null)
					{
						OnPreExecute();
					}
					ProcessIndex key = new ProcessIndex
					{
						seg = Segment.EndOfFrame
					};
					timing._EOFPumpRan = true;
					if (timing.UpdateTimeValues(key.seg))
					{
						timing._lastEndOfFrameProcessSlot = timing._nextEndOfFrameProcessSlot;
					}
					key.i = 0;
					while (key.i < timing._lastEndOfFrameProcessSlot)
					{
						try
						{
							if (!timing.EndOfFramePaused[key.i] && !timing.EndOfFrameHeld[key.i] && timing.EndOfFrameProcesses[key.i] != null && !(timing.localTime < timing.EndOfFrameProcesses[key.i].Current))
							{
								timing.currentCoroutine = timing._indexToHandle[key];
								if (timing.ProfilerDebugAmount != DebugInfoType.None)
								{
									timing._indexToHandle.ContainsKey(key);
								}
								if (!timing.EndOfFrameProcesses[key.i].MoveNext())
								{
									if (timing._indexToHandle.ContainsKey(key))
									{
										timing.KillCoroutinesOnInstance(timing._indexToHandle[key]);
									}
								}
								else if (timing.EndOfFrameProcesses[key.i] != null && float.IsNaN(timing.EndOfFrameProcesses[key.i].Current))
								{
									if (ReplacementFunction != null)
									{
										timing.EndOfFrameProcesses[key.i] = ReplacementFunction(timing.EndOfFrameProcesses[key.i], timing._indexToHandle[key]);
										ReplacementFunction = null;
									}
									key.i--;
								}
								_ = timing.ProfilerDebugAmount;
							}
						}
						catch (Exception ex)
						{
							UnityEngine.Debug.LogException(ex);
							if (ex is MissingReferenceException)
							{
								UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.EndOfFrame);");
							}
						}
						key.i++;
					}
					break;
				}
				}
				if (timing._nextEndOfFrameProcessSlot > 0)
				{
					<>2__current = EofWaitObject;
					<>1__state = 1;
					return true;
				}
				timing.currentCoroutine = default;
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
		private sealed class <_EOFPumpWatcher>d__128 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			float IEnumerator<float>.Current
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
			public <_EOFPumpWatcher>d__128(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					break;
				case 1:
					<>1__state = -1;
					break;
				}
				if (timing._nextEndOfFrameProcessSlot > 0)
				{
					if (!timing._EOFPumpRan)
					{
						((MonoBehaviour)timing).StartCoroutine(timing._EOFPump());
					}
					timing._EOFPumpRan = false;
					<>2__current = float.NegativeInfinity;
					<>1__state = 1;
					return true;
				}
				timing._EOFPumpRan = false;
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
		private sealed class <_InjectDelay>d__283 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			public float waitTime;

			public IEnumerator<float> proc;

			float IEnumerator<float>.Current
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
			public <_InjectDelay>d__283(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = timing.WaitForSecondsOnInstance(waitTime);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					_tmpRef = proc;
					ReplacementFunction = ReturnTmpRefForRepFunc;
					<>2__current = float.NaN;
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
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
		private sealed class <_StartWhenDone>d__270 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			public CoroutineHandle handle;

			public IEnumerator<float> proc;

			float IEnumerator<float>.Current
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
			public <_StartWhenDone>d__270(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || (uint)(num - 1) <= 1u)
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timing timing = <>4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
						<>1__state = -1;
						if (!timing._waitingTriggers.ContainsKey(handle))
						{
							return false;
						}
						<>1__state = -3;
						if (proc.Current > timing.localTime)
						{
							<>2__current = proc.Current;
							<>1__state = 1;
							return true;
						}
						break;
					case 1:
						<>1__state = -3;
						break;
					case 2:
						<>1__state = -3;
						break;
					}
					if (proc.MoveNext())
					{
						<>2__current = proc.Current;
						<>1__state = 2;
						return true;
					}
					<>m__Finally1();
					return false;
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

			private void <>m__Finally1()
			{
				<>1__state = -1;
				<>4__this.CloseWaitingProcess(handle);
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <_StartWhenDone>d__275 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public AsyncOperation operation;

			public IEnumerator<float> pausedProc;

			float IEnumerator<float>.Current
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
			public <_StartWhenDone>d__275(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					goto IL_003f;
				case 1:
					<>1__state = -1;
					goto IL_003f;
				case 2:
					{
						<>1__state = -1;
						return false;
					}
					IL_003f:
					if (!operation.isDone)
					{
						<>2__current = float.NegativeInfinity;
						<>1__state = 1;
						return true;
					}
					_tmpRef = pausedProc;
					ReplacementFunction = ReturnTmpRefForRepFunc;
					<>2__current = float.NaN;
					<>1__state = 2;
					return true;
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
		private sealed class <_StartWhenDone>d__277 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CustomYieldInstruction operation;

			public IEnumerator<float> pausedProc;

			float IEnumerator<float>.Current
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
			public <_StartWhenDone>d__277(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					goto IL_003f;
				case 1:
					<>1__state = -1;
					goto IL_003f;
				case 2:
					{
						<>1__state = -1;
						return false;
					}
					IL_003f:
					if (operation.keepWaiting)
					{
						<>2__current = float.NegativeInfinity;
						<>1__state = 1;
						return true;
					}
					_tmpRef = pausedProc;
					ReplacementFunction = ReturnTmpRefForRepFunc;
					<>2__current = float.NaN;
					<>1__state = 2;
					return true;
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
		private sealed class <_StartWhenDone>d__282 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Func<bool> evaluatorFunc;

			public bool continueOn;

			public IEnumerator<float> pausedProc;

			float IEnumerator<float>.Current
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
			public <_StartWhenDone>d__282(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					goto IL_003f;
				case 1:
					<>1__state = -1;
					goto IL_003f;
				case 2:
					{
						<>1__state = -1;
						return false;
					}
					IL_003f:
					if (evaluatorFunc() == continueOn)
					{
						<>2__current = float.NegativeInfinity;
						<>1__state = 1;
						return true;
					}
					_tmpRef = pausedProc;
					ReplacementFunction = ReturnTmpRefForRepFunc;
					<>2__current = float.NaN;
					<>1__state = 2;
					return true;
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
		private sealed class <_WatchCall>d__329 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Timing <>4__this;

			public float timeframe;

			public CoroutineHandle handle;

			public Action onDone;

			public GameObject gObject;

			float IEnumerator<float>.Current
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
			public <_WatchCall>d__329(int <>1__state)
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
				Timing timing = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = timing.WaitForSecondsOnInstance(timeframe);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					timing.KillCoroutinesOnInstance(handle);
					if (onDone != null && ((object)gObject == null || gObject != null))
					{
						onDone();
					}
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

		[Tooltip("How quickly the SlowUpdate segment ticks.")]
		public float TimeBetweenSlowUpdateCalls = 1f / 7f;

		[Tooltip("How much data should be sent to the profiler window when it's open.")]
		public DebugInfoType ProfilerDebugAmount;

		[Tooltip("When using manual timeframe, should it run automatically after the update loop or only when TriggerManualTimframeUpdate is called.")]
		public bool AutoTriggerManualTimeframe = true;

		[Tooltip("A count of the number of Update coroutines that are currently running.")]
		[Space(12f)]
		public int UpdateCoroutines;

		[Tooltip("A count of the number of LateUpdate coroutines that are currently running.")]
		public int LateUpdateCoroutines;

		[Tooltip("A count of the number of SlowUpdate coroutines that are currently running.")]
		public int SlowUpdateCoroutines;

		[Tooltip("A count of the number of RealtimeUpdate coroutines that are currently running.")]
		public int RealtimeUpdateCoroutines;

		[Tooltip("A count of the number of FixedUpdate coroutines that are currently running.")]
		public int FixedUpdateCoroutines;

		[Tooltip("A count of the number of FixedUpdate coroutines that are currently running.")]
		public int LateFixedUpdateCoroutines;

		[Tooltip("A count of the number of EndOfFrame coroutines that are currently running.")]
		public int EndOfFrameCoroutines;

		[Tooltip("A count of the number of ManualTimeframe coroutines that are currently running.")]
		public int ManualTimeframeCoroutines;

		[NonSerialized]
		public float localTime;

		[NonSerialized]
		public float deltaTime;

		public Func<float, float> SetManualTimeframeTime;

		public static Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>> ReplacementFunction;

		public const float WaitForOneFrame = float.NegativeInfinity;

		private static object _tmpRef;

		private static int _tmpInt;

		private static bool _tmpBool;

		private static Segment _tmpSegment;

		private static CoroutineHandle _tmpHandle;

		private int _currentUpdateFrame;

		private int _currentLateUpdateFrame;

		private int _currentSlowUpdateFrame;

		private int _currentRealtimeUpdateFrame;

		private int _currentEndOfFrameFrame;

		private int _nextUpdateProcessSlot;

		private int _nextLateUpdateProcessSlot;

		private int _nextFixedUpdateProcessSlot;

		private int _nextLateFixedUpdateProcessSlot;

		private int _nextSlowUpdateProcessSlot;

		private int _nextRealtimeUpdateProcessSlot;

		private int _nextEndOfFrameProcessSlot;

		private int _nextManualTimeframeProcessSlot;

		private int _lastUpdateProcessSlot;

		private int _lastLateUpdateProcessSlot;

		private int _lastFixedUpdateProcessSlot;

		private int _lastLateFixedUpdateProcessSlot;

		private int _lastSlowUpdateProcessSlot;

		private int _lastRealtimeUpdateProcessSlot;

		private int _lastEndOfFrameProcessSlot;

		private int _lastManualTimeframeProcessSlot;

		private float _lastUpdateTime;

		private float _lastLateUpdateTime;

		private float _lastFixedUpdateTime;

		private float _lastLateFixedUpdateTime;

		private float _lastSlowUpdateTime;

		private float _lastRealtimeUpdateTime;

		private float _lastEndOfFrameTime;

		private float _lastManualTimeframeTime;

		private float _lastSlowUpdateDeltaTime;

		private float _lastManualTimeframeDeltaTime;

		private ushort _framesSinceUpdate;

		private ushort _expansions = 1;

		[SerializeField]
		[HideInInspector]
		private byte _instanceID;

		private bool _EOFPumpRan;

		private bool _fixedUpdateRan;

		private static readonly Dictionary<CoroutineHandle, HashSet<CoroutineHandle>> Links = new Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>();

		private static readonly WaitForEndOfFrame EofWaitObject = new WaitForEndOfFrame();

		private readonly Dictionary<CoroutineHandle, HashSet<CoroutineHandle>> _waitingTriggers = new Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>();

		private readonly HashSet<CoroutineHandle> _allWaiting = new HashSet<CoroutineHandle>();

		private readonly Dictionary<CoroutineHandle, ProcessIndex> _handleToIndex = new Dictionary<CoroutineHandle, ProcessIndex>();

		private readonly Dictionary<ProcessIndex, CoroutineHandle> _indexToHandle = new Dictionary<ProcessIndex, CoroutineHandle>();

		private readonly Dictionary<CoroutineHandle, string> _processTags = new Dictionary<CoroutineHandle, string>();

		private readonly Dictionary<string, HashSet<CoroutineHandle>> _taggedProcesses = new Dictionary<string, HashSet<CoroutineHandle>>();

		private readonly Dictionary<CoroutineHandle, int> _processLayers = new Dictionary<CoroutineHandle, int>();

		private readonly Dictionary<int, HashSet<CoroutineHandle>> _layeredProcesses = new Dictionary<int, HashSet<CoroutineHandle>>();

		private IEnumerator<float>[] UpdateProcesses = new IEnumerator<float>[256];

		private IEnumerator<float>[] LateUpdateProcesses = new IEnumerator<float>[8];

		private IEnumerator<float>[] SlowUpdateProcesses = new IEnumerator<float>[64];

		private IEnumerator<float>[] RealtimeUpdateProcesses = new IEnumerator<float>[8];

		private IEnumerator<float>[] FixedUpdateProcesses = new IEnumerator<float>[64];

		private IEnumerator<float>[] LateFixedUpdateProcesses = new IEnumerator<float>[8];

		private IEnumerator<float>[] EndOfFrameProcesses = new IEnumerator<float>[8];

		private IEnumerator<float>[] ManualTimeframeProcesses = new IEnumerator<float>[8];

		private bool[] UpdatePaused = new bool[256];

		private bool[] LateUpdatePaused = new bool[8];

		private bool[] SlowUpdatePaused = new bool[64];

		private bool[] RealtimeUpdatePaused = new bool[8];

		private bool[] FixedUpdatePaused = new bool[64];

		private bool[] LateFixedUpdatePaused = new bool[8];

		private bool[] EndOfFramePaused = new bool[8];

		private bool[] ManualTimeframePaused = new bool[8];

		private bool[] UpdateHeld = new bool[256];

		private bool[] LateUpdateHeld = new bool[8];

		private bool[] SlowUpdateHeld = new bool[64];

		private bool[] RealtimeUpdateHeld = new bool[8];

		private bool[] FixedUpdateHeld = new bool[64];

		private bool[] LateFixedUpdateHeld = new bool[8];

		private bool[] EndOfFrameHeld = new bool[8];

		private bool[] ManualTimeframeHeld = new bool[8];

		private CoroutineHandle _eofWatcherHandle;

		private const ushort FramesUntilMaintenance = 64;

		private const int ProcessArrayChunkSize = 64;

		private const int InitialBufferSizeLarge = 256;

		private const int InitialBufferSizeMedium = 64;

		private const int InitialBufferSizeSmall = 8;

		private const float ASmallNumber = 2f / 4096f;

		private static Timing[] ActiveInstances = new Timing[16];

		private static Timing _instance;

		public static float LocalTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(75))
				{
					return WrappersManagerImpl.GetPatch(75).__Gen_Wrap_19();
				}
				return Instance.localTime;
			}
		}

		public static float DeltaTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(204))
				{
					return WrappersManagerImpl.GetPatch(204).__Gen_Wrap_19();
				}
				return Instance.deltaTime;
			}
		}

		public static Thread MainThread { get; private set; }

		public static CoroutineHandle CurrentCoroutine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(205))
				{
					return WrappersManagerImpl.GetPatch(205).__Gen_Wrap_40();
				}
				for (int i = 0; i < ActiveInstances.Length; i++)
				{
					if (ActiveInstances[i] != null && ActiveInstances[i].currentCoroutine.IsValid)
					{
						return ActiveInstances[i].currentCoroutine;
					}
				}
				return default;
			}
		}

		public CoroutineHandle currentCoroutine { get; private set; }

		public static Timing Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(76))
				{
					return WrappersManagerImpl.GetPatch(76).__Gen_Wrap_26();
				}
				if (_instance == null || !_instance.gameObject)
				{
					GameObject gameObject = GameObject.Find("Timing Controller");
					if (gameObject == null)
					{
						gameObject = new GameObject
						{
							name = "Timing Controller"
						};
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
					_instance = gameObject.GetComponent<Timing>() ?? gameObject.AddComponent<Timing>();
					_instance.InitializeInstanceID();
				}
				return _instance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(208))
				{
					WrappersManagerImpl.GetPatch(208).__Gen_Wrap_11(value);
				}
				else
				{
					_instance = value;
				}
			}
		}

		public static event Action OnPreExecute;

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(209))
			{
				WrappersManagerImpl.GetPatch(209).__Gen_Wrap_11(this);
			}
			else if (_instance == this)
			{
				_instance = null;
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(210))
			{
				WrappersManagerImpl.GetPatch(210).__Gen_Wrap_11(this);
				return;
			}
			if (MainThread == null)
			{
				MainThread = Thread.CurrentThread;
			}
			InitializeInstanceID();
			if (_nextEndOfFrameProcessSlot > 0)
			{
				RunCoroutineSingletonOnInstance(_EOFPumpWatcher(), "MEC_EOFPumpWatcher", SingletonBehavior.Abort);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(272))
			{
				WrappersManagerImpl.GetPatch(272).__Gen_Wrap_11(this);
			}
			else if (_instanceID < ActiveInstances.Length)
			{
				ActiveInstances[_instanceID] = null;
			}
		}

		private void InitializeInstanceID()
		{
			if (WrappersManagerImpl.IsPatched(77))
			{
				WrappersManagerImpl.GetPatch(77).__Gen_Wrap_11(this);
			}
			else
			{
				if (!(ActiveInstances[_instanceID] == null))
				{
					return;
				}
				if (_instanceID == 0)
				{
					_instanceID++;
				}
				while (_instanceID <= 16)
				{
					if (_instanceID == 16)
					{
						UnityEngine.Object.Destroy(gameObject);
						throw new OverflowException("You are only allowed 15 different contexts for MEC to run inside at one time.");
					}
					if (ActiveInstances[_instanceID] == null)
					{
						ActiveInstances[_instanceID] = this;
						break;
					}
					_instanceID++;
				}
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(273))
			{
				WrappersManagerImpl.GetPatch(273).__Gen_Wrap_11(this);
				return;
			}
			if (OnPreExecute != null)
			{
				OnPreExecute();
			}
			if (_fixedUpdateRan && _nextLateFixedUpdateProcessSlot > 0)
			{
				_fixedUpdateRan = false;
				ProcessIndex key = new ProcessIndex
				{
					seg = Segment.LateFixedUpdate
				};
				if (UpdateTimeValues(key.seg))
				{
					_lastLateFixedUpdateProcessSlot = _nextLateFixedUpdateProcessSlot;
				}
				key.i = 0;
				while (key.i < _lastLateFixedUpdateProcessSlot)
				{
					try
					{
						if (!LateFixedUpdatePaused[key.i] && !LateFixedUpdateHeld[key.i] && LateFixedUpdateProcesses[key.i] != null && !(localTime < LateFixedUpdateProcesses[key.i].Current))
						{
							currentCoroutine = _indexToHandle[key];
							if (ProfilerDebugAmount != DebugInfoType.None)
							{
								_indexToHandle.ContainsKey(key);
							}
							if (!LateFixedUpdateProcesses[key.i].MoveNext())
							{
								if (_indexToHandle.ContainsKey(key))
								{
									KillCoroutinesOnInstance(_indexToHandle[key]);
								}
							}
							else if (LateFixedUpdateProcesses[key.i] != null && float.IsNaN(LateFixedUpdateProcesses[key.i].Current))
							{
								if (ReplacementFunction != null)
								{
									LateFixedUpdateProcesses[key.i] = ReplacementFunction(LateFixedUpdateProcesses[key.i], _indexToHandle[key]);
									ReplacementFunction = null;
								}
								key.i--;
							}
							_ = ProfilerDebugAmount;
						}
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogException(ex);
						if (ex is MissingReferenceException)
						{
							UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.LateFixedUpdate);");
						}
					}
					key.i++;
				}
			}
			if (_lastSlowUpdateTime + TimeBetweenSlowUpdateCalls < Time.realtimeSinceStartup && _nextSlowUpdateProcessSlot > 0)
			{
				ProcessIndex key2 = new ProcessIndex
				{
					seg = Segment.SlowUpdate
				};
				if (UpdateTimeValues(key2.seg))
				{
					_lastSlowUpdateProcessSlot = _nextSlowUpdateProcessSlot;
				}
				key2.i = 0;
				while (key2.i < _lastSlowUpdateProcessSlot)
				{
					try
					{
						if (!SlowUpdatePaused[key2.i] && !SlowUpdateHeld[key2.i] && SlowUpdateProcesses[key2.i] != null && !(localTime < SlowUpdateProcesses[key2.i].Current))
						{
							currentCoroutine = _indexToHandle[key2];
							if (ProfilerDebugAmount != DebugInfoType.None)
							{
								_indexToHandle.ContainsKey(key2);
							}
							if (!SlowUpdateProcesses[key2.i].MoveNext())
							{
								if (_indexToHandle.ContainsKey(key2))
								{
									KillCoroutinesOnInstance(_indexToHandle[key2]);
								}
							}
							else if (SlowUpdateProcesses[key2.i] != null && float.IsNaN(SlowUpdateProcesses[key2.i].Current))
							{
								if (ReplacementFunction != null)
								{
									SlowUpdateProcesses[key2.i] = ReplacementFunction(SlowUpdateProcesses[key2.i], _indexToHandle[key2]);
									ReplacementFunction = null;
								}
								key2.i--;
							}
							_ = ProfilerDebugAmount;
						}
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.LogException(ex2);
						if (ex2 is MissingReferenceException)
						{
							UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.SlowUpdate);");
						}
					}
					key2.i++;
				}
			}
			if (_nextRealtimeUpdateProcessSlot > 0)
			{
				ProcessIndex key3 = new ProcessIndex
				{
					seg = Segment.RealtimeUpdate
				};
				if (UpdateTimeValues(key3.seg))
				{
					_lastRealtimeUpdateProcessSlot = _nextRealtimeUpdateProcessSlot;
				}
				key3.i = 0;
				while (key3.i < _lastRealtimeUpdateProcessSlot)
				{
					try
					{
						if (!RealtimeUpdatePaused[key3.i] && !RealtimeUpdateHeld[key3.i] && RealtimeUpdateProcesses[key3.i] != null && !(localTime < RealtimeUpdateProcesses[key3.i].Current))
						{
							currentCoroutine = _indexToHandle[key3];
							if (ProfilerDebugAmount != DebugInfoType.None)
							{
								_indexToHandle.ContainsKey(key3);
							}
							if (!RealtimeUpdateProcesses[key3.i].MoveNext())
							{
								if (_indexToHandle.ContainsKey(key3))
								{
									KillCoroutinesOnInstance(_indexToHandle[key3]);
								}
							}
							else if (RealtimeUpdateProcesses[key3.i] != null && float.IsNaN(RealtimeUpdateProcesses[key3.i].Current))
							{
								if (ReplacementFunction != null)
								{
									RealtimeUpdateProcesses[key3.i] = ReplacementFunction(RealtimeUpdateProcesses[key3.i], _indexToHandle[key3]);
									ReplacementFunction = null;
								}
								key3.i--;
							}
							_ = ProfilerDebugAmount;
						}
					}
					catch (Exception ex3)
					{
						UnityEngine.Debug.LogException(ex3);
						if (ex3 is MissingReferenceException)
						{
							UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.RealtimeUpdate);");
						}
					}
					key3.i++;
				}
			}
			if (_nextUpdateProcessSlot > 0)
			{
				ProcessIndex key4 = new ProcessIndex
				{
					seg = Segment.Update
				};
				if (UpdateTimeValues(key4.seg))
				{
					_lastUpdateProcessSlot = _nextUpdateProcessSlot;
				}
				key4.i = 0;
				while (key4.i < _lastUpdateProcessSlot)
				{
					try
					{
						if (!UpdatePaused[key4.i] && !UpdateHeld[key4.i] && UpdateProcesses[key4.i] != null && !(localTime < UpdateProcesses[key4.i].Current))
						{
							currentCoroutine = _indexToHandle[key4];
							if (ProfilerDebugAmount != DebugInfoType.None)
							{
								_indexToHandle.ContainsKey(key4);
							}
							if (!UpdateProcesses[key4.i].MoveNext())
							{
								if (_indexToHandle.ContainsKey(key4))
								{
									KillCoroutinesOnInstance(_indexToHandle[key4]);
								}
							}
							else if (UpdateProcesses[key4.i] != null && float.IsNaN(UpdateProcesses[key4.i].Current))
							{
								if (ReplacementFunction != null)
								{
									UpdateProcesses[key4.i] = ReplacementFunction(UpdateProcesses[key4.i], _indexToHandle[key4]);
									ReplacementFunction = null;
								}
								key4.i--;
							}
							_ = ProfilerDebugAmount;
						}
					}
					catch (Exception ex4)
					{
						UnityEngine.Debug.LogException(ex4);
						if (ex4 is MissingReferenceException)
						{
							UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.Update);");
						}
					}
					key4.i++;
				}
			}
			if (AutoTriggerManualTimeframe)
			{
				TriggerManualTimeframeUpdate();
			}
			else if (++_framesSinceUpdate > 64)
			{
				_framesSinceUpdate = 0;
				_ = ProfilerDebugAmount;
				RemoveUnused();
				_ = ProfilerDebugAmount;
			}
			currentCoroutine = default;
		}

		private void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(276))
			{
				WrappersManagerImpl.GetPatch(276).__Gen_Wrap_11(this);
				return;
			}
			if (OnPreExecute != null)
			{
				OnPreExecute();
			}
			_fixedUpdateRan = true;
			if (_nextFixedUpdateProcessSlot <= 0)
			{
				return;
			}
			ProcessIndex key = new ProcessIndex
			{
				seg = Segment.FixedUpdate
			};
			if (UpdateTimeValues(key.seg))
			{
				_lastFixedUpdateProcessSlot = _nextFixedUpdateProcessSlot;
			}
			key.i = 0;
			while (key.i < _lastFixedUpdateProcessSlot)
			{
				try
				{
					if (!FixedUpdatePaused[key.i] && !FixedUpdateHeld[key.i] && FixedUpdateProcesses[key.i] != null && !(localTime < FixedUpdateProcesses[key.i].Current))
					{
						currentCoroutine = _indexToHandle[key];
						if (ProfilerDebugAmount != DebugInfoType.None)
						{
							_indexToHandle.ContainsKey(key);
						}
						if (!FixedUpdateProcesses[key.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(key))
							{
								KillCoroutinesOnInstance(_indexToHandle[key]);
							}
						}
						else if (FixedUpdateProcesses[key.i] != null && float.IsNaN(FixedUpdateProcesses[key.i].Current))
						{
							if (ReplacementFunction != null)
							{
								FixedUpdateProcesses[key.i] = ReplacementFunction(FixedUpdateProcesses[key.i], _indexToHandle[key]);
								ReplacementFunction = null;
							}
							key.i--;
						}
						_ = ProfilerDebugAmount;
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException(ex);
					if (ex is MissingReferenceException)
					{
						UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.FixedUpdate);");
					}
				}
				key.i++;
			}
			currentCoroutine = default;
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(277))
			{
				WrappersManagerImpl.GetPatch(277).__Gen_Wrap_11(this);
				return;
			}
			if (OnPreExecute != null)
			{
				OnPreExecute();
			}
			if (_nextLateUpdateProcessSlot <= 0)
			{
				return;
			}
			ProcessIndex key = new ProcessIndex
			{
				seg = Segment.LateUpdate
			};
			if (UpdateTimeValues(key.seg))
			{
				_lastLateUpdateProcessSlot = _nextLateUpdateProcessSlot;
			}
			key.i = 0;
			while (key.i < _lastLateUpdateProcessSlot)
			{
				try
				{
					if (!LateUpdatePaused[key.i] && !LateUpdateHeld[key.i] && LateUpdateProcesses[key.i] != null && !(localTime < LateUpdateProcesses[key.i].Current))
					{
						currentCoroutine = _indexToHandle[key];
						if (ProfilerDebugAmount != DebugInfoType.None)
						{
							_indexToHandle.ContainsKey(key);
						}
						if (!LateUpdateProcesses[key.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(key))
							{
								KillCoroutinesOnInstance(_indexToHandle[key]);
							}
						}
						else if (LateUpdateProcesses[key.i] != null && float.IsNaN(LateUpdateProcesses[key.i].Current))
						{
							if (ReplacementFunction != null)
							{
								LateUpdateProcesses[key.i] = ReplacementFunction(LateUpdateProcesses[key.i], _indexToHandle[key]);
								ReplacementFunction = null;
							}
							key.i--;
						}
						_ = ProfilerDebugAmount;
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException(ex);
					if (ex is MissingReferenceException)
					{
						UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.LateUpdate);");
					}
				}
				key.i++;
			}
			currentCoroutine = default;
		}

		public void TriggerManualTimeframeUpdate()
		{
			if (WrappersManagerImpl.IsPatched(274))
			{
				WrappersManagerImpl.GetPatch(274).__Gen_Wrap_11(this);
				return;
			}
			if (OnPreExecute != null)
			{
				OnPreExecute();
			}
			if (_nextManualTimeframeProcessSlot > 0)
			{
				ProcessIndex key = new ProcessIndex
				{
					seg = Segment.ManualTimeframe
				};
				if (UpdateTimeValues(key.seg))
				{
					_lastManualTimeframeProcessSlot = _nextManualTimeframeProcessSlot;
				}
				key.i = 0;
				while (key.i < _lastManualTimeframeProcessSlot)
				{
					try
					{
						if (!ManualTimeframePaused[key.i] && !ManualTimeframeHeld[key.i] && ManualTimeframeProcesses[key.i] != null && !(localTime < ManualTimeframeProcesses[key.i].Current))
						{
							currentCoroutine = _indexToHandle[key];
							if (ProfilerDebugAmount != DebugInfoType.None)
							{
								_indexToHandle.ContainsKey(key);
							}
							if (!ManualTimeframeProcesses[key.i].MoveNext())
							{
								if (_indexToHandle.ContainsKey(key))
								{
									KillCoroutinesOnInstance(_indexToHandle[key]);
								}
							}
							else if (ManualTimeframeProcesses[key.i] != null && float.IsNaN(ManualTimeframeProcesses[key.i].Current))
							{
								if (ReplacementFunction != null)
								{
									ManualTimeframeProcesses[key.i] = ReplacementFunction(ManualTimeframeProcesses[key.i], _indexToHandle[key]);
									ReplacementFunction = null;
								}
								key.i--;
							}
							_ = ProfilerDebugAmount;
						}
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogException(ex);
						if (ex is MissingReferenceException)
						{
							UnityEngine.Debug.LogError("This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.ManualTimeframe);");
						}
					}
					key.i++;
				}
			}
			if (++_framesSinceUpdate > 64)
			{
				_framesSinceUpdate = 0;
				_ = ProfilerDebugAmount;
				RemoveUnused();
				_ = ProfilerDebugAmount;
			}
			currentCoroutine = default;
		}

		[IteratorStateMachine(typeof(<_EOFPumpWatcher>d__128))]
		private IEnumerator<float> _EOFPumpWatcher()
		{
			if (WrappersManagerImpl.IsPatched(212))
			{
				return WrappersManagerImpl.GetPatch(212).__Gen_Wrap_52(this);
			}
			return new <_EOFPumpWatcher>d__128(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<_EOFPump>d__129))]
		private IEnumerator _EOFPump()
		{
			if (WrappersManagerImpl.IsPatched(216))
			{
				return WrappersManagerImpl.GetPatch(216).__Gen_Wrap_51(this);
			}
			return new <_EOFPump>d__129(0)
			{
				<>4__this = this
			};
		}

		private void RemoveUnused()
		{
			if (WrappersManagerImpl.IsPatched(275))
			{
				WrappersManagerImpl.GetPatch(275).__Gen_Wrap_11(this);
				return;
			}
			Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = _waitingTriggers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Count == 0)
				{
					_waitingTriggers.Remove(enumerator.Current.Key);
					enumerator = _waitingTriggers.GetEnumerator();
				}
				else if (_handleToIndex.ContainsKey(enumerator.Current.Key) && CoindexIsNull(_handleToIndex[enumerator.Current.Key]))
				{
					CloseWaitingProcess(enumerator.Current.Key);
					enumerator = _waitingTriggers.GetEnumerator();
				}
			}
			ProcessIndex key = default;
			ProcessIndex processIndex = default;
			key.seg = (processIndex.seg = Segment.Update);
			key.i = (processIndex.i = 0);
			while (key.i < _nextUpdateProcessSlot)
			{
				if (UpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						UpdateProcesses[processIndex.i] = UpdateProcesses[key.i];
						UpdatePaused[processIndex.i] = UpdatePaused[key.i];
						UpdateHeld[processIndex.i] = UpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextUpdateProcessSlot)
			{
				UpdateProcesses[key.i] = null;
				UpdatePaused[key.i] = false;
				UpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			UpdateCoroutines = (_nextUpdateProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.LateUpdate);
			key.i = (processIndex.i = 0);
			while (key.i < _nextLateUpdateProcessSlot)
			{
				if (LateUpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						LateUpdateProcesses[processIndex.i] = LateUpdateProcesses[key.i];
						LateUpdatePaused[processIndex.i] = LateUpdatePaused[key.i];
						LateUpdateHeld[processIndex.i] = LateUpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextLateUpdateProcessSlot)
			{
				LateUpdateProcesses[key.i] = null;
				LateUpdatePaused[key.i] = false;
				LateUpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			LateUpdateCoroutines = (_nextLateUpdateProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.SlowUpdate);
			key.i = (processIndex.i = 0);
			while (key.i < _nextSlowUpdateProcessSlot)
			{
				if (SlowUpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						SlowUpdateProcesses[processIndex.i] = SlowUpdateProcesses[key.i];
						SlowUpdatePaused[processIndex.i] = SlowUpdatePaused[key.i];
						SlowUpdateHeld[processIndex.i] = SlowUpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextSlowUpdateProcessSlot)
			{
				SlowUpdateProcesses[key.i] = null;
				SlowUpdatePaused[key.i] = false;
				SlowUpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			SlowUpdateCoroutines = (_nextSlowUpdateProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.RealtimeUpdate);
			key.i = (processIndex.i = 0);
			while (key.i < _nextRealtimeUpdateProcessSlot)
			{
				if (RealtimeUpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						RealtimeUpdateProcesses[processIndex.i] = RealtimeUpdateProcesses[key.i];
						RealtimeUpdatePaused[processIndex.i] = RealtimeUpdatePaused[key.i];
						RealtimeUpdateHeld[processIndex.i] = RealtimeUpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextRealtimeUpdateProcessSlot)
			{
				RealtimeUpdateProcesses[key.i] = null;
				RealtimeUpdatePaused[key.i] = false;
				RealtimeUpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			RealtimeUpdateCoroutines = (_nextRealtimeUpdateProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.EndOfFrame);
			key.i = (processIndex.i = 0);
			while (key.i < _nextEndOfFrameProcessSlot)
			{
				if (EndOfFrameProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						EndOfFrameProcesses[processIndex.i] = EndOfFrameProcesses[key.i];
						EndOfFramePaused[processIndex.i] = EndOfFramePaused[key.i];
						EndOfFrameHeld[processIndex.i] = EndOfFrameHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextEndOfFrameProcessSlot)
			{
				EndOfFrameProcesses[key.i] = null;
				EndOfFramePaused[key.i] = false;
				EndOfFrameHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			key.seg = (processIndex.seg = Segment.FixedUpdate);
			key.i = (processIndex.i = 0);
			while (key.i < _nextFixedUpdateProcessSlot)
			{
				if (FixedUpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						FixedUpdateProcesses[processIndex.i] = FixedUpdateProcesses[key.i];
						FixedUpdatePaused[processIndex.i] = FixedUpdatePaused[key.i];
						FixedUpdateHeld[processIndex.i] = FixedUpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextFixedUpdateProcessSlot)
			{
				FixedUpdateProcesses[key.i] = null;
				FixedUpdatePaused[key.i] = false;
				FixedUpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			FixedUpdateCoroutines = (_nextFixedUpdateProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.LateFixedUpdate);
			key.i = (processIndex.i = 0);
			while (key.i < _nextLateFixedUpdateProcessSlot)
			{
				if (LateFixedUpdateProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						LateFixedUpdateProcesses[processIndex.i] = LateFixedUpdateProcesses[key.i];
						LateFixedUpdatePaused[processIndex.i] = LateFixedUpdatePaused[key.i];
						LateFixedUpdateHeld[processIndex.i] = LateFixedUpdateHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextLateFixedUpdateProcessSlot)
			{
				LateFixedUpdateProcesses[key.i] = null;
				LateFixedUpdatePaused[key.i] = false;
				LateFixedUpdateHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			LateFixedUpdateCoroutines = (_nextLateFixedUpdateProcessSlot = processIndex.i);
			EndOfFrameCoroutines = (_nextEndOfFrameProcessSlot = processIndex.i);
			key.seg = (processIndex.seg = Segment.ManualTimeframe);
			key.i = (processIndex.i = 0);
			while (key.i < _nextManualTimeframeProcessSlot)
			{
				if (ManualTimeframeProcesses[key.i] != null)
				{
					if (key.i != processIndex.i)
					{
						ManualTimeframeProcesses[processIndex.i] = ManualTimeframeProcesses[key.i];
						ManualTimeframePaused[processIndex.i] = ManualTimeframePaused[key.i];
						ManualTimeframeHeld[processIndex.i] = ManualTimeframeHeld[key.i];
						if (_indexToHandle.ContainsKey(processIndex))
						{
							RemoveGraffiti(_indexToHandle[processIndex]);
							_handleToIndex.Remove(_indexToHandle[processIndex]);
							_indexToHandle.Remove(processIndex);
						}
						_handleToIndex[_indexToHandle[key]] = processIndex;
						_indexToHandle.Add(processIndex, _indexToHandle[key]);
						_indexToHandle.Remove(key);
					}
					processIndex.i++;
				}
				key.i++;
			}
			key.i = processIndex.i;
			while (key.i < _nextManualTimeframeProcessSlot)
			{
				ManualTimeframeProcesses[key.i] = null;
				ManualTimeframePaused[key.i] = false;
				ManualTimeframeHeld[key.i] = false;
				if (_indexToHandle.ContainsKey(key))
				{
					RemoveGraffiti(_indexToHandle[key]);
					_handleToIndex.Remove(_indexToHandle[key]);
					_indexToHandle.Remove(key);
				}
				key.i++;
			}
			ManualTimeframeCoroutines = (_nextManualTimeframeProcessSlot = processIndex.i);
		}

		[IDTag(0)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine)
		{
			if (WrappersManagerImpl.IsPatched(278))
			{
				return WrappersManagerImpl.GetPatch(278).__Gen_Wrap_65(coroutine);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(1)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(279))
			{
				return WrappersManagerImpl.GetPatch(279).__Gen_Wrap_66(coroutine, gameObj);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(2)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, int layer)
		{
			if (WrappersManagerImpl.IsPatched(280))
			{
				return WrappersManagerImpl.GetPatch(280).__Gen_Wrap_67(coroutine, layer);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(3)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, string tag)
		{
			if (WrappersManagerImpl.IsPatched(281))
			{
				return WrappersManagerImpl.GetPatch(281).__Gen_Wrap_66(coroutine, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(4)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(282))
			{
				return WrappersManagerImpl.GetPatch(282).__Gen_Wrap_68(coroutine, gameObj, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(5)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(283))
			{
				return WrappersManagerImpl.GetPatch(283).__Gen_Wrap_69(coroutine, layer, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(6)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(284))
			{
				return WrappersManagerImpl.GetPatch(284).__Gen_Wrap_70(coroutine, segment);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(7)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(285))
			{
				return WrappersManagerImpl.GetPatch(285).__Gen_Wrap_71(coroutine, segment, gameObj);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(8)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment, int layer)
		{
			if (WrappersManagerImpl.IsPatched(286))
			{
				return WrappersManagerImpl.GetPatch(286).__Gen_Wrap_72(coroutine, segment, layer);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(9)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment, string tag)
		{
			if (WrappersManagerImpl.IsPatched(287))
			{
				return WrappersManagerImpl.GetPatch(287).__Gen_Wrap_71(coroutine, segment, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(10)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(288))
			{
				return WrappersManagerImpl.GetPatch(288).__Gen_Wrap_73(coroutine, segment, gameObj, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(11)]
		public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(289))
			{
				return WrappersManagerImpl.GetPatch(289).__Gen_Wrap_74(coroutine, segment, layer, tag);
			}
			if (coroutine != null)
			{
				return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(0)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine)
		{
			if (WrappersManagerImpl.IsPatched(290))
			{
				return WrappersManagerImpl.GetPatch(290).__Gen_Wrap_66(this, coroutine);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(1)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(291))
			{
				return WrappersManagerImpl.GetPatch(291).__Gen_Wrap_68(this, coroutine, gameObj);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(2)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, int layer)
		{
			if (WrappersManagerImpl.IsPatched(292))
			{
				return WrappersManagerImpl.GetPatch(292).__Gen_Wrap_75(this, coroutine, layer);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(3)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, string tag)
		{
			if (WrappersManagerImpl.IsPatched(293))
			{
				return WrappersManagerImpl.GetPatch(293).__Gen_Wrap_68(this, coroutine, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(4)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(294))
			{
				return WrappersManagerImpl.GetPatch(294).__Gen_Wrap_76(this, coroutine, gameObj, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(5)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(295))
			{
				return WrappersManagerImpl.GetPatch(295).__Gen_Wrap_77(this, coroutine, layer, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(6)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(296))
			{
				return WrappersManagerImpl.GetPatch(296).__Gen_Wrap_78(this, coroutine, segment);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(7)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(297))
			{
				return WrappersManagerImpl.GetPatch(297).__Gen_Wrap_79(this, coroutine, segment, gameObj);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(8)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment, int layer)
		{
			if (WrappersManagerImpl.IsPatched(298))
			{
				return WrappersManagerImpl.GetPatch(298).__Gen_Wrap_80(this, coroutine, segment, layer);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(9)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment, string tag)
		{
			if (WrappersManagerImpl.IsPatched(299))
			{
				return WrappersManagerImpl.GetPatch(299).__Gen_Wrap_79(this, coroutine, segment, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(10)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(300))
			{
				return WrappersManagerImpl.GetPatch(300).__Gen_Wrap_81(this, coroutine, segment, gameObj, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, (!(gameObj == null)) ? gameObj.GetInstanceID() : 0, gameObj != null, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(11)]
		public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(301))
			{
				return WrappersManagerImpl.GetPatch(301).__Gen_Wrap_82(this, coroutine, segment, layer, tag);
			}
			if (coroutine != null)
			{
				return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			return default;
		}

		[IDTag(0)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, CoroutineHandle handle, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(302))
			{
				return WrappersManagerImpl.GetPatch(302).__Gen_Wrap_83(coroutine, handle, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(handle);
			}
			else if (IsRunning(handle))
			{
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
					return handle;
				case SingletonBehavior.AbortAndUnpause:
					ResumeCoroutines(handle);
					return handle;
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, handle, warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(2)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(303))
			{
				return WrappersManagerImpl.GetPatch(303).__Gen_Wrap_87(coroutine, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return RunCoroutine(coroutine);
		}

		[IDTag(1)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(304))
			{
				return WrappersManagerImpl.GetPatch(304).__Gen_Wrap_86(coroutine, layer, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(layer);
			}
			else if (Instance._layeredProcesses.ContainsKey(layer))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					_instance.ResumeCoroutinesOnInstance(_instance._layeredProcesses[layer]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = Instance._layeredProcesses[layer].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _instance._layeredProcesses[layer], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(3)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(307))
			{
				return WrappersManagerImpl.GetPatch(307).__Gen_Wrap_87(coroutine, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(tag);
			}
			else if (Instance._taggedProcesses.ContainsKey(tag))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					_instance.ResumeCoroutinesOnInstance(_instance._taggedProcesses[tag]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = Instance._taggedProcesses[tag].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _instance._taggedProcesses[tag], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(5)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(309))
			{
				return WrappersManagerImpl.GetPatch(309).__Gen_Wrap_64(coroutine, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return RunCoroutineSingleton(coroutine, tag, behaviorOnCollision);
		}

		[IDTag(4)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(310))
			{
				return WrappersManagerImpl.GetPatch(310).__Gen_Wrap_91(coroutine, layer, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(layer, tag);
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			if (!Instance._taggedProcesses.ContainsKey(tag) || !Instance._layeredProcesses.ContainsKey(layer))
			{
				return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				ResumeCoroutines(layer, tag);
			}
			if (behaviorOnCollision == SingletonBehavior.Abort || behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				HashSet<CoroutineHandle>.Enumerator enumerator = Instance._taggedProcesses[tag].GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (_instance._processLayers.ContainsKey(enumerator.Current) && _instance._processLayers[enumerator.Current] == layer)
					{
						return enumerator.Current;
					}
				}
			}
			if (behaviorOnCollision == SingletonBehavior.Wait)
			{
				List<CoroutineHandle> list = new List<CoroutineHandle>();
				HashSet<CoroutineHandle>.Enumerator enumerator2 = Instance._taggedProcesses[tag].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (Instance._processLayers.ContainsKey(enumerator2.Current) && Instance._processLayers[enumerator2.Current] == layer)
					{
						list.Add(enumerator2.Current);
					}
				}
				if (list.Count > 0)
				{
					CoroutineHandle coroutineHandle = _instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, list, warnOnIssue: false);
					return coroutineHandle;
				}
			}
			return Instance.RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(6)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, CoroutineHandle handle, Segment segment, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(316))
			{
				return WrappersManagerImpl.GetPatch(316).__Gen_Wrap_92(coroutine, handle, segment, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(handle);
			}
			else if (IsRunning(handle))
			{
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
					return handle;
				case SingletonBehavior.AbortAndUnpause:
					ResumeCoroutines(handle);
					return handle;
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, handle, warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(8)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(317))
			{
				return WrappersManagerImpl.GetPatch(317).__Gen_Wrap_94(coroutine, segment, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return RunCoroutine(coroutine, segment);
		}

		[IDTag(7)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, Segment segment, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(318))
			{
				return WrappersManagerImpl.GetPatch(318).__Gen_Wrap_93(coroutine, segment, layer, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(layer);
			}
			else if (Instance._layeredProcesses.ContainsKey(layer))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					_instance.ResumeCoroutinesOnInstance(_instance._layeredProcesses[layer]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = Instance._layeredProcesses[layer].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _instance._layeredProcesses[layer], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(9)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, Segment segment, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(319))
			{
				return WrappersManagerImpl.GetPatch(319).__Gen_Wrap_94(coroutine, segment, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(tag);
			}
			else if (Instance._taggedProcesses.ContainsKey(tag))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					_instance.ResumeCoroutinesOnInstance(_instance._taggedProcesses[tag]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = Instance._taggedProcesses[tag].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _instance._taggedProcesses[tag], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return Instance.RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(11)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(320))
			{
				return WrappersManagerImpl.GetPatch(320).__Gen_Wrap_96(coroutine, segment, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return RunCoroutineSingleton(coroutine, segment, tag, behaviorOnCollision);
		}

		[IDTag(10)]
		public static CoroutineHandle RunCoroutineSingleton(IEnumerator<float> coroutine, Segment segment, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(321))
			{
				return WrappersManagerImpl.GetPatch(321).__Gen_Wrap_95(coroutine, segment, layer, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutines(layer, tag);
				return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			if (!Instance._taggedProcesses.ContainsKey(tag) || !Instance._layeredProcesses.ContainsKey(layer))
			{
				return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
			}
			if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				ResumeCoroutines(layer, tag);
			}
			switch (behaviorOnCollision)
			{
			case SingletonBehavior.Abort:
			case SingletonBehavior.AbortAndUnpause:
			{
				HashSet<CoroutineHandle>.Enumerator enumerator2 = Instance._taggedProcesses[tag].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (_instance._processLayers.ContainsKey(enumerator2.Current) && _instance._processLayers[enumerator2.Current] == layer)
					{
						return enumerator2.Current;
					}
				}
				break;
			}
			case SingletonBehavior.Wait:
			{
				List<CoroutineHandle> list = new List<CoroutineHandle>();
				HashSet<CoroutineHandle>.Enumerator enumerator = Instance._taggedProcesses[tag].GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (_instance._processLayers.ContainsKey(enumerator.Current) && _instance._processLayers[enumerator.Current] == layer)
					{
						list.Add(enumerator.Current);
					}
				}
				if (list.Count > 0)
				{
					CoroutineHandle coroutineHandle = _instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instance._instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, list, warnOnIssue: false);
					return coroutineHandle;
				}
				break;
			}
			}
			return Instance.RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(Instance._instanceID), prewarm: true);
		}

		[IDTag(0)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, CoroutineHandle handle, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(256))
			{
				return WrappersManagerImpl.GetPatch(256).__Gen_Wrap_61(this, coroutine, handle, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(handle);
			}
			else if (_handleToIndex.ContainsKey(handle) && !CoindexIsNull(_handleToIndex[handle]))
			{
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
					return handle;
				case SingletonBehavior.AbortAndUnpause:
					ResumeCoroutinesOnInstance(handle);
					return handle;
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, handle, warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, null, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(3)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(322))
			{
				return WrappersManagerImpl.GetPatch(322).__Gen_Wrap_64(this, coroutine, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingletonOnInstance(coroutine, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return RunCoroutineOnInstance(coroutine);
		}

		[IDTag(2)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(323))
			{
				return WrappersManagerImpl.GetPatch(323).__Gen_Wrap_97(this, coroutine, layer, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(layer);
			}
			else if (_layeredProcesses.ContainsKey(layer))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					ResumeCoroutinesOnInstance(_layeredProcesses[layer]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = _layeredProcesses[layer].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _layeredProcesses[layer], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(1)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(247))
			{
				return WrappersManagerImpl.GetPatch(247).__Gen_Wrap_64(this, coroutine, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(tag);
			}
			else if (_taggedProcesses.ContainsKey(tag))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					ResumeCoroutinesOnInstance(_taggedProcesses[tag]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _taggedProcesses[tag], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return RunCoroutineInternal(coroutine, Segment.Update, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(5)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(324))
			{
				return WrappersManagerImpl.GetPatch(324).__Gen_Wrap_99(this, coroutine, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingletonOnInstance(coroutine, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return RunCoroutineSingletonOnInstance(coroutine, tag, behaviorOnCollision);
		}

		[IDTag(4)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(325))
			{
				return WrappersManagerImpl.GetPatch(325).__Gen_Wrap_98(this, coroutine, layer, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(layer, tag);
				return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			if (!_taggedProcesses.ContainsKey(tag) || !_layeredProcesses.ContainsKey(layer))
			{
				return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				ResumeCoroutinesOnInstance(layer, tag);
			}
			if (behaviorOnCollision == SingletonBehavior.Abort || behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (_processLayers.ContainsKey(enumerator.Current) && _processLayers[enumerator.Current] == layer)
					{
						return enumerator.Current;
					}
				}
			}
			if (behaviorOnCollision == SingletonBehavior.Wait)
			{
				List<CoroutineHandle> list = new List<CoroutineHandle>();
				HashSet<CoroutineHandle>.Enumerator enumerator2 = _taggedProcesses[tag].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (_processLayers.ContainsKey(enumerator2.Current) && _processLayers[enumerator2.Current] == layer)
					{
						list.Add(enumerator2.Current);
					}
				}
				if (list.Count > 0)
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, list, warnOnIssue: false);
					return coroutineHandle;
				}
			}
			return RunCoroutineInternal(coroutine, Segment.Update, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(7)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(326))
			{
				return WrappersManagerImpl.GetPatch(326).__Gen_Wrap_101(this, coroutine, segment, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingletonOnInstance(coroutine, segment, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return RunCoroutineOnInstance(coroutine, segment);
		}

		[IDTag(6)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, Segment segment, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(327))
			{
				return WrappersManagerImpl.GetPatch(327).__Gen_Wrap_100(this, coroutine, segment, layer, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(layer);
			}
			else if (_layeredProcesses.ContainsKey(layer))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					ResumeCoroutinesOnInstance(_layeredProcesses[layer]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = _layeredProcesses[layer].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _layeredProcesses[layer], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, null, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(8)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, Segment segment, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(328))
			{
				return WrappersManagerImpl.GetPatch(328).__Gen_Wrap_101(this, coroutine, segment, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(tag);
			}
			else if (_taggedProcesses.ContainsKey(tag))
			{
				if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
				{
					ResumeCoroutinesOnInstance(_taggedProcesses[tag]);
				}
				switch (behaviorOnCollision)
				{
				case SingletonBehavior.Abort:
				case SingletonBehavior.AbortAndUnpause:
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (IsRunning(enumerator.Current))
						{
							return enumerator.Current;
						}
					}
					break;
				}
				case SingletonBehavior.Wait:
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, _taggedProcesses[tag], warnOnIssue: false);
					return coroutineHandle;
				}
				}
			}
			return RunCoroutineInternal(coroutine, segment, 0, layerHasValue: false, tag, new CoroutineHandle(_instanceID), prewarm: true);
		}

		[IDTag(10)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(329))
			{
				return WrappersManagerImpl.GetPatch(329).__Gen_Wrap_103(this, coroutine, segment, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return RunCoroutineSingletonOnInstance(coroutine, segment, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return RunCoroutineSingletonOnInstance(coroutine, segment, tag, behaviorOnCollision);
		}

		[IDTag(9)]
		public CoroutineHandle RunCoroutineSingletonOnInstance(IEnumerator<float> coroutine, Segment segment, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(330))
			{
				return WrappersManagerImpl.GetPatch(330).__Gen_Wrap_102(this, coroutine, segment, layer, tag, behaviorOnCollision);
			}
			if (coroutine == null)
			{
				return default;
			}
			if (behaviorOnCollision == SingletonBehavior.Overwrite)
			{
				KillCoroutinesOnInstance(layer, tag);
				return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			if (!_taggedProcesses.ContainsKey(tag) || !_layeredProcesses.ContainsKey(layer))
			{
				return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
			}
			if (behaviorOnCollision == SingletonBehavior.AbortAndUnpause)
			{
				ResumeCoroutinesOnInstance(layer, tag);
			}
			switch (behaviorOnCollision)
			{
			case SingletonBehavior.Abort:
			case SingletonBehavior.AbortAndUnpause:
			{
				HashSet<CoroutineHandle>.Enumerator enumerator2 = _taggedProcesses[tag].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (_processLayers.ContainsKey(enumerator2.Current) && _processLayers[enumerator2.Current] == layer)
					{
						return enumerator2.Current;
					}
				}
				break;
			}
			case SingletonBehavior.Wait:
			{
				List<CoroutineHandle> list = new List<CoroutineHandle>();
				HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (_processLayers.ContainsKey(enumerator.Current) && _processLayers[enumerator.Current] == layer)
					{
						list.Add(enumerator.Current);
					}
				}
				if (list.Count > 0)
				{
					CoroutineHandle coroutineHandle = RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: false);
					WaitForOtherHandles(coroutineHandle, list, warnOnIssue: false);
					return coroutineHandle;
				}
				break;
			}
			}
			return RunCoroutineInternal(coroutine, segment, layer, layerHasValue: true, tag, new CoroutineHandle(_instanceID), prewarm: true);
		}

		private CoroutineHandle RunCoroutineInternal(IEnumerator<float> coroutine, Segment segment, int layer, bool layerHasValue, string tag, CoroutineHandle handle, bool prewarm)
		{
			if (WrappersManagerImpl.IsPatched(253))
			{
				return WrappersManagerImpl.GetPatch(253).__Gen_Wrap_62(this, coroutine, segment, layer, layerHasValue, tag, handle, prewarm);
			}
			ProcessIndex processIndex = new ProcessIndex
			{
				seg = segment
			};
			if (_handleToIndex.ContainsKey(handle))
			{
				_indexToHandle.Remove(_handleToIndex[handle]);
				_handleToIndex.Remove(handle);
			}
			float num = localTime;
			float num2 = deltaTime;
			CoroutineHandle coroutineHandle = currentCoroutine;
			currentCoroutine = handle;
			try
			{
				switch (segment)
				{
				case Segment.Update:
					if (_nextUpdateProcessSlot >= UpdateProcesses.Length)
					{
						IEnumerator<float>[] updateProcesses = UpdateProcesses;
						bool[] updatePaused = UpdatePaused;
						bool[] updateHeld = UpdateHeld;
						UpdateProcesses = new IEnumerator<float>[UpdateProcesses.Length + 64 * _expansions++];
						UpdatePaused = new bool[UpdateProcesses.Length];
						UpdateHeld = new bool[UpdateProcesses.Length];
						for (int num4 = 0; num4 < updateProcesses.Length; num4++)
						{
							UpdateProcesses[num4] = updateProcesses[num4];
							UpdatePaused[num4] = updatePaused[num4];
							UpdateHeld[num4] = updateHeld[num4];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastUpdateProcessSlot = _nextUpdateProcessSlot;
					}
					processIndex.i = _nextUpdateProcessSlot++;
					UpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!UpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (UpdateProcesses[processIndex.i] != null && float.IsNaN(UpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								UpdateProcesses[processIndex.i] = ReplacementFunction(UpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !UpdatePaused[processIndex.i] && !UpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.LateUpdate:
					if (_nextLateUpdateProcessSlot >= LateUpdateProcesses.Length)
					{
						IEnumerator<float>[] lateUpdateProcesses = LateUpdateProcesses;
						bool[] lateUpdatePaused = LateUpdatePaused;
						bool[] lateUpdateHeld = LateUpdateHeld;
						LateUpdateProcesses = new IEnumerator<float>[LateUpdateProcesses.Length + 64 * _expansions++];
						LateUpdatePaused = new bool[LateUpdateProcesses.Length];
						LateUpdateHeld = new bool[LateUpdateProcesses.Length];
						for (int n = 0; n < lateUpdateProcesses.Length; n++)
						{
							LateUpdateProcesses[n] = lateUpdateProcesses[n];
							LateUpdatePaused[n] = lateUpdatePaused[n];
							LateUpdateHeld[n] = lateUpdateHeld[n];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastLateUpdateProcessSlot = _nextLateUpdateProcessSlot;
					}
					processIndex.i = _nextLateUpdateProcessSlot++;
					LateUpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!LateUpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (LateUpdateProcesses[processIndex.i] != null && float.IsNaN(LateUpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								LateUpdateProcesses[processIndex.i] = ReplacementFunction(LateUpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !LateUpdatePaused[processIndex.i] && !LateUpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.SlowUpdate:
					if (_nextSlowUpdateProcessSlot >= SlowUpdateProcesses.Length)
					{
						IEnumerator<float>[] slowUpdateProcesses = SlowUpdateProcesses;
						bool[] slowUpdatePaused = SlowUpdatePaused;
						bool[] slowUpdateHeld = SlowUpdateHeld;
						SlowUpdateProcesses = new IEnumerator<float>[SlowUpdateProcesses.Length + 64 * _expansions++];
						SlowUpdatePaused = new bool[SlowUpdateProcesses.Length];
						SlowUpdateHeld = new bool[SlowUpdateProcesses.Length];
						for (int m = 0; m < slowUpdateProcesses.Length; m++)
						{
							SlowUpdateProcesses[m] = slowUpdateProcesses[m];
							SlowUpdatePaused[m] = slowUpdatePaused[m];
							SlowUpdateHeld[m] = slowUpdateHeld[m];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastSlowUpdateProcessSlot = _nextSlowUpdateProcessSlot;
					}
					processIndex.i = _nextSlowUpdateProcessSlot++;
					SlowUpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!SlowUpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (SlowUpdateProcesses[processIndex.i] != null && float.IsNaN(SlowUpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								SlowUpdateProcesses[processIndex.i] = ReplacementFunction(SlowUpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !SlowUpdatePaused[processIndex.i] && !SlowUpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.FixedUpdate:
					if (_nextFixedUpdateProcessSlot >= FixedUpdateProcesses.Length)
					{
						IEnumerator<float>[] fixedUpdateProcesses = FixedUpdateProcesses;
						bool[] fixedUpdatePaused = FixedUpdatePaused;
						bool[] fixedUpdateHeld = FixedUpdateHeld;
						FixedUpdateProcesses = new IEnumerator<float>[FixedUpdateProcesses.Length + 64 * _expansions++];
						FixedUpdatePaused = new bool[FixedUpdateProcesses.Length];
						FixedUpdateHeld = new bool[FixedUpdateProcesses.Length];
						for (int l = 0; l < fixedUpdateProcesses.Length; l++)
						{
							FixedUpdateProcesses[l] = fixedUpdateProcesses[l];
							FixedUpdatePaused[l] = fixedUpdatePaused[l];
							FixedUpdateHeld[l] = fixedUpdateHeld[l];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastFixedUpdateProcessSlot = _nextFixedUpdateProcessSlot;
					}
					processIndex.i = _nextFixedUpdateProcessSlot++;
					FixedUpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!FixedUpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (FixedUpdateProcesses[processIndex.i] != null && float.IsNaN(FixedUpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								FixedUpdateProcesses[processIndex.i] = ReplacementFunction(FixedUpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !FixedUpdatePaused[processIndex.i] && !FixedUpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.LateFixedUpdate:
					if (_nextLateFixedUpdateProcessSlot >= LateFixedUpdateProcesses.Length)
					{
						IEnumerator<float>[] lateFixedUpdateProcesses = LateFixedUpdateProcesses;
						bool[] lateFixedUpdatePaused = LateFixedUpdatePaused;
						bool[] lateFixedUpdateHeld = LateFixedUpdateHeld;
						LateFixedUpdateProcesses = new IEnumerator<float>[LateFixedUpdateProcesses.Length + 64 * _expansions++];
						LateFixedUpdatePaused = new bool[LateFixedUpdateProcesses.Length];
						LateFixedUpdateHeld = new bool[LateFixedUpdateProcesses.Length];
						for (int num3 = 0; num3 < lateFixedUpdateProcesses.Length; num3++)
						{
							LateFixedUpdateProcesses[num3] = lateFixedUpdateProcesses[num3];
							LateFixedUpdatePaused[num3] = lateFixedUpdatePaused[num3];
							LateFixedUpdateHeld[num3] = lateFixedUpdateHeld[num3];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastLateFixedUpdateProcessSlot = _nextLateFixedUpdateProcessSlot;
					}
					processIndex.i = _nextLateFixedUpdateProcessSlot++;
					LateFixedUpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!LateFixedUpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (LateFixedUpdateProcesses[processIndex.i] != null && float.IsNaN(LateFixedUpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								LateFixedUpdateProcesses[processIndex.i] = ReplacementFunction(LateFixedUpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !LateFixedUpdatePaused[processIndex.i] && !LateFixedUpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.RealtimeUpdate:
					if (_nextRealtimeUpdateProcessSlot >= RealtimeUpdateProcesses.Length)
					{
						IEnumerator<float>[] realtimeUpdateProcesses = RealtimeUpdateProcesses;
						bool[] realtimeUpdatePaused = RealtimeUpdatePaused;
						bool[] realtimeUpdateHeld = RealtimeUpdateHeld;
						RealtimeUpdateProcesses = new IEnumerator<float>[RealtimeUpdateProcesses.Length + 64 * _expansions++];
						RealtimeUpdatePaused = new bool[RealtimeUpdateProcesses.Length];
						RealtimeUpdateHeld = new bool[RealtimeUpdateProcesses.Length];
						for (int j = 0; j < realtimeUpdateProcesses.Length; j++)
						{
							RealtimeUpdateProcesses[j] = realtimeUpdateProcesses[j];
							RealtimeUpdatePaused[j] = realtimeUpdatePaused[j];
							RealtimeUpdateHeld[j] = realtimeUpdateHeld[j];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastRealtimeUpdateProcessSlot = _nextRealtimeUpdateProcessSlot;
					}
					processIndex.i = _nextRealtimeUpdateProcessSlot++;
					RealtimeUpdateProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					while (prewarm)
					{
						if (!RealtimeUpdateProcesses[processIndex.i].MoveNext())
						{
							if (_indexToHandle.ContainsKey(processIndex))
							{
								KillCoroutinesOnInstance(_indexToHandle[processIndex]);
							}
							prewarm = false;
						}
						else if (RealtimeUpdateProcesses[processIndex.i] != null && float.IsNaN(RealtimeUpdateProcesses[processIndex.i].Current))
						{
							if (ReplacementFunction != null)
							{
								RealtimeUpdateProcesses[processIndex.i] = ReplacementFunction(RealtimeUpdateProcesses[processIndex.i], _indexToHandle[processIndex]);
								ReplacementFunction = null;
							}
							prewarm = !RealtimeUpdatePaused[processIndex.i] && !RealtimeUpdateHeld[processIndex.i];
						}
						else
						{
							prewarm = false;
						}
					}
					break;
				case Segment.EndOfFrame:
					if (_nextEndOfFrameProcessSlot >= EndOfFrameProcesses.Length)
					{
						IEnumerator<float>[] endOfFrameProcesses = EndOfFrameProcesses;
						bool[] endOfFramePaused = EndOfFramePaused;
						bool[] endOfFrameHeld = EndOfFrameHeld;
						EndOfFrameProcesses = new IEnumerator<float>[EndOfFrameProcesses.Length + 64 * _expansions++];
						EndOfFramePaused = new bool[EndOfFrameProcesses.Length];
						EndOfFrameHeld = new bool[EndOfFrameProcesses.Length];
						for (int k = 0; k < endOfFrameProcesses.Length; k++)
						{
							EndOfFrameProcesses[k] = endOfFrameProcesses[k];
							EndOfFramePaused[k] = endOfFramePaused[k];
							EndOfFrameHeld[k] = endOfFrameHeld[k];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastEndOfFrameProcessSlot = _nextEndOfFrameProcessSlot;
					}
					processIndex.i = _nextEndOfFrameProcessSlot++;
					EndOfFrameProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					_eofWatcherHandle = RunCoroutineSingletonOnInstance(_EOFPumpWatcher(), _eofWatcherHandle, SingletonBehavior.Abort);
					break;
				case Segment.ManualTimeframe:
					if (_nextManualTimeframeProcessSlot >= ManualTimeframeProcesses.Length)
					{
						IEnumerator<float>[] manualTimeframeProcesses = ManualTimeframeProcesses;
						bool[] manualTimeframePaused = ManualTimeframePaused;
						bool[] manualTimeframeHeld = ManualTimeframeHeld;
						ManualTimeframeProcesses = new IEnumerator<float>[ManualTimeframeProcesses.Length + 64 * _expansions++];
						ManualTimeframePaused = new bool[ManualTimeframeProcesses.Length];
						ManualTimeframeHeld = new bool[ManualTimeframeProcesses.Length];
						for (int i = 0; i < manualTimeframeProcesses.Length; i++)
						{
							ManualTimeframeProcesses[i] = manualTimeframeProcesses[i];
							ManualTimeframePaused[i] = manualTimeframePaused[i];
							ManualTimeframeHeld[i] = manualTimeframeHeld[i];
						}
					}
					if (UpdateTimeValues(processIndex.seg))
					{
						_lastManualTimeframeProcessSlot = _nextManualTimeframeProcessSlot;
					}
					processIndex.i = _nextManualTimeframeProcessSlot++;
					ManualTimeframeProcesses[processIndex.i] = coroutine;
					if (tag != null)
					{
						AddTagOnInstance(tag, handle);
					}
					if (layerHasValue)
					{
						AddLayerOnInstance(layer, handle);
					}
					_indexToHandle.Add(processIndex, handle);
					_handleToIndex.Add(handle, processIndex);
					break;
				default:
					handle = default;
					break;
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			localTime = num;
			deltaTime = num2;
			currentCoroutine = coroutineHandle;
			return handle;
		}

		[IDTag(4)]
		public static int KillCoroutines()
		{
			if (WrappersManagerImpl.IsPatched(331))
			{
				return WrappersManagerImpl.GetPatch(331).__Gen_Wrap_104();
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance();
			}
			return 0;
		}

		[IDTag(4)]
		public int KillCoroutinesOnInstance()
		{
			if (WrappersManagerImpl.IsPatched(332))
			{
				return WrappersManagerImpl.GetPatch(332).__Gen_Wrap_88(this);
			}
			int result = _nextUpdateProcessSlot + _nextLateUpdateProcessSlot + _nextFixedUpdateProcessSlot + _nextSlowUpdateProcessSlot + _nextRealtimeUpdateProcessSlot + _nextEndOfFrameProcessSlot + _nextManualTimeframeProcessSlot;
			UpdateProcesses = new IEnumerator<float>[256];
			UpdatePaused = new bool[256];
			UpdateHeld = new bool[256];
			UpdateCoroutines = 0;
			_nextUpdateProcessSlot = 0;
			LateUpdateProcesses = new IEnumerator<float>[8];
			LateUpdatePaused = new bool[8];
			LateUpdateHeld = new bool[8];
			LateUpdateCoroutines = 0;
			_nextLateUpdateProcessSlot = 0;
			SlowUpdateProcesses = new IEnumerator<float>[64];
			SlowUpdatePaused = new bool[64];
			SlowUpdateHeld = new bool[64];
			SlowUpdateCoroutines = 0;
			_nextSlowUpdateProcessSlot = 0;
			RealtimeUpdateProcesses = new IEnumerator<float>[8];
			RealtimeUpdatePaused = new bool[8];
			RealtimeUpdateHeld = new bool[8];
			RealtimeUpdateCoroutines = 0;
			_nextRealtimeUpdateProcessSlot = 0;
			FixedUpdateProcesses = new IEnumerator<float>[64];
			FixedUpdatePaused = new bool[64];
			FixedUpdateHeld = new bool[64];
			FixedUpdateCoroutines = 0;
			_nextFixedUpdateProcessSlot = 0;
			LateFixedUpdateProcesses = new IEnumerator<float>[8];
			LateFixedUpdatePaused = new bool[8];
			LateFixedUpdateHeld = new bool[8];
			LateFixedUpdateCoroutines = 0;
			_nextLateFixedUpdateProcessSlot = 0;
			EndOfFrameProcesses = new IEnumerator<float>[8];
			EndOfFramePaused = new bool[8];
			EndOfFrameHeld = new bool[8];
			EndOfFrameCoroutines = 0;
			_nextEndOfFrameProcessSlot = 0;
			ManualTimeframeProcesses = new IEnumerator<float>[8];
			ManualTimeframePaused = new bool[8];
			ManualTimeframeHeld = new bool[8];
			ManualTimeframeCoroutines = 0;
			_nextManualTimeframeProcessSlot = 0;
			_processTags.Clear();
			_taggedProcesses.Clear();
			_processLayers.Clear();
			_layeredProcesses.Clear();
			_handleToIndex.Clear();
			_indexToHandle.Clear();
			_waitingTriggers.Clear();
			_expansions = (ushort)(_expansions / 2 + 1);
			Links.Clear();
			return result;
		}

		[IDTag(0)]
		public static int KillCoroutines(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(240))
			{
				return WrappersManagerImpl.GetPatch(240).__Gen_Wrap_49(handle);
			}
			if (!(ActiveInstances[handle.Key] != null))
			{
				return 0;
			}
			return GetInstance(handle.Key).KillCoroutinesOnInstance(handle);
		}

		[IDTag(5)]
		public static int KillCoroutines(params CoroutineHandle[] handles)
		{
			if (WrappersManagerImpl.IsPatched(333))
			{
				return WrappersManagerImpl.GetPatch(333).__Gen_Wrap_88(handles);
			}
			int num = 0;
			for (int i = 0; i < handles.Length; i++)
			{
				num += ((ActiveInstances[handles[i].Key] != null) ? GetInstance(handles[i].Key).KillCoroutinesOnInstance(handles[i]) : 0);
			}
			return num;
		}

		[IDTag(0)]
		public int KillCoroutinesOnInstance(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(222))
			{
				return WrappersManagerImpl.GetPatch(222).__Gen_Wrap_50(this, handle);
			}
			int num = 0;
			if (_handleToIndex.ContainsKey(handle))
			{
				if (_waitingTriggers.ContainsKey(handle))
				{
					CloseWaitingProcess(handle);
				}
				if (Nullify(handle))
				{
					num++;
				}
				RemoveGraffiti(handle);
			}
			if (Links.ContainsKey(handle))
			{
				HashSet<CoroutineHandle>.Enumerator enumerator = Links[handle].GetEnumerator();
				Links.Remove(handle);
				while (enumerator.MoveNext())
				{
					num += KillCoroutines(enumerator.Current);
				}
			}
			return num;
		}

		[IDTag(6)]
		public static int KillCoroutines(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(334))
			{
				return WrappersManagerImpl.GetPatch(334).__Gen_Wrap_88(gameObj);
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance(gameObj.GetInstanceID());
			}
			return 0;
		}

		[IDTag(5)]
		public int KillCoroutinesOnInstance(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(335))
			{
				return WrappersManagerImpl.GetPatch(335).__Gen_Wrap_53(this, gameObj);
			}
			return KillCoroutinesOnInstance(gameObj.GetInstanceID());
		}

		[IDTag(1)]
		public static int KillCoroutines(int layer)
		{
			if (WrappersManagerImpl.IsPatched(305))
			{
				return WrappersManagerImpl.GetPatch(305).__Gen_Wrap_85(layer);
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance(layer);
			}
			return 0;
		}

		[IDTag(2)]
		public int KillCoroutinesOnInstance(int layer)
		{
			if (WrappersManagerImpl.IsPatched(306))
			{
				return WrappersManagerImpl.GetPatch(306).__Gen_Wrap_84(this, layer);
			}
			int num = 0;
			while (_layeredProcesses.ContainsKey(layer))
			{
				HashSet<CoroutineHandle>.Enumerator enumerator = _layeredProcesses[layer].GetEnumerator();
				enumerator.MoveNext();
				if (Nullify(enumerator.Current))
				{
					if (_waitingTriggers.ContainsKey(enumerator.Current))
					{
						CloseWaitingProcess(enumerator.Current);
					}
					num++;
				}
				RemoveGraffiti(enumerator.Current);
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator2 = Links[enumerator.Current].GetEnumerator();
					Links.Remove(enumerator.Current);
					while (enumerator2.MoveNext())
					{
						num += KillCoroutines(enumerator2.Current);
					}
				}
			}
			return num;
		}

		[IDTag(2)]
		public static int KillCoroutines(string tag)
		{
			if (WrappersManagerImpl.IsPatched(308))
			{
				return WrappersManagerImpl.GetPatch(308).__Gen_Wrap_88(tag);
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance(tag);
			}
			return 0;
		}

		[IDTag(1)]
		public int KillCoroutinesOnInstance(string tag)
		{
			if (WrappersManagerImpl.IsPatched(248))
			{
				return WrappersManagerImpl.GetPatch(248).__Gen_Wrap_53(this, tag);
			}
			if (tag == null)
			{
				return 0;
			}
			int num = 0;
			while (_taggedProcesses.ContainsKey(tag))
			{
				HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
				enumerator.MoveNext();
				if (Nullify(_handleToIndex[enumerator.Current]))
				{
					if (_waitingTriggers.ContainsKey(enumerator.Current))
					{
						CloseWaitingProcess(enumerator.Current);
					}
					num++;
				}
				RemoveGraffiti(enumerator.Current);
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator2 = Links[enumerator.Current].GetEnumerator();
					Links.Remove(enumerator.Current);
					while (enumerator2.MoveNext())
					{
						num += KillCoroutines(enumerator2.Current);
					}
				}
			}
			return num;
		}

		[IDTag(7)]
		public static int KillCoroutines(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(336))
			{
				return WrappersManagerImpl.GetPatch(336).__Gen_Wrap_53(gameObj, tag);
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
			}
			return 0;
		}

		[IDTag(6)]
		public int KillCoroutinesOnInstance(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(337))
			{
				return WrappersManagerImpl.GetPatch(337).__Gen_Wrap_105(this, gameObj, tag);
			}
			return KillCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
		}

		[IDTag(3)]
		public static int KillCoroutines(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(311))
			{
				return WrappersManagerImpl.GetPatch(311).__Gen_Wrap_90(layer, tag);
			}
			if (!(_instance == null))
			{
				return _instance.KillCoroutinesOnInstance(layer, tag);
			}
			return 0;
		}

		[IDTag(3)]
		public int KillCoroutinesOnInstance(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(312))
			{
				return WrappersManagerImpl.GetPatch(312).__Gen_Wrap_89(this, layer, tag);
			}
			if (tag == null)
			{
				return KillCoroutinesOnInstance(layer);
			}
			if (!_layeredProcesses.ContainsKey(layer) || !_taggedProcesses.ContainsKey(tag))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (CoindexIsNull(_handleToIndex[enumerator.Current]) || !_layeredProcesses[layer].Contains(enumerator.Current) || !Nullify(enumerator.Current))
				{
					continue;
				}
				if (_waitingTriggers.ContainsKey(enumerator.Current))
				{
					CloseWaitingProcess(enumerator.Current);
				}
				num++;
				RemoveGraffiti(enumerator.Current);
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator2 = Links[enumerator.Current].GetEnumerator();
					Links.Remove(enumerator.Current);
					while (enumerator2.MoveNext())
					{
						KillCoroutines(enumerator2.Current);
					}
				}
				if (!_taggedProcesses.ContainsKey(tag) || !_layeredProcesses.ContainsKey(layer))
				{
					break;
				}
				enumerator = _taggedProcesses[tag].GetEnumerator();
			}
			return num;
		}

		public static Timing GetInstance(byte ID)
		{
			if (WrappersManagerImpl.IsPatched(145))
			{
				return WrappersManagerImpl.GetPatch(145).__Gen_Wrap_33(ID);
			}
			if (ID >= 16)
			{
				return null;
			}
			return ActiveInstances[ID];
		}

		public static float WaitForSeconds(float waitTime)
		{
			if (WrappersManagerImpl.IsPatched(74))
			{
				return WrappersManagerImpl.GetPatch(74).__Gen_Wrap_27(waitTime);
			}
			if (float.IsNaN(waitTime))
			{
				waitTime = 0f;
			}
			return LocalTime + waitTime;
		}

		public float WaitForSecondsOnInstance(float waitTime)
		{
			if (WrappersManagerImpl.IsPatched(232))
			{
				return WrappersManagerImpl.GetPatch(232).__Gen_Wrap_45(this, waitTime);
			}
			if (float.IsNaN(waitTime))
			{
				waitTime = 0f;
			}
			return localTime + waitTime;
		}

		private bool UpdateTimeValues(Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(220))
			{
				return WrappersManagerImpl.GetPatch(220).__Gen_Wrap_41(this, segment);
			}
			switch (segment)
			{
			case Segment.Update:
				if (_currentUpdateFrame != Time.frameCount)
				{
					deltaTime = Time.deltaTime;
					_lastUpdateTime += deltaTime;
					localTime = _lastUpdateTime;
					_currentUpdateFrame = Time.frameCount;
					return true;
				}
				deltaTime = Time.deltaTime;
				localTime = _lastUpdateTime;
				return false;
			case Segment.LateUpdate:
				if (_currentLateUpdateFrame != Time.frameCount)
				{
					deltaTime = Time.deltaTime;
					_lastLateUpdateTime += deltaTime;
					localTime = _lastLateUpdateTime;
					_currentLateUpdateFrame = Time.frameCount;
					return true;
				}
				deltaTime = Time.deltaTime;
				localTime = _lastLateUpdateTime;
				return false;
			case Segment.SlowUpdate:
				if (_currentSlowUpdateFrame != Time.frameCount)
				{
					deltaTime = (_lastSlowUpdateDeltaTime = Time.realtimeSinceStartup - _lastSlowUpdateTime);
					localTime = (_lastSlowUpdateTime = Time.realtimeSinceStartup);
					_currentSlowUpdateFrame = Time.frameCount;
					return true;
				}
				localTime = _lastSlowUpdateTime;
				deltaTime = _lastSlowUpdateDeltaTime;
				return false;
			case Segment.RealtimeUpdate:
				if (_currentRealtimeUpdateFrame != Time.frameCount)
				{
					deltaTime = Time.unscaledDeltaTime;
					_lastRealtimeUpdateTime += deltaTime;
					localTime = _lastRealtimeUpdateTime;
					_currentRealtimeUpdateFrame = Time.frameCount;
					return true;
				}
				deltaTime = Time.unscaledDeltaTime;
				localTime = _lastRealtimeUpdateTime;
				return false;
			case Segment.FixedUpdate:
				deltaTime = Time.fixedDeltaTime;
				localTime = Time.fixedTime;
				if (_lastFixedUpdateTime + 2f / 4096f < Time.fixedTime)
				{
					_lastFixedUpdateTime = Time.fixedTime;
					return true;
				}
				return false;
			case Segment.LateFixedUpdate:
				deltaTime = Time.fixedDeltaTime;
				localTime = Time.fixedTime;
				if (_lastLateFixedUpdateTime + 2f / 4096f < Time.fixedTime)
				{
					_lastLateFixedUpdateTime = Time.fixedTime;
					return true;
				}
				return false;
			case Segment.EndOfFrame:
				if (_currentEndOfFrameFrame != Time.frameCount)
				{
					deltaTime = Time.deltaTime;
					_lastEndOfFrameTime += deltaTime;
					localTime = _lastEndOfFrameTime;
					_currentEndOfFrameFrame = Time.frameCount;
					return true;
				}
				deltaTime = Time.deltaTime;
				localTime = _lastEndOfFrameTime;
				return false;
			case Segment.ManualTimeframe:
			{
				float num = ((SetManualTimeframeTime == null) ? Time.time : SetManualTimeframeTime(_lastManualTimeframeTime));
				if (_lastManualTimeframeTime + 2f / 4096f < num || _lastManualTimeframeTime - 2f / 4096f > num)
				{
					localTime = num;
					deltaTime = localTime - _lastManualTimeframeTime;
					if (deltaTime > Time.maximumDeltaTime)
					{
						deltaTime = Time.maximumDeltaTime;
					}
					_lastManualTimeframeDeltaTime = deltaTime;
					_lastManualTimeframeTime = num;
					return true;
				}
				deltaTime = _lastManualTimeframeDeltaTime;
				localTime = _lastManualTimeframeTime;
				return false;
			}
			default:
				return true;
			}
		}

		private float GetSegmentTime(Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(227))
			{
				return WrappersManagerImpl.GetPatch(227).__Gen_Wrap_44(this, segment);
			}
			switch (segment)
			{
			case Segment.Update:
				if (_currentUpdateFrame == Time.frameCount)
				{
					return _lastUpdateTime;
				}
				return _lastUpdateTime + Time.deltaTime;
			case Segment.LateUpdate:
				if (_currentUpdateFrame == Time.frameCount)
				{
					return _lastLateUpdateTime;
				}
				return _lastLateUpdateTime + Time.deltaTime;
			case Segment.FixedUpdate:
			case Segment.LateFixedUpdate:
				return Time.fixedTime;
			case Segment.SlowUpdate:
				return Time.realtimeSinceStartup;
			case Segment.RealtimeUpdate:
				if (_currentRealtimeUpdateFrame == Time.frameCount)
				{
					return _lastRealtimeUpdateTime;
				}
				return _lastRealtimeUpdateTime + Time.unscaledDeltaTime;
			case Segment.EndOfFrame:
				if (_currentUpdateFrame == Time.frameCount)
				{
					return _lastEndOfFrameTime;
				}
				return _lastEndOfFrameTime + Time.deltaTime;
			case Segment.ManualTimeframe:
				return _lastManualTimeframeTime;
			default:
				return 0f;
			}
		}

		[IDTag(1)]
		public static int PauseCoroutines()
		{
			if (WrappersManagerImpl.IsPatched(338))
			{
				return WrappersManagerImpl.GetPatch(338).__Gen_Wrap_104();
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance();
			}
			return 0;
		}

		[IDTag(1)]
		public int PauseCoroutinesOnInstance()
		{
			if (WrappersManagerImpl.IsPatched(339))
			{
				return WrappersManagerImpl.GetPatch(339).__Gen_Wrap_88(this);
			}
			int num = 0;
			for (int i = 0; i < _nextUpdateProcessSlot; i++)
			{
				if (!UpdatePaused[i] && UpdateProcesses[i] != null)
				{
					num++;
					UpdatePaused[i] = true;
					if (UpdateProcesses[i].Current > GetSegmentTime(Segment.Update))
					{
						UpdateProcesses[i] = _InjectDelay(UpdateProcesses[i], UpdateProcesses[i].Current - GetSegmentTime(Segment.Update));
					}
				}
			}
			for (int i = 0; i < _nextLateUpdateProcessSlot; i++)
			{
				if (!LateUpdatePaused[i] && LateUpdateProcesses[i] != null)
				{
					num++;
					LateUpdatePaused[i] = true;
					if (LateUpdateProcesses[i].Current > GetSegmentTime(Segment.LateUpdate))
					{
						LateUpdateProcesses[i] = _InjectDelay(LateUpdateProcesses[i], LateUpdateProcesses[i].Current - GetSegmentTime(Segment.LateUpdate));
					}
				}
			}
			for (int i = 0; i < _nextFixedUpdateProcessSlot; i++)
			{
				if (!FixedUpdatePaused[i] && FixedUpdateProcesses[i] != null)
				{
					num++;
					FixedUpdatePaused[i] = true;
					if (FixedUpdateProcesses[i].Current > GetSegmentTime(Segment.FixedUpdate))
					{
						FixedUpdateProcesses[i] = _InjectDelay(FixedUpdateProcesses[i], FixedUpdateProcesses[i].Current - GetSegmentTime(Segment.FixedUpdate));
					}
				}
			}
			for (int i = 0; i < _nextLateFixedUpdateProcessSlot; i++)
			{
				if (!LateFixedUpdatePaused[i] && LateFixedUpdateProcesses[i] != null)
				{
					num++;
					LateFixedUpdatePaused[i] = true;
					if (LateFixedUpdateProcesses[i].Current > GetSegmentTime(Segment.LateFixedUpdate))
					{
						LateFixedUpdateProcesses[i] = _InjectDelay(LateFixedUpdateProcesses[i], LateFixedUpdateProcesses[i].Current - GetSegmentTime(Segment.LateFixedUpdate));
					}
				}
			}
			for (int i = 0; i < _nextSlowUpdateProcessSlot; i++)
			{
				if (!SlowUpdatePaused[i] && SlowUpdateProcesses[i] != null)
				{
					num++;
					SlowUpdatePaused[i] = true;
					if (SlowUpdateProcesses[i].Current > GetSegmentTime(Segment.SlowUpdate))
					{
						SlowUpdateProcesses[i] = _InjectDelay(SlowUpdateProcesses[i], SlowUpdateProcesses[i].Current - GetSegmentTime(Segment.SlowUpdate));
					}
				}
			}
			for (int i = 0; i < _nextRealtimeUpdateProcessSlot; i++)
			{
				if (!RealtimeUpdatePaused[i] && RealtimeUpdateProcesses[i] != null)
				{
					num++;
					RealtimeUpdatePaused[i] = true;
					if (RealtimeUpdateProcesses[i].Current > GetSegmentTime(Segment.RealtimeUpdate))
					{
						RealtimeUpdateProcesses[i] = _InjectDelay(RealtimeUpdateProcesses[i], RealtimeUpdateProcesses[i].Current - GetSegmentTime(Segment.RealtimeUpdate));
					}
				}
			}
			for (int i = 0; i < _nextEndOfFrameProcessSlot; i++)
			{
				if (!EndOfFramePaused[i] && EndOfFrameProcesses[i] != null)
				{
					num++;
					EndOfFramePaused[i] = true;
					if (EndOfFrameProcesses[i].Current > GetSegmentTime(Segment.EndOfFrame))
					{
						EndOfFrameProcesses[i] = _InjectDelay(EndOfFrameProcesses[i], EndOfFrameProcesses[i].Current - GetSegmentTime(Segment.EndOfFrame));
					}
				}
			}
			for (int i = 0; i < _nextManualTimeframeProcessSlot; i++)
			{
				if (!ManualTimeframePaused[i] && ManualTimeframeProcesses[i] != null)
				{
					num++;
					ManualTimeframePaused[i] = true;
					if (ManualTimeframeProcesses[i].Current > GetSegmentTime(Segment.ManualTimeframe))
					{
						ManualTimeframeProcesses[i] = _InjectDelay(ManualTimeframeProcesses[i], ManualTimeframeProcesses[i].Current - GetSegmentTime(Segment.ManualTimeframe));
					}
				}
			}
			Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (_handleToIndex.ContainsKey(enumerator.Current.Key))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += PauseCoroutines(enumerator2.Current);
					}
				}
			}
			return num;
		}

		[IDTag(0)]
		public int PauseCoroutinesOnInstance(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(341))
			{
				return WrappersManagerImpl.GetPatch(341).__Gen_Wrap_50(this, handle);
			}
			int num = 0;
			if (_handleToIndex.ContainsKey(handle) && !CoindexIsNull(_handleToIndex[handle]) && !SetPause(_handleToIndex[handle], newPausedState: true))
			{
				num++;
			}
			if (Links.ContainsKey(handle))
			{
				HashSet<CoroutineHandle> hashSet = Links[handle];
				Links.Remove(handle);
				HashSet<CoroutineHandle>.Enumerator enumerator = hashSet.GetEnumerator();
				while (enumerator.MoveNext())
				{
					num += PauseCoroutines(enumerator.Current);
				}
				Links.Add(handle, hashSet);
			}
			return num;
		}

		[IDTag(0)]
		public static int PauseCoroutines(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(340))
			{
				return WrappersManagerImpl.GetPatch(340).__Gen_Wrap_49(handle);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(handle);
			}
			return 0;
		}

		[IDTag(2)]
		public static int PauseCoroutines(params CoroutineHandle[] handles)
		{
			if (WrappersManagerImpl.IsPatched(342))
			{
				return WrappersManagerImpl.GetPatch(342).__Gen_Wrap_88(handles);
			}
			int num = 0;
			for (int i = 0; i < handles.Length; i++)
			{
				num += ((ActiveInstances[handles[i].Key] != null) ? GetInstance(handles[i].Key).PauseCoroutinesOnInstance(handles[i]) : 0);
			}
			return num;
		}

		[IDTag(3)]
		public static int PauseCoroutines(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(343))
			{
				return WrappersManagerImpl.GetPatch(343).__Gen_Wrap_88(gameObj);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(gameObj);
			}
			return 0;
		}

		[IDTag(3)]
		public int PauseCoroutinesOnInstance(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(344))
			{
				return WrappersManagerImpl.GetPatch(344).__Gen_Wrap_53(this, gameObj);
			}
			if (!(gameObj == null))
			{
				return PauseCoroutinesOnInstance(gameObj.GetInstanceID());
			}
			return 0;
		}

		[IDTag(4)]
		public static int PauseCoroutines(int layer)
		{
			if (WrappersManagerImpl.IsPatched(346))
			{
				return WrappersManagerImpl.GetPatch(346).__Gen_Wrap_85(layer);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(layer);
			}
			return 0;
		}

		[IDTag(2)]
		public int PauseCoroutinesOnInstance(int layer)
		{
			if (WrappersManagerImpl.IsPatched(345))
			{
				return WrappersManagerImpl.GetPatch(345).__Gen_Wrap_84(this, layer);
			}
			if (!_layeredProcesses.ContainsKey(layer))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _layeredProcesses[layer].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!CoindexIsNull(_handleToIndex[enumerator.Current]) && !SetPause(_handleToIndex[enumerator.Current], newPausedState: true))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += PauseCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		[IDTag(5)]
		public static int PauseCoroutines(string tag)
		{
			if (WrappersManagerImpl.IsPatched(347))
			{
				return WrappersManagerImpl.GetPatch(347).__Gen_Wrap_88(tag);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(tag);
			}
			return 0;
		}

		[IDTag(4)]
		public int PauseCoroutinesOnInstance(string tag)
		{
			if (WrappersManagerImpl.IsPatched(348))
			{
				return WrappersManagerImpl.GetPatch(348).__Gen_Wrap_53(this, tag);
			}
			if (tag == null || !_taggedProcesses.ContainsKey(tag))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!CoindexIsNull(_handleToIndex[enumerator.Current]) && !SetPause(_handleToIndex[enumerator.Current], newPausedState: true))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += PauseCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		[IDTag(6)]
		public static int PauseCoroutines(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(349))
			{
				return WrappersManagerImpl.GetPatch(349).__Gen_Wrap_53(gameObj, tag);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
			}
			return 0;
		}

		[IDTag(6)]
		public int PauseCoroutinesOnInstance(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(351))
			{
				return WrappersManagerImpl.GetPatch(351).__Gen_Wrap_105(this, gameObj, tag);
			}
			if (!(gameObj == null))
			{
				return PauseCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
			}
			return 0;
		}

		[IDTag(7)]
		public static int PauseCoroutines(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(352))
			{
				return WrappersManagerImpl.GetPatch(352).__Gen_Wrap_90(layer, tag);
			}
			if (!(_instance == null))
			{
				return _instance.PauseCoroutinesOnInstance(layer, tag);
			}
			return 0;
		}

		[IDTag(5)]
		public int PauseCoroutinesOnInstance(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(350))
			{
				return WrappersManagerImpl.GetPatch(350).__Gen_Wrap_89(this, layer, tag);
			}
			if (tag == null)
			{
				return PauseCoroutinesOnInstance(layer);
			}
			if (!_taggedProcesses.ContainsKey(tag) || !_layeredProcesses.ContainsKey(layer))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!_processLayers.ContainsKey(enumerator.Current) || _processLayers[enumerator.Current] != layer || CoindexIsNull(_handleToIndex[enumerator.Current]))
				{
					continue;
				}
				if (!SetPause(_handleToIndex[enumerator.Current], newPausedState: true))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += PauseCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		[IDTag(2)]
		public static int ResumeCoroutines()
		{
			if (WrappersManagerImpl.IsPatched(353))
			{
				return WrappersManagerImpl.GetPatch(353).__Gen_Wrap_104();
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance();
			}
			return 0;
		}

		[IDTag(4)]
		public int ResumeCoroutinesOnInstance()
		{
			if (WrappersManagerImpl.IsPatched(354))
			{
				return WrappersManagerImpl.GetPatch(354).__Gen_Wrap_88(this);
			}
			int num = 0;
			ProcessIndex processIndex = default;
			processIndex.i = 0;
			processIndex.seg = Segment.Update;
			while (processIndex.i < _nextUpdateProcessSlot)
			{
				if (UpdatePaused[processIndex.i] && UpdateProcesses[processIndex.i] != null)
				{
					UpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.LateUpdate;
			while (processIndex.i < _nextLateUpdateProcessSlot)
			{
				if (LateUpdatePaused[processIndex.i] && LateUpdateProcesses[processIndex.i] != null)
				{
					LateUpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.FixedUpdate;
			while (processIndex.i < _nextFixedUpdateProcessSlot)
			{
				if (FixedUpdatePaused[processIndex.i] && FixedUpdateProcesses[processIndex.i] != null)
				{
					FixedUpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.LateFixedUpdate;
			while (processIndex.i < _nextLateFixedUpdateProcessSlot)
			{
				if (LateFixedUpdatePaused[processIndex.i] && LateFixedUpdateProcesses[processIndex.i] != null)
				{
					LateFixedUpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.SlowUpdate;
			while (processIndex.i < _nextSlowUpdateProcessSlot)
			{
				if (SlowUpdatePaused[processIndex.i] && SlowUpdateProcesses[processIndex.i] != null)
				{
					SlowUpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.RealtimeUpdate;
			while (processIndex.i < _nextRealtimeUpdateProcessSlot)
			{
				if (RealtimeUpdatePaused[processIndex.i] && RealtimeUpdateProcesses[processIndex.i] != null)
				{
					RealtimeUpdatePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.EndOfFrame;
			while (processIndex.i < _nextEndOfFrameProcessSlot)
			{
				if (EndOfFramePaused[processIndex.i] && EndOfFrameProcesses[processIndex.i] != null)
				{
					EndOfFramePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			processIndex.i = 0;
			processIndex.seg = Segment.ManualTimeframe;
			while (processIndex.i < _nextManualTimeframeProcessSlot)
			{
				if (ManualTimeframePaused[processIndex.i] && ManualTimeframeProcesses[processIndex.i] != null)
				{
					ManualTimeframePaused[processIndex.i] = false;
					num++;
				}
				processIndex.i++;
			}
			Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (_handleToIndex.ContainsKey(enumerator.Current.Key))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += ResumeCoroutines(enumerator2.Current);
					}
				}
			}
			return num;
		}

		[IDTag(0)]
		public static int ResumeCoroutines(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(252))
			{
				return WrappersManagerImpl.GetPatch(252).__Gen_Wrap_49(handle);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(handle);
			}
			return 0;
		}

		[IDTag(3)]
		public static int ResumeCoroutines(params CoroutineHandle[] handles)
		{
			if (WrappersManagerImpl.IsPatched(355))
			{
				return WrappersManagerImpl.GetPatch(355).__Gen_Wrap_88(handles);
			}
			int num = 0;
			for (int i = 0; i < handles.Length; i++)
			{
				num += ((ActiveInstances[handles[i].Key] != null) ? GetInstance(handles[i].Key).ResumeCoroutinesOnInstance(handles[i]) : 0);
			}
			return num;
		}

		[IDTag(0)]
		public int ResumeCoroutinesOnInstance(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(250))
			{
				return WrappersManagerImpl.GetPatch(250).__Gen_Wrap_50(this, handle);
			}
			int num = 0;
			if (_handleToIndex.ContainsKey(handle) && !CoindexIsNull(_handleToIndex[handle]) && SetPause(_handleToIndex[handle], newPausedState: false))
			{
				num++;
			}
			if (Links.ContainsKey(handle))
			{
				HashSet<CoroutineHandle> hashSet = Links[handle];
				Links.Remove(handle);
				HashSet<CoroutineHandle>.Enumerator enumerator = hashSet.GetEnumerator();
				while (enumerator.MoveNext())
				{
					num += ResumeCoroutines(enumerator.Current);
				}
				Links.Add(handle, hashSet);
			}
			return num;
		}

		[IDTag(1)]
		public int ResumeCoroutinesOnInstance(IEnumerable<CoroutineHandle> handles)
		{
			if (WrappersManagerImpl.IsPatched(249))
			{
				return WrappersManagerImpl.GetPatch(249).__Gen_Wrap_53(this, handles);
			}
			int result = 0;
			IEnumerator<CoroutineHandle> enumerator = handles.GetEnumerator();
			while (!enumerator.MoveNext())
			{
				ResumeCoroutinesOnInstance(enumerator.Current);
			}
			return result;
		}

		[IDTag(4)]
		public static int ResumeCoroutines(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(356))
			{
				return WrappersManagerImpl.GetPatch(356).__Gen_Wrap_88(gameObj);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(gameObj.GetInstanceID());
			}
			return 0;
		}

		[IDTag(5)]
		public int ResumeCoroutinesOnInstance(GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(357))
			{
				return WrappersManagerImpl.GetPatch(357).__Gen_Wrap_53(this, gameObj);
			}
			if (!(gameObj == null))
			{
				return ResumeCoroutinesOnInstance(gameObj.GetInstanceID());
			}
			return 0;
		}

		[IDTag(5)]
		public static int ResumeCoroutines(int layer)
		{
			if (WrappersManagerImpl.IsPatched(358))
			{
				return WrappersManagerImpl.GetPatch(358).__Gen_Wrap_85(layer);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(layer);
			}
			return 0;
		}

		[IDTag(2)]
		public int ResumeCoroutinesOnInstance(int layer)
		{
			if (WrappersManagerImpl.IsPatched(315))
			{
				return WrappersManagerImpl.GetPatch(315).__Gen_Wrap_84(this, layer);
			}
			if (!_layeredProcesses.ContainsKey(layer))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _layeredProcesses[layer].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!CoindexIsNull(_handleToIndex[enumerator.Current]) && SetPause(_handleToIndex[enumerator.Current], newPausedState: false))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += ResumeCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		[IDTag(6)]
		public static int ResumeCoroutines(string tag)
		{
			if (WrappersManagerImpl.IsPatched(359))
			{
				return WrappersManagerImpl.GetPatch(359).__Gen_Wrap_88(tag);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(tag);
			}
			return 0;
		}

		[IDTag(6)]
		public int ResumeCoroutinesOnInstance(string tag)
		{
			if (WrappersManagerImpl.IsPatched(360))
			{
				return WrappersManagerImpl.GetPatch(360).__Gen_Wrap_53(this, tag);
			}
			if (tag == null || !_taggedProcesses.ContainsKey(tag))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!CoindexIsNull(_handleToIndex[enumerator.Current]) && SetPause(_handleToIndex[enumerator.Current], newPausedState: false))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += ResumeCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		[IDTag(7)]
		public static int ResumeCoroutines(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(361))
			{
				return WrappersManagerImpl.GetPatch(361).__Gen_Wrap_53(gameObj, tag);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
			}
			return 0;
		}

		[IDTag(7)]
		public int ResumeCoroutinesOnInstance(GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(362))
			{
				return WrappersManagerImpl.GetPatch(362).__Gen_Wrap_105(this, gameObj, tag);
			}
			if (!(gameObj == null))
			{
				return ResumeCoroutinesOnInstance(gameObj.GetInstanceID(), tag);
			}
			return 0;
		}

		[IDTag(1)]
		public static int ResumeCoroutines(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(313))
			{
				return WrappersManagerImpl.GetPatch(313).__Gen_Wrap_90(layer, tag);
			}
			if (!(_instance == null))
			{
				return _instance.ResumeCoroutinesOnInstance(layer, tag);
			}
			return 0;
		}

		[IDTag(3)]
		public int ResumeCoroutinesOnInstance(int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(314))
			{
				return WrappersManagerImpl.GetPatch(314).__Gen_Wrap_89(this, layer, tag);
			}
			if (tag == null)
			{
				return ResumeCoroutinesOnInstance(layer);
			}
			if (!_layeredProcesses.ContainsKey(layer) || !_taggedProcesses.ContainsKey(tag))
			{
				return 0;
			}
			int num = 0;
			HashSet<CoroutineHandle>.Enumerator enumerator = _taggedProcesses[tag].GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (CoindexIsNull(_handleToIndex[enumerator.Current]) || !_layeredProcesses[layer].Contains(enumerator.Current))
				{
					continue;
				}
				if (SetPause(_handleToIndex[enumerator.Current], newPausedState: false))
				{
					num++;
				}
				if (Links.ContainsKey(enumerator.Current))
				{
					HashSet<CoroutineHandle> hashSet = Links[enumerator.Current];
					Links.Remove(enumerator.Current);
					HashSet<CoroutineHandle>.Enumerator enumerator2 = hashSet.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						num += ResumeCoroutines(enumerator2.Current);
					}
					Links.Add(enumerator.Current, hashSet);
				}
			}
			return num;
		}

		public static string GetTag(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(363))
			{
				return WrappersManagerImpl.GetPatch(363).__Gen_Wrap_106(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (!(instance != null) || !instance._handleToIndex.ContainsKey(handle) || !instance._processTags.ContainsKey(handle))
			{
				return null;
			}
			return instance._processTags[handle];
		}

		public static int? GetLayer(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(364))
			{
				return WrappersManagerImpl.GetPatch(364).__Gen_Wrap_107(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (!(instance != null) || !instance._handleToIndex.ContainsKey(handle) || !instance._processLayers.ContainsKey(handle))
			{
				return null;
			}
			return instance._processLayers[handle];
		}

		public static string GetDebugName(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(365))
			{
				return WrappersManagerImpl.GetPatch(365).__Gen_Wrap_106(handle);
			}
			if (handle.Key == 0)
			{
				return "Uninitialized handle";
			}
			Timing instance = GetInstance(handle.Key);
			if (instance == null)
			{
				return "Invalid handle";
			}
			if (!instance._handleToIndex.ContainsKey(handle))
			{
				return "Expired coroutine";
			}
			return instance.CoindexPeek(instance._handleToIndex[handle]).ToString();
		}

		public static Segment GetSegment(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(366))
			{
				return WrappersManagerImpl.GetPatch(366).__Gen_Wrap_108(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (!(instance != null) || !instance._handleToIndex.ContainsKey(handle))
			{
				return Segment.Invalid;
			}
			return instance._handleToIndex[handle].seg;
		}

		public static bool SetTag(CoroutineHandle handle, string newTag, bool overwriteExisting = true)
		{
			if (WrappersManagerImpl.IsPatched(367))
			{
				return WrappersManagerImpl.GetPatch(367).__Gen_Wrap_109(handle, newTag, overwriteExisting);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance == null || !instance._handleToIndex.ContainsKey(handle) || instance.CoindexIsNull(instance._handleToIndex[handle]) || (!overwriteExisting && instance._processTags.ContainsKey(handle)))
			{
				return false;
			}
			instance.RemoveTagOnInstance(handle);
			instance.AddTagOnInstance(newTag, handle);
			return true;
		}

		public static bool SetLayer(CoroutineHandle handle, int newLayer, bool overwriteExisting = true)
		{
			if (WrappersManagerImpl.IsPatched(369))
			{
				return WrappersManagerImpl.GetPatch(369).__Gen_Wrap_110(handle, newLayer, overwriteExisting);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance == null || !instance._handleToIndex.ContainsKey(handle) || instance.CoindexIsNull(instance._handleToIndex[handle]) || (!overwriteExisting && instance._processLayers.ContainsKey(handle)))
			{
				return false;
			}
			instance.RemoveLayerOnInstance(handle);
			instance.AddLayerOnInstance(newLayer, handle);
			return true;
		}

		public static bool SetSegment(CoroutineHandle handle, Segment newSegment)
		{
			if (WrappersManagerImpl.IsPatched(371))
			{
				return WrappersManagerImpl.GetPatch(371).__Gen_Wrap_111(handle, newSegment);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance == null || !instance._handleToIndex.ContainsKey(handle) || instance.CoindexIsNull(instance._handleToIndex[handle]))
			{
				return false;
			}
			ProcessIndex coindex = instance._handleToIndex[handle];
			IEnumerator<float> enumerator = instance.CoindexExtract(coindex);
			bool newHeldState = instance.CoindexIsHeld(coindex);
			bool newPausedState = instance.CoindexIsPaused(coindex);
			if (enumerator.Current > instance.GetSegmentTime(coindex.seg))
			{
				enumerator = instance._InjectDelay(enumerator, enumerator.Current - instance.GetSegmentTime(coindex.seg));
			}
			instance.RunCoroutineInternal(enumerator, newSegment, 0, layerHasValue: false, null, handle, prewarm: false);
			coindex = instance._handleToIndex[handle];
			instance.SetHeld(coindex, newHeldState);
			instance.SetPause(coindex, newPausedState);
			return true;
		}

		public static bool RemoveTag(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(373))
			{
				return WrappersManagerImpl.GetPatch(373).__Gen_Wrap_35(handle);
			}
			return SetTag(handle, null);
		}

		public static bool RemoveLayer(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(374))
			{
				return WrappersManagerImpl.GetPatch(374).__Gen_Wrap_35(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance == null || !instance._handleToIndex.ContainsKey(handle) || instance.CoindexIsNull(instance._handleToIndex[handle]))
			{
				return false;
			}
			instance.RemoveLayerOnInstance(handle);
			return true;
		}

		public static bool IsRunning(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(143))
			{
				return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_35(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance != null && instance._handleToIndex.ContainsKey(handle))
			{
				return !instance.CoindexIsNull(instance._handleToIndex[handle]);
			}
			return false;
		}

		public static bool IsAliveAndPaused(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(375))
			{
				return WrappersManagerImpl.GetPatch(375).__Gen_Wrap_35(handle);
			}
			Timing instance = GetInstance(handle.Key);
			if (instance != null && instance._handleToIndex.ContainsKey(handle) && !instance.CoindexIsNull(instance._handleToIndex[handle]))
			{
				return instance.CoindexIsPaused(instance._handleToIndex[handle]);
			}
			return false;
		}

		private void AddTagOnInstance(string tag, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(254))
			{
				WrappersManagerImpl.GetPatch(254).__Gen_Wrap_54(this, tag, handle);
				return;
			}
			_processTags.Add(handle, tag);
			if (_taggedProcesses.ContainsKey(tag))
			{
				_taggedProcesses[tag].Add(handle);
				return;
			}
			_taggedProcesses.Add(tag, new HashSet<CoroutineHandle> { handle });
		}

		private void AddLayerOnInstance(int layer, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(255))
			{
				WrappersManagerImpl.GetPatch(255).__Gen_Wrap_55(this, layer, handle);
				return;
			}
			_processLayers.Add(handle, layer);
			if (_layeredProcesses.ContainsKey(layer))
			{
				_layeredProcesses[layer].Add(handle);
				return;
			}
			_layeredProcesses.Add(layer, new HashSet<CoroutineHandle> { handle });
		}

		private void RemoveTagOnInstance(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(368))
			{
				WrappersManagerImpl.GetPatch(368).__Gen_Wrap_48(this, handle);
			}
			else if (_processTags.ContainsKey(handle))
			{
				if (_taggedProcesses[_processTags[handle]].Count > 1)
				{
					_taggedProcesses[_processTags[handle]].Remove(handle);
				}
				else
				{
					_taggedProcesses.Remove(_processTags[handle]);
				}
				_processTags.Remove(handle);
			}
		}

		private void RemoveLayerOnInstance(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(370))
			{
				WrappersManagerImpl.GetPatch(370).__Gen_Wrap_48(this, handle);
			}
			else if (_processLayers.ContainsKey(handle))
			{
				if (_layeredProcesses[_processLayers[handle]].Count > 1)
				{
					_layeredProcesses[_processLayers[handle]].Remove(handle);
				}
				else
				{
					_layeredProcesses.Remove(_processLayers[handle]);
				}
				_processLayers.Remove(handle);
			}
		}

		private void RemoveGraffiti(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(239))
			{
				WrappersManagerImpl.GetPatch(239).__Gen_Wrap_48(this, handle);
				return;
			}
			if (_processLayers.ContainsKey(handle))
			{
				if (_layeredProcesses[_processLayers[handle]].Count > 1)
				{
					_layeredProcesses[_processLayers[handle]].Remove(handle);
				}
				else
				{
					_layeredProcesses.Remove(_processLayers[handle]);
				}
				_processLayers.Remove(handle);
			}
			if (_processTags.ContainsKey(handle))
			{
				if (_taggedProcesses[_processTags[handle]].Count > 1)
				{
					_taggedProcesses[_processTags[handle]].Remove(handle);
				}
				else
				{
					_taggedProcesses.Remove(_processTags[handle]);
				}
				_processTags.Remove(handle);
			}
		}

		private IEnumerator<float> CoindexExtract(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(372))
			{
				return WrappersManagerImpl.GetPatch(372).__Gen_Wrap_43(this, coindex);
			}
			switch (coindex.seg)
			{
			case Segment.Update:
			{
				IEnumerator<float> result8 = UpdateProcesses[coindex.i];
				UpdateProcesses[coindex.i] = null;
				return result8;
			}
			case Segment.LateUpdate:
			{
				IEnumerator<float> result7 = LateUpdateProcesses[coindex.i];
				LateUpdateProcesses[coindex.i] = null;
				return result7;
			}
			case Segment.SlowUpdate:
			{
				IEnumerator<float> result6 = SlowUpdateProcesses[coindex.i];
				SlowUpdateProcesses[coindex.i] = null;
				return result6;
			}
			case Segment.RealtimeUpdate:
			{
				IEnumerator<float> result5 = RealtimeUpdateProcesses[coindex.i];
				RealtimeUpdateProcesses[coindex.i] = null;
				return result5;
			}
			case Segment.FixedUpdate:
			{
				IEnumerator<float> result4 = FixedUpdateProcesses[coindex.i];
				FixedUpdateProcesses[coindex.i] = null;
				return result4;
			}
			case Segment.LateFixedUpdate:
			{
				IEnumerator<float> result3 = LateFixedUpdateProcesses[coindex.i];
				LateFixedUpdateProcesses[coindex.i] = null;
				return result3;
			}
			case Segment.EndOfFrame:
			{
				IEnumerator<float> result2 = EndOfFrameProcesses[coindex.i];
				EndOfFrameProcesses[coindex.i] = null;
				return result2;
			}
			case Segment.ManualTimeframe:
			{
				IEnumerator<float> result = ManualTimeframeProcesses[coindex.i];
				ManualTimeframeProcesses[coindex.i] = null;
				return result;
			}
			default:
				return null;
			}
		}

		private bool CoindexIsNull(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(146))
			{
				return WrappersManagerImpl.GetPatch(146).__Gen_Wrap_34(this, coindex);
			}
			return coindex.seg switch
			{
				Segment.Update => UpdateProcesses[coindex.i] == null, 
				Segment.LateUpdate => LateUpdateProcesses[coindex.i] == null, 
				Segment.SlowUpdate => SlowUpdateProcesses[coindex.i] == null, 
				Segment.RealtimeUpdate => RealtimeUpdateProcesses[coindex.i] == null, 
				Segment.FixedUpdate => FixedUpdateProcesses[coindex.i] == null, 
				Segment.LateFixedUpdate => LateFixedUpdateProcesses[coindex.i] == null, 
				Segment.EndOfFrame => EndOfFrameProcesses[coindex.i] == null, 
				Segment.ManualTimeframe => ManualTimeframeProcesses[coindex.i] == null, 
				_ => true, 
			};
		}

		private IEnumerator<float> CoindexPeek(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(226))
			{
				return WrappersManagerImpl.GetPatch(226).__Gen_Wrap_43(this, coindex);
			}
			return coindex.seg switch
			{
				Segment.Update => UpdateProcesses[coindex.i], 
				Segment.LateUpdate => LateUpdateProcesses[coindex.i], 
				Segment.SlowUpdate => SlowUpdateProcesses[coindex.i], 
				Segment.RealtimeUpdate => RealtimeUpdateProcesses[coindex.i], 
				Segment.FixedUpdate => FixedUpdateProcesses[coindex.i], 
				Segment.LateFixedUpdate => LateFixedUpdateProcesses[coindex.i], 
				Segment.EndOfFrame => EndOfFrameProcesses[coindex.i], 
				Segment.ManualTimeframe => ManualTimeframeProcesses[coindex.i], 
				_ => null, 
			};
		}

		[IDTag(1)]
		private bool Nullify(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(237))
			{
				return WrappersManagerImpl.GetPatch(237).__Gen_Wrap_42(this, handle);
			}
			return Nullify(_handleToIndex[handle]);
		}

		[IDTag(0)]
		private bool Nullify(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(238))
			{
				return WrappersManagerImpl.GetPatch(238).__Gen_Wrap_34(this, coindex);
			}
			switch (coindex.seg)
			{
			case Segment.Update:
			{
				bool result8 = UpdateProcesses[coindex.i] != null;
				UpdateProcesses[coindex.i] = null;
				return result8;
			}
			case Segment.LateUpdate:
			{
				bool result7 = LateUpdateProcesses[coindex.i] != null;
				LateUpdateProcesses[coindex.i] = null;
				return result7;
			}
			case Segment.SlowUpdate:
			{
				bool result6 = SlowUpdateProcesses[coindex.i] != null;
				SlowUpdateProcesses[coindex.i] = null;
				return result6;
			}
			case Segment.RealtimeUpdate:
			{
				bool result5 = RealtimeUpdateProcesses[coindex.i] != null;
				RealtimeUpdateProcesses[coindex.i] = null;
				return result5;
			}
			case Segment.FixedUpdate:
			{
				bool result4 = FixedUpdateProcesses[coindex.i] != null;
				FixedUpdateProcesses[coindex.i] = null;
				return result4;
			}
			case Segment.LateFixedUpdate:
			{
				bool result3 = LateFixedUpdateProcesses[coindex.i] != null;
				LateFixedUpdateProcesses[coindex.i] = null;
				return result3;
			}
			case Segment.EndOfFrame:
			{
				bool result2 = EndOfFrameProcesses[coindex.i] != null;
				EndOfFrameProcesses[coindex.i] = null;
				return result2;
			}
			case Segment.ManualTimeframe:
			{
				bool result = ManualTimeframeProcesses[coindex.i] != null;
				ManualTimeframeProcesses[coindex.i] = null;
				return result;
			}
			default:
				return false;
			}
		}

		private bool SetPause(ProcessIndex coindex, bool newPausedState)
		{
			if (WrappersManagerImpl.IsPatched(251))
			{
				return WrappersManagerImpl.GetPatch(251).__Gen_Wrap_47(this, coindex, newPausedState);
			}
			if (CoindexPeek(coindex) == null)
			{
				return false;
			}
			switch (coindex.seg)
			{
			case Segment.Update:
			{
				bool result7 = UpdatePaused[coindex.i];
				UpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && UpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					UpdateProcesses[coindex.i] = _InjectDelay(UpdateProcesses[coindex.i], UpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result7;
			}
			case Segment.LateUpdate:
			{
				bool result2 = LateUpdatePaused[coindex.i];
				LateUpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && LateUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					LateUpdateProcesses[coindex.i] = _InjectDelay(LateUpdateProcesses[coindex.i], LateUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result2;
			}
			case Segment.SlowUpdate:
			{
				bool result8 = SlowUpdatePaused[coindex.i];
				SlowUpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && SlowUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					SlowUpdateProcesses[coindex.i] = _InjectDelay(SlowUpdateProcesses[coindex.i], SlowUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result8;
			}
			case Segment.RealtimeUpdate:
			{
				bool result3 = RealtimeUpdatePaused[coindex.i];
				RealtimeUpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && RealtimeUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					RealtimeUpdateProcesses[coindex.i] = _InjectDelay(RealtimeUpdateProcesses[coindex.i], RealtimeUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result3;
			}
			case Segment.FixedUpdate:
			{
				bool result6 = FixedUpdatePaused[coindex.i];
				FixedUpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && FixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					FixedUpdateProcesses[coindex.i] = _InjectDelay(FixedUpdateProcesses[coindex.i], FixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result6;
			}
			case Segment.LateFixedUpdate:
			{
				bool result4 = LateFixedUpdatePaused[coindex.i];
				LateFixedUpdatePaused[coindex.i] = newPausedState;
				if (newPausedState && LateFixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					LateFixedUpdateProcesses[coindex.i] = _InjectDelay(LateFixedUpdateProcesses[coindex.i], LateFixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result4;
			}
			case Segment.EndOfFrame:
			{
				bool result5 = EndOfFramePaused[coindex.i];
				EndOfFramePaused[coindex.i] = newPausedState;
				if (newPausedState && EndOfFrameProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					EndOfFrameProcesses[coindex.i] = _InjectDelay(EndOfFrameProcesses[coindex.i], EndOfFrameProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result5;
			}
			case Segment.ManualTimeframe:
			{
				bool result = ManualTimeframePaused[coindex.i];
				ManualTimeframePaused[coindex.i] = newPausedState;
				if (newPausedState && ManualTimeframeProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					ManualTimeframeProcesses[coindex.i] = _InjectDelay(ManualTimeframeProcesses[coindex.i], ManualTimeframeProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result;
			}
			default:
				return false;
			}
		}

		private bool SetHeld(ProcessIndex coindex, bool newHeldState)
		{
			if (WrappersManagerImpl.IsPatched(225))
			{
				return WrappersManagerImpl.GetPatch(225).__Gen_Wrap_47(this, coindex, newHeldState);
			}
			if (CoindexPeek(coindex) == null)
			{
				return false;
			}
			switch (coindex.seg)
			{
			case Segment.Update:
			{
				bool result7 = UpdateHeld[coindex.i];
				UpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && UpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					UpdateProcesses[coindex.i] = _InjectDelay(UpdateProcesses[coindex.i], UpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result7;
			}
			case Segment.LateUpdate:
			{
				bool result2 = LateUpdateHeld[coindex.i];
				LateUpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && LateUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					LateUpdateProcesses[coindex.i] = _InjectDelay(LateUpdateProcesses[coindex.i], LateUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result2;
			}
			case Segment.SlowUpdate:
			{
				bool result8 = SlowUpdateHeld[coindex.i];
				SlowUpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && SlowUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					SlowUpdateProcesses[coindex.i] = _InjectDelay(SlowUpdateProcesses[coindex.i], SlowUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result8;
			}
			case Segment.RealtimeUpdate:
			{
				bool result3 = RealtimeUpdateHeld[coindex.i];
				RealtimeUpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && RealtimeUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					RealtimeUpdateProcesses[coindex.i] = _InjectDelay(RealtimeUpdateProcesses[coindex.i], RealtimeUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result3;
			}
			case Segment.FixedUpdate:
			{
				bool result6 = FixedUpdateHeld[coindex.i];
				FixedUpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && FixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					FixedUpdateProcesses[coindex.i] = _InjectDelay(FixedUpdateProcesses[coindex.i], FixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result6;
			}
			case Segment.LateFixedUpdate:
			{
				bool result4 = LateFixedUpdateHeld[coindex.i];
				LateFixedUpdateHeld[coindex.i] = newHeldState;
				if (newHeldState && LateFixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					LateFixedUpdateProcesses[coindex.i] = _InjectDelay(LateFixedUpdateProcesses[coindex.i], LateFixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result4;
			}
			case Segment.EndOfFrame:
			{
				bool result5 = EndOfFrameHeld[coindex.i];
				EndOfFrameHeld[coindex.i] = newHeldState;
				if (newHeldState && EndOfFrameProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					EndOfFrameProcesses[coindex.i] = _InjectDelay(EndOfFrameProcesses[coindex.i], EndOfFrameProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result5;
			}
			case Segment.ManualTimeframe:
			{
				bool result = ManualTimeframeHeld[coindex.i];
				ManualTimeframeHeld[coindex.i] = newHeldState;
				if (newHeldState && ManualTimeframeProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					ManualTimeframeProcesses[coindex.i] = _InjectDelay(ManualTimeframeProcesses[coindex.i], ManualTimeframeProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return result;
			}
			default:
				return false;
			}
		}

		private IEnumerator<float> CreateHold(ProcessIndex coindex, IEnumerator<float> coptr)
		{
			if (WrappersManagerImpl.IsPatched(376))
			{
				return WrappersManagerImpl.GetPatch(376).__Gen_Wrap_112(this, coindex, coptr);
			}
			if (CoindexPeek(coindex) == null)
			{
				return null;
			}
			switch (coindex.seg)
			{
			case Segment.Update:
				UpdateHeld[coindex.i] = true;
				if (UpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(UpdateProcesses[coindex.i], UpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.LateUpdate:
				LateUpdateHeld[coindex.i] = true;
				if (LateUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(LateUpdateProcesses[coindex.i], LateUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.SlowUpdate:
				SlowUpdateHeld[coindex.i] = true;
				if (SlowUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(SlowUpdateProcesses[coindex.i], SlowUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.RealtimeUpdate:
				RealtimeUpdateHeld[coindex.i] = true;
				if (RealtimeUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(RealtimeUpdateProcesses[coindex.i], RealtimeUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.FixedUpdate:
				FixedUpdateHeld[coindex.i] = true;
				if (FixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(FixedUpdateProcesses[coindex.i], FixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.LateFixedUpdate:
				LateFixedUpdateHeld[coindex.i] = true;
				if (LateFixedUpdateProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(LateFixedUpdateProcesses[coindex.i], LateFixedUpdateProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.EndOfFrame:
				EndOfFrameHeld[coindex.i] = true;
				if (EndOfFrameProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(EndOfFrameProcesses[coindex.i], EndOfFrameProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			case Segment.ManualTimeframe:
				ManualTimeframeHeld[coindex.i] = true;
				if (ManualTimeframeProcesses[coindex.i].Current > GetSegmentTime(coindex.seg))
				{
					coptr = _InjectDelay(ManualTimeframeProcesses[coindex.i], ManualTimeframeProcesses[coindex.i].Current - GetSegmentTime(coindex.seg));
				}
				return coptr;
			default:
				return coptr;
			}
		}

		private bool CoindexIsPaused(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(269))
			{
				return WrappersManagerImpl.GetPatch(269).__Gen_Wrap_34(this, coindex);
			}
			return coindex.seg switch
			{
				Segment.Update => UpdatePaused[coindex.i], 
				Segment.LateUpdate => LateUpdatePaused[coindex.i], 
				Segment.SlowUpdate => SlowUpdatePaused[coindex.i], 
				Segment.RealtimeUpdate => RealtimeUpdatePaused[coindex.i], 
				Segment.FixedUpdate => FixedUpdatePaused[coindex.i], 
				Segment.LateFixedUpdate => LateFixedUpdatePaused[coindex.i], 
				Segment.EndOfFrame => EndOfFramePaused[coindex.i], 
				Segment.ManualTimeframe => ManualTimeframePaused[coindex.i], 
				_ => false, 
			};
		}

		private bool CoindexIsHeld(ProcessIndex coindex)
		{
			if (WrappersManagerImpl.IsPatched(270))
			{
				return WrappersManagerImpl.GetPatch(270).__Gen_Wrap_34(this, coindex);
			}
			return coindex.seg switch
			{
				Segment.Update => UpdateHeld[coindex.i], 
				Segment.LateUpdate => LateUpdateHeld[coindex.i], 
				Segment.SlowUpdate => SlowUpdateHeld[coindex.i], 
				Segment.RealtimeUpdate => RealtimeUpdateHeld[coindex.i], 
				Segment.FixedUpdate => FixedUpdateHeld[coindex.i], 
				Segment.LateFixedUpdate => LateFixedUpdateHeld[coindex.i], 
				Segment.EndOfFrame => EndOfFrameHeld[coindex.i], 
				Segment.ManualTimeframe => ManualTimeframeHeld[coindex.i], 
				_ => false, 
			};
		}

		private void CoindexReplace(ProcessIndex coindex, IEnumerator<float> replacement)
		{
			if (WrappersManagerImpl.IsPatched(267))
			{
				WrappersManagerImpl.GetPatch(267).__Gen_Wrap_58(this, coindex, replacement);
				return;
			}
			switch (coindex.seg)
			{
			case Segment.Update:
				UpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.LateUpdate:
				LateUpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.SlowUpdate:
				SlowUpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.RealtimeUpdate:
				RealtimeUpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.FixedUpdate:
				FixedUpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.LateFixedUpdate:
				LateFixedUpdateProcesses[coindex.i] = replacement;
				break;
			case Segment.EndOfFrame:
				EndOfFrameProcesses[coindex.i] = replacement;
				break;
			case Segment.ManualTimeframe:
				ManualTimeframeProcesses[coindex.i] = replacement;
				break;
			}
		}

		[IDTag(1)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine)
		{
			if (WrappersManagerImpl.IsPatched(377))
			{
				return WrappersManagerImpl.GetPatch(377).__Gen_Wrap_15(newCoroutine);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, CurrentCoroutine.Segment), warnOnIssue: true);
		}

		[IDTag(2)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, string tag)
		{
			if (WrappersManagerImpl.IsPatched(380))
			{
				return WrappersManagerImpl.GetPatch(380).__Gen_Wrap_115(newCoroutine, tag);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, CurrentCoroutine.Segment, tag), warnOnIssue: true);
		}

		[IDTag(3)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, int layer)
		{
			if (WrappersManagerImpl.IsPatched(381))
			{
				return WrappersManagerImpl.GetPatch(381).__Gen_Wrap_116(newCoroutine, layer);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, CurrentCoroutine.Segment, layer), warnOnIssue: true);
		}

		[IDTag(4)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(382))
			{
				return WrappersManagerImpl.GetPatch(382).__Gen_Wrap_117(newCoroutine, layer, tag);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, CurrentCoroutine.Segment, layer, tag), warnOnIssue: true);
		}

		[IDTag(5)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(383))
			{
				return WrappersManagerImpl.GetPatch(383).__Gen_Wrap_44(newCoroutine, segment);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, segment), warnOnIssue: true);
		}

		[IDTag(6)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, Segment segment, string tag)
		{
			if (WrappersManagerImpl.IsPatched(384))
			{
				return WrappersManagerImpl.GetPatch(384).__Gen_Wrap_118(newCoroutine, segment, tag);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, segment, tag), warnOnIssue: true);
		}

		[IDTag(7)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, Segment segment, int layer)
		{
			if (WrappersManagerImpl.IsPatched(385))
			{
				return WrappersManagerImpl.GetPatch(385).__Gen_Wrap_119(newCoroutine, segment, layer);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, segment, layer), warnOnIssue: true);
		}

		[IDTag(8)]
		public static float WaitUntilDone(IEnumerator<float> newCoroutine, Segment segment, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(386))
			{
				return WrappersManagerImpl.GetPatch(386).__Gen_Wrap_120(newCoroutine, segment, layer, tag);
			}
			return WaitUntilDone(RunCoroutine(newCoroutine, segment, layer, tag), warnOnIssue: true);
		}

		[IDTag(9)]
		public static float WaitUntilDone(CoroutineHandle otherCoroutine)
		{
			if (WrappersManagerImpl.IsPatched(387))
			{
				return WrappersManagerImpl.GetPatch(387).__Gen_Wrap_121(otherCoroutine);
			}
			return WaitUntilDone(otherCoroutine, warnOnIssue: true);
		}

		[IDTag(0)]
		public static float WaitUntilDone(CoroutineHandle otherCoroutine, bool warnOnIssue)
		{
			if (WrappersManagerImpl.IsPatched(379))
			{
				return WrappersManagerImpl.GetPatch(379).__Gen_Wrap_114(otherCoroutine, warnOnIssue);
			}
			Timing instance = GetInstance(otherCoroutine.Key);
			if (instance != null && instance._handleToIndex.ContainsKey(otherCoroutine))
			{
				if (instance.CoindexIsNull(instance._handleToIndex[otherCoroutine]))
				{
					return 0f;
				}
				if (!instance._waitingTriggers.ContainsKey(otherCoroutine))
				{
					instance.CoindexReplace(instance._handleToIndex[otherCoroutine], instance._StartWhenDone(otherCoroutine, instance.CoindexPeek(instance._handleToIndex[otherCoroutine])));
					instance._waitingTriggers.Add(otherCoroutine, new HashSet<CoroutineHandle>());
				}
				if (instance.currentCoroutine == otherCoroutine)
				{
					return float.NegativeInfinity;
				}
				if (!instance.currentCoroutine.IsValid)
				{
					return float.NegativeInfinity;
				}
				instance._waitingTriggers[otherCoroutine].Add(instance.currentCoroutine);
				if (!instance._allWaiting.Contains(instance.currentCoroutine))
				{
					instance._allWaiting.Add(instance.currentCoroutine);
				}
				instance.SetHeld(instance._handleToIndex[instance.currentCoroutine], newHeldState: true);
				instance.SwapToLast(otherCoroutine, instance.currentCoroutine);
				return float.NaN;
			}
			return 0f;
		}

		[IDTag(0)]
		public static void WaitForOtherHandles(CoroutineHandle handle, CoroutineHandle otherHandle, bool warnOnIssue = true)
		{
			if (WrappersManagerImpl.IsPatched(257))
			{
				WrappersManagerImpl.GetPatch(257).__Gen_Wrap_60(handle, otherHandle, warnOnIssue);
			}
			else
			{
				if (!IsRunning(handle) || !IsRunning(otherHandle) || handle == otherHandle || handle.Key != otherHandle.Key)
				{
					return;
				}
				Timing instance = GetInstance(handle.Key);
				if (instance != null && instance._handleToIndex.ContainsKey(handle) && instance._handleToIndex.ContainsKey(otherHandle) && !instance.CoindexIsNull(instance._handleToIndex[otherHandle]))
				{
					if (!instance._waitingTriggers.ContainsKey(otherHandle))
					{
						instance.CoindexReplace(instance._handleToIndex[otherHandle], instance._StartWhenDone(otherHandle, instance.CoindexPeek(instance._handleToIndex[otherHandle])));
						instance._waitingTriggers.Add(otherHandle, new HashSet<CoroutineHandle>());
					}
					instance._waitingTriggers[otherHandle].Add(handle);
					if (!instance._allWaiting.Contains(handle))
					{
						instance._allWaiting.Add(handle);
					}
					instance.SetHeld(instance._handleToIndex[handle], newHeldState: true);
					instance.SwapToLast(otherHandle, handle);
				}
			}
		}

		[IDTag(1)]
		public static void WaitForOtherHandles(CoroutineHandle handle, IEnumerable<CoroutineHandle> otherHandles, bool warnOnIssue = true)
		{
			if (WrappersManagerImpl.IsPatched(271))
			{
				WrappersManagerImpl.GetPatch(271).__Gen_Wrap_63(handle, otherHandles, warnOnIssue);
			}
			else
			{
				if (!IsRunning(handle))
				{
					return;
				}
				Timing instance = GetInstance(handle.Key);
				IEnumerator<CoroutineHandle> enumerator = otherHandles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (IsRunning(enumerator.Current) && !(handle == enumerator.Current) && handle.Key == enumerator.Current.Key)
					{
						if (!instance._waitingTriggers.ContainsKey(enumerator.Current))
						{
							instance.CoindexReplace(instance._handleToIndex[enumerator.Current], instance._StartWhenDone(enumerator.Current, instance.CoindexPeek(instance._handleToIndex[enumerator.Current])));
							instance._waitingTriggers.Add(enumerator.Current, new HashSet<CoroutineHandle>());
						}
						instance._waitingTriggers[enumerator.Current].Add(handle);
						if (!instance._allWaiting.Contains(handle))
						{
							instance._allWaiting.Add(handle);
						}
						instance.SetHeld(instance._handleToIndex[handle], newHeldState: true);
						instance.SwapToLast(enumerator.Current, handle);
					}
				}
			}
		}

		private void SwapToLast(CoroutineHandle firstHandle, CoroutineHandle lastHandle)
		{
			if (WrappersManagerImpl.IsPatched(268))
			{
				WrappersManagerImpl.GetPatch(268).__Gen_Wrap_59(this, firstHandle, lastHandle);
			}
			else
			{
				if (firstHandle.Key != lastHandle.Key)
				{
					return;
				}
				ProcessIndex processIndex = _handleToIndex[firstHandle];
				ProcessIndex processIndex2 = _handleToIndex[lastHandle];
				if (processIndex.seg != processIndex2.seg || processIndex.i <= processIndex2.i)
				{
					return;
				}
				IEnumerator<float> replacement = CoindexPeek(processIndex);
				CoindexReplace(processIndex, CoindexPeek(processIndex2));
				CoindexReplace(processIndex2, replacement);
				_indexToHandle[processIndex] = lastHandle;
				_indexToHandle[processIndex2] = firstHandle;
				_handleToIndex[firstHandle] = processIndex2;
				_handleToIndex[lastHandle] = processIndex;
				bool newPausedState = SetPause(processIndex, CoindexIsPaused(processIndex2));
				SetPause(processIndex2, newPausedState);
				newPausedState = SetHeld(processIndex, CoindexIsHeld(processIndex2));
				SetHeld(processIndex2, newPausedState);
				if (_waitingTriggers.ContainsKey(lastHandle))
				{
					HashSet<CoroutineHandle>.Enumerator enumerator = _waitingTriggers[lastHandle].GetEnumerator();
					while (enumerator.MoveNext())
					{
						SwapToLast(lastHandle, enumerator.Current);
					}
				}
				if (!_allWaiting.Contains(firstHandle))
				{
					return;
				}
				Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator2 = _waitingTriggers.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					HashSet<CoroutineHandle>.Enumerator enumerator3 = enumerator2.Current.Value.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current == firstHandle)
						{
							SwapToLast(enumerator2.Current.Key, firstHandle);
						}
					}
				}
			}
		}

		[IteratorStateMachine(typeof(<_StartWhenDone>d__270))]
		[IDTag(0)]
		private IEnumerator<float> _StartWhenDone(CoroutineHandle handle, IEnumerator<float> proc)
		{
			if (WrappersManagerImpl.IsPatched(259))
			{
				return WrappersManagerImpl.GetPatch(259).__Gen_Wrap_57(this, handle, proc);
			}
			return new <_StartWhenDone>d__270(0)
			{
				<>4__this = this,
				handle = handle,
				proc = proc
			};
		}

		private void CloseWaitingProcess(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(223))
			{
				WrappersManagerImpl.GetPatch(223).__Gen_Wrap_48(this, handle);
			}
			else
			{
				if (!_waitingTriggers.ContainsKey(handle))
				{
					return;
				}
				HashSet<CoroutineHandle>.Enumerator enumerator = _waitingTriggers[handle].GetEnumerator();
				_waitingTriggers.Remove(handle);
				while (enumerator.MoveNext())
				{
					if (_handleToIndex.ContainsKey(enumerator.Current) && !HandleIsInWaitingList(enumerator.Current))
					{
						SetHeld(_handleToIndex[enumerator.Current], newHeldState: false);
						_allWaiting.Remove(enumerator.Current);
					}
				}
			}
		}

		private bool HandleIsInWaitingList(CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(224))
			{
				return WrappersManagerImpl.GetPatch(224).__Gen_Wrap_42(this, handle);
			}
			Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = _waitingTriggers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Contains(handle))
				{
					return true;
				}
			}
			return false;
		}

		private static IEnumerator<float> ReturnTmpRefForRepFunc(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(233))
			{
				return WrappersManagerImpl.GetPatch(233).__Gen_Wrap_37(coptr, handle);
			}
			return _tmpRef as IEnumerator<float>;
		}

		[IDTag(10)]
		public static float WaitUntilDone(AsyncOperation operation)
		{
			if (WrappersManagerImpl.IsPatched(388))
			{
				return WrappersManagerImpl.GetPatch(388).__Gen_Wrap_15(operation);
			}
			if (operation == null || operation.isDone)
			{
				return float.NaN;
			}
			CoroutineHandle key = CurrentCoroutine;
			Timing instance = GetInstance(CurrentCoroutine.Key);
			if (instance == null)
			{
				return float.NaN;
			}
			_tmpRef = _StartWhenDone(operation, instance.CoindexPeek(instance._handleToIndex[key]));
			ReplacementFunction = ReturnTmpRefForRepFunc;
			return float.NaN;
		}

		[IteratorStateMachine(typeof(<_StartWhenDone>d__275))]
		[IDTag(1)]
		private static IEnumerator<float> _StartWhenDone(AsyncOperation operation, IEnumerator<float> pausedProc)
		{
			if (WrappersManagerImpl.IsPatched(389))
			{
				return WrappersManagerImpl.GetPatch(389).__Gen_Wrap_29(operation, pausedProc);
			}
			return new <_StartWhenDone>d__275(0)
			{
				operation = operation,
				pausedProc = pausedProc
			};
		}

		[IDTag(11)]
		public static float WaitUntilDone(CustomYieldInstruction operation)
		{
			if (WrappersManagerImpl.IsPatched(396))
			{
				return WrappersManagerImpl.GetPatch(396).__Gen_Wrap_15(operation);
			}
			if (operation == null || !operation.keepWaiting)
			{
				return float.NaN;
			}
			CoroutineHandle key = CurrentCoroutine;
			Timing instance = GetInstance(CurrentCoroutine.Key);
			if (instance == null)
			{
				return float.NaN;
			}
			_tmpRef = _StartWhenDone(operation, instance.CoindexPeek(instance._handleToIndex[key]));
			ReplacementFunction = ReturnTmpRefForRepFunc;
			return float.NaN;
		}

		[IteratorStateMachine(typeof(<_StartWhenDone>d__277))]
		[IDTag(2)]
		private static IEnumerator<float> _StartWhenDone(CustomYieldInstruction operation, IEnumerator<float> pausedProc)
		{
			if (WrappersManagerImpl.IsPatched(397))
			{
				return WrappersManagerImpl.GetPatch(397).__Gen_Wrap_29(operation, pausedProc);
			}
			return new <_StartWhenDone>d__277(0)
			{
				operation = operation,
				pausedProc = pausedProc
			};
		}

		public static float WaitUntilTrue(Func<bool> evaluatorFunc)
		{
			if (WrappersManagerImpl.IsPatched(404))
			{
				return WrappersManagerImpl.GetPatch(404).__Gen_Wrap_15(evaluatorFunc);
			}
			if (evaluatorFunc == null || evaluatorFunc())
			{
				return float.NaN;
			}
			_tmpRef = evaluatorFunc;
			ReplacementFunction = WaitUntilTrueHelper;
			return float.NaN;
		}

		private static IEnumerator<float> WaitUntilTrueHelper(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(405))
			{
				return WrappersManagerImpl.GetPatch(405).__Gen_Wrap_37(coptr, handle);
			}
			return _StartWhenDone(_tmpRef as Func<bool>, continueOn: false, coptr);
		}

		public static float WaitUntilFalse(Func<bool> evaluatorFunc)
		{
			if (WrappersManagerImpl.IsPatched(413))
			{
				return WrappersManagerImpl.GetPatch(413).__Gen_Wrap_15(evaluatorFunc);
			}
			if (evaluatorFunc == null || !evaluatorFunc())
			{
				return float.NaN;
			}
			_tmpRef = evaluatorFunc;
			ReplacementFunction = WaitUntilFalseHelper;
			return float.NaN;
		}

		private static IEnumerator<float> WaitUntilFalseHelper(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(414))
			{
				return WrappersManagerImpl.GetPatch(414).__Gen_Wrap_37(coptr, handle);
			}
			return _StartWhenDone(_tmpRef as Func<bool>, continueOn: true, coptr);
		}

		[IteratorStateMachine(typeof(<_StartWhenDone>d__282))]
		[IDTag(3)]
		private static IEnumerator<float> _StartWhenDone(Func<bool> evaluatorFunc, bool continueOn, IEnumerator<float> pausedProc)
		{
			if (WrappersManagerImpl.IsPatched(406))
			{
				return WrappersManagerImpl.GetPatch(406).__Gen_Wrap_122(evaluatorFunc, continueOn, pausedProc);
			}
			return new <_StartWhenDone>d__282(0)
			{
				evaluatorFunc = evaluatorFunc,
				continueOn = continueOn,
				pausedProc = pausedProc
			};
		}

		[IteratorStateMachine(typeof(<_InjectDelay>d__283))]
		private IEnumerator<float> _InjectDelay(IEnumerator<float> proc, float waitTime)
		{
			if (WrappersManagerImpl.IsPatched(228))
			{
				return WrappersManagerImpl.GetPatch(228).__Gen_Wrap_46(this, proc, waitTime);
			}
			return new <_InjectDelay>d__283(0)
			{
				<>4__this = this,
				proc = proc,
				waitTime = waitTime
			};
		}

		public bool LockCoroutine(CoroutineHandle coroutine, CoroutineHandle key)
		{
			if (WrappersManagerImpl.IsPatched(415))
			{
				return WrappersManagerImpl.GetPatch(415).__Gen_Wrap_123(this, coroutine, key);
			}
			if (coroutine.Key != _instanceID || key == default(CoroutineHandle) || key.Key != 0)
			{
				return false;
			}
			if (!_waitingTriggers.ContainsKey(key))
			{
				_waitingTriggers.Add(key, new HashSet<CoroutineHandle> { coroutine });
			}
			else
			{
				_waitingTriggers[key].Add(coroutine);
			}
			_allWaiting.Add(coroutine);
			SetHeld(_handleToIndex[coroutine], newHeldState: true);
			return true;
		}

		public bool UnlockCoroutine(CoroutineHandle coroutine, CoroutineHandle key)
		{
			if (WrappersManagerImpl.IsPatched(416))
			{
				return WrappersManagerImpl.GetPatch(416).__Gen_Wrap_123(this, coroutine, key);
			}
			if (coroutine.Key != _instanceID || key == default(CoroutineHandle) || !_handleToIndex.ContainsKey(coroutine) || !_waitingTriggers.ContainsKey(key))
			{
				return false;
			}
			if (_waitingTriggers[key].Count == 1)
			{
				_waitingTriggers.Remove(key);
			}
			else
			{
				_waitingTriggers[key].Remove(coroutine);
			}
			if (!HandleIsInWaitingList(coroutine))
			{
				SetHeld(_handleToIndex[coroutine], newHeldState: false);
				_allWaiting.Remove(coroutine);
			}
			return true;
		}

		public static int LinkCoroutines(CoroutineHandle master, CoroutineHandle slave)
		{
			if (WrappersManagerImpl.IsPatched(417))
			{
				return WrappersManagerImpl.GetPatch(417).__Gen_Wrap_124(master, slave);
			}
			if (!IsRunning(slave) || !master.IsValid)
			{
				return 0;
			}
			if (!IsRunning(master))
			{
				KillCoroutines(slave);
				return 1;
			}
			if (Links.ContainsKey(master))
			{
				if (!Links[master].Contains(slave))
				{
					Links[master].Add(slave);
					return 1;
				}
				return 0;
			}
			Links.Add(master, new HashSet<CoroutineHandle> { slave });
			return 1;
		}

		public static int UnlinkCoroutines(CoroutineHandle master, CoroutineHandle slave, bool twoWay = false)
		{
			if (WrappersManagerImpl.IsPatched(418))
			{
				return WrappersManagerImpl.GetPatch(418).__Gen_Wrap_125(master, slave, twoWay);
			}
			int num = 0;
			if (Links.ContainsKey(master) && Links[master].Contains(slave))
			{
				if (Links[master].Count <= 1)
				{
					Links.Remove(master);
				}
				else
				{
					Links[master].Remove(slave);
				}
				num++;
			}
			if (twoWay && Links.ContainsKey(slave) && Links[slave].Contains(master))
			{
				if (Links[slave].Count <= 1)
				{
					Links.Remove(slave);
				}
				else
				{
					Links[slave].Remove(master);
				}
				num++;
			}
			return num;
		}

		[Obsolete("Use Timing.CurrentCoroutine instead.", false)]
		public static float GetMyHandle(Action<CoroutineHandle> reciever)
		{
			if (WrappersManagerImpl.IsPatched(419))
			{
				return WrappersManagerImpl.GetPatch(419).__Gen_Wrap_15(reciever);
			}
			_tmpRef = reciever;
			ReplacementFunction = GetHandleHelper;
			return float.NaN;
		}

		private static IEnumerator<float> GetHandleHelper(IEnumerator<float> input, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(420))
			{
				return WrappersManagerImpl.GetPatch(420).__Gen_Wrap_37(input, handle);
			}
			if (_tmpRef is Action<CoroutineHandle> action)
			{
				action(handle);
			}
			return input;
		}

		[IDTag(0)]
		public static float SwitchCoroutine(Segment newSegment)
		{
			if (WrappersManagerImpl.IsPatched(421))
			{
				return WrappersManagerImpl.GetPatch(421).__Gen_Wrap_126(newSegment);
			}
			_tmpSegment = newSegment;
			ReplacementFunction = SwitchCoroutineRepS;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepS(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(422))
			{
				return WrappersManagerImpl.GetPatch(422).__Gen_Wrap_37(coptr, handle);
			}
			GetInstance(handle.Key).RunCoroutineInternal(coptr, _tmpSegment, 0, layerHasValue: false, null, handle, prewarm: false);
			return null;
		}

		[IDTag(1)]
		public static float SwitchCoroutine(Segment newSegment, string newTag)
		{
			if (WrappersManagerImpl.IsPatched(423))
			{
				return WrappersManagerImpl.GetPatch(423).__Gen_Wrap_127(newSegment, newTag);
			}
			_tmpSegment = newSegment;
			_tmpRef = newTag;
			ReplacementFunction = SwitchCoroutineRepST;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepST(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(424))
			{
				return WrappersManagerImpl.GetPatch(424).__Gen_Wrap_37(coptr, handle);
			}
			Timing instance = GetInstance(handle.Key);
			instance.RemoveTagOnInstance(handle);
			if (_tmpRef is string)
			{
				instance.AddTagOnInstance((string)_tmpRef, handle);
			}
			instance.RunCoroutineInternal(coptr, _tmpSegment, 0, layerHasValue: false, null, handle, prewarm: false);
			return null;
		}

		[IDTag(2)]
		public static float SwitchCoroutine(Segment newSegment, int newLayer)
		{
			if (WrappersManagerImpl.IsPatched(425))
			{
				return WrappersManagerImpl.GetPatch(425).__Gen_Wrap_128(newSegment, newLayer);
			}
			_tmpSegment = newSegment;
			_tmpInt = newLayer;
			ReplacementFunction = SwitchCoroutineRepSL;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepSL(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(426))
			{
				return WrappersManagerImpl.GetPatch(426).__Gen_Wrap_37(coptr, handle);
			}
			Timing instance = GetInstance(handle.Key);
			RemoveLayer(handle);
			instance.AddLayerOnInstance(_tmpInt, handle);
			instance.RunCoroutineInternal(coptr, _tmpSegment, _tmpInt, layerHasValue: false, null, handle, prewarm: false);
			return null;
		}

		[IDTag(3)]
		public static float SwitchCoroutine(Segment newSegment, int newLayer, string newTag)
		{
			if (WrappersManagerImpl.IsPatched(427))
			{
				return WrappersManagerImpl.GetPatch(427).__Gen_Wrap_129(newSegment, newLayer, newTag);
			}
			_tmpSegment = newSegment;
			_tmpInt = newLayer;
			_tmpRef = newTag;
			ReplacementFunction = SwitchCoroutineRepSLT;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepSLT(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(428))
			{
				return WrappersManagerImpl.GetPatch(428).__Gen_Wrap_37(coptr, handle);
			}
			Timing instance = GetInstance(handle.Key);
			instance.RemoveTagOnInstance(handle);
			if (_tmpRef is string)
			{
				instance.AddTagOnInstance((string)_tmpRef, handle);
			}
			RemoveLayer(handle);
			instance.AddLayerOnInstance(_tmpInt, handle);
			instance.RunCoroutineInternal(coptr, _tmpSegment, _tmpInt, layerHasValue: false, null, handle, prewarm: false);
			return null;
		}

		[IDTag(4)]
		public static float SwitchCoroutine(string newTag)
		{
			if (WrappersManagerImpl.IsPatched(429))
			{
				return WrappersManagerImpl.GetPatch(429).__Gen_Wrap_15(newTag);
			}
			_tmpRef = newTag;
			ReplacementFunction = SwitchCoroutineRepT;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepT(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(430))
			{
				return WrappersManagerImpl.GetPatch(430).__Gen_Wrap_37(coptr, handle);
			}
			Timing instance = GetInstance(handle.Key);
			instance.RemoveTagOnInstance(handle);
			if (_tmpRef is string)
			{
				instance.AddTagOnInstance((string)_tmpRef, handle);
			}
			return coptr;
		}

		[IDTag(5)]
		public static float SwitchCoroutine(int newLayer)
		{
			if (WrappersManagerImpl.IsPatched(431))
			{
				return WrappersManagerImpl.GetPatch(431).__Gen_Wrap_130(newLayer);
			}
			_tmpInt = newLayer;
			ReplacementFunction = SwitchCoroutineRepL;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepL(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(432))
			{
				return WrappersManagerImpl.GetPatch(432).__Gen_Wrap_37(coptr, handle);
			}
			RemoveLayer(handle);
			GetInstance(handle.Key).AddLayerOnInstance(_tmpInt, handle);
			return coptr;
		}

		[IDTag(6)]
		public static float SwitchCoroutine(int newLayer, string newTag)
		{
			if (WrappersManagerImpl.IsPatched(433))
			{
				return WrappersManagerImpl.GetPatch(433).__Gen_Wrap_131(newLayer, newTag);
			}
			_tmpInt = newLayer;
			_tmpRef = newTag;
			ReplacementFunction = SwitchCoroutineRepLT;
			return float.NaN;
		}

		private static IEnumerator<float> SwitchCoroutineRepLT(IEnumerator<float> coptr, CoroutineHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(434))
			{
				return WrappersManagerImpl.GetPatch(434).__Gen_Wrap_37(coptr, handle);
			}
			Timing instance = GetInstance(handle.Key);
			instance.RemoveLayerOnInstance(handle);
			instance.AddLayerOnInstance(_tmpInt, handle);
			instance.RemoveTagOnInstance(handle);
			if (_tmpRef is string)
			{
				instance.AddTagOnInstance((string)_tmpRef, handle);
			}
			return coptr;
		}

		[IDTag(0)]
		public static CoroutineHandle CallDelayed(float delay, Action action)
		{
			if (WrappersManagerImpl.IsPatched(435))
			{
				return WrappersManagerImpl.GetPatch(435).__Gen_Wrap_133(delay, action);
			}
			if (action != null)
			{
				return RunCoroutine(Instance._DelayedCall(delay, action, null));
			}
			return default;
		}

		[IDTag(0)]
		public CoroutineHandle CallDelayedOnInstance(float delay, Action action)
		{
			if (WrappersManagerImpl.IsPatched(443))
			{
				return WrappersManagerImpl.GetPatch(443).__Gen_Wrap_134(this, delay, action);
			}
			if (action != null)
			{
				return RunCoroutineOnInstance(_DelayedCall(delay, action, null));
			}
			return default;
		}

		[IDTag(1)]
		public static CoroutineHandle CallDelayed(float delay, Action action, GameObject gameObject)
		{
			if (WrappersManagerImpl.IsPatched(444))
			{
				return WrappersManagerImpl.GetPatch(444).__Gen_Wrap_135(delay, action, gameObject);
			}
			if (action != null)
			{
				return RunCoroutine(Instance._DelayedCall(delay, action, gameObject), gameObject);
			}
			return default;
		}

		[IDTag(1)]
		public CoroutineHandle CallDelayedOnInstance(float delay, Action action, GameObject gameObject)
		{
			if (WrappersManagerImpl.IsPatched(445))
			{
				return WrappersManagerImpl.GetPatch(445).__Gen_Wrap_136(this, delay, action, gameObject);
			}
			if (action != null)
			{
				return RunCoroutineOnInstance(_DelayedCall(delay, action, gameObject), gameObject);
			}
			return default;
		}

		[IteratorStateMachine(typeof(<_DelayedCall>d__308))]
		private IEnumerator<float> _DelayedCall(float delay, Action action, GameObject cancelWith)
		{
			if (WrappersManagerImpl.IsPatched(436))
			{
				return WrappersManagerImpl.GetPatch(436).__Gen_Wrap_132(this, delay, action, cancelWith);
			}
			return new <_DelayedCall>d__308(0)
			{
				<>4__this = this,
				delay = delay,
				action = action,
				cancelWith = cancelWith
			};
		}

		[IDTag(2)]
		public static CoroutineHandle CallDelayed(float delay, Segment segment, Action action)
		{
			if (WrappersManagerImpl.IsPatched(446))
			{
				return WrappersManagerImpl.GetPatch(446).__Gen_Wrap_137(delay, segment, action);
			}
			if (action != null)
			{
				return RunCoroutine(Instance._DelayedCall(delay, action, null), segment);
			}
			return default;
		}

		[IDTag(2)]
		public CoroutineHandle CallDelayedOnInstance(float delay, Segment segment, Action action)
		{
			if (WrappersManagerImpl.IsPatched(447))
			{
				return WrappersManagerImpl.GetPatch(447).__Gen_Wrap_138(this, delay, segment, action);
			}
			if (action != null)
			{
				return RunCoroutineOnInstance(_DelayedCall(delay, action, null), segment);
			}
			return default;
		}

		[IDTag(3)]
		public static CoroutineHandle CallDelayed(float delay, Segment segment, Action action, GameObject gameObject)
		{
			if (WrappersManagerImpl.IsPatched(448))
			{
				return WrappersManagerImpl.GetPatch(448).__Gen_Wrap_139(delay, segment, action, gameObject);
			}
			if (action != null)
			{
				return RunCoroutine(Instance._DelayedCall(delay, action, gameObject), segment, gameObject);
			}
			return default;
		}

		[IDTag(3)]
		public CoroutineHandle CallDelayedOnInstance(float delay, Segment segment, Action action, GameObject gameObject)
		{
			if (WrappersManagerImpl.IsPatched(449))
			{
				return WrappersManagerImpl.GetPatch(449).__Gen_Wrap_140(this, delay, segment, action, gameObject);
			}
			if (action != null)
			{
				return RunCoroutineOnInstance(_DelayedCall(delay, action, gameObject), segment, gameObject);
			}
			return default;
		}

		[IDTag(0)]
		public static CoroutineHandle CallPeriodically(float timeframe, float period, Action action, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(450))
			{
				return WrappersManagerImpl.GetPatch(450).__Gen_Wrap_142(timeframe, period, action, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(period, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, null, onDone));
			}
			return coroutineHandle;
		}

		[IDTag(0)]
		public CoroutineHandle CallPeriodicallyOnInstance(float timeframe, float period, Action action, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(465))
			{
				return WrappersManagerImpl.GetPatch(465).__Gen_Wrap_143(this, timeframe, period, action, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(period, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, null, onDone));
			}
			return coroutineHandle;
		}

		[IDTag(1)]
		public static CoroutineHandle CallPeriodically(float timeframe, float period, Action action, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(466))
			{
				return WrappersManagerImpl.GetPatch(466).__Gen_Wrap_144(timeframe, period, action, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(period, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(1)]
		public CoroutineHandle CallPeriodicallyOnInstance(float timeframe, float period, Action action, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(467))
			{
				return WrappersManagerImpl.GetPatch(467).__Gen_Wrap_145(this, timeframe, period, action, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(period, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(2)]
		public static CoroutineHandle CallPeriodically(float timeframe, float period, Action action, Segment timing, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(468))
			{
				return WrappersManagerImpl.GetPatch(468).__Gen_Wrap_146(timeframe, period, action, timing, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(period, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, null, onDone), timing);
			}
			return coroutineHandle;
		}

		[IDTag(2)]
		public CoroutineHandle CallPeriodicallyOnInstance(float timeframe, float period, Action action, Segment timing, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(469))
			{
				return WrappersManagerImpl.GetPatch(469).__Gen_Wrap_147(this, timeframe, period, action, timing, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(period, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		[IDTag(3)]
		public static CoroutineHandle CallPeriodically(float timeframe, float period, Action action, Segment timing, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(470))
			{
				return WrappersManagerImpl.GetPatch(470).__Gen_Wrap_148(timeframe, period, action, timing, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(period, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(3)]
		public CoroutineHandle CallPeriodicallyOnInstance(float timeframe, float period, Action action, Segment timing, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(471))
			{
				return WrappersManagerImpl.GetPatch(471).__Gen_Wrap_149(this, timeframe, period, action, timing, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(period, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(0)]
		public static CoroutineHandle CallContinuously(float timeframe, Action action, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(472))
			{
				return WrappersManagerImpl.GetPatch(472).__Gen_Wrap_135(timeframe, action, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(0f, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		[IDTag(0)]
		public CoroutineHandle CallContinuouslyOnInstance(float timeframe, Action action, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(473))
			{
				return WrappersManagerImpl.GetPatch(473).__Gen_Wrap_136(this, timeframe, action, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(0f, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		[IDTag(1)]
		public static CoroutineHandle CallContinuously(float timeframe, Action action, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(474))
			{
				return WrappersManagerImpl.GetPatch(474).__Gen_Wrap_150(timeframe, action, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(0f, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(1)]
		public CoroutineHandle CallContinuouslyOnInstance(float timeframe, Action action, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(475))
			{
				return WrappersManagerImpl.GetPatch(475).__Gen_Wrap_151(this, timeframe, action, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(0f, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(2)]
		public static CoroutineHandle CallContinuously(float timeframe, Action action, Segment timing, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(476))
			{
				return WrappersManagerImpl.GetPatch(476).__Gen_Wrap_152(timeframe, action, timing, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(0f, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		[IDTag(2)]
		public CoroutineHandle CallContinuouslyOnInstance(float timeframe, Action action, Segment timing, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(477))
			{
				return WrappersManagerImpl.GetPatch(477).__Gen_Wrap_153(this, timeframe, action, timing, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(0f, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		[IDTag(3)]
		public static CoroutineHandle CallContinuously(float timeframe, Action action, Segment timing, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(478))
			{
				return WrappersManagerImpl.GetPatch(478).__Gen_Wrap_154(timeframe, action, timing, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(0f, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		[IDTag(3)]
		public CoroutineHandle CallContinuouslyOnInstance(float timeframe, Action action, Segment timing, GameObject gameObject, Action onDone = null)
		{
			if (WrappersManagerImpl.IsPatched(479))
			{
				return WrappersManagerImpl.GetPatch(479).__Gen_Wrap_155(this, timeframe, action, timing, gameObject, onDone);
			}
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(0f, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		[IteratorStateMachine(typeof(<_WatchCall>d__329))]
		private IEnumerator<float> _WatchCall(float timeframe, CoroutineHandle handle, GameObject gObject, Action onDone)
		{
			if (WrappersManagerImpl.IsPatched(458))
			{
				return WrappersManagerImpl.GetPatch(458).__Gen_Wrap_141(this, timeframe, handle, gObject, onDone);
			}
			return new <_WatchCall>d__329(0)
			{
				<>4__this = this,
				timeframe = timeframe,
				handle = handle,
				gObject = gObject,
				onDone = onDone
			};
		}

		[IteratorStateMachine(typeof(<_CallContinuously>d__330))]
		private IEnumerator<float> _CallContinuously(float period, Action action, GameObject gObject)
		{
			if (WrappersManagerImpl.IsPatched(451))
			{
				return WrappersManagerImpl.GetPatch(451).__Gen_Wrap_132(this, period, action, gObject);
			}
			return new <_CallContinuously>d__330(0)
			{
				<>4__this = this,
				period = period,
				action = action,
				gObject = gObject
			};
		}

		public static CoroutineHandle CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, period, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallPeriodicallyOnInstance<T>(T reference, float timeframe, float period, Action<T> action, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, period, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, period, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallPeriodicallyOnInstance<T>(T reference, float timeframe, float period, Action<T> action, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, period, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, period, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallPeriodicallyOnInstance<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, period, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, period, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallPeriodicallyOnInstance<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, period, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallContinuously<T>(T reference, float timeframe, Action<T> action, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, 0f, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallContinuouslyOnInstance<T>(T reference, float timeframe, Action<T> action, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, 0f, action, null)));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, null, onDone)));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallContinuously<T>(T reference, float timeframe, Action<T> action, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, 0f, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallContinuouslyOnInstance<T>(T reference, float timeframe, Action<T> action, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, 0f, action, gameObject), gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), gameObject));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallContinuously<T>(T reference, float timeframe, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, 0f, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallContinuouslyOnInstance<T>(T reference, float timeframe, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, 0f, action, null), timing));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, null, onDone), timing));
			}
			return coroutineHandle;
		}

		public static CoroutineHandle CallContinuously<T>(T reference, float timeframe, Action<T> action, Segment timing, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutine(Instance._CallContinuously(reference, 0f, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutine(Instance._WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		public CoroutineHandle CallContinuouslyOnInstance<T>(T reference, float timeframe, Action<T> action, Segment timing, GameObject gameObject, Action<T> onDone = null)
		{
			CoroutineHandle coroutineHandle = ((action == null) ? default(CoroutineHandle) : RunCoroutineOnInstance(_CallContinuously(reference, 0f, action, gameObject), timing, gameObject));
			if (!float.IsPositiveInfinity(timeframe))
			{
				LinkCoroutines(coroutineHandle, RunCoroutineOnInstance(_WatchCall(reference, timeframe, coroutineHandle, gameObject, onDone), timing, gameObject));
			}
			return coroutineHandle;
		}

		private IEnumerator<float> _WatchCall<T>(T reference, float timeframe, CoroutineHandle handle, GameObject gObject, Action<T> onDone)
		{
			yield return WaitForSecondsOnInstance(timeframe);
			KillCoroutinesOnInstance(handle);
			if (onDone != null && ((object)gObject == null || gObject != null))
			{
				onDone(reference);
			}
		}

		private IEnumerator<float> _CallContinuously<T>(T reference, float period, Action<T> action, GameObject gObject)
		{
			while ((object)gObject == null || gObject != null)
			{
				yield return WaitForSecondsOnInstance(period);
				if ((object)gObject == null || (gObject != null && gObject.activeInHierarchy))
				{
					action(reference);
				}
			}
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
		[IDTag(0)]
		public new Coroutine StartCoroutine(IEnumerator routine)
		{
			if (WrappersManagerImpl.IsPatched(480))
			{
				return WrappersManagerImpl.GetPatch(480).__Gen_Wrap_156(this, routine);
			}
			return null;
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
		[IDTag(1)]
		public new Coroutine StartCoroutine(string methodName, object value)
		{
			if (WrappersManagerImpl.IsPatched(481))
			{
				return WrappersManagerImpl.GetPatch(481).__Gen_Wrap_157(this, methodName, value);
			}
			return null;
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
		[IDTag(2)]
		public new Coroutine StartCoroutine(string methodName)
		{
			if (WrappersManagerImpl.IsPatched(482))
			{
				return WrappersManagerImpl.GetPatch(482).__Gen_Wrap_156(this, methodName);
			}
			return null;
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
		public new Coroutine StartCoroutine_Auto(IEnumerator routine)
		{
			if (WrappersManagerImpl.IsPatched(483))
			{
				return WrappersManagerImpl.GetPatch(483).__Gen_Wrap_156(this, routine);
			}
			return null;
		}

		[Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
		[IDTag(0)]
		public new void StopCoroutine(string methodName)
		{
			if (WrappersManagerImpl.IsPatched(484))
			{
				WrappersManagerImpl.GetPatch(484).__Gen_Wrap_12(this, methodName);
			}
		}

		[Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
		[IDTag(1)]
		public new void StopCoroutine(IEnumerator routine)
		{
			if (WrappersManagerImpl.IsPatched(485))
			{
				WrappersManagerImpl.GetPatch(485).__Gen_Wrap_12(this, routine);
			}
		}

		[Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
		[IDTag(2)]
		public new void StopCoroutine(Coroutine routine)
		{
			if (WrappersManagerImpl.IsPatched(486))
			{
				WrappersManagerImpl.GetPatch(486).__Gen_Wrap_12(this, routine);
			}
		}

		[Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
		public new void StopAllCoroutines()
		{
			if (WrappersManagerImpl.IsPatched(487))
			{
				WrappersManagerImpl.GetPatch(487).__Gen_Wrap_11(this);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(0)]
		public new static void Destroy(UnityEngine.Object obj)
		{
			if (WrappersManagerImpl.IsPatched(488))
			{
				WrappersManagerImpl.GetPatch(488).__Gen_Wrap_11(obj);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(1)]
		public new static void Destroy(UnityEngine.Object obj, float f)
		{
			if (WrappersManagerImpl.IsPatched(489))
			{
				WrappersManagerImpl.GetPatch(489).__Gen_Wrap_16(obj, f);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(0)]
		public new static void DestroyObject(UnityEngine.Object obj)
		{
			if (WrappersManagerImpl.IsPatched(490))
			{
				WrappersManagerImpl.GetPatch(490).__Gen_Wrap_11(obj);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(1)]
		public new static void DestroyObject(UnityEngine.Object obj, float f)
		{
			if (WrappersManagerImpl.IsPatched(491))
			{
				WrappersManagerImpl.GetPatch(491).__Gen_Wrap_16(obj, f);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(0)]
		public new static void DestroyImmediate(UnityEngine.Object obj)
		{
			if (WrappersManagerImpl.IsPatched(492))
			{
				WrappersManagerImpl.GetPatch(492).__Gen_Wrap_11(obj);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(1)]
		public new static void DestroyImmediate(UnityEngine.Object obj, bool b)
		{
			if (WrappersManagerImpl.IsPatched(493))
			{
				WrappersManagerImpl.GetPatch(493).__Gen_Wrap_22(obj, b);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(0)]
		public new static void Instantiate(UnityEngine.Object obj)
		{
			if (WrappersManagerImpl.IsPatched(494))
			{
				WrappersManagerImpl.GetPatch(494).__Gen_Wrap_11(obj);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		[IDTag(1)]
		public new static void Instantiate(UnityEngine.Object original, Vector3 position, Quaternion rotation)
		{
			if (WrappersManagerImpl.IsPatched(495))
			{
				WrappersManagerImpl.GetPatch(495).__Gen_Wrap_158(original, position, rotation);
			}
		}

		[Obsolete("Use your own GameObject for this.", true)]
		public new static void Instantiate<T>(T original) where T : UnityEngine.Object
		{
		}

		[Obsolete("Just.. no.", true)]
		public new static T FindObjectOfType<T>() where T : UnityEngine.Object
		{
			return null;
		}

		[Obsolete("Just.. no.", true)]
		public new static UnityEngine.Object FindObjectOfType(Type t)
		{
			if (WrappersManagerImpl.IsPatched(496))
			{
				return WrappersManagerImpl.GetPatch(496).__Gen_Wrap_159(t);
			}
			return null;
		}

		[Obsolete("Just.. no.", true)]
		public new static T[] FindObjectsOfType<T>() where T : UnityEngine.Object
		{
			return null;
		}

		[Obsolete("Just.. no.", true)]
		public new static UnityEngine.Object[] FindObjectsOfType(Type t)
		{
			if (WrappersManagerImpl.IsPatched(497))
			{
				return WrappersManagerImpl.GetPatch(497).__Gen_Wrap_160(t);
			}
			return null;
		}

		[Obsolete("Just.. no.", true)]
		public new static void print(object message)
		{
			if (WrappersManagerImpl.IsPatched(498))
			{
				WrappersManagerImpl.GetPatch(498).__Gen_Wrap_11(message);
			}
		}
	}
}
