namespace Slate
{
	[Name("Cutscene特效")]
	[Attachable(new System.Type[] { typeof(CutsceneEffectTrack) })]
	public class CutsceneEffectClip : DirectorActionClip, ICutscenePreload
	{
		[SerializeField]
		private float _length = -649406715;

		[SerializeField]
		private string _dataPath;

		private CutsceneEffectInfo _effectInfo;

		private readonly Dictionary<int, List<ActionClip>> CharacterPlayAnimationClipDict = new Dictionary<int, List<ActionClip>>();

		private readonly Dictionary<int, Dictionary<string, Transform>> EffectVirtualPointDict = new Dictionary<int, Dictionary<string, Transform>>();

		private Transform _jointCamera;

		private Transform _jointUICamera;

		private Transform _jointCutscene;

		private Dictionary<CutsceneEffectClipData, bool> _alreadyPlayEffectDict = new Dictionary<CutsceneEffectClipData, bool>();

		private readonly List<FxInfo> _runtimeEffects = new List<FxInfo>();

		private string _dataPathFilename;

		private Cutscene _cutscene;

		private Transform _sceneRoot;

		private PlayableDirector _sceneDirector;

		private bool _sceneTimelineInited;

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

		public string dataPath => _dataPath;

		public override string info => "过场特效 " + _dataPath;

