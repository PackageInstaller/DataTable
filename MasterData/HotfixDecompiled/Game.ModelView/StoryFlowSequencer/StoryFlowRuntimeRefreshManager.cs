namespace StoryFlowSequencer
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(10000)]
	public sealed class StoryFlowRuntimeRefreshManager : StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>
	{
		private const string ManagerObjectName = "StoryFlowRuntimeRefreshManager";

		private readonly List<MonoBehaviour> _runtimeRefreshBuffer = new List<MonoBehaviour>();

		private readonly List<MonoBehaviour> _debugCollectBuffer = new List<MonoBehaviour>();

		private readonly List<StoryFlowRuntimeBehaviourBase>[] _refreshLayerBuckets = StoryFlowRuntimeRefreshManager.CreateLayerBuckets();

		private readonly List<MonoBehaviour> _staleRuntimeBuffer = new List<MonoBehaviour>();

		[SerializeField]
		[InspectorName("剧情播放速度")]
		[UnityEngine.Min(0f)]
		private float _playbackSpeed = 1908845755;

		private static int _refreshIndex;

		private bool _isRefreshing;

		private static readonly StoryFlowRuntimeRefreshLayer[] RefreshLayerOrder;

		internal unsafe static int activeRefreshIndex
		{
			get
			{
				StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
								goto __obf_state_191_default;
				__obf_state_191_default:
					if (StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.TryGetExisting(out *(StoryFlowRuntimeRefreshManager*)((UIntPtr)(&storyFlowRuntimeRefreshManager))))
					{
						goto __obf_state_191_0;
					}
					goto IL_0022;
				__obf_state_191_1:
					return ExprUtility.Multiply((-1691519837), (0));
				__obf_state_191_0:
					{
						if (!storyFlowRuntimeRefreshManager._isRefreshing)
						{
							goto IL_0022;
						}
						return _refreshIndex;
					}
				IL_0022:
					goto __obf_state_191_1;


			}
		}

		internal static bool lastBatchAdvancedTimelineTime { get; private set; }

		public unsafe static float playbackSpeed
		{
			get
			{
				int num = 1;
				float result = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (!StoryFlowRuntimeRefreshManager.TryGetExistingPlaybackSpeed(out *(float*)((UIntPtr)(&result))))
						{
							break;
						}
						return result;
					case 0:
						return StoryFlowRuntimeClock.playbackSpeed;
					}
					num = 0;
				}
			}
			set
			{
				StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
				float num2 = default;
								goto __obf_state_192_default;
				__obf_state_192_0:
					storyFlowRuntimeRefreshManager._playbackSpeed = num2;
					goto IL_001a;
				__obf_state_192_default:
					storyFlowRuntimeRefreshManager = StoryFlowRuntimeRefreshManager.EnsureInstance();
					num2 = Mathf.Max((1913848805), (value));
					if ((UnityEngine.Object)(storyFlowRuntimeRefreshManager) != (UnityEngine.Object)(null))
					{
						goto __obf_state_192_0;
					}
					goto IL_001a;
				__obf_state_192_1:
					{
						StoryFlowRuntimeClock.playbackSpeed = (num2);
						return;
					}
				IL_001a:
					goto __obf_state_192_1;


			}
		}

		public static StoryFlowRuntimeRefreshManager EnsureInstance()
		{
			return StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.EnsureManagerInstance((string)("StoryFlowRuntimeRefreshManager"));
		}

		public unsafe static bool TryGetExistingInstance(out StoryFlowRuntimeRefreshManager manager)
		{
			return StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.TryGetExisting(out manager);
		}

		public unsafe static bool TryGetExistingPlaybackSpeed(out float playbackSpeed)
		{
			int num = 0;
			StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					playbackSpeed = Mathf.Max((1913848805), (storyFlowRuntimeRefreshManager._playbackSpeed));
					return (byte)(1) != 0;
				default:
					num = (StoryFlowRuntimeRefreshManager.TryGetExistingInstance(out *(StoryFlowRuntimeRefreshManager*)((UIntPtr)(&storyFlowRuntimeRefreshManager))) ? 1 : 2);
					break;
				case 2:
					playbackSpeed = StoryFlowRuntimeClock.playbackSpeed;
					return (byte)(0) != 0;
				}
			}
		}

		public static void RequestRefresh()
		{
			StoryFlowRuntimeRefreshManager.EnsureInstance();
		}

		public static void RequestTrackEvaluation(IStoryFlowDeferredEvaluationSource source)
		{
			if (source != null)
			{
				switch (0)
				{
				}
				StoryFlowDeferredEvaluationDispatcher.RequestEvaluation((IStoryFlowDeferredEvaluationSource)(source));
				StoryFlowRuntimeRefreshManager.RequestRefresh();
			}
		}

		public unsafe static void RefreshImmediately()
		{
			StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
						goto __obf_state_193_default;
			__obf_state_193_default:
				if (!StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.TryRecoverExisting(out *(StoryFlowRuntimeRefreshManager*)((UIntPtr)(&storyFlowRuntimeRefreshManager))))
				{
					return;
				}
				goto __obf_state_193_1;
			__obf_state_193_1:
				if (!((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(storyFlowRuntimeRefreshManager)).isActiveSingleton)
				{
					return;
				}
				goto __obf_state_193_2;
			__obf_state_193_2:
				((StoryFlowRuntimeRefreshManager)(storyFlowRuntimeRefreshManager)).RefreshAll();
				return;


		}

		internal static void RegisterRuntime(StoryFlowRuntimeBehaviourBase runtimeBehaviour)
		{
						goto __obf_state_194_default;
			__obf_state_194_default:
				if ((UnityEngine.Object)(runtimeBehaviour) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_194_2;
			__obf_state_194_2:
				if (((StoryFlowRuntimeBehaviourBase)(runtimeBehaviour)).usesAutomaticRefresh)
				{
					goto __obf_state_194_1;
				}
				return;
			__obf_state_194_1:
				((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(StoryFlowRuntimeRefreshManager.EnsureInstance())).RegisterManagedBehaviour((MonoBehaviour)(runtimeBehaviour));
				return;


		}

		internal unsafe static void UnregisterRuntime(StoryFlowRuntimeBehaviourBase runtimeBehaviour)
		{
			int num = 0;
			StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.TryRecoverExisting(out *(StoryFlowRuntimeRefreshManager*)((UIntPtr)(&storyFlowRuntimeRefreshManager))))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(storyFlowRuntimeRefreshManager)).UnregisterManagedBehaviour((MonoBehaviour)(runtimeBehaviour));
					return;
				}
				num = 1;
			}
		}

		public unsafe static bool TryCollectRegisteredBehaviours<T>(List<T> results) where T : StoryFlowRuntimeBehaviourBase
		{
			if (results == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			results.Clear();
			StoryFlowRuntimeRefreshManager storyFlowRuntimeRefreshManager = default;
			if (!StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>.TryGetExisting(out *(StoryFlowRuntimeRefreshManager*)((UIntPtr)(&storyFlowRuntimeRefreshManager))))
			{
				return (byte)(0) != 0;
			}
			((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(storyFlowRuntimeRefreshManager)).CopyManagedBehaviours((List<MonoBehaviour>)(storyFlowRuntimeRefreshManager._debugCollectBuffer));
			for (int i = 0; i < storyFlowRuntimeRefreshManager._debugCollectBuffer.Count; i += 1)
			{
				if (storyFlowRuntimeRefreshManager._debugCollectBuffer[i] is T val && (UnityEngine.Object)(val) != (UnityEngine.Object)(null))
				{
					results.Add(val);
				}
			}
			return (byte)(1) != 0;
		}

		protected override void OnSingletonActivated()
		{
			StoryFlowRuntimeClock.playbackSpeed = (Mathf.Max((1913848805), (_playbackSpeed)));
		}

		protected override void OnSingletonDeactivated()
		{
		}

		protected override void OnSingletonDestroyed()
		{
			_runtimeRefreshBuffer.Clear();
		}

		protected override void OnManagedBehaviourUnregistered(MonoBehaviour behaviour)
		{
			_runtimeRefreshBuffer.Remove(behaviour);
		}

		private void LateUpdate()
		{
						goto __obf_state_195_default;
			__obf_state_195_1:
				if (!((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(this)).isActiveSingleton)
				{
					return;
				}
				goto __obf_state_195_0;
			__obf_state_195_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_195_1;
			__obf_state_195_0:
				((StoryFlowRuntimeRefreshManager)(this)).RefreshAll();
				return;


		}

		private void RefreshAll()
		{
			int num = 4;
			int refreshIndex = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!StoryFlowDeferredCommitDispatcher.hasPendingCommits)
					{
						num = 3;
						break;
					}
					goto IL_0040;
				default:
					if (!_isRefreshing)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (!StoryFlowDeferredEvaluationDispatcher.hasPendingEvaluations)
					{
						num = 0;
						break;
					}
					goto IL_0040;
				case 3:
					if (((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(this)).managedBehaviourCount <= 0)
					{
						return;
					}
					goto IL_0040;
				case 1:
					{
						_isRefreshing = (byte)(1) != 0;
						try
						{
							num = 3;
							while (true)
							{
								int num2;
								switch (num)
								{
								default:
									_playbackSpeed = Mathf.Max((1913848805), (_playbackSpeed));
									StoryFlowRuntimeClock.playbackSpeed = (_playbackSpeed);
									StoryFlowRuntimeClock.Tick((Time.time));
									num = ((_refreshIndex != 2147483647) ? 0 : 1);
									break;
								case 0:
									num2 = _refreshIndex + (1);
									goto IL_014f;
								case 1:
									num2 = 1;
									goto IL_014f;
								case 2:
									{
										_refreshIndex = refreshIndex;
										StoryFlowRuntimeRefreshManager.lastBatchAdvancedTimelineTime = ((StoryFlowDeferredEvaluationDispatcher.hasPendingEvaluations ? ((byte)1) : ((byte)0))) != 0;
										StoryFlowDeferredEvaluationDispatcher.FlushPendingEvaluations();
										StoryFlowDeferredCommitDispatcher.FlushPendingCommits();
										((StoryFlowRuntimeRefreshManager)(this)).RefreshRegisteredRuntimeBehaviours();
										return;
									}
									IL_014f:
									refreshIndex = num2;
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								_isRefreshing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
						}
					}
					IL_0040:
					num = 1;
					break;
				}
			}
		}

		private void RefreshRegisteredRuntimeBehaviours()
		{
			int num = 6;
			int num2 = default;
			List<StoryFlowRuntimeBehaviourBase> list = default;
			int num3 = default;
			StoryFlowRuntimeBehaviourBase storyFlowRuntimeBehaviourBase = default;
			StoryFlowRuntimeRefreshArgs storyFlowRuntimeRefreshArgs = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_009a;
				case 9:
					list = _refreshLayerBuckets[num2];
					if (list.Count != 0)
					{
						num = 7;
						break;
					}
					goto IL_0056;
				case 0:
					num3 += 1;
					goto IL_0177;
				case 10:
					if (num3 >= list.Count)
					{
						goto IL_0056;
					}
					num = 8;
					break;
				case 3:
					((StoryFlowRuntimeBehaviourBase)(storyFlowRuntimeBehaviourBase)).RefreshFromStoryFlowManager((storyFlowRuntimeRefreshArgs));
					goto IL_0044;
				default:
					((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(this)).CopyManagedBehaviours((List<MonoBehaviour>)(_runtimeRefreshBuffer));
					if (_runtimeRefreshBuffer.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 8:
					storyFlowRuntimeBehaviourBase = list[num3];
					if (!(UnityEngine.Object)(storyFlowRuntimeBehaviourBase) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0044;
				case 5:
					if (((Behaviour)(storyFlowRuntimeBehaviourBase)).isActiveAndEnabled)
					{
						num = 3;
						break;
					}
					goto IL_0044;
				case 11:
					num = ((num2 < _refreshLayerBuckets.Length) ? 9 : 1);
					break;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0177;
				case 2:
					storyFlowRuntimeRefreshArgs = new StoryFlowRuntimeRefreshArgs(_refreshIndex);
					((StoryFlowRuntimeRefreshManager)(this)).PartitionRuntimeBehaviours();
					num2 = 0;
					goto IL_009a;
				case 1:
					{
						((StoryFlowRuntimeRefreshManager)(this)).ReleaseStaleRuntimeBehaviours();
						return;
					}
					IL_0177:
					num = 10;
					break;
					IL_009a:
					num = 11;
					break;
					IL_0056:
					num = 4;
					break;
					IL_0044:
					num = 0;
					break;
				}
			}
		}

		private void PartitionRuntimeBehaviours()
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			StoryFlowRuntimeBehaviourBase storyFlowRuntimeBehaviourBase = default;
			MonoBehaviour monoBehaviour = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					_refreshLayerBuckets[num3].Clear();
					num3 += 1;
					goto IL_0076;
				case 1:
					num4 = StoryFlowRuntimeRefreshManager.ResolveLayerBucketIndex((StoryFlowRuntimeRefreshLayer)((int)((StoryFlowRuntimeBehaviourBase)(storyFlowRuntimeBehaviourBase)).managedRefreshLayer));
					if (num4 >= 0)
					{
						num = 8;
						break;
					}
					goto IL_0167;
				case 11:
					if (!((Behaviour)(storyFlowRuntimeBehaviourBase)).isActiveAndEnabled)
					{
						goto IL_0191;
					}
					num = 1;
					break;
				case 5:
					_staleRuntimeBuffer.Add(monoBehaviour);
					goto IL_0167;
				case 6:
					if (num2 >= _runtimeRefreshBuffer.Count)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00aa;
				case 3:
					storyFlowRuntimeBehaviourBase = monoBehaviour as StoryFlowRuntimeBehaviourBase;
					if (!(UnityEngine.Object)(storyFlowRuntimeBehaviourBase) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0191;
				case 9:
					num = ((num3 >= _refreshLayerBuckets.Length) ? 12 : 10);
					break;
				case 8:
					_refreshLayerBuckets[num4].Add(storyFlowRuntimeBehaviourBase);
					goto IL_0167;
				case 12:
					_staleRuntimeBuffer.Clear();
					num2 = 0;
					goto IL_00aa;
				default:
					num3 = 0;
					goto IL_0076;
				case 7:
					monoBehaviour = _runtimeRefreshBuffer[num2];
					num = ((!(UnityEngine.Object)(monoBehaviour) == (UnityEngine.Object)(null)) ? 3 : 2);
					break;
				case 2:
					{
						_staleRuntimeBuffer.Add(monoBehaviour);
						goto IL_0167;
					}
					IL_0191:
					num = 5;
					break;
					IL_0076:
					num = 9;
					break;
					IL_00aa:
					num = 6;
					break;
					IL_0167:
					num = 4;
					break;
				}
			}
		}

		private void ReleaseStaleRuntimeBehaviours()
		{
			int num = 10;
			int num3 = default;
			int num2 = default;
			bool flag = default;
			MonoBehaviour monoBehaviour = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((UnityEngine.Object)(_staleRuntimeBuffer[num3]) == (UnityEngine.Object)(null) ? 6 : 11);
					break;
				case 1:
					num = ((num2 < _staleRuntimeBuffer.Count) ? 0 : 3);
					break;
				case 12:
					if (num3 < _staleRuntimeBuffer.Count)
					{
						num = 5;
						break;
					}
					goto IL_00be;
				case 2:
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_00ec;
				case 11:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00ec;
				case 4:
					((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(this)).RemoveManagedBehaviour((MonoBehaviour)(monoBehaviour));
					goto IL_00b2;
				default:
					if (_staleRuntimeBuffer.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 9:
					((StoryFlowSingletonManagerBase<StoryFlowRuntimeRefreshManager>)(this)).RemoveManagedBehaviour((MonoBehaviour)(null));
					goto IL_0156;
				case 7:
					num2 = 0;
					goto IL_0096;
				case 0:
					monoBehaviour = _staleRuntimeBuffer[num2];
					if ((UnityEngine.Object)(monoBehaviour) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00b2;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 6:
					flag = (byte)(1) != 0;
					goto IL_00be;
				case 3:
					{
						_staleRuntimeBuffer.Clear();
						return;
					}
					IL_0156:
					num = 7;
					break;
					IL_0096:
					num = 1;
					break;
					IL_00b2:
					num = 8;
					break;
					IL_00ec:
					num = 12;
					break;
					IL_00be:
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_0156;
				}
			}
		}

		private static int ResolveLayerBucketIndex(StoryFlowRuntimeRefreshLayer layer)
		{
			int num2 = default;
						goto __obf_state_196_default;
			__obf_state_196_default:
				num2 = 0;
				goto IL_0026;
			__obf_state_196_2:
				if (RefreshLayerOrder[num2] != layer)
				{
					goto __obf_state_196_1;
				}
				return num2;
			__obf_state_196_0:
				if (num2 < RefreshLayerOrder.Length)
				{
					goto __obf_state_196_2;
				}
				return -1;
			__obf_state_196_1:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_196_0;


		}

		private static List<StoryFlowRuntimeBehaviourBase>[] CreateLayerBuckets()
		{
			int num = 0;
			int num2 = default;
			List<StoryFlowRuntimeBehaviourBase>[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < array.Length)
					{
						num = 2;
						continue;
					}
					return array;
				case 2:
					array[num2] = new List<StoryFlowRuntimeBehaviourBase>();
					num2 += 1;
					break;
				default:
					array = new List<StoryFlowRuntimeBehaviourBase>[RefreshLayerOrder.Length];
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		static StoryFlowRuntimeRefreshManager()
		{
			StoryFlowRuntimeRefreshLayer[] array = new StoryFlowRuntimeRefreshLayer[3];
			array[1] = (StoryFlowRuntimeRefreshLayer)ExprUtility.Add((-2060908889), (2060908989));
			array[2] = (StoryFlowRuntimeRefreshLayer)ExprUtility.Multiply((-1222258517), (-646131112));
			RefreshLayerOrder = array;
		}
	}
}
