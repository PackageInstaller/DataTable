namespace VGame.FunctionView.Profiling
{
	public class AnimTestController : MonoBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ALoader> <>9__12_0;

			internal ALoader <InitGame>b__12_0()
			{
				return new ResLoader();
			}
		}

		[CompilerGenerated]
		private sealed class <CreateAndAnimateCharacters>d__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public AnimTestController <>4__this;

			private CharAnimEntry <entry>5__2;

			private List<PlayableAnimationPlayer> <playerList>5__3;

			private float <waitLen>5__4;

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
			public <CreateAndAnimateCharacters>d__16(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 6;
				GameObject gameObject = default;
				AnimTestController animTestController = default;
				int num2 = default;
				AnimationClip clip = default;
				PlayableAnimationPlayer current = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						gameObject = ((ALoader)(animTestController.UseLoader)).Load<GameObject>((string)(<entry>5__2.CharacterPath));
						num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 2);
						continue;
					case 12:
						UnityEngine.Debug.LogError(("选中的 Entry 中 CharacterPath 为空"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 9:
						<>2__current = new WaitForEndOfFrame();
						<>1__state = 1;
						return (byte)(1) != 0;
					case 7:
						num = (string.IsNullOrEmpty(<entry>5__2.CharacterPath) ? 12 : 10);
						continue;
					case 1:
						UnityEngine.Debug.LogError((ZString.Format((string)("加载角色失败：{0}"), (string)(<entry>5__2.CharacterPath))));
						return (byte)(0) != 0;
					case 8:
						UnityEngine.Debug.LogError((ZString.Format((string)("选中的 Entry 无效，索引：{0}"), (animTestController.SelectedEntryIndex))));
						return (byte)(0) != 0;
					case 0:
						num = ((num2 < animTestController.AnimationCount) ? 3 : 9);
						continue;
					default:
					{
						int num3 = <>1__state;
						animTestController = <>4__this;
						switch (num3)
						{
						case 0:
							num = 13;
							continue;
						case 1:
							num = 4;
							continue;
						default:
							num = 11;
							continue;
						case 2:
							break;
						}
						num = 0;
						break;
					}
					case 2:
						num2 = 0;
						goto IL_021e;
					case 14:
						UnityEngine.Debug.LogError(("选中的 Entry 中 Clip 为空"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
					{
						Vector3 vector = new Vector3(num2 % 10 - (10), 1913848805, num2 / 10);
						GameObject item = UnityEngine.Object.Instantiate((GameObject)(gameObject), (vector), (Quaternion.identity));
						animTestController.characterInstances.Add(item);
						num2 += 1;
						goto IL_021e;
					}
					case 11:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 10:
						num = ((!(UnityEngine.Object)(<entry>5__2.Clip) == (UnityEngine.Object)(null)) ? 5 : 14);
						continue;
					case 13:
						<>1__state = -1;
						<entry>5__2 = ((CharAnimationConfig)(animTestController.TestConfig)).GetEntry((animTestController.SelectedEntryIndex));
						num = ((<entry>5__2 == null) ? 8 : 7);
						continue;
					case 4:
						{
							<>1__state = -1;
							clip = <entry>5__2.Clip;
							<playerList>5__3 = new List<PlayableAnimationPlayer>();
							List<GameObject>.Enumerator enumerator = animTestController.characterInstances.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0388:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_036c;
											}
											num = 1;
											continue;
										}
										PlayableAnimationPlayer playableAnimationPlayer = ((GameObject)(enumerator.Current)).AddComponent<PlayableAnimationPlayer>();
										((PlayableAnimationPlayer)(playableAnimationPlayer)).CreatePlayableGraph();
										((PlayableAnimationPlayer)(playableAnimationPlayer)).AddAnimationClip((AnimationClip)(clip));
										<playerList>5__3.Add(playableAnimationPlayer);
										goto IL_0388;
										continue;
										end_IL_036c:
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
							animTestController.isCoroutineRunning = (byte)(1) != 0;
							List<PlayableAnimationPlayer>.Enumerator enumerator2 = <playerList>5__3.GetEnumerator();
							try
							{
								while (true)
								{
									IL_04b5:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											((PlayableAnimationPlayer)(current)).PlayAnimation((0), (-300083321));
											break;
										default:
											current = enumerator2.Current;
											if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0449;
										}
										goto IL_04b5;
										continue;
										end_IL_0449:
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
							num = 1;
							break;
						}
						IL_021e:
						num = 0;
						continue;
					}
					break;
				}
				PlayableAnimationPlayer current2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = -1;
						if (animTestController.isCoroutineRunning)
						{
							num = 3;
							break;
						}
						goto IL_066a;
					case 2:
						<>2__current = new WaitForSeconds(<waitLen>5__4);
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
						<waitLen>5__4 = Mathf.Max((1657413863), (((AnimationClip)(clip)).length));
						goto IL_0673;
					case 3:
						{
							List<PlayableAnimationPlayer>.Enumerator enumerator2 = <playerList>5__3.GetEnumerator();
							try
							{
								while (true)
								{
									IL_05f5:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_05b0;
											}
											num = 1;
											continue;
										default:
											current2 = enumerator2.Current;
											if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											((PlayableAnimationPlayer)(current2)).PlayAnimation((0), (-300083321));
											break;
										}
										goto IL_05f5;
										continue;
										end_IL_05b0:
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
							goto IL_0673;
						}
						IL_0673:
						num = 1;
						goto IL_0659;
						IL_0659:
						switch (num)
						{
						case 0:
							((AnimTestController)(animTestController)).StopTest();
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						if (animTestController.isCoroutineRunning)
						{
							num = 2;
							break;
						}
						goto IL_066a;
						IL_066a:
						num = 0;
						goto IL_0659;
					}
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

		public CharAnimationConfig TestConfig;

		public TMP_Dropdown CharDropdown;

		public TMP_InputField CountInput;

		public Button TestButton;

		public Button ClearButton;

		private int AnimationCount;

		private int SelectedEntryIndex;

		private bool isCoroutineRunning;

		private List<GameObject> characterInstances = new List<GameObject>();

		private ALoader UseLoader;

		private bool StarUwaTest;

		private void Start()
		{
			int num = 6;
			CharAnimEntry charAnimEntry = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					text = ((CharAnimEntry)(charAnimEntry)).GetDisplayName();
					goto IL_0294;
				case 11:
					((TMP_Dropdown)(CharDropdown)).value = (0);
					((TMP_Dropdown)(CharDropdown)).RefreshShownValue();
					((UnityEvent<int>)(((TMP_Dropdown)(CharDropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnCharDropdownChanged)));
					((UnityEvent<int>)(((TMP_Dropdown)(CharDropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnCharDropdownChanged)));
					goto IL_021b;
				case 4:
					charAnimEntry = TestConfig.Entries[num2];
					num = ((charAnimEntry == null) ? 9 : 2);
					break;
				case 9:
					text = ZString.Format((string)("Entry_{0}"), (num2));
					goto IL_0294;
				case 13:
					if ((UnityEngine.Object)(CountInput) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01dc;
				case 8:
					if (TestConfig.Entries != null)
					{
						num = 5;
						break;
					}
					goto IL_019c;
				case 12:
					if (num2 < TestConfig.Entries.Count)
					{
						num = 4;
						break;
					}
					goto IL_019c;
				case 7:
					((TMP_InputField)(CountInput)).text = (string)("10");
					goto IL_01dc;
				case 0:
					((TMP_Dropdown)(CharDropdown)).options = (List<TMP_Dropdown.OptionData>)(new List<TMP_Dropdown.OptionData>());
					if ((UnityEngine.Object)(TestConfig) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_019c;
				case 10:
					if (((TMP_InputField)(CountInput)).text == "")
					{
						num = 7;
						break;
					}
					goto IL_01dc;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a7;
				case 1:
				{
					string text2 = (string)obj;
					((TMP_Dropdown)(CharDropdown)).options.Add(new TMP_Dropdown.OptionData(text2));
					num2 += 1;
					goto IL_01a7;
				}
				default:
					if ((UnityEngine.Object)(CharDropdown) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_021b;
				case 3:
					{
						((UnityEngine.Events.UnityEvent)(((Button)(TestButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnTestButtonClicked)));
						((UnityEngine.Events.UnityEvent)(((Button)(ClearButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClearButtonClicked)));
						((AnimTestController)(this)).InitGame();
						((AnimTestController)(this)).StartUwaTest();
						return;
					}
					IL_01a7:
					num = 12;
					break;
					IL_0294:
					obj = text;
					num = 1;
					break;
					IL_019c:
					num = 11;
					break;
					IL_021b:
					num = 13;
					break;
					IL_01dc:
					num = 3;
					break;
				}
			}
		}

		private void OnCharDropdownChanged(int index)
		{
			SelectedEntryIndex = index;
		}

		public void InitGame()
		{
			try
			{
				int num = 1;
				Func<ALoader> createFunc = default;
				LoaderComponent loaderComponent = default;
				while (true)
				{
					LoaderComponent loaderComponent2;
					Func<ALoader> func;
					switch (num)
					{
					default:
						loaderComponent2 = ET.Game.AddSingleton<LoaderComponent>();
						func = <>c.<>9__12_0;
						if (func == null)
						{
							createFunc = func;
							loaderComponent = loaderComponent2;
							num = 0;
							continue;
						}
						goto IL_005b;
					case 0:
						loaderComponent2 = loaderComponent;
						func = (<>c.<>9__12_0 = () => new ResLoader());
						goto IL_005b;
					case 2:
						{
							loaderComponent.CreateFunc = createFunc;
							ET.Game.AddSingleton<LoaderManageComponent>();
							break;
						}
						IL_005b:
						createFunc = func;
						loaderComponent = loaderComponent2;
						num = 2;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.Log((ex.Message));
					break;
				}
			}
			switch (0)
			{
			}
			UseLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("Common"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
		}

		private void ClearSpawned()
		{
			int num2 = default;
			GameObject gameObject = default;
			GameObject[] array = default;
						goto __obf_state_393_default;
			__obf_state_393_4:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0043;
			__obf_state_393_3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
				goto IL_0068;
			__obf_state_393_1:
				if (num2 < array.Length)
				{
					goto __obf_state_393_0;
				}
				return;
			__obf_state_393_default:
				array = UnityEngine.Object.FindObjectsOfType<GameObject>();
				num2 = 0;
				goto IL_0043;
			__obf_state_393_0:
				{
					gameObject = array[num2];
					if (((UnityEngine.Object)(gameObject)).name.Contains("(Clone)"))
					{
						goto __obf_state_393_3;
					}
					goto IL_0068;
				}
			IL_0043:
				goto __obf_state_393_1;
			IL_0068:
				goto __obf_state_393_4;


		}

		private void OnTestButtonClicked()
		{
			int num = 8;
			AnimTestController animTestController = default;
			int selectedEntryIndex = default;
			int result = default;
			AnimTestController animTestController3 = default;
			while (true)
			{
				AnimTestController animTestController2;
				int num2;
				switch (num)
				{
				case 5:
					if (((CharAnimationConfig)(TestConfig)).EntryCount == 0)
					{
						goto IL_0049;
					}
					num = 2;
					break;
				case 6:
					animTestController.SelectedEntryIndex = selectedEntryIndex;
					num = ((!int.TryParse(((TMP_InputField)(CountInput)).text, out result)) ? 1 : 0);
					break;
				case 3:
					animTestController2 = animTestController3;
					num2 = 0;
					goto IL_0168;
				case 0:
					AnimationCount = result;
					goto IL_0039;
				case 2:
					if (!(UnityEngine.Object)(CharDropdown) != (UnityEngine.Object)(null))
					{
						animTestController3 = this;
						num = 3;
					}
					else
					{
						animTestController3 = this;
						num = 9;
					}
					break;
				case 9:
					animTestController2 = animTestController3;
					num2 = ((TMP_Dropdown)(CharDropdown)).value;
					goto IL_0168;
				default:
					if (!(UnityEngine.Object)(TestConfig) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 7:
					UnityEngine.Debug.LogError(("TestConfig 为空或没有可用的 Entry"));
					return;
				case 1:
					AnimationCount = ExprUtility.Add((-201418147), (201418157));
					goto IL_0039;
				case 4:
					{
						((AnimTestController)(this)).StopAllAndCleanup();
						characterInstances = new List<GameObject>();
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((AnimTestController)(this)).CreateAndAnimateCharacters()));
						return;
					}
					IL_0049:
					num = 7;
					break;
					IL_0039:
					num = 4;
					break;
					IL_0168:
					selectedEntryIndex = num2;
					animTestController = animTestController2;
					num = 6;
					break;
				}
			}
		}

		private void StopAllAndCleanup()
		{
			int num = 1;
			GameObject current = default;
			while (true)
			{
				switch (num)
				{
				default:
					isCoroutineRunning = (byte)(0) != 0;
					((MonoBehaviour)(this)).StopAllCoroutines();
					if (characterInstances != null)
					{
						num = 0;
						break;
					}
					goto IL_0101;
				case 0:
					{
						List<GameObject>.Enumerator enumerator = characterInstances.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0091:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										UnityEngine.Object.Destroy((UnityEngine.Object)(current));
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0063;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0091;
									continue;
									end_IL_0063:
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
						goto IL_00f1;
					}
					IL_0101:
					num = 1;
					goto IL_00f1;
					IL_00f1:
					switch (num)
					{
					case 1:
						((AnimTestController)(this)).ClearSpawned();
						return;
					}
					characterInstances.Clear();
					goto IL_0101;
				}
			}
		}

		[IteratorStateMachine(typeof(<CreateAndAnimateCharacters>d__16))]
		private IEnumerator CreateAndAnimateCharacters()
		{
			return new <CreateAndAnimateCharacters>d__16(0)
			{
				<>4__this = this
			};
		}

		private void StartUwaTest()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StarUwaTest)
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Debug.Log(("StartUwaTest"));
					UwaManager.StartUWA();
					StarUwaTest = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 1;
			}
		}

		private void StopTest()
		{
			int num = 1;
			GameObject current = default;
			while (true)
			{
				switch (num)
				{
				default:
					UnityEngine.Debug.Log(("StopUwaTest"));
					isCoroutineRunning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (characterInstances != null)
					{
						break;
					}
					return;
				case 0:
				{
					List<GameObject>.Enumerator enumerator = characterInstances.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 1:
									((GameObject)(current)).SetActive((((byte)(0))) != 0);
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

		private void OnClearButtonClicked()
		{
			((AnimTestController)(this)).StopAllAndCleanup();
			((ALoader)(UseLoader)).Clear();
			GC.Collect();
		}
	}
}
