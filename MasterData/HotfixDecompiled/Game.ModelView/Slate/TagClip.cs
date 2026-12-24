namespace Slate
{
	[Attachable(new System.Type[] { typeof(TagTrack) })]
	[Name("标签控制")]
	[Description("标签控制")]
	public class TagClip : ActionClip
	{
		private enum Lifecycle
		{
			None,
			Initialized,
			InitFailed,
			Entered
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		[Tooltip("启用抽象Tag")]
		private bool _enableAbstractTag;

		[SerializeField]
		[HideInInspector]
		[Tooltip("选择要控制的Tag")]
		private List<string> _targetTags = new List<string>();

		[SerializeField]
		[HideInInspector]
		[Tooltip("启用选中Tag的Group")]
		private bool _enableSelectedTags = (byte)(1) != 0;

		private readonly List<ActorGroup> _scopeGroups = new List<ActorGroup>();

		private readonly HashSet<ActorGroup> _enabledGroups = new HashSet<ActorGroup>();

		private readonly HashSet<ActionClip> _enabledClips = new HashSet<ActionClip>();

		private readonly HashSet<ActionClip> _runningClips = new HashSet<ActionClip>();

		private readonly Dictionary<ActorGroup, Lifecycle> _groupLifecycle = new Dictionary<ActorGroup, Lifecycle>();

		private readonly Dictionary<CutsceneTrack, Lifecycle> _trackLifecycle = new Dictionary<CutsceneTrack, Lifecycle>();

		private readonly List<ActionClip> _clipBuffer = new List<ActionClip>();

		private TagTrack TagTrack => ((Slate.ActionClip)(this)).parent as TagTrack;

		public bool EnableAbstractTag => _enableAbstractTag;

		public IReadOnlyList<string> TargetTags => _targetTags;

		public bool EnableSelectedTags => _enableSelectedTags;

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

		public override string info
		{
			get
			{
				int num = 1;
				string text2 = default;
				object obj3 = default;
				object obj2 = default;
				string text3 = default;
				object obj = default;
				while (true)
				{
					string text4;
					switch (num)
					{
					case 0:
						text2 = (string)obj3;
						obj2 = (_enableAbstractTag ? "[抽象] " : "");
						num = 3;
						break;
					case 3:
						text3 = (string)obj2;
						if (_targetTags != null)
						{
							num = 4;
							break;
						}
						goto IL_0087;
					case 5:
						text4 = ZString.Join((string)(", "), (List<string>)(_targetTags));
						goto IL_00d3;
					default:
						obj3 = (_enableSelectedTags ? "启用" : "禁用");
						num = 0;
						break;
					case 4:
						if (_targetTags.Count > 0)
						{
							num = 5;
							break;
						}
						goto IL_0087;
					case 2:
						{
							string text = (string)obj;
							return ZString.Format((string)("{0}{1}\n{2}"), (string)(text2), (string)(text3), (string)(text));
						}
						IL_0087:
						text4 = "未选择";
						goto IL_00d3;
						IL_00d3:
						obj = text4;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsGroupEntered(ActorGroup group)
		{
			int num = 1;
			Lifecycle value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return value == (Lifecycle)3;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!_groupLifecycle.TryGetValue(group, out value)) ? 2 : 0);
			}
		}

		public static bool IsGroupTagEnteredStatic(ActorGroup group)
		{
			int num = 14;
			int num4 = default;
			TagTrack tagTrack = default;
			DirectorGroup directorGroup = default;
			int num2 = default;
			Cutscene cutscene = default;
			int num3 = default;
			TagClip tagClip = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (num4 >= ((CutsceneTrack)(tagTrack)).clips.Count)
					{
						goto IL_0206;
					}
					num = 17;
					break;
				case 9:
					tagTrack = ((CutsceneGroup)(directorGroup)).tracks[num2] as TagTrack;
					if ((object)tagTrack != null)
					{
						num = 2;
						break;
					}
					goto IL_0206;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 0:
					cutscene = ((CutsceneGroup)(group)).root as Cutscene;
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 4 : 6);
					break;
				case 15:
					directorGroup = cutscene.groups[num3] as DirectorGroup;
					if ((object)directorGroup != null)
					{
						num = 13;
						break;
					}
					goto IL_02ce;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ca;
				case 12:
					return (byte)(1) != 0;
				case 5:
					num = ((num3 >= cutscene.groups.Count) ? 16 : 15);
					break;
				case 8:
					if (num2 < ((CutsceneGroup)(directorGroup)).tracks.Count)
					{
						num = 9;
						break;
					}
					goto IL_02ce;
				case 18:
					if (((TagClip)(tagClip)).IsGroupEntered((Slate.ActorGroup)(group)))
					{
						num = 12;
						break;
					}
					goto IL_0287;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_013d;
				case 2:
					num4 = 0;
					goto IL_0149;
				case 17:
					tagClip = ((CutsceneTrack)(tagTrack)).clips[num4] as TagClip;
					if ((object)tagClip != null)
					{
						num = 18;
						break;
					}
					goto IL_0287;
				case 10:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0149;
				case 4:
					num3 = 0;
					goto IL_013d;
				case 13:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ca;
				case 16:
					{
						return (byte)(0) != 0;
					}
					IL_0149:
					num = 11;
					break;
					IL_013d:
					num = 5;
					break;
					IL_0287:
					num = 10;
					break;
					IL_0206:
					num = 3;
					break;
					IL_01ca:
					num = 8;
					break;
					IL_02ce:
					num = 7;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 1;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((TagClip)(this)).ResolveCutscene();
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((TagClip)(this)).ClearAll();
					((TagClip)(this)).CollectScope((Cutscene)(cutscene));
					((TagClip)(this)).InitializeScope();
					((TagClip)(this)).EvaluateEnabledGroups();
					((TagClip)(this)).Tick((((Cutscene)(cutscene)).currentTime), (((Cutscene)(cutscene)).previousTime));
					return;
				}
				num = 0;
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 1;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cutscene)(cutscene)).currentTime >= ((Slate.ActionClip)(this)).endTime)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (!(((Cutscene)(cutscene)).previousTime > ((Cutscene)(cutscene)).currentTime))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((TagClip)(this)).Tick((((Cutscene)(cutscene)).currentTime), (((Cutscene)(cutscene)).previousTime));
					return;
				}
				cutscene = ((TagClip)(this)).ResolveCutscene();
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			((TagClip)(this)).ShutdownAll();
		}

		protected override void OnReverse()
		{
			((TagClip)(this)).ShutdownAll();
		}

		public override void OnPause()
		{
			int num = 2;
			TagTrack tagTrack = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((TagTrack)(tagTrack)).SetAudioPaused((((byte)(1))) != 0);
					return;
				}
				TagTrack tagTrack2 = ((TagClip)(this)).TagTrack;
				if ((object)tagTrack2 == null)
				{
					tagTrack = tagTrack2;
					num = 0;
				}
				else
				{
					tagTrack = tagTrack2;
					num = 1;
				}
			}
		}

		public override void OnResume()
		{
			int num = 2;
			TagTrack tagTrack = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((TagTrack)(tagTrack)).SetAudioPaused((((byte)(0))) != 0);
					return;
				}
				TagTrack tagTrack2 = ((TagClip)(this)).TagTrack;
				if ((object)tagTrack2 == null)
				{
					tagTrack = tagTrack2;
					num = 1;
				}
				else
				{
					tagTrack = tagTrack2;
					num = 0;
				}
			}
		}

		public override void OnCutsceneStopped()
		{
			int num = 2;
			TagTrack tagTrack = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((TagTrack)(tagTrack)).StopTagMedia();
					return;
				}
				TagTrack tagTrack2 = ((TagClip)(this)).TagTrack;
				if ((object)tagTrack2 == null)
				{
					tagTrack = tagTrack2;
					num = 1;
				}
				else
				{
					tagTrack = tagTrack2;
					num = 0;
				}
			}
		}

		private void CollectScope(Cutscene cutscene)
		{
			int num = 3;
			int num4 = default;
			int num2 = default;
			ActorGroup actorGroup = default;
			TagTrack tagTrack2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					if (num4 == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 9:
					if (num2 >= cutscene.groups.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					if (!string.IsNullOrWhiteSpace(((CutsceneGroup)(actorGroup)).Tag))
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 0:
					_scopeGroups.Add(actorGroup);
					goto IL_0059;
				case 1:
					actorGroup = cutscene.groups[num2] as ActorGroup;
					if ((object)actorGroup != null)
					{
						num = 5;
						continue;
					}
					goto IL_0059;
				case 2:
					if (!((CutsceneGroup)(actorGroup)).isActive)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0061;
				case 8:
					num3 = (((TagTrack)(tagTrack2)).IsMediaOnlyGroup((Slate.ActorGroup)(actorGroup)) ? 1 : 0);
					break;
				case 6:
				{
					TagTrack tagTrack = ((TagClip)(this)).TagTrack;
					if ((object)tagTrack == null)
					{
						tagTrack2 = tagTrack;
						num = 10;
					}
					else
					{
						tagTrack2 = tagTrack;
						num = 8;
					}
					continue;
				}
				case 10:
					num3 = 0;
					break;
				case 7:
					{
						num2 += 1;
						goto IL_0061;
					}
					IL_0061:
					num = 9;
					continue;
					IL_0059:
					num = 7;
					continue;
				}
				num4 = num3;
				num = 4;
			}
		}

		private void InitializeScope()
		{
			int num = 5;
			int num2 = default;
			ActorGroup actorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < _scopeGroups.Count)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					actorGroup = _scopeGroups[num2];
					if (!_groupLifecycle.ContainsKey(actorGroup))
					{
						num = 4;
						break;
					}
					goto IL_0048;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 6:
					_groupLifecycle[actorGroup] = (Lifecycle)2;
					Log.Info((string)(ZString.Format((string)("[Story][TagClip] Group '{0}' actor is null, skipping"), (string)(((CutsceneGroup)(actorGroup)).name))));
					goto IL_0048;
				default:
					num2 = 0;
					goto IL_0096;
				case 3:
					_groupLifecycle[actorGroup] = (Lifecycle)(1);
					((TagClip)(this)).InitializeGroupTracks((Slate.ActorGroup)(actorGroup));
					goto IL_0048;
				case 4:
					{
						num = ((!(UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor) == (UnityEngine.Object)(null)) ? 3 : 6);
						break;
					}
					IL_0048:
					num = 0;
					break;
					IL_0096:
					num = 2;
					break;
				}
			}
		}

		private void InitializeGroupTracks(ActorGroup group)
		{
			int num = 0;
			Dictionary<CutsceneTrack, Lifecycle> dictionary2 = default;
			CutsceneTrack cutsceneTrack2 = default;
			CutsceneTrack cutsceneTrack4 = default;
			int num2 = default;
			Dictionary<CutsceneTrack, Lifecycle> dictionary3 = default;
			CutsceneTrack key = default;
			int value = default;
			while (true)
			{
				Dictionary<CutsceneTrack, Lifecycle> dictionary;
				CutsceneTrack cutsceneTrack;
				int num3;
				switch (num)
				{
				case 1:
					dictionary = dictionary2;
					cutsceneTrack = cutsceneTrack2;
					num3 = 2;
					break;
				case 4:
					cutsceneTrack4 = ((CutsceneGroup)(group)).tracks[num2];
					if (((CutsceneTrack)(cutsceneTrack4)).isTrackActive)
					{
						num = 6;
						continue;
					}
					goto IL_0099;
				default:
					num2 = 0;
					goto IL_0032;
				case 6:
					if (!_trackLifecycle.ContainsKey(cutsceneTrack4))
					{
						num = 3;
						continue;
					}
					goto IL_0099;
				case 3:
				{
					Dictionary<CutsceneTrack, Lifecycle> trackLifecycle = _trackLifecycle;
					CutsceneTrack cutsceneTrack3 = cutsceneTrack4;
					if (!((Slate.IDirectable)(cutsceneTrack4)).Initialize())
					{
						cutsceneTrack2 = cutsceneTrack3;
						dictionary2 = trackLifecycle;
						num = 1;
					}
					else
					{
						cutsceneTrack2 = cutsceneTrack3;
						dictionary2 = trackLifecycle;
						num = 2;
					}
					continue;
				}
				case 8:
					dictionary3[key] = (Lifecycle)value;
					goto IL_0099;
				case 2:
					dictionary = dictionary2;
					cutsceneTrack = cutsceneTrack2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 7:
					num2 += 1;
					goto IL_0032;
				case 5:
					{
						if (num2 < ((CutsceneGroup)(group)).tracks.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0032:
					num = 5;
					continue;
					IL_0099:
					num = 7;
					continue;
				}
				value = num3;
				key = cutsceneTrack;
				dictionary3 = dictionary;
				num = 8;
			}
		}

		private void EvaluateEnabledGroups()
		{
			int num2 = default;
			ActorGroup actorGroup = default;
						goto __obf_state_289_default;
			__obf_state_289_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00c2;
			__obf_state_289_default:
				((HashSet<Slate.ActorGroup>)(_enabledGroups)).Clear();
				num2 = 0;
				goto IL_00c2;
			__obf_state_289_3:
				((HashSet<Slate.ActorGroup>)(_enabledGroups)).Add((Slate.ActorGroup)(actorGroup));
				goto IL_0022;
			__obf_state_289_0:
				actorGroup = _scopeGroups[num2];
				if (((TagClip)(this)).MatchesTag((string)(((CutsceneGroup)(actorGroup)).Tag), (TagTrack)(((TagClip)(this)).TagTrack)))
				{
					goto __obf_state_289_3;
				}
				goto IL_0022;
			__obf_state_289_4:
				{
					if (num2 < _scopeGroups.Count)
					{
						goto __obf_state_289_0;
					}
					return;
				}
			IL_00c2:
				goto __obf_state_289_4;
			IL_0022:
				goto __obf_state_289_1;


		}

		private unsafe void EvaluateEnabledClips(float currentTime)
		{
			switch (0)
			{
			default:
			{
				((HashSet<Slate.ActionClip>)(_enabledClips)).Clear();
				HashSet<ActorGroup>.Enumerator enumerator = _enabledGroups.GetEnumerator();
				try
				{
					int num2 = default;
					CutsceneTrack cutsceneTrack = default;
					ActorGroup actorGroup = default;
					Lifecycle value = default;
					ActionClip actionClip = default;
					int num3 = default;
					Lifecycle value2 = default;
					while (true)
					{
						int num = 13;
						while (true)
						{
							switch (num)
							{
							case 1:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_013c;
							case 5:
								if (num2 >= ((CutsceneTrack)(cutsceneTrack)).clips.Count)
								{
									goto IL_02ac;
								}
								num = 11;
								continue;
							default:
								actorGroup = ((HashSet<Slate.ActorGroup>.Enumerator*)((nint)(&enumerator)))->Current;
								if (_groupLifecycle.TryGetValue(actorGroup, out value))
								{
									num = 2;
									continue;
								}
								goto IL_0192;
							case 0:
								if (!(actionClip is WwiseEventClip))
								{
									num = 4;
									continue;
								}
								goto IL_0148;
							case 10:
								num3 += 1;
								goto IL_027d;
							case 6:
								if (_trackLifecycle.TryGetValue(cutsceneTrack, out value2))
								{
									num = 3;
									continue;
								}
								goto IL_010f;
							case 3:
								if (value2 != (Lifecycle)2)
								{
									goto IL_010f;
								}
								goto IL_02ac;
							case 8:
								num3 = 0;
								goto IL_027d;
							case 15:
								cutsceneTrack = ((CutsceneGroup)(actorGroup)).tracks[num3];
								if (((CutsceneTrack)(cutsceneTrack)).isTrackActive)
								{
									num = 6;
									continue;
								}
								goto IL_02ac;
							case 9:
								if (num3 >= ((CutsceneGroup)(actorGroup)).tracks.Count)
								{
									break;
								}
								num = 15;
								continue;
							case 12:
								num2 = 0;
								goto IL_013c;
							case 11:
								actionClip = ((CutsceneTrack)(cutsceneTrack)).clips[num2];
								if (!(actionClip is SubtitleClip))
								{
									num = 0;
									continue;
								}
								goto IL_0148;
							case 13:
								if (((HashSet<Slate.ActorGroup>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 7;
									continue;
								}
								return;
							case 14:
								((HashSet<Slate.ActionClip>)(_enabledClips)).Add((Slate.ActionClip)(actionClip));
								goto IL_0148;
							case 4:
								if (TagClip.IsClipInRange((Slate.ActionClip)(actionClip), (currentTime)))
								{
									num = 14;
									continue;
								}
								goto IL_0148;
							case 2:
								{
									if (value == (Lifecycle)2)
									{
										break;
									}
									goto IL_0192;
								}
								IL_0148:
								num = 1;
								continue;
								IL_0192:
								num = 8;
								continue;
								IL_02ac:
								num = 10;
								continue;
								IL_010f:
								num = 12;
								continue;
								IL_027d:
								num = 9;
								continue;
								IL_013c:
								num = 5;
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

		private void LazyEnterGroup(ActorGroup group)
		{
			Lifecycle value = default;
						goto __obf_state_290_default;
			__obf_state_290_0:
				((GameObject)(((CutsceneGroup)(group)).actor)).Active((((byte)(1))) != 0);
				return;
			__obf_state_290_2:
				if (value == (Lifecycle)(1))
				{
					goto __obf_state_290_1;
				}
				return;
			__obf_state_290_1:
				((Slate.IDirectable)(group)).Enter();
				_groupLifecycle[group] = (Lifecycle)3;
				if ((UnityEngine.Object)(((CutsceneGroup)(group)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_290_0;
				}
				return;
			__obf_state_290_default:
				if (!_groupLifecycle.TryGetValue(group, out value))
				{
					return;
				}
				goto __obf_state_290_2;


		}

		private void LazyEnterTrack(CutsceneTrack track)
		{
			Lifecycle value = default;
						goto __obf_state_291_default;
			__obf_state_291_1:
				if (value != (Lifecycle)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				goto __obf_state_291_0;
			__obf_state_291_default:
				if (_trackLifecycle.TryGetValue(track, out value))
				{
					goto __obf_state_291_1;
				}
				return;
			__obf_state_291_0:
				((Slate.IDirectable)(track)).Enter();
				_trackLifecycle[track] = (Lifecycle)3;
				return;


		}

		private unsafe void Tick(float currentTime, float previousTime)
		{
			switch (0)
			{
			default:
			{
				((TagClip)(this)).EvaluateEnabledClips((currentTime));
				_clipBuffer.Clear();
				HashSet<ActionClip>.Enumerator enumerator = _runningClips.GetEnumerator();
				int num;
				try
				{
					ActionClip actionClip = default;
					while (true)
					{
						IL_00a9:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_0049;
								}
								num = 2;
								continue;
							default:
								actionClip = ((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!((HashSet<Slate.ActionClip>)(_enabledClips)).Contains((Slate.ActionClip)(actionClip)))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								_clipBuffer.Add(actionClip);
								break;
							}
							goto IL_00a9;
							continue;
							end_IL_0049:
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
				int num2 = default;
				CutsceneTrack cutsceneTrack = default;
				ActionClip actionClip2 = default;
				ActorGroup actorGroup = default;
				object obj = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						TagClip.DoExitClip((Slate.ActionClip)(_clipBuffer[num2]));
						((HashSet<Slate.ActionClip>)(_runningClips)).Remove((Slate.ActionClip)(_clipBuffer[num2]));
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0170;
					case 2:
						num = ((num2 >= _clipBuffer.Count) ? 1 : 0);
						break;
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0170;
					case 1:
						{
							_clipBuffer.Clear();
							enumerator = _enabledClips.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02e4:
									num = 8;
									while (true)
									{
										object obj2;
										switch (num)
										{
										case 6:
											if ((UnityEngine.Object)(cutsceneTrack) != (UnityEngine.Object)(null))
											{
												num = 4;
												continue;
											}
											goto IL_033f;
										case 1:
											TagClip.DoUpdateClip((Slate.ActionClip)(actionClip2), (currentTime), (previousTime));
											break;
										case 5:
											actorGroup = (ActorGroup)obj;
											if ((UnityEngine.Object)(actorGroup) != (UnityEngine.Object)(null))
											{
												num = 9;
												continue;
											}
											goto IL_0333;
										default:
											actionClip2 = ((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->Current;
											cutsceneTrack = ((Slate.ActionClip)(actionClip2)).parent as CutsceneTrack;
											if ((UnityEngine.Object)(cutsceneTrack) != (UnityEngine.Object)(null))
											{
												num = 7;
												continue;
											}
											obj2 = null;
											goto IL_0357;
										case 0:
											TagClip.DoEnterClip((Slate.ActionClip)(actionClip2), (currentTime));
											((HashSet<Slate.ActionClip>)(_runningClips)).Add((Slate.ActionClip)(actionClip2));
											break;
										case 7:
											obj2 = ((CutsceneTrack)(cutsceneTrack)).parent as ActorGroup;
											goto IL_0357;
										case 4:
											((TagClip)(this)).LazyEnterTrack((CutsceneTrack)(cutsceneTrack));
											goto IL_033f;
										case 9:
											((TagClip)(this)).LazyEnterGroup((Slate.ActorGroup)(actorGroup));
											goto IL_0333;
										case 8:
											if (((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_01ce;
										case 3:
											{
												num = (((HashSet<Slate.ActionClip>)(_runningClips)).Contains((Slate.ActionClip)(actionClip2)) ? 1 : 0);
												continue;
											}
											IL_033f:
											num = 3;
											continue;
											IL_0333:
											num = 6;
											continue;
											IL_0357:
											obj = obj2;
											num = 5;
											continue;
										}
										goto IL_02e4;
										continue;
										end_IL_01ce:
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
							((TagClip)(this)).TickEnteredTracks((currentTime), (previousTime));
							return;
						}
						IL_0170:
						num = 2;
						break;
					}
				}
			}
			}
		}

		private void TickEnteredTracks(float currentTime, float previousTime)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CutsceneTrack, Lifecycle>.Enumerator enumerator = _trackLifecycle.GetEnumerator();
				try
				{
					KeyValuePair<CutsceneTrack, Lifecycle> current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((Slate.IDirectable)(current.Key)).Update((currentTime), (previousTime));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if (current.Value == (Lifecycle)3)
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
		}

		private unsafe void ShutdownAll()
		{
			switch (0)
			{
			default:
			{
				_clipBuffer.Clear();
				HashSet<ActionClip>.Enumerator enumerator = _runningClips.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_005a:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_003e;
							}
							ActionClip item = ((HashSet<Slate.ActionClip>.Enumerator*)((nint)(&enumerator)))->Current;
							_clipBuffer.Add(item);
							goto IL_005a;
							continue;
							end_IL_003e:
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
				num = 0;
				int num4 = default;
				List<CutsceneTrack> list = default;
				KeyValuePair<CutsceneTrack, Lifecycle> current = default;
				int num3 = default;
				List<ActorGroup> list2 = default;
				KeyValuePair<ActorGroup, Lifecycle> current2 = default;
				int num2 = default;
				ActorGroup actorGroup = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num4 >= 0) ? 1 : 2);
						break;
					case 1:
						TagClip.DoExitClip((Slate.ActionClip)(_clipBuffer[num4]));
						num4 -= 1;
						goto IL_0109;
					default:
						num4 = _clipBuffer.Count - ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0109;
					case 2:
						{
							_clipBuffer.Clear();
							((HashSet<Slate.ActionClip>)(_runningClips)).Clear();
							VGame.Core.Pool.PooledObject<List<CutsceneTrack>> pooledObject = VGame.Core.Pool.ListPool<CutsceneTrack>.Get(out *(List<CutsceneTrack>*)((UIntPtr)(&list)));
							try
							{
								switch (0)
								{
								default:
								{
									Dictionary<CutsceneTrack, Lifecycle>.Enumerator enumerator2 = _trackLifecycle.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0204:
											num = 0;
											while (true)
											{
												switch (num)
												{
												default:
													current = enumerator2.Current;
													if (current.Value == (Lifecycle)3)
													{
														num = 1;
														continue;
													}
													break;
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_01ba;
													}
													num = 2;
													continue;
												case 1:
													list.Add(current.Key);
													break;
												}
												goto IL_0204;
												continue;
												end_IL_01ba:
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
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											num3 = list.Count - (1);
											goto IL_02de;
										case 0:
											num = ((num3 >= 0) ? 1 : 3);
											break;
										case 1:
											((Slate.IDirectable)(list[num3])).Exit();
											num3 = ExprUtility.Subtract((num3), (1));
											goto IL_02de;
										case 3:
											{
												VGame.Core.Pool.PooledObject<List<ActorGroup>> pooledObject2 = VGame.Core.Pool.ListPool<Slate.ActorGroup>.Get(out *(List<Slate.ActorGroup>*)((UIntPtr)(&list2)));
												try
												{
													switch (0)
													{
													default:
													{
														Dictionary<ActorGroup, Lifecycle>.Enumerator enumerator3 = _groupLifecycle.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0386:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 2:
																		list2.Add(current2.Key);
																		break;
																	case 0:
																		if (enumerator3.MoveNext())
																		{
																			num = 1;
																			continue;
																		}
																		goto end_IL_032a;
																	default:
																		current2 = enumerator3.Current;
																		if (current2.Value == (Lifecycle)3)
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	}
																	goto IL_0386;
																	continue;
																	end_IL_032a:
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
														num = 2;
														while (true)
														{
															switch (num)
															{
															case 3:
																num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 6);
																break;
															case 0:
																if ((UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor) != (UnityEngine.Object)(null))
																{
																	num = 4;
																	break;
																}
																goto IL_03ee;
															case 1:
																num2 -= 1;
																goto IL_0483;
															case 6:
																actorGroup = list2[num2];
																((Slate.IDirectable)(actorGroup)).Exit();
																if (actorGroup.AutoInactiveOnRelease)
																{
																	num = 0;
																	break;
																}
																goto IL_03ee;
															default:
																num2 = list2.Count - (1);
																goto IL_0483;
															case 4:
																((GameObject)(((CutsceneGroup)(actorGroup)).actor)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
																goto IL_03ee;
															case 5:
																{
																	((TagClip)(this)).ClearAll();
																	return;
																}
																IL_03ee:
																num = 1;
																break;
																IL_0483:
																num = 3;
																break;
															}
														}
													}
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
											}
											IL_02de:
											num = 0;
											break;
										}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_0109:
						num = 3;
						break;
					}
				}
			}
			}
		}

		private void ClearAll()
		{
			_scopeGroups.Clear();
			((HashSet<Slate.ActorGroup>)(_enabledGroups)).Clear();
			((HashSet<Slate.ActionClip>)(_enabledClips)).Clear();
			((HashSet<Slate.ActionClip>)(_runningClips)).Clear();
			_groupLifecycle.Clear();
			_trackLifecycle.Clear();
		}

		private static void DoEnterClip(ActionClip clip, float currentTime)
		{
			int num = 4;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				default:
					if (!TagClip.IsClipInRange((Slate.ActionClip)(clip), (currentTime)))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					obj4 = obj5;
					obj6 = obj7;
					text = ((UnityEngine.Object)(((Slate.ActionClip)(clip)).actor)).name;
					goto IL_00a9;
				case 0:
				{
					string text2 = ((UnityEngine.Object)(clip)).name;
					if (!(UnityEngine.Object)(((Slate.ActionClip)(clip)).actor) != (UnityEngine.Object)(null))
					{
						obj7 = text2;
						obj5 = "[Story][TagClip] EnterClip {0}|{1}";
						num = 1;
					}
					else
					{
						obj7 = text2;
						obj5 = "[Story][TagClip] EnterClip {0}|{1}";
						num = 2;
					}
					break;
				}
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					text = "null";
					goto IL_00a9;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3))));
						((Slate.IDirectable)(clip)).Enter();
						((Slate.IDirectable)(clip)).Update((((Slate.IDirectable)(clip)).ToLocalTime((currentTime))), (1913848805));
						return;
					}
					IL_00a9:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 3;
					break;
				}
			}
		}

		private static void DoUpdateClip(ActionClip clip, float currentTime, float previousTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!TagClip.IsClipInRange((Slate.ActionClip)(clip), (currentTime)))
					{
						return;
					}
					break;
				case 1:
					((Slate.IDirectable)(clip)).Update((((Slate.IDirectable)(clip)).ToLocalTime((currentTime))), (((Slate.IDirectable)(clip)).ToLocalTime((previousTime))));
					return;
				}
				num = 1;
			}
		}

		private static void DoExitClip(ActionClip clip)
		{
			int num = 3;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					text = ((UnityEngine.Object)(((Slate.ActionClip)(clip)).actor)).name;
					goto IL_0097;
				case 2:
					obj4 = obj5;
					obj6 = obj7;
					text = "null";
					goto IL_0097;
				case 0:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3))));
						return;
					}
					IL_0097:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 0;
					continue;
				}
				((Slate.IDirectable)(clip)).Exit();
				string text2 = ((UnityEngine.Object)(clip)).name;
				if (!(UnityEngine.Object)(((Slate.ActionClip)(clip)).actor) != (UnityEngine.Object)(null))
				{
					obj7 = text2;
					obj5 = "[Story][TagClip] ExitClip {0}|{1}";
					num = 2;
				}
				else
				{
					obj7 = text2;
					obj5 = "[Story][TagClip] ExitClip {0}|{1}";
					num = 1;
				}
			}
		}

		private static bool IsClipInRange(ActionClip clip, float time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Mathf.Approximately((((Slate.ActionClip)(clip)).startTime), (((Slate.ActionClip)(clip)).endTime));
				case 4:
					num = ((!(time < ((Slate.ActionClip)(clip)).endTime)) ? 0 : 3);
					break;
				default:
					num = ((time >= ((Slate.ActionClip)(clip)).startTime) ? 4 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		internal bool MatchesTag(string groupTag, TagTrack mapping)
		{
			int num = 9;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_enableAbstractTag)
					{
						num = 2;
						break;
					}
					goto IL_014d;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0083;
				case 8:
					return _enableSelectedTags;
				case 12:
					if (string.Equals(text, groupTag, (StringComparison)5))
					{
						num = 8;
						break;
					}
					goto IL_00f7;
				case 3:
					text = ((TagTrack)(mapping)).ResolveTag((string)(text));
					goto IL_014d;
				case 5:
					if (_targetTags != null)
					{
						num = 10;
						break;
					}
					goto IL_0174;
				default:
					num = ((!string.IsNullOrWhiteSpace(groupTag)) ? 7 : 0);
					break;
				case 11:
					text = _targetTags[num2];
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 6;
						break;
					}
					goto IL_00f7;
				case 10:
					if (num2 < _targetTags.Count)
					{
						num = 11;
						break;
					}
					goto IL_0174;
				case 7:
					num2 = 0;
					goto IL_0083;
				case 2:
					if ((UnityEngine.Object)(mapping) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_014d;
				case 4:
					{
						return (_enableSelectedTags ? 1 : 0) == 0;
					}
					IL_00f7:
					num = 1;
					break;
					IL_0083:
					num = 5;
					break;
					IL_0174:
					num = 4;
					break;
					IL_014d:
					num = 12;
					break;
				}
			}
		}

		private Cutscene ResolveCutscene()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Cutscene cutscene = ((Slate.ActionClip)(this)).parentCutscene as Cutscene;
					if (!(UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						break;
					}
					return cutscene;
				}
				case 1:
					return ((Slate.ActionClip)(this)).root as Cutscene;
				}
				num = 1;
			}
		}
	}
}
