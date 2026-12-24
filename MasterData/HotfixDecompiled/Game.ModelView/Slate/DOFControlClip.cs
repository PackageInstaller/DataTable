namespace Slate
{
	[Attachable(new System.Type[] { typeof(ActionTrack) })]
	[Name("景深控制")]
	[Description("景深控制")]
	public class DOFControlClip : ActionClip
	{
		[CompilerGenerated]
		private sealed class <TargetCharacterIDConfig>d__17 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			public DOFControlClip <>4__this;

			private List<int>.Enumerator <>7__wrap1;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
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
			public <TargetCharacterIDConfig>d__17(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0042;
					case 0:
						{
							if (num2 == 2)
							{
								goto IL_0042;
							}
							return;
						}
						IL_0042:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((DOFControlClip.<TargetCharacterIDConfig>d__17)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 5;
					Cutscene cutscene = default;
					DOFControlClip dOFControlClip = default;
					HashSet<int> hashSet = default;
					DialogueActorGroup dialogueActorGroup = default;
					CutsceneGroup current = default;
					CharacterActorGroup characterActorGroup = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							<>1__state = -1;
							<>2__current = new ValueDropdownItem<int>("0 | 不指定", 0);
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						case 1:
							<>1__state = -1;
							cutscene = ((Slate.ActionClip)(dOFControlClip)).root as Cutscene;
							num = (((object)cutscene != null) ? 4 : 3);
							continue;
						case 3:
							return (byte)(0) != 0;
						case 2:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						default:
						{
							int num2 = <>1__state;
							dOFControlClip = <>4__this;
							switch (num2)
							{
							case 0:
								num = 0;
								continue;
							default:
								num = 2;
								continue;
							case 1:
								num = 1;
								continue;
							case 2:
								break;
							}
							num = 3;
							break;
						}
						case 4:
						{
							hashSet = new HashSet<int>();
							List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01b7:
									num = 6;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (dialogueActorGroup.CharacterID > 0)
											{
												num = 0;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											characterActorGroup = current as CharacterActorGroup;
											if ((object)characterActorGroup != null)
											{
												num = 3;
												continue;
											}
											goto IL_01c9;
										case 6:
											if (enumerator.MoveNext())
											{
												num = 5;
												continue;
											}
											goto end_IL_0152;
										case 3:
											if (characterActorGroup.CharacterID > 0)
											{
												num = 2;
												continue;
											}
											goto IL_01c9;
										case 2:
											((HashSet<int>)(hashSet)).Add((characterActorGroup.CharacterID));
											break;
										case 0:
											((HashSet<int>)(hashSet)).Add((dialogueActorGroup.CharacterID));
											break;
										case 4:
											{
												dialogueActorGroup = current as DialogueActorGroup;
												if ((object)dialogueActorGroup != null)
												{
													num = 1;
													continue;
												}
												break;
											}
											IL_01c9:
											num = 4;
											continue;
										}
										goto IL_01b7;
										continue;
										end_IL_0152:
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
							num = 1;
							break;
						}
						}
						break;
					}
					int current2 = default;
					CUnit cUnit = default;
					object obj = default;
					while (true)
					{
						string text;
						switch (num)
						{
						case 2:
							current2 = <>7__wrap1.Current;
							cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((current2));
							if (cUnit == null)
							{
								text = "未配置角色";
								goto IL_03cb;
							}
							num = 6;
							break;
						case 5:
						{
							string arg = (string)obj;
							<>2__current = new ValueDropdownItem<int>($"{current2} | {arg}", current2);
							<>1__state = 2;
							return (byte)(1) != 0;
						}
						case 3:
							<>1__state = -3;
							goto IL_037a;
						case 6:
							text = ((CUnit)(cUnit)).Name;
							goto IL_03cb;
						case 0:
							num = (<>7__wrap1.MoveNext() ? 2 : 4);
							break;
						default:
						{
							List<int> list = new List<int>(hashSet);
							list.Sort();
							<>7__wrap1 = list.GetEnumerator();
							<>1__state = -3;
							goto IL_037a;
						}
						case 4:
							{
								((DOFControlClip.<TargetCharacterIDConfig>d__17)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_03cb:
							obj = text;
							num = 5;
							break;
							IL_037a:
							num = 0;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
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
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
				int num = 0;
				<TargetCharacterIDConfig>d__17 result;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						goto IL_001e;
					case 1:
						<>1__state = ExprUtility.Multiply((-1691519837), (0));
						result = this;
						break;
					default:
						if (<>1__state == -2)
						{
							num = 3;
							continue;
						}
						goto IL_001e;
					case 2:
						{
							result = new <TargetCharacterIDConfig>d__17(0)
							{
								<>4__this = <>4__this
							};
							break;
						}
						IL_001e:
						num = 2;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		private int characterID;

		[HideInInspector]
		public bool dofModeEnable = (byte)(1) != 0;

		[HideInInspector]
		public DepthOfFieldMode dofMode = (DepthOfFieldMode)2;

		[HideInInspector]
		public bool focusModeEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[HideInInspector]
		public DepthOfFieldFocusMode focusMode = (DepthOfFieldFocusMode)ExprUtility.Xor((-2097817526), (-2097817525));

		[HideInInspector]
		public bool focalLengthEnable = (byte)(1) != 0;

		[Range(1f, 300f)]
		public float focalLength;

		[HideInInspector]
		public bool apertureEnable = (byte)(1) != 0;

		[Range(1f, 32f)]
		public float aperture;

		[HideInInspector]
		public bool nearBlurIntensityEnable = (byte)(1) != 0;

		[Range(0.01f, 5f)]
		public float nearBlurIntensity;

		[HideInInspector]
		public bool farBlurIntensityEnable = (byte)(1) != 0;

		[Range(0.01f, 5f)]
		public float farBlurIntensity;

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

		[IteratorStateMachine(typeof(<TargetCharacterIDConfig>d__17))]
		private IEnumerable<ValueDropdownItem<int>> TargetCharacterIDConfig()
		{
			return new <TargetCharacterIDConfig>d__17(-2)
			{
				<>4__this = this
			};
		}

		protected override void OnEnter()
		{
			int num = 3;
			PrefabActorGroup prefabActorGroup = default;
			ActionTrack actionTrack = default;
			Cutscene cutscene = default;
			VolumeControllerBase volumeControllerBase = default;
			DOFAutoFocusController dOFAutoFocusController = default;
			GameObject gameObject = default;
			DialogueActorGroup dialogueActorGroup = default;
			CharacterActorGroup characterActorGroup = default;
			CutsceneGroup current = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					prefabActorGroup = ((CutsceneTrack)(actionTrack)).parent as PrefabActorGroup;
					if ((object)prefabActorGroup != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if ((UnityEngine.Object)(((CutsceneGroup)(prefabActorGroup)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					if (characterID > 0)
					{
						num = 0;
						break;
					}
					goto IL_033b;
				case 4:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)cutscene == null)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					if (!(UnityEngine.Object)(volumeControllerBase) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				default:
					actionTrack = ((Slate.ActionClip)(this)).parent as ActionTrack;
					if ((object)actionTrack == null)
					{
						return;
					}
					num = 7;
					break;
				case 5:
					if (!(UnityEngine.Object)(dOFAutoFocusController) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 6:
				{
					((GameObject)(((CutsceneGroup)(prefabActorGroup)).actor)).SetActive((((byte)(1))) != 0);
					Volume volume = ((GameObject)(((CutsceneGroup)(prefabActorGroup)).actor)).GetComponent<Volume>();
					volumeControllerBase = ((GameObject)(((CutsceneGroup)(prefabActorGroup)).actor)).GetComponent<VolumeControllerBase>();
					dOFAutoFocusController = ((GameObject)(((CutsceneGroup)(prefabActorGroup)).actor)).GetComponent<DOFAutoFocusController>();
					if (!(UnityEngine.Object)(volume) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				}
				case 0:
					{
						gameObject = null;
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0278:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (dialogueActorGroup.CharacterID == characterID)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										gameObject = ((CutsceneGroup)(characterActorGroup)).actor;
										goto end_IL_01d5;
									default:
										current = enumerator.Current;
										characterActorGroup = current as CharacterActorGroup;
										if ((object)characterActorGroup != null)
										{
											num = 5;
											continue;
										}
										goto IL_02b5;
									case 6:
										dialogueActorGroup = current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 2;
											continue;
										}
										break;
									case 5:
										if (characterActorGroup.CharacterID == characterID)
										{
											num = 1;
											continue;
										}
										goto IL_02b5;
									case 4:
										gameObject = ((CutsceneGroup)(dialogueActorGroup)).actor;
										goto end_IL_01d5;
									case 0:
										{
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_01d5;
										}
										IL_02b5:
										num = 6;
										continue;
									}
									goto IL_0278;
									continue;
									end_IL_01d5:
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
						num = 2;
						goto IL_02f5;
					}
					IL_033b:
					num = 3;
					goto IL_02f5;
					IL_02f5:
					while (true)
					{
						switch (num)
						{
						case 0:
							dOFAutoFocusController.AutoFocusGameObjects = new List<GameObject>();
							break;
						case 1:
							dOFAutoFocusController.AutoFocusGameObjects = new List<GameObject> { gameObject };
							break;
						default:
							num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 1 : 0);
							continue;
						case 3:
							dOFAutoFocusController.camera = ((Cutscene)(cutscene)).camera;
							((VolumeControllerBase)(volumeControllerBase)).DoInit();
							volumeControllerBase.dofModeEnable = dofModeEnable;
							volumeControllerBase.dofMode = dofMode;
							volumeControllerBase.focusModeEnable = focusModeEnable;
							volumeControllerBase.focusMode = focusMode;
							volumeControllerBase.focalLengthEnable = focalLengthEnable;
							volumeControllerBase.focalLength = focalLength;
							volumeControllerBase.apertureEnable = apertureEnable;
							volumeControllerBase.aperture = aperture;
							volumeControllerBase.nearBlurIntensityEnable = nearBlurIntensityEnable;
							volumeControllerBase.nearBlurIntensity = nearBlurIntensity;
							volumeControllerBase.farBlurIntensityEnable = farBlurIntensityEnable;
							volumeControllerBase.farBlurIntensity = farBlurIntensity;
							return;
						}
						break;
					}
					goto IL_033b;
				}
			}
		}

		protected override void OnExit()
		{
			PrefabActorGroup prefabActorGroup = default;
			ActionTrack actionTrack = default;
						goto __obf_state_288_default;
			__obf_state_288_3:
				if ((UnityEngine.Object)(((CutsceneGroup)(prefabActorGroup)).actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_288_0;
			__obf_state_288_default:
				actionTrack = ((Slate.ActionClip)(this)).parent as ActionTrack;
				if ((object)actionTrack == null)
				{
					return;
				}
				goto __obf_state_288_1;
			__obf_state_288_1:
				prefabActorGroup = ((CutsceneTrack)(actionTrack)).parent as PrefabActorGroup;
				if ((object)prefabActorGroup != null)
				{
					goto __obf_state_288_3;
				}
				return;
			__obf_state_288_0:
				((GameObject)(((CutsceneGroup)(prefabActorGroup)).actor)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;


		}
	}
}
