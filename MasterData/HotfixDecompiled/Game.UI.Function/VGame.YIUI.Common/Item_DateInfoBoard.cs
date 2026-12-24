namespace VGame.YIUI.Common
{
	public sealed class Item_DateInfoBoard : Item_DateInfoBoardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchConditions>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_DateInfoBoard <>4__this;

			public List<CultivationMatchConditionData> conditions;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_DateInfoBoard item_DateInfoBoard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					IReadOnlyList<CultivationMatchConditionData> readOnlyList = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<serial>5__2 = (item_DateInfoBoard._conditionMatchSerial += 1);
							item_DateInfoBoard._isConditionMatching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							readOnlyList = conditions;
							if (readOnlyList == null)
							{
								readOnlyList = Array.Empty<CultivationMatchConditionData>();
							}
							num2 = 2;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<serial>5__2 != item_DateInfoBoard._conditionMatchSerial)
							{
								break;
							}
							num2 = 6;
							continue;
						case 6:
							item_DateInfoBoard._isConditionMatching = (byte)(0) != 0;
							if (yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								Canvas.ForceUpdateCanvases();
							}
							num2 = 0;
							continue;
						case 2:
						{
							RectTransform rectTransform = ((Item_DateInfoBoardBase)(item_DateInfoBoard)).u_ComSlot_CultivationConditionItemYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationMatchConditionData>)(readOnlyList), (PooledUIElementCollection<HeaderCultivationConditionItem>)(item_DateInfoBoard.conditionComps), (Action<CultivationMatchConditionData, HeaderCultivationConditionItem, int>)(new Action<CultivationMatchConditionData, HeaderCultivationConditionItem, int>(item_DateInfoBoard.SetConditionComponentDataAction)), (RectTransform)(rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_012d;
						}
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 0:
							{
								((Item_DateInfoBoard)(item_DateInfoBoard)).NotifyConditionMatchWaiters();
								break;
							}
							IL_012d:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayConditionShowAnim>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_DateInfoBoard <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_DateInfoBoard item_DateInfoBoard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 8);
					ETTask eTTask = default;
					List<ETTask> list = default;
					HeaderCultivationConditionItem current = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						case 4:
							if (item_DateInfoBoard._isDestroyed)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						case 7:
							if (item_DateInfoBoard._isConditionMatching)
							{
								num2 = 3;
								continue;
							}
							goto IL_01af;
						case 0:
							if (item_DateInfoBoard._isDestroyed)
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 3:
						{
							ETTask eTTask2 = ETTask.Create((((byte)(1))) != 0);
							item_DateInfoBoard._conditionMatchWaiters.Add(eTTask2);
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f4;
						}
						case 1:
							<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						default:
							if (num != (1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								goto IL_01af;
							}
							IL_00f4:
							num2 = 6;
							continue;
							IL_01af:
							num2 = 4;
							continue;
						}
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
										goto IL_0208;
									}
									num2 = 0;
									break;
								case 0:
								{
									IEnumerator<HeaderCultivationConditionItem> enumerator = item_DateInfoBoard.conditionComps.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0294:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0230;
													}
													num2 = 0;
													continue;
												default:
													current = enumerator.Current;
													if (((GameObject)(current.OwnerGameObject)).activeInHierarchy)
													{
														num2 = 2;
														continue;
													}
													break;
												case 2:
													list.Add(((HeaderCultivationConditionItem)(current)).PlayShowAnimation());
													break;
												}
												goto IL_0294;
												continue;
												end_IL_0230:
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
											if (num < 0)
											{
												enumerator?.Dispose();
											}
											break;
										}
									}
									num2 = 1;
									break;
								}
								}
								break;
								IL_0208:
								num2 = 0;
							}
							while (true)
							{
								switch (num2)
								{
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0390;
								case 3:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0390;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0390:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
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
					<>1__state = -2;
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__tasks>5__2 = default;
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

		private HeaderCultivationViewData headerCultivationViewData;

		private PooledUIElementCollection<HeaderCultivationConditionItem> conditionComps;

		private int _conditionMatchSerial;

		private bool _isConditionMatching;

		private bool _isDestroyed;

		private readonly List<ETTask> _conditionMatchWaiters = new List<ETTask>();

		private const string ExtraInfoActivateAnim = "UI_Item_DateInfoBoard_ExtraInfo_Activate";

		private const string ExtraInfoDeactivateAnim = "UI_Item_DateInfoBoard_ExtraInfo_Deactivate";

		private const string ExtraInfoResetAnim = "UI_Item_DateInfoBoard_ExtraInfo_Reset";

		private EBtnStates? _btnState;

		private const int maxIntelligenceCount = 9;

		private List<(string title, string content)> _contentDta = new List<(string, string)>();

		private const int ExtraInfoTitleTextID = 1600004;

		private const int RuleTextID_Active = 1600005;

		private const int RuleTextID_InActive = 1600006;

		private const int WarnTipTextID = 1600009;

		private const int RuleTextID_Warn = 1600010;

		protected override void Initialize()
		{
			conditionComps = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<HeaderCultivationConditionItem>((UIBase)(this), (3));
			((Item_DateInfoBoard)(this)).RegisterUpdateEvents();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_DateInfoBoardBase)(this)).u_ComBtn_ExtraInfoUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnExtraInfoUIButtonClick)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationStopListeningNotify>)(new Action<Evt_UI_CultivationStopListeningNotify>(OnStopListening)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((Item_DateInfoBoard)(this)).DeregisterUpdateEvents();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_DateInfoBoardBase)(this)).u_ComBtn_ExtraInfoUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnExtraInfoUIButtonClick)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationStopListeningNotify>)(new Action<Evt_UI_CultivationStopListeningNotify>(OnStopListening)));
			_isDestroyed = (byte)(1) != 0;
			((Item_DateInfoBoard)(this)).NotifyConditionMatchWaiters();
		}

		public void Update(HeaderCultivationViewData data)
		{
			switch ((data == null) ? 1 : 0)
			{
			default:
				((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 0:
				headerCultivationViewData = data;
				((Item_DateInfoBoard)(this)).UpdateMoment((cfg.Cultivation.EScheduleMomentType)((int)data.MomentType));
				((Item_DateInfoBoard)(this)).UpdateSchedule((HeaderCultivationViewData)(data));
				((Item_DateInfoBoard)(this)).UpdateSuccessPoints();
				((Item_DateInfoBoard)(this)).UpdateIntelligenceRate();
				break;
			}
		}

		private void UpdateMoment(cfg.Cultivation.EScheduleMomentType momentType)
		{
			bool flag = default;
			cfg.Cultivation.CWeather cWeather = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
						goto __obf_state_1245_default;
			__obf_state_1245_2:
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComContainer_SpecialDateRectTransform)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					goto __obf_state_1245_1;
				}
				return;
			__obf_state_1245_0:
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComNode_WeatherRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				((ETTask)(((Image)(((Item_DateInfoBoardBase)(this)).u_ComImg_WeatherImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CWeather)(cWeather)).HeaderIcon), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
				goto IL_0075;
			__obf_state_1245_4:
				if (momentType == (cfg.Cultivation.EScheduleMomentType)2)
				{
					goto IL_002f;
				}
				goto IL_00f7;
			__obf_state_1245_6:
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComNode_NoWeatherRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComImg_MorningImage)).gameObject)).Active((((momentType == (cfg.Cultivation.EScheduleMomentType)(1)) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComImg_DaytimeImage)).gameObject)).Active((((momentType == (cfg.Cultivation.EScheduleMomentType)2) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComImg_EveningImage)).gameObject)).Active((((momentType == (cfg.Cultivation.EScheduleMomentType)3) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComImg_NighttimeImage)).gameObject)).Active((((momentType == (cfg.Cultivation.EScheduleMomentType)(4)) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0075;
			__obf_state_1245_default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					int num2 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cultivationCalendarDateData = ((CultivationArchiveComponent)(((CultivationComponent)(cultivationComponent)).ArchiveComp())).GetCalendarDate((num2));
					flag = (uint)cultivationCalendarDateData.FestivalID > (uint)ExprUtility.Multiply((-1691519837), (0));
					cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((cultivationCalendarDateData.WeatherID));
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComNode_NoWeatherRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComNode_WeatherRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					if (cWeather != null)
					{
						goto __obf_state_1245_3;
					}
					goto IL_00f7;
				}
			__obf_state_1245_1:
				{
					cfg.Cultivation.CFestival cFestival = ((cfg.Cultivation.TbFestival)(((Tables)(CfgManager.tables)).TbFestival)).GetOrDefault((cultivationCalendarDateData.FestivalID));
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_SpecialDateTextMeshProUGUI)).SetText((string)(((cfg.Cultivation.CFestival)(cFestival)).Text), (((byte)(1))) != 0);
					return;
				}
			__obf_state_1245_3:
				{
					if (momentType != (cfg.Cultivation.EScheduleMomentType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto __obf_state_1245_4;
					}
					goto IL_002f;
				}
			IL_0075:
				goto __obf_state_1245_2;
			IL_002f:
				goto __obf_state_1245_0;
			IL_00f7:
				if (momentType != cfg.Cultivation.EScheduleMomentType.None)
				{
					goto __obf_state_1245_6;
				}
				goto IL_0075;


		}

		private void UpdateSchedule(HeaderCultivationViewData data)
		{
			int num = 5;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data.ScheduleID));
					if (cCultivationSchedule != null)
					{
						num = 7;
						break;
					}
					goto IL_0162;
				case 8:
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComPnl_CultivationDay)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComPnl_MatchDay)).gameObject)).Active((((byte)(0))) != 0);
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_RemainCultivationDays)).text = (string)(ZString.Format((string)("<font=\"YingHeiPRC W4\">剩余养成日</font><font=\"YingHeiPRC W8\"><color=#ffff60>{0}</color></font><font=\"YingHeiPRC W4\">天</font>"), (data.MatchLeftDay)));
					goto IL_016a;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComPnl_CultivationDay)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComPnl_MatchDay)).gameObject)).Active((((byte)(1))) != 0);
					goto IL_016a;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComContainer_SpecialDateRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_SpecialDateTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Name)));
					goto IL_02d8;
				case 6:
					if (((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type == (cfg.Cultivation.EScheduleType)2)
					{
						num = 3;
						break;
					}
					goto IL_014c;
				case 2:
					num = ((!data.IsMatchDay) ? 8 : 0);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComContainer_SpecialDateRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_02d8;
				case 7:
				{
					int num2 = ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarDate;
					int num3 = num2 / ExprUtility.Add((-2060908889), (2060908989)) % (100);
					int num4 = ExprUtility.Rem((num2), (100));
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_MonthsTextMeshProUGUI)).text = (string)(num3.ToString("D2"));
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_DaysTextMeshProUGUI)).text = (string)(num4.ToString("D2"));
					goto IL_0162;
				}
				case 1:
					{
						((Item_DateInfoBoard)(this)).UpdateMatchNameText();
						((Item_DateInfoBoard)(this)).UpdateConditions((List<CultivationMatchConditionData>)(data.Conditions));
						Canvas.ForceUpdateCanvases();
						return;
					}
					IL_014c:
					num = 4;
					break;
					IL_0162:
					if (cCultivationSchedule != null)
					{
						num = 6;
						break;
					}
					goto IL_014c;
					IL_02d8:
					num = 2;
					break;
					IL_016a:
					num = 1;
					break;
				}
			}
		}

		private void UpdateConditions(List<CultivationMatchConditionData> conditions)
		{
			((ETTask)(((Item_DateInfoBoard)(this)).MatchConditions((List<CultivationMatchConditionData>)(conditions)))).Coroutine();
			((Item_DateInfoBoard)(this)).RefreshBtnStateByConditions((List<CultivationMatchConditionData>)(conditions));
		}

		[AsyncStateMachine(typeof(<MatchConditions>d__16))]
		private unsafe ETTask MatchConditions(List<CultivationMatchConditionData> conditions)
		{
			<MatchConditions>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.conditions = conditions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void NotifyConditionMatchWaiters()
		{
			int num = 0;
			List<ETTask> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_conditionMatchWaiters.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<ETTask>> pooledObject = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							list.AddRange(_conditionMatchWaiters);
							_conditionMatchWaiters.Clear();
							List<ETTask>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										}
										break;
									}
									((ETTask)(enumerator.Current)).SetResult();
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
				}
				num = 1;
			}
		}

		private void RefreshBtnStateByConditions(List<CultivationMatchConditionData> conditions)
		{
			int num;
			if (conditions != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_DateInfoBoard)(this)).SetBtnState((Item_DateInfoBoardBase.EBtnStates)(0));
					return;
				case 2:
				{
					int num2 = 0;
					List<CultivationMatchConditionData>.Enumerator enumerator = conditions.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0099:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									num2 += 1;
									break;
								default:
									if (enumerator.Current.IsAchieved)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0075;
								}
								goto IL_0099;
								continue;
								end_IL_0075:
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
						case 2:
							((Item_DateInfoBoard)(this)).SetBtnState((Item_DateInfoBoardBase.EBtnStates)(ExprUtility.Multiply((-1691519837), (0))));
							return;
						default:
							num = ((num2 == conditions.Count) ? 2 : 1);
							break;
						case 1:
						{
							bool flag = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleType()));
							num = ((ExprUtility.And(((num2 == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (flag ? 1 : 0)) != 0) ? 3 : 0);
							break;
						}
						case 3:
							((Item_DateInfoBoard)(this)).SetBtnState((Item_DateInfoBoardBase.EBtnStates)(2));
							return;
						case 0:
							((Item_DateInfoBoard)(this)).SetBtnState((Item_DateInfoBoardBase.EBtnStates)(1));
							return;
						}
					}
				}
				}
				if (conditions.Count == 0)
				{
					break;
				}
				num = 2;
			}
			goto IL_0052;
		}

		private void SetBtnState(EBtnStates state)
		{
			int num = 4;
			string text = default;
			EBtnStates? btnState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (state == (EBtnStates)(1))
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					text = "UI_Item_DateInfoBoard_ExtraInfo_Deactivate";
					goto IL_00b5;
				case 3:
					btnState = _btnState;
					_btnState = state;
					((Item_DateInfoBoardBase)(this)).ApplyStateBtnStates((Item_DateInfoBoardBase.EBtnStates)((int)state));
					num = ((btnState == (EBtnStates?)(1) && state == EBtnStates.Active) ? 5 : 0);
					continue;
				case 5:
					text = "UI_Item_DateInfoBoard_ExtraInfo_Activate";
					goto IL_00b5;
				case 0:
					if (btnState == (EBtnStates?)(0))
					{
						num = 1;
						continue;
					}
					goto IL_0051;
				case 6:
					{
						((ETTask)(((UIAnimationAdapter)(((Item_DateInfoBoardBase)(this)).u_ComExtraInfoAnimationAdapter)).Play((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (-300083321), (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_00b5:
					num = 6;
					continue;
					IL_0051:
					text = "UI_Item_DateInfoBoard_ExtraInfo_Reset";
					goto IL_00b5;
				}
				EBtnStates? btnState2 = _btnState;
				EBtnStates eBtnStates = state;
				if (ExprUtility.And(((btnState2.GetValueOrDefault() == eBtnStates) ? 1 : 0), (btnState2.HasValue ? 1 : 0)) != 0)
				{
					return;
				}
				num = 3;
			}
		}

		private void UpdateIntelligenceRate()
		{
			(EBattleIntelType, int) tuple = ((DungeonComponent)(((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>())).GetEnemyInfoUnlockStatus();
			((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_CompletedIntelligenceCount)).text = (string)(ZString.Format((string)("{0}/{1}"), (tuple.Item2), (9)));
		}

		private void UpdateSuccessPoints()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((Item_DateInfoBoard)(this)).IsAfterLastScoreMatch()) ? 3 : 2);
					continue;
				case 2:
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Lang.GetText((300807), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				case 3:
					((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300808), (((byte)(0))) != 0)), (string)(CultivationViewUtil.GetWinningPointsText())));
					return;
				}
				bool flag = CultivationHudUnlockUtil.ShouldHideScoreMatchAndWinningPoints();
				((GameObject)(((UnityEngine.Component)(((Item_DateInfoBoardBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					return;
				}
				num = 1;
			}
		}

		private bool IsAfterLastScoreMatch()
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			object obj2 = default;
			CultivationCalendarDateData item = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
					goto IL_00ee;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					obj = null;
					goto IL_00ee;
				case 5:
					cultivationArchiveComponent = (CultivationArchiveComponent)obj2;
					num = ((cultivationArchiveComponent == null) ? 2 : 0);
					continue;
				case 0:
					item = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate().Item1;
					num = ((item == null) ? 7 : 4);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					{
						return CultivationUtil.IsKnockOutMatchScheduleType((cfg.Cultivation.EScheduleType)((int)item.ScheduleType));
					}
					IL_00ee:
					obj2 = obj;
					num = 5;
					continue;
				}
				CultivationComponent cultivationComponent2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				if (cultivationComponent2 == null)
				{
					cultivationComponent = cultivationComponent2;
					num = 3;
				}
				else
				{
					cultivationComponent = cultivationComponent2;
					num = 6;
				}
			}
		}

		private void SetConditionComponentDataAction(CultivationMatchConditionData data, HeaderCultivationConditionItem item, int index)
		{
			((HeaderCultivationConditionItem)(item)).Update((string)(data.Detail), ((data.IsAchieved ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateMatchNameText()
		{
			((TMP_Text)(((Item_DateInfoBoardBase)(this)).u_ComText_MatchNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetCalenderDes());
		}

		private void RegisterUpdateEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationMatchChanged>)(new Action<Evt_CultivationMatchChanged>(UpdateMatchInfo)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void DeregisterUpdateEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationMatchChanged>)(new Action<Evt_CultivationMatchChanged>(UpdateMatchInfo)));
		}

		private unsafe void OnExtraInfoUIButtonClick()
		{
			string empty = string.Empty;
			List<(string, string)> contentList = ((Item_DateInfoBoard)(this)).GetDes(out empty);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((Item_DateInfoBoardBase)(this)).u_ComBtn_ExtraInfoRectTransform,
				title = Lang.GetText((1981466695 ^ 0x7602A243), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				contentList = contentList,
				warnTipText = empty,
				corner = (TipsAlignCorner)3,
				dir = (TipsAlignDir)(0)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private List<(string title, string content)> GetDes(out string warnTipText)
		{
			int num = 9;
			int num2 = default;
			cfg.Cultivation.CCultivationScheduleDifficulty cCultivationScheduleDifficulty = default;
			string text = default;
			object obj = default;
			EBtnStates eBtnStates = default;
			int num4 = default;
			while (true)
			{
				string text2;
				int num3;
				switch (num)
				{
				case 3:
					num2 = 1600005;
					goto IL_006e;
				case 0:
					text2 = Lang.GetText((((cfg.Cultivation.CCultivationScheduleDifficulty)(cCultivationScheduleDifficulty)).ExtraRewardTaskTextID), (((byte)(0))) != 0);
					goto IL_01bc;
				case 2:
				{
					text = (string)obj;
					EBtnStates? btnState = _btnState;
					if (btnState.HasValue)
					{
						num3 = (int)btnState.GetValueOrDefault();
						goto IL_01ca;
					}
					num = 7;
					break;
				}
				case 8:
					num2 = 1600010;
					warnTipText = Lang.GetText((1600009), (((byte)(0))) != 0);
					goto IL_006e;
				case 6:
					eBtnStates = (EBtnStates)num4;
					num = ((eBtnStates != EBtnStates.Active) ? 5 : 3);
					break;
				case 1:
					num2 = 0x4A512B9 ^ 79526079;
					goto IL_006e;
				case 5:
					num = ((eBtnStates == (EBtnStates)2) ? 8 : 1);
					break;
				default:
				{
					warnTipText = string.Empty;
					_contentDta.Clear();
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cCultivationScheduleDifficulty = ((cfg.Cultivation.TbCultivationScheduleDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScheduleDifficulty)).Get((((CultivationComponent)(cultivationComponent)).GetScheduleID()), (((CultivationComponent)(cultivationComponent)).GetScriptDifficulty()));
					if (cCultivationScheduleDifficulty == null)
					{
						text2 = string.Empty;
						goto IL_01bc;
					}
					num = 0;
					break;
				}
				case 7:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ca;
				case 4:
					{
						List<TextParagraph>.Enumerator enumerator = Lang.GetTextParagraphs((string)(ZString.Concat((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(text)))).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0263:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_021c;
										}
										num = 1;
										continue;
									}
									TextParagraph current = enumerator.Current;
									_contentDta.Add((current.Title, current.Content));
									goto IL_0263;
									continue;
									end_IL_021c:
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
							_ => _contentDta, 
						};
					}
					IL_006e:
					num = 4;
					break;
					IL_01ca:
					num4 = num3;
					num = 6;
					break;
					IL_01bc:
					obj = text2;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEventClickActionAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (headerCultivationViewData.NoInteractEvent)
					{
						return;
					}
					break;
				case 0:
					CultivationHudUnlockUtil.TryOpenCalendar((CalendarInterfaceData)(new CalendarInterfaceData
					{
						IsMatchDay = headerCultivationViewData.IsMatchDay,
						ScheduleID = headerCultivationViewData.ScheduleID,
						MatchScheduleID = headerCultivationViewData.MatchScheduleID,
						MatchLeftDay = headerCultivationViewData.MatchLeftDay,
						Conditions = headerCultivationViewData.Conditions,
						ShowNewIntelligenceTips = headerCultivationViewData.ShowNewIntelligenceTips,
						MomentType = headerCultivationViewData.MomentType
					}));
					return;
				}
				num = 0;
			}
		}

		private unsafe void UpdateMatchInfo(Evt_CultivationMatchChanged evt)
		{
			List<CultivationMatchConditionData> value = default;
						goto __obf_state_1246_default;
			__obf_state_1246_default:
				if (((Evt_CultivationMatchChanged*)((nint)(&evt)))->ChangeInfo.NextMatchConditions == null)
				{
					return;
				}
				goto __obf_state_1246_2;
			__obf_state_1246_2:
				{
					CultivationCalendarDateData item = ((CultivationArchiveComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp())).GetNextMatchCalendarDate().Item1;
					if (!((Evt_CultivationMatchChanged*)((nint)(&evt)))->ChangeInfo.NextMatchConditions.TryGetValue(item.ScheduleID, out value))
					{
						return;
					}
					goto __obf_state_1246_0;
				}
			__obf_state_1246_0:
				((Item_DateInfoBoard)(this)).UpdateConditions((List<CultivationMatchConditionData>)(value));
				return;


		}

		private void OnStopListening(Evt_UI_CultivationStopListeningNotify evt)
		{
			((Item_DateInfoBoard)(this)).DeregisterUpdateEvents();
		}

		[AsyncStateMachine(typeof(<PlayConditionShowAnim>d__39))]
		public unsafe ETTask PlayConditionShowAnim()
		{
			<PlayConditionShowAnim>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
