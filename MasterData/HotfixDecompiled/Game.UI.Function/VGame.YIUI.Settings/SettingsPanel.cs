namespace VGame.YIUI.Settings
{
	[PanelEvent]
	public sealed class SettingsPanel : SettingsPanelBase, IYIUIOpen<ESettingsPanelViewEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SettingsPanel <>4__this;

			public ESettingsPanelViewEnum p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SettingsPanel settingsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							((UIDataValueBase<int>)(((SettingsPanelBase)(settingsPanel)).u_DataTabIndex)).SetValue(((int)p1), (((byte)(1))) != 0, (((byte)(1))) != 0);
							((SettingsPanel)(settingsPanel)).RefreshWarningTips();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008f:
							num2 = 1;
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
		private struct <TabIndexValueChanged>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public SettingsPanel <>4__this;

			public int newIndex;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SettingsPanel settingsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<BaseView> awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							((SettingsPanel)(settingsPanel)).UpdateTabVisual((newIndex));
							((SettingsPanel)(settingsPanel)).RefreshWarningTips();
							ESettingsPanelViewEnum eSettingsPanelViewEnum = (ESettingsPanelViewEnum)newIndex;
							awaiter = ((ETTask<BaseView>)(((BasePanel)(settingsPanel)).OpenViewAsync<int>((string)(eSettingsPanelViewEnum.ToString()), (settingsPanel.platformType)))).GetAwaiter();
							if (!((ETTask<BaseView>)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011f;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							awaiter = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 2:
							{
								BaseView view = ((ETTask<BaseView>)(awaiter)).GetResult();
								settingsPanel.view = view;
								break;
							}
							IL_011f:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private BaseView view;

		private static readonly int AnimHashNormal = Animator.StringToHash((string)("Normal"));

		private static readonly int AnimHashSelected = Animator.StringToHash((string)("Selected"));

		private int platformType;

		private readonly List<PerformanceType> warningCheckTypes = new List<PerformanceType>();

		protected override void Initialize()
		{
			int num = 0;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					continue;
				}
				case 3:
					return;
				case 1:
					return;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_GraphicsQualityChanged>)(new Action<Evt_UI_GraphicsQualityChanged>(OnGraphicsQualityChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				platformType = ((SettingsPanel)(this)).GetPlatformType();
				((SettingsPanel)(this)).CollectWarningCheckTypes();
				((UIDataValueBase<int>)(((SettingsPanelBase)(this)).u_DataTabIndex)).AddValueChangeAction((Action<int, int>)(new Action<int, int>(TabIndexValueChanged)));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 4;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					continue;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegister((Action<Evt_UI_GraphicsQualityChanged>)(new Action<Evt_UI_GraphicsQualityChanged>(OnGraphicsQualityChanged)));
					return;
				}
				((UIDataValueBase<int>)(((SettingsPanelBase)(this)).u_DataTabIndex)).RemoveValueChangeAction((Action<int, int>)(new Action<int, int>(TabIndexValueChanged)));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 0;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		protected override void OnClose()
		{
			((SettingsPanel)(this)).ReleaseAllViewPooledItems();
		}

		private void ReleaseAllViewPooledItems()
		{
			((SettingsPanel)(this)).ReleaseViewPooledItems((ESettingsPanelViewEnum)(1));
			((SettingsPanel)(this)).ReleaseViewPooledItems((ESettingsPanelViewEnum)(2));
			((SettingsPanel)(this)).ReleaseViewPooledItems((ESettingsPanelViewEnum)(3));
			((SettingsPanel)(this)).ReleaseViewPooledItems((ESettingsPanelViewEnum)(4));
		}

		private void ReleaseViewPooledItems(ESettingsPanelViewEnum viewEnum)
		{
			int num = 2;
			(bool, BaseView) tuple = default;
			ISettingsView settingsView = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					ISettingsView obj = tuple.Item2 as ISettingsView;
					if (obj == null)
					{
						settingsView = obj;
						num = 0;
					}
					else
					{
						settingsView = obj;
						num = 1;
					}
					break;
				}
				default:
					tuple = ((BasePanel)(this)).ExistView((string)(viewEnum.ToString()));
					if (!tuple.Item1)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					return;
				case 1:
					((ISettingsView)(settingsView)).ReleasePooledItems();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(ESettingsPanelViewEnum p1)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnGraphicsQualityChanged(Evt_UI_GraphicsQualityChanged evt)
		{
			((SettingsPanel)(this)).RefreshWarningTips();
		}

		private void RefreshWarningTips()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = (((DeviceProfileManager)(DeviceProfileManager.Instance)).IsQualityAboveDevice((IReadOnlyList<PerformanceType>)(warningCheckTypes)) ? 1 : 0);
					goto IL_00a5;
				case 2:
					num = ((((UIDataValueBase<int>)(((SettingsPanelBase)(this)).u_DataTabIndex)).GetValue() == (1)) ? 3 : 4);
					continue;
				case 4:
					num3 = 0;
					goto IL_00a5;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((Item_WarningTips)(((SettingsPanelBase)(this)).u_UIWarningTips)).SetVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00a5:
					num2 = num3;
					num = 1;
					continue;
				}
				if (((SettingsPanelBase)(this)).u_UIWarningTips == null)
				{
					return;
				}
				num = 2;
			}
		}

		private void CollectWarningCheckTypes()
		{
			int num = 2;
			Tables tables2 = default;
			TbClientSetting tbClientSetting = default;
			Dictionary<string, CClientSetting> dictionary = default;
			object obj2 = default;
			CClientSetting value = default;
			PerformanceType performanceType = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_00c7;
				case 1:
				{
					TbClientSetting tbClientSetting2 = ((Tables)(tables2)).TbClientSetting;
					if (tbClientSetting2 == null)
					{
						tbClientSetting = tbClientSetting2;
						num = 4;
					}
					else
					{
						tbClientSetting = tbClientSetting2;
						num = 5;
					}
					break;
				}
				case 0:
					dictionary = (Dictionary<string, CClientSetting>)obj2;
					if (dictionary != null)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					obj = null;
					goto IL_00c7;
				default:
				{
					warningCheckTypes.Clear();
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 3;
					}
					else
					{
						tables2 = tables;
						num = 1;
					}
					break;
				}
				case 5:
					obj = ((TbClientSetting)(tbClientSetting)).DataMap;
					goto IL_00c7;
				case 6:
					{
						Dictionary<string, CClientSetting>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (((uint)((CClientSetting)(value)).PlatformType & (uint)platformType) != 0)
										{
											num = 1;
											continue;
										}
										break;
									case 6:
										if (!warningCheckTypes.Contains(performanceType))
										{
											num = 7;
											continue;
										}
										break;
									case 7:
										warningCheckTypes.Add(performanceType);
										break;
									case 5:
										if (((CClientSetting)(value)).MajorType == (EMajorType)(1))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((CClientSetting)(value)).OptionType == (EOptionType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 4;
											continue;
										}
										break;
									default:
										value = enumerator.Current.Value;
										if (value != null)
										{
											num = 5;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									case 1:
										performanceType = (PerformanceType)((CClientSetting)(value)).PerformanceType;
										if (performanceType != (PerformanceType)999)
										{
											num = 6;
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
					IL_00c7:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(9));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(9));
		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventClickBackBtnAction()
		{
		}

		private void UpdateTabVisual(int selectedEnumValue)
		{
			int num = 5;
			UIStateBinder uIStateBinder4 = default;
			UIStateBinder uIStateBinder9 = default;
			UIStateBinder uIStateBinder2 = default;
			int num3 = default;
			UIStateBinder uIStateBinder7 = default;
			UIStateBinder uIStateBinder12 = default;
			UIStateBinder uIStateBinder13 = default;
			int num8 = default;
			UIStateBinder uIStateBinder10 = default;
			int num7 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder5;
				int num4;
				UIStateBinder uIStateBinder8;
				int num6;
				UIStateBinder uIStateBinder6;
				int num5;
				UIStateBinder uIStateBinder15;
				int num9;
				switch (num)
				{
				case 7:
					uIStateBinder5 = uIStateBinder4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a8;
				case 9:
					uIStateBinder8 = uIStateBinder9;
					num6 = 1;
					goto IL_022f;
				case 12:
					uIStateBinder5 = uIStateBinder4;
					num4 = 1;
					goto IL_02a8;
				case 2:
				{
					((UIStateBinder)(uIStateBinder2)).ApplyState((num3));
					UIStateBinder uIStateBinder3 = ((SettingsPanelBase)(this)).u_ComSettingTabItem_OtherUIStateBinder;
					if (selectedEnumValue != 4)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 7;
					}
					else
					{
						uIStateBinder4 = uIStateBinder3;
						num = 12;
					}
					continue;
				}
				case 8:
					uIStateBinder6 = uIStateBinder7;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0256;
				case 6:
					uIStateBinder15 = uIStateBinder12;
					num9 = 1;
					goto IL_027f;
				case 10:
					uIStateBinder15 = uIStateBinder12;
					num9 = 0;
					goto IL_027f;
				case 0:
				{
					((UIStateBinder)(uIStateBinder13)).ApplyState((num8));
					UIStateBinder uIStateBinder14 = ((SettingsPanelBase)(this)).u_ComSettingTabItem_SoundUIStateBinder;
					if (selectedEnumValue != 2)
					{
						uIStateBinder7 = uIStateBinder14;
						num = 1;
					}
					else
					{
						uIStateBinder7 = uIStateBinder14;
						num = 8;
					}
					continue;
				}
				case 11:
				{
					((UIStateBinder)(uIStateBinder10)).ApplyState((num7));
					UIStateBinder uIStateBinder11 = ((SettingsPanelBase)(this)).u_ComSettingTabItem_PlayingUIStateBinder;
					if (selectedEnumValue != 3)
					{
						uIStateBinder12 = uIStateBinder11;
						num = 10;
					}
					else
					{
						uIStateBinder12 = uIStateBinder11;
						num = 6;
					}
					continue;
				}
				case 4:
					uIStateBinder8 = uIStateBinder9;
					num6 = 0;
					goto IL_022f;
				case 1:
					uIStateBinder6 = uIStateBinder7;
					num5 = 0;
					goto IL_0256;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_02a8:
					num2 = num4;
					uIStateBinder = uIStateBinder5;
					num = 3;
					continue;
					IL_022f:
					num8 = num6;
					uIStateBinder13 = uIStateBinder8;
					num = 0;
					continue;
					IL_027f:
					num3 = num9;
					uIStateBinder2 = uIStateBinder15;
					num = 2;
					continue;
					IL_0256:
					num7 = num5;
					uIStateBinder10 = uIStateBinder6;
					num = 11;
					continue;
				}
				((SettingsPanel)(this)).SetTabAnimatorState((Animator)(((SettingsPanelBase)(this)).u_ComSettingTabItem_PIictureAnimator), (((selectedEnumValue == (1)) ? ((byte)1) : ((byte)0))) != 0);
				((SettingsPanel)(this)).SetTabAnimatorState((Animator)(((SettingsPanelBase)(this)).u_ComSettingTabItem_SoundAnimator), (((selectedEnumValue == 2) ? ((byte)1) : ((byte)0))) != 0);
				((SettingsPanel)(this)).SetTabAnimatorState((Animator)(((SettingsPanelBase)(this)).u_ComSettingTabItem_PlayingAnimator), (((selectedEnumValue == 3) ? ((byte)1) : ((byte)0))) != 0);
				((SettingsPanel)(this)).SetTabAnimatorState((Animator)(((SettingsPanelBase)(this)).u_ComSettingTabItem_OtherAnimator), (((selectedEnumValue == ExprUtility.Add((2018297415), (-2018297411))) ? ((byte)1) : ((byte)0))) != 0);
				UIStateBinder uIStateBinder16 = ((SettingsPanelBase)(this)).u_ComSettingTabItem_PIictureUIStateBinder;
				if (selectedEnumValue != (1))
				{
					uIStateBinder9 = uIStateBinder16;
					num = 4;
				}
				else
				{
					uIStateBinder9 = uIStateBinder16;
					num = 9;
				}
			}
		}

		private void SetTabAnimatorState(Animator animator, bool isSelected)
		{
			int num = 0;
			Animator animator4 = default;
			Animator animator2 = default;
			int num2 = default;
			while (true)
			{
				Animator animator3;
				int num3;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!isSelected)
					{
						animator4 = animator;
						num = 2;
					}
					else
					{
						animator4 = animator;
						num = 3;
					}
					break;
				case 2:
					animator3 = animator4;
					num3 = AnimHashNormal;
					goto IL_006b;
				case 3:
					animator3 = animator4;
					num3 = AnimHashSelected;
					goto IL_006b;
				case 1:
					{
						((Animator)(animator2)).Play((num2));
						return;
					}
					IL_006b:
					num2 = num3;
					animator2 = animator3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TabIndexValueChanged>d__20))]
		private void TabIndexValueChanged(int newIndex, int oldIndex)
		{
			<TabIndexValueChanged>d__20 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.newIndex = newIndex;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public int GetPlatformType()
		{
			return 2;
		}
	}
}