		public Transform GetCharacterEffectPoint(int characterId, string name)
		{
			int num = 1;
			Dictionary<string, Transform> value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (value.TryGetValue(name, out var value2))
					{
						return value2;
					}
					break;
				}
				default:
					if (EffectVirtualPointDict.TryGetValue(characterId, out value) && value != null)
					{
						goto IL_003a;
					}
					break;
				}
				break;
				IL_003a:
				num = 0;
			}
			return null;
		}

		protected override void OnRootEnabled()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_cutscene = ((Slate.ActionClip)(this)).parentCutscene as Cutscene;
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 0:
					((CutsceneEffectClip)(this)).InitRuntime();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEnter()
		{
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CutsceneEffectClip)(this)).UpdateRuntime((time));
					return;
				}
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			_alreadyPlayEffectDict.Clear();
			((CutsceneEffectClip)(this)).StopSceneTimeline();
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}

		protected override void OnRootDisabled()
		{
			_alreadyPlayEffectDict.Clear();
			((CutsceneEffectClip)(this)).StopSceneTimeline();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		private void StopSceneTimeline()
		{
			int num = 1;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0055;
				case 0:
					obj2 = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0055;
				case 3:
					{
						GraphicsUtils.ClearActorSceneTimeline((GameObject)(obj));
						_sceneDirector = null;
						_sceneTimelineInited = (byte)(0) != 0;
						return;
					}
					IL_0055:
					obj = obj2;
					num = 3;
					continue;
				}
				Transform sceneRoot = _sceneRoot;
				if ((object)sceneRoot == null)
				{
					transform = sceneRoot;
					num = 2;
				}
				else
				{
					transform = sceneRoot;
					num = 0;
				}
			}
		}

		public override void OnCutsceneStopped()
		{
			((CutsceneEffectClip)(this)).StopRuntimeEffects();
		}

		private void OnDisable()
		{
			((CutsceneEffectClip)(this)).StopRuntimeEffects();
		}

		private void StopRuntimeEffects()
		{
			switch (0)
			{
			}
			List<FxInfo>.Enumerator enumerator = _runtimeEffects.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0048:
					int num = 1;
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
							goto end_IL_002e;
						}
						FxInfo current = enumerator.Current;
						current.removed = (byte)(1) != 0;
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StopEffect((FxInfo)(current));
						goto IL_0048;
						continue;
						end_IL_002e:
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
			_runtimeEffects.Clear();
		}

		protected override void OnRootDestroyed()
		{
			((CutsceneEffectClip)(this)).StopRuntimeEffects();
			_effectInfo = null;
			_jointCamera = null;
			_jointCutscene = null;
			_jointUICamera = null;
			_alreadyPlayEffectDict.Clear();
			EffectVirtualPointDict.Clear();
			CharacterPlayAnimationClipDict.Clear();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		private void InitRuntime()
		{
			int num = 11;
			CutsceneEffectClip cutsceneEffectClip9 = default;
			ET.Scene scene2 = default;
			TerrainViewComponent terrainViewComponent = default;
			CutsceneEffectClip cutsceneEffectClip5 = default;
			Cutscene cutscene = default;
			Canvas canvas2 = default;
			CutsceneEffectClip cutsceneEffectClip3 = default;
			CutsceneEffectClip cutsceneEffectClip6 = default;
			GameObject gameObject2 = default;
			CutsceneEffectClip cutsceneEffectClip7 = default;
			object jointUICamera = default;
			CutsceneEffectClip cutsceneEffectClip = default;
			object sceneRoot = default;
			while (true)
			{
				CutsceneEffectClip cutsceneEffectClip8;
				object obj2;
				CutsceneEffectClip cutsceneEffectClip2;
				object obj;
				switch (num)
				{
				case 8:
				{
					CutsceneEffectClip cutsceneEffectClip10 = cutsceneEffectClip9;
					TerrainViewComponent terrainViewComponent2 = ((Entity)(scene2)).GetComponent<TerrainViewComponent>();
					if (terrainViewComponent2 == null)
					{
						terrainViewComponent = terrainViewComponent2;
						cutsceneEffectClip5 = cutsceneEffectClip10;
						num = 7;
					}
					else
					{
						terrainViewComponent = terrainViewComponent2;
						cutsceneEffectClip5 = cutsceneEffectClip10;
						num = 4;
					}
					break;
				}
				case 7:
					cutsceneEffectClip8 = cutsceneEffectClip5;
					obj2 = null;
					goto IL_024c;
				case 5:
				{
					_dataPathFilename = System.IO.Path.GetFileNameWithoutExtension(_dataPath);
					string text = PathUtil.GetCutsceneEffectJSONPath((string)(_dataPath));
					TraceRt.ViewEnter((170978753));
					CutsceneEffectInfo effectInfo = GameCfgDataCache.Load<CutsceneEffectInfo>((string)(text));
					TraceRt.ViewExit();
					_effectInfo = effectInfo;
					((CutsceneEffectClip)(this)).InitCache();
					cutscene = _cutscene;
					_jointCamera = ((GameObject)(((UnityEngine.Component)(((Cutscene)(cutscene)).camera)).gameObject)).transform;
					Canvas canvas = ((UICameraMgr)(UICameraMgr.Instance)).Canvas;
					if ((object)canvas == null)
					{
						canvas2 = canvas;
						cutsceneEffectClip3 = this;
						num = 6;
					}
					else
					{
						canvas2 = canvas;
						cutsceneEffectClip3 = this;
						num = 3;
					}
					break;
				}
				case 0:
					cutsceneEffectClip8 = cutsceneEffectClip6;
					obj2 = null;
					goto IL_024c;
				case 3:
					cutsceneEffectClip2 = cutsceneEffectClip3;
					obj = ((UnityEngine.Component)(canvas2)).transform;
					goto IL_01e3;
				case 10:
					cutsceneEffectClip8 = cutsceneEffectClip6;
					obj2 = ((GameObject)(gameObject2)).transform;
					goto IL_024c;
				default:
					if (_effectInfo != null)
					{
						return;
					}
					num = 12;
					break;
				case 12:
					if (string.IsNullOrEmpty(_dataPath))
					{
						return;
					}
					num = 5;
					break;
				case 2:
					cutsceneEffectClip8 = cutsceneEffectClip9;
					obj2 = null;
					goto IL_024c;
				case 9:
				{
					cutsceneEffectClip7._jointUICamera = (Transform)jointUICamera;
					_jointCutscene = ((UnityEngine.Component)(cutscene)).transform;
					ET.Scene scene = SceneUtil.FirstCurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						cutsceneEffectClip9 = this;
						num = 2;
					}
					else
					{
						scene2 = scene;
						cutsceneEffectClip9 = this;
						num = 8;
					}
					break;
				}
				case 4:
				{
					CutsceneEffectClip cutsceneEffectClip4 = cutsceneEffectClip5;
					GameObject gameObject = ((TerrainViewComponent)(terrainViewComponent)).TerrainRoot;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						cutsceneEffectClip6 = cutsceneEffectClip4;
						num = 0;
					}
					else
					{
						gameObject2 = gameObject;
						cutsceneEffectClip6 = cutsceneEffectClip4;
						num = 10;
					}
					break;
				}
				case 6:
					cutsceneEffectClip2 = cutsceneEffectClip3;
					obj = null;
					goto IL_01e3;
				case 1:
					{
						cutsceneEffectClip._sceneRoot = (Transform)sceneRoot;
						return;
					}
					IL_01e3:
					jointUICamera = obj;
					cutsceneEffectClip7 = cutsceneEffectClip2;
					num = 9;
					break;
					IL_024c:
					sceneRoot = obj2;
					cutsceneEffectClip = cutsceneEffectClip8;
					num = 1;
					break;
				}
			}
		}

		private void InitCache()
		{
			int num = 1;
			Cutscene cutscene = default;
			CutsceneEffectGroup current = default;
			int num2 = default;
			List<IDirectable> list = default;
			List<CCharacterEffectVP> list2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			IDirectable current2 = default;
			int num3 = default;
			CharacterActorGroup characterActorGroup = default;
			GameObject gameObject = default;
			CAnimBodyTransClip cAnimBodyTransClip = default;
			IDirectable current3 = default;
			CharacterPlayAnimationClip characterPlayAnimationClip = default;
			Dictionary<string, Transform> dictionary = default;
			CCharacterEffectVP current4 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = _cutscene;
					if (_effectInfo == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<CutsceneEffectGroup>.Enumerator enumerator = _effectInfo.groups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d6:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
								{
									CutsceneEffectClipData cutsceneEffectClipData = current.effectClipDatas[num2];
									CharacterPlayAnimationClipDict.TryAdd(cutsceneEffectClipData.attactCharacterId, new List<ActionClip>());
									EffectVirtualPointDict.TryAdd(cutsceneEffectClipData.attactCharacterId, null);
									num2 += 1;
									goto IL_00cd;
								}
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0056;
									}
									num = 2;
									continue;
								case 0:
									break;
								default:
									{
										current = enumerator.Current;
										num2 = 0;
										goto IL_00cd;
									}
									IL_00cd:
									num = 0;
									continue;
								}
								if (num2 >= current.effectClipDatas.Count)
								{
									goto IL_00d6;
								}
								num = 1;
								continue;
								end_IL_0056:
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
					num = 4;
					while (true)
					{
						switch (num)
						{
						case 0:
							list = ((CutsceneEffectClip)(this)).GetDirectablesFormAnimSubCutscene();
							goto IL_01db;
						default:
							list2 = ((TbCharacterEffectVP)(((Tables)(CfgManager.tables)).TbCharacterEffectVP)).DataList;
							list = null;
							num = ((cutscene.SubCutsceneType != ESubCutsceneType.Root) ? 3 : 1);
							break;
						case 3:
							if (cutscene.SubCutsceneType == (ESubCutsceneType)5)
							{
								num = 0;
								break;
							}
							goto IL_01db;
						case 1:
							list = ((Cutscene)(cutscene)).directables;
							goto IL_01db;
						case 2:
							{
								List<IDirectable>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										}
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 5:
												dialogueActorGroup = current2 as DialogueActorGroup;
												if ((object)dialogueActorGroup != null)
												{
													num = 6;
													continue;
												}
												goto IL_029c;
											case 2:
												num3 = ((CutsceneEffectClip)(this)).GetRoleIdByBattleId((characterActorGroup.CharacterID));
												gameObject = ((CutsceneGroup)(characterActorGroup)).actor;
												goto IL_029c;
											default:
												current2 = enumerator2.Current;
												num3 = 0;
												gameObject = null;
												characterActorGroup = current2 as CharacterActorGroup;
												num = (((object)characterActorGroup == null) ? 5 : 2);
												continue;
											case 6:
												num3 = dialogueActorGroup.CharacterID;
												gameObject = ((CutsceneGroup)(dialogueActorGroup)).actor;
												goto IL_029c;
											case 0:
												Log.LogWarning((string)(ZString.Format((string)("Cutscene InitCache Actor 无效，跳过该角色组的动画Clip和特效挂点缓存：roleId={0}, actor={1}, directable={2}"), (num3), (GameObject)(gameObject), (string)(((Slate.IDirectable)(current2)).name))));
												break;
											case 3:
												if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
												{
													num = 4;
													continue;
												}
												goto IL_02e3;
											case 4:
												{
													using (IEnumerator<IDirectable> enumerator3 = ((Slate.IDirectable)(current2)).children.GetEnumerator())
													{
														while (true)
														{
															switch (0)
															{
															default:
															{
																if (!enumerator3.MoveNext())
																{
																	break;
																}
																switch (0)
																{
																}
																using (IEnumerator<IDirectable> enumerator4 = ((Slate.IDirectable)(enumerator3.Current)).children.GetEnumerator())
																{
																	while (true)
																	{
																		IL_041f:
																		num = 4;
																		while (true)
																		{
																			switch (num)
																			{
																			case 3:
																				if (CharacterPlayAnimationClipDict.ContainsKey(num3))
																				{
																					num = 6;
																					continue;
																				}
																				goto IL_0437;
																			case 2:
																				CharacterPlayAnimationClipDict[num3].Add(cAnimBodyTransClip);
																				break;
																			case 0:
																				cAnimBodyTransClip = current3 as CAnimBodyTransClip;
																				if ((object)cAnimBodyTransClip != null)
																				{
																					num = 1;
																					continue;
																				}
																				break;
																			case 6:
																				CharacterPlayAnimationClipDict[num3].Add(characterPlayAnimationClip);
																				break;
																			case 1:
																				if (CharacterPlayAnimationClipDict.ContainsKey(num3))
																				{
																					num = 2;
																					continue;
																				}
																				break;
																			default:
																				current3 = enumerator4.Current;
																				characterPlayAnimationClip = current3 as CharacterPlayAnimationClip;
																				if ((object)characterPlayAnimationClip != null)
																				{
																					num = 3;
																					continue;
																				}
																				goto IL_0437;
																			case 4:
																				{
																					if (enumerator4.MoveNext())
																					{
																						num = 5;
																						continue;
																					}
																					goto end_IL_03a4;
																				}
																				IL_0437:
																				num = 0;
																				continue;
																			}
																			goto IL_041f;
																			continue;
																			end_IL_03a4:
																			break;
																		}
																		break;
																	}
																}
																continue;
															}
															}
															break;
														}
													}
													num = 3;
													while (true)
													{
														switch (num)
														{
														case 2:
															dictionary = new Dictionary<string, Transform>();
															EffectVirtualPointDict[num3] = dictionary;
															goto IL_0520;
														case 0:
															dictionary = EffectVirtualPointDict[num3];
															if (dictionary == null)
															{
																num = 2;
																continue;
															}
															goto IL_0520;
														default:
															if (EffectVirtualPointDict.ContainsKey(num3))
															{
																num = 0;
																continue;
															}
															break;
														case 1:
															{
																List<CCharacterEffectVP>.Enumerator enumerator5 = list2.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_05af:
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 1:
																				if (enumerator5.MoveNext())
																				{
																					num = 2;
																					continue;
																				}
																				goto end_IL_0584;
																			case 0:
																				dictionary[((CCharacterEffectVP)(current4)).Name] = transform;
																				break;
																			default:
																				current4 = enumerator5.Current;
																				transform = TransformFindHelper.FindDeepChild<Transform>((GameObject)(gameObject), (string)(((CCharacterEffectVP)(current4)).Name));
																				if ((UnityEngine.Object)(transform))
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			}
																			goto IL_05af;
																			continue;
																			end_IL_0584:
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
																		((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
																break;
															}
															IL_0520:
															num = 1;
															continue;
														}
														break;
													}
													break;
												}
												IL_029c:
												if (num3 != 0)
												{
													num = 3;
													continue;
												}
												goto IL_02e3;
												IL_02e3:
												num = 0;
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							IL_01db:
							if (list != null)
							{
								num = 2;
								break;
							}
							return;
						}
					}
				}
				}
				num = 0;
			}
		}

		private List<IDirectable> GetDirectablesFormAnimSubCutscene()
		{
			switch (0)
			{
			default:
			{
				List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene)).directorGroup)).tracks.GetEnumerator();
				try
				{
					SubCutscene subCutscene = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(enumerator.Current)).clips.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00a4:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_008b;
											}
											num = 3;
											continue;
										case 1:
											return ((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst)).directables;
										default:
											subCutscene = enumerator2.Current as SubCutscene;
											if ((object)subCutscene != null)
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											if (((SubCutscene)(subCutscene)).SubCutsceneInst.SubCutsceneType == (ESubCutsceneType)(1))
											{
												num = 1;
												continue;
											}
											break;
										}
										goto IL_00a4;
										continue;
										end_IL_008b:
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
							continue;
						}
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
				return new List<IDirectable>();
			}
			}
		}

		private int GetRoleIdByBattleId(int battleId)
		{
			int num = 4;
			CUnit valueOrDefault = default;
			Match match = default;
			while (true)
			{
				switch (num)
				{
				default:
					valueOrDefault = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.GetValueOrDefault(battleId);
					num = ((valueOrDefault != null) ? 2 : 3);
					break;
				case 2:
					match = ((Regex)(new Regex("_(\\d+)\\.prefab$", (RegexOptions)ExprUtility.Xor((-2097817526), (-2097817525))))).Match((string)(((CUnit)(valueOrDefault)).Prefab));
					num = (((Group)(match)).Success ? 0 : 1);
					break;
				case 0:
					return Convert.ToInt32(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value);
				case 3:
					return 0;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		private bool IsInCharacterAnimWindow(int characterId, float currentTime)
		{
			int num = 0;
			List<ActionClip> value = default;
			float num3 = default;
			CAnimBodyTransClip cAnimBodyTransClip = default;
			float num2 = default;
			ActionClip current = default;
			CharacterPlayAnimationClip characterPlayAnimationClip = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					if (CharacterPlayAnimationClipDict.TryGetValue(characterId, out value) && value != null)
					{
						num = 3;
						break;
					}
					goto IL_0035;
				case 3:
					if (value.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0035;
				case 1:
					{
						List<ActionClip>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0084;
									case 5:
										num3 = ((Slate.ActionClip)(cAnimBodyTransClip)).startTime;
										num2 = ExprUtility.Add((((Slate.ActionClip)(cAnimBodyTransClip)).startTime), (((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().animEndTime));
										goto IL_0126;
									case 6:
										if (currentTime < num2)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										num3 = 1913848805;
										num2 = 22459896;
										characterPlayAnimationClip = current as CharacterPlayAnimationClip;
										num = (((object)characterPlayAnimationClip != null) ? 4 : 7);
										continue;
									case 3:
										if (currentTime >= num3)
										{
											num = 6;
											continue;
										}
										break;
									case 0:
										return (byte)(1) != 0;
									case 4:
										num3 = ((Slate.ActionClip)(characterPlayAnimationClip)).startTime;
										num2 = ((Slate.ActionClip)(characterPlayAnimationClip)).endTime;
										goto IL_0126;
									case 7:
										{
											cAnimBodyTransClip = current as CAnimBodyTransClip;
											if ((object)cAnimBodyTransClip != null)
											{
												num = 5;
												continue;
											}
											goto IL_0126;
										}
										IL_0126:
										num = 3;
										continue;
									}
									goto IL_00d0;
									continue;
									end_IL_0084:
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
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					IL_0035:
					num = 2;
					break;
				}
			}
		}

		private void UpdateRuntime(float time)
		{
			int num = 0;
			Cutscene cutscene = default;
			FxInfo current = default;
			IEffectController effectController = default;
			CutsceneEffectClipData cutsceneEffectClipData = default;
			CutsceneEffectClipData cutsceneEffectClipData2 = default;
			CutsceneEffectGroup current2 = default;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_effectInfo != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					cutscene = _cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<FxInfo>.Enumerator enumerator = _runtimeEffects.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c9:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!current.removed)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
								{
									IEffectController controller = current.controller;
									if (controller == null)
									{
										effectController = controller;
										num = 4;
									}
									else
									{
										effectController = controller;
										num = 5;
									}
									continue;
								}
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0072;
								case 4:
									break;
								case 3:
									cutsceneEffectClipData = current.userData as CutsceneEffectClipData;
									if (cutsceneEffectClipData != null)
									{
										num = 1;
										continue;
									}
									break;
								case 5:
									((IEffectController)(effectController)).MoveTime((time - cutsceneEffectClipData.enterTime));
									break;
								}
								goto IL_00c9;
								continue;
								end_IL_0072:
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
						List<CutsceneEffectGroup>.Enumerator enumerator2 = _effectInfo.groups.GetEnumerator();
						try
						{
							while (true)
							{
								num = 10;
								while (true)
								{
									switch (num)
									{
									case 4:
										cutsceneEffectClipData2 = current2.effectClipDatas[num2];
										if (!string.IsNullOrEmpty(cutsceneEffectClipData2.addressablePath))
										{
											num = 14;
											continue;
										}
										goto IL_02ee;
									case 10:
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 6;
										continue;
									case 5:
										transform = _jointCutscene;
										goto IL_0383;
									case 15:
										transform = _jointCamera;
										goto IL_0383;
									case 1:
										num = ((!cutsceneEffectClipData2.uiJointVfx) ? 13 : 8);
										continue;
									case 7:
										transform = ((CutsceneEffectClip)(this)).GetCharacterEffectPoint((cutsceneEffectClipData2.attactCharacterId), (string)(cutsceneEffectClipData2.joint));
										if (!((CutsceneEffectClip)(this)).IsInCharacterAnimWindow((cutsceneEffectClipData2.attactCharacterId), (((Cutscene)(cutscene)).currentTime)))
										{
											goto IL_02ee;
										}
										goto IL_0383;
									case 14:
										if (!(cutsceneEffectClipData2.enterTime > time))
										{
											num = 3;
											continue;
										}
										goto IL_02ee;
									case 12:
										num = ((num2 >= current2.effectClipDatas.Count) ? 11 : 4);
										continue;
									case 9:
										transform = null;
										num = ((!cutsceneEffectClipData2.cameraJointVfx) ? 1 : 15);
										continue;
									case 11:
										break;
									default:
										current2 = enumerator2.Current;
										num2 = 0;
										goto IL_03f2;
									case 13:
										num = ((cutsceneEffectClipData2.attactCharacterId <= 0) ? 5 : 7);
										continue;
									case 0:
										num2 += 1;
										goto IL_03f2;
									case 2:
										_alreadyPlayEffectDict[cutsceneEffectClipData2] = (byte)(1) != 0;
										((CutsceneEffectClip)(this)).PublishCutsceneEffectFx((CutsceneEffectClipData)(cutsceneEffectClipData2), (Transform)(transform));
										goto IL_02ee;
									case 3:
										if (!_alreadyPlayEffectDict.ContainsKey(cutsceneEffectClipData2))
										{
											num = 9;
											continue;
										}
										goto IL_02ee;
									case 8:
										{
											transform = _jointUICamera;
											goto IL_0383;
										}
										IL_02ee:
										num = 0;
										continue;
										IL_03f2:
										num = 12;
										continue;
										IL_0383:
										num = 2;
										continue;
									}
									break;
								}
								((CutsceneEffectClip)(this)).PublishCutsceneSceneTimelineEffect((time), (CutsceneEffectGroup)(current2));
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
					}
					}
				}
				}
			}
		}

		private void PublishCutsceneEffectFx(CutsceneEffectClipData effectClipData, Transform target)
		{
			int num = effectClipData.leaveFrameWhenUnLockAxis - effectClipData.enterFrame;
			num = TSMath.Max((0), (num));
			FxInfo fxInfo = new FxInfo
			{
				key = _dataPathFilename,
				posMode = (EffectPosMode)effectClipData.effectPosMode,
				target = target,
				lockMask = (LockMask)effectClipData.lockMask,
				path = effectClipData.addressablePath,
				pos = effectClipData.birthPosition,
				rot = Quaternion.Euler((effectClipData.birthRotation)),
				scale = effectClipData.birthScale,
				unitFromId = 0,
				startTime = 1913848805,
				alignAnimation = ((byte)(1) != 0),
				duration = effectClipData.duration,
				leaveFrameWhenUnLockAxis = num,
				userData = effectClipData
			};
			_runtimeEffects.Add(fxInfo);
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			ET.Scene scene = SceneUtil.FirstCurrentScene();
			Evt_ShowFx evt_ShowFx = new Evt_ShowFx
			{
				FxInfo = fxInfo
			};
			TraceRt.ViewEnter((524943018));
			((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_ShowFx));
			TraceRt.ViewExit();
		}

		private unsafe void PublishCutsceneSceneTimelineEffect(float time, CutsceneEffectGroup group)
		{
			bool flag = default;
			float num2 = default;
			EffectSceneClipData sceneClipData = default;
						goto __obf_state_292_default;
			__obf_state_292_1:
				GraphicsUtils.MoveTimelineTime((GameObject)(((UnityEngine.Component)(_sceneRoot)).gameObject), out *(bool*)((UIntPtr)(&flag)), (num2), (PlayableDirector)(_sceneDirector));
				return;
			__obf_state_292_5:
				GraphicsUtils.InitActorSceneTimeline((GameObject)(((UnityEngine.Component)(_sceneRoot)).gameObject), (string)(sceneClipData.timelineName), (num2), out _sceneDirector);
				_sceneTimelineInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_0031;
			__obf_state_292_4:
				if ((UnityEngine.Object)(_sceneRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_292_2;
				}
				return;
			__obf_state_292_default:
				sceneClipData = group.sceneClipData;
				if (!string.IsNullOrEmpty(sceneClipData.timelineName))
				{
					goto __obf_state_292_4;
				}
				return;
			__obf_state_292_2:
				if (time >= sceneClipData.enterTime)
				{
					goto __obf_state_292_3;
				}
				return;
			__obf_state_292_3:
				{
					num2 = time - sceneClipData.enterTime;
					if (!_sceneTimelineInited)
					{
						goto __obf_state_292_5;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_292_1;


		}

		public void GetDependencies(List<string> lstRes)
		{
			((CutsceneEffectClip)(this)).CollectTimedDependencies((List<string>)(lstRes), (CutsceneResourceManifest)(null), (1913848805), (((Slate.ActionClip)(this)).length), (1908845755));
		}

		public void CollectTimedDependencies(List<string> lstRes, CutsceneResourceManifest manifest, float clipStartTime, float clipEndTime, float timeScale)
		{
			int num = 3;
			string text = default;
			CutsceneEffectInfo cutsceneEffectInfo = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					string text2 = text;
					TraceRt.ViewEnter((162019453));
					CutsceneEffectInfo cutsceneEffectInfo2 = GameCfgDataCache.Load<CutsceneEffectInfo>((string)(text2));
					TraceRt.ViewExit();
					cutsceneEffectInfo = cutsceneEffectInfo2;
					obj = cutsceneEffectInfo?.groups;
					num = 7;
					break;
				}
				default:
					if (!string.IsNullOrEmpty(_dataPath))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					lstRes.Add(text);
					goto IL_00d2;
				case 0:
					((CutsceneResourceManifest)(manifest)).AddResourceRange((clipStartTime), (clipEndTime), (string)(text));
					goto IL_0030;
				case 7:
					if (obj != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					if (!lstRes.Contains(text))
					{
						num = 1;
						break;
					}
					goto IL_00d2;
				case 4:
					text = PathUtil.GetCutsceneEffectJSONPath((string)(_dataPath));
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						break;
					}
					goto IL_00d2;
				case 5:
					{
						List<CutsceneEffectGroup>.Enumerator enumerator = cutsceneEffectInfo.groups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								List<CutsceneEffectClipData>.Enumerator enumerator2 = enumerator.Current.effectClipDatas.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01ef:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_017a;
												}
												num = 0;
												continue;
											}
											CutsceneEffectClipData current = enumerator2.Current;
											float num2 = Mathf.Max((240918158), (Mathf.Abs((timeScale))));
											float num3 = clipStartTime + Mathf.Max((1913848805), (current.enterTime)) / num2;
											CutsceneEffectClip.CollectClipDependency((CutsceneEffectClipData)(current), (List<string>)(lstRes), (CutsceneResourceManifest)(manifest), (num3), (clipEndTime));
											goto IL_01ef;
											continue;
											end_IL_017a:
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
					IL_0030:
					num = 6;
					break;
					IL_00d2:
					if (manifest != null)
					{
						num = 0;
						break;
					}
					goto IL_0030;
				}
			}
		}

		private static void CollectClipDependency(CutsceneEffectClipData clip, List<string> lstRes, CutsceneResourceManifest manifest, float useTime, float endTime)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(clip.addressablePath))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (!lstRes.Contains(clip.addressablePath))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					lstRes.Add(clip.addressablePath);
					break;
				case 2:
					((CutsceneResourceManifest)(manifest)).AddResourceRange((useTime), (endTime), (string)(clip.addressablePath));
					return;
				}
				if (manifest != null)
				{
					num = 2;
					continue;
				}
				break;
			}
		}
	}
}
