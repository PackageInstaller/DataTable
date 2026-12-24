namespace Slate
{
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[UniqueElement]
	[Name("Tag Track")]
	[Description("维护抽象Tag到实际Tag的映射关系")]
	public class TagTrack : ActionTrack, IKeepLastFrameHandler
	{
		public sealed class Subtitles
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <OpenAsync>d__16 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Subtitles <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					Subtitles subtitles = <>4__this;
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							subtitles._opening = (byte)(1) != 0;
						}
						try
						{
							int num2 = ((num == 0) ? 1 : 3);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00ce;
								default:
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("DialoguePanel"), (TagTrack.Subtitles)(subtitles), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_00ce;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00ce:
									num2 = 0;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									subtitles._opening = (byte)(0) != 0;
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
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

			private SubtitleClip _top;

			private SubtitleClip _bottom;

			private bool _opening;

			public DialogueText Top { get; private set; }

			public DialogueText Bottom { get; private set; }

			public Action Refresh { private get; set; }

			internal void Set(SubtitleClip top, SubtitleClip bottom)
			{
				int num = 1;
				Subtitles subtitles5 = default;
				Subtitles subtitles3 = default;
				object obj2 = default;
				Subtitles subtitles6 = default;
				object obj4 = default;
				Subtitles subtitles2 = default;
				while (true)
				{
					Subtitles subtitles4;
					object obj3;
					Subtitles subtitles;
					object obj;
					switch (num)
					{
					case 17:
						_top = top;
						_bottom = bottom;
						num = ((((TagTrack.Subtitles)(this)).Refresh != null) ? 11 : 6);
						break;
					case 7:
						if (!(UnityEngine.Object)(bottom))
						{
							subtitles5 = this;
							num = 16;
						}
						else
						{
							subtitles5 = this;
							num = 0;
						}
						break;
					case 16:
						subtitles4 = subtitles5;
						obj3 = null;
						goto IL_0247;
					case 14:
						if (((TagTrack.Subtitles)(this)).Bottom != null)
						{
							goto IL_0056;
						}
						return;
					default:
						if ((object)_top == top)
						{
							num = 4;
							break;
						}
						goto IL_0163;
					case 0:
						subtitles4 = subtitles5;
						obj3 = ((SubtitleClip)(bottom)).Resolve();
						goto IL_0247;
					case 8:
						((TagTrack.Subtitles)(subtitles3)).Top = (DialogueText)(obj2);
						goto IL_0158;
					case 12:
						if ((object)bottom != _bottom)
						{
							num = 7;
							break;
						}
						goto IL_01ec;
					case 10:
						((TagTrack.Subtitles)(subtitles6)).Bottom = (DialogueText)(obj4);
						goto IL_01ec;
					case 13:
						if (((TagTrack.Subtitles)(this)).Top == null)
						{
							num = 14;
							break;
						}
						goto IL_0056;
					case 5:
						if ((object)top != _top)
						{
							num = 2;
							break;
						}
						goto IL_0158;
					case 6:
						if (!_opening)
						{
							num = 13;
							break;
						}
						return;
					case 2:
						if (!(UnityEngine.Object)(top))
						{
							subtitles2 = this;
							num = 3;
						}
						else
						{
							subtitles2 = this;
							num = 15;
						}
						break;
					case 3:
						subtitles = subtitles2;
						obj = null;
						goto IL_0220;
					case 11:
						((TagTrack.Subtitles)(this)).Refresh();
						return;
					case 15:
						subtitles = subtitles2;
						obj = ((SubtitleClip)(top)).Resolve();
						goto IL_0220;
					case 9:
						((ETTask)(((TagTrack.Subtitles)(this)).OpenAsync())).Coroutine();
						return;
					case 4:
						{
							if ((object)_bottom == bottom)
							{
								return;
							}
							goto IL_0163;
						}
						IL_0220:
						obj2 = obj;
						subtitles3 = subtitles;
						num = 8;
						break;
						IL_0163:
						num = 5;
						break;
						IL_0056:
						num = 9;
						break;
						IL_0247:
						obj4 = obj3;
						subtitles6 = subtitles4;
						num = 10;
						break;
						IL_01ec:
						num = 17;
						break;
						IL_0158:
						num = 12;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<OpenAsync>d__16))]
			private unsafe ETTask OpenAsync()
			{
				<OpenAsync>d__16 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TagTrack.Subtitles.<OpenAsync>d__16*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			public string t;

			internal bool <GetConfiguredAbstractTags>b__0(string x)
			{
				return string.Equals(x, t, (StringComparison)5);
			}
		}

		[SerializeField]
		[Tooltip("Cutscene内配置的Tag映射（抽象Tag -> 实际Tag）")]
		private List<TagAliasMapping> _tagMappings = new List<TagAliasMapping>();

		private Dictionary<string, string> _runtimeTagMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private readonly HashSet<ActorGroup> _mediaOnlyGroups = new HashSet<ActorGroup>();

		private readonly List<SubtitleClip> _subtitles = new List<SubtitleClip>();

		private readonly List<WwiseEventClip> _audioClips = new List<WwiseEventClip>();

		private readonly Dictionary<WwiseEventClip, ulong> _runningAudio = new Dictionary<WwiseEventClip, ulong>();

		private readonly List<WwiseEventClip> _nextAudio = new List<WwiseEventClip>();

		private readonly List<WwiseEventClip> _leavingAudio = new List<WwiseEventClip>();

		private bool _audioPaused;

		private float _lastAudioTime = 943836882;

		private Subtitles _display;

		private bool _warnedOverlap;

		private bool _groupsChanged;

		private bool _stopping;

		public void SetRuntimeTagMapping(string abstractTag, string actualTag)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!string.IsNullOrWhiteSpace(actualTag)) ? 1 : 2);
					continue;
				case 2:
					_runtimeTagMappings.Remove(abstractTag);
					return;
				case 1:
					_runtimeTagMappings[abstractTag] = actualTag;
					return;
				}
				if (string.IsNullOrWhiteSpace(abstractTag))
				{
					return;
				}
				num = 3;
			}
		}

		public void SetRuntimeTagMappings(IDictionary<string, string> mappings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_runtimeTagMappings.Clear();
					if (mappings == null)
					{
						return;
					}
					break;
				case 1:
				{
					string text = string.Empty;
					using (IEnumerator<KeyValuePair<string, string>> enumerator = mappings.GetEnumerator())
					{
						while (true)
						{
							IL_0086:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0051;
								}
								KeyValuePair<string, string> current = enumerator.Current;
								text = ZString.Format((string)("{0} {1}"), (string)(text), (current));
								goto IL_0086;
								continue;
								end_IL_0051:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
					{
						Log.Info((string)(ZString.Format((string)("SetRuntimeTagMappings: {0}"), (string)(text))));
						using IEnumerator<KeyValuePair<string, string>> enumerator = mappings.GetEnumerator();
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							KeyValuePair<string, string> current2 = enumerator.Current;
							((TagTrack)(this)).SetRuntimeTagMapping((string)(current2.Key), (string)(current2.Value));
						}
					}
					}
				}
				}
				num = 1;
			}
		}

		public void ClearRuntimeTagMappings()
		{
			_runtimeTagMappings.Clear();
		}

		public string ResolveTag(string abstractTag)
		{
			int num = 7;
			int num2 = default;
			TagAliasMapping tagAliasMapping = default;
			string value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 >= _tagMappings.Count)
					{
						break;
					}
					num = 11;
					continue;
				case 3:
					if (!string.IsNullOrWhiteSpace(tagAliasMapping.actualTag))
					{
						num = 5;
						continue;
					}
					goto IL_00fe;
				case 8:
					if (string.Equals(tagAliasMapping.abstractTag, abstractTag, (StringComparison)5))
					{
						num = 3;
						continue;
					}
					goto IL_00fe;
				case 1:
					if (_tagMappings != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (!string.IsNullOrWhiteSpace(value))
					{
						return value;
					}
					goto IL_005f;
				case 9:
					if (!string.IsNullOrWhiteSpace(tagAliasMapping.abstractTag))
					{
						num = 8;
						continue;
					}
					goto IL_00fe;
				case 11:
					tagAliasMapping = _tagMappings[num2];
					if (tagAliasMapping != null)
					{
						num = 9;
						continue;
					}
					goto IL_00fe;
				case 5:
					return tagAliasMapping.actualTag;
				case 0:
					if (_runtimeTagMappings.TryGetValue(abstractTag, out value))
					{
						num = 4;
						continue;
					}
					goto IL_005f;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0079;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0079;
				default:
					{
						if (!string.IsNullOrWhiteSpace(abstractTag))
						{
							num = 0;
							continue;
						}
						return string.Empty;
					}
					IL_005f:
					num = 1;
					continue;
					IL_0079:
					num = 6;
					continue;
					IL_00fe:
					num = 10;
					continue;
				}
				break;
			}
			return abstractTag;
		}

		public HashSet<string> ResolveTags(IEnumerable<string> abstractTags)
		{
			int num = 1;
			HashSet<string> hashSet = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					if (abstractTags == null)
					{
						return hashSet;
					}
					break;
				case 0:
				{
					using IEnumerator<string> enumerator = abstractTags.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								string current = enumerator.Current;
								text = ((TagTrack)(this)).ResolveTag((string)(current));
								if (!string.IsNullOrWhiteSpace(text))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								((HashSet<string>)(hashSet)).Add((string)(text));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return hashSet;
							}
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public List<string> GetConfiguredAbstractTags()
		{
			int num = 8;
			<>c__DisplayClass19_0 obj = default;
			TagAliasMapping tagAliasMapping = default;
			List<string> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					obj.t = tagAliasMapping.abstractTag.Trim();
					if (!list.Exists(obj.<GetConfiguredAbstractTags>b__0))
					{
						num = 7;
						break;
					}
					goto IL_00a0;
				case 3:
					if (!string.IsNullOrWhiteSpace(tagAliasMapping.abstractTag))
					{
						num = 5;
						break;
					}
					goto IL_00a0;
				case 4:
					num2 = 0;
					goto IL_0037;
				default:
					list = new List<string>();
					if (_tagMappings == null)
					{
						return list;
					}
					num = 4;
					break;
				case 6:
					obj = new <>c__DisplayClass19_0();
					tagAliasMapping = _tagMappings[num2];
					if (tagAliasMapping != null)
					{
						num = 3;
						break;
					}
					goto IL_00a0;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0037;
				case 7:
					list.Add(obj.t);
					goto IL_00a0;
				case 2:
					num = ((num2 >= _tagMappings.Count) ? 0 : 6);
					break;
				case 0:
					{
						list.Sort(StringComparer.OrdinalIgnoreCase);
						return list;
					}
					IL_0037:
					num = 2;
					break;
					IL_00a0:
					num = 1;
					break;
				}
			}
		}

		internal bool IsMediaOnlyGroup(ActorGroup group)
		{
			return ((HashSet<Slate.ActorGroup>)(_mediaOnlyGroups)).Contains((Slate.ActorGroup)(group));
		}

		private bool MatchesAt(string groupTag, float time)
		{
			switch (0)
			{
			default:
			{
				List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
				try
				{
					TagClip tagClip = default;
					while (true)
					{
						IL_009a:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (time >= ((Slate.ActionClip)(tagClip)).startTime)
								{
									num = 6;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0036;
								}
								num = 1;
								continue;
							case 4:
								if (((TagClip)(tagClip)).MatchesTag((string)(groupTag), (TagTrack)(this)))
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (((Behaviour)(tagClip)).enabled)
								{
									num = 5;
									continue;
								}
								break;
							case 6:
								if (time < ((Slate.ActionClip)(tagClip)).endTime)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								return (byte)(1) != 0;
							default:
								tagClip = enumerator.Current as TagClip;
								if ((object)tagClip != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_009a;
							continue;
							end_IL_0036:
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
			}
		}

		protected override bool OnInitialize()
		{
			Cutscene cutscene = default;
						goto __obf_state_322_default;
			__obf_state_322_5:
				Log.Error((string)("[Story][TagTrack] Pre-init failed (cutscene/groups null?)"));
				return (byte)(0) != 0;
			__obf_state_322_default:
				cutscene = ((CutsceneTrack)(this)).parentCutscene as Cutscene;
				if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_322_2;
				}
				goto IL_006a;
			__obf_state_322_0:
				if (cutscene.groups != null)
				{
					goto __obf_state_322_4;
				}
				goto IL_008f;
			__obf_state_322_3:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_322_0;
				}
				goto IL_008f;
			__obf_state_322_2:
				cutscene = ((CutsceneTrack)(this)).root as Cutscene;
				goto IL_006a;
			__obf_state_322_4:
				{
					((TagTrack)(this)).CollectGroups((Cutscene)(cutscene), (((byte)(1))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_008f:
				goto __obf_state_322_5;
			IL_006a:
				goto __obf_state_322_3;


		}

		private void CollectGroups(Cutscene cutscene, bool initializeActors)
		{
			switch (0)
			{
			default:
			{
				_groupsChanged = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((HashSet<Slate.ActorGroup>)(_mediaOnlyGroups)).Clear();
				_subtitles.Clear();
				_audioClips.Clear();
				List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
				try
				{
					ActorGroup actorGroup = default;
					bool flag = default;
					CutsceneGroup current = default;
					CutsceneTrack current2 = default;
					SubtitleClip subtitleClip = default;
					ActionClip current3 = default;
					WwiseEventClip wwiseEventClip = default;
					while (true)
					{
						int num = 6;
						while (true)
						{
							switch (num)
							{
							case 2:
								num = (((Slate.IDirectable)(actorGroup)).Initialize() ? 1 : 0);
								continue;
							default:
								((HashSet<Slate.ActorGroup>)(_mediaOnlyGroups)).Add((Slate.ActorGroup)(actorGroup));
								break;
							case 3:
								((GameObject)(((CutsceneGroup)(actorGroup)).actor)).SetActive((((byte)(0))) != 0);
								break;
							case 1:
								if (actorGroup.AutoInactiveOnRelease)
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								if ((UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor) != (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								Log.Info((string)(ZString.Format((string)("[Story][TagTrack] Pre-init group '{0}' failed (actor null?), TagClip will handle"), (string)(((CutsceneGroup)(actorGroup)).name))));
								break;
							case 6:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											break;
										default:
											goto IL_00c9;
										case 0:
											goto IL_00e9;
										case 3:
											goto end_IL_0072;
										}
										flag = (((CutsceneGroup)(current)).isActive ? 1 : 0) == 0;
										if (flag)
										{
											num = 0;
											continue;
										}
										goto IL_00c0;
										IL_00e9:
										if (string.IsNullOrWhiteSpace(((CutsceneGroup)(current)).Tag))
										{
											goto end_IL_0383;
										}
										goto IL_00c0;
										IL_00c9:
										current = enumerator.Current;
										actorGroup = current as ActorGroup;
										if ((object)actorGroup == null)
										{
											goto end_IL_0383;
										}
										num = 1;
										continue;
										IL_00c0:
										num = 3;
										continue;
										end_IL_0072:
										break;
									}
									bool flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									bool flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(current)).tracks.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (!(current2 is SayActionTrack))
														{
															break;
														}
														goto IL_0174;
													default:
														current2 = enumerator2.Current;
														if (!((CutsceneTrack)(current2)).isTrackActive)
														{
															break;
														}
														if (!flag)
														{
															num = 2;
															continue;
														}
														goto IL_0174;
													case 0:
														{
															List<ActionClip>.Enumerator enumerator3 = ((CutsceneTrack)(current2)).clips.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_0238:
																	num = 4;
																	while (true)
																	{
																		switch (num)
																		{
																		case 3:
																			flag2 = (byte)(1) != 0;
																			_subtitles.Add(subtitleClip);
																			break;
																		case 2:
																			subtitleClip = current3 as SubtitleClip;
																			if ((object)subtitleClip != null)
																			{
																				num = 3;
																				continue;
																			}
																			goto IL_02c0;
																		case 0:
																			flag2 = (byte)(1) != 0;
																			_audioClips.Add(wwiseEventClip);
																			break;
																		case 4:
																			if (enumerator3.MoveNext())
																			{
																				num = 5;
																				continue;
																			}
																			goto end_IL_01c7;
																		default:
																			current3 = enumerator3.Current;
																			if (current2 is SayActionTrack)
																			{
																				num = 2;
																				continue;
																			}
																			goto IL_02c0;
																		case 6:
																			if (current2 is WwiseTrack)
																			{
																				num = 7;
																				continue;
																			}
																			goto IL_01fe;
																		case 1:
																			flag3 = (byte)(1) != 0;
																			break;
																		case 7:
																			{
																				wwiseEventClip = current3 as WwiseEventClip;
																				if ((object)wwiseEventClip != null)
																				{
																					num = 0;
																					continue;
																				}
																				goto IL_01fe;
																			}
																			IL_01fe:
																			num = 1;
																			continue;
																			IL_02c0:
																			num = 6;
																			continue;
																		}
																		goto IL_0238;
																		continue;
																		end_IL_01c7:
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
																	((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															break;
														}
														IL_0174:
														num = 0;
														continue;
													}
													break;
												}
												continue;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									if (flag)
									{
										if (flag2 && !flag3)
										{
											num = 5;
											continue;
										}
										if (initializeActors)
										{
											num = 2;
											continue;
										}
									}
									break;
								}
								end_IL_0383:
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

		protected override void OnAfterValidate()
		{
			_groupsChanged = (byte)(1) != 0;
		}

		protected override void OnRootEnabled()
		{
			_stopping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected unsafe override void OnUpdate(float time, float previousTime)
		{
			int num = 9;
			Cutscene cutscene = default;
			Cutscene cutscene2 = default;
			SubtitleClip subtitleClip2 = default;
			SubtitleClip subtitleClip = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (_display == null)
					{
						if (YIUIComponent.ClientScene == null)
						{
							return;
						}
						num = 18;
						break;
					}
					goto IL_00cf;
				default:
					if (_stopping)
					{
						return;
					}
					num = 17;
					break;
				case 3:
					cutscene = cutscene2;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 4:
					if (_runningAudio.Count == 0)
					{
						goto IL_0199;
					}
					goto IL_01e2;
				case 17:
					if (!_groupsChanged)
					{
						num = 11;
						break;
					}
					goto IL_0144;
				case 18:
					if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
					{
						return;
					}
					goto IL_00cf;
				case 0:
					if (_runningAudio.Count == 0)
					{
						return;
					}
					goto IL_0144;
				case 14:
					obj = ((CutsceneTrack)(this)).parentCutscene as Cutscene;
					if (obj == null)
					{
						cutscene2 = (Cutscene)obj;
						num = 6;
						break;
					}
					goto IL_02f5;
				case 6:
					obj = ((CutsceneTrack)(this)).root as Cutscene;
					goto IL_02f5;
				case 12:
					if (_display == null)
					{
						num = 2;
						break;
					}
					goto IL_0183;
				case 21:
					((TagTrack)(this)).CollectGroups((Cutscene)(cutscene), (((byte)(0))) != 0);
					goto IL_02d2;
				case 5:
					if (Application.isPlaying)
					{
						num = 15;
						break;
					}
					return;
				case 19:
					((TagTrack)(this)).ClearSubtitles();
					return;
				case 13:
					if (!(UnityEngine.Object)(subtitleClip2))
					{
						num = 19;
						break;
					}
					goto IL_020a;
				case 16:
					((TagTrack)(this)).RefreshAudio((Cutscene)(cutscene));
					goto IL_0199;
				case 20:
					if (_audioClips.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_0144;
				case 10:
					if (_groupsChanged)
					{
						num = 21;
						break;
					}
					goto IL_02d2;
				case 2:
					_display = new Subtitles();
					goto IL_0183;
				case 15:
					((TagTrack)(this)).SelectSubtitles((((Cutscene)(cutscene)).currentTime), out *(SubtitleClip*)((UIntPtr)(&subtitleClip)), out *(SubtitleClip*)((UIntPtr)(&subtitleClip2)));
					if (!(UnityEngine.Object)(subtitleClip))
					{
						num = 13;
						break;
					}
					goto IL_020a;
				case 11:
					if (_subtitles.Count == 0)
					{
						num = 20;
						break;
					}
					goto IL_0144;
				case 7:
					if (_audioClips.Count == 0)
					{
						num = 4;
						break;
					}
					goto IL_01e2;
				case 8:
					{
						((TagTrack.Subtitles)(_display)).Set((SubtitleClip)(subtitleClip), (SubtitleClip)(subtitleClip2));
						return;
					}
					IL_00cf:
					num = 12;
					break;
					IL_0144:
					num = 14;
					break;
					IL_01e2:
					num = 16;
					break;
					IL_0199:
					num = 5;
					break;
					IL_020a:
					num = 1;
					break;
					IL_02d2:
					num = 7;
					break;
					IL_0183:
					num = 8;
					break;
					IL_02f5:
					cutscene2 = (Cutscene)obj;
					num = 3;
					break;
				}
			}
		}

		private void RefreshAudio(Cutscene cutscene)
		{
			int num = 0;
			float num2 = default;
			WwiseEventClip current = default;
			ActorGroup actorGroup = default;
			WwiseTrack wwiseTrack = default;
			KeyValuePair<WwiseEventClip, ulong> current2 = default;
			int num3 = default;
			ulong value = default;
			WwiseEventClip current4 = default;
			int num7 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 == 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_0081;
				case 3:
					if (!((CutsceneTrack)(this)).isActive)
					{
						goto IL_005c;
					}
					num = 1;
					break;
				default:
					num2 = ((Cutscene)(cutscene)).currentTime;
					if (!(num2 >= ((Cutscene)(cutscene)).length))
					{
						num = 5;
						break;
					}
					goto IL_005c;
				case 2:
					if (((Cutscene)(cutscene)).previousTime > 1913848805)
					{
						goto IL_005c;
					}
					goto IL_0081;
				case 4:
					((TagTrack)(this)).ClearAudio();
					return;
				case 1:
					{
						_nextAudio.Clear();
						List<WwiseEventClip>.Enumerator enumerator = _audioClips.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0229:
								num = 6;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (((Behaviour)(current)).enabled)
										{
											num = 9;
											continue;
										}
										break;
									case 3:
										actorGroup = ((CutsceneTrack)(wwiseTrack)).parent as ActorGroup;
										if ((object)actorGroup != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (!((CutsceneGroup)(actorGroup)).isActive)
										{
											num = 0;
											continue;
										}
										break;
									case 9:
										if (!(num2 < ((Slate.ActionClip)(current)).startTime))
										{
											num = 5;
											continue;
										}
										break;
									case 10:
										_nextAudio.Add(current);
										break;
									case 5:
										if (!(num2 >= ((Slate.ActionClip)(current)).endTime))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										wwiseTrack = ((Slate.ActionClip)(current)).parent as WwiseTrack;
										if ((object)wwiseTrack != null)
										{
											num = 7;
											continue;
										}
										break;
									case 6:
										if (enumerator.MoveNext())
										{
											num = 8;
											continue;
										}
										goto end_IL_00dc;
									case 7:
										if (((CutsceneTrack)(wwiseTrack)).isTrackActive)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (((TagTrack)(this)).MatchesAt((string)(((CutsceneGroup)(actorGroup)).Tag), (num2)))
										{
											num = 10;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current))
										{
											num = 4;
											continue;
										}
										break;
									}
									goto IL_0229;
									continue;
									end_IL_00dc:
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
						switch (0)
						{
						default:
						{
							_leavingAudio.Clear();
							Dictionary<WwiseEventClip, ulong>.Enumerator enumerator2 = _runningAudio.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0311:
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator2.Current;
											if (!_nextAudio.Contains(current2.Key))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											_leavingAudio.Add(current2.Key);
											break;
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_02fc;
										}
										goto IL_0311;
										continue;
										end_IL_02fc:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							switch (0)
							{
							default:
								enumerator = _leavingAudio.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03e9:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_03cb;
												}
												num = 0;
												continue;
											}
											WwiseEventClip current3 = enumerator.Current;
											TagTrack.StopAudioInstance((_runningAudio[current3]));
											_runningAudio.Remove(current3);
											goto IL_03e9;
											continue;
											end_IL_03cb:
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
								num = 3;
								while (true)
								{
									int num8;
									switch (num)
									{
									case 1:
										num8 = 1;
										goto IL_04c6;
									default:
										num = (((Cutscene)(cutscene)).isPaused ? 1 : 2);
										break;
									case 2:
										num8 = (((Slate.IDirector)(((CutsceneTrack)(this)).root)).isPaused ? 1 : 0);
										goto IL_04c6;
									case 0:
										{
											bool flag = (byte)num3 != 0;
											bool flag2 = ((TagTrack)(this)).NeedsAudioSeek((Cutscene)(cutscene), (num2));
											enumerator = _nextAudio.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0697:
													num = 3;
													while (true)
													{
														int num5;
														switch (num)
														{
														case 10:
															((VGameAudioManager)(VGameAudioManager.Instance)).SeekToMs((value), (Mathf.Max((0), (((WwiseEventClip)(current4)).GetSeekMs((num2 - ((Slate.ActionClip)(current4)).startTime))))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
															goto IL_05c6;
														case 8:
															((VGameAudioManager)(VGameAudioManager.Instance)).SeekToMs((value), (num7), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
															break;
														case 5:
															((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((value), (((byte)(1))) != 0);
															goto IL_078b;
														default:
															current4 = enumerator.Current;
															num5 = (((_runningAudio.TryGetValue(current4, out value) ? 1 : 0) == 0) ? 1 : 0);
															if (value != 0L)
															{
																num4 = num5;
																num = 0;
																continue;
															}
															goto IL_07bb;
														case 1:
															TagTrack.SetInstancePaused((value), ((flag ? ((byte)1) : ((byte)0))) != 0);
															break;
														case 2:
															num5 = num4;
															value = (_runningAudio[current4] = (ulong)(0));
															goto IL_07bb;
														case 12:
															value = TagTrack.PlayAudioInstance((WwiseEventClip)(current4));
															_runningAudio[current4] = value;
															if (value == 0L)
															{
																break;
															}
															if (flag)
															{
																num = 5;
																continue;
															}
															goto IL_078b;
														case 7:
															num7 = ((WwiseEventClip)(current4)).GetSeekMs((num2 - ((Slate.ActionClip)(current4)).startTime));
															if (num7 > 0)
															{
																num = 8;
																continue;
															}
															break;
														case 0:
															num5 = num4;
															if (!((VGameAudioManager)(VGameAudioManager.Instance)).IsPlaying((value)))
															{
																num4 = num5;
																num = 2;
																continue;
															}
															goto IL_07bb;
														case 3:
															if (!enumerator.MoveNext())
															{
																goto end_IL_04fa;
															}
															num = 9;
															continue;
														case 11:
															if (num4 == 0)
															{
																if (value == 0L)
																{
																	num = 6;
																	continue;
																}
																goto IL_05de;
															}
															goto IL_05ea;
														case 4:
															if (_audioPaused != flag)
															{
																num = 1;
																continue;
															}
															break;
														case 6:
															{
																if (!(num2 < _lastAudioTime))
																{
																	goto IL_05de;
																}
																goto IL_05ea;
															}
															IL_05de:
															if (value == 0L)
															{
																break;
															}
															if (flag2)
															{
																num = 10;
																continue;
															}
															goto IL_05c6;
															IL_05c6:
															num = 4;
															continue;
															IL_05ea:
															num = 12;
															continue;
															IL_07bb:
															num4 = num5;
															num = 11;
															continue;
															IL_078b:
															num = 7;
															continue;
														}
														goto IL_0697;
														continue;
														end_IL_04fa:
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
											switch (0)
											{
											}
											_audioPaused = flag;
											_lastAudioTime = num2;
											return;
										}
										IL_04c6:
										num3 = num8;
										num = 0;
										break;
									}
								}
							}
						}
						}
					}
					IL_0081:
					num = 3;
					break;
					IL_005c:
					num = 4;
					break;
				}
			}
		}

		private static ulong PlayAudioInstance(WwiseEventClip clip)
		{
			CTriggerStateGroup cTriggerStateGroup = default;
						goto __obf_state_323_default;
			__obf_state_323_1:
				if (string.IsNullOrWhiteSpace(clip.soundBank))
				{
					goto IL_00c8;
				}
				goto __obf_state_323_0;
			__obf_state_323_0:
				cTriggerStateGroup = ((TbTriggerStateGroup)(((Tables)(CfgManager.tables)).TbTriggerStateGroup)).GetOrDefault((string)(clip.soundEvent));
				if (cTriggerStateGroup != null)
				{
					goto __obf_state_323_3;
				}
				goto IL_00d3;
			__obf_state_323_2:
				Log.Warning((string)("[Tag音频] " + clip.soundEvent + " 使用共享 StateGroup，请放在公共轨道上"));
				return (ulong)(0);
			__obf_state_323_3:
				if (((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID != 0)
				{
					goto __obf_state_323_2;
				}
				goto IL_00d3;
			__obf_state_323_default:
				if (!string.IsNullOrWhiteSpace(clip.soundEvent))
				{
					goto __obf_state_323_1;
				}
				goto IL_00c8;
			__obf_state_323_6:
				return (ulong)(0);
			__obf_state_323_4:
				{
					return ((WwiseEventClip)(clip)).PlayInstance();
				}
			IL_00d3:
				goto __obf_state_323_4;
			IL_00c8:
				goto __obf_state_323_6;


		}

		private static void StopAudioInstance(ulong id)
		{
			if (id != 0L)
			{
				switch (0)
				{
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((id), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		private static void SetInstancePaused(ulong id, bool paused)
		{
			switch ((!paused) ? 1 : 0)
			{
			default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((id), (((byte)(1))) != 0);
				break;
			case 1:
				((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((id), (((byte)(1))) != 0);
				break;
			}
		}

		internal void SetAudioPaused(bool paused)
		{
			int num = 1;
			ulong current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_audioPaused == paused)
					{
						return;
					}
					break;
				case 0:
				{
					_audioPaused = paused;
					Dictionary<WwiseEventClip, ulong>.ValueCollection.Enumerator enumerator = _runningAudio.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 2:
									TagTrack.SetInstancePaused((current), ((paused ? ((byte)1) : ((byte)0))) != 0);
									break;
								default:
									current = enumerator.Current;
									if (current != 0L)
									{
										num = 2;
										continue;
									}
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
				num = 0;
			}
		}

		private bool NeedsAudioSeek(Cutscene cutscene, float time)
		{
			float num3 = default;
						goto __obf_state_324_default;
			__obf_state_324_8:
				num3 = ExprUtility.Multiply((num3), (((Cutscene)(cutscene)).playbackSpeed));
				goto IL_0123;
			__obf_state_324_1:
				if (time == _lastAudioTime)
				{
					goto IL_012e;
				}
				goto __obf_state_324_9;
			__obf_state_324_4:
				num3 = ((Slate.IDirector)(((CutsceneTrack)(this)).root)).playbackSpeed;
				if (((CutsceneTrack)(this)).root != cutscene)
				{
					goto __obf_state_324_8;
				}
				goto IL_0123;
			__obf_state_324_7:
				if (!StoryFlowLoopAreaJumpExemption.IsExempt((Slate.IDirector)(((CutsceneTrack)(this)).root)))
				{
					goto __obf_state_324_6;
				}
				goto IL_00c6;
			__obf_state_324_6:
				if (StoryFlowLoopAreaJumpExemption.IsExempt((Slate.IDirector)(cutscene)))
				{
					goto IL_00c6;
				}
				goto __obf_state_324_4;
			__obf_state_324_9:
				if (!(time < _lastAudioTime))
				{
					goto __obf_state_324_7;
				}
				goto IL_00c6;
			__obf_state_324_3:
				return (byte)(1) != 0;
			__obf_state_324_default:
				if (!(_lastAudioTime < 1913848805))
				{
					goto __obf_state_324_1;
				}
				goto IL_012e;
			__obf_state_324_0:
				return (byte)(0) != 0;
			__obf_state_324_5:
				{
					float num2 = Mathf.Max((Time.deltaTime), (Time.unscaledDeltaTime)) * Mathf.Abs((num3));
					return ExprUtility.Subtract((time), (_lastAudioTime)) > Mathf.Max((1657413863), (ExprUtility.Add((num2), (-1492999995 * ((Cutscene)(cutscene)).cutsceneDeltaTime))));
				}
			IL_012e:
				goto __obf_state_324_0;
			IL_0123:
				goto __obf_state_324_5;
			IL_00c6:
				goto __obf_state_324_3;


		}

		private void ClearAudio()
		{
			switch (0)
			{
			}
			Dictionary<WwiseEventClip, ulong>.ValueCollection.Enumerator enumerator = _runningAudio.Values.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0063:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 1;
							continue;
						}
						TagTrack.StopAudioInstance((enumerator.Current));
						goto IL_0063;
						continue;
						end_IL_0033:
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
			switch (0)
			{
			}
			_runningAudio.Clear();
			_nextAudio.Clear();
			_leavingAudio.Clear();
			_audioPaused = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastAudioTime = 943836882;
		}

		private void SelectSubtitles(float time, out SubtitleClip top, out SubtitleClip bottom)
		{
			switch (0)
			{
			default:
			{
				top = (bottom = null);
				List<SubtitleClip>.Enumerator enumerator = _subtitles.GetEnumerator();
				try
				{
					ref SubtitleClip reference = default;
					SubtitleClip current = default;
					ActorGroup actorGroup = default;
					SayActionTrack sayActionTrack = default;
					ref SubtitleClip reference2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							case 7:
								_warnedOverlap = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								Log.Warning((string)($"[Tag字幕] {time:F3}s 同层冲突，保留 {reference.DialogueID}，忽略 {current.DialogueID}"));
								break;
							case 3:
								if (!(time < ((Slate.ActionClip)(current)).startTime))
								{
									num = 9;
									continue;
								}
								break;
							case 8:
								if (!((TagTrack)(this)).MatchesAt((string)(((CutsceneGroup)(actorGroup)).Tag), (time)))
								{
									break;
								}
								goto IL_009f;
							case 2:
								actorGroup = ((CutsceneTrack)(sayActionTrack)).parent as ActorGroup;
								if ((object)actorGroup != null)
								{
									num = 13;
									continue;
								}
								break;
							case 14:
								reference = ref reference2;
								num = ((UnityEngine.Object)(reference) ? 0 : 12);
								continue;
							case 10:
								if (((Behaviour)(current)).enabled)
								{
									num = 3;
									continue;
								}
								break;
							case 13:
								if (!((CutsceneGroup)(actorGroup)).isActive)
								{
									num = 8;
									continue;
								}
								goto IL_009f;
							case 12:
								reference = current;
								break;
							case 0:
								if (!_warnedOverlap)
								{
									num = 7;
									continue;
								}
								break;
							case 6:
								reference2 = ref ((SubtitleClip)(current)).IsTopSubtitle ? ref top : ref bottom;
								num = 14;
								continue;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current))
								{
									num = 10;
									continue;
								}
								break;
							case 11:
								if (((CutsceneTrack)(sayActionTrack)).isTrackActive)
								{
									num = 2;
									continue;
								}
								break;
							case 5:
								sayActionTrack = ((Slate.ActionClip)(current)).parent as SayActionTrack;
								if ((object)sayActionTrack != null)
								{
									num = 11;
									continue;
								}
								break;
							case 9:
								{
									if (!(time >= ((Slate.ActionClip)(current)).endTime))
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_009f:
								num = 6;
								continue;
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

		private void ClearSubtitles()
		{
			int num = 0;
			Subtitles subtitles = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					((TagTrack.Subtitles)(subtitles)).Set((SubtitleClip)(null), (SubtitleClip)(null));
					goto case 1;
				case 3:
					_display = null;
					return;
				}
				_warnedOverlap = (byte)(0) != 0;
				Subtitles display = _display;
				if (display == null)
				{
					subtitles = display;
					num = 1;
				}
				else
				{
					subtitles = display;
					num = 2;
				}
			}
		}

		private void ClearMedia()
		{
			((TagTrack)(this)).ClearAudio();
			((TagTrack)(this)).ClearSubtitles();
		}

		internal void StopTagMedia()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_stopping)
					{
						return;
					}
					break;
				case 0:
					_stopping = (byte)(1) != 0;
					((TagTrack)(this)).ClearMedia();
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
			((TagTrack)(this)).ClearMedia();
		}

		protected override void OnReverse()
		{
			((TagTrack)(this)).ClearMedia();
		}

		protected override void OnRootPreDisabled()
		{
			((TagTrack)(this)).StopTagMedia();
		}

		protected override void OnRootDisabled()
		{
			((TagTrack)(this)).ClearMedia();
		}

		protected override void OnRootDestroyed()
		{
			((TagTrack)(this)).StopTagMedia();
		}

		void IKeepLastFrameHandler.OnKeepLastFrame()
		{
			((TagTrack)(this)).StopTagMedia();
		}
	}
}
