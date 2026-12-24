namespace Slate.ActionClips
{
	[Name("CharacterWwiseEvent Clip")]
	[Description("CharacterWwiseEventClip")]
	[Attachable(new System.Type[] { typeof(CharacterWwiseTrack) })]
	public class CharacterWwiseEventClip : ActionClip, IKeepLastFrameHandler
	{
		[Serializable]
		public class BodyTypeSoundConfig
		{
			public EBodyType bodyType;

			[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选")]
			[VGameOdinPopupAttr("SoundBankConfig", "(空)", "OnSoundBankChange", null, null)]
			public string soundBank;

			[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选；下拉项悬浮时自动试听，离开/关闭下拉即停止")]
			[VGameOdinPopupAttr("SoundEventConfig", "(空)", "OnSoundEventChange", "OnSoundEventHoverEnter", "OnSoundEventHoverExit")]
			public string soundEvent;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Undo>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterWwiseEventClip <>4__this;

			private TaskAwaiter <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterWwiseEventClip characterWwiseEventClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 10);
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0091;
						case 3:
							((CharacterWwiseEventClip)(characterWwiseEventClip)).StopSounds();
							goto IL_0201;
						case 11:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 1 : 9);
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						default:
							num2 = ((num == (1)) ? 12 : 13);
							continue;
						case 8:
							taskAwaiter.GetResult();
							goto IL_0091;
						case 1:
							taskAwaiter = System.Threading.Tasks.Task.Delay(characterWwiseEventClip.stopDelay).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0219;
						case 12:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0129;
						case 7:
							num = (<>1__state = 1);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							if (characterWwiseEventClip._sndInstanceIds.Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0201;
						case 5:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0219;
						case 4:
							if (characterWwiseEventClip.stopDelay > 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_0091;
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((characterWwiseEventClip.stopDelay), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0129;
						case 0:
							{
								characterWwiseEventClip._isPaused = (byte)(0) != 0;
								break;
							}
							IL_0129:
							num2 = 2;
							continue;
							IL_0091:
							num2 = 3;
							continue;
							IL_0219:
							num2 = 8;
							continue;
							IL_0201:
							num2 = 0;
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
				<>1__state = -2;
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

		private readonly List<ulong> _sndInstanceIds = new List<ulong>();

		private bool _isPaused;

		[UnityEngine.Header("音频选择-------------------")]
		public int characterSoundId;

		public List<BodyTypeSoundConfig> bodyTypeSoundConfigs = new List<BodyTypeSoundConfig>();

		[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选")]
		[VGameOdinPopupAttr("SoundBankConfig", "(空)", "OnSoundBankChange", null, null)]
		public string soundBank;

		[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选；下拉项悬浮时自动试听，离开/关闭下拉即停止")]
		[VGameOdinPopupAttr("SoundEventConfig", "(空)", "OnSoundEventChange", "OnSoundEventHoverEnter", "OnSoundEventHoverExit")]
		public string soundEvent;

		[UnityEngine.Header("音频设置-------------------")]
		[Tooltip("从音频的第几毫秒开始播放。比如音频总长5000ms，填1000则从1秒处开始。")]
		public int startOffsetMs;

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
				pan = Mathf.Clamp((value), (-100), (ExprUtility.Add((-2060908889), (2060908989))));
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

		public unsafe override bool isValid
		{
			get
			{
				string text = default;
				string text2 = default;
				return ((CharacterWwiseEventClip)(this)).TryGetSoundEventInfo(out *(string*)((UIntPtr)(&text)), out *(string*)((UIntPtr)(&text2)));
			}
		}

		public unsafe override string info
		{
			get
			{
				int num = 0;
				string arg = default;
				string arg2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.ActionClip)(this)).info;
					case 2:
						return $"{arg}-{arg2}";
					}
					num = ((!((CharacterWwiseEventClip)(this)).TryGetSoundEventInfo(out *(string*)((UIntPtr)(&arg)), out *(string*)((UIntPtr)(&arg2)))) ? 1 : 2);
				}
			}
		}

		private AudioTrack track => (AudioTrack)((Slate.ActionClip)(this)).parent;

		private AudioSource source => ((AudioTrack)(((CharacterWwiseEventClip)(this)).track)).source;

		public bool TryGetSoundEventInfo(out string bank, out string eventName)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (string.IsNullOrEmpty(eventName) ? 1 : 0) == 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				bank = soundBank;
				eventName = soundEvent;
				num = ((!string.IsNullOrEmpty(bank)) ? 0 : 1);
			}
		}

		private bool TryGetRuntimeCharacterCfg(out int characterId, out CUnit characterCfg)
		{
			int num = 2;
			DialogueActorRefGroup dialogueActorRefGroup = default;
			object obj2 = default;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					dialogueActorRefGroup = obj2 as DialogueActorRefGroup;
					num = ((!(UnityEngine.Object)(dialogueActorRefGroup) == (UnityEngine.Object)(null)) ? 3 : 0);
					continue;
				case 3:
					characterId = ((DialogueActorRefGroup)(dialogueActorRefGroup)).GetRuntimeCharacterId();
					num = ((characterId <= 0) ? 5 : 1);
					continue;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					obj = ((CutsceneTrack)(cutsceneTrack)).parent;
					goto IL_0119;
				case 6:
					obj = null;
					goto IL_0119;
				case 1:
					{
						characterCfg = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId));
						return characterCfg != null;
					}
					IL_0119:
					obj2 = obj;
					num = 4;
					continue;
				}
				characterId = ExprUtility.Multiply((-1691519837), (0));
				characterCfg = null;
				CutsceneTrack obj3 = ((Slate.ActionClip)(this)).parent as CutsceneTrack;
				if ((object)obj3 == null)
				{
					cutsceneTrack = obj3;
					num = 6;
				}
				else
				{
					cutsceneTrack = obj3;
					num = 7;
				}
			}
		}

		private bool TryMatchCharacterSounds(int characterId, CUnit characterCfg, out List<Sound> sounds)
		{
			int num = 1;
			CCharacterSound cCharacterSound = default;
			object obj = default;
			SoundItem current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					sounds = null;
					num = ((characterSoundId > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 5);
					break;
				case 2:
					obj2 = ((CCharacterSound)(cCharacterSound)).SoundItems;
					goto IL_00ea;
				case 4:
					cCharacterSound = ((TbCharacterSound)(((Tables)(CfgManager.tables)).TbCharacterSound)).GetOrDefault((characterSoundId));
					if (cCharacterSound != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_00ea;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((obj == null) ? 3 : 0);
					break;
				case 0:
					{
						List<SoundItem>.Enumerator enumerator = ((CCharacterSound)(cCharacterSound)).SoundItems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f7:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0115;
										}
										num = 3;
										continue;
									case 5:
										if (CharacterWwiseEventClip.IsCharacterConditionMatch((CharacterConditionBase)(((SoundItem)(current)).CharacterCondition), (characterId), (CUnit)(characterCfg)))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (((SoundItem)(current)).Sounds.Count != 0)
										{
											num = 5;
											continue;
										}
										break;
									case 1:
										sounds = ((SoundItem)(current)).Sounds;
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 0:
										if (((SoundItem)(current)).Sounds != null)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_01f7;
									continue;
									end_IL_0115:
									break;
								}
								break;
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00ea:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private static bool IsCharacterConditionMatch(CharacterConditionBase condition, int characterId, CUnit characterCfg)
		{
			int num = 10;
			CharacterCondition characterCondition = default;
			IpIdCondition ipIdCondition = default;
			NpcCondition npcCondition = default;
			CNpcCharacter cNpcCharacter = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					characterCondition = condition as CharacterCondition;
					num = ((characterCondition == null) ? 9 : 1);
					break;
				case 9:
					ipIdCondition = condition as IpIdCondition;
					num = ((ipIdCondition == null) ? 0 : 2);
					break;
				case 0:
					npcCondition = condition as NpcCondition;
					num = ((npcCondition == null) ? 3 : 7);
					break;
				case 7:
					cNpcCharacter = characterCfg as CNpcCharacter;
					num = ((cNpcCharacter == null) ? 6 : 8);
					break;
				case 4:
					return ((CCharacter)(cCharacter)).IpId == ((IpIdCondition)(ipIdCondition)).IpId;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return ((CNpcCharacter)(cNpcCharacter)).IpId == ((NpcCondition)(npcCondition)).NpcId;
				case 1:
					return ((CharacterCondition)(characterCondition)).CharacterId == characterId;
				case 2:
					cCharacter = characterCfg as CCharacter;
					num = ((cCharacter == null) ? 5 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private bool TryMatchBodyTypeSound(CUnit characterCfg, out string bank, out string eventName)
		{
			int num = 5;
			EBodyType eBodyType = default;
			CCharacter cCharacter = default;
			CNpcCharacter cNpcCharacter = default;
			BodyTypeSoundConfig current = default;
			while (true)
			{
				switch (num)
				{
				default:
					bank = null;
					eventName = null;
					if (bodyTypeSoundConfigs != null)
					{
						num = 6;
						break;
					}
					goto IL_00ac;
				case 0:
					eBodyType = ((CCharacter)(cCharacter)).BodyType;
					goto IL_0085;
				case 7:
					cCharacter = characterCfg as CCharacter;
					num = ((cCharacter == null) ? 4 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					cNpcCharacter = characterCfg as CNpcCharacter;
					num = ((cNpcCharacter == null) ? 2 : 3);
					break;
				case 6:
					if (bodyTypeSoundConfigs.Count != 0)
					{
						num = 7;
						break;
					}
					goto IL_00ac;
				case 3:
					eBodyType = ((CNpcCharacter)(cNpcCharacter)).BodyType;
					goto IL_0085;
				case 2:
					return (byte)(0) != 0;
				case 1:
					{
						List<BodyTypeSoundConfig>.Enumerator enumerator = bodyTypeSoundConfigs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01d9:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (current.bodyType == eBodyType)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_011c;
										}
										num = 4;
										continue;
									case 1:
										bank = current.soundBank;
										eventName = current.soundEvent;
										return (byte)(1) != 0;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 5:
										if (!string.IsNullOrEmpty(current.soundEvent))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (!string.IsNullOrEmpty(current.soundBank))
										{
											num = 5;
											continue;
										}
										break;
									}
									goto IL_01d9;
									continue;
									end_IL_011c:
									break;
								}
								break;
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00ac:
					num = 8;
					break;
					IL_0085:
					num = 1;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			((CharacterWwiseEventClip)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			((CharacterWwiseEventClip)(this)).Do();
		}

		protected override void OnExit()
		{
			int num = 0;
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
				case 1:
					((ETTask)(((CharacterWwiseEventClip)(this)).Undo())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		protected override void OnReverse()
		{
			((ETTask)(((CharacterWwiseEventClip)(this)).Undo())).Coroutine();
		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_566_default;
			__obf_state_566_default:
				if (!needStopWhenTimelineEnd)
				{
					goto __obf_state_566_0;
				}
				goto IL_001a;
			__obf_state_566_2:
				((ETTask)(((CharacterWwiseEventClip)(this)).Undo())).Coroutine();
				return;
			__obf_state_566_0:
				{
					if (needStopWhenClipEnd)
					{
						goto IL_001a;
					}
					return;
				}
			IL_001a:
				goto __obf_state_566_2;


		}

		protected override void OnRootPreDisabled()
		{
			((CharacterWwiseEventClip)(this)).StopOnTimelineEnd();
		}

		void IKeepLastFrameHandler.OnKeepLastFrame()
		{
			((CharacterWwiseEventClip)(this)).StopOnTimelineEnd();
		}

		private void StopOnTimelineEnd()
		{
						goto __obf_state_567_default;
			__obf_state_567_default:
				if (!needStopWhenTimelineEnd)
				{
					goto __obf_state_567_2;
				}
				goto IL_0024;
			__obf_state_567_2:
				if (needStopWhenClipEnd)
				{
					goto IL_0024;
				}
				return;
			__obf_state_567_0:
				{
					((ETTask)(((CharacterWwiseEventClip)(this)).Undo())).Coroutine();
					return;
				}
			IL_0024:
				goto __obf_state_567_0;


		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_568_default;
			__obf_state_568_2:
				if (needStopWhenClipEnd)
				{
					goto IL_0036;
				}
				return;
			__obf_state_568_default:
				if (!needStopWhenTimelineEnd)
				{
					goto __obf_state_568_2;
				}
				goto IL_0036;
			__obf_state_568_1:
				{
					((ETTask)(((CharacterWwiseEventClip)(this)).Undo())).Coroutine();
					return;
				}
			IL_0036:
				goto __obf_state_568_1;


		}

		public override void OnPause()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnPause();
					if (_isPaused)
					{
						return;
					}
					break;
				case 1:
					((CharacterWwiseEventClip)(this)).PauseSounds();
					_isPaused = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public override void OnResume()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnResume();
					if (!_isPaused)
					{
						return;
					}
					break;
				case 0:
					_isPaused = (byte)(0) != 0;
					((CharacterWwiseEventClip)(this)).ResumeSounds();
					return;
				}
				num = 0;
			}
		}

		private void PauseSounds()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PauseSounds((IEnumerable<ulong>)(_sndInstanceIds), (((byte)(1))) != 0);
		}

		private void ResumeSounds()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).ResumeSounds((IEnumerable<ulong>)(_sndInstanceIds), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SeekSounds(int ms)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).SeekToMs((IEnumerable<ulong>)(_sndInstanceIds), (ms), (((byte)(1))) != 0);
		}

		private unsafe void Do()
		{
			int num = 9;
			CUnit cUnit = default;
			string text2 = default;
			string text = default;
			int num2 = default;
			List<Sound> list = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = (((CharacterWwiseEventClip)(this)).TryMatchBodyTypeSound((CUnit)(cUnit), out *(string*)((UIntPtr)(&text2)), out *(string*)((UIntPtr)(&text))) ? 1 : 0);
					goto IL_017c;
				case 7:
					num = (((CharacterWwiseEventClip)(this)).TryMatchCharacterSounds((num2), (CUnit)(cUnit), out *(List<Sound>*)((UIntPtr)(&list))) ? 1 : 3);
					break;
				default:
					list = null;
					text2 = null;
					text = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (Application.isPlaying)
					{
						num = 5;
						break;
					}
					goto IL_00bd;
				case 1:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_017c;
				case 6:
					((CharacterWwiseEventClip)(this)).StopSounds();
					_isPaused = (byte)(0) != 0;
					num = ((list != null) ? 0 : 4);
					break;
				case 0:
					((CharacterWwiseEventClip)(this)).PlayTableSounds((List<Sound>)(list));
					return;
				case 8:
					flag = (byte)num3 != 0;
					goto IL_00bd;
				case 5:
					if (((CharacterWwiseEventClip)(this)).TryGetRuntimeCharacterCfg(out *(int*)((UIntPtr)(&num2)), out *(CUnit*)((UIntPtr)(&cUnit))))
					{
						num = 7;
						break;
					}
					goto IL_00bd;
				case 2:
					if (!((CharacterWwiseEventClip)(this)).TryGetSoundEventInfo(out *(string*)((UIntPtr)(&text2)), out *(string*)((UIntPtr)(&text))))
					{
						return;
					}
					goto IL_0143;
				case 4:
					{
						((CharacterWwiseEventClip)(this)).PlaySingleEvent((string)(text));
						return;
					}
					IL_017c:
					num3 = num4;
					num = 8;
					break;
					IL_0143:
					num = 6;
					break;
					IL_00bd:
					if (!flag)
					{
						num = 2;
						break;
					}
					goto IL_0143;
				}
			}
		}

		private void StopSounds()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((IEnumerable<ulong>)(_sndInstanceIds), (((byte)(1))) != 0);
			_sndInstanceIds.Clear();
		}

		private void PlayTableSounds(List<Sound> sounds)
		{
			int num = 5;
			int num8 = default;
			VGameAudioManager vGameAudioManager3 = default;
			int num18 = default;
			object obj7 = default;
			long num17 = default;
			int num16 = default;
			object obj6 = default;
			int num15 = default;
			int num14 = default;
			object obj5 = default;
			ulong num2 = default;
			Sound sound = default;
			VGameAudioManager vGameAudioManager = default;
			int num3 = default;
			object obj = default;
			long num4 = default;
			int num5 = default;
			object obj2 = default;
			int num6 = default;
			int num7 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				VGameAudioManager vGameAudioManager4;
				int num19;
				object obj8;
				long num20;
				int num21;
				object obj9;
				int num22;
				int num23;
				object obj10;
				object obj11;
				switch (num)
				{
				case 10:
					num = ((num8 < sounds.Count) ? 0 : 4);
					break;
				case 3:
					vGameAudioManager4 = vGameAudioManager3;
					num19 = num18;
					obj8 = obj7;
					num20 = num17;
					num21 = num16;
					obj9 = obj6;
					num22 = num15;
					num23 = num14;
					obj10 = obj5;
					obj11 = null;
					goto IL_0208;
				default:
					num8 = 0;
					goto IL_00aa;
				case 6:
					_sndInstanceIds.Add(num2);
					goto IL_0087;
				case 0:
					sound = sounds[num8];
					if (sound != null)
					{
						num = 9;
						break;
					}
					goto IL_0087;
				case 1:
					vGameAudioManager4 = vGameAudioManager3;
					num19 = num18;
					obj8 = obj7;
					num20 = num17;
					num21 = num16;
					obj9 = obj6;
					num22 = num15;
					num23 = num14;
					obj10 = obj5;
					obj11 = ((Sound)(sound)).Bank;
					goto IL_0208;
				case 7:
				{
					VGameAudioManager vGameAudioManager2 = VGameAudioManager.Instance;
					int num9 = 0;
					string text = ((Sound)(sound)).Event;
					long num10 = 0;
					int num11 = 0;
					int num12 = ((Sound)(sound)).StopFadeTime;
					int num13 = ((Sound)(sound)).StopFadeCurve;
					if (!string.IsNullOrEmpty(((Sound)(sound)).Bank))
					{
						obj5 = null;
						num14 = num13;
						num15 = num12;
						obj6 = null;
						num16 = num11;
						num17 = num10;
						obj7 = text;
						num18 = num9;
						vGameAudioManager3 = vGameAudioManager2;
						num = 1;
					}
					else
					{
						obj5 = null;
						num14 = num13;
						num15 = num12;
						obj6 = null;
						num16 = num11;
						num17 = num10;
						obj7 = text;
						num18 = num9;
						vGameAudioManager3 = vGameAudioManager2;
						num = 3;
					}
					break;
				}
				case 8:
					num8 += 1;
					goto IL_00aa;
				case 9:
					if (!string.IsNullOrEmpty(((Sound)(sound)).Event))
					{
						num = 7;
						break;
					}
					goto IL_0087;
				case 2:
					num2 = ((VGameAudioManager)(vGameAudioManager)).Play((SoundType)(num3), (string)(obj), ((ulong)num4), (((byte)num5)) != 0, ((Vector3[])obj2), (num6), (num7), (GameObject)(obj3), (string)(obj4), (((byte)(1))) != 0);
					if (num2 != 0L)
					{
						num = 6;
						break;
					}
					goto IL_0087;
				case 4:
					{
						((CharacterWwiseEventClip)(this)).ApplyRealtimeParams();
						return;
					}
					IL_00aa:
					num = 10;
					break;
					IL_0208:
					obj4 = obj11;
					obj3 = obj10;
					num7 = num23;
					num6 = num22;
					obj2 = obj9;
					num5 = num21;
					num4 = num20;
					obj = obj8;
					num3 = num19;
					vGameAudioManager = vGameAudioManager4;
					num = 2;
					break;
					IL_0087:
					num = 8;
					break;
				}
			}
		}

		private void PlaySingleEvent(string eventName)
		{
			ulong num2 = default;
						goto __obf_state_569_default;
			__obf_state_569_2:
				((CharacterWwiseEventClip)(this)).SeekSounds((startOffsetMs));
				return;
			__obf_state_569_default:
				num2 = ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)(eventName), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (fadeoutTime), (fadeoutCurveId), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				if (num2 != 0L)
				{
					goto __obf_state_569_1;
				}
				return;
			__obf_state_569_1:
				_sndInstanceIds.Add(num2);
				((CharacterWwiseEventClip)(this)).ApplyRealtimeParams();
				if (startOffsetMs > 0)
				{
					goto __obf_state_569_2;
				}
				return;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		private void ApplyRealtimeParams()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= _sndInstanceIds.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetVolumeDb((_sndInstanceIds[num2]), (volumeDb));
					((VGameAudioManager)(VGameAudioManager.Instance)).SetPan((_sndInstanceIds[num2]), (pan));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				num = 0;
			}
		}

		private void OnVolumeDbChanged()
		{
			((CharacterWwiseEventClip)(this)).ApplyRealtimeParams();
		}

		private void OnPanChanged()
		{
			((CharacterWwiseEventClip)(this)).ApplyRealtimeParams();
		}

		[AsyncStateMachine(typeof(<Undo>d__57))]
		private unsafe ETTask Undo()
		{
			<Undo>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterWwiseEventClip.<Undo>d__57*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
