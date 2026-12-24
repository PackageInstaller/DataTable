namespace VGame.YIUI.StoryEntryDemo
{
	[PanelEvent]
	public sealed class StoryEntryDemoPanel : StoryEntryDemoPanelBase
	{
		private class StoryEntryCharacterSlotOption : TMP_Dropdown.OptionData
		{
			public CCharacter cfg;

			public StoryEntryCharacterSlotOption(CCharacter cfg)
			{
				int num = 1;
				global::cfg.ip_character.CIPCharacter value = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						((TMP_Dropdown.OptionData)(this)).text = (string)(((cfg.ip_character.CIPCharacter)(value)).Name);
						return;
					case 0:
						((TMP_Dropdown.OptionData)(this)).text = (string)(((CUnit)(cfg)).Name);
						return;
					}
					base..ctor();
					this.cfg = cfg;
					((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataMap.TryGetValue(((CCharacter)(cfg)).IpId, out value);
					num = ((value != null) ? 2 : 0);
				}
			}
		}

		private enum ELobbyParamKind
		{
			Normal,
			Avatar,
			Live
		}

		private struct LobbyParamToken
		{
			public ELobbyParamKind Kind;

			public int CharacterID;

			public int PerformID;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<CCharacter> <>9__12_0;

			public static Predicate<cfg.ip_character.RoomPerformance> <>9__28_0;

			internal bool <InitDropdownSlot>b__12_0(CCharacter x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CCharacter)(x)).AvatarType == (AvatarType)ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((CCharacter)(x)).IpId == cfg.ip_character.IPCharacterEnum.None) ? 1 : 2);
				}
			}

			internal bool <TryBuildDormInput>b__28_0(cfg.ip_character.RoomPerformance x)
			{
				return ((cfg.ip_character.RoomPerformance)(x)).AnimState == (cfg.ip_character.RoomAnimState)(11);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_0
		{
			public string prefsKey;

			internal void <InitIntInputField>b__0(string val)
			{
				int num = 2;
				LocalStorageComponent localStorageComponent = default;
				int result = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)(prefsKey), (result), (string)("default"));
						return;
					case 1:
					{
						LocalStorageComponent localStorageComponent2 = StoryEntryDemoPanel.GetLocalStorage();
						if (localStorageComponent2 == null)
						{
							localStorageComponent = localStorageComponent2;
							num = 0;
						}
						else
						{
							localStorageComponent = localStorageComponent2;
							num = 3;
						}
						break;
					}
					default:
						if (int.TryParse(val, out result))
						{
							num = 1;
							break;
						}
						return;
					case 0:
						return;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass46_0
		{
			public string prefsKey;

			internal void <InitStringInputField>b__0(string val)
			{
				int num = 0;
				LocalStorageComponent localStorageComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						((LocalStorageComponent)(localStorageComponent)).SetStringGlobalPref((string)(prefsKey), (string)(val), (string)("default"));
						return;
					}
					LocalStorageComponent localStorageComponent2 = StoryEntryDemoPanel.GetLocalStorage();
					if (localStorageComponent2 == null)
					{
						localStorageComponent = localStorageComponent2;
						num = 1;
					}
					else
					{
						localStorageComponent = localStorageComponent2;
						num = 2;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public int savedId;

			public int index;

			public StoryEntryDemoPanel <>4__this;

			internal bool <Initialize>b__1(TMP_Dropdown.OptionData o)
			{
				int num = 2;
				StoryEntryCharacterSlotOption storyEntryCharacterSlotOption = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CUnit)(storyEntryCharacterSlotOption.cfg)).Id == savedId;
					case 1:
						return (byte)(0) != 0;
					}
					storyEntryCharacterSlotOption = o as StoryEntryCharacterSlotOption;
					num = ((storyEntryCharacterSlotOption != null) ? 0 : 1);
				}
			}

			internal void <Initialize>b__0(int value)
			{
				int num = 1;
				LocalStorageComponent localStorageComponent2 = default;
				StoryEntryCharacterSlotOption storyEntryCharacterSlotOption = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return;
					case 2:
					{
						LocalStorageComponent localStorageComponent = StoryEntryDemoPanel.GetLocalStorage();
						if (localStorageComponent == null)
						{
							localStorageComponent2 = localStorageComponent;
							num = 3;
						}
						else
						{
							localStorageComponent2 = localStorageComponent;
							num = 0;
						}
						break;
					}
					case 0:
						((LocalStorageComponent)(localStorageComponent2)).SetIntGlobalPref((string)($"Dropdown_{index}_ID"), (((CUnit)(storyEntryCharacterSlotOption.cfg)).Id), (string)("default"));
						return;
					default:
						storyEntryCharacterSlotOption = ((TMP_Dropdown)(<>4__this.dropdownList[index])).options[value] as StoryEntryCharacterSlotOption;
						if (storyEntryCharacterSlotOption != null)
						{
							num = 2;
							break;
						}
						return;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
							num2 = 2;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadStoryAndStart>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryEntryDemoPanel <>4__this;

			public int storyID;

			private StoryComponent <storyComponent>5__2;

			private Story <prepareStory>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryEntryDemoPanel storyEntryDemoPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 7, 
						3 => 0, 
						0 => 15, 
						1 => 12, 
						_ => 19, 
					};
					ETTask<bool> eTTask3 = default;
					ETTask eTTask2 = default;
					ETTask<Story> eTTask = default;
					object obj2 = default;
					Story story3 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 13:
							num = (<>1__state = 3);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 15:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 0:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d7;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							Log.LogError((string)($"[Story] PreloadStoryAndStart failed, story graph null. id: {storyID}"));
							goto end_IL_0037;
						case 23:
						{
							int logicID = storyID;
							((StoryComponent)(<storyComponent>5__2)).LoadAndStartStoryLogic((new LogicStartArgs(logicID, (ESystemType)(0), 0, 0, null, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
							{
								IsGMPlayback = ((byte)(1) != 0)
							}), (List<CStoryLogicParam>)(null));
							goto end_IL_0037;
						}
						case 3:
							((StoryComponent)(<storyComponent>5__2)).LoadAndStartStory_TEST((storyID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (new LogicStartArgs
							{
								IsGMPlayback = ((byte)(1) != 0)
							}), (Func<ETTask>)(null), (List<int>)(((StoryEntryDemoPanel)(storyEntryDemoPanel)).GetDynamicChoices()));
							goto end_IL_0037;
						case 2:
							num2 = ((!((Toggle)(((StoryEntryDemoPanelBase)(storyEntryDemoPanel)).u_ComToggleToggle)).isOn) ? 3 : 23);
							continue;
						case 16:
							((ETTask<bool>)(eTTask3)).GetResult();
							goto IL_0490;
						case 20:
							num2 = ((obj2 != null) ? 6 : 14);
							continue;
						default:
							<storyComponent>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							if (storyEntryDemoPanel._fakeStoryDataProvider == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_02e4;
						case 8:
						{
							StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(storyEntryDemoPanel._fakeStoryDataProvider));
							ALoader aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(((BasePanel)(storyEntryDemoPanel)).CurrentOpenViewName), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask2 = ((ETTask)(StoryResPreloadUtil.PreloadStoryGraphsAsync((StoryComponent)(<storyComponent>5__2), (IEnumerable<int>)(new List<int> { storyID }), (ALoader)(aLoader)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_00e5;
						}
						case 10:
							storyEntryDemoPanel._fakeStoryDataProvider = new FakeStoryDataProvider();
							goto IL_02e4;
						case 17:
							eTTask3 = ((ETTask<bool>)(((Story)(<prepareStory>5__3)).PrepareStory())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_03d7;
						case 21:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<Story>)(((StoryComponent)(<storyComponent>5__2)).LoadStory((storyID), (((byte)(0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<Story>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_02fc;
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d8;
						case 6:
							eTTask2 = ((ETTask)(StoryResPreloadUtil.PreloadStoriesIntoOwnedLoaderAsync((StoryComponent)(<storyComponent>5__2), (List<PlayStoryData>)(new List<PlayStoryData>
							{
								new PlayStoryData
								{
									StoryID = storyID
								}
							}), (new LogicStartArgs(storyID, (ESystemType)(0), 0, 0, null, null, null, null, null, (byte)(0) != 0))))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02d8;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							((ETTask)(eTTask2)).GetResult();
							if (Define.UsePrepareStory)
							{
								num2 = 17;
								continue;
							}
							goto IL_0490;
						case 4:
							obj = ((Story)(story3)).StoryInfo;
							break;
						case 11:
							obj = null;
							break;
						case 22:
						{
							Story story = ((ETTask<Story>)(eTTask)).GetResult();
							<prepareStory>5__3 = story;
							Story story2 = <prepareStory>5__3;
							if (story2 == null)
							{
								story3 = story2;
								num2 = 11;
							}
							else
							{
								story3 = story2;
								num2 = 4;
							}
							continue;
						}
						case 12:
							{
								eTTask = (ETTask<Story>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02fc;
							}
							IL_00e5:
							num2 = 21;
							continue;
							IL_02d8:
							num2 = 9;
							continue;
							IL_02fc:
							num2 = 22;
							continue;
							IL_02e4:
							num2 = 8;
							continue;
							IL_03d7:
							num2 = 16;
							continue;
							IL_0490:
							num2 = 2;
							continue;
						}
						obj2 = obj;
						num2 = 20;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<storyComponent>5__2 = null;
					<prepareStory>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<storyComponent>5__2 = null;
				<prepareStory>5__3 = null;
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

		private IntPrefs storyIDPrefs = new IntPrefs("StoryIDPrefs", null, ExprUtility.Multiply((-1290144779), (160418991)));

		private List<TMP_Dropdown> dropdownList = new List<TMP_Dropdown>();

		private FakeStoryDataProvider _fakeStoryDataProvider;

		public const string PrefsKey_WeatherID = "IndexDialogue_Weather";

		private static LocalStorageComponent GetLocalStorage()
		{
			int num = 2;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((Entity)(scene)).LocalStorageComp();
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		protected unsafe override void Initialize()
		{
			int num = 4;
			int num3 = default;
			int num4 = default;
			<>c__DisplayClass4_0 obj5 = default;
			int savedId = default;
			<>c__DisplayClass4_0 obj3 = default;
			<>c__DisplayClass4_0 obj2 = default;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				<>c__DisplayClass4_0 obj;
				int num2;
				switch (num)
				{
				case 7:
					((TMP_Dropdown)(dropdownList[num3])).value = (num4);
					goto IL_01ff;
				case 2:
					num = ((num3 >= dropdownList.Count) ? 9 : 3);
					break;
				case 1:
					obj5.savedId = savedId;
					if (obj3.savedId != -1)
					{
						num = 8;
						break;
					}
					goto IL_01ff;
				case 6:
					obj = obj2;
					num2 = ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)($"Dropdown_{obj3.index}_ID"), (-1));
					goto IL_02a1;
				case 5:
					((UnityEvent<int>)(((TMP_Dropdown)(dropdownList[num3])).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(obj3.<Initialize>b__0)));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0270;
				case 3:
				{
					obj3 = new <>c__DisplayClass4_0();
					obj3.<>4__this = this;
					obj3.index = num3;
					((StoryEntryDemoPanel)(this)).InitDropdownSlot((TMP_Dropdown)(dropdownList[num3]));
					localStorageComponent = StoryEntryDemoPanel.GetLocalStorage();
					<>c__DisplayClass4_0 obj4 = obj3;
					if (localStorageComponent == null)
					{
						obj2 = obj4;
						num = 0;
					}
					else
					{
						obj2 = obj4;
						num = 6;
					}
					break;
				}
				default:
					((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField)).text = (string)(((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref storyIDPrefs)))->Value.ToString());
					dropdownList = new List<TMP_Dropdown>
					{
						((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown,
						((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_1,
						((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_2,
						((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_3
					};
					num3 = 0;
					goto IL_0270;
				case 8:
				{
					TMP_Dropdown.OptionData item = ((TMP_Dropdown)(dropdownList[num3])).options.Find(obj3.<Initialize>b__1);
					num4 = ((TMP_Dropdown)(dropdownList[num3])).options.IndexOf(item);
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_01ff;
				}
				case 0:
					obj = obj2;
					num2 = -1;
					goto IL_02a1;
				case 9:
					{
						((StoryEntryDemoPanel)(this)).InitializeCharacterInfo();
						return;
					}
					IL_01ff:
					num = 5;
					break;
					IL_0270:
					num = 2;
					break;
					IL_02a1:
					savedId = num2;
					obj5 = obj;
					num = 1;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEntryTeamDropDownValueChanged(int value)
		{
		}

		private void InitDropdownSlot(TMP_Dropdown dropdown)
		{
			int num = 3;
			List<CCharacter> list2 = default;
			int num2 = default;
			List<CCharacter> list = default;
			Predicate<CCharacter> match = default;
			while (true)
			{
				List<CCharacter> list3;
				Predicate<CCharacter> predicate;
				switch (num)
				{
				case 5:
					list3 = list2;
					predicate = (<>c.<>9__12_0 = (CCharacter x) =>
					{
						int num3 = 0;
						while (true)
						{
							switch (num3)
							{
							case 2:
								return ((CCharacter)(x)).AvatarType == (AvatarType)ExprUtility.Multiply((-1691519837), (0));
							default:
								num3 = ((((CCharacter)(x)).IpId == global::cfg.ip_character.IPCharacterEnum.None) ? 1 : 2);
								break;
							case 1:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_0116;
				case 0:
					num = ((num2 < list.Count) ? 1 : 2);
					break;
				default:
					((TMP_Dropdown)(dropdown)).options.Clear();
					list3 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters();
					predicate = <>c.<>9__12_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 5;
						break;
					}
					goto IL_0116;
				case 4:
					list = list2.FindAll(match);
					num2 = 0;
					goto IL_0026;
				case 1:
				{
					CCharacter cfg = list[num2];
					((TMP_Dropdown)(dropdown)).options.Add(new StoryEntryCharacterSlotOption(cfg));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0026;
				}
				case 2:
					{
						((TMP_Dropdown)(dropdown)).RefreshShownValue();
						return;
					}
					IL_0026:
					num = 0;
					break;
					IL_0116:
					match = predicate;
					list2 = list3;
					num = 4;
					break;
				}
			}
		}

		public static List<int> ParseIntList(string input)
		{
			int num2 = default;
			List<int> list = default;
			int result = default;
			string[] array = default;
						goto __obf_state_197_default;
			__obf_state_197_5:
				num2 += 1;
				goto IL_004d;
			__obf_state_197_4:
				list.Add(result);
				goto IL_005f;
			__obf_state_197_0:
				{
					string[] array2 = Regex.Split((string)(input.Replace((char)(65292), (char)(44))), (string)("\\s*,\\s*"));
					list = new List<int>();
					array = array2;
					num2 = 0;
					goto IL_004d;
				}
			__obf_state_197_1:
				if (int.TryParse(array[num2].Trim(), out result))
				{
					goto __obf_state_197_4;
				}
				goto IL_005f;
			__obf_state_197_default:
				if (!string.IsNullOrWhiteSpace(input))
				{
					goto __obf_state_197_0;
				}
				return new List<int>();
			__obf_state_197_2:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_197_1;
					}
					return list;
				}
			IL_005f:
				goto __obf_state_197_5;
			IL_004d:
				goto __obf_state_197_2;


		}

		public int[] GetCharacterIDs()
		{
			int num = 1;
			StoryEntryCharacterSlotOption storyEntryCharacterSlotOption = default;
			TMP_Dropdown current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (dropdownList != null)
					{
						num = 2;
						break;
					}
					goto IL_005c;
				case 2:
					if (dropdownList.Count == 0)
					{
						goto IL_005c;
					}
					num = 3;
					break;
				case 0:
					return new int[ExprUtility.Multiply((-1691519837), (0))];
				case 3:
					{
						List<int> list = new List<int>();
						List<TMP_Dropdown>.Enumerator enumerator = dropdownList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e1:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0092;
										}
										num = 4;
										continue;
									case 3:
										list.Add(((CUnit)(storyEntryCharacterSlotOption.cfg)).Id);
										break;
									case 0:
										if (storyEntryCharacterSlotOption.cfg != null)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										storyEntryCharacterSlotOption = ((TMP_Dropdown)(current)).options[((TMP_Dropdown)(current)).value] as StoryEntryCharacterSlotOption;
										if (storyEntryCharacterSlotOption != null)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (((TMP_Dropdown)(current)).options.Count != 0)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_00e1;
									continue;
									end_IL_0092:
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
							_ => list.ToArray(), 
						};
					}
					IL_005c:
					num = 0;
					break;
				}
			}
		}

		public List<int> GetDynamicChoices()
		{
			int num = 6;
			string text = default;
			object obj = default;
			LocalStorageComponent localStorageComponent2 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 3:
					obj2 = string.Empty;
					goto IL_00b8;
				case 5:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 0;
						break;
					}
					return null;
				case 4:
					obj3 = ((LocalStorageComponent)(localStorageComponent2)).GetStringGlobalPref((string)("IndexDialogue_RandomChoices"), (string)(""));
					goto IL_009f;
				case 1:
					obj2 = obj4;
					if (obj2 == null)
					{
						obj = obj2;
						num = 3;
						break;
					}
					goto IL_00b8;
				case 2:
					obj3 = null;
					goto IL_009f;
				default:
				{
					LocalStorageComponent localStorageComponent = StoryEntryDemoPanel.GetLocalStorage();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 2;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 4;
					}
					break;
				}
				case 0:
					{
						return ((IEnumerable<int>)(((IEnumerable<string>)(text.Split((char)(44), (StringSplitOptions)(0)))).Select((Func<string, int>)(new Func<string, int>(int.Parse))))).ToList();
					}
					IL_00b8:
					obj = obj2;
					num = 5;
					break;
					IL_009f:
					obj4 = obj3;
					num = 1;
					break;
				}
			}
		}

		protected unsafe override void OnEventClickComfireAction()
		{
			List<int> list = default;
			int num2 = default;
						goto __obf_state_198_default;
			__obf_state_198_4:
				((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref storyIDPrefs)))->Value = (list[ExprUtility.Multiply((-1691519837), (0))]);
				goto IL_0058;
			__obf_state_198_default:
				list = StoryEntryDemoPanel.ParseIntList((string)(((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField)).text));
				if (list.Count == 0)
				{
					return;
				}
				goto __obf_state_198_1;
			__obf_state_198_1:
				num2 = Convert.ToInt32(((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField)).text);
				if (list.Count == (1))
				{
					goto __obf_state_198_4;
				}
				goto IL_0058;
			__obf_state_198_2:
				if (((StoryEntryDemoPanel)(this)).TryPlaySpecialStory((num2)))
				{
					return;
				}
				goto __obf_state_198_3;
			__obf_state_198_3:
				{
					((StoryEntryDemoPanel)(this)).PlayGenericStory((num2));
					return;
				}
			IL_0058:
				goto __obf_state_198_2;


		}

		private bool TryPlaySpecialStory(int storyID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((storyID == ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID) ? 3 : 0);
					break;
				case 0:
					num = ((storyID == SystemStoryUtil.DormStoryLogicID) ? 4 : 2);
					break;
				case 3:
					((StoryEntryDemoPanel)(this)).PlayLobbyStoryFromPanel();
					return (byte)(1) != 0;
				case 4:
					((StoryEntryDemoPanel)(this)).PlayDormitoryStoryFromPanel();
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private unsafe void PlayLobbyStoryFromPanel()
		{
			int num = 0;
			string text2 = default;
			string text4 = default;
			string text = default;
			int num4 = default;
			cfg.Cultivation.EScheduleMomentType eScheduleMomentType = default;
			object obj = default;
			List<LobbyParamToken> list = default;
			List<CharacterPerformanceKey> keys = default;
			string text5 = default;
			while (true)
			{
				string text6;
				switch (num)
				{
				case 8:
					Log.LogError((string)("[StoryEntryDemoPanel] 大厅剧情 Params 解析失败：{0}"), (string)(text2));
					return;
				case 9:
					Log.LogError((string)("[StoryEntryDemoPanel] 大厅时刻无效：\"{0}\"，可选 D/白天/2、N/夜间/4、M/清晨/1、E/傍晚/3、0/无"), (string)(text4));
					return;
				case 2:
					text4 = text.Substring(num4 + ExprUtility.Xor((-2097817526), (-2097817525))).Trim();
					text = text.Substring(0, num4);
					if (!StoryEntryDemoPanel.TryParseLobbyMoment((string)(text4), out eScheduleMomentType))
					{
						num = 9;
						break;
					}
					goto IL_0071;
				case 1:
				{
					text = (string)obj;
					eScheduleMomentType = VGameTimeUtil.GetCurrentMomentRealtime();
					string text3 = text;
					char[] array = new char[2];
					array[0] = (char)(124);
					array[1] = (char)65372;
					num4 = text3.IndexOfAny(array);
					if (num4 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0071;
				}
				case 7:
					num = (StoryEntryDemoPanel.TryBuildLobbyKeys((IReadOnlyList<StoryEntryDemoPanel.LobbyParamToken>)(list), out keys, out text5) ? 5 : 6);
					break;
				case 3:
					text6 = string.Empty;
					goto IL_01d5;
				default:
					text6 = ((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField_1)).text;
					if (text6 == null)
					{
						obj = text6;
						num = 3;
						break;
					}
					goto IL_01d5;
				case 6:
					Log.LogError((string)("[StoryEntryDemoPanel] 大厅剧情角色和点位无效：{0}"), (string)(text5));
					return;
				case 4:
					num = (StoryEntryDemoPanel.TryParseLobbyParams((string)(text), (IReadOnlyList<int>)(((StoryEntryDemoPanel)(this)).GetCharacterIDs()), out list, out text2) ? 7 : 8);
					break;
				case 5:
					{
						var (num2, num3) = LobbyTimeUtil.GetSceneIdAndStateId((cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType));
						Log.LogInfo((string)("[StoryEntryDemoPanel] 大厅时刻：{0}，SceneID={1}，StateID={2}"), (cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType), (num2), (num3));
						((ETTask)(SystemStoryUtil.PlayLobbyStory((LobbyStoryInput)(new LobbyStoryInput
						{
							Keys = keys,
							SceneID = num2,
							StateID = num3,
							Moment = eScheduleMomentType,
							UnlockedSpecialCharacterIDs = Array.Empty<int>()
						}), (string)(""), (Func<ETTask>)(null), (((byte)(1))) != 0))).Coroutine();
						((StoryEntryDemoPanel)(this)).FinishAndClose();
						return;
					}
					IL_01d5:
					obj = text6;
					num = 1;
					break;
					IL_0071:
					num = 4;
					break;
				}
			}
		}

		private static bool TryParseLobbyMoment(string text, out cfg.Cultivation.EScheduleMomentType moment)
		{
			int num = 20;
			string text2 = default;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					if (text2 == "M")
					{
						goto IL_035b;
					}
					goto IL_076a;
				case 25:
					num = ((num2 > (uint)-1056181741) ? 19 : 13);
					break;
				case 19:
					num = ((num2 == (uint)(-938738408)) ? 44 : 24);
					break;
				case 9:
					if (text2 == "1")
					{
						goto IL_035b;
					}
					goto IL_076a;
				case 53:
					if (num2 != (uint)(688247133))
					{
						goto IL_076a;
					}
					num = 56;
					break;
				case 55:
					num = ((num2 <= (uint)923577301) ? 5 : 8);
					break;
				case 10:
					moment = (cfg.Cultivation.EScheduleMomentType)3;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 56:
					if (text2 == "DAY")
					{
						goto IL_01cb;
					}
					goto IL_076a;
				case 2:
					moment = (cfg.Cultivation.EScheduleMomentType)2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (text2 == "2")
					{
						goto IL_01cb;
					}
					goto IL_076a;
				case 47:
					num = ((num2 != (uint)ExprUtility.Xor((-1964074038), (-611084469))) ? 35 : 3);
					break;
				case 6:
					if (text2 == "清晨")
					{
						goto IL_035b;
					}
					goto IL_076a;
				case 1:
					num = ((num2 > (uint)(1932136219)) ? 27 : 50);
					break;
				case 26:
					if (num2 != (uint)(0x207E2D88 ^ -978084729))
					{
						goto IL_076a;
					}
					num = 0;
					break;
				case 40:
					if (text2 == "DAYTIME")
					{
						goto IL_01cb;
					}
					goto IL_076a;
				case 37:
					if (num2 == (uint)(1932136219))
					{
						num = 29;
						break;
					}
					goto IL_076a;
				case 17:
					num = ((num2 != (uint)-1072959360) ? 42 : 16);
					break;
				case 38:
					return (byte)(0) != 0;
				case 30:
					if (num2 != (uint)(890022063))
					{
						goto IL_076a;
					}
					num = 43;
					break;
				case 45:
					num = ((num2 <= (uint)(890022063)) ? 46 : 55);
					break;
				case 27:
					num = ((num2 != (uint)-1638597105) ? 48 : 41);
					break;
				case 13:
					num = ((num2 == (uint)ExprUtility.Add((-760342484), (-347225113))) ? 33 : 17);
					break;
				case 5:
					num = ((num2 != (uint)906799682) ? 28 : 49);
					break;
				case 23:
					num = ((num2 <= (uint)(-1395974472)) ? 1 : 25);
					break;
				case 15:
					if (text2 == "4")
					{
						goto IL_03e0;
					}
					goto IL_076a;
				case 16:
					if (text2 == "E")
					{
						goto IL_01aa;
					}
					goto IL_076a;
				case 42:
					if (num2 != (uint)-1056181741)
					{
						goto IL_076a;
					}
					num = 32;
					break;
				case 7:
					if (text2 == "NIGHTTIME")
					{
						goto IL_03e0;
					}
					goto IL_076a;
				case 8:
					num = ((num2 == (uint)(1034046141)) ? 12 : 47);
					break;
				case 12:
					if (text2 == "夜间")
					{
						goto IL_03e0;
					}
					goto IL_076a;
				case 31:
					moment = (cfg.Cultivation.EScheduleMomentType)ExprUtility.Add((2018297415), (-2018297411));
					return (byte)(1) != 0;
				case 48:
					num = ((num2 == (uint)ExprUtility.Xor((2018861785), (-616910849))) ? 54 : 39);
					break;
				case 29:
					if (text2 == "NONE")
					{
						goto IL_0328;
					}
					goto IL_076a;
				case 28:
					if (num2 == (uint)923577301)
					{
						num = 4;
						break;
					}
					goto IL_076a;
				case 22:
					num = ((num2 != (uint)(280117752)) ? 53 : 6);
					break;
				case 54:
					if (text2 == "傍晚")
					{
						goto IL_01aa;
					}
					goto IL_076a;
				case 36:
					moment = (cfg.Cultivation.EScheduleMomentType)ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)(1) != 0;
				case 50:
					num = ((num2 != (uint)1767769980) ? 37 : 40);
					break;
				case 3:
					if (text2 == "NIGHT")
					{
						goto IL_03e0;
					}
					goto IL_076a;
				case 34:
					if (text2 == "N")
					{
						goto IL_03e0;
					}
					goto IL_076a;
				default:
					moment = (cfg.Cultivation.EScheduleMomentType)2;
					num = (string.IsNullOrEmpty(text) ? 38 : 52);
					break;
				case 49:
					if (text2 == "3")
					{
						goto IL_01aa;
					}
					goto IL_076a;
				case 0:
					if (text2 == "EVENING")
					{
						goto IL_01aa;
					}
					goto IL_076a;
				case 14:
					num = ((num2 != (uint)873244444) ? 30 : 9);
					break;
				case 52:
					text2 = text.Trim().ToUpperInvariant();
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text2));
					num = ((num2 > (uint)ExprUtility.Add((-821643944), (-1768690457))) ? 23 : 45);
					break;
				case 41:
					if (text2 == "MORNING")
					{
						goto IL_035b;
					}
					goto IL_076a;
				case 46:
					num = ((num2 <= (uint)(688247133)) ? 22 : 18);
					break;
				case 21:
					if (text2 == "无")
					{
						goto IL_0328;
					}
					goto IL_076a;
				case 11:
					moment = (cfg.Cultivation.EScheduleMomentType)(0);
					return (byte)(1) != 0;
				case 39:
					if (num2 == (uint)ExprUtility.Multiply((1154272571), (916869288)))
					{
						num = 7;
						break;
					}
					goto IL_076a;
				case 18:
					num = ((num2 == (uint)(1104653596 ^ 0x70DB0F7F)) ? 15 : 14);
					break;
				case 33:
					if (text2 == "白天")
					{
						goto IL_01cb;
					}
					goto IL_076a;
				case 32:
					if (text2 == "D")
					{
						goto IL_01cb;
					}
					goto IL_076a;
				case 43:
					if (text2 == "0")
					{
						goto IL_0328;
					}
					goto IL_076a;
				case 35:
					if (num2 != (uint)ExprUtility.Add((-821643944), (-1768690457)))
					{
						goto IL_076a;
					}
					num = 21;
					break;
				case 24:
					num = ((num2 == (uint)(-888405551)) ? 34 : 26);
					break;
				case 51:
					{
						return (byte)(0) != 0;
					}
					IL_035b:
					num = 36;
					break;
					IL_01cb:
					num = 2;
					break;
					IL_0328:
					num = 11;
					break;
					IL_01aa:
					num = 10;
					break;
					IL_03e0:
					num = 31;
					break;
					IL_076a:
					num = 51;
					break;
				}
			}
		}

		private unsafe static bool TryParseLobbyParams(string paramText, IReadOnlyList<int> fallbackCharIDs, out List<LobbyParamToken> tokens, out string errorMsg)
		{
			int num = 21;
			List<LobbyParamToken> list = default;
			string[] array = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			int num3 = default;
			string text3 = default;
			int result = default;
			ELobbyParamKind kind = default;
			int performID = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					list = new List<LobbyParamToken>(array.Length);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0308;
				case 12:
					errorMsg = ZString.Format((string)("Params 最多支持 3 对，当前 {0} 对"), (array.Length));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					text2 = text.Substring(ExprUtility.Multiply((-1691519837), (0)), num3).Trim();
					text3 = text.Substring(ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))))).Trim();
					if (int.TryParse(text2, out result))
					{
						num = 17;
						break;
					}
					goto IL_04db;
				case 20:
					list.Add(new LobbyParamToken
					{
						Kind = kind,
						CharacterID = result,
						PerformID = performID
					});
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0308;
				case 9:
					errorMsg = "Params 必填，每项为 [charID:]value：value=10001 常规表演 / A3001 替代物表演 / L 大厅直播；charID 可省略由 dropdown 补齐（如 10001,A3001 或 L）";
					return (byte)(0) != 0;
				case 0:
					errorMsg = ZString.Format((string)("第 {0} 项 value 无效：\"{1}\"，可选 正整数(常规表演) / A+正整数(替代物表演) / L(大厅直播)"), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (string)(text3));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					errorMsg = ZString.Format((string)("第 {0} 项格式错误，仅允许一个冒号：\"{1}\""), (num2 + (1)), (string)(text));
					return (byte)(0) != 0;
				case 18:
					array = Regex.Split((string)(paramText.Replace((char)ExprUtility.Add((1581090191), (-1581024899)), (char)(44)).Replace((char)(0x1B28B4CD ^ 455625687), (char)(58)).Replace((char)(0x7D30D9B4 ^ 2100353423), (char)(44))
						.Replace((char)65307, (char)(44))), (string)("\\s*,\\s*"));
					num = ((array.Length <= 3) ? 6 : 12);
					break;
				case 7:
					if (num2 < fallbackCharIDs.Count)
					{
						num = 1;
						break;
					}
					goto IL_00ce;
				case 19:
					errorMsg = ZString.Format((string)("第 {0} 项 charID 无效（如需省略请直接写 value，不要写冒号）：\"{1}\""), (ExprUtility.Add((num2), (1))), (string)(text2));
					return (byte)(0) != 0;
				case 22:
					result = fallbackCharIDs[num2];
					goto IL_0092;
				case 4:
					text = array[num2].Trim();
					num = ((!string.IsNullOrEmpty(text)) ? 15 : 13);
					break;
				case 13:
					errorMsg = ZString.Format((string)("第 {0} 项为空"), (ExprUtility.Add((num2), (1))));
					return (byte)(0) != 0;
				case 1:
					if (fallbackCharIDs[num2] > 0)
					{
						num = 22;
						break;
					}
					goto IL_00ce;
				case 16:
					text3 = text;
					if (fallbackCharIDs != null)
					{
						num = 7;
						break;
					}
					goto IL_00ce;
				case 2:
					num = ((!StoryEntryDemoPanel.TryParseLobbyValue((string)(text3), out kind, out performID)) ? 0 : 20);
					break;
				case 10:
					num = ((num2 >= array.Length) ? 11 : 4);
					break;
				case 17:
					if (result > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0092;
					}
					goto IL_04db;
				default:
					tokens = null;
					errorMsg = string.Empty;
					num = (string.IsNullOrWhiteSpace(paramText) ? 9 : 18);
					break;
				case 15:
					num3 = text.IndexOf((char)(58));
					num = ((num3 < 0) ? 16 : 14);
					break;
				case 14:
					num = ((text.IndexOf((char)(58), num3 + (1)) < 0) ? 3 : 5);
					break;
				case 8:
					errorMsg = ZString.Format((string)("第 {0} 项未指定 charID，且 dropdown[{1}] 未选择有效角色"), (ExprUtility.Add((num2), (1))), (num2));
					return (byte)(0) != 0;
				case 11:
					{
						tokens = list;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0092:
					num = 2;
					break;
					IL_04db:
					num = 19;
					break;
					IL_00ce:
					num = 8;
					break;
					IL_0308:
					num = 10;
					break;
				}
			}
		}

		private static bool TryParseLobbyValue(string value, out ELobbyParamKind kind, out int performId)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (value[0] == 97)
					{
						goto IL_015f;
					}
					num = 11;
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!string.Equals(value, "L", (StringComparison)5)) ? 2 : 8);
					break;
				case 7:
					return performId > ExprUtility.Multiply((-1691519837), (0));
				case 6:
					kind = (ELobbyParamKind)ExprUtility.Xor((-2097817526), (-2097817525));
					num = (int.TryParse(value.Substring(1).Trim(), out performId) ? 7 : 0);
					break;
				case 2:
					if (value[0] != 65)
					{
						num = 3;
						break;
					}
					goto IL_015f;
				case 9:
					return performId > 0;
				case 0:
					return (byte)(0) != 0;
				default:
					kind = (ELobbyParamKind)ExprUtility.Multiply((-1691519837), (0));
					performId = ExprUtility.Multiply((-1691519837), (0));
					num = (string.IsNullOrEmpty(value) ? 10 : 1);
					break;
				case 11:
					num = ((!int.TryParse(value, out performId)) ? 4 : 9);
					break;
				case 8:
					kind = (ELobbyParamKind)2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_015f:
					num = 6;
					break;
				}
			}
		}

		private unsafe static bool TryBuildLobbyKeys(IReadOnlyList<LobbyParamToken> tokens, out List<CharacterPerformanceKey> keys, out string errorMsg)
		{
			int num = 8;
			CharacterPerformanceKey item = default;
			LobbyParamToken lobbyParamToken = default;
			CLobbyLivePerformance cLobbyLivePerformance = default;
			int num2 = default;
			ELobbyParamKind kind = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
			string text = default;
			cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
			List<CharacterPerformanceKey> list2 = default;
			CPerformance cPerformance = default;
			int value = default;
			List<CharacterPerformanceKey> list = default;
			Dictionary<int, int> dictionary = default;
			CStoryAvatarPerformance cStoryAvatarPerformance = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					item = new CharacterPerformanceKey
					{
						characterID = lobbyParamToken.CharacterID,
						spotID = ((CLobbyLivePerformance)(cLobbyLivePerformance)).SpotId,
						livePerformance = cLobbyLivePerformance
					};
					goto IL_011e;
				case 6:
					errorMsg = ZString.Format((string)("TbStoryAvatarPerformance 不存在 PerformID:{0}"), (lobbyParamToken.PerformID));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					lobbyParamToken = tokens[num2];
					kind = lobbyParamToken.Kind;
					num = ((kind != (ELobbyParamKind)(1)) ? 1 : 12);
					break;
				case 16:
					num = ((!StoryEntryDemoPanel.TryGetCharacterIP((lobbyParamToken.CharacterID), out iPCharacterEnum, out errorMsg)) ? 9 : 14);
					break;
				case 15:
					num = ((tokens.Count <= (1)) ? 16 : 10);
					break;
				case 4:
					num = ((num2 >= tokens.Count) ? 21 : 18);
					break;
				case 3:
					StoryEntryDemoPanel.TryGetCharacterIP((lobbyParamToken.CharacterID), out iPCharacterEnum2, out text);
					cCharacterPersonalStory = StoryEntryDemoPanel.FindAvatarPersonalStory((lobbyParamToken.PerformID), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2));
					num = ((cCharacterPersonalStory != null) ? 0 : 13);
					break;
				case 11:
					list2.Add(item);
					goto IL_015a;
				case 7:
					item = new CharacterPerformanceKey
					{
						characterID = lobbyParamToken.CharacterID,
						spotID = ((CPerformance)(cPerformance)).SpotId,
						performance = cPerformance
					};
					goto IL_011e;
				case 2:
					cPerformance = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((lobbyParamToken.PerformID));
					num = ((cPerformance == null) ? 22 : 7);
					break;
				case 24:
					errorMsg = ZString.Format((string)("点位重复 CharacterID:{0}, SpotID:{1}，已被 CharacterID:{2} 使用"), (item.characterID), (item.spotID), (value));
					return (byte)(0) != 0;
				case 20:
					errorMsg = ZString.Format((string)("角色 {0}（IP={1}）未配置 TbLobbyLivePerformance"), (lobbyParamToken.CharacterID), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					return (byte)(0) != 0;
				default:
					keys = null;
					errorMsg = string.Empty;
					list = new List<CharacterPerformanceKey>();
					list2 = new List<CharacterPerformanceKey>();
					dictionary = new Dictionary<int, int>();
					num2 = 0;
					goto IL_02a7;
				case 19:
					num2 += 1;
					goto IL_02a7;
				case 13:
					errorMsg = ZString.Format((string)("TbCharacterPersonalStory 中没有 AvatarPerformID={0} 的剧情，无法确定点击后进入的角色剧情"), (lobbyParamToken.PerformID));
					return (byte)(0) != 0;
				case 23:
					dictionary[item.spotID] = item.characterID;
					num = ((!((CharacterPerformanceKey*)((nint)(&item)))->IsStoryAvatar) ? 25 : 11);
					break;
				case 1:
					num = ((kind == (ELobbyParamKind)2) ? 15 : 2);
					break;
				case 0:
					item = new CharacterPerformanceKey
					{
						characterID = lobbyParamToken.CharacterID,
						spotID = ((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId,
						avatarPerformance = cStoryAvatarPerformance,
						avatarStoryID = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID,
						avatarTransitionLogicID = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarTransitionLogicID
					};
					goto IL_011e;
				case 14:
					cLobbyLivePerformance = ((TbLobbyLivePerformance)(((Tables)(CfgManager.tables)).TbLobbyLivePerformance)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					num = ((cLobbyLivePerformance != null) ? 17 : 20);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					list.Add(item);
					goto IL_015a;
				case 22:
					errorMsg = ZString.Format((string)("TbPerformance 不存在 PerformID:{0}"), (lobbyParamToken.PerformID));
					return (byte)(0) != 0;
				case 5:
					num = (dictionary.TryGetValue(item.spotID, out value) ? 24 : 23);
					break;
				case 10:
					errorMsg = "大厅直播独占大厅，Params 中只能有这一项";
					return (byte)(0) != 0;
				case 12:
					cStoryAvatarPerformance = ((TbStoryAvatarPerformance)(((Tables)(CfgManager.tables)).TbStoryAvatarPerformance)).GetOrDefault((lobbyParamToken.PerformID));
					num = ((cStoryAvatarPerformance != null) ? 3 : 6);
					break;
				case 21:
					{
						list.AddRange(list2);
						keys = list;
						return (byte)(1) != 0;
					}
					IL_015a:
					num = 19;
					break;
					IL_011e:
					num = 5;
					break;
					IL_02a7:
					num = 4;
					break;
				}
			}
		}

		private static bool TryGetCharacterIP(int characterID, out cfg.ip_character.IPCharacterEnum ip, out string errorMsg)
		{
			CCharacter cCharacter = default;
						goto __obf_state_199_default;
			__obf_state_199_1:
				if (((CCharacter)(cCharacter)).IpId == cfg.ip_character.IPCharacterEnum.None)
				{
					goto IL_001e;
				}
				goto __obf_state_199_2;
			__obf_state_199_3:
				errorMsg = ZString.Format((string)("角色 {0} 不存在或无 IpId"), (characterID));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_199_default:
				ip = (cfg.ip_character.IPCharacterEnum)(0);
				errorMsg = string.Empty;
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterID)) as CCharacter;
				if (cCharacter != null)
				{
					goto __obf_state_199_1;
				}
				goto IL_001e;
			__obf_state_199_2:
				{
					ip = ((CCharacter)(cCharacter)).IpId;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_001e:
				goto __obf_state_199_3;


		}

		private static cfg.ip_character.CCharacterPersonalStory FindAvatarPersonalStory(int avatarPerformID, cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = null;
				List<cfg.ip_character.CCharacterPersonalStory>.Enumerator enumerator = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
				try
				{
					cfg.ip_character.CCharacterPersonalStory current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return cCharacterPersonalStory;
							default:
								current = enumerator.Current;
								if (((cfg.ip_character.CCharacterPersonalStory)(current)).AvatarPerformID != avatarPerformID)
								{
									break;
								}
								if (ip != cfg.ip_character.IPCharacterEnum.None)
								{
									num = 2;
									continue;
								}
								goto IL_006e;
							case 0:
								return current;
							case 2:
								{
									if (((cfg.ip_character.CCharacterPersonalStory)(current)).IPID == ip)
									{
										num = 0;
										continue;
									}
									goto IL_006e;
								}
								IL_006e:
								if (cCharacterPersonalStory == null)
								{
									cCharacterPersonalStory = current;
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

		private unsafe void PlayDormitoryStoryFromPanel()
		{
			int num = 2;
			string text = default;
			DormStoryInput dormStoryInput = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)("[StoryEntryDemoPanel] 宿舍剧情参数错误：{0}"), (string)(text));
					return;
				default:
					num = ((!((StoryEntryDemoPanel)(this)).TryBuildDormInput(out dormStoryInput, out text)) ? 1 : 0);
					break;
				case 0:
					((ETTask)(SystemStoryUtil.PlayDormitoryStory((DormStoryInput)(dormStoryInput), (string)(""), (Func<ETTask>)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((StoryEntryDemoPanel)(this)).FinishAndClose();
					return;
				}
			}
		}

		private unsafe bool TryBuildDormInput(out DormStoryInput input, out string errMsg)
		{
			int num = 16;
			List<cfg.ip_character.RoomPerformance> list2 = default;
			CCharacter cCharacter = default;
			string text5 = default;
			cfg.ip_character.CCharacterRoom cCharacterRoom = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			CCharacter cCharacter2 = default;
			string text = default;
			string text4 = default;
			DormStoryInput dormStoryInput = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
			string text2 = default;
			object obj = default;
			cfg.Cultivation.EScheduleMomentType moment = default;
			int num2 = default;
			EDormRoute eDormRoute = default;
			Predicate<cfg.ip_character.RoomPerformance> match = default;
			while (true)
			{
				List<cfg.ip_character.RoomPerformance> list;
				Predicate<cfg.ip_character.RoomPerformance> predicate;
				string text3;
				switch (num)
				{
				case 18:
					list = list2;
					predicate = (<>c.<>9__28_0 = (cfg.ip_character.RoomPerformance x) => ((cfg.ip_character.RoomPerformance)(x)).AnimState == (cfg.ip_character.RoomAnimState)(11));
					goto IL_050c;
				case 0:
					num = (((StoryEntryDemoPanel)(this)).TryGetDropdownCharacter((1), out cCharacter, out text5) ? 20 : 15);
					break;
				case 8:
					cCharacterRoom = ((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					num = ((cCharacterRoom != null) ? 21 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					input = null;
					num = (((StoryEntryDemoPanel)(this)).TryGetDropdownCharacter((0), out cCharacter2, out text) ? 3 : 14);
					break;
				case 13:
					errMsg = ZString.Format((string)("访客与房主为同一 IP（{0}），不能串门自己"), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					return (byte)(0) != 0;
				case 17:
					errMsg = ZString.Format((string)("宿舍时刻无效：\"{0}\"，可选 D/白天/2、N/夜间/4、M/清晨/1、E/傍晚/3、0/无"), (string)(text4));
					return (byte)(0) != 0;
				case 15:
					errMsg = ZString.Concat((string)("AVisit 需要在 dropdown[1] 选择访客："), (string)(text5));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					dormStoryInput.VisitorIP = iPCharacterEnum;
					dormStoryInput.VisitorCharacterID = ((CUnit)(cCharacter)).Id;
					goto IL_0392;
				case 6:
					text3 = string.Empty;
					goto IL_04ee;
				case 20:
					iPCharacterEnum = ((CCharacter)(cCharacter)).IpId;
					num = ((iPCharacterEnum == iPCharacterEnum2) ? 13 : 8);
					break;
				case 3:
					iPCharacterEnum2 = ((CCharacter)(cCharacter2)).IpId;
					num = ((((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2)) != null) ? 5 : 19);
					break;
				case 22:
				{
					text2 = (string)obj;
					moment = VGameTimeUtil.GetCurrentMomentRealtime();
					string text6 = text2;
					char[] array = new char[2];
					array[0] = (char)(124);
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = (char)65372;
					num2 = text6.IndexOfAny(array);
					if (num2 >= 0)
					{
						num = 10;
						break;
					}
					goto IL_0236;
				}
				case 7:
					errMsg = ZString.Format((string)("访客 IP={0} 未配置 TbCharacterRoom"), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					return (byte)(0) != 0;
				case 11:
					dormStoryInput = new DormStoryInput
					{
						HostIP = iPCharacterEnum2,
						HostCharacterID = ((CUnit)(cCharacter2)).Id,
						Route = eDormRoute,
						Moment = moment
					};
					if (eDormRoute == (EDormRoute)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_0392;
				case 9:
					num = ((list2.Find(match) != null) ? 2 : 12);
					break;
				case 19:
					errMsg = ZString.Format((string)("房主 IP={0} 未配置 TbCharacterRoom"), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					text3 = ((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField_1)).text;
					if (text3 == null)
					{
						obj = text3;
						num = 6;
						break;
					}
					goto IL_04ee;
				case 12:
					errMsg = ZString.Format((string)("访客 IP={0} 未配置 Go_Visit（串门）动画，无法播放被串门"), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					list = ((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).RoomPerformanceList;
					predicate = <>c.<>9__28_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list;
						num = 18;
						break;
					}
					goto IL_050c;
				case 10:
					text4 = text2.Substring(ExprUtility.Add((num2), (1))).Trim();
					text2 = text2.Substring(0, num2);
					if (!StoryEntryDemoPanel.TryParseLobbyMoment((string)(text4), out moment))
					{
						num = 17;
						break;
					}
					goto IL_0236;
				case 23:
					num = ((!StoryEntryDemoPanel.TryParseDormRoute((string)(text2), out eDormRoute, out errMsg)) ? 1 : 11);
					break;
				case 14:
					errMsg = ZString.Concat((string)("房主获取失败："), (string)(text));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					{
						input = dormStoryInput;
						errMsg = string.Empty;
						return (byte)(1) != 0;
					}
					IL_04ee:
					obj = text3;
					num = 22;
					break;
					IL_0392:
					num = 4;
					break;
					IL_050c:
					match = predicate;
					list2 = list;
					num = 9;
					break;
					IL_0236:
					num = 23;
					break;
				}
			}
		}

		private static bool TryParseDormRoute(string text, out EDormRoute route, out string errMsg)
		{
			int num = 3;
			string text2 = default;
			object obj = default;
			EDormRoute eDormRoute = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					text2 = (string)obj;
					num = (string.IsNullOrEmpty(text2) ? 0 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					route = (EDormRoute)2;
					errMsg = string.Empty;
					obj = text?.Trim();
					num = 2;
					break;
				case 1:
				{
					IEnumerator enumerator = Enum.GetValues(typeof(EDormRoute)).GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c8:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00a4;
									}
									num = 1;
									continue;
								case 3:
									if (string.Equals(eDormRoute.ToString(), text2, (StringComparison)5))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									route = eDormRoute;
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								default:
									eDormRoute = (EDormRoute)enumerator.Current;
									if (eDormRoute != EDormRoute.None)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00c8;
								continue;
								end_IL_00a4:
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
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
					switch (0)
					{
					default:
						errMsg = ZString.Format((string)("入场路径无效：\"{0}\"，可选 Live / AShow / ALobbyShow / AVisit / BShow / Empty"), (string)(text2));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				}
			}
		}

		private void PlayGenericStory(int storyID)
		{
			StoryComponent storyComponent = default;
						goto __obf_state_200_default;
			__obf_state_200_3:
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent != null)
				{
					goto __obf_state_200_1;
				}
				return;
			__obf_state_200_0:
				Log.LogWarning((string)("[StoryEntryDemoPanel] 当前 storyID {0} 暂不支持 Params，已忽略"), (storyID));
				goto IL_0026;
			__obf_state_200_default:
				if (!string.IsNullOrWhiteSpace(((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField_1)).text))
				{
					goto __obf_state_200_0;
				}
				goto IL_0026;
			__obf_state_200_1:
				{
					int[] array = ((StoryEntryDemoPanel)(this)).GetCharacterIDs();
					((StoryComponent)(storyComponent)).SetCharacterSlots((array));
					((StoryComponent)(storyComponent)).PreloadCharacterSlots = (List<CharacterTeamSlot>)(((StoryComponent)(storyComponent)).CharacterSlots);
					((ETTask)(((StoryEntryDemoPanel)(this)).PreloadStoryAndStart((storyID)))).Coroutine();
					((StoryEntryDemoPanel)(this)).FinishAndClose();
					return;
				}
			IL_0026:
				goto __obf_state_200_3;


		}

		private unsafe void FinishAndClose()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_StoryBegin
			{
				StoryID = ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref storyIDPrefs)))->Value
			}));
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private bool TryGetDropdownCharacter(int slotIdx, out CCharacter cfg, out string errorMsg)
		{
			TMP_Dropdown tMP_Dropdown = default;
			StoryEntryCharacterSlotOption storyEntryCharacterSlotOption = default;
			int num2 = default;
						goto __obf_state_201_default;
			__obf_state_201_14:
				tMP_Dropdown = dropdownList[slotIdx];
				if (!(UnityEngine.Object)(tMP_Dropdown) == (UnityEngine.Object)(null))
				{
					goto __obf_state_201_2;
				}
				goto IL_010a;
			__obf_state_201_11:
				errorMsg = ZString.Format((string)("dropdown[{0}] 不存在"), (slotIdx));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_201_default:
				cfg = null;
				errorMsg = string.Empty;
				if (slotIdx >= 0)
				{
					goto __obf_state_201_5;
				}
				goto IL_004a;
			__obf_state_201_2:
				if (((TMP_Dropdown)(tMP_Dropdown)).options.Count == 0)
				{
					goto IL_010a;
				}
				goto __obf_state_201_12;
			__obf_state_201_3:
				storyEntryCharacterSlotOption = ((TMP_Dropdown)(tMP_Dropdown)).options[num2] as StoryEntryCharacterSlotOption;
				if (storyEntryCharacterSlotOption != null)
				{
					goto __obf_state_201_6;
				}
				goto IL_01e6;
			__obf_state_201_1:
				if (num2 >= ((TMP_Dropdown)(tMP_Dropdown)).options.Count)
				{
					goto IL_0075;
				}
				goto __obf_state_201_3;
			__obf_state_201_8:
				errorMsg = ZString.Format((string)("dropdown[{0}].value={1} 越界（options.Count={2}）"), (slotIdx), (num2), (((TMP_Dropdown)(tMP_Dropdown)).options.Count));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_201_7:
				if (dropdownList.Count > slotIdx)
				{
					goto __obf_state_201_14;
				}
				goto IL_004a;
			__obf_state_201_10:
				errorMsg = ZString.Format((string)("dropdown[{0}] 选项为空"), (slotIdx));
				return (byte)(0) != 0;
			__obf_state_201_13:
				if (((CCharacter)(storyEntryCharacterSlotOption.cfg)).IpId != global::cfg.ip_character.IPCharacterEnum.None)
				{
					goto __obf_state_201_0;
				}
				goto IL_01e6;
			__obf_state_201_4:
				errorMsg = ZString.Format((string)("dropdown[{0}] 未选择有效角色或角色无 IpId"), (slotIdx));
				return (byte)(0) != 0;
			__obf_state_201_5:
				if (dropdownList != null)
				{
					goto __obf_state_201_7;
				}
				goto IL_004a;
			__obf_state_201_6:
				if (storyEntryCharacterSlotOption.cfg != null)
				{
					goto __obf_state_201_13;
				}
				goto IL_01e6;
			__obf_state_201_12:
				num2 = ((TMP_Dropdown)(tMP_Dropdown)).value;
				if (num2 >= 0)
				{
					goto __obf_state_201_1;
				}
				goto IL_0075;
			__obf_state_201_0:
				{
					cfg = storyEntryCharacterSlotOption.cfg;
					return (byte)(1) != 0;
				}
			IL_01e6:
				goto __obf_state_201_4;
			IL_010a:
				goto __obf_state_201_10;
			IL_0075:
				goto __obf_state_201_8;
			IL_004a:
				goto __obf_state_201_11;


		}

		private void EnterStory(int storyID)
		{
			int num = 1;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					break;
				case 0:
				{
					int[] array = ((StoryEntryDemoPanel)(this)).GetCharacterIDs();
					((StoryComponent)(storyComponent)).SetCharacterSlots((array));
					((ETTask)(((StoryEntryDemoPanel)(this)).PreloadStoryAndStart((storyID)))).Coroutine();
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PreloadStoryAndStart>d__34))]
		private unsafe ETTask PreloadStoryAndStart(int storyID)
		{
			<PreloadStoryAndStart>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyID = storyID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOnBtn10100101ClickAction()
		{
			((StoryEntryDemoPanel)(this)).EnterStory((10100101));
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventOnBtn10100201ClickAction()
		{
			((StoryEntryDemoPanel)(this)).EnterStory((1438185874 ^ 0x5522E47B));
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventOnBtn10100301ClickAction()
		{
			((StoryEntryDemoPanel)(this)).EnterStory((10100301));
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventClearPhoneDataAction()
		{
			((ETTask)(PhoneOpenHelper.ClosePhoneAndDestroyAsync())).Coroutine();
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((267385467));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
			TraceRt.ViewExit();
		}

		protected override void OnEventOpenCharInfoPanelAction()
		{
			((GameObject)(((UnityEngine.Component)(((StoryEntryDemoPanelBase)(this)).u_ComCharacterInfoPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		protected override void OnEventCloseCharInfoPanelAction()
		{
			((GameObject)(((UnityEngine.Component)(((StoryEntryDemoPanelBase)(this)).u_ComCharacterInfoPanelRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void InitializeCharacterInfo()
		{
			((StoryEntryDemoPanel)(this)).InitStateDropdowns();
			((StoryEntryDemoPanel)(this)).InitCharacterInputFields();
			((StoryEntryDemoPanel)(this)).InitOtherInputFields();
		}

		private void InitStateDropdowns()
		{
			((StoryEntryDemoPanel)(this)).InitStateDropdown((TMP_Dropdown)(((StoryEntryDemoPanelBase)(this)).u_ComDropdown_1stateTMP_Dropdown), (ExprUtility.Multiply((-1691519837), (0))));
			((StoryEntryDemoPanel)(this)).InitStateDropdown((TMP_Dropdown)(((StoryEntryDemoPanelBase)(this)).u_ComDropdown_2stateTMP_Dropdown), (1));
			((StoryEntryDemoPanel)(this)).InitStateDropdown((TMP_Dropdown)(((StoryEntryDemoPanelBase)(this)).u_ComDropdown_3stateTMP_Dropdown), (2));
			((StoryEntryDemoPanel)(this)).InitStateDropdown((TMP_Dropdown)(((StoryEntryDemoPanelBase)(this)).u_ComDropdown_4stateTMP_Dropdown), (3));
		}

		private void InitStateDropdown(TMP_Dropdown dropdown, int index)
		{
			switch (0)
			{
			}
			((TMP_Dropdown)(dropdown)).options.Clear();
			IEnumerator enumerator = Enum.GetValues(typeof(cfg.Cultivation.EFormInTeam)).GetEnumerator();
			try
			{
				while (true)
				{
					IL_00ac:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0058;
							}
							num = 1;
							continue;
						}
						cfg.Cultivation.EFormInTeam eFormInTeam = (cfg.Cultivation.EFormInTeam)enumerator.Current;
						((TMP_Dropdown)(dropdown)).options.Add(new TMP_Dropdown.OptionData(((cfg.Cultivation.EFormInTeam)((int)eFormInTeam)).ToLabelString()));
						goto IL_00ac;
						continue;
						end_IL_0058:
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
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
					break;
				}
			}
			switch (0)
			{
			}
			((TMP_Dropdown)(dropdown)).value = (0);
			((TMP_Dropdown)(dropdown)).RefreshShownValue();
			((UnityEventBase)(((TMP_Dropdown)(dropdown)).onValueChanged)).RemoveAllListeners();
			((UnityEvent<int>)(((TMP_Dropdown)(dropdown)).onValueChanged)).AddListener((UnityAction<int>)((UnityAction<int>)((int val) =>
			{
				int num2 = 2;
				cfg.Cultivation.EFormInTeam eFormInTeam2 = default;
				LocalStorageComponent localStorageComponent = default;
				while (true)
				{
					switch (num2)
					{
					default:
					{
						eFormInTeam2 = (cfg.Cultivation.EFormInTeam)val;
						LocalStorageComponent localStorageComponent2 = StoryEntryDemoPanel.GetLocalStorage();
						if (localStorageComponent2 == null)
						{
							localStorageComponent = localStorageComponent2;
							num2 = 0;
						}
						else
						{
							localStorageComponent = localStorageComponent2;
							num2 = 1;
						}
						break;
					}
					case 0:
						return;
					case 1:
						((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)($"Dropdown_{index}_State"), ((int)eFormInTeam2), (string)("default"));
						return;
					}
				}
			})));
		}

		private void InitCharacterInputFields()
		{
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1PressureTMP_InputField), (string)("Slot1_Pressure"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation1TMP_InputField), (string)("Slot1_RelationTo_Leader"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation2TMP_InputField), (string)("Slot1_RelationTo_Slot2"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation3TMP_InputField), (string)("Slot1_RelationTo_Slot3"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation4TMP_InputField), (string)("Slot1_RelationTo_Slot4"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_1stateTMP_InputField), (string)("Slot1_State"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2PressureTMP_InputField), (string)("Slot2_Pressure"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation1TMP_InputField), (string)("Slot2_RelationTo_Leader"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation2TMP_InputField), (string)("Slot2_RelationTo_Slot1"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation3TMP_InputField), (string)("Slot2_RelationTo_Slot3"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation4TMP_InputField), (string)("Slot2_RelationTo_Slot4"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_2stateTMP_InputField), (string)("Slot2_State"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3PressureTMP_InputField), (string)("Slot3_Pressure"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation1TMP_InputField), (string)("Slot3_RelationTo_Leader"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation2TMP_InputField), (string)("Slot3_RelationTo_Slot1"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation3TMP_InputField), (string)("Slot3_RelationTo_Slot2"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation4TMP_InputField), (string)("Slot3_RelationTo_Slot4"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_3stateTMP_InputField), (string)("Slot3_State"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4PressureTMP_InputField), (string)("Slot4_Pressure"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation1TMP_InputField), (string)("Slot4_RelationTo_Leader"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation2TMP_InputField), (string)("Slot4_RelationTo_Slot1"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation3TMP_InputField), (string)("Slot4_RelationTo_Slot2"));
			((StoryEntryDemoPanel)(this)).InitIntInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation4TMP_InputField), (string)("Slot4_RelationTo_Slot3"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComInput_4stateTMP_InputField), (string)("Slot4_State"));
		}

		private void InitIntInputField(TMP_InputField inputField, string prefsKey)
		{
			<>c__DisplayClass45_0 obj = default;
			LocalStorageComponent localStorageComponent = default;
						goto __obf_state_202_default;
			__obf_state_202_default:
				obj = new <>c__DisplayClass45_0();
				obj.prefsKey = prefsKey;
				localStorageComponent = StoryEntryDemoPanel.GetLocalStorage();
				if (localStorageComponent != null)
				{
					goto __obf_state_202_1;
				}
				goto IL_00a2;
			__obf_state_202_3:
				((TMP_InputField)(inputField)).text = (string)(((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(obj.prefsKey), (ExprUtility.Multiply((-1691519837), (0)))).ToString());
				goto IL_00a2;
			__obf_state_202_1:
				if (((LocalStorageComponent)(localStorageComponent)).HasGlobalPref((string)(obj.prefsKey)))
				{
					goto __obf_state_202_3;
				}
				goto IL_00a2;
			__obf_state_202_0:
				{
					((UnityEvent<string>)(((TMP_InputField)(inputField)).onEndEdit)).AddListener((UnityAction<string>)(new UnityAction<string>(obj.<InitIntInputField>b__0)));
					return;
				}
			IL_00a2:
				goto __obf_state_202_0;


		}

		private void InitStringInputField(TMP_InputField inputField, string prefsKey)
		{
			int num = 3;
			string text = default;
			object obj4 = default;
			LocalStorageComponent localStorageComponent = default;
			<>c__DisplayClass46_0 obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				switch (num)
				{
				case 2:
					text = (string)obj4;
					if (!string.IsNullOrEmpty(text))
					{
						num = 4;
						continue;
					}
					goto IL_0087;
				case 0:
					obj3 = ((LocalStorageComponent)(localStorageComponent)).GetStringGlobalPref((string)(obj.prefsKey), (string)(""));
					goto IL_00c6;
				case 4:
					((TMP_InputField)(inputField)).text = (string)(text);
					goto IL_0087;
				case 1:
					obj5 = obj2;
					if (obj5 == null)
					{
						obj4 = obj5;
						num = 7;
						continue;
					}
					goto IL_00e0;
				case 5:
					obj3 = null;
					goto IL_00c6;
				case 7:
					obj5 = string.Empty;
					goto IL_00e0;
				case 6:
					{
						((UnityEvent<string>)(((TMP_InputField)(inputField)).onEndEdit)).AddListener((UnityAction<string>)(new UnityAction<string>(obj.<InitStringInputField>b__0)));
						return;
					}
					IL_00c6:
					obj2 = obj3;
					num = 1;
					continue;
					IL_0087:
					num = 6;
					continue;
					IL_00e0:
					obj4 = obj5;
					num = 2;
					continue;
				}
				obj = new <>c__DisplayClass46_0();
				obj.prefsKey = prefsKey;
				LocalStorageComponent localStorageComponent2 = StoryEntryDemoPanel.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 5;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
			}
		}

		private void InitOtherInputFields()
		{
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComCompeteResultTMPTMP_InputField), (string)("IndexDialogue_CompeteResult"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComCompeteCharTMPTMP_InputField), (string)("IndexDialogue_CompeteChar"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComScheduleIDTMPTMP_InputField), (string)("IndexDialogue_ScheduleID"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComWeatherIDTMP_InputField), (string)("IndexDialogue_Weather"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComAssistCardIdTMPTMP_InputField), (string)("IndexDialogue_AssistCardId"));
			((StoryEntryDemoPanel)(this)).InitStringInputField((TMP_InputField)(((StoryEntryDemoPanelBase)(this)).u_ComRandomChoicesTMP_InputField), (string)("IndexDialogue_RandomChoices"));
			((StoryEntryDemoPanel)(this)).InitScheduleStageDropdown();
		}

		private void InitScheduleStageDropdown()
		{
			switch (0)
			{
			}
			TMP_Dropdown tMP_Dropdown = ((StoryEntryDemoPanelBase)(this)).u_ComDropdown_ScheduleStageTMP_Dropdown;
			((TMP_Dropdown)(tMP_Dropdown)).options.Clear();
			Array enumValues = Enum.GetValues(typeof(cfg.Cultivation.EScheduleStageType));
			IEnumerator enumerator = enumValues.GetEnumerator();
			int num;
			try
			{
				while (true)
				{
					IL_0084:
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0069;
							}
							num = 0;
							continue;
						}
						cfg.Cultivation.EScheduleStageType eScheduleStageType = (cfg.Cultivation.EScheduleStageType)enumerator.Current;
						((TMP_Dropdown)(tMP_Dropdown)).options.Add(new TMP_Dropdown.OptionData(((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)).ToLabelString()));
						goto IL_0084;
						continue;
						end_IL_0069:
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
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
					break;
				}
			}
			num = 4;
			int num3 = default;
			int num4 = default;
			LocalStorageComponent localStorageComponent2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 3:
					num3 = num4;
					if (num3 != -1)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num5 = -1;
					goto IL_01c2;
				case 0:
					num5 = ((LocalStorageComponent)(localStorageComponent2)).GetIntGlobalPref((string)("IndexDialogue_ScheduleStage"), (-1));
					goto IL_01c2;
				default:
				{
					((TMP_Dropdown)(tMP_Dropdown)).value = (ExprUtility.Multiply((-1691519837), (0)));
					((TMP_Dropdown)(tMP_Dropdown)).RefreshShownValue();
					LocalStorageComponent localStorageComponent = StoryEntryDemoPanel.GetLocalStorage();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 1;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 0;
					}
					continue;
				}
				case 2:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						enumerator = enumValues.GetEnumerator();
						try
						{
							while (true)
							{
								IL_028c:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										num = (((cfg.Cultivation.EScheduleStageType)enumerator.Current == (cfg.Cultivation.EScheduleStageType)num3) ? 0 : 3);
										continue;
									case 0:
										((TMP_Dropdown)(tMP_Dropdown)).value = (num2);
										((TMP_Dropdown)(tMP_Dropdown)).RefreshShownValue();
										goto end_IL_01fb;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01fb;
									case 3:
										break;
									}
									num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_028c;
									continue;
									end_IL_01fb:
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
								if (enumerator is IDisposable disposable2)
								{
									disposable2.Dispose();
								}
								break;
							}
						}
						break;
					}
					IL_01c2:
					num4 = num5;
					num = 3;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			((UnityEventBase)(((TMP_Dropdown)(tMP_Dropdown)).onValueChanged)).RemoveAllListeners();
			((UnityEvent<int>)(((TMP_Dropdown)(tMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)((UnityAction<int>)((int val) =>
			{
				int num6 = 2;
				cfg.Cultivation.EScheduleStageType eScheduleStageType2 = default;
				LocalStorageComponent localStorageComponent3 = default;
				while (true)
				{
					switch (num6)
					{
					case 4:
					{
						eScheduleStageType2 = (cfg.Cultivation.EScheduleStageType)enumValues.GetValue(val);
						LocalStorageComponent localStorageComponent4 = StoryEntryDemoPanel.GetLocalStorage();
						if (localStorageComponent4 == null)
						{
							localStorageComponent3 = localStorageComponent4;
							num6 = 0;
						}
						else
						{
							localStorageComponent3 = localStorageComponent4;
							num6 = 3;
						}
						break;
					}
					case 0:
						return;
					case 3:
						((LocalStorageComponent)(localStorageComponent3)).SetIntGlobalPref((string)("IndexDialogue_ScheduleStage"), ((int)eScheduleStageType2), (string)("default"));
						return;
					default:
						if (val < ExprUtility.Multiply((-1691519837), (0)))
						{
							return;
						}
						num6 = 1;
						break;
					case 1:
						if (val >= enumValues.Length)
						{
							return;
						}
						num6 = 4;
						break;
					}
				}
			})));
		}
	}
}
