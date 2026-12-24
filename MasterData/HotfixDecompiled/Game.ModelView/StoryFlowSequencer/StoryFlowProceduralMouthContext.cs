namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralMouthContext : StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>
	{
		internal readonly struct StoredMouthSubmission(object owner, StoryFlowProceduralMouthSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowProceduralMouthSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private const float DefaultFadeOutTransitionDuration = 0.3f;

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowProceduralMouthFrameResolver _frameResolver = new StoryFlowProceduralMouthFrameResolver();

		private readonly StoryFlowProceduralMouthTransition _transition = new StoryFlowProceduralMouthTransition();

		private StoryFlowProceduralMouthVowelConfig _config;

		private bool _hasConfig;

		private bool _assemblyAttempted;

		private IStoryFlowProceduralMouthBsWriter _writer;

		private StoryFlowProceduralMouthRuntime _runtime;

		private bool _hasLoggedInactive;

		private bool _pendingFadeOutReclaim;

		private readonly StoryFlowSubmissionBufferPool<StoryFlowProceduralMouthClipState> _statesPool;

		internal bool isAssemblyReady
		{
			get
			{
								goto __obf_state_112_default;
				__obf_state_112_3:
					if (_writer != null)
					{
						goto __obf_state_112_1;
					}
					goto IL_003a;
				__obf_state_112_1:
					return (UnityEngine.Object)(_runtime) != (UnityEngine.Object)(null);
				__obf_state_112_default:
					if (_hasConfig)
					{
						goto __obf_state_112_3;
					}
					goto IL_003a;
				__obf_state_112_0:
					{
						return (byte)(0) != 0;
					}
				IL_003a:
					goto __obf_state_112_0;


			}
		}

		internal StoryFlowProceduralMouthVowelConfig config => _config;

		internal IStoryFlowProceduralMouthBsWriter bsWriter => _writer;

		internal StoryFlowProceduralMouthRuntime runtime => _runtime;

		internal StoryFlowProceduralMouthTransition transition => _transition;

		public StoryFlowProceduralMouthContext(IStoryFlowCharacterChannelPorts ports)
		{
			_ports = ports;
			_statesPool = ((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(this)).CreateBufferPool<StoryFlowProceduralMouthClipState>();
		}

		internal float GetEffectiveOverrideWeight()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowProceduralMouthContext)(this)).isAssemblyReady)
					{
						return 1913848805;
					}
					break;
				case 1:
					return Mathf.Clamp01((((StoryFlowProceduralMouthTransition)(_transition)).currentVisibleOutput.weight)) * _config.faceMouthYield;
				}
				num = 1;
			}
		}

		public unsafe void SubmitMouth(StoryFlowProceduralMouthSubmission submission, object owner)
		{
			int num;
			if (owner != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (submission.states.Count == 0)
					{
						break;
					}
					num = 0;
					continue;
				case 0:
				{
					List<StoryFlowProceduralMouthClipState> list = ((StoryFlowSubmissionBufferPool<StoryFlowProceduralMouthClipState>)(_statesPool)).BeginBuild((owner), (IList<StoryFlowProceduralMouthClipState>)(submission.states));
					if (((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(this)).Submit((((StoryFlowProceduralMouthSubmission*)((nint)(&submission)))->WithStates((IList<StoryFlowProceduralMouthClipState>)(list))), (owner)).stored)
					{
						num = 1;
						continue;
					}
					return;
				}
				default:
					if (submission.states != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(this)).Submit((submission), (owner));
					return;
				case 1:
					((StoryFlowSubmissionBufferPool<StoryFlowProceduralMouthClipState>)(_statesPool)).CommitStored((owner));
					return;
				}
				break;
			}
			goto IL_0024;
		}

		public unsafe void CommitPendingFrame()
		{
			int num = 1;
			StoredMouthSubmission? storedMouthSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					StoredMouthSubmission value = storedMouthSubmission.Value;
					((StoryFlowProceduralMouthContext)(this)).ResolveConfig(in *(StoryFlowProceduralMouthConfigClaim*)((UIntPtr)(&value.submission.configClaim)));
					goto IL_0050;
				}
				case 5:
					((StoryFlowProceduralMouthContext)(this)).EnsureAssembly();
					if (!((StoryFlowProceduralMouthContext)(this)).isAssemblyReady)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					num = (storedMouthSubmission.HasValue ? 4 : 6);
					break;
				case 6:
					if (_pendingFadeOutReclaim)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					_pendingFadeOutReclaim = (byte)(0) != 0;
					StoryFlowProceduralMouthTarget storyFlowProceduralMouthTarget2 = StoryFlowProceduralMouthTarget.CreateNone((null), (default), (string)(null));
					((StoryFlowProceduralMouthTransition)(_transition)).Submit(in *(StoryFlowProceduralMouthTarget*)((UIntPtr)(&storyFlowProceduralMouthTarget2)), (StoryFlowTransitionMode)(2), (-1530698754), (AnimationCurve)(null));
					return;
				}
				case 4:
				{
					StoryFlowProceduralMouthSubmission submission = storedMouthSubmission.Value.submission;
					StoryFlowProceduralMouthTarget storyFlowProceduralMouthTarget = ((StoryFlowProceduralMouthFrameResolver)(_frameResolver)).Resolve((IList<StoryFlowProceduralMouthClipState>)(submission.states), (storedMouthSubmission.Value.owner), (submission.sourceId), (string)(submission.displayName));
					((StoryFlowProceduralMouthTransition)(_transition)).Submit(in *(StoryFlowProceduralMouthTarget*)((UIntPtr)(&storyFlowProceduralMouthTarget)), (StoryFlowTransitionMode)((int)submission.transitionMode), (submission.transitionDuration), (AnimationCurve)(submission.transitionCurve));
					return;
				}
				default:
					{
						storedMouthSubmission = ((StoryFlowProceduralMouthContext)(this)).ResolveWinnerSubmission();
						if (storedMouthSubmission.HasValue)
						{
							num = 2;
							break;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 5;
					break;
				}
			}
		}

		internal void AdvanceTransition()
		{
			((StoryFlowProceduralMouthTransition)(_transition)).Advance();
		}

		private StoredMouthSubmission? ResolveWinnerSubmission()
		{
			switch (0)
			{
			default:
			{
				StoredMouthSubmission? result = null;
				int num = -2147483648;
				Dictionary<object, StoredMouthSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(this)).storedSubmissions.GetEnumerator();
				try
				{
					StoredMouthSubmission current = default;
					while (true)
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								return result;
							default:
								current = enumerator.Current;
								if (current.submitOrder > num)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								num = current.submitOrder;
								result = current;
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe void ResolveConfig(in StoryFlowProceduralMouthConfigClaim claim)
		{
			int num = 2;
			StoryFlowProceduralMouthContext storyFlowProceduralMouthContext = default;
			object obj = default;
			GameObject gameObject = default;
			IStoryFlowProceduralMouthConfigResolver storyFlowProceduralMouthConfigResolver = default;
			StoryFlowProceduralMouthVowelConfig storyFlowProceduralMouthVowelConfig = default;
			StoryFlowProceduralMouthContext storyFlowProceduralMouthContext3 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				StoryFlowProceduralMouthContext storyFlowProceduralMouthContext2;
				object obj2;
				string text;
				switch (num)
				{
				case 4:
					storyFlowProceduralMouthContext2 = storyFlowProceduralMouthContext;
					obj2 = obj;
					text = ((UnityEngine.Object)(gameObject)).name;
					goto IL_0120;
				case 1:
					gameObject = ((IStoryFlowActorScope)(_ports)).actor;
					num = ((!((IStoryFlowProceduralMouthConfigResolver)(storyFlowProceduralMouthConfigResolver)).TryResolveConfig((GameObject)(gameObject), in *(StoryFlowProceduralMouthConfigClaim*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref claim)), out *(StoryFlowProceduralMouthVowelConfig*)((UIntPtr)(&storyFlowProceduralMouthVowelConfig)))) ? 0 : 6);
					break;
				case 3:
					storyFlowProceduralMouthContext2 = storyFlowProceduralMouthContext;
					obj2 = obj;
					text = "null";
					goto IL_0120;
				case 5:
					((StoryFlowProceduralMouthContext)(this)).LogInactiveOnce((string)("本工程未注册程序化口型配置 Resolver（Integration 层）"));
					return;
				default:
					storyFlowProceduralMouthConfigResolver = StoryFlowProceduralMouthConfigResolverProvider.Resolver;
					num = ((storyFlowProceduralMouthConfigResolver != null) ? 1 : 5);
					break;
				case 7:
					((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext3)).LogInactiveOnce((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj3), (string)(obj4), (string)("）"))));
					return;
				case 0:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						obj = "角色未能解析程序化口型配置（actor = ";
						storyFlowProceduralMouthContext = this;
						num = 3;
					}
					else
					{
						obj = "角色未能解析程序化口型配置（actor = ";
						storyFlowProceduralMouthContext = this;
						num = 4;
					}
					break;
				case 6:
					{
						_config = storyFlowProceduralMouthVowelConfig;
						_hasConfig = (byte)(1) != 0;
						return;
					}
					IL_0120:
					obj4 = text;
					obj3 = obj2;
					storyFlowProceduralMouthContext3 = storyFlowProceduralMouthContext2;
					num = 7;
					break;
				}
			}
		}

		private void EnsureAssembly()
		{
			int num = 5;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_runtime = ((GameObject)(gameObject)).AddComponent<StoryFlowProceduralMouthRuntime>();
					goto IL_0044;
				case 0:
					((StoryFlowProceduralMouthContext)(this)).LogInactiveOnce((string)("本工程未注册程序化口型 BS 写出器工厂（Integration 层）或该角色不可用"));
					return;
				case 3:
					_runtime = ((GameObject)(gameObject)).GetComponent<StoryFlowProceduralMouthRuntime>();
					if ((UnityEngine.Object)(_runtime) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0044;
				case 1:
					_assemblyAttempted = (byte)(1) != 0;
					gameObject = ((IStoryFlowActorScope)(_ports)).actor;
					_writer = StoryFlowProceduralMouthBsWriterProvider.TryCreateWriter((GameObject)(gameObject));
					num = ((_writer == null) ? 0 : 3);
					break;
				default:
					if (!_assemblyAttempted)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					{
						((StoryFlowProceduralMouthRuntime)(_runtime)).BindContext((StoryFlowProceduralMouthContext)(this));
						return;
					}
					IL_0044:
					num = 2;
					break;
				}
			}
		}

		private void LogInactiveOnce(string reason)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_hasLoggedInactive)
					{
						return;
					}
					break;
				case 0:
					_hasLoggedInactive = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[ProceduralMouth] "), (string)(reason), (string)("，程序化口型通道不可用。"))), (UnityEngine.Object)(((IStoryFlowActorScope)(_ports)).actor));
					return;
				}
				num = 0;
			}
		}

		public void Destroy()
		{
			int num = 3;
			StoryFlowProceduralMouthRuntime storyFlowProceduralMouthRuntime2 = default;
			IStoryFlowProceduralMouthBsWriter storyFlowProceduralMouthBsWriter = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((StoryFlowProceduralMouthRuntime)(storyFlowProceduralMouthRuntime2)).Unbind();
					goto case 4;
				case 2:
					((IStoryFlowProceduralMouthBsWriter)(storyFlowProceduralMouthBsWriter)).ReleaseWeights();
					goto case 1;
				case 4:
					num = 5;
					continue;
				case 0:
				{
					_writer = null;
					StoryFlowProceduralMouthRuntime storyFlowProceduralMouthRuntime = _runtime;
					if ((object)storyFlowProceduralMouthRuntime == null)
					{
						storyFlowProceduralMouthRuntime2 = storyFlowProceduralMouthRuntime;
						num = 4;
					}
					else
					{
						storyFlowProceduralMouthRuntime2 = storyFlowProceduralMouthRuntime;
						num = 6;
					}
					continue;
				}
				case 1:
					num = 0;
					continue;
				case 5:
					_runtime = null;
					return;
				}
				((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(this)).Clear();
				((StoryFlowProceduralMouthTransition)(_transition)).Clear();
				IStoryFlowProceduralMouthBsWriter writer = _writer;
				if (writer == null)
				{
					storyFlowProceduralMouthBsWriter = writer;
					num = 1;
				}
				else
				{
					storyFlowProceduralMouthBsWriter = writer;
					num = 2;
				}
			}
		}

		protected override bool OnOwnerReleased(object owner, bool removed)
		{
			((StoryFlowProceduralMouthTransition)(_transition)).ReleaseIfOwned((owner));
			return removed;
		}

		protected override void OnVacancyBegan()
		{
			_pendingFadeOutReclaim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override void OnVacancyEnded()
		{
			_pendingFadeOutReclaim = (byte)(0) != 0;
		}

		protected unsafe override StoryFlowProceduralMouthSubmission PrepareSubmission(StoryFlowProceduralMouthSubmission submission)
		{
						goto __obf_state_113_default;
			__obf_state_113_1:
				if (submission.states.Count != 0)
				{
					goto __obf_state_113_0;
				}
				goto IL_0071;
			__obf_state_113_0:
				if (!((StoryFlowSubmissionBufferPool<StoryFlowProceduralMouthClipState>)(_statesPool)).Owns((IList<StoryFlowProceduralMouthClipState>)(submission.states)))
				{
					goto __obf_state_113_3;
				}
				goto IL_0071;
			__obf_state_113_default:
				if (submission.states != null)
				{
					goto __obf_state_113_1;
				}
				goto IL_0071;
			__obf_state_113_3:
				{
					return ((StoryFlowProceduralMouthSubmission*)((nint)(&submission)))->WithClonedStates();
				}
			IL_0071:
				return submission;


		}

		protected override bool AreEquivalent(StoredMouthSubmission previousSubmission, StoryFlowProceduralMouthSubmission currentSubmission)
		{
			return (byte)(0) != 0;
		}

		protected override StoredMouthSubmission CreateStoredSubmission(object owner, StoryFlowProceduralMouthSubmission submission, int submitOrder)
		{
			return new StoredMouthSubmission(owner, submission, submitOrder);
		}
	}
}
