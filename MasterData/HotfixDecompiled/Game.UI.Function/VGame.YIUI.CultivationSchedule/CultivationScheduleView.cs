namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationScheduleView : CultivationScheduleViewBase, IYIUIOpen<cfg.Cultivation.ECharacterScheduleType>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_0
		{
			public bool handled;

			public CultivationScheduleView <>4__this;

			public bool hasLive;

			public CultivationScriptComponent scriptComp;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public CultivationScheduleComponent scheduleComp;

			public int dstLiveID;

			public CultivationComponent comp;

			public int scheduleID;

			public cfg.Cultivation.EScheduleStageType scheduleStage;

			public int srcLiveID;

			public int currentLiveID;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnim>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).PlayTopOptionsHideAnim());
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).PlaySubOptionsHideAnim());
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).<>n__1());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00bd;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00bd;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00bd:
								num2 = 0;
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
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <OnClickLiveSubOption>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			public CultivationLiveData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 26 : 38);
					int num5 = default;
					PopupData popupData12 = default;
					PopupData popupData14 = default;
					PopupData popupData5 = default;
					PopupData popupData6 = default;
					int num9 = default;
					<>c__DisplayClass62_0 CS$<>8__locals32 = default;
					PopupData popupData7 = default;
					PopupData popupData8 = default;
					int num8 = default;
					int num7 = default;
					string text = default;
					List<CultivationCharacterData> list = default;
					ETTask eTTask = default;
					CultivationCharacterData cultivationCharacterData = default;
					CultivationCharacterData character = default;
					PopupData popupData16 = default;
					PopupData popupData15 = default;
					object obj = default;
					PopupData popupData20 = default;
					PopupData popupData18 = default;
					string text3 = default;
					PopupData popupData2 = default;
					PopupData popupData3 = default;
					int num3 = default;
					while (true)
					{
						int num4;
						int num6;
						PopupData popupData11;
						PopupData popupData13;
						string text4;
						PopupData popupData9;
						PopupData popupData10;
						int num12;
						PopupData popupData17;
						PopupData popupData19;
						int num17;
						switch (num2)
						{
						case 5:
							num4 = num5;
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_09b8;
						case 19:
							popupData11 = popupData12;
							popupData13 = popupData14;
							text4 = Lang.GetText((300132), (((byte)(0))) != 0);
							goto IL_09e8;
						default:
							num2 = ((num != (1)) ? 6 : 7);
							continue;
						case 8:
						{
							PopupData popupData4 = popupData5;
							popupData6.OkLabel = Lang.GetText((num9), (((byte)(0))) != 0);
							if (!CS$<>8__locals32.hasLive)
							{
								popupData7 = popupData4;
								popupData8 = popupData4;
								num2 = 35;
							}
							else
							{
								popupData7 = popupData4;
								popupData8 = popupData4;
								num2 = 37;
							}
							continue;
						}
						case 23:
						{
							int num20 = ExprUtility.Add((num8), (num7));
							num2 = (((CultivationScheduleView)(cultivationScheduleView)).CanArrangeLiveCount((num20), out text) ? 16 : 40);
							continue;
						}
						case 9:
						{
							string text7 = text;
							int num18 = ExprUtility.Multiply((-1691519837), (0));
							int num19 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((159456359));
							UIHelper.ShowTips((string)(text7), (TipsMode)(num18), (num19));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							CS$<>8__locals32.hasLive = (uint)CS$<>8__locals32.srcLiveID > (uint)(0);
							CS$<>8__locals32.currentLiveID = ((CultivationScheduleComponent)(CS$<>8__locals32.scheduleComp)).GetScheduledLiveID();
							if (list.Count != 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_096c;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0428;
						case 22:
							if (!((CultivationScriptComponent)(CS$<>8__locals32.scriptComp)).IsCharacterInteractable((CultivationCharacterData)(cultivationCharacterData)))
							{
								num2 = 13;
								continue;
							}
							goto IL_01f4;
						case 28:
							if (list.Count == (1))
							{
								num2 = 15;
								continue;
							}
							goto IL_0598;
						case 11:
							num4 = num5;
							num6 = 1;
							goto IL_09b8;
						case 0:
							eTTask = ((ETTask)(((CultivationScheduleView)(cultivationScheduleView)).SubmitLiveArrangement((CultivationCharacterData)(character), (((CultivationLiveData)(data)).ScheduleID), (((byte)(0))) != 0, (((byte)(0))) != 0, (List<CultivationCharacterData>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 32;
								continue;
							}
							goto IL_0428;
						case 30:
						{
							PopupData popupData22 = popupData16;
							popupData15.ContentText = ((string)(obj)).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
							popupData22.Style = (MessageBoxStyle)7;
							if (!CS$<>8__locals32.hasLive)
							{
								popupData20 = popupData22;
								popupData18 = popupData22;
								num2 = 25;
							}
							else
							{
								popupData20 = popupData22;
								popupData18 = popupData22;
								num2 = 41;
							}
							continue;
						}
						case 32:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							if (((CultivationLiveData)(data)).ScheduleID != CS$<>8__locals32.currentLiveID)
							{
								num2 = 2;
								continue;
							}
							goto IL_096c;
						case 35:
							popupData9 = popupData8;
							popupData10 = popupData7;
							num12 = ExprUtility.Add((42374373), (-42073971));
							goto IL_0a4c;
						case 4:
							popupData11 = popupData12;
							popupData13 = popupData14;
							text4 = ZString.Format((string)(Lang.GetText((300401), (((byte)(0))) != 0)), (((CultivationScheduleComponent)(CS$<>8__locals32.scheduleComp)).GetLiveCountLimit()));
							goto IL_09e8;
						case 25:
							popupData17 = popupData18;
							popupData19 = popupData20;
							num17 = 300403;
							goto IL_0a1a;
						case 17:
							cultivationCharacterData = ((CultivationScriptComponent)(CS$<>8__locals32.scriptComp)).GetNextLiveCharacter((cfg.ip_character.IPCharacterEnum)((int)character.IP));
							if (cultivationCharacterData != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_01f4;
						case 36:
							list.Add(character);
							goto IL_034d;
						case 2:
						{
							CS$<>8__locals32.characterIP = character.IP;
							CS$<>8__locals32.dstLiveID = ((CultivationLiveData)(data)).ScheduleID;
							CS$<>8__locals32.scheduleID = ((CultivationComponent)(CS$<>8__locals32.comp)).GetScheduleID();
							CS$<>8__locals32.scheduleStage = ((CultivationComponent)(CS$<>8__locals32.comp)).GetScheduleStage();
							CS$<>8__locals32.handled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							PopupData popupData21 = new PopupData
							{
								Title = Lang.GetText((300131), (((byte)(0))) != 0)
							};
							if (!CS$<>8__locals32.hasLive)
							{
								popupData14 = popupData21;
								popupData12 = popupData21;
								num2 = 4;
							}
							else
							{
								popupData14 = popupData21;
								popupData12 = popupData21;
								num2 = 19;
							}
							continue;
						}
						case 14:
							if (CS$<>8__locals32.hasLive)
							{
								num2 = 28;
								continue;
							}
							goto IL_0598;
						case 41:
							popupData17 = popupData18;
							popupData19 = popupData20;
							num17 = 300134;
							goto IL_0a1a;
						case 16:
							if (!CS$<>8__locals32.hasLive)
							{
								num2 = 36;
								continue;
							}
							goto IL_034d;
						case 6:
							CS$<>8__locals32 = new <>c__DisplayClass62_0();
							CS$<>8__locals32.<>4__this = <>4__this;
							if (cultivationScheduleView._character != null)
							{
								num2 = 24;
								continue;
							}
							break;
						case 13:
						{
							string text6 = Lang.GetText((0x9DE8312 ^ 165287803), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num15 = 0;
							int num16 = 0;
							TraceRt.ViewEnter((172453388));
							UIHelper.ShowTips((string)(text6), (TipsMode)(num15), (num16));
							TraceRt.ViewExit();
							break;
						}
						case 29:
							((ETTask)(eTTask)).GetResult();
							break;
						case 33:
						{
							int count = list.Count;
							if (!CS$<>8__locals32.hasLive)
							{
								num5 = count;
								num2 = 11;
							}
							else
							{
								num5 = count;
								num2 = 5;
							}
							continue;
						}
						case 40:
						{
							string text5 = text;
							int num13 = ExprUtility.Multiply((-1691519837), (0));
							int num14 = 0;
							TraceRt.ViewEnter((292144433));
							UIHelper.ShowTips((string)(text5), (TipsMode)(num13), (num14));
							TraceRt.ViewExit();
							break;
						}
						case 27:
							num2 = ((!((CultivationScheduleView)(cultivationScheduleView)).CanCancelLive((CultivationCharacterData)(character), out text3)) ? 3 : 31);
							continue;
						case 20:
							CS$<>8__locals32.comp = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							CS$<>8__locals32.scheduleComp = ((CultivationComponent)(CS$<>8__locals32.comp)).ScheduleComp();
							CS$<>8__locals32.scriptComp = ((CultivationComponent)(CS$<>8__locals32.comp)).ScriptComp();
							character = cultivationScheduleView._character;
							CS$<>8__locals32.srcLiveID = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
							list = new List<CultivationCharacterData>(((CultivationScriptComponent)(CS$<>8__locals32.scriptComp)).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)(2)));
							num2 = ((CS$<>8__locals32.srcLiveID != ((CultivationLiveData)(data)).ScheduleID) ? 21 : 27);
							continue;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 37:
							popupData9 = popupData8;
							popupData10 = popupData7;
							num12 = 300133;
							goto IL_0a4c;
						case 12:
							eTTask = ((ETTask)(((CultivationScheduleView)(cultivationScheduleView)).SubmitLiveArrangement((CultivationCharacterData)(character), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (List<CultivationCharacterData>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0984;
						case 3:
						{
							string text2 = text3;
							int num10 = 0;
							int num11 = 0;
							TraceRt.ViewEnter((185155160));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num10), (num11));
							TraceRt.ViewExit();
							break;
						}
						case 21:
							num2 = ((!((CultivationScheduleView)(cultivationScheduleView)).CanArrangeLive((CultivationCharacterData)(character), (CultivationLiveData)(data), out text)) ? 9 : 1);
							continue;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0984;
						case 34:
							((ETTask)(eTTask)).GetResult();
							break;
						case 31:
							if (((CultivationScriptComponent)(CS$<>8__locals32.scriptComp)).GetLiveHostCharacter() == character)
							{
								num2 = 17;
								continue;
							}
							goto IL_01f4;
						case 24:
							if (data != null)
							{
								num2 = 20;
								continue;
							}
							break;
						case 15:
							if (list[0].IP != character.IP)
							{
								goto IL_0598;
							}
							goto IL_096c;
						case 39:
							{
								PopupData popupData = popupData2;
								popupData3.CancelLabel = Lang.GetText((num3), (((byte)(0))) != 0);
								popupData.PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525));
								popupData.Callback = OnLiveChangePopupClick;
								TraceRt.ViewEnter((459330355));
								UIHelper.ShowPopup((PopupData)(popupData));
								TraceRt.ViewExit();
								break;
							}
							IL_09b8:
							num7 = num6;
							num8 = num4;
							num2 = 23;
							continue;
							IL_0984:
							num2 = 29;
							continue;
							IL_0598:
							num2 = 18;
							continue;
							IL_09e8:
							obj = text4;
							popupData15 = popupData13;
							popupData16 = popupData11;
							num2 = 30;
							continue;
							IL_01f4:
							num2 = 12;
							continue;
							IL_0428:
							num2 = 34;
							continue;
							IL_096c:
							num2 = 33;
							continue;
							IL_034d:
							num2 = 0;
							continue;
							IL_0a1a:
							num9 = num17;
							popupData6 = popupData19;
							popupData5 = popupData17;
							num2 = 8;
							continue;
							IL_0a4c:
							num3 = num12;
							popupData3 = popupData10;
							popupData2 = popupData9;
							num2 = 39;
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
		private struct <OnCloseTween>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationScheduleView)(cultivationScheduleView)).CloseAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0097;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0097;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0097:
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
		private struct <OnConfirmAction>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 9);
					ETTask<bool> eTTask = default;
					CultivationScheduleComponent cultivationScheduleComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 7;
								break;
							}
							goto end_IL_0037;
						case 2:
						{
							string text2 = Lang.GetText((300661), (((byte)(0))) != 0);
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((-277930870), (-352274997))));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num2 = (((CultivationScheduleView)(cultivationScheduleView)).IsOnlyArrangedDate() ? 2 : 3);
							break;
						case 1:
							num2 = ((!((CultivationCharacterData)(cultivationScheduleView._character)).IsScheduledAny()) ? 0 : 6);
							break;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e7;
						default:
							if (cultivationScheduleView._character == null)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							break;
						case 7:
							((CultivationScheduleView)(cultivationScheduleView)).OnScheduleConfirmed();
							goto end_IL_0037;
						case 3:
							cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
							if (cultivationScheduleComponent == null)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						case 8:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							goto end_IL_0037;
						case 6:
						{
							CultivationNetworkComponent cultivationNetworkComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp();
							CultivationCharacterData[] array = new CultivationCharacterData[ExprUtility.Xor((-2097817526), (-2097817525))];
							array[ExprUtility.Multiply((-1691519837), (0))] = cultivationScheduleView._character;
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateArrange((IEnumerable<CultivationCharacterData>)(array), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_01e7;
						}
						case 0:
						{
							string text = Lang.GetText((1704961666 ^ 0x659B30FB), (((byte)(0))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Xor((-32300117), (-207148445))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 5:
							{
								num2 = (((CultivationScheduleComponent)(cultivationScheduleComponent)).IsAllCharacterScheduleConfirmed() ? 8 : 1);
								break;
							}
							IL_01e7:
							num2 = 12;
							break;
						}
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
		private struct <OnEventChangeHostAction>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CultivationChangeLiveHost evt_CultivationChangeLiveHost = new Evt_CultivationChangeLiveHost
							{
								HostCharacterIP = cultivationScheduleView._character.IP
							};
							TraceRt.ViewEnter((1493196938 ^ 0x4A4425CB));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationChangeLiveHost));
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateArrange((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0188;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (cultivationScheduleView._character == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0188;
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								string text = ZString.Format((string)(Lang.GetText((300905), (((byte)(0))) != 0)), (string)(cultivationScheduleView._character.Name));
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = 0;
								TraceRt.ViewEnter((ExprUtility.Add((-953946943), (1161051949))));
								UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							IL_0188:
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
		private struct <OnOpen>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationScheduleView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0053;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((CultivationScheduleView)(cultivationScheduleView)).OnOpen((cfg.Cultivation.ECharacterScheduleType)(1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0053;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0053:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationScheduleView <>4__this;

			public cfg.Cultivation.ECharacterScheduleType scheduleType;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0077;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationScheduleView._defalutOpenSubListType = scheduleType;
								((CultivationScheduleView)(cultivationScheduleView)).InitTopOptions();
								((CultivationScheduleView)(cultivationScheduleView)).ResetOptions();
								((CultivationScheduleView)(cultivationScheduleView)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0077:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).PlayTopOptionsShowAnim());
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0117;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0117;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									((CultivationScheduleView)(cultivationScheduleView)).OpenDefaultTopOption();
									break;
								}
								IL_0117:
								num2 = 2;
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
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <PlayLiveSubOptionsHideAnim>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			public int version;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <taskScope>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<taskScope>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 6 : 7);
						int num3 = default;
						Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								if ((UnityEngine.Object)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform) != (UnityEngine.Object)(null))
								{
									num2 = 0;
									break;
								}
								goto end_IL_0070;
							case 3:
								num3 += 1;
								goto IL_00ec;
							case 10:
								list.Add(((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).PlayHideAnimation());
								goto IL_00b1;
							case 0:
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								goto end_IL_0070;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ba;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								item_ScheduleSubLiveOption = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_ScheduleSubLiveOption != null)
								{
									num2 = 10;
									break;
								}
								goto IL_00b1;
							case 2:
								((ETTask)(eTTask)).GetResult();
								if (version == cultivationScheduleView._subOptionsVersion)
								{
									num2 = 8;
									break;
								}
								goto end_IL_0070;
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_00ba;
							case 5:
								num2 = ((num3 >= ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd) ? 4 : 9);
								break;
							default:
								{
									num3 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart;
									goto IL_00ec;
								}
								IL_00b1:
								num2 = 3;
								break;
								IL_00ec:
								num2 = 5;
								break;
								IL_00ba:
								num2 = 2;
								break;
							}
							continue;
							end_IL_0070:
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
									goto IL_02b8;
								}
								break;
							case 1:
								((IDisposable)<taskScope>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02b8:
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
					<taskScope>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<taskScope>5__2 = default;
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
		private struct <PlaySubOptionsHideAnim>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <taskScope>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int subOptionsVersion = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						((CultivationScheduleView)(cultivationScheduleView)).CancelTrainingSubOptionsPreparation();
						((CultivationScheduleView)(cultivationScheduleView)).CancelLiveSubOptionsPreparation();
						subOptionsVersion = cultivationScheduleView._subOptionsVersion;
						<taskScope>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 5 : 7);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).PlayTrainingSubOptionsHideAnim((subOptionsVersion)));
								goto IL_00e0;
							default:
								if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).gameObject)).activeInHierarchy)
								{
									num2 = 6;
									continue;
								}
								goto IL_0139;
							case 0:
								if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).gameObject)).activeInHierarchy)
								{
									num2 = 3;
									continue;
								}
								goto IL_00e0;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e6;
							case 6:
								list.Add(((CultivationScheduleView)(cultivationScheduleView)).PlayLiveSubOptionsHideAnim((subOptionsVersion)));
								goto IL_0139;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_01e6;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01e6:
								num2 = 1;
								continue;
								IL_00e0:
								num2 = 2;
								continue;
								IL_0139:
								num2 = 0;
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
									goto IL_0288;
								}
								break;
							case 1:
								((IDisposable)<taskScope>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0288:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<taskScope>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<taskScope>5__2 = default;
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
		private struct <PlayTopOptionsHideAnim>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 0);
						int num3 = default;
						ETTask eTTask = default;
						int num4 = default;
						Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_01be;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a9;
							case 1:
								num2 = ((num3 >= num4) ? 6 : 7);
								continue;
							default:
								num4 = ((Transform)(((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).Content)).childCount;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01be;
							case 8:
								list.Add(((Item_ScheduleTopOptionGroup)(item_ScheduleTopOptionGroup)).PlayHideAnimation());
								goto IL_010d;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00a9;
							case 7:
								item_ScheduleTopOptionGroup = ((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).GetItemByIndex((num3), (((byte)(1))) != 0);
								if (item_ScheduleTopOptionGroup != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_010d;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComTopOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
									break;
								}
								IL_00a9:
								num2 = 5;
								continue;
								IL_010d:
								num2 = 4;
								continue;
								IL_01be:
								num2 = 1;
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
									goto IL_027e;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_027e:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <PlayTopOptionsShowAnim>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private object <>u__1;

			private int <j>5__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 10 : 2);
					ETTask eTTask = default;
					Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(((CultivationScheduleView)(cultivationScheduleView)).WaitTopOptionsMatchCompleted())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_01f9;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <j>5__2;
							<j>5__2 = ExprUtility.Subtract((num3), (1));
							goto IL_01e1;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 9:
							if (<j>5__2 < ExprUtility.Multiply((-1691519837), (0)))
							{
								goto end_IL_0037;
							}
							num2 = 3;
							break;
						case 7:
							((UIBase)(item_ScheduleTopOptionGroup)).SetActive((((byte)(1))) != 0);
							((ETTask)(((Item_ScheduleTopOptionGroup)(item_ScheduleTopOptionGroup)).PlayShowAnimation())).Coroutine();
							goto IL_02e9;
						case 8:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComTopOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							<j>5__2 = ExprUtility.Subtract((((Transform)(((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).Content)).childCount), (1));
							goto IL_01e1;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0205;
						default:
							num2 = ((num != (1)) ? 4 : 11);
							break;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							item_ScheduleTopOptionGroup = ((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).GetItemByIndex((<j>5__2), (((byte)(1))) != 0);
							if (item_ScheduleTopOptionGroup != null)
							{
								num2 = 7;
								break;
							}
							goto IL_02e9;
						case 5:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									break;
								}
								goto IL_0205;
							}
							IL_01e1:
							num2 = 9;
							break;
							IL_0205:
							num2 = 0;
							break;
							IL_02e9:
							num2 = 5;
							break;
							IL_01f9:
							num2 = 8;
							break;
						}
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
		private struct <PlayTrainingSubOptionsHideAnim>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			public int version;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <taskScope>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<taskScope>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 8 : 4);
						int num3 = default;
						ETTask eTTask = default;
						Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_021e;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f3;
							case 1:
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							case 5:
								((ETTask)(eTTask)).GetResult();
								if (version == cultivationScheduleView._subOptionsVersion)
								{
									num2 = 3;
									continue;
								}
								break;
							case 2:
								item_ScheduleSubTrainingOption = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_ScheduleSubTrainingOption != null)
								{
									num2 = 9;
									continue;
								}
								goto IL_00f8;
							case 0:
								num2 = ((num3 >= ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemEnd) ? 7 : 2);
								continue;
							case 9:
								list.Add(((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption)).PlayHideAnimation());
								goto IL_00f8;
							case 10:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num3 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemStart;
								goto IL_021e;
							case 7:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_01f3;
							case 3:
								{
									if ((UnityEngine.Object)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform) != (UnityEngine.Object)(null))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								IL_021e:
								num2 = 0;
								continue;
								IL_01f3:
								num2 = 5;
								continue;
								IL_00f8:
								num2 = 6;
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
									goto IL_02ea;
								}
								break;
							case 0:
								((IDisposable)<taskScope>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02ea:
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
					<taskScope>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<taskScope>5__2 = default;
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
		private struct <PrepareLiveSubOptionsAsync>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			public CancellationTokenSource cancellation;

			private int <version>5__2;

			private CultivationCharacterData <character>5__3;

			private CancellationToken <cancellationToken>5__4;

			private IInteractionBlockScope <guideBlock>5__5;

			private int <layoutStart>5__6;

			private int <layoutEnd>5__7;

			private Vector2 <layoutSize>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 0;
						ref <PrepareLiveSubOptionsAsync>d__70 reference2 = default;
						object obj2 = default;
						ref <PrepareLiveSubOptionsAsync>d__70 reference3 = default;
						while (true)
						{
							ref <PrepareLiveSubOptionsAsync>d__70 reference;
							object obj;
							switch (num2)
							{
							case 3:
								reference = ref reference2;
								obj = null;
								goto IL_00d8;
							case 2:
								break;
							default:
								<version>5__2 = cultivationScheduleView._subOptionsVersion;
								<character>5__3 = cultivationScheduleView._character;
								<cancellationToken>5__4 = cancellation.Token;
								if (GuideTriggerService.RunningGuideId != 2000001)
								{
									reference2 = ref this;
									num2 = 3;
								}
								else
								{
									reference2 = ref this;
									num2 = 1;
								}
								continue;
							case 1:
								{
									reference = ref reference2;
									obj = InteractionBlock.Acquire();
									goto IL_00d8;
								}
								IL_00d8:
								obj2 = obj;
								reference3 = ref reference;
								num2 = 2;
								continue;
							}
							break;
						}
						reference3.<guideBlock>5__5 = (IInteractionBlockScope)obj2;
					}
					try
					{
						int num2 = ((num != 0) ? 28 : 7);
						Item_ScheduleSubLiveOption item_ScheduleSubLiveOption3 = default;
						int num4 = default;
						int num6 = default;
						CultivationScheduleComponent cultivationScheduleComponent = default;
						NewbieGuideComponent newbieGuideComponent = default;
						bool flag2 = default;
						Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = default;
						int num5 = default;
						ETTask eTTask = default;
						float num3 = default;
						Item_ScheduleSubLiveOption item_ScheduleSubLiveOption2 = default;
						bool flag = default;
						while (true)
						{
							CultivationScheduleComponent cultivationScheduleComponent2;
							switch (num2)
							{
							case 33:
								item_ScheduleSubLiveOption3 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).GetItemByIndex((num4), (((byte)(0))) != 0);
								if (item_ScheduleSubLiveOption3 != null)
								{
									num2 = 22;
									continue;
								}
								goto IL_05e1;
							case 2:
								num6 = ExprUtility.Add((num6), (1));
								goto IL_0677;
							case 10:
								cultivationScheduleComponent2 = cultivationScheduleComponent;
								cultivationScheduleView._liveDatas = new List<CultivationLiveData>();
								goto IL_0a6d;
							case 0:
								num6 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart;
								goto IL_0677;
							case 29:
							{
								cultivationScheduleView._liveSubOptionsPreparing = (byte)(0) != 0;
								cultivationScheduleView._liveSubOptionsCancellation = null;
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).alpha = (1908845755);
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).interactable = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).blocksRaycasts = (((byte)(1))) != 0;
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((CultivationScheduleView)(cultivationScheduleView)).ScrollToSelectedItem((cfg.Cultivation.ECharacterScheduleType)(2));
								NewbieGuideComponent newbieGuideComponent2 = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
								if (newbieGuideComponent2 == null)
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 20;
								}
								else
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 5;
								}
								continue;
							}
							case 5:
								((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("GuideCompleteKey_WaitSubScheduleOptionExpand"));
								break;
							case 20:
								break;
							case 34:
								if (<character>5__3 == cultivationScheduleView._character)
								{
									num2 = 25;
									continue;
								}
								goto IL_0228;
							case 31:
								flag2 = (byte)(1) != 0;
								num4 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart;
								goto IL_04ec;
							case 16:
								num2 = ((num6 >= ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd) ? 29 : 30);
								continue;
							case 14:
								item_ScheduleSubLiveOption = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).GetItemByIndex((num5), (((byte)(0))) != 0);
								if (item_ScheduleSubLiveOption == null)
								{
									break;
								}
								num2 = 8;
								continue;
							case 22:
								if (!((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption3)).IsContentReady)
								{
									goto IL_05e1;
								}
								num2 = 19;
								continue;
							case 8:
								if (!((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).IsContentMatching)
								{
									num2 = 9;
									continue;
								}
								goto IL_084a;
							case 17:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 26:
								if ((<layoutSize>5__8) == (((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).sizeDelta))
								{
									num2 = 31;
									continue;
								}
								goto IL_0803;
							case 40:
								if ((UnityEngine.Object)(cultivationScheduleView.OwnerGameObject) != (UnityEngine.Object)(null))
								{
									num2 = 35;
									continue;
								}
								goto IL_0228;
							case 18:
								if (((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).IsContentMatching)
								{
									num2 = 36;
									continue;
								}
								goto IL_07de;
							case 25:
								if (((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption == 2)
								{
									num2 = 40;
									continue;
								}
								goto IL_0228;
							case 6:
								flag2 = (byte)(0) != 0;
								goto IL_032e;
							case 11:
								num3 = Mathf.Max((num3), (((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).PreviewWidth));
								num5 += 1;
								goto IL_08b1;
							case 1:
								if (<version>5__2 == cultivationScheduleView._subOptionsVersion)
								{
									num2 = 34;
									continue;
								}
								goto IL_0228;
							case 13:
								((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption2)).ShowPreparedContent();
								goto IL_033a;
							case 36:
								flag = (byte)(1) != 0;
								goto IL_07de;
							case 21:
								((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationLiveData>)(cultivationScheduleView._liveDatas), (Func<CultivationLiveData, bool>)(null));
								((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).sizeDelta = (new Vector2(cultivationScheduleView._liveSubOptionsBaseWidth, 1166700778));
								((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).SetDataRefresh((IList<CultivationLiveData>)(cultivationScheduleView._liveDatas));
								<layoutStart>5__6 = -1;
								<layoutEnd>5__7 = -1;
								<layoutSize>5__8 = Vector2.zero;
								goto IL_04f8;
							case 32:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 17;
									continue;
								}
								goto IL_0951;
							case 37:
								if (<layoutEnd>5__7 == ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd)
								{
									num2 = 26;
									continue;
								}
								goto IL_0803;
							default:
								cultivationScheduleView._liveSubOptionsCanvasGroup = ((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).GetOrAddComponent<CanvasGroup>();
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).alpha = (1913848805);
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).interactable = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((CanvasGroup)(cultivationScheduleView._liveSubOptionsCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								cultivationScheduleComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
								if (cultivationScheduleView._liveDatas == null)
								{
									cultivationScheduleComponent = cultivationScheduleComponent2;
									num2 = 10;
									continue;
								}
								goto IL_0a6d;
							case 4:
								if (num5 < ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd)
								{
									num2 = 14;
								}
								else
								{
									num2 = (flag ? 23 : 12);
								}
								continue;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0951;
							case 19:
								num4 += 1;
								goto IL_04ec;
							case 39:
								if (!<cancellationToken>5__4.IsCancellationRequested)
								{
									num2 = 1;
									continue;
								}
								goto IL_0228;
							case 9:
								if (!((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).IsContentReady)
								{
									break;
								}
								goto IL_084a;
							case 23:
								<layoutStart>5__6 = -1;
								goto IL_03da;
							case 27:
								<layoutStart>5__6 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart;
								<layoutEnd>5__7 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd;
								<layoutSize>5__8 = ((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).sizeDelta;
								goto IL_03da;
							case 30:
								item_ScheduleSubLiveOption2 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).GetItemByIndex((num6), (((byte)(0))) != 0);
								if (item_ScheduleSubLiveOption2 != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_033a;
							case 38:
								((ETTask)(eTTask)).GetResult();
								goto IL_04f8;
							case 24:
								flag = (byte)(0) != 0;
								num3 = 1913848805;
								num5 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart;
								goto IL_08b1;
							case 15:
								if (num4 < ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemEnd)
								{
									num2 = 33;
									continue;
								}
								goto IL_032e;
							case 12:
								((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).sizeDelta = (new Vector2(ExprUtility.Add((cultivationScheduleView._liveSubOptionsBaseWidth), (num3)), ((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).sizeDelta.y));
								((CultivationScheduleView)(cultivationScheduleView)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2LoopVerticalScrollRect), (RectTransform)(cultivationScheduleView._liveSubOptionsTarget));
								Canvas.ForceUpdateCanvases();
								if (<layoutStart>5__6 == ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(cultivationScheduleView._subLiveOptionsLoop)).ItemStart)
								{
									num2 = 37;
									continue;
								}
								goto IL_0803;
							case 35:
								if (((GameObject)(cultivationScheduleView.OwnerGameObject)).activeInHierarchy)
								{
									num2 = 24;
									continue;
								}
								goto IL_0228;
							case 3:
								{
									<layoutSize>5__8 = default;
									break;
								}
								IL_05e1:
								num2 = 6;
								continue;
								IL_084a:
								num2 = 18;
								continue;
								IL_03da:
								num2 = 32;
								continue;
								IL_0a6d:
								cultivationScheduleComponent = cultivationScheduleComponent2;
								num2 = 21;
								continue;
								IL_04ec:
								num2 = 15;
								continue;
								IL_0951:
								num2 = 38;
								continue;
								IL_04f8:
								num2 = 39;
								continue;
								IL_033a:
								num2 = 2;
								continue;
								IL_08b1:
								num2 = 4;
								continue;
								IL_032e:
								if (flag2)
								{
									num2 = 0;
									continue;
								}
								goto IL_0803;
								IL_0677:
								num2 = 16;
								continue;
								IL_0228:
								num2 = 3;
								continue;
								IL_07de:
								num2 = 11;
								continue;
								IL_0803:
								num2 = 27;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						IInteractionBlockScope interactionBlockScope = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								cancellation.Dispose();
								goto end_IL_0aaf;
							case 1:
								num2 = 5;
								break;
							default:
								if (num < 0)
								{
									num2 = 4;
									break;
								}
								goto end_IL_0aaf;
							case 3:
								((CultivationScheduleView)(cultivationScheduleView)).CancelLiveSubOptionsPreparation();
								((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption = (-1);
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleTopOptionChange
								{
									TopOption = ((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption
								}));
								goto IL_0b66;
							case 4:
							{
								IInteractionBlockScope interactionBlockScope2 = <guideBlock>5__5;
								if (interactionBlockScope2 == null)
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 1;
								}
								else
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 6;
								}
								break;
							}
							case 5:
								if (cultivationScheduleView._liveSubOptionsCancellation == cancellation)
								{
									num2 = 3;
									break;
								}
								goto IL_0b66;
							case 6:
								{
									interactionBlockScope.Dispose();
									goto case 1;
								}
								IL_0b66:
								num2 = 0;
								break;
							}
							continue;
							end_IL_0aaf:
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
					<character>5__3 = null;
					<cancellationToken>5__4 = default;
					<guideBlock>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<character>5__3 = null;
				<cancellationToken>5__4 = default;
				<guideBlock>5__5 = null;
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
		private struct <PrepareTrainingSubOptionsAsync>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			public CancellationTokenSource cancellation;

			public RectTransform target;

			private int <version>5__2;

			private CultivationCharacterData <character>5__3;

			private CancellationToken <cancellationToken>5__4;

			private IInteractionBlockScope <guideBlock>5__5;

			private int <layoutStart>5__6;

			private int <layoutEnd>5__7;

			private float <layoutHeight>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 2;
						ref <PrepareTrainingSubOptionsAsync>d__93 reference2 = default;
						object obj2 = default;
						ref <PrepareTrainingSubOptionsAsync>d__93 reference3 = default;
						while (true)
						{
							ref <PrepareTrainingSubOptionsAsync>d__93 reference;
							object obj;
							switch (num2)
							{
							case 0:
								reference = ref reference2;
								obj = null;
								goto IL_00d8;
							default:
								<version>5__2 = cultivationScheduleView._subOptionsVersion;
								<character>5__3 = cultivationScheduleView._character;
								<cancellationToken>5__4 = cancellation.Token;
								if (GuideTriggerService.RunningGuideId != 2000001)
								{
									reference2 = ref this;
									num2 = 0;
								}
								else
								{
									reference2 = ref this;
									num2 = 3;
								}
								continue;
							case 3:
								reference = ref reference2;
								obj = InteractionBlock.Acquire();
								goto IL_00d8;
							case 1:
								break;
								IL_00d8:
								obj2 = obj;
								reference3 = ref reference;
								num2 = 1;
								continue;
							}
							break;
						}
						reference3.<guideBlock>5__5 = (IInteractionBlockScope)obj2;
					}
					try
					{
						int num2 = ((num == 0) ? 0 : 9);
						bool flag = default;
						int num4 = default;
						CultivationScheduleComponent cultivationScheduleComponent2 = default;
						ETTask eTTask = default;
						int num3 = default;
						Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = default;
						NewbieGuideComponent newbieGuideComponent = default;
						Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption2 = default;
						while (true)
						{
							CultivationScheduleComponent cultivationScheduleComponent;
							switch (num2)
							{
							case 13:
								if (((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption == 4)
								{
									num2 = 28;
									continue;
								}
								break;
							case 32:
								flag = (byte)(0) != 0;
								num4 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemStart;
								goto IL_0501;
							case 10:
								if (num4 < ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemEnd)
								{
									num2 = 3;
								}
								else
								{
									num2 = (flag ? 33 : 27);
								}
								continue;
							default:
								cultivationScheduleView._trainingSubOptionsCanvasGroup = ((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).GetOrAddComponent<CanvasGroup>();
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).alpha = (1913848805);
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).interactable = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_2RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
								if (cultivationScheduleView._trainingDatas == null)
								{
									cultivationScheduleComponent2 = cultivationScheduleComponent;
									num2 = 15;
									continue;
								}
								goto IL_08fd;
							case 15:
								cultivationScheduleComponent = cultivationScheduleComponent2;
								cultivationScheduleView._trainingDatas = new List<CultivationTrainingData>();
								goto IL_08fd;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_08a4;
							case 17:
								flag = (byte)(1) != 0;
								goto IL_0189;
							case 18:
								if (<version>5__2 == cultivationScheduleView._subOptionsVersion)
								{
									num2 = 26;
									continue;
								}
								break;
							case 26:
								if (<character>5__3 == cultivationScheduleView._character)
								{
									num2 = 13;
									continue;
								}
								break;
							case 2:
								num3 += 1;
								goto IL_07cc;
							case 19:
								((CultivationScheduleComponent)(cultivationScheduleComponent2)).GetScheduleList((List<CultivationTrainingData>)(cultivationScheduleView._trainingDatas), (Func<CultivationTrainingData, bool>)(null));
								((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).sizeDelta = (new Vector2(((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).sizeDelta.x, 1166700778));
								((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).SetDataRefresh((IList<CultivationTrainingData>)(cultivationScheduleView._trainingDatas));
								<layoutStart>5__6 = -1;
								<layoutEnd>5__7 = -1;
								<layoutHeight>5__8 = 943836882;
								goto IL_066e;
							case 1:
								break;
							case 14:
								num3 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemStart;
								goto IL_07cc;
							case 20:
								if (!((GameObject)(cultivationScheduleView.OwnerGameObject)).activeInHierarchy)
								{
									break;
								}
								num2 = 32;
								continue;
							case 3:
								item_ScheduleSubTrainingOption = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).GetItemByIndex((num4), (((byte)(0))) != 0);
								if (item_ScheduleSubTrainingOption == null)
								{
									break;
								}
								num2 = 12;
								continue;
							case 11:
								if (!<cancellationToken>5__4.IsCancellationRequested)
								{
									num2 = 18;
									continue;
								}
								break;
							case 25:
								num4 = ExprUtility.Add((num4), (1));
								goto IL_0501;
							case 28:
								if ((UnityEngine.Object)(cultivationScheduleView.OwnerGameObject) != (UnityEngine.Object)(null))
								{
									num2 = 20;
									continue;
								}
								break;
							case 22:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
							{
								cultivationScheduleView._trainingSubOptionsPreparing = (byte)(0) != 0;
								cultivationScheduleView._trainingSubOptionsCancellation = null;
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).alpha = (1908845755);
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).interactable = (((byte)(1))) != 0;
								((CanvasGroup)(cultivationScheduleView._trainingSubOptionsCanvasGroup)).blocksRaycasts = (((byte)(1))) != 0;
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((CultivationScheduleView)(cultivationScheduleView)).ScrollToSelectedItem((cfg.Cultivation.ECharacterScheduleType)(4));
								NewbieGuideComponent newbieGuideComponent2 = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
								if (newbieGuideComponent2 == null)
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 1;
								}
								else
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 23;
								}
								continue;
							}
							case 31:
								item_ScheduleSubTrainingOption2 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_ScheduleSubTrainingOption2 != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_07f5;
							case 5:
								if (((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption)).IsContentMatching)
								{
									num2 = 17;
									continue;
								}
								goto IL_0189;
							case 30:
								num2 = ((num3 >= ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemEnd) ? 4 : 31);
								continue;
							case 12:
								if (!((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption)).IsContentMatching)
								{
									num2 = 8;
									continue;
								}
								goto IL_055b;
							case 24:
								<layoutStart>5__6 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemStart;
								<layoutEnd>5__7 = ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemEnd;
								<layoutHeight>5__8 = ((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).sizeDelta.y;
								goto IL_04e9;
							case 6:
								((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption2)).ShowPreparedContent();
								goto IL_07f5;
							case 33:
								<layoutStart>5__6 = -1;
								goto IL_04e9;
							case 23:
								((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("GuideCompleteKey_WaitSubScheduleOptionExpand"));
								break;
							case 29:
								if (Mathf.Approximately((<layoutHeight>5__8), (((RectTransform)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1RectTransform)).sizeDelta.y)))
								{
									num2 = 14;
									continue;
								}
								goto IL_0624;
							case 21:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 22;
									continue;
								}
								goto IL_08a4;
							case 27:
								((CultivationScheduleView)(cultivationScheduleView)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(cultivationScheduleView)).u_ComSubOptions_1LoopVerticalScrollRect), (RectTransform)(target));
								Canvas.ForceUpdateCanvases();
								if (<layoutStart>5__6 == ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemStart)
								{
									num2 = 16;
									continue;
								}
								goto IL_0624;
							case 16:
								if (<layoutEnd>5__7 == ((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(cultivationScheduleView._subTrainingOptionsLoop)).ItemEnd)
								{
									num2 = 29;
									continue;
								}
								goto IL_0624;
							case 8:
								if (!((Item_ScheduleSubTrainingOption)(item_ScheduleSubTrainingOption)).IsContentReady)
								{
									break;
								}
								goto IL_055b;
							case 7:
								{
									((ETTask)(eTTask)).GetResult();
									goto IL_066e;
								}
								IL_07cc:
								num2 = 30;
								continue;
								IL_0624:
								num2 = 24;
								continue;
								IL_04e9:
								num2 = 21;
								continue;
								IL_055b:
								num2 = 5;
								continue;
								IL_0501:
								num2 = 10;
								continue;
								IL_0189:
								num2 = 25;
								continue;
								IL_07f5:
								num2 = 2;
								continue;
								IL_08a4:
								num2 = 7;
								continue;
								IL_08fd:
								cultivationScheduleComponent2 = cultivationScheduleComponent;
								num2 = 19;
								continue;
								IL_066e:
								num2 = 11;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						IInteractionBlockScope interactionBlockScope = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num2 = 6;
								continue;
							case 5:
							{
								IInteractionBlockScope interactionBlockScope2 = <guideBlock>5__5;
								if (interactionBlockScope2 == null)
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 4;
								}
								else
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 3;
								}
								continue;
							}
							case 1:
								cancellation.Dispose();
								goto end_IL_0933;
							default:
								if (num < 0)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_0933;
							case 6:
								if (cultivationScheduleView._trainingSubOptionsCancellation == cancellation)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								((CultivationScheduleView)(cultivationScheduleView)).CancelTrainingSubOptionsPreparation();
								((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption = (-1);
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleTopOptionChange
								{
									TopOption = ((CultivationScheduleView)(cultivationScheduleView)).SelectTopOption
								}));
								break;
							case 3:
								interactionBlockScope.Dispose();
								goto case 4;
							}
							num2 = 1;
							continue;
							end_IL_0933:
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
					<character>5__3 = null;
					<cancellationToken>5__4 = default;
					<guideBlock>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<character>5__3 = null;
				<cancellationToken>5__4 = default;
				<guideBlock>5__5 = null;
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
		private struct <SubmitLiveArrangement>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<CultivationCharacterData> liveCharacters;

			public CultivationCharacterData character;

			public int liveID;

			public bool multiChange;

			public bool transferAll;

			public CultivationScheduleView <>4__this;

			private Scene <scene>5__2;

			private CultivationScriptComponent <scriptComp>5__3;

			private CultivationScheduleComponent <scheduleComp>5__4;

			private List<(CultivationCharacterData Character, int LiveID, bool IsHost, bool IsConfirmed, int RestID)> <records>5__5;

			private Dictionary<CultivationCharacterData, (int LiveID, bool IsHost, int RestID)> <submittedRecords>5__6;

			private bool <succeeded>5__7;

			private bool <restCanceled>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					CultivationComponent cultivationComponent = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<scene>5__2 = YIUIComponent.ClientScene;
						cultivationComponent = ((Entity)(<scene>5__2)).CultivationComp();
						<scriptComp>5__3 = ((CultivationComponent)(cultivationComponent)).ScriptComp();
						<scheduleComp>5__4 = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
						<records>5__5 = new List<(CultivationCharacterData, int, bool, bool, int)>();
						<submittedRecords>5__6 = new Dictionary<CultivationCharacterData, (int, bool, int)>();
						List<CultivationCharacterData>.Enumerator enumerator = liveCharacters.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
								int num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00bb;
										}
										num2 = 1;
										continue;
									}
									CultivationCharacterData current = enumerator.Current;
									<records>5__5.Add((current, ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)), ((CultivationCharacterData)(current)).GetLiveHostFlag(), current.IsScheduleConfirmed, ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8))));
									goto IL_0120;
									continue;
									end_IL_00bb:
									break;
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
										goto IL_015d;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_015d:
								num2 = 0;
							}
						}
						switch (0)
						{
						}
						<succeeded>5__7 = (byte)(0) != 0;
						<restCanceled>5__8 = (byte)(0) != 0;
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							Evt_CultivationSelectLive evt_CultivationSelectLive = new Evt_CultivationSelectLive
							{
								CharacterIP = character.IP,
								LiveID = liveID,
								MultiChange = multiChange,
								TransferAll = transferAll,
								CancelRest = ((uint)liveID > (uint)(0))
							};
							TraceRt.ViewEnter((ExprUtility.Xor((681170316), (847573759))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationSelectLive));
							TraceRt.ViewExit();
							List<CultivationCharacterData>.Enumerator enumerator = liveCharacters.GetEnumerator();
							try
							{
								while (true)
								{
									IL_031e:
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
											goto end_IL_02ac;
										}
										CultivationCharacterData current2 = enumerator.Current;
										<submittedRecords>5__6.Add(current2, (((CultivationCharacterData)(current2)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)), ((CultivationCharacterData)(current2)).GetLiveHostFlag(), ((CultivationCharacterData)(current2)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8))));
										goto IL_031e;
										continue;
										end_IL_02ac:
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
							switch (0)
							{
							}
							List<(CultivationCharacterData, int, bool, bool, int)>.Enumerator enumerator2 = <records>5__5.GetEnumerator();
							try
							{
								(CultivationCharacterData, int, bool, bool, int) current3 = default;
								int num3 = default;
								int num4 = default;
								(int, bool, int) tuple = default;
								int num6 = default;
								while (true)
								{
									IL_0517:
									num2 = 1;
									while (true)
									{
										int num5;
										switch (num2)
										{
										case 9:
											if (current3.Item1 != character)
											{
												num2 = 11;
												continue;
											}
											goto IL_05cb;
										case 17:
										{
											string text = Lang.GetText((300138), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											int num7 = 0;
											int num8 = 0;
											TraceRt.ViewEnter((455047630));
											UIHelper.ShowTips((string)(text), (TipsMode)(num7), (num8));
											TraceRt.ViewExit();
											goto end_IL_01d1;
										}
										case 10:
											if (current3.Item1 == character)
											{
												num2 = 18;
												continue;
											}
											goto IL_05ee;
										case 5:
											if (!transferAll)
											{
												num2 = 15;
												continue;
											}
											goto IL_066e;
										case 4:
											num3 = 0;
											goto IL_0489;
										case 18:
											num4 = liveID;
											goto IL_05ee;
										case 1:
											if (enumerator2.MoveNext())
											{
												num2 = 2;
												continue;
											}
											goto end_IL_03a9;
										case 19:
											if (!transferAll)
											{
												num2 = 0;
												continue;
											}
											goto IL_05d7;
										case 0:
											if (current3.Item1 != character)
											{
												num2 = 6;
												continue;
											}
											goto IL_05d7;
										default:
											current3 = enumerator2.Current;
											num4 = current3.Item2;
											num2 = (multiChange ? 19 : 10);
											continue;
										case 3:
											tuple = <submittedRecords>5__6[current3.Item1];
											if (tuple.Item1 == num4)
											{
												num2 = 16;
												continue;
											}
											goto IL_062f;
										case 7:
											num4 = num6;
											goto IL_05ee;
										case 12:
											num3 = current3.Item5;
											if (liveID != 0)
											{
												num2 = 9;
												continue;
											}
											goto IL_0489;
										case 6:
											num5 = 0;
											goto IL_06d5;
										case 8:
											if (multiChange)
											{
												num2 = 5;
												continue;
											}
											goto IL_066e;
										case 13:
											if (current3.Item5 != num3)
											{
												num2 = 14;
												continue;
											}
											break;
										case 11:
											if (!(multiChange & transferAll))
											{
												goto IL_0489;
											}
											goto IL_05cb;
										case 15:
											if (tuple.Item2 != (current3.Item1 == character))
											{
												goto IL_062f;
											}
											goto IL_066e;
										case 14:
											<restCanceled>5__8 = (byte)(1) != 0;
											break;
										case 16:
											{
												if (tuple.Item3 == num3)
												{
													num2 = 8;
													continue;
												}
												goto IL_062f;
											}
											IL_0489:
											num2 = 3;
											continue;
											IL_062f:
											num2 = 17;
											continue;
											IL_066e:
											num2 = 13;
											continue;
											IL_05cb:
											num2 = 4;
											continue;
											IL_05ee:
											num2 = 12;
											continue;
											IL_05d7:
											num5 = liveID;
											goto IL_06d5;
											IL_06d5:
											num6 = num5;
											num2 = 7;
											continue;
										}
										goto IL_0517;
										continue;
										end_IL_03a9:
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
									case 1:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
							num2 = 4;
						}
						else
						{
							num2 = 5;
						}
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
							{
								string text2 = Lang.GetText((300667), (((byte)(0))) != 0);
								int num9 = 0;
								int num10 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((505926168));
								UIHelper.ShowTips((string)(text2), (TipsMode)(num9), (num10));
								TraceRt.ViewExit();
								goto end_IL_0736;
							}
							case 6:
								cultivationScheduleView._scheduleLiveID = liveID;
								break;
							case 5:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_07f0;
							case 3:
								if (cultivationScheduleView._character.IP == character.IP)
								{
									num2 = 6;
									continue;
								}
								break;
							default:
								if (cultivationScheduleView._character != null)
								{
									num2 = 3;
									continue;
								}
								break;
							case 2:
								eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateArrange((IEnumerable<CultivationCharacterData>)(liveCharacters), (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_07f0;
							case 7:
							{
								bool flag = ((ETTask<bool>)(eTTask)).GetResult();
								<succeeded>5__7 = flag;
								if (ExprUtility.And((<succeeded>5__7 ? 1 : 0), (<restCanceled>5__8 ? 1 : 0)) != 0)
								{
									num2 = 0;
									continue;
								}
								goto end_IL_0736;
							}
							case 1:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_07f0:
								num2 = 7;
								continue;
							}
							num2 = 2;
							continue;
							end_IL_0736:
							break;
						}
						end_IL_01d1:;
					}
					finally
					{
						int num2 = 0;
						(CultivationCharacterData, int, bool, bool, int) current4 = default;
						(int, bool, int) value = default;
						CultivationCharacterScheduleChangeInfo item = default;
						CultivationCharacterScheduleChangeInfo item2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (!<succeeded>5__7)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
							{
								List<CultivationCharacterScheduleChangeInfo> list = new List<CultivationCharacterScheduleChangeInfo>();
								List<(CultivationCharacterData, int, bool, bool, int)>.Enumerator enumerator2 = <records>5__5.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0a28:
										num2 = 5;
										while (true)
										{
											switch (num2)
											{
											case 8:
												if (((CultivationCharacterData)(current4.Item1)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8)) == value.Item3)
												{
													num2 = 9;
													continue;
												}
												break;
											case 2:
												list.Add(item);
												goto IL_0ad7;
											case 5:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_09b1;
												}
												num2 = 10;
												continue;
											case 1:
												if (((CultivationScheduleComponent)(<scheduleComp>5__4)).ScheduleTarget((CultivationCharacterData)(current4.Item1), (cfg.Cultivation.ECharacterScheduleType)(8), (current4.Item5), out item2))
												{
													num2 = 11;
													continue;
												}
												goto IL_0abf;
											case 9:
												if (!((CultivationCharacterData)(current4.Item1)).IsSameAsServer())
												{
													num2 = 0;
													continue;
												}
												break;
											case 4:
												current4.Item1.IsScheduleConfirmed = current4.Item4;
												break;
											case 11:
												list.Add(item2);
												goto IL_0abf;
											default:
												current4 = enumerator2.Current;
												if (((CultivationScriptComponent)(<scriptComp>5__3)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)current4.Item1.IP)) == current4.Item1)
												{
													num2 = 3;
													continue;
												}
												break;
											case 7:
												if (((CultivationCharacterData)(current4.Item1)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)) == value.Item1)
												{
													num2 = 6;
													continue;
												}
												break;
											case 6:
												if (((CultivationCharacterData)(current4.Item1)).GetLiveHostFlag() == value.Item2)
												{
													num2 = 8;
													continue;
												}
												break;
											case 3:
												if (<submittedRecords>5__6.TryGetValue(current4.Item1, out value))
												{
													num2 = 7;
													continue;
												}
												break;
											case 0:
												{
													if (((CultivationScheduleComponent)(<scheduleComp>5__4)).ScheduleLive((CultivationCharacterData)(current4.Item1), (current4.Item2), ((current4.Item3 ? ((byte)1) : ((byte)0))) != 0, out item))
													{
														num2 = 2;
														continue;
													}
													goto IL_0ad7;
												}
												IL_0ad7:
												num2 = 1;
												continue;
												IL_0abf:
												num2 = 4;
												continue;
											}
											goto IL_0a28;
											continue;
											end_IL_09b1:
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
										case 1:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (cultivationScheduleView._character != null)
										{
											num2 = 3;
											continue;
										}
										break;
									default:
										if (list.Count > 0)
										{
											num2 = 2;
											continue;
										}
										goto IL_0cd6;
									case 2:
									{
										EventDispatcherComponent eventDispatcherComponent = ((Entity)(<scene>5__2)).GetComponent<EventDispatcherComponent>();
										Evt_CultivationCharacterScheduleChanged evt_CultivationCharacterScheduleChanged = default;
										((Evt_CultivationCharacterScheduleChanged*)((nint)(&evt_CultivationCharacterScheduleChanged)))->ChangeInfos = (List<CultivationCharacterScheduleChangeInfo>)(list);
										((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationCharacterScheduleChanged));
										goto IL_0cd6;
									}
									case 3:
										{
											((CultivationScheduleView)(cultivationScheduleView)).UpdateLiveID();
											break;
										}
										IL_0cd6:
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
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
					<scene>5__2 = null;
					<scriptComp>5__3 = null;
					<scheduleComp>5__4 = null;
					<records>5__5 = null;
					<submittedRecords>5__6 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<scriptComp>5__3 = null;
				<scheduleComp>5__4 = null;
				<records>5__5 = null;
				<submittedRecords>5__6 = null;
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
		private struct <WaitTopOptionsMatchCompleted>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleView cultivationScheduleView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 4 : 2);
						ETTask eTTask = default;
						int num3 = default;
						Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a0;
							case 8:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_01c1;
							case 7:
								list.Add(((Item_ScheduleTopOptionGroup)(item_ScheduleTopOptionGroup)).WaitMatchCompleted());
								goto IL_0144;
							case 3:
								item_ScheduleTopOptionGroup = ((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).GetItemByIndex((num3), (((byte)(1))) != 0);
								if (item_ScheduleTopOptionGroup != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_0144;
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00a0;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01c1;
							case 6:
								num2 = ((num3 >= ((Transform)(((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(cultivationScheduleView._topOptionsLoop)).Content)).childCount) ? 1 : 3);
								continue;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01c1:
								num2 = 6;
								continue;
								IL_00a0:
								num2 = 5;
								continue;
								IL_0144:
								num2 = 8;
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
									goto IL_027f;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_027f:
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		private List<List<IScheduleDetailData>> _scheduleGroupList = new List<List<IScheduleDetailData>>();

		private const int UnselectTopOption = -1;

		private int _selectTopOption = -1;

		private int _subOptionsVersion;

		private cfg.Cultivation.ECharacterScheduleType _defalutOpenSubListType = (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Xor((-2097817526), (-2097817525));

		private float _topOptionFreeHeight;

		private const long TopOptionHideIntervalMs = 50L;

		private YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup> _topOptionsLoop;

		private CultivationCharacterData _character;

		private List<CultivationLiveData> _liveDatas;

		private YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption> _subLiveOptionsLoop;

		private const int UnselectedLiveID = 0;

		private int _scheduleLiveID;

		private CancellationTokenSource _liveSubOptionsCancellation;

		private bool _liveSubOptionsPreparing;

		private CanvasGroup _liveSubOptionsCanvasGroup;

		private RectTransform _liveSubOptionsTarget;

		private float _liveSubOptionsBaseWidth;

		private readonly Vector3[] _itemWorldCorners = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		private const float ItemFullyVisibleTolerance = 0.5f;

		private List<CultivationTrainingData> _trainingDatas;

		private YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption> _subTrainingOptionsLoop;

		private const int UnselectedTrainingID = 0;

		private int _scheduleTrainingID;

		private CancellationTokenSource _trainingSubOptionsCancellation;

		private bool _trainingSubOptionsPreparing;

		private CanvasGroup _trainingSubOptionsCanvasGroup;

		private int SelectTopOption
		{
			get
			{
				return _selectTopOption;
			}
			set
			{
				_selectTopOption = value;
				((CultivationScheduleView)(this)).UpdateLiveHostButton();
			}
		}

		private IScheduleDetailData GetScheduleData(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 5;
			List<CultivationDateData> list = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			List<CultivationRestData> list4 = default;
			List<CultivationTrainingData> list3 = default;
			List<CultivationLiveData> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)16)
					{
						break;
					}
					num = 12;
					continue;
				case 12:
					list = new List<CultivationDateData>();
					((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationDateData>)(list), (Func<CultivationDateData, bool>)(null));
					if (list.Count > 0)
					{
						num = 8;
						continue;
					}
					return null;
				case 4:
					list4 = new List<CultivationRestData>();
					((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationRestData>)(list4), (Func<CultivationRestData, bool>)(null));
					if (list4.Count > 0)
					{
						num = 2;
						continue;
					}
					return null;
				case 6:
					return list3[0];
				case 3:
					num = ((scheduleType != (cfg.Cultivation.ECharacterScheduleType)2) ? 14 : 13);
					continue;
				case 13:
					if (CultivationHudUnlockUtil.IsLiveUnlocked())
					{
						num = 1;
						continue;
					}
					return null;
				case 7:
					if (CultivationHudUnlockUtil.IsRestUnlocked())
					{
						num = 4;
						continue;
					}
					return null;
				case 0:
					return list2[ExprUtility.Multiply((-1691519837), (0))];
				case 8:
					return list[ExprUtility.Multiply((-1691519837), (0))];
				case 2:
					return list4[ExprUtility.Multiply((-1691519837), (0))];
				case 9:
					list3 = new List<CultivationTrainingData>();
					((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationTrainingData>)(list3), (Func<CultivationTrainingData, bool>)(null));
					if (list3.Count > 0)
					{
						num = 6;
						continue;
					}
					return null;
				case 1:
					list2 = new List<CultivationLiveData>();
					((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationLiveData>)(list2), (Func<CultivationLiveData, bool>)(null));
					if (list2.Count <= 0)
					{
						return null;
					}
					num = 0;
					continue;
				default:
					cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					num = (((int)scheduleType <= 4) ? 3 : 10);
					continue;
				case 10:
					num = ((scheduleType != (cfg.Cultivation.ECharacterScheduleType)8) ? 11 : 7);
					continue;
				case 14:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						break;
					}
					num = 9;
					continue;
				}
				break;
			}
			return null;
		}

		private void UpdateScheduleGroupList()
		{
			switch (0)
			{
			default:
			{
				((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
				_scheduleGroupList.Clear();
				List<CCultivationScheduleTypeCategory>.Enumerator enumerator = ((TbCultivationScheduleTypeCategory)(((Tables)(CfgManager.tables)).TbCultivationScheduleTypeCategory)).DataList.GetEnumerator();
				try
				{
					List<IScheduleDetailData> list = default;
					IScheduleDetailData scheduleDetailData = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								CCultivationScheduleTypeCategory current = enumerator.Current;
								list = new List<IScheduleDetailData>();
								List<cfg.Cultivation.ECharacterScheduleType>.Enumerator enumerator2 = ((CCultivationScheduleTypeCategory)(current)).ScheduleTypes.GetEnumerator();
								try
								{
									while (true)
									{
										IL_010a:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_00b0;
											case 0:
												list.Add(scheduleDetailData);
												break;
											default:
											{
												cfg.Cultivation.ECharacterScheduleType current2 = enumerator2.Current;
												scheduleDetailData = ((CultivationScheduleView)(this)).GetScheduleData((cfg.Cultivation.ECharacterScheduleType)((int)current2));
												if (scheduleDetailData != null)
												{
													num = 0;
													continue;
												}
												break;
											}
											}
											goto IL_010a;
											continue;
											end_IL_00b0:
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
								num = 0;
								continue;
							}
							default:
								if (list.Count > 0)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								_scheduleGroupList.Add(list);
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

		private void InitOptionsLoop()
		{
			_liveSubOptionsBaseWidth = ((RectTransform)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).sizeDelta.x;
			_topOptionsLoop = new YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>(((CultivationScheduleViewBase)(this)).u_ComTopOptionsLoopVerticalScrollRect, TopOptionsLoopRender);
			_subLiveOptionsLoop = new YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2LoopVerticalScrollRect, SubLiveOptionsLoopRender);
			_subTrainingOptionsLoop = new YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1LoopVerticalScrollRect, SubTrainingOptionsLoopRender);
		}

		private void TopOptionsLoopRender(int index, List<IScheduleDetailData> data, Item_ScheduleTopOptionGroup group, bool selected)
		{
			((Item_ScheduleTopOptionGroup)(group)).Update((List<IScheduleDetailData>)(data), (Action<IScheduleDetailData, RectTransform>)(new Action<IScheduleDetailData, RectTransform>(OnClickTopOption)));
		}

		private void OnClickTopOption(IScheduleDetailData data, RectTransform target)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationScheduleView)(this)).SelectTopOption = (-1);
					((CultivationScheduleView)(this)).RefreshSubOptionsLoop((IScheduleDetailData)(data), (RectTransform)(target));
					goto IL_004d;
				case 3:
					((CultivationScheduleView)(this)).SelectTopOption = ((int)((IScheduleDetailData)(data)).ScheduleType);
					((CultivationScheduleView)(this)).RefreshSubOptionsLoop((IScheduleDetailData)(data), (RectTransform)(target));
					goto IL_004d;
				default:
					((ETTask)(((CultivationScheduleView)(this)).PlaySubOptionsHideAnim())).Coroutine();
					num = ((((CultivationScheduleView)(this)).SelectTopOption != -1) ? 0 : 3);
					break;
				case 2:
					((CultivationScheduleView)(this)).SelectTopOption = ((int)((IScheduleDetailData)(data)).ScheduleType);
					((CultivationScheduleView)(this)).RefreshSubOptionsLoop((IScheduleDetailData)(data), (RectTransform)(target));
					goto IL_004d;
				case 0:
					num = ((((IScheduleDetailData)(data)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)((CultivationScheduleView)(this)).SelectTopOption) ? 1 : 2);
					break;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleTopOptionChange
						{
							TopOption = ((CultivationScheduleView)(this)).SelectTopOption
						}));
						return;
					}
					IL_004d:
					num = 5;
					break;
				}
			}
		}

		private void RefreshSubOptionsLoop(IScheduleDetailData data, RectTransform target)
		{
			int num = 2;
			cfg.Cultivation.ECharacterScheduleType eCharacterScheduleType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						return;
					}
					num = 1;
					break;
				case 0:
					((CultivationScheduleView)(this)).RefreshLiveSubOptions((RectTransform)(target));
					return;
				default:
					eCharacterScheduleType = ((IScheduleDetailData)(data)).ScheduleType;
					num = ((eCharacterScheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 0 : 3);
					break;
				case 1:
					((CultivationScheduleView)(this)).RefreshTrainingSubOptions((RectTransform)(target));
					return;
				}
			}
		}

		private unsafe void AdjustSubOptionsLoop(UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect scroll, RectTransform target)
		{
			float num2 = default;
			RectTransform rectTransform = default;
						goto __obf_state_738_default;
			__obf_state_738_1:
				{
					float num3 = 1166700778;
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content));
					Rect rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content)).rect;
					num2 = Mathf.Min((((Rect*)((nint)(&rect)))->height), (num3));
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						goto __obf_state_738_2;
					}
					goto IL_00bc;
				}
			__obf_state_738_default:
				rectTransform = ((UnityEngine.Component)(scroll)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_738_1;
			__obf_state_738_2:
				{
					Vector2 vector = (Vector2)(((Transform)(((Transform)(rectTransform)).parent)).InverseTransformPoint((((Transform)(target)).position)));
					((Transform)(rectTransform)).localPosition = (new Vector3(((Transform)(rectTransform)).localPosition.x, vector.y, 1913848805));
					goto IL_00bc;
				}
			__obf_state_738_3:
				{
					((CultivationScheduleView)(this)).ClampSubOptionsToScreen((RectTransform)(rectTransform), (num2));
					return;
				}
			IL_00bc:
				goto __obf_state_738_3;


		}

		private unsafe void ClampSubOptionsToScreen(RectTransform scrollRect, float desiredHeight)
		{
			int num = 2;
			float x = default;
			float num7 = default;
			Camera camera = default;
			Vector2 vector2 = default;
			RectTransform rectTransform2 = default;
			CultivationSchedulePanel cultivationSchedulePanel = default;
			CultivationHeaderComp cultivationHeaderComp = default;
			RectTransform rectTransform = default;
			float num6 = default;
			Btn_Common_Big btn_Common_Big2 = default;
			object obj3 = default;
			object obj2 = default;
			Vector2 vector = default;
			float num5 = default;
			while (true)
			{
				Rect rect;
				object obj;
				object obj4;
				switch (num)
				{
				case 15:
					if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(scrollRect), (new Vector2(x, num7)), (Camera)(camera), out vector2))
					{
						goto IL_01ff;
					}
					num = 1;
					break;
				case 8:
				{
					RectTransform rectTransform3 = rectTransform2;
					float num8 = 1913848805;
					rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector3 = ((Transform)(rectTransform3)).TransformPoint((num8), (((Rect*)((nint)(&rect)))->yMax), (1913848805));
					num7 = Mathf.Max((num7), (RectTransformUtility.WorldToScreenPoint((Camera)(camera), (vector3)).y));
					goto IL_01f3;
				}
				case 4:
				{
					CultivationHeaderComp cultivationHeaderComp2 = ((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_UICultivationHeaderComp;
					if (cultivationHeaderComp2 == null)
					{
						cultivationHeaderComp = cultivationHeaderComp2;
						num = 5;
					}
					else
					{
						cultivationHeaderComp = cultivationHeaderComp2;
						num = 13;
					}
					break;
				}
				case 13:
					obj = ((CultivationHeaderCompBase)(cultivationHeaderComp)).u_ComContainer_RightRectTransform;
					goto IL_03fb;
				case 5:
					obj = null;
					goto IL_03fb;
				case 11:
				{
					RectTransform rectTransform4 = rectTransform;
					float num9 = 1913848805;
					rect = ((RectTransform)(rectTransform)).rect;
					Vector3 vector4 = ((Transform)(rectTransform4)).TransformPoint((num9), (((Rect*)((nint)(&rect)))->yMin), (1913848805));
					num6 = Mathf.Min((num6), (RectTransformUtility.WorldToScreenPoint((Camera)(camera), (vector4)).y));
					goto IL_01db;
				}
				default:
				{
					camera = ((UICameraMgr)(UICameraMgr.Instance)).uiCamera;
					num6 = Screen.height;
					num7 = 1913848805;
					CultivationSchedulePanel cultivationSchedulePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CultivationSchedulePanel>();
					if (cultivationSchedulePanel2 == null)
					{
						cultivationSchedulePanel = cultivationSchedulePanel2;
						num = 7;
					}
					else
					{
						cultivationSchedulePanel = cultivationSchedulePanel2;
						num = 4;
					}
					break;
				}
				case 14:
					obj4 = null;
					goto IL_0425;
				case 3:
					((RectTransform)(scrollRect)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Xor((-2097817526), (-2097817525))), (desiredHeight));
					return;
				case 0:
					obj4 = btn_Common_Big2.OwnerRectTransform;
					goto IL_0425;
				case 10:
					rectTransform2 = (RectTransform)obj3;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01f3;
				case 16:
				{
					Btn_Common_Big btn_Common_Big = ((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big;
					if (btn_Common_Big == null)
					{
						btn_Common_Big2 = btn_Common_Big;
						num = 14;
					}
					else
					{
						btn_Common_Big2 = btn_Common_Big;
						num = 0;
					}
					break;
				}
				case 12:
					rectTransform = (RectTransform)obj2;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01db;
				case 6:
					x = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (((Transform)(scrollRect)).position)).x;
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(scrollRect), (new Vector2(x, num6)), (Camera)(camera), out vector))
					{
						num = 15;
						break;
					}
					goto IL_01ff;
				case 9:
					((Transform)(scrollRect)).position = ((((Transform)(scrollRect)).position) + (((Transform)(scrollRect)).TransformVector((1913848805), (num5), (1913848805))));
					return;
				case 7:
					obj = null;
					goto IL_03fb;
				case 1:
					{
						float num2 = Mathf.Min((desiredHeight), (Mathf.Max((1913848805), (vector.y - vector2.y))));
						((RectTransform)(scrollRect)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (num2));
						float num3 = ExprUtility.Add((vector2.y), (num2 * ((RectTransform)(scrollRect)).pivot.y));
						float num4 = ExprUtility.Subtract((vector.y), (num2 * ExprUtility.Subtract((1908845755), (((RectTransform)(scrollRect)).pivot.y))));
						num5 = Mathf.Max((num3), (Mathf.Min((1913848805), (num4))));
						if (!Mathf.Approximately((num5), (1913848805)))
						{
							num = 9;
							break;
						}
						return;
					}
					IL_03fb:
					obj2 = obj;
					num = 12;
					break;
					IL_01ff:
					num = 3;
					break;
					IL_0425:
					obj3 = obj4;
					num = 10;
					break;
					IL_01f3:
					num = 6;
					break;
					IL_01db:
					num = 16;
					break;
				}
			}
		}

		private void InitTopOptions()
		{
			((CultivationScheduleView)(this)).UpdateScheduleGroupList();
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComTopOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(_topOptionsLoop)).SetDataRefresh((IList<List<IScheduleDetailData>>)(_scheduleGroupList));
			_topOptionFreeHeight = ((CultivationScheduleView)(this)).CalcTopOptionFreeTargetHeight();
			((CultivationScheduleView)(this)).AdaptTopOptions();
			((CultivationScheduleView)(this)).PreOpenTween();
		}

		private void AdaptTopOptions()
		{
			CultivationViewUtil.AdaptTopOptionsContent((List<List<IScheduleDetailData>>)(_scheduleGroupList), (RectTransform)(((CultivationScheduleViewBase)(this)).u_ComTopOptionsRectTransform), (RectTransform)(((CultivationScheduleViewBase)(this)).u_ComContentRectTransform), (ContentSizeFitter)(((CultivationScheduleViewBase)(this)).u_ComContentContentSizeFitter), (_topOptionFreeHeight));
		}

		private float CalcTopOptionFreeTargetHeight()
		{
			switch (0)
			{
			default:
			{
				CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
				List<List<IScheduleDetailData>>.Enumerator enumerator = _scheduleGroupList.GetEnumerator();
				try
				{
					IScheduleDetailData current = default;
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
							List<IScheduleDetailData>.Enumerator enumerator2 = enumerator.Current.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00c7:
									int num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											return 942803408;
										case 4:
											return 1913848805;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_0087;
										case 3:
											num = ((!CultivationViewUtil.IsScheduleFreeTry((CultivationCharacterData)(cultivationCharacterData), (IScheduleDetailData)(current))) ? 4 : 1);
											continue;
										}
										current = enumerator2.Current;
										if (((IScheduleDetailData)(current)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)8)
										{
											num = 3;
											continue;
										}
										goto IL_00c7;
										continue;
										end_IL_0087:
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
				return 1913848805;
			}
			}
		}

		private void OnTopOptionHeightChange(Evt_UI_CultivationScheduleTopOptionHeightChange evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Mathf.Approximately((_topOptionFreeHeight), (evt.FreeHeight)))
					{
						return;
					}
					break;
				case 0:
					_topOptionFreeHeight = evt.FreeHeight;
					((CultivationScheduleView)(this)).AdaptTopOptions();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<WaitTopOptionsMatchCompleted>d__23))]
		private unsafe ETTask WaitTopOptionsMatchCompleted()
		{
			<WaitTopOptionsMatchCompleted>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PreOpenTween()
		{
			int num = 1;
			Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UIBase)(item_ScheduleTopOptionGroup)).SetActive((((byte)(0))) != 0);
					goto IL_007c;
				case 3:
					if (num2 >= ((Transform)(((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(_topOptionsLoop)).Content)).childCount)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					num2 += 1;
					break;
				case 2:
					item_ScheduleTopOptionGroup = ((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(_topOptionsLoop)).GetItemByIndex((num2), (((byte)(1))) != 0);
					if (item_ScheduleTopOptionGroup != null)
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				default:
					{
						num2 = 0;
						break;
					}
					IL_007c:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEngine.Events.UnityEvent)(((Button)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ResetOptions)));
			((CultivationScheduleView)(this)).InitOptionsLoop();
			((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnConfirmAction)));
			((Item_Btn_Host)(((CultivationScheduleViewBase)(this)).u_UIBtn_Host)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnEventChangeHostAction)));
			((Item_Btn_Host)(((CultivationScheduleViewBase)(this)).u_UIBtn_Host)).SetBtnName((string)("变更为主持"));
			((Item_Btn_Host)(((CultivationScheduleViewBase)(this)).u_UIBtn_Host)).SetBtnAudio((9999));
			((Btn_Common_BigBase)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(ExprUtility.Multiply((-1691519837), (0))));
			((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30013));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__26))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		public unsafe ETTask<bool> OnOpen(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scheduleType = scheduleType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__28))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__29))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleSubLiveHeightChange>)(new Action<Evt_UI_CultivationScheduleSubLiveHeightChange>(OnSubLiveHeightChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleShowSubLivePreviewList>)(new Action<Evt_UI_CultivationScheduleShowSubLivePreviewList>(OnSubLiveShowPreviewList)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionHeightChange>)(new Action<Evt_UI_CultivationScheduleTopOptionHeightChange>(OnTopOptionHeightChange)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((CultivationScheduleView)(this)).CancelTrainingSubOptionsPreparation();
			((CultivationScheduleView)(this)).CancelLiveSubOptionsPreparation();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleSubLiveHeightChange>)(new Action<Evt_UI_CultivationScheduleSubLiveHeightChange>(OnSubLiveHeightChange)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleShowSubLivePreviewList>)(new Action<Evt_UI_CultivationScheduleShowSubLivePreviewList>(OnSubLiveShowPreviewList)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionHeightChange>)(new Action<Evt_UI_CultivationScheduleTopOptionHeightChange>(OnTopOptionHeightChange)));
		}

		protected override void OnDestroy()
		{
			((CultivationScheduleView)(this)).CancelTrainingSubOptionsPreparation();
			((CultivationScheduleView)(this)).CancelLiveSubOptionsPreparation();
			((UnityEngine.Events.UnityEvent)(((Button)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(ResetOptions)));
			((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
			((Item_Btn_Host)(((CultivationScheduleViewBase)(this)).u_UIBtn_Host)).RemoveAllBtnActions();
		}

		[AsyncStateMachine(typeof(<PlayTopOptionsShowAnim>d__33))]
		private unsafe ETTask PlayTopOptionsShowAnim()
		{
			<PlayTopOptionsShowAnim>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseAnim>d__34))]
		private unsafe ETTask CloseAnim()
		{
			<CloseAnim>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTopOptionsHideAnim>d__35))]
		private unsafe ETTask PlayTopOptionsHideAnim()
		{
			<PlayTopOptionsHideAnim>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlaySubOptionsHideAnim>d__36))]
		private unsafe ETTask PlaySubOptionsHideAnim()
		{
			<PlaySubOptionsHideAnim>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayLiveSubOptionsHideAnim>d__37))]
		private unsafe ETTask PlayLiveSubOptionsHideAnim(int version)
		{
			<PlayLiveSubOptionsHideAnim>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTrainingSubOptionsHideAnim>d__38))]
		private unsafe ETTask PlayTrainingSubOptionsHideAnim(int version)
		{
			<PlayTrainingSubOptionsHideAnim>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnConfirmAction>d__39))]
		private unsafe ETTask OnConfirmAction()
		{
			<OnConfirmAction>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update()
		{
			CultivationCharacterData cultivationCharacterData = default;
						goto __obf_state_739_default;
			__obf_state_739_2:
				((CultivationScheduleView)(this)).ResetOptions();
				goto IL_0081;
			__obf_state_739_default:
				cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
				if (!_trainingSubOptionsPreparing)
				{
					goto __obf_state_739_4;
				}
				goto IL_0086;
			__obf_state_739_3:
				if (cultivationCharacterData != _character)
				{
					goto __obf_state_739_2;
				}
				goto IL_0081;
			__obf_state_739_4:
				if (!_liveSubOptionsPreparing)
				{
					goto IL_0081;
				}
				goto IL_0086;
			__obf_state_739_1:
				{
					_character = cultivationCharacterData;
					((CultivationScheduleView)(this)).UpdateConfirmButton();
					((CultivationScheduleView)(this)).UpdateLiveView();
					((CultivationScheduleView)(this)).UpdateTrainingView();
					return;
				}
			IL_0081:
				if (cultivationCharacterData == null)
				{
					return;
				}
				goto __obf_state_739_1;
			IL_0086:
				goto __obf_state_739_3;


		}

		private void UpdateConfirmButton()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!_character.IsScheduleConfirmed) ? 4 : 5);
					break;
				case 3:
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(2));
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((300662), (((byte)(0))) != 0)));
					return;
				case 4:
					num = (((CultivationCharacterData)(_character)).IsScheduledAny() ? 6 : 8);
					break;
				case 0:
					if (!((CultivationCharacterData)(_character)).IsScheduledAny())
					{
						goto IL_010f;
					}
					goto IL_016a;
				default:
					if (!_character.IsScheduleConfirmed)
					{
						num = 0;
						break;
					}
					goto IL_016a;
				case 2:
					if (((CultivationScheduleView)(this)).IsOnlyArrangedDate())
					{
						num = 3;
						break;
					}
					goto IL_010f;
				case 5:
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(2));
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((300664), (((byte)(0))) != 0)));
					return;
				case 6:
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(ExprUtility.Multiply((-1691519837), (0))));
					((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((300663), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					return;
				case 8:
					{
						((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(2));
						((Btn_Common_Big)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((300662), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						return;
					}
					IL_016a:
					num = 2;
					break;
					IL_010f:
					num = 7;
					break;
				}
			}
		}

		private bool IsOnlyArrangedDate()
		{
						goto __obf_state_740_default;
			__obf_state_740_2:
				{
					bool flag = ((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
					bool flag2 = ((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
					bool flag3 = ((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8));
					if (ExprUtility.Or((flag ? 1 : 0), (flag2 ? 1 : 0)) == 0 && !flag3)
					{
						goto __obf_state_740_0;
					}
					goto IL_00d1;
				}
			__obf_state_740_default:
				if (((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)))
				{
					goto __obf_state_740_2;
				}
				goto IL_00d1;
			__obf_state_740_0:
				return (byte)(1) != 0;
			__obf_state_740_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00d1:
				goto __obf_state_740_1;


		}

		private void OnScheduleConfirmed()
		{
			((CultivationScheduleView)(this)).UpdateConfirmButton();
			((CultivationScheduleView)(this)).ResetOptions();
		}

		private void OpenDefaultTopOption()
		{
			Item_ScheduleTopOption item_ScheduleTopOption = default;
			int num2 = default;
			Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = default;
						goto __obf_state_741_default;
			__obf_state_741_3:
				((Item_ScheduleTopOption)(item_ScheduleTopOption)).OnClickAction();
				return;
			__obf_state_741_default:
				num2 = 0;
				goto IL_0068;
			__obf_state_741_2:
				num2 += 1;
				goto IL_0068;
			__obf_state_741_1:
				item_ScheduleTopOption = ((Item_ScheduleTopOptionGroup)(item_ScheduleTopOptionGroup)).GetTopOption((cfg.Cultivation.ECharacterScheduleType)((int)_defalutOpenSubListType));
				if (item_ScheduleTopOption != null)
				{
					goto __obf_state_741_3;
				}
				goto IL_0026;
			__obf_state_741_0:
				if (num2 < ((Transform)(((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(_topOptionsLoop)).Content)).childCount)
				{
					goto __obf_state_741_4;
				}
				return;
			__obf_state_741_4:
				{
					item_ScheduleTopOptionGroup = ((YIUILoopScroll<List<IScheduleDetailData>, Item_ScheduleTopOptionGroup>)(_topOptionsLoop)).GetItemByIndex((num2), (((byte)(1))) != 0);
					if (item_ScheduleTopOptionGroup != null)
					{
						goto __obf_state_741_1;
					}
					goto IL_0026;
				}
			IL_0068:
				goto __obf_state_741_0;
			IL_0026:
				goto __obf_state_741_2;


		}

		private void ResetOptions()
		{
			((CultivationScheduleView)(this)).SelectTopOption = (-1);
			((ETTask)(((CultivationScheduleView)(this)).PlaySubOptionsHideAnim())).Coroutine();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleTopOptionChange
			{
				TopOption = ((CultivationScheduleView)(this)).SelectTopOption
			}));
		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			((CultivationScheduleView)(this)).OnLiveScheduleChanged((evt));
			((CultivationScheduleView)(this)).OnTrainingScheduleChanged((evt));
			((CultivationScheduleView)(this)).UpdateConfirmButton();
		}

		private void OnSubLiveHeightChange(Evt_UI_CultivationScheduleSubLiveHeightChange evt)
		{
						goto __obf_state_742_default;
			__obf_state_742_3:
				((CultivationScheduleView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2LoopVerticalScrollRect), (RectTransform)(null));
				goto IL_0076;
			__obf_state_742_default:
				if (!_liveSubOptionsPreparing)
				{
					goto __obf_state_742_0;
				}
				goto IL_0076;
			__obf_state_742_4:
				if (!_trainingSubOptionsPreparing)
				{
					goto __obf_state_742_2;
				}
				return;
			__obf_state_742_2:
				if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_742_5;
				}
				return;
			__obf_state_742_5:
				((CultivationScheduleView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1LoopVerticalScrollRect), (RectTransform)(null));
				return;
			__obf_state_742_0:
				{
					if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).gameObject)).activeInHierarchy)
					{
						goto __obf_state_742_3;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_742_4;


		}

		private void OnSubLiveShowPreviewList(Evt_UI_CultivationScheduleShowSubLivePreviewList evt)
		{
			int num = 6;
			Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					item_ScheduleSubLiveOption = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
					if (item_ScheduleSubLiveOption != null)
					{
						num = 8;
						break;
					}
					goto IL_0035;
				case 5:
					if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					num = ((num3 < ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).ItemEnd) ? 0 : 4);
					break;
				case 3:
					if (((CultivationScheduleView)(this)).SelectTopOption == 2)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (_liveSubOptionsPreparing)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					num2 = Mathf.Max((num2), (((Item_ScheduleSubLiveOption)(item_ScheduleSubLiveOption)).PreviewWidth));
					goto IL_0035;
				case 1:
					num2 = 1913848805;
					num3 = ((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).ItemStart;
					goto IL_0045;
				case 2:
					num3 += 1;
					goto IL_0045;
				case 4:
					{
						((RectTransform)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).sizeDelta = (new Vector2(_liveSubOptionsBaseWidth + num2, ((RectTransform)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).sizeDelta.y));
						return;
					}
					IL_0045:
					num = 7;
					break;
					IL_0035:
					num = 2;
					break;
				}
			}
		}

		private void SubLiveOptionsLoopRender(int index, CultivationLiveData data, Item_ScheduleSubLiveOption group, bool selected)
		{
			int num = 2;
			CancellationTokenSource cancellationTokenSource = default;
			CancellationToken cancellationToken2 = default;
			while (true)
			{
				CancellationToken cancellationToken3;
				switch (num)
				{
				case 3:
					cancellationToken3 = cancellationTokenSource.Token;
					goto IL_0058;
				case 1:
					cancellationToken3 = default;
					goto IL_0058;
				case 0:
					{
						CancellationToken cancellationToken = cancellationToken2;
						((Item_ScheduleSubLiveOption)(group)).SetContentPreparing(((_liveSubOptionsPreparing ? ((byte)1) : ((byte)0))) != 0, (cancellationToken));
						((Item_ScheduleSubLiveOption)(group)).Update((CultivationLiveData)(data), (Func<CultivationLiveData, ETTask>)(new Func<CultivationLiveData, ETTask>(OnClickLiveSubOption)));
						return;
					}
					IL_0058:
					cancellationToken2 = cancellationToken3;
					num = 0;
					continue;
				}
				CancellationTokenSource liveSubOptionsCancellation = _liveSubOptionsCancellation;
				if (liveSubOptionsCancellation == null)
				{
					cancellationTokenSource = liveSubOptionsCancellation;
					num = 1;
				}
				else
				{
					cancellationTokenSource = liveSubOptionsCancellation;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnClickLiveSubOption>d__62))]
		private unsafe ETTask OnClickLiveSubOption(CultivationLiveData data)
		{
			<OnClickLiveSubOption>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe bool CanArrangeLive(CultivationCharacterData character, CultivationLiveData liveData, out string hint)
		{
			int num = 5;
			int num3 = default;
			CultivationLiveData cultivationLiveData = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData5 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData2 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			int num2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			bool flag = default;
			CultivationRestData cultivationRestData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData4 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData3 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num3 = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
					cultivationLiveData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationLiveData>((num3));
					num = ((cultivationLiveData == null) ? 19 : 6);
					break;
				case 6:
					if (!((CultivationCharacterData)(character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(cultivationLiveData)).ScheduleType), (((CultivationLiveData)(cultivationLiveData)).ScheduleSubType), out cultivationCharacterScheduleLockData5))
					{
						num = 17;
						break;
					}
					goto IL_0436;
				case 4:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData2), (CultivationCharacterData)(character), (((CultivationLiveData)(liveData)).ScheduleID));
					return (byte)(0) != 0;
				case 0:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData), (CultivationCharacterData)(character), (num2));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					hint = Lang.GetText((300666), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				default:
				{
					hint = null;
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					flag = ((CultivationCharacterData)(character)).IsSwitchingLive((((CultivationLiveData)(liveData)).ScheduleID));
					if (!flag)
					{
						num = 16;
						break;
					}
					goto IL_0266;
				}
				case 11:
					hint = Lang.GetText((300138), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				case 17:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData5), (CultivationCharacterData)(character), (num3));
					return (byte)(0) != 0;
				case 3:
					num2 = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8));
					cultivationRestData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationRestData>((num2));
					if (((CultivationCharacterData)(character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)(8), (-1), out cultivationCharacterScheduleLockData))
					{
						num = ((cultivationRestData == null) ? 9 : 2);
					}
					else
					{
						num = 0;
					}
					break;
				case 18:
					if (((CultivationCharacterData)(character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(liveData)).ScheduleType), (((CultivationLiveData)(liveData)).ScheduleSubType), out cultivationCharacterScheduleLockData4))
					{
						if (flag)
						{
							num = 15;
							break;
						}
						goto IL_0436;
					}
					num = 13;
					break;
				case 9:
					hint = "已安排休息，无法安排其他行程";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					hint = Lang.GetText((300138), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				case 14:
					if (((CultivationCharacterData)(character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
					{
						num = 3;
						break;
					}
					goto IL_00da;
				case 2:
					if (!((CultivationCharacterData)(character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationRestData)(cultivationRestData)).ScheduleType), (((CultivationRestData)(cultivationRestData)).ScheduleSubType), out cultivationCharacterScheduleLockData3))
					{
						num = 7;
						break;
					}
					goto IL_00da;
				case 16:
					if (((CultivationScriptComponent)(cultivationScriptComponent)).IsPressureReachMaxWhenSchedule((CultivationCharacterData)(character), (cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						num = 10;
						break;
					}
					goto IL_0266;
				case 8:
					num = (((CultivationCharacterData)(character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(2), out cultivationCharacterScheduleLockData2) ? 18 : 4);
					break;
				case 13:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData4), (CultivationCharacterData)(character), (((CultivationLiveData)(liveData)).ScheduleID));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData3), (CultivationCharacterData)(character), (num2));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = (((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(character)) ? 1 : 11);
					break;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_00da:
					num = 8;
					break;
					IL_0436:
					num = 12;
					break;
					IL_0266:
					num = 14;
					break;
				}
			}
		}

		private unsafe bool CanCancelLive(CultivationCharacterData character, out string hint)
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			int num2 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetSchedule<CultivationLiveData>((num2)) != null) ? 2 : 0);
					continue;
				case 3:
					hint = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData), (CultivationCharacterData)(character), (((CultivationCharacterData)(character)).GetServerScheduleID((cfg.Cultivation.ECharacterScheduleType)(2))));
					return (byte)(0) != 0;
				case 0:
					hint = Lang.GetText((0x9DE8312 ^ 165287803), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 5:
					hint = Lang.GetText((0x9DE8312 ^ 165287803), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				case 2:
					num = ((!((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).IsCharacterInteractable((CultivationCharacterData)(character))) ? 5 : 4);
					continue;
				case 4:
					return (byte)(1) != 0;
				}
				hint = null;
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				num2 = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
				num = ((!((CultivationCharacterData)(character)).TryGetRequiredLiveLock(out cultivationCharacterScheduleLockData)) ? 6 : 3);
			}
		}

		private bool CanArrangeLiveCount(int finalCount, out string hint)
		{
			int num = 2;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					hint = ZString.Format((string)(Lang.GetText((300136), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((CultivationScheduleComponent)(cultivationScheduleComponent)).GetLiveCountLimit()));
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				hint = null;
				cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
				num = (((CultivationScheduleComponent)(cultivationScheduleComponent)).ReachLiveCountLimit((ExprUtility.Subtract((finalCount), (1)))) ? 1 : 0);
			}
		}

		private unsafe bool CanChangeLiveCharacters(CultivationCharacterData character, CultivationLiveData liveData, bool transferAll, out List<CultivationCharacterData> liveCharacters, out string hint)
		{
			int num = 2;
			int num2 = default;
			CultivationCharacterData current = default;
			CultivationScheduleView cultivationScheduleView3 = default;
			int num4 = default;
			CultivationScheduleView cultivationScheduleView = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
					liveCharacters = new List<CultivationCharacterData>(((CultivationScriptComponent)(cultivationScriptComponent)).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)(2)));
					num = (((CultivationScheduleView)(this)).CanArrangeLive((CultivationCharacterData)(character), (CultivationLiveData)(liveData), out hint) ? 1 : 0);
					break;
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					List<CultivationCharacterData>.Enumerator enumerator = liveCharacters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0131:
							num = 4;
							while (true)
							{
								bool flag;
								switch (num)
								{
								case 0:
									if (num2 == 0)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									flag = ((CultivationScheduleView)(this)).CanArrangeLive((CultivationCharacterData)(current), (CultivationLiveData)(liveData), out hint);
									goto IL_0165;
								case 5:
									flag = ((CultivationScheduleView)(this)).CanCancelLive((CultivationCharacterData)(current), out hint);
									goto IL_0165;
								case 2:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00a3;
								default:
									{
										current = enumerator.Current;
										if (current.IP != character.IP)
										{
											num = ((!transferAll) ? 5 : 1);
											continue;
										}
										break;
									}
									IL_0165:
									num2 = (flag ? 1 : 0);
									num = 0;
									continue;
								}
								goto IL_0131;
								continue;
								end_IL_00a3:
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
						CultivationScheduleView cultivationScheduleView2;
						int num3;
						switch (num)
						{
						case 5:
							return ((CultivationScheduleView)(cultivationScheduleView3)).CanArrangeLiveCount((num4), out hint);
						case 2:
							liveCharacters.Add(character);
							goto IL_01d9;
						default:
							if (!((CultivationCharacterData)(character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
							{
								num = 2;
								continue;
							}
							goto IL_01d9;
						case 0:
							cultivationScheduleView2 = cultivationScheduleView;
							num3 = 1;
							break;
						case 1:
							cultivationScheduleView2 = cultivationScheduleView;
							num3 = liveCharacters.Count;
							break;
						case 3:
							{
								if (!transferAll)
								{
									cultivationScheduleView = this;
									num = 0;
								}
								else
								{
									cultivationScheduleView = this;
									num = 1;
								}
								continue;
							}
							IL_01d9:
							num = 3;
							continue;
						}
						num4 = num3;
						cultivationScheduleView3 = cultivationScheduleView2;
						num = 5;
					}
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<SubmitLiveArrangement>d__67))]
		private unsafe ETTask SubmitLiveArrangement(CultivationCharacterData character, int liveID, bool multiChange, bool transferAll, List<CultivationCharacterData> liveCharacters)
		{
			<SubmitLiveArrangement>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.character = character;
			obj.liveID = liveID;
			obj.multiChange = multiChange;
			obj.transferAll = transferAll;
			obj.liveCharacters = liveCharacters;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshLiveSubOptions(RectTransform target = null)
		{
						goto __obf_state_743_default;
			__obf_state_743_1:
				((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_743_2:
				_liveSubOptionsTarget = target;
				goto IL_00b9;
			__obf_state_743_default:
				((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((CultivationScheduleView)(this)).CancelLiveSubOptionsPreparation();
				((CultivationScheduleView)(this)).UpdateLiveHostButton();
				if (((CultivationScheduleView)(this)).SelectTopOption == 2)
				{
					goto __obf_state_743_4;
				}
				goto IL_0026;
			__obf_state_743_4:
				if (_character == null)
				{
					goto IL_0026;
				}
				goto __obf_state_743_5;
			__obf_state_743_5:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_743_2;
				}
				goto IL_00b9;
			__obf_state_743_3:
				{
					CancellationTokenSource cancellationTokenSource = (_liveSubOptionsCancellation = new CancellationTokenSource());
					_liveSubOptionsPreparing = (byte)(1) != 0;
					((ETTask)(((CultivationScheduleView)(this)).PrepareLiveSubOptionsAsync((CancellationTokenSource)(cancellationTokenSource)))).Coroutine();
					return;
				}
			IL_00b9:
				goto __obf_state_743_3;
			IL_0026:
				goto __obf_state_743_1;


		}

		private void CancelLiveSubOptionsPreparation()
		{
			int num = 1;
			bool liveSubOptionsPreparing = default;
			CancellationTokenSource cancellationTokenSource = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					_subOptionsVersion += ExprUtility.Xor((-2097817526), (-2097817525));
					CancellationTokenSource liveSubOptionsCancellation = _liveSubOptionsCancellation;
					liveSubOptionsPreparing = _liveSubOptionsPreparing;
					_liveSubOptionsCancellation = null;
					_liveSubOptionsPreparing = (byte)(0) != 0;
					if (liveSubOptionsCancellation == null)
					{
						cancellationTokenSource = liveSubOptionsCancellation;
						num = 3;
					}
					else
					{
						cancellationTokenSource = liveSubOptionsCancellation;
						num = 2;
					}
					continue;
				}
				case 0:
					if ((UnityEngine.Object)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					break;
				case 2:
					cancellationTokenSource.Cancel();
					break;
				}
				if (liveSubOptionsPreparing)
				{
					num = 0;
					continue;
				}
				break;
			}
		}

		[AsyncStateMachine(typeof(<PrepareLiveSubOptionsAsync>d__70))]
		private unsafe ETTask PrepareLiveSubOptionsAsync(CancellationTokenSource cancellation)
		{
			<PrepareLiveSubOptionsAsync>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ScrollToSelectedItem(cfg.Cultivation.ECharacterScheduleType type)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (type != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (_character != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num2 = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)type));
					num = ((type != (cfg.Cultivation.ECharacterScheduleType)2) ? 1 : 3);
					break;
				case 3:
					((CultivationScheduleView)(this)).ScrollSubOptionIntoView<CultivationLiveData, Item_ScheduleSubLiveOption>((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop), (IList<CultivationLiveData>)(_liveDatas), (num2));
					return;
				case 0:
					((CultivationScheduleView)(this)).ScrollSubOptionIntoView<CultivationTrainingData, Item_ScheduleSubTrainingOption>((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(_subTrainingOptionsLoop), (IList<CultivationTrainingData>)(_trainingDatas), (num2));
					return;
				}
			}
		}

		private unsafe void ScrollSubOptionIntoView<TData, TItemRenderer>(YIUILoopScroll<TData, TItemRenderer> loop, IList<TData> datas, int selectedScheduleID) where TData : IScheduleDetailData where TItemRenderer : UIBase
		{
			if (loop == null || datas == null || datas.Count <= 0)
			{
				return;
			}
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scrollRect = loop.GetScrollRect();
			if ((UnityEngine.Object)(scrollRect) == (UnityEngine.Object)(null))
			{
				return;
			}
			int num = -1;
			for (int num2 = 0; num2 < datas.Count; num2 = ExprUtility.Add((num2), (1)))
			{
				if (datas[num2].ScheduleID == selectedScheduleID)
				{
					num = num2;
					break;
				}
			}
			if (num < 0 || num >= loop.ItemCount)
			{
				return;
			}
			TItemRenderer itemByIndex = loop.GetItemByIndex(num, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			RectTransform rectTransform = ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scrollRect)).viewport) != (UnityEngine.Object)(null) ? ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scrollRect)).viewport : (((UnityEngine.Component)(scrollRect)).transform as RectTransform));
			float num3 = default;
			if (itemByIndex != null && (UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null) && (UnityEngine.Object)(itemByIndex.OwnerRectTransform) != (UnityEngine.Object)(null) && ((CultivationScheduleView)(this)).IsItemFullyVisible((RectTransform)(rectTransform), (RectTransform)(itemByIndex.OwnerRectTransform), out num3))
			{
				RectTransform rectTransform2 = ((CultivationScheduleView)(this)).GetSubOptionSelectFrame((UIBase)(itemByIndex));
				float num4 = default;
				if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null) && !((CultivationScheduleView)(this)).IsItemFullyVisible((RectTransform)(rectTransform), (RectTransform)(rectTransform2), out num4))
				{
					((CultivationScheduleView)(this)).RevealSubOptionSelectFrame((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)(scrollRect), (RectTransform)(rectTransform), (num4));
				}
			}
			else
			{
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scrollRect)).ScrollToCellWithinTime((num), (645235676), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(1), (System.Action)(null), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(0));
			}
		}

		private RectTransform GetSubOptionSelectFrame(UIBase item)
		{
			int num = 0;
			Item_ScheduleSubLiveOption item_ScheduleSubLiveOption = default;
			Item_ScheduleSubTrainingOption item_ScheduleSubTrainingOption = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Item_ScheduleSubLiveOptionBase)(item_ScheduleSubLiveOption)).u_ComImg_SelectFrameRectTransform;
				default:
					item_ScheduleSubLiveOption = item as Item_ScheduleSubLiveOption;
					num = ((item_ScheduleSubLiveOption == null) ? 2 : 3);
					break;
				case 1:
					return ((Item_ScheduleSubTrainingOptionBase)(item_ScheduleSubTrainingOption)).u_ComImg_SelectFrameRectTransform;
				case 2:
					item_ScheduleSubTrainingOption = item as Item_ScheduleSubTrainingOption;
					if (item_ScheduleSubTrainingOption != null)
					{
						num = 1;
						break;
					}
					return null;
				}
			}
		}

		private unsafe bool IsItemFullyVisible(RectTransform viewport, RectTransform item, out float offset)
		{
			int num = 5;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 > 1671585825)
					{
						num = 0;
						break;
					}
					goto IL_012e;
				case 7:
					if (num2 <= 1671585825)
					{
						num = 8;
						break;
					}
					goto IL_0172;
				case 8:
					offset = num3;
					goto IL_012e;
				default:
				{
					((RectTransform)(item)).GetWorldCorners((_itemWorldCorners));
					float y = ((Transform)(viewport)).InverseTransformPoint((_itemWorldCorners[0])).y;
					float y2 = ((Transform)(viewport)).InverseTransformPoint((_itemWorldCorners[2])).y;
					Rect rect = ((RectTransform)(viewport)).rect;
					num3 = ((Rect*)((nint)(&rect)))->yMin - y;
					num2 = ExprUtility.Subtract((y2), (((Rect*)((nint)(&rect)))->yMax));
					offset = 1913848805;
					if (num3 > 1671585825)
					{
						num = 7;
						break;
					}
					goto IL_0172;
				}
				case 1:
					num = ((num3 <= 1671585825) ? 2 : 3);
					break;
				case 0:
					if (num3 <= 1671585825)
					{
						num = 4;
						break;
					}
					goto IL_012e;
				case 2:
					return ((!(num2 <= 1671585825)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					offset = ExprUtility.Negate((num2));
					goto IL_012e;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_012e:
					num = 1;
					break;
					IL_0172:
					num = 6;
					break;
				}
			}
		}

		private void RevealSubOptionSelectFrame(UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll, RectTransform viewport, float offset)
		{
						goto __obf_state_744_default;
			__obf_state_744_3:
				if ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_744_1;
			__obf_state_744_1:
				if (((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).IsDragging())
				{
					return;
				}
				goto __obf_state_744_2;
			__obf_state_744_default:
				if (!(Mathf.Abs((offset)) <= 1671585825))
				{
					goto __obf_state_744_3;
				}
				return;
			__obf_state_744_2:
				{
					((MonoBehaviour)(scroll)).StopAllCoroutines();
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).StopMovement();
					RectTransform rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content;
					((Transform)(rectTransform)).position = ((((Transform)(rectTransform)).position) + (((Transform)(viewport)).TransformVector((1913848805), (offset), (1913848805))));
					return;
				}


		}

		private void UpdateLiveHostButton()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (_character != null)
					{
						num = 2;
						break;
					}
					goto IL_0038;
				case 2:
					if (((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						num = 3;
						break;
					}
					goto IL_0038;
				case 3:
					if (!((CultivationCharacterData)(_character)).GetLiveHostFlag())
					{
						num = 5;
						break;
					}
					goto IL_0038;
				case 5:
					num3 = ((((CultivationScheduleView)(this)).SelectTopOption == 2) ? 1 : 0);
					goto IL_00ac;
				case 0:
					num3 = 0;
					goto IL_00ac;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((UIBase)(((CultivationScheduleViewBase)(this)).u_UIBtn_Host)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00ac:
					num2 = num3;
					num = 1;
					break;
					IL_0038:
					num = 0;
					break;
				}
			}
		}

		private void UpdateLiveView()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					((CultivationComponent)(cultivationComponent)).ScheduleComp();
					if (((CultivationScriptComponent)(cultivationScriptComponent)).GetEditingCharacter() == null)
					{
						return;
					}
					break;
				}
				case 1:
					((CultivationScheduleView)(this)).UpdateLiveID();
					((CultivationScheduleView)(this)).UpdateLiveHostButton();
					((CultivationScheduleView)(this)).RefreshLiveSubOptionsInPlace();
					return;
				}
				num = 1;
			}
		}

		private void RefreshLiveSubOptionsInPlace()
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent2 = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent;
				switch (num)
				{
				case 2:
				{
					CultivationScheduleComponent cultivationScheduleComponent3 = cultivationScheduleComponent2;
					int count = _liveDatas.Count;
					((CultivationScheduleComponent)(cultivationScheduleComponent3)).GetScheduleList((List<CultivationLiveData>)(_liveDatas), (Func<CultivationLiveData, bool>)(null));
					num = ((_liveDatas.Count != count) ? 6 : 7);
					break;
				}
				case 1:
					cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					if (_liveDatas == null)
					{
						cultivationScheduleComponent2 = cultivationScheduleComponent;
						num = 4;
						break;
					}
					goto IL_0147;
				default:
					num = ((!_liveSubOptionsPreparing) ? 3 : 5);
					break;
				case 4:
					cultivationScheduleComponent = cultivationScheduleComponent2;
					_liveDatas = new List<CultivationLiveData>();
					goto IL_0147;
				case 3:
					if (((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					((CultivationScheduleView)(this)).RefreshLiveSubOptions((RectTransform)(null));
					return;
				case 6:
					((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).SetDataRefresh((IList<CultivationLiveData>)(_liveDatas));
					((CultivationScheduleView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_2LoopVerticalScrollRect), (RectTransform)(null));
					return;
				case 7:
					{
						((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).UpdateDataOnly((IList<CultivationLiveData>)(_liveDatas));
						((YIUILoopScroll<CultivationLiveData, Item_ScheduleSubLiveOption>)(_subLiveOptionsLoop)).RefreshCells();
						return;
					}
					IL_0147:
					cultivationScheduleComponent2 = cultivationScheduleComponent;
					num = 2;
					break;
				}
			}
		}

		private void UpdateLiveID()
		{
			_scheduleLiveID = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
		}

		[AsyncStateMachine(typeof(<OnEventChangeHostAction>d__80))]
		private unsafe ETTask OnEventChangeHostAction()
		{
			<OnEventChangeHostAction>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLiveScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						return;
					}
					break;
				case 0:
					((CultivationScheduleView)(this)).ScrollToSelectedItem((cfg.Cultivation.ECharacterScheduleType)(2));
					((CultivationScheduleView)(this)).UpdateLiveHostButton();
					((CultivationScheduleView)(this)).UpdateHeaderTeamData();
					return;
				}
				num = 0;
			}
		}

		private void UpdateHeaderTeamData()
		{
			var (addedFans, addedPoints) = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetScheduledTeamRewards();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationAddedFansChanged
			{
				AddedFans = addedFans
			}));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationAddedPointsChanged
			{
				AddedPoints = addedPoints
			}));
		}

		private void SubTrainingOptionsLoopRender(int index, CultivationTrainingData data, Item_ScheduleSubTrainingOption group, bool selected)
		{
			int num = 1;
			CancellationTokenSource cancellationTokenSource = default;
			CancellationToken cancellationToken2 = default;
			while (true)
			{
				CancellationToken cancellationToken3;
				switch (num)
				{
				case 2:
					cancellationToken3 = default;
					goto IL_0058;
				case 0:
					cancellationToken3 = cancellationTokenSource.Token;
					goto IL_0058;
				case 3:
					{
						CancellationToken cancellationToken = cancellationToken2;
						((Item_ScheduleSubTrainingOption)(group)).SetContentPreparing(((_trainingSubOptionsPreparing ? ((byte)1) : ((byte)0))) != 0, (cancellationToken));
						((Item_ScheduleSubTrainingOption)(group)).Update((CultivationTrainingData)(data), (Action<CultivationTrainingData>)(new Action<CultivationTrainingData>(OnClickTrainingSubOption)));
						return;
					}
					IL_0058:
					cancellationToken2 = cancellationToken3;
					num = 3;
					continue;
				}
				CancellationTokenSource trainingSubOptionsCancellation = _trainingSubOptionsCancellation;
				if (trainingSubOptionsCancellation == null)
				{
					cancellationTokenSource = trainingSubOptionsCancellation;
					num = 2;
				}
				else
				{
					cancellationTokenSource = trainingSubOptionsCancellation;
					num = 0;
				}
			}
		}

		private void RefreshTrainingSubOptions(RectTransform target = null)
		{
						goto __obf_state_745_default;
			__obf_state_745_default:
				((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((CultivationScheduleView)(this)).CancelTrainingSubOptionsPreparation();
				if (((CultivationScheduleView)(this)).SelectTopOption == ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_745_0;
				}
				goto IL_00c7;
			__obf_state_745_0:
				if (_character != null)
				{
					goto __obf_state_745_3;
				}
				goto IL_00c7;
			__obf_state_745_2:
				((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_745_3:
				{
					CancellationTokenSource cancellationTokenSource = (_trainingSubOptionsCancellation = new CancellationTokenSource());
					_trainingSubOptionsPreparing = (byte)(1) != 0;
					((ETTask)(((CultivationScheduleView)(this)).PrepareTrainingSubOptionsAsync((RectTransform)(target), (CancellationTokenSource)(cancellationTokenSource)))).Coroutine();
					return;
				}
			IL_00c7:
				goto __obf_state_745_2;


		}

		private void CancelTrainingSubOptionsPreparation()
		{
			int num = 1;
			CancellationTokenSource cancellationTokenSource = default;
			bool trainingSubOptionsPreparing = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cancellationTokenSource.Cancel();
					goto case 4;
				case 3:
					if ((UnityEngine.Object)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (trainingSubOptionsPreparing)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				_subOptionsVersion += 1;
				CancellationTokenSource trainingSubOptionsCancellation = _trainingSubOptionsCancellation;
				trainingSubOptionsPreparing = _trainingSubOptionsPreparing;
				_trainingSubOptionsCancellation = null;
				_trainingSubOptionsPreparing = (byte)(0) != 0;
				if (trainingSubOptionsCancellation == null)
				{
					cancellationTokenSource = trainingSubOptionsCancellation;
					num = 4;
				}
				else
				{
					cancellationTokenSource = trainingSubOptionsCancellation;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PrepareTrainingSubOptionsAsync>d__93))]
		private unsafe ETTask PrepareTrainingSubOptionsAsync(RectTransform target, CancellationTokenSource cancellation)
		{
			<PrepareTrainingSubOptionsAsync>d__93 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.target = target;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void OnClickTrainingSubOption(CultivationTrainingData data)
		{
			int num = 9;
			CultivationRestData cultivationRestData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationTrainingData cultivationTrainingData2 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData5 = default;
			CultivationComponent cultivationComponent = default;
			CultivationTrainingData cultivationTrainingData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData4 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData3 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((CultivationCharacterData)(_character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationRestData)(cultivationRestData)).ScheduleType), (((CultivationRestData)(cultivationRestData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						num = 13;
						break;
					}
					goto IL_00c7;
				case 16:
				{
					int num13 = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8));
					cultivationRestData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationRestData>((num13));
					if (cultivationRestData != null)
					{
						num = 6;
						break;
					}
					goto IL_00c7;
				}
				case 12:
					if (!((CultivationCharacterData)(_character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData2)).ScheduleType), (((CultivationTrainingData)(cultivationTrainingData2)).ScheduleSubType), out cultivationCharacterScheduleLockData5))
					{
						num = 10;
						break;
					}
					goto IL_0627;
				case 15:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationTrainingData = data;
					num = ((_scheduleTrainingID != ((CultivationTrainingData)(data)).ScheduleID) ? 7 : 1);
					break;
				case 14:
				{
					string text5 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData4), (CultivationCharacterData)(_character), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleID));
					int num10 = 0;
					int num11 = 0;
					TraceRt.ViewEnter((381834390));
					UIHelper.ShowTips((string)(text5), (TipsMode)(num10), (num11));
					TraceRt.ViewExit();
					return;
				}
				case 2:
				{
					string text4 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData3), (CultivationCharacterData)(_character), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleID));
					int num8 = 0;
					int num9 = 0;
					TraceRt.ViewEnter((382461838));
					UIHelper.ShowTips((string)(text4), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					return;
				}
				case 17:
					num = ((!((CultivationCharacterData)(_character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData)).ScheduleType), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData4)) ? 14 : 3);
					break;
				case 10:
				{
					string text6 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData5), (CultivationCharacterData)(_character), (((CultivationTrainingData)(cultivationTrainingData2)).ScheduleID));
					int num14 = 0;
					int num15 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((219532166));
					UIHelper.ShowTips((string)(text6), (TipsMode)(num14), (num15));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					num = (((CultivationCharacterData)(_character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData)).ScheduleType), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData3) ? 8 : 2);
					break;
				case 7:
				{
					int num12 = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
					cultivationTrainingData2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationTrainingData>((num12));
					if (cultivationTrainingData2 != null)
					{
						num = 12;
						break;
					}
					goto IL_0627;
				}
				case 1:
					num = ((!((CultivationCharacterData)(_character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData)).ScheduleType), (-1), out cultivationCharacterScheduleLockData2)) ? 0 : 4);
					break;
				default:
					if (_character == null)
					{
						return;
					}
					num = 15;
					break;
				case 0:
				{
					string text3 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData2), (CultivationCharacterData)(_character), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleID));
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((54286909));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 8:
				{
					_scheduleTrainingID = 0;
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene3 = YIUIComponent.ClientScene;
					Evt_CultivationSelectTraining evt_CultivationSelectTraining2 = new Evt_CultivationSelectTraining
					{
						CharacterIP = _character.IP,
						TrainingID = 0
					};
					TraceRt.ViewEnter((ExprUtility.Add((1138098686), (-663074697))));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CultivationSelectTraining2));
					TraceRt.ViewExit();
					return;
				}
				case 5:
				{
					string text2 = Lang.GetText((300666), (((byte)(0))) != 0);
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((521813603));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					num = (((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).IsPressureReachMaxWhenSchedule((CultivationCharacterData)(_character), (cfg.Cultivation.ECharacterScheduleType)(4)) ? 5 : 16);
					break;
				case 13:
				{
					string text = Lang.GetText((300667), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((218086304));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CultivationSelectRest evt_CultivationSelectRest = new Evt_CultivationSelectRest
					{
						CharacterIP = _character.IP,
						RestID = 0
					};
					TraceRt.ViewEnter((ExprUtility.Add((-671395676), (806226471))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationSelectRest));
					TraceRt.ViewExit();
					goto IL_00c7;
				}
				case 11:
					{
						_scheduleTrainingID = ((CultivationTrainingData)(data)).ScheduleID;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CultivationSelectTraining evt_CultivationSelectTraining = new Evt_CultivationSelectTraining
						{
							CharacterIP = _character.IP,
							TrainingID = ((CultivationTrainingData)(cultivationTrainingData)).ScheduleID
						};
						TraceRt.ViewEnter((350254503));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationSelectTraining));
						TraceRt.ViewExit();
						return;
					}
					IL_0627:
					num = 17;
					break;
					IL_00c7:
					num = 11;
					break;
				}
			}
		}

		private void UpdateTrainingView()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					((CultivationComponent)(cultivationComponent)).ScheduleComp();
					if (((CultivationScriptComponent)(cultivationScriptComponent)).GetEditingCharacter() == null)
					{
						return;
					}
					break;
				}
				case 1:
					((CultivationScheduleView)(this)).UpdateTrainingID();
					((CultivationScheduleView)(this)).RefreshTrainingSubOptionsInPlace();
					return;
				}
				num = 1;
			}
		}

		private void RefreshTrainingSubOptionsInPlace()
		{
			int num = 3;
			CultivationScheduleComponent cultivationScheduleComponent2 = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent3;
				switch (num)
				{
				default:
					num = ((!_trainingSubOptionsPreparing) ? 4 : 5);
					break;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform)).gameObject)).activeInHierarchy)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(_subTrainingOptionsLoop)).SetDataRefresh((IList<CultivationTrainingData>)(_trainingDatas));
					((CultivationScheduleView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((CultivationScheduleViewBase)(this)).u_ComSubOptions_1LoopVerticalScrollRect), (RectTransform)(null));
					return;
				case 5:
					((CultivationScheduleView)(this)).RefreshTrainingSubOptions((RectTransform)(null));
					return;
				case 1:
					cultivationScheduleComponent3 = cultivationScheduleComponent2;
					_trainingDatas = new List<CultivationTrainingData>();
					goto IL_013b;
				case 6:
					cultivationScheduleComponent3 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					if (_trainingDatas == null)
					{
						cultivationScheduleComponent2 = cultivationScheduleComponent3;
						num = 1;
						break;
					}
					goto IL_013b;
				case 7:
				{
					CultivationScheduleComponent cultivationScheduleComponent = cultivationScheduleComponent2;
					int count = _trainingDatas.Count;
					((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleList((List<CultivationTrainingData>)(_trainingDatas), (Func<CultivationTrainingData, bool>)(null));
					num = ((_trainingDatas.Count != count) ? 0 : 2);
					break;
				}
				case 2:
					{
						((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(_subTrainingOptionsLoop)).UpdateDataOnly((IList<CultivationTrainingData>)(_trainingDatas));
						((YIUILoopScroll<CultivationTrainingData, Item_ScheduleSubTrainingOption>)(_subTrainingOptionsLoop)).RefreshCells();
						return;
					}
					IL_013b:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num = 7;
					break;
				}
			}
		}

		private void UpdateTrainingID()
		{
			_scheduleTrainingID = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
		}

		private void OnTrainingScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))))
					{
						return;
					}
					break;
				case 0:
					((CultivationScheduleView)(this)).ScrollToSelectedItem((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
					return;
				}
				num = 0;
			}
		}
	}
}
