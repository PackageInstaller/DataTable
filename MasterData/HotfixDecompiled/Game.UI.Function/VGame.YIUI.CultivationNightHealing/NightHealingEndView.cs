namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class NightHealingEndView : NightHealingEndViewBase, IYIUIOpen<bool>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseAction>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingEndView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingEndView nightHealingEndView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					CultivationComponent cultivationComponent3 = default;
					CultivationComponent cultivationComponent = default;
					int num3 = default;
					while (true)
					{
						CultivationComponent cultivationComponent4;
						int num4;
						switch (num2)
						{
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							CultivationComponent cultivationComponent2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							if (!nightHealingEndView._isMeeting)
							{
								cultivationComponent3 = cultivationComponent2;
								num2 = 0;
							}
							else
							{
								cultivationComponent3 = cultivationComponent2;
								num2 = 4;
							}
							continue;
						}
						case 0:
							cultivationComponent4 = cultivationComponent3;
							num4 = 91;
							goto IL_016a;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						case 4:
							cultivationComponent4 = cultivationComponent3;
							num4 = 105;
							goto IL_016a;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00a6;
						case 1:
							{
								((CultivationComponent)(cultivationComponent)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(num3));
								break;
							}
							IL_00a6:
							num2 = 3;
							continue;
							IL_016a:
							num3 = num4;
							cultivationComponent = cultivationComponent4;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NightHealingEndView <>4__this;

			public bool isMeeting;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingEndView nightHealingEndView = <>4__this;
				bool flag;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						int num2 = 2;
						TextMeshProUGUI textMeshProUGUI2 = default;
						int num4 = default;
						TextMeshProUGUI textMeshProUGUI4 = default;
						while (true)
						{
							TextMeshProUGUI textMeshProUGUI;
							int num3;
							switch (num2)
							{
							case 3:
								textMeshProUGUI = textMeshProUGUI2;
								num3 = 300657;
								goto IL_0105;
							default:
							{
								nightHealingEndView._isMeeting = isMeeting;
								TextMeshProUGUI textMeshProUGUI3 = ((NightHealingEndViewBase)(nightHealingEndView)).u_ComTxt_titleTextMeshProUGUI;
								if (!nightHealingEndView._isMeeting)
								{
									textMeshProUGUI2 = textMeshProUGUI3;
									num2 = 3;
								}
								else
								{
									textMeshProUGUI2 = textMeshProUGUI3;
									num2 = 0;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								{
									textMeshProUGUI = textMeshProUGUI2;
									num3 = ExprUtility.Multiply((-886755355), (-1604886134));
									goto IL_0105;
								}
								IL_0105:
								num4 = num3;
								textMeshProUGUI4 = textMeshProUGUI;
								num2 = 1;
								continue;
							}
							break;
						}
						((TMP_Text)(textMeshProUGUI4)).text = (string)(Lang.GetText((num4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((NightHealingEndView)(nightHealingEndView)).UpdatePressure());
								list.Add(((NightHealingEndView)(nightHealingEndView)).UpdateExplosionPointAndDebuff());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_016b;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_016b;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									flag = (byte)(1) != 0;
									break;
								}
								IL_016b:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0264;
								}
								break;
							case 1:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0264:
							num2 = 1;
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <PlayOpenAnimation>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingEndView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingEndView nightHealingEndView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30096), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01d5;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<Item_IconDes>)(nightHealingEndView._iconDesList), (RectTransform)(((NightHealingEndViewBase)(nightHealingEndView)).u_ComSlot_IconDesYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0)));
								list.Add(YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<Item_EndPressure>)(nightHealingEndView._endPressureList), (RectTransform)(((NightHealingEndViewBase)(nightHealingEndView)).u_ComSlot_EndPressureYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0)));
								list.Add(((NightHealingEndView)(nightHealingEndView)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01d5;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01d5:
								num2 = 1;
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
							default:
								if (num < 0)
								{
									goto IL_0238;
								}
								break;
							case 0:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0238:
							num2 = 0;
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <ShowPreBattle>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PreBattleViewComponent)(((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>())).OpenCultivation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007e;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007e:
							num2 = 3;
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
		private struct <UpdateExplosionPointAndDebuff>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingEndView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingEndView nightHealingEndView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 1:
							nightHealingEndView._iconDesDataList = new List<(string, string, int)>();
							goto IL_012e;
						case 2:
							nightHealingEndView._iconDesDataList.Clear();
							((NightHealingEndView)(nightHealingEndView)).UpdateExplosionPoint();
							((NightHealingEndView)(nightHealingEndView)).UpdateDebuffTip();
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(string, string, int)>)(nightHealingEndView._iconDesDataList), (PooledUIElementCollection<Item_IconDes>)(nightHealingEndView._iconDesList), (Action<(string, string, int), Item_IconDes, int>)(new Action<(string, string, int), Item_IconDes, int>(nightHealingEndView.SetItem_IconDesAction)), (RectTransform)(((NightHealingEndViewBase)(nightHealingEndView)).u_ComSlot_IconDesYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
						default:
							if (nightHealingEndView._iconDesDataList == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_012e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_008d:
							num2 = 0;
							continue;
							IL_012e:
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
		private struct <UpdatePressure>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingEndView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingEndView nightHealingEndView = <>4__this;
				try
				{
					CultivationNightHealingResultData cultivationNightHealingResultData = default;
					CultivationScriptComponent cultivationScriptComponent = default;
					int num2;
					if (num != 0)
					{
						num2 = 0;
						CultivationNightMeetingResultData cultivationNightMeetingResultData = default;
						object obj2 = default;
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 1:
								break;
							case 6:
								obj = cultivationNightMeetingResultData.CharacterResults;
								goto IL_0155;
							case 4:
								obj = null;
								goto IL_0155;
							case 5:
								nightHealingEndView._cultivationCharacterDataList = new List<(string, int, int, int)>();
								goto IL_0069;
							case 3:
								nightHealingEndView._cultivationCharacterDataList.Clear();
								cultivationNightHealingResultData = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetNightHealingResult();
								if (nightHealingEndView._isMeeting)
								{
									if (cultivationNightHealingResultData != null)
									{
										num2 = 2;
										continue;
									}
									obj = null;
									goto IL_0155;
								}
								goto IL_03ef;
							default:
								cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
								if (nightHealingEndView._cultivationCharacterDataList == null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0069;
							case 2:
								goto IL_012e;
							case 7:
								goto end_IL_0034;
								IL_0069:
								num2 = 3;
								continue;
								IL_0155:
								obj2 = obj;
								num2 = 1;
								continue;
							}
							if (obj2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_03ef;
							IL_012e:
							CultivationNightMeetingResultData meetingResults = cultivationNightHealingResultData.MeetingResults;
							if (meetingResults == null)
							{
								cultivationNightMeetingResultData = meetingResults;
								num2 = 4;
							}
							else
							{
								cultivationNightMeetingResultData = meetingResults;
								num2 = 6;
							}
							continue;
							end_IL_0034:
							break;
						}
						List<CultivationNightMeetingCharacterResultData>.Enumerator enumerator = cultivationNightHealingResultData.MeetingResults.CharacterResults.GetEnumerator();
						try
						{
							CultivationCharacterData cultivationCharacterData = default;
							CultivationNightMeetingCharacterResultData current = default;
							while (true)
							{
								IL_01f9:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 2:
										nightHealingEndView._cultivationCharacterDataList.Add((cultivationCharacterData.Name, current.BeforePressure, current.AfterPressure, cultivationCharacterData.PressureMax));
										break;
									default:
										current = enumerator.Current;
										cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)current.CharacterIP));
										if (cultivationCharacterData != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_0181;
									}
									goto IL_01f9;
									continue;
									end_IL_0181:
									break;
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
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
						goto IL_0292;
					}
					num2 = 6;
					goto IL_026a;
					IL_03ef:
					object obj3 = cultivationNightHealingResultData?.CharacterResult;
					num2 = 0;
					goto IL_026a;
					IL_0292:
					num2 = 2;
					goto IL_026a;
					IL_026a:
					CultivationCharacterData cultivationCharacterData2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							nightHealingEndView._cultivationCharacterDataList.Add((cultivationCharacterData2.Name, cultivationCharacterData2.Pressure, cultivationNightHealingResultData.CharacterResult.Pressure, cultivationCharacterData2.PressureMax));
							break;
						case 6:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0346;
						case 4:
							cultivationCharacterData2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)cultivationNightHealingResultData.CharacterResult.CharacterIP));
							if (cultivationCharacterData2 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							if (obj3 != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(string, int, int, int)>)(nightHealingEndView._cultivationCharacterDataList), (PooledUIElementCollection<Item_EndPressure>)(nightHealingEndView._endPressureList), (Action<(string, int, int, int), Item_EndPressure, int>)(new Action<(string, int, int, int), Item_EndPressure, int>(nightHealingEndView.SetEndPressureAction)), (RectTransform)(((NightHealingEndViewBase)(nightHealingEndView)).u_ComSlot_EndPressureYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0346;
						case 3:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								goto end_IL_026a;
							}
							IL_0346:
							num2 = 3;
							continue;
						}
						goto IL_0292;
						continue;
						end_IL_026a:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private CultivationComponent _cultivationComponent;

		private const int PointTextID = 300236;

		private const int BuffTextID = 300509;

		private PooledUIElementCollection<Item_IconDes> _iconDesList;

		private const int Play_ui_system_emotion_finish = 30096;

		private PooledUIElementCollection<Item_EndPressure> _endPressureList;

		private List<(string name, int before, int after, int max)> _cultivationCharacterDataList;

		private List<(string, string, int)> _iconDesDataList;

		private bool _isMeeting;

		protected override void Initialize()
		{
			_cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			_iconDesList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_IconDes>((UIBase)(this));
			_endPressureList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_EndPressure>((UIBase)(this));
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
			int num = 5;
			PooledUIElementCollection<Item_IconDes> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_EndPressure> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 3;
					break;
				case 2:
					num = 4;
					break;
				case 6:
					((PooledUIElementCollection<Item_IconDes>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 3:
				{
					_iconDesList = null;
					PooledUIElementCollection<Item_EndPressure> endPressureList = _endPressureList;
					if (endPressureList == null)
					{
						pooledUIElementCollection2 = endPressureList;
						num = 2;
					}
					else
					{
						pooledUIElementCollection2 = endPressureList;
						num = 1;
					}
					break;
				}
				case 1:
					((PooledUIElementCollection<Item_EndPressure>)(pooledUIElementCollection2)).Dispose();
					goto case 2;
				default:
				{
					PooledUIElementCollection<Item_IconDes> iconDesList = _iconDesList;
					if (iconDesList == null)
					{
						pooledUIElementCollection = iconDesList;
						num = 0;
					}
					else
					{
						pooledUIElementCollection = iconDesList;
						num = 6;
					}
					break;
				}
				case 4:
					_endPressureList = null;
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(bool isMeeting)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.isMeeting = isMeeting;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30200), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BaseView)(this)).OnOpenTweenStart();
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__16))]
		protected unsafe override ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetEndPressureAction((string name, int before, int after, int max) characterData, Item_EndPressure pressure, int arg)
		{
			((Item_EndPressure)(pressure)).Update((characterData));
		}

		private void SetItem_IconDesAction((string, string, int) data, Item_IconDes item, int arg)
		{
			((Item_IconDes)(item)).Update((string)(data.Item1), (string)(data.Item2), (data.Item3));
		}

		[AsyncStateMachine(typeof(<UpdatePressure>d__19))]
		private unsafe ETTask UpdatePressure()
		{
			<UpdatePressure>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private string GetBuffDes(int buffID)
		{
			int num = 2;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((buffID));
					num = ((cCultivationStatus != null) ? 1 : 0);
					break;
				case 0:
					Log.Error((string)(ZString.Format((string)("buff{0}未找到"), (buffID))));
					return string.Empty;
				case 1:
				{
					string text = ZString.Concat((string)("<color=#e8ff2c>"), (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID))), (string)("</color>"));
					return ZString.Format((string)(YIUIL10N.GetText((300509))), (string)(text));
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateExplosionPointAndDebuff>d__21))]
		private unsafe ETTask UpdateExplosionPointAndDebuff()
		{
			<UpdateExplosionPointAndDebuff>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateExplosionPoint()
		{
			int num = 0;
			List<ExplosionPointData> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				default:
					list = ((NightHealingEndView)(this)).GetNewExplosionPoints();
					if (list != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					List<ExplosionPointData>.Enumerator enumerator = list.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							ExplosionPointData current = enumerator.Current;
							_iconDesDataList.Add((((NightHealingEndView)(this)).GetExplosionPointIcon((current.ExplosionPointID)), ((NightHealingEndView)(this)).GetExplosionPointDes((current.ExplosionPointID)), -1));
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
		}

		private void UpdateDebuffTip()
		{
			int num = 4;
			CultivationNightHealingResultData cultivationNightHealingResultData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (cultivationNightHealingResultData.CharacterResult.ClearedDebuffList != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (cultivationNightHealingResultData.CharacterResult != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					cultivationNightHealingResultData = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetNightHealingResult();
					if (cultivationNightHealingResultData != null)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					if (cultivationNightHealingResultData.CharacterResult.ClearedDebuffList.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<int>.Enumerator enumerator = cultivationNightHealingResultData.CharacterResult.ClearedDebuffList.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							int current = enumerator.Current;
							_iconDesDataList.Add((null, ((NightHealingEndView)(this)).GetBuffDes((current)), current));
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
		}

		private List<ExplosionPointData> GetNewExplosionPoints()
		{
			int num = 1;
			CultivationNightHealingResultData cultivationNightHealingResultData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return cultivationNightHealingResultData.ExplosionPoints;
				}
				CultivationNightHealingResultData cultivationNightHealingResultData2 = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetNightHealingResult();
				if (cultivationNightHealingResultData2 == null)
				{
					cultivationNightHealingResultData = cultivationNightHealingResultData2;
					num = 0;
				}
				else
				{
					cultivationNightHealingResultData = cultivationNightHealingResultData2;
					num = 2;
				}
			}
		}

		private string GetExplosionPointDes(int explosionPointID)
		{
			PassiveSkill passiveSkill = default;
			string text = default;
						goto __obf_state_770_default;
			__obf_state_770_default:
				passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((explosionPointID), (1));
				text = string.Empty;
				if (passiveSkill != null)
				{
					goto __obf_state_770_1;
				}
				goto IL_006c;
			__obf_state_770_1:
				if (!string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Name))
				{
					goto __obf_state_770_3;
				}
				goto IL_006c;
			__obf_state_770_3:
				text = ZString.Concat((string)("<color=#e8ff2c>"), (string)(((PassiveSkill)(passiveSkill)).Name), (string)("</color>"));
				goto IL_006c;
			__obf_state_770_0:
				{
					return ZString.Format((string)(YIUIL10N.GetText((300236))), (string)(text));
				}
			IL_006c:
				goto __obf_state_770_0;


		}

		private string GetExplosionPointIcon(int explosionPointID)
		{
			int num = 2;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					return ((PassiveSkill)(passiveSkill)).Icon;
				default:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((explosionPointID), (1));
					if (passiveSkill != null)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return string.Empty;
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__27))]
		public unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPreBattle>d__28))]
		private unsafe ETTask ShowPreBattle()
		{
			<ShowPreBattle>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
