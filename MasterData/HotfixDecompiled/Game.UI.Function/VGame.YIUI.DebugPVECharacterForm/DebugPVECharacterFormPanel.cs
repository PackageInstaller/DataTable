namespace VGame.YIUI.DebugPVECharacterForm
{
	[PanelEvent]
	public sealed class DebugPVECharacterFormPanel : DebugPVECharacterFormPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnConfirmAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DebugPVECharacterFormPanel <>4__this;

			private List<string> <commands>5__2;

			private Scene <scene>5__3;

			private object <>u__1;

			private object <>7__wrap3;

			private int <>7__wrap4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugPVECharacterFormPanel debugPVECharacterFormPanel = <>4__this;
				try
				{
					object obj2 = default;
					int num4 = default;
					int num3 = default;
					TMP_Dropdown tMP_Dropdown = default;
					ETTask eTTask = default;
					int num2;
					switch (num)
					{
					case 0:
						num2 = 9;
						goto IL_0037;
					default:
						num2 = 0;
						goto IL_0037;
					case 1:
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_047d;
									}
									num2 = 1;
									break;
								case 0:
								{
									List<string>.Enumerator enumerator = <commands>5__2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_04df:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_049c;
												}
												string current = enumerator.Current;
												((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke((new Evt_SR_SendGMCmd
												{
													Command = current
												}));
												goto IL_04df;
												continue;
												end_IL_049c:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													goto IL_0524;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0524:
											num2 = 1;
										}
									}
									num2 = 3;
									break;
								}
								}
								break;
								IL_047d:
								num2 = 0;
							}
							ETTask<bool> eTTask3 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
									return;
								case 1:
									eTTask3 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_05b2;
								default:
									eTTask3 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(debugPVECharacterFormPanel._cultivationComp)).NetworkComp())).RequestCultivateInfo())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask3)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_05b2;
								case 0:
									{
										((ETTask<bool>)(eTTask3)).GetResult();
										break;
									}
									IL_05b2:
									num2 = 0;
									continue;
								}
								break;
							}
						}
						catch (object obj)
						{
							obj2 = 0 switch
							{
								_ => <>7__wrap3 = obj, 
							};
						}
						break;
					case 2:
						break;
						IL_0037:
						while (true)
						{
							switch (num2)
							{
							case 14:
							{
								cfg.Cultivation.EFormInTeam eFormInTeam = DebugPVECharacterFormPanel.OptionToForm((num4));
								string item = ZString.Format((string)("gm:CultivateSetCharacterFormByShowPos({0},{1})"), (num3), ((int)eFormInTeam));
								<commands>5__2.Add(item);
								goto IL_0108;
							}
							case 3:
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0421;
							case 15:
								tMP_Dropdown = debugPVECharacterFormPanel._dropdowns[num3];
								if (!(UnityEngine.Object)(tMP_Dropdown) == (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0108;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0150;
							case 11:
								num2 = ((<commands>5__2.Count != 0) ? 2 : 8);
								continue;
							case 6:
								((BasePanel)(debugPVECharacterFormPanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
								goto end_IL_0037;
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								num2 = ((num3 < ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 11);
								continue;
							case 8:
								((BasePanel)(debugPVECharacterFormPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
								goto end_IL_0037;
							default:
								num2 = ((debugPVECharacterFormPanel._cultivationComp == null) ? 13 : 7);
								continue;
							case 16:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = <scene>5__3;
								Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
								{
									PanelName = "ColorOverlayPanel",
									p1 = Color.black,
									p2 = -950000248,
									p3 = -300083321
								};
								TraceRt.ViewEnter((377838530));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0150;
							}
							case 7:
								<commands>5__2 = new List<string>(ExprUtility.Add((2018297415), (-2018297411)));
								num3 = 0;
								goto IL_0421;
							case 2:
								<scene>5__3 = YIUIComponent.ClientScene;
								num2 = ((<scene>5__3 == null) ? 6 : 16);
								continue;
							case 4:
								num4 = ((TMP_Dropdown)(tMP_Dropdown)).value;
								if (num4 != 0)
								{
									num2 = 14;
									continue;
								}
								goto IL_0108;
							case 12:
								((ETTask)(eTTask)).GetResult();
								<>7__wrap3 = null;
								<>7__wrap4 = 0;
								break;
							case 13:
								((BasePanel)(debugPVECharacterFormPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
								goto end_IL_0037;
							case 1:
								{
									if (debugPVECharacterFormPanel._slotHasCharacter[num3])
									{
										num2 = 15;
										continue;
									}
									goto IL_0108;
								}
								IL_0421:
								num2 = 5;
								continue;
								IL_0150:
								num2 = 12;
								continue;
								IL_0108:
								num2 = 3;
								continue;
							}
							goto case 1;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
					}
					try
					{
						num2 = 3;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((num == 2) ? 4 : 1);
								continue;
							case 0:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_06ae;
							case 1:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene2 = <scene>5__3;
								Evt_HideColorOverlay evt_HideColorOverlay = new Evt_HideColorOverlay
								{
									FadeOut = -300083321,
									WithoutTween = ((byte)(0) != 0)
								};
								TraceRt.ViewEnter((118234711));
								ETTask eTTask4 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_HideColorOverlay));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask4)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_06ae;
							}
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_06ae:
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
						default:
						{
							Exception ex2 = ex;
							Log.Warning((string)(ZString.Format((string)("[DebugPVECharacterForm] 隐藏黑屏失败: {0}"), (string)(ex2.Message))));
							break;
						}
						}
					}
					num2 = 0;
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((BasePanel)(debugPVECharacterFormPanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							obj2 = <>7__wrap3;
							if (obj2 != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_08a8;
						case 4:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_08a8;
						case 3:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 1;
							}
							else
							{
								source = obj3;
								num2 = 4;
							}
							continue;
						}
						case 1:
							throw obj2;
						case 2:
							{
								<>7__wrap3 = null;
								break;
							}
							IL_08a8:
							num2 = 2;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<commands>5__2 = null;
					<scene>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<commands>5__2 = null;
				<scene>5__3 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DebugPVECharacterFormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugPVECharacterFormPanel debugPVECharacterFormPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 11);
					int num3 = default;
					ETTask<bool> eTTask = default;
					Scene clientScene = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num3 = 0;
							goto IL_022d;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c4;
						case 9:
							flag = (byte)(1) != 0;
							break;
						case 4:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(debugPVECharacterFormPanel._cultivationComp)).NetworkComp())).RequestCultivateInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02c4;
						case 12:
						{
							CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(debugPVECharacterFormPanel._cultivationComp)).ScriptComp())).GetCharacterByPosition((num3));
							debugPVECharacterFormPanel._slotHasCharacter[num3] = cultivationCharacterData != null;
							((DebugPVECharacterFormPanel)(debugPVECharacterFormPanel)).FillRow((num3), (CultivationCharacterData)(cultivationCharacterData));
							num3 += 1;
							goto IL_022d;
						}
						case 3:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_0168;
						case 6:
							if (((CultivationComponent)(debugPVECharacterFormPanel._cultivationComp)).ScriptComp().Characters.Count != 0)
							{
								goto IL_0168;
							}
							goto IL_019b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							clientScene = YIUIComponent.ClientScene;
							num2 = ((clientScene != null) ? 10 : 2);
							continue;
						case 10:
							debugPVECharacterFormPanel._cultivationComp = ((Entity)(clientScene)).CultivationComp();
							num2 = ((debugPVECharacterFormPanel._cultivationComp != null) ? 13 : 9);
							continue;
						case 13:
							if (((CultivationComponent)(debugPVECharacterFormPanel._cultivationComp)).ScriptComp().Characters != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_019b;
						case 2:
							flag = (byte)(1) != 0;
							break;
						case 5:
							num2 = ((num3 < 4) ? 12 : 1);
							continue;
						case 1:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_022d:
							num2 = 5;
							continue;
							IL_02c4:
							num2 = 3;
							continue;
							IL_019b:
							num2 = 4;
							continue;
							IL_0168:
							num2 = 8;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int MaxSlots = 4;

		private const int OptKeep = 0;

		private const int OptInTeam = 1;

		private const int OptOutside = 2;

		private const int OptExit = 3;

		private const float kFadeIn = 0.15f;

		private const float kFadeOut = 0.2f;

		private CultivationComponent _cultivationComp;

		private TextMeshProUGUI[] _nameTexts;

		private TextMeshProUGUI[] _curStatusTexts;

		private TMP_Dropdown[] _dropdowns;

		private bool[] _slotHasCharacter;

		protected override void Initialize()
		{
			TextMeshProUGUI[] array = new TextMeshProUGUI[4];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot1NameTextMeshProUGUI;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot2NameTextMeshProUGUI;
			array[2] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot3NameTextMeshProUGUI;
			array[3] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot4NameTextMeshProUGUI;
			_nameTexts = array;
			TextMeshProUGUI[] array2 = new TextMeshProUGUI[4];
			array2[0] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot1CurrentStatusTextMeshProUGUI;
			array2[ExprUtility.Xor((-2097817526), (-2097817525))] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot2CurrentStatusTextMeshProUGUI;
			array2[2] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot3CurrentStatusTextMeshProUGUI;
			array2[3] = ((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot4CurrentStatusTextMeshProUGUI;
			_curStatusTexts = array2;
			TMP_Dropdown[] array3 = new TMP_Dropdown[4];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot1FormTMP_Dropdown;
			array3[1] = ((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot2FormTMP_Dropdown;
			array3[2] = ((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot3FormTMP_Dropdown;
			array3[3] = ((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot4FormTMP_Dropdown;
			_dropdowns = array3;
			_slotHasCharacter = new bool[4];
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

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventU_ComButton_CloseUIButtonAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnEventU_ComButton_ConfirmUIButtonAction()
		{
			((ETTask)(((DebugPVECharacterFormPanel)(this)).OnConfirmAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnConfirmAsync>d__20))]
		private unsafe ETTask OnConfirmAsync()
		{
			<OnConfirmAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FillRow(int slotIndex, CultivationCharacterData ch)
		{
			int num = 9;
			TMP_Dropdown tMP_Dropdown = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((TMP_Text)(_curStatusTexts[slotIndex])).text = (string)(((cfg.Cultivation.EFormInTeam)((int)ch.FormInTeam)).ToLabelString());
					return;
				case 6:
					((TMP_Text)(_curStatusTexts[slotIndex])).text = (string)("—");
					return;
				case 1:
					if ((UnityEngine.Object)(_nameTexts[slotIndex]) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0094;
				default:
					tMP_Dropdown = _dropdowns[slotIndex];
					if ((UnityEngine.Object)(tMP_Dropdown) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_009f;
				case 3:
					((TMP_Text)(_nameTexts[slotIndex])).text = (string)(ch.Name);
					goto IL_0094;
				case 2:
					if ((UnityEngine.Object)(_nameTexts[slotIndex]) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00ce;
				case 7:
					if ((UnityEngine.Object)(_curStatusTexts[slotIndex]) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((TMP_Text)(_nameTexts[slotIndex])).text = (string)("空");
					goto IL_00ce;
				case 0:
					if ((UnityEngine.Object)(_curStatusTexts[slotIndex]) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 8:
					{
						DebugPVECharacterFormPanel.BuildDropdownOptions((TMP_Dropdown)(tMP_Dropdown));
						((TMP_Dropdown)(tMP_Dropdown)).value = (0);
						((Selectable)(tMP_Dropdown)).interactable = (((ch != null) ? ((byte)1) : ((byte)0))) != 0;
						((TMP_Dropdown)(tMP_Dropdown)).RefreshShownValue();
						goto IL_009f;
					}
					IL_0094:
					num = 0;
					break;
					IL_00ce:
					num = 7;
					break;
					IL_009f:
					num = ((ch == null) ? 2 : 1);
					break;
				}
			}
		}

		private static void BuildDropdownOptions(TMP_Dropdown dd)
		{
			((TMP_Dropdown)(dd)).ClearOptions();
			((TMP_Dropdown)(dd)).AddOptions((List<TMP_Dropdown.OptionData>)(new List<TMP_Dropdown.OptionData>
			{
				new TMP_Dropdown.OptionData("保持不变"),
				new TMP_Dropdown.OptionData("入队"),
				new TMP_Dropdown.OptionData("外出"),
				new TMP_Dropdown.OptionData("离队")
			}));
		}

		private static cfg.Cultivation.EFormInTeam OptionToForm(int opt)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EFormInTeam)2;
				case 2:
					return (cfg.Cultivation.EFormInTeam)ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					return (cfg.Cultivation.EFormInTeam)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (cfg.Cultivation.EFormInTeam)(0);
				}
				num = ExprUtility.Subtract((opt), (1)) switch
				{
					0 => 3, 
					1 => 2, 
					2 => 0, 
					_ => 1, 
				};
			}
		}
	}
}
