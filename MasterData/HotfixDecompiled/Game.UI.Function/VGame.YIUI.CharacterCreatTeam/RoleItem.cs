namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class RoleItem : RoleItemBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackFromCharacterDetail>b__46_0>d : IAsyncStateMachine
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
						int num2 = ((num == 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0090;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0090;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0090:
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

			public static readonly <>c <>9 = new <>c();

			public static Action<object> <>9__44_1;

			public static Func<ETTask> <>9__46_0;

			internal void <OnEventShowLeaderStatusAction>b__44_1(object ui)
			{
				int num = 4;
				RectTransform ownerRectTransform = default;
				CommonStatusTips commonStatusTips = default;
				CommonStatusTips commonStatusTips3 = default;
				CommonStatusTips commonStatusTips5 = default;
				int num5 = default;
				int num3 = default;
				while (true)
				{
					int num2;
					CommonStatusTips commonStatusTips4;
					int num4;
					switch (num)
					{
					case 2:
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0136;
					case 0:
						ownerRectTransform = commonStatusTips.OwnerRectTransform;
						if (((RectTransform)(ownerRectTransform)).pivot.x != 1913848805)
						{
							num2 = -1;
							goto IL_0136;
						}
						num = 2;
						break;
					case 6:
						commonStatusTips4 = commonStatusTips3;
						num4 = 0;
						goto IL_015d;
					case 5:
						((CommonStatusTips)(commonStatusTips5)).SetArrowDir((num5));
						return;
					case 3:
						commonStatusTips4 = commonStatusTips3;
						num4 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_015d;
					case 1:
					{
						float x = (float)num3 * 479382049;
						RectTransform rectTransform = ownerRectTransform;
						((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) + (new Vector3(x, 942803408)));
						CommonStatusTips commonStatusTips2 = commonStatusTips;
						if (!(Mathf.Abs((((RectTransform)(ownerRectTransform)).pivot.x)) < -787880427))
						{
							commonStatusTips3 = commonStatusTips2;
							num = 3;
						}
						else
						{
							commonStatusTips3 = commonStatusTips2;
							num = 6;
						}
						break;
					}
					default:
						{
							commonStatusTips = ui as CommonStatusTips;
							if (commonStatusTips != null)
							{
								num = 0;
								break;
							}
							return;
						}
						IL_0136:
						num3 = num2;
						num = 1;
						break;
						IL_015d:
						num5 = num4;
						commonStatusTips5 = commonStatusTips4;
						num = 5;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<<BackFromCharacterDetail>b__46_0>d))]
			internal unsafe ETTask <BackFromCharacterDetail>b__46_0()
			{
				<<BackFromCharacterDetail>b__46_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterDetail>d__46 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					object obj2 = default;
					Func<ETTask> func2 = default;
					while (true)
					{
						object obj;
						Func<ETTask> func;
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						case 1:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(obj2), (Func<ETTask>)(func2), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0110;
						default:
							obj = "CommonLoadingPanel";
							func = <>c.<>9__46_0;
							if (func == null)
							{
								func2 = func;
								obj2 = obj;
								num2 = 3;
								continue;
							}
							goto IL_0135;
						case 3:
							obj = obj2;
							func = (<>c.<>9__46_0 = [AsyncStateMachine(typeof(<>c.<<BackFromCharacterDetail>b__46_0>d))] () =>
							{
								<>c.<<BackFromCharacterDetail>b__46_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_0135;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0110:
							num2 = 2;
							continue;
							IL_0135:
							func2 = func;
							obj2 = obj;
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
		private struct <OpenCharacterDetailPanel>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RoleItem <>4__this;

			private cfg.ip_character.IPCharacterEnum <ip>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RoleItem CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = 2;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<ip>5__2 = CS$<>8__locals6._characterData.IP;
							CS$<>8__locals6._openingDetailPanel = (byte)(1) != 0;
							break;
						case 1:
							if (CS$<>8__locals6._characterData == null)
							{
								goto end_IL_0032;
							}
							num2 = 0;
							continue;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (!CS$<>8__locals6._openingDetailPanel)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0032;
						}
						try
						{
							num2 = num switch
							{
								2 => 0, 
								0 => 3, 
								1 => 6, 
								_ => 1, 
							};
							while (true)
							{
								switch (num2)
								{
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_035e;
								case 3:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0243;
								default:
									eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)<ip>5__2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_0243;
								case 8:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 4:
									eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)((int)<ip>5__2), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_038d;
								case 6:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_038d;
								case 9:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterDetailsPanel, int, bool, System.Action, string>(((int)<ip>5__2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (System.Action)((System.Action)(() =>
									{
										((ETTask)(((RoleItem)(CS$<>8__locals6)).BackFromCharacterDetail())).Coroutine();
									})), (string)("CharacterCreatTeamPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_035e;
								case 2:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										break;
									}
									num2 = 4;
									continue;
								case 5:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 7:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 10:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0243:
									num2 = 2;
									continue;
									IL_038d:
									num2 = 9;
									continue;
									IL_035e:
									num2 = 10;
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
									CS$<>8__locals6._openingDetailPanel = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
						end_IL_0032:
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
		private struct <PlayByAnimEvent>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RoleItem <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RoleItem roleItem = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 0, 
						2 => 1, 
						0 => 7, 
						_ => 13, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0344;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0338;
						case 5:
							num2 = ((animEvent != (UIAnimationAdapter.UIAnimEvent)(1)) ? 12 : 14);
							break;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 9:
							((RoleItem)(roleItem)).RefreshSelectState();
							eTTask = ((ETTask)(((RoleItem)(roleItem)).PlayVisibilityAnimation((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_0338;
						default:
							if (!((RoleItem)(roleItem)).CanPlayAnimation())
							{
								goto end_IL_0037;
							}
							num2 = 3;
							break;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0285;
						case 12:
							eTTask = ((ETTask)(((RoleItem)(roleItem)).<>n__0((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0285;
						case 3:
							num2 = ((animEvent == UIAnimationAdapter.UIAnimEvent.Show) ? 9 : 5);
							break;
						case 14:
							{
								eTTask = ((ETTask)(((RoleItem)(roleItem)).PlayVisibilityAnimation((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									break;
								}
								goto IL_0344;
							}
							IL_0344:
							num2 = 11;
							break;
							IL_0285:
							num2 = 10;
							break;
							IL_0338:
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
		private struct <PlayVisibilityAnimation>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RoleItem <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private int <version>5__2;

			private int <current>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RoleItem roleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 5);
					ETTask eTTask = default;
					UIAnimEventItem uIAnimEventItem = default;
					int num6 = default;
					int num3 = default;
					UnityEngine.AnimationState animationState = default;
					while (true)
					{
						int num5;
						int num4;
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_046f;
						case 20:
							((ETTask)(eTTask)).GetResult();
							goto IL_009f;
						case 17:
							((RoleItem)(roleItem)).SampleRoleEvent((UIAnimEventItem)(uIAnimEventItem), (((byte)(1))) != 0);
							goto end_IL_0037;
						case 19:
							num5 = num6;
							((RoleItem)(roleItem)).CancelVisibilityAnimation();
							roleItem._hiding = animEvent == (UIAnimationAdapter.UIAnimEvent)(1);
							roleItem._showDeferred = (byte)(0) != 0;
							roleItem._needsShow = (byte)(0) != 0;
							if (roleItem._hiding)
							{
								num3 = num5;
								num2 = 16;
								continue;
							}
							goto IL_04c7;
						default:
							if (num != (1))
							{
								num2 = 22;
								continue;
							}
							break;
						case 11:
							if (!((RoleItem)(roleItem)).CanPlayAnimation())
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						case 15:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_046f;
						case 12:
							if (roleItem._visibilityVersion == <current>5__3)
							{
								num2 = 11;
								continue;
							}
							goto end_IL_0037;
						case 13:
							num4 = 0;
							goto IL_04ab;
						case 10:
						{
							UIAnimationAdapter.UIAnimEvent? visibilityEvent = roleItem._visibilityEvent;
							UIAnimationAdapter.UIAnimEvent uIAnimEvent = animEvent;
							if (ExprUtility.And(((visibilityEvent.GetValueOrDefault() == uIAnimEvent) ? 1 : 0), (visibilityEvent.HasValue ? 1 : 0)) != 0)
							{
								num2 = 12;
								continue;
							}
							goto end_IL_0037;
						}
						case 18:
							uIAnimEventItem = ((RoleItem)(roleItem)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent));
							if (uIAnimEventItem != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 7:
							if (((UnityEngine.AnimationState)(animationState)).speed == 1913848805)
							{
								num2 = 0;
								continue;
							}
							goto IL_031b;
						case 16:
							num5 = num3;
							((RoleItem)(roleItem)).CancelSelectionAnimation();
							goto IL_04c7;
						case 22:
							if (!((RoleItem)(roleItem)).CanPlayAnimation())
							{
								goto end_IL_0037;
							}
							num2 = 18;
							continue;
						case 14:
							<current>5__3 = roleItem._visibilityVersion;
							goto IL_009f;
						case 4:
						{
							UIAnimationAdapter.UIAnimEvent? visibilityEvent = roleItem._visibilityEvent;
							UIAnimationAdapter.UIAnimEvent uIAnimEvent = animEvent;
							num2 = ((ExprUtility.And(((visibilityEvent.GetValueOrDefault() == uIAnimEvent) ? 1 : 0), (visibilityEvent.HasValue ? 1 : 0)) != 0) ? 14 : 1);
							continue;
						}
						case 0:
							num4 = ((((UnityEngine.AnimationState)(animationState)).time == 1913848805) ? 1 : 0);
							goto IL_04ab;
						case 1:
							animationState = ((RoleItem)(roleItem)).GetRoleAnimationState((UIAnimEventItem)(((RoleItem)(roleItem)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(0))), (((byte)(0))) != 0);
							if (animEvent == (UIAnimationAdapter.UIAnimEvent)(1))
							{
								num2 = 21;
								continue;
							}
							goto IL_031b;
						case 21:
							if ((TrackedReference)(animationState) != (TrackedReference)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_031b;
						case 2:
							if (((UnityEngine.AnimationState)(animationState)).enabled)
							{
								num2 = 7;
								continue;
							}
							goto IL_031b;
						case 9:
							((RoleItem)(roleItem)).GetRoleAnimationState((UIAnimEventItem)(uIAnimEventItem), (((byte)(1))) != 0);
							<version>5__2 = roleItem._visibilityVersion;
							roleItem._visibilityEvent = animEvent;
							break;
						case 8:
							{
								num2 = ((num3 != 0) ? 17 : 9);
								continue;
							}
							IL_009f:
							num2 = 10;
							continue;
							IL_046f:
							num2 = 20;
							continue;
							IL_031b:
							num2 = 13;
							continue;
							IL_04c7:
							num3 = num5;
							num2 = 8;
							continue;
							IL_04ab:
							num6 = num4;
							num2 = 19;
							continue;
						}
						try
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0520;
								case 1:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									eTTask = ((ETTask)(((UIAnimationAdapter)(((RoleItemBase)(roleItem)).u_ComRoleItemUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0520;
								default:
									num2 = ((num == (1)) ? 4 : 0);
									continue;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0520:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									if (roleItem._visibilityVersion == <version>5__2)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									roleItem._visibilityEvent = null;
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

		private IPCharacterData _characterData;

		private bool _isUnlocked;

		private bool _inTeam;

		private bool _inCommission;

		private cfg.Cultivation.CCultivationStatus _cultivationStatus;

		private Action<IPCharacterData> _onSelectCallback;

		private const string SelectEvent = "UI_RoleItem_Select";

		private const string NormalEvent = "UI_RoleItem_Normal";

		private UnityEngine.Animation _animation;

		private bool? _lastSelected;

		private bool _needsShow = (byte)(1) != 0;

		private bool _showDeferred;

		private bool _hiding;

		private UIAnimationAdapter.UIAnimEvent? _visibilityEvent;

		private int _visibilityVersion;

		private bool isActive;

		private bool _openingDetailPanel;

		private readonly List<cfg.Cultivation.ESpecialityType> _specialityData = new List<cfg.Cultivation.ESpecialityType>(CultivationViewUtil.SpecialityOrder);

		private PooledUIElementCollection<Item_OptionCard> _specialityItems;

		private readonly List<cfg.Cultivation.EAttributeType> _attributeData = new List<cfg.Cultivation.EAttributeType>(CultivationViewUtil.AttributeOrder);

		private PooledUIElementCollection<Item_SkillRating> _skillRatingItems;

		private readonly List<int> _starData = new List<int>();

		private PooledUIElementCollection<StarLevelItem> _starItems;

		protected override void Initialize()
		{
			((RoleItemBase)(this)).u_ComRoleItemButton.btnAudioId = 9999;
			((Btn_Common_SmallBase)(((RoleItemBase)(this)).u_UIBtn_Detail)).u_ComClickUIButton.btnAudioId = ExprUtility.Multiply((485846617), (-509936297));
			_animation = ((UnityEngine.Component)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
			_specialityItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_OptionCard>((UIBase)(this));
			_skillRatingItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillRating>((UIBase)(this));
			_starItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<StarLevelItem>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			_needsShow = (byte)(1) != 0;
			_hiding = (byte)(0) != 0;
			_lastSelected = null;
		}

		protected override void OnDisable()
		{
			((RoleItem)(this)).ResetAnimationState();
		}

		protected override void OnDestroy()
		{
			((RoleItem)(this)).ReleaseAnimationState();
		}

		[AsyncStateMachine(typeof(<PlayByAnimEvent>d__28))]
		public unsafe override ETTask PlayByAnimEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayByAnimEvent>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CanPlayAnimation()
		{
						goto __obf_state_868_default;
			__obf_state_868_2:
				return ((Behaviour)(_animation)).isActiveAndEnabled;
			__obf_state_868_4:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_868_1;
				}
				goto IL_0078;
			__obf_state_868_5:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_868_4;
				}
				goto IL_0078;
			__obf_state_868_default:
				if (_characterData != null)
				{
					goto __obf_state_868_5;
				}
				goto IL_0078;
			__obf_state_868_1:
				if ((UnityEngine.Object)(_animation) != (UnityEngine.Object)(null))
				{
					goto __obf_state_868_2;
				}
				goto IL_0078;
			__obf_state_868_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0078:
				goto __obf_state_868_3;


		}

		private void CancelVisibilityAnimation()
		{
			_visibilityVersion += 1;
			_visibilityEvent = null;
			((RoleItem)(this)).StopRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(0))));
			((RoleItem)(this)).StopRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(1))));
			((RoleItem)(this)).StopRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(2))));
		}

		private UIAnimEventItem GetVisibilityEvent(UIAnimationAdapter.UIAnimEvent animEvent)
		{
			int num = 1;
			UIAnimSetting uIAnimSetting = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_008e;
					}
					num = 3;
					break;
				case 3:
					obj2 = ((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter.animSetting;
					goto IL_008e;
				case 0:
				{
					if (!uIAnimSetting.animationEventMappings.TryGetValue(animEvent, out var value))
					{
						goto IL_0038;
					}
					return value;
				}
				case 2:
					{
						uIAnimSetting = (UIAnimSetting)obj;
						if ((UnityEngine.Object)(uIAnimSetting) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0038;
					}
					IL_0038:
					return null;
					IL_008e:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private UIAnimEventItem GetSelectionEvent(string eventName)
		{
			int num = 1;
			UIAnimSetting uIAnimSetting = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					uIAnimSetting = (UIAnimSetting)obj2;
					if ((UnityEngine.Object)(uIAnimSetting) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_001e;
				case 3:
					obj = ((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter.animSetting;
					goto IL_008b;
				case 0:
				{
					if (!uIAnimSetting.customEventMappings.TryGetValue(eventName, out var value))
					{
						goto IL_001e;
					}
					return value;
				}
				default:
					{
						if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						obj = null;
						goto IL_008b;
					}
					IL_008b:
					obj2 = obj;
					num = 2;
					break;
					IL_001e:
					return null;
				}
			}
		}

		private UnityEngine.AnimationState GetRoleAnimationState(UIAnimEventItem item, bool resetTime = false)
		{
			int num = 2;
			UnityEngine.AnimationState animationState = default;
			string text = default;
			UIAnimSetting animSetting = default;
			AnimationClip runtimeAnimClip = default;
			AnimMappingItem value = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((UnityEngine.AnimationState)(animationState)).layer = (item.layer);
					((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(8);
					if (resetTime)
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					if (string.IsNullOrEmpty(item.ClipName))
					{
						goto IL_003f;
					}
					num = 9;
					continue;
				case 9:
					text = item.ClipName;
					animSetting = ((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter.animSetting;
					if ((UnityEngine.Object)(animSetting) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0148;
				case 3:
					animationState = ((UnityEngine.Animation)(_animation))[(string)(text)];
					if ((TrackedReference)(animationState) != (TrackedReference)(null))
					{
						num = 10;
						continue;
					}
					break;
				case 1:
					runtimeAnimClip = value.runtimeAnimClip;
					text = ((UnityEngine.Object)(runtimeAnimClip)).name;
					if ((UnityEngine.Object)(((UnityEngine.Animation)(_animation)).GetClip((string)(text))) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0148;
				case 5:
					if (!(UnityEngine.Object)(value.runtimeAnimClip) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0175;
				case 8:
					((UnityEngine.AnimationState)(animationState)).time = (1913848805);
					break;
				case 6:
					if (animSetting.animationMappings.TryGetValue(text, out value) && value != null)
					{
						num = 0;
						continue;
					}
					goto IL_0148;
				default:
					if (!(UnityEngine.Object)(_animation) == (UnityEngine.Object)(null) && item != null)
					{
						num = 7;
						continue;
					}
					goto IL_003f;
				case 4:
					((UnityEngine.Animation)(_animation)).AddClip((AnimationClip)(runtimeAnimClip), (string)(text));
					goto IL_0148;
				case 0:
					{
						if (value.playMode == AnimPlayMode.Animation)
						{
							num = 5;
							continue;
						}
						goto IL_0175;
					}
					IL_003f:
					return null;
					IL_0175:
					return null;
					IL_0148:
					num = 3;
					continue;
				}
				break;
			}
			return animationState;
		}

		private void SampleRoleEvent(UIAnimEventItem item, bool atEnd)
		{
			int num = 0;
			UnityEngine.AnimationState animationState2 = default;
			UnityEngine.AnimationState animationState = default;
			UnityEngine.AnimationState animationState5 = default;
			UnityEngine.AnimationState animationState3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RoleItem)(this)).CanPlayAnimation())
					{
						num = 1;
						break;
					}
					return;
				case 1:
					animationState2 = ((RoleItem)(this)).GetRoleAnimationState((UIAnimEventItem)(item), (((byte)(0))) != 0);
					if (!(TrackedReference)(animationState2) == (TrackedReference)(null))
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					IEnumerator enumerator = _animation.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f4:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									((UnityEngine.AnimationState)(animationState)).enabled = (((byte)(0))) != 0;
									break;
								default:
									animationState = (UnityEngine.AnimationState)enumerator.Current;
									if (((UnityEngine.AnimationState)(animationState)).layer == ((UnityEngine.AnimationState)(animationState2)).layer)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0085;
								}
								goto IL_00f4;
								continue;
								end_IL_0085:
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
					num = 1;
					while (true)
					{
						UnityEngine.AnimationState animationState4;
						float num3;
						switch (num)
						{
						case 0:
							animationState4 = animationState5;
							num3 = ((UnityEngine.AnimationState)(animationState2)).length;
							goto IL_01b6;
						case 3:
							animationState4 = animationState5;
							num3 = 1913848805;
							goto IL_01b6;
						case 2:
							{
								((UnityEngine.AnimationState)(animationState3)).time = (num2);
								((UnityEngine.AnimationState)(animationState2)).weight = (1908845755);
								((UnityEngine.Animation)(_animation)).Sample();
								return;
							}
							IL_01b6:
							num2 = num3;
							animationState3 = animationState4;
							num = 2;
							continue;
						}
						((UnityEngine.AnimationState)(animationState2)).enabled = (((byte)(1))) != 0;
						((UnityEngine.AnimationState)(animationState2)).speed = (1913848805);
						UnityEngine.AnimationState animationState6 = animationState2;
						if (!atEnd)
						{
							animationState5 = animationState6;
							num = 3;
						}
						else
						{
							animationState5 = animationState6;
							num = 0;
						}
					}
				}
				}
			}
		}

		private void StopRoleEvent(UIAnimEventItem item)
		{
			if (item == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIAnimationAdapter)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter)).Stop((string)(item.ClipName));
					return;
				}
				if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void CancelSelectionAnimation()
		{
			((RoleItem)(this)).StopRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetSelectionEvent((string)("UI_RoleItem_Select"))));
			((RoleItem)(this)).StopRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetSelectionEvent((string)("UI_RoleItem_Normal"))));
		}

		private void PlaySelectionEvent(string eventName)
		{
			UIAnimEventItem uIAnimEventItem = default;
						goto __obf_state_869_default;
			__obf_state_869_1:
				uIAnimEventItem = ((RoleItem)(this)).GetSelectionEvent((string)(eventName));
				if (uIAnimEventItem != null)
				{
					goto __obf_state_869_2;
				}
				return;
			__obf_state_869_default:
				if (!((RoleItem)(this)).CanPlayAnimation())
				{
					return;
				}
				goto __obf_state_869_1;
			__obf_state_869_2:
				((RoleItem)(this)).CancelSelectionAnimation();
				((RoleItem)(this)).GetRoleAnimationState((UIAnimEventItem)(uIAnimEventItem), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((ETTask)(((UIAnimationAdapter)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter)).PlayByCustomAnimEvent((string)(eventName)))).Coroutine();
				return;


		}

		private void ResetAnimationState()
		{
			((RoleItem)(this)).CancelVisibilityAnimation();
			((RoleItem)(this)).CancelSelectionAnimation();
			_needsShow = (byte)(1) != 0;
			_showDeferred = (byte)(0) != 0;
			_hiding = (byte)(0) != 0;
			_lastSelected = null;
		}

		public void ReleaseAnimationState()
		{
			((RoleItem)(this)).ResetAnimationState();
			_openingDetailPanel = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_characterData = null;
			_onSelectCallback = null;
		}

		[AsyncStateMachine(typeof(<PlayVisibilityAnimation>d__40))]
		private unsafe ETTask PlayVisibilityAnimation(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayVisibilityAnimation>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCreatAvatarAction()
		{
			int num = 5;
			Action<IPCharacterData> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (_isUnlocked ? 7 : 0);
					break;
				case 0:
				{
					string text = Lang.GetText((300760), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((426809416));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					if (_characterData != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
				{
					Action<IPCharacterData> onSelectCallback = _onSelectCallback;
					if (onSelectCallback == null)
					{
						action = onSelectCallback;
						num = 2;
					}
					else
					{
						action = onSelectCallback;
						num = 6;
					}
					break;
				}
				case 7:
					if (!_inCommission)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					return;
				case 3:
					if (!_hiding)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					action(_characterData);
					return;
				}
			}
		}

		protected override void OnEventBtnDeatailAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text = Lang.GetText((1433017), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((-916906560), (1283624135))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((!DungeonNewbieGuide.IsFirstEnterRunning) ? 2 : 0);
					break;
				case 2:
					((ETTask)(((RoleItem)(this)).OpenCharacterDetailPanel())).Coroutine();
					return;
				}
			}
		}

		protected override void OnEventBtnRedAction()
		{
			((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComMarkItemRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			isActive = (isActive ? 1 : 0) == 0;
		}

		protected override void OnEventShowLeaderStatusAction()
		{
			int num = 3;
			PanelMgr panelMgr2 = default;
			LoadPrefabData loadPrefabData2 = default;
			LoadPrefabData loadPrefabData3 = default;
			Action<object> onOpenAction = default;
			while (true)
			{
				PanelMgr panelMgr3;
				LoadPrefabData loadPrefabData4;
				LoadPrefabData loadPrefabData5;
				Action<object> action;
				switch (num)
				{
				case 0:
					panelMgr3 = panelMgr2;
					loadPrefabData4 = loadPrefabData2;
					loadPrefabData5 = loadPrefabData3;
					action = (<>c.<>9__44_1 = (object ui) =>
					{
						int num2 = 4;
						RectTransform ownerRectTransform = default;
						CommonStatusTips commonStatusTips = default;
						CommonStatusTips commonStatusTips3 = default;
						CommonStatusTips commonStatusTips5 = default;
						int num6 = default;
						int num4 = default;
						while (true)
						{
							int num3;
							CommonStatusTips commonStatusTips4;
							int num5;
							switch (num2)
							{
							case 2:
								num3 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0136;
							case 0:
								ownerRectTransform = commonStatusTips.OwnerRectTransform;
								if (((RectTransform)(ownerRectTransform)).pivot.x == 1913848805)
								{
									num2 = 2;
									break;
								}
								num3 = -1;
								goto IL_0136;
							case 6:
								commonStatusTips4 = commonStatusTips3;
								num5 = 0;
								goto IL_015d;
							case 5:
								((CommonStatusTips)(commonStatusTips5)).SetArrowDir((num6));
								return;
							case 3:
								commonStatusTips4 = commonStatusTips3;
								num5 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_015d;
							case 1:
							{
								float x = (float)num4 * 479382049;
								RectTransform rectTransform = ownerRectTransform;
								((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) + (new Vector3(x, 942803408)));
								CommonStatusTips commonStatusTips2 = commonStatusTips;
								if (!(Mathf.Abs((((RectTransform)(ownerRectTransform)).pivot.x)) < -787880427))
								{
									commonStatusTips3 = commonStatusTips2;
									num2 = 3;
								}
								else
								{
									commonStatusTips3 = commonStatusTips2;
									num2 = 6;
								}
								break;
							}
							default:
								{
									commonStatusTips = ui as CommonStatusTips;
									if (commonStatusTips == null)
									{
										return;
									}
									num2 = 0;
									break;
								}
								IL_0136:
								num4 = num3;
								num2 = 1;
								break;
								IL_015d:
								num6 = num5;
								commonStatusTips5 = commonStatusTips4;
								num2 = 5;
								break;
							}
						}
					});
					goto IL_00d8;
				case 2:
					panelMgr3 = YIUIFramework.Singleton<PanelMgr>.Inst;
					loadPrefabData4 = new LoadPrefabData
					{
						ContentPrefabPath = "VGameUI/Common/Prefabs/CommonStatusTips.prefab",
						Position = ((Graphic)(((RoleItemBase)(this)).u_ComIcon_StatusImage)).rectTransform,
						UIType = typeof(CommonStatusTips),
						SetupUIAction = (object ui) =>
						{
							int num2 = 0;
							CommonStatusTips commonStatusTips = default;
							while (true)
							{
								switch (num2)
								{
								default:
									commonStatusTips = ui as CommonStatusTips;
									if (commonStatusTips == null)
									{
										return;
									}
									break;
								case 1:
									((CommonStatusTips)(commonStatusTips)).OpenTips((cfg.Cultivation.CCultivationStatus)(_cultivationStatus), (0), (Action<bool>)(null));
									return;
								}
								num2 = 1;
							}
						}
					};
					loadPrefabData5 = loadPrefabData4;
					action = <>c.<>9__44_1;
					if (action == null)
					{
						onOpenAction = action;
						loadPrefabData3 = loadPrefabData5;
						loadPrefabData2 = loadPrefabData4;
						panelMgr2 = panelMgr3;
						num = 0;
						break;
					}
					goto IL_00d8;
				default:
					if (_cultivationStatus == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						PanelMgr panelMgr = panelMgr2;
						LoadPrefabData loadPrefabData = loadPrefabData2;
						loadPrefabData3.OnOpenAction = onOpenAction;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<LoadPrefabPanel, LoadPrefabData>((LoadPrefabData)(loadPrefabData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_00d8:
					onOpenAction = action;
					loadPrefabData3 = loadPrefabData5;
					loadPrefabData2 = loadPrefabData4;
					panelMgr2 = panelMgr3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenCharacterDetailPanel>d__45))]
		private unsafe ETTask OpenCharacterDetailPanel()
		{
			<OpenCharacterDetailPanel>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterDetail>d__46))]
		private unsafe ETTask BackFromCharacterDetail()
		{
			<BackFromCharacterDetail>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public IPCharacterData GetCharacterData()
		{
			return _characterData;
		}

		public void SetCharacterData(IPCharacterData characterData, Action<IPCharacterData> onSelectCallback, bool inTeam = false, bool deferShow = false)
		{
			int num = 1;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			RoleItem roleItem3 = default;
			Scene scene = default;
			RoleItem roleItem = default;
			int inCommission = default;
			while (true)
			{
				object obj;
				RoleItem roleItem2;
				int num2;
				switch (num)
				{
				case 13:
					scenarioComponent = (ScenarioComponent)obj2;
					if (scenarioComponent != null)
					{
						roleItem3 = this;
						num = 8;
					}
					else
					{
						roleItem3 = this;
						num = 7;
					}
					break;
				case 4:
					if (_characterData.IP != characterData.IP)
					{
						goto IL_0129;
					}
					goto IL_015c;
				case 2:
					num = ((!_showDeferred) ? 11 : 5);
					break;
				default:
					if (_characterData != null && characterData != null)
					{
						num = 4;
						break;
					}
					goto IL_0129;
				case 5:
					((RoleItem)(this)).PrepareShowAnimation();
					return;
				case 9:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_020a;
				case 6:
				{
					_isUnlocked = _characterData.Unlocked;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 12;
					}
					else
					{
						scene = clientScene;
						num = 9;
					}
					break;
				}
				case 12:
					obj = null;
					goto IL_020a;
				case 7:
					roleItem2 = roleItem3;
					num2 = 0;
					goto IL_0230;
				case 0:
					_showDeferred = deferShow;
					_inTeam = inTeam;
					_characterData = characterData;
					_onSelectCallback = onSelectCallback;
					if (_characterData == null)
					{
						return;
					}
					num = 6;
					break;
				case 11:
					((RoleItem)(this)).PlayShowAnimation();
					return;
				case 10:
					((RoleItem)(this)).ReleaseAnimationState();
					goto IL_015c;
				case 8:
					roleItem2 = roleItem3;
					num2 = (((ScenarioComponent)(scenarioComponent)).IsCharacterInCommission((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP)) ? 1 : 0);
					goto IL_0230;
				case 3:
					{
						roleItem._inCommission = (byte)inCommission != 0;
						((RoleItem)(this)).UpdateUI();
						((RoleItem)(this)).UpdateSpecialities();
						((RoleItem)(this)).UpdateAttributes();
						((RoleItem)(this)).UpdateStars();
						((RoleItem)(this)).UpdateLeaderStatus();
						if (_needsShow)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_0129:
					num = 10;
					break;
					IL_0230:
					inCommission = num2;
					roleItem = roleItem2;
					num = 3;
					break;
					IL_015c:
					num = 0;
					break;
					IL_020a:
					obj2 = obj;
					num = 13;
					break;
				}
			}
		}

		private void UpdateLeaderStatus()
		{
			int num2 = default;
						goto __obf_state_870_default;
			__obf_state_870_0:
				_cultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num2));
				if (_cultivationStatus == null)
				{
					return;
				}
				goto __obf_state_870_4;
			__obf_state_870_default:
				_cultivationStatus = null;
				((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComIcon_StatusImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num2 = _characterData.LeaderStatusID;
				if (num2 <= 0)
				{
					goto __obf_state_870_1;
				}
				goto IL_0062;
			__obf_state_870_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_870_0;
			__obf_state_870_1:
				num2 = LeaderStatusPreviewHelper.GetPreviewLeaderStatusId((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP));
				goto IL_0062;
			__obf_state_870_4:
				{
					((Graphic)(((RoleItemBase)(this)).u_ComIcon_StatusImage)).color = (Color.white);
					((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComIcon_StatusImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(((RoleItemBase)(this)).u_ComIcon_StatusImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(_cultivationStatus)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			IL_0062:
				goto __obf_state_870_2;


		}

		public void HideMark()
		{
			_inTeam = (byte)(0) != 0;
			((RoleItem)(this)).RefreshSelectState();
		}

		public void ShowMark()
		{
			_inTeam = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((RoleItem)(this)).RefreshSelectState();
		}

		private void RefreshSelectState()
		{
			int num = 3;
			RoleItem roleItem2 = default;
			string text = default;
			RoleItem roleItem5 = default;
			int num8 = default;
			RoleItem roleItem3 = default;
			bool flag2 = default;
			int num5 = default;
			bool flag = default;
			bool flag3 = default;
			object obj = default;
			UIAnimEventItem uIAnimEventItem = default;
			int num2 = default;
			int num6 = default;
			while (true)
			{
				RoleItem roleItem4;
				int num7;
				int num4;
				int num3;
				int num9;
				switch (num)
				{
				case 12:
					roleItem4 = roleItem2;
					num7 = 2;
					goto IL_0321;
				case 4:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02cd;
				case 9:
					num3 = 0;
					goto IL_0331;
				case 14:
					((RoleItem)(this)).PlaySelectionEvent((string)(text));
					return;
				case 7:
					if (!_needsShow)
					{
						return;
					}
					goto IL_0297;
				case 13:
					num4 = (_inCommission ? 1 : 0);
					goto IL_02cd;
				case 8:
					((RoleItemBase)(roleItem5)).ApplyStateSwitchingStatus((RoleItemBase.ESwitchingStatus)(num8));
					if (((RoleItem)(this)).CanPlayAnimation())
					{
						num = 10;
						break;
					}
					return;
				case 19:
					num3 = (((_needsShow ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0331;
				case 21:
					roleItem4 = roleItem3;
					num7 = 0;
					goto IL_0321;
				case 15:
					flag2 = (byte)num5 != 0;
					num = (flag2 ? 2 : 17);
					break;
				case 0:
					_lastSelected = flag;
					num = (flag3 ? 14 : 6);
					break;
				case 2:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02db;
				default:
					num = ((!_isUnlocked) ? 4 : 13);
					break;
				case 10:
					if (_hiding)
					{
						return;
					}
					num = 18;
					break;
				case 17:
					num9 = (_inTeam ? 1 : 0);
					goto IL_02db;
				case 18:
					if (_lastSelected == flag)
					{
						num = 7;
						break;
					}
					goto IL_0297;
				case 22:
					text = (string)obj;
					uIAnimEventItem = ((RoleItem)(this)).GetSelectionEvent((string)(text));
					if (uIAnimEventItem == null)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					roleItem4 = roleItem3;
					num7 = 1;
					goto IL_0321;
				case 16:
					flag3 = (byte)num2 != 0;
					obj = ((!flag) ? "UI_RoleItem_Normal" : "UI_RoleItem_Select");
					num = 22;
					break;
				case 20:
					flag = (byte)num6 != 0;
					if (!flag2)
					{
						roleItem2 = this;
						num = 23;
					}
					else
					{
						roleItem2 = this;
						num = 12;
					}
					break;
				case 5:
					if (_lastSelected.Value != flag)
					{
						num = 19;
						break;
					}
					goto IL_0274;
				case 23:
				{
					RoleItem roleItem = roleItem2;
					if (!flag)
					{
						roleItem3 = roleItem;
						num = 21;
					}
					else
					{
						roleItem3 = roleItem;
						num = 11;
					}
					break;
				}
				case 1:
					if (_lastSelected.HasValue)
					{
						num = 5;
						break;
					}
					goto IL_0274;
				case 6:
					{
						((RoleItem)(this)).CancelSelectionAnimation();
						((RoleItem)(this)).SampleRoleEvent((UIAnimEventItem)(uIAnimEventItem), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0331:
					num2 = num3;
					num = 16;
					break;
					IL_02cd:
					num5 = num4;
					num = 15;
					break;
					IL_0274:
					num = 9;
					break;
					IL_0321:
					num8 = num7;
					roleItem5 = roleItem4;
					num = 8;
					break;
					IL_0297:
					num = 1;
					break;
					IL_02db:
					num6 = num9;
					num = 20;
					break;
				}
			}
		}

		public void PrepareShowAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_showDeferred = (byte)(1) != 0;
					_needsShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (!((RoleItem)(this)).CanPlayAnimation())
					{
						return;
					}
					break;
				case 0:
				{
					((RoleItem)(this)).CancelVisibilityAnimation();
					_hiding = (byte)(0) != 0;
					((RoleItem)(this)).RefreshSelectState();
					UIAnimEventItem uIAnimEventItem = ((RoleItem)(this)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
					((RoleItem)(this)).GetRoleAnimationState((UIAnimEventItem)(uIAnimEventItem), (((byte)(0))) != 0);
					((UIAnimationAdapter)(((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter)).SampleInitHide();
					return;
				}
				}
				num = 0;
			}
		}

		public void FinishDeferredShow()
		{
						goto __obf_state_871_default;
			__obf_state_871_0:
				if (!((RoleItem)(this)).CanPlayAnimation())
				{
					return;
				}
				goto __obf_state_871_1;
			__obf_state_871_2:
				if (_hiding)
				{
					return;
				}
				goto __obf_state_871_0;
			__obf_state_871_default:
				if (!_showDeferred)
				{
					return;
				}
				goto __obf_state_871_2;
			__obf_state_871_1:
				((RoleItem)(this)).CancelVisibilityAnimation();
				((RoleItem)(this)).RefreshSelectState();
				_showDeferred = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_needsShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((RoleItem)(this)).SampleRoleEvent((UIAnimEventItem)(((RoleItem)(this)).GetVisibilityEvent((UIAnimationAdapter.UIAnimEvent)(0))), (((byte)(1))) != 0);
				return;


		}

		public void PlayShowAnimation()
		{
						goto __obf_state_872_default;
			__obf_state_872_3:
				if (_hiding)
				{
					return;
				}
				goto __obf_state_872_1;
			__obf_state_872_0:
				if (!_showDeferred)
				{
					goto __obf_state_872_3;
				}
				return;
			__obf_state_872_default:
				if (((RoleItem)(this)).CanPlayAnimation())
				{
					goto __obf_state_872_0;
				}
				return;
			__obf_state_872_1:
				((RoleItem)(this)).RefreshSelectState();
				((UIBase)(this)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (0));
				((ETTask)(((UIBase)(this)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
				return;


		}

		public void PlaySelectAnimation()
		{
						goto __obf_state_873_default;
			__obf_state_873_default:
				if (_isUnlocked)
				{
					goto __obf_state_873_1;
				}
				return;
			__obf_state_873_3:
				if (_hiding)
				{
					return;
				}
				goto __obf_state_873_4;
			__obf_state_873_0:
				if (!_inTeam)
				{
					return;
				}
				goto __obf_state_873_3;
			__obf_state_873_1:
				if (!_inCommission)
				{
					goto __obf_state_873_0;
				}
				return;
			__obf_state_873_4:
				((RoleItem)(this)).PlaySelectionEvent((string)("UI_RoleItem_Select"));
				return;


		}

		private void UpdateUI()
		{
			cfg.ip_character.CIPCharacter cIPCharacter = default;
						goto __obf_state_874_default;
			__obf_state_874_1:
				if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_874_8;
				}
				goto IL_0155;
			__obf_state_874_default:
				if (_characterData == null)
				{
					return;
				}
				goto __obf_state_874_5;
			__obf_state_874_8:
				((TMP_Text)(((RoleItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(_characterData.FavorLevel.ToString());
				goto IL_0155;
			__obf_state_874_4:
				((Selectable)(((RoleItemBase)(this)).u_ComRoleItemButton)).interactable = ((((_inCommission ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComBtn_RedRectTransform)).gameObject)).SetActive(((((_isUnlocked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				((RoleItem)(this)).UpdateLockStatus();
				((RoleItem)(this)).RefreshSelectState();
				if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComMarkItemRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_874_3;
				}
				return;
			__obf_state_874_0:
				((TMP_Text)(((RoleItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
				goto IL_0236;
			__obf_state_874_5:
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP));
				if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null) && cIPCharacter != null)
				{
					goto __obf_state_874_0;
				}
				goto IL_0236;
			__obf_state_874_3:
				((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComMarkItemRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_874_2:
				((RawImage)(((RoleItemBase)(this)).u_ComNormalIconImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null), (((byte)(0))) != 0);
				goto IL_0220;
			__obf_state_874_6:
				{
					if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComNormalIconImage) != (UnityEngine.Object)(null))
					{
						goto __obf_state_874_2;
					}
					goto IL_0220;
				}
			IL_0220:
				goto __obf_state_874_1;
			IL_0155:
				goto __obf_state_874_4;
			IL_0236:
				goto __obf_state_874_6;


		}

		private void UpdateLockStatus()
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					((RoleItemBase)(this)).ApplyStateLocked((RoleItemBase.ELocked)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 6:
					num = ((!_isUnlocked) ? 2 : 5);
					break;
				default:
					if ((UnityEngine.Object)(((RoleItemBase)(this)).u_ComNode_LockStatusRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 2:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012c;
				case 1:
					((RoleItemBase)(this)).ApplyStateLocked((RoleItemBase.ELocked)(0));
					return;
				case 4:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((RoleItemBase)(this)).u_ComNode_LockStatusRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((!_isUnlocked) ? 7 : 3);
					break;
				}
				case 5:
					num2 = (_inCommission ? 1 : 0);
					goto IL_012c;
				case 3:
					{
						if (_inCommission)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_012c:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}

		private void UpdateSpecialities()
		{
			Dictionary<int, int> specialities = _characterData.Specialities;
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.ESpecialityType>)(_specialityData), (PooledUIElementCollection<Item_OptionCard>)(_specialityItems), (Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)((Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)((cfg.Cultivation.ESpecialityType eSpecialityType, Item_OptionCard item, int idx) =>
			{
				int num = 1;
				int num3 = default;
				while (true)
				{
					int num4;
					switch (num)
					{
					case 3:
					{
						if (!specialities.TryGetValue((int)eSpecialityType, out var value))
						{
							goto IL_004d;
						}
						num4 = value;
						goto IL_0062;
					}
					default:
						if (specialities != null)
						{
							num = 3;
							break;
						}
						goto IL_004d;
					case 0:
						num4 = 0;
						goto IL_0062;
					case 2:
						{
							int num2 = num3;
							((Item_OptionCard)(item)).Update((cfg.Cultivation.ESpecialityType)((int)eSpecialityType), (num2));
							return;
						}
						IL_0062:
						num3 = num4;
						num = 2;
						break;
						IL_004d:
						num = 0;
						break;
					}
				}
			})), (RectTransform)(((RoleItemBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void UpdateAttributes()
		{
			Dictionary<int, int> attributes = _characterData.Attributes;
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.EAttributeType>)(_attributeData), (PooledUIElementCollection<Item_SkillRating>)(_skillRatingItems), (Action<cfg.Cultivation.EAttributeType, Item_SkillRating, int>)((Action<cfg.Cultivation.EAttributeType, Item_SkillRating, int>)((cfg.Cultivation.EAttributeType eAttributeType, Item_SkillRating item, int idx) =>
			{
				int num = 0;
				int num3 = default;
				while (true)
				{
					int num4;
					switch (num)
					{
					case 3:
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006b;
					default:
						if (attributes != null)
						{
							num = 2;
							break;
						}
						goto IL_0029;
					case 2:
					{
						if (!attributes.TryGetValue((int)eAttributeType, out var value))
						{
							goto IL_0029;
						}
						num4 = value;
						goto IL_006b;
					}
					case 1:
						{
							int num2 = num3;
							((Item_SkillRating)(item)).Update((cfg.Cultivation.EAttributeType)((int)eAttributeType), (num2));
							return;
						}
						IL_006b:
						num3 = num4;
						num = 1;
						break;
						IL_0029:
						num = 3;
						break;
					}
				}
			})), (RectTransform)(((RoleItemBase)(this)).u_ComSlot_SkillRatingYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void UpdateStars()
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 6:
					num5 = 0;
					goto IL_00da;
				case 5:
					num = ((num2 < num3) ? 3 : 1);
					break;
				default:
					_starData.Clear();
					num = ((!_isUnlocked) ? 6 : 2);
					break;
				case 2:
					num5 = Mathf.Max((0), (_characterData.Level));
					goto IL_00da;
				case 4:
					num3 = num4;
					num2 = 0;
					goto IL_006d;
				case 3:
					_starData.Add(num2);
					num2 += 1;
					goto IL_006d;
				case 1:
					{
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(_starData), (PooledUIElementCollection<StarLevelItem>)(_starItems), (Action<int, StarLevelItem, int>)(new Action<int, StarLevelItem, int>(SetStarData)), (RectTransform)(((RoleItemBase)(this)).u_ComSlot_StarsYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
						return;
					}
					IL_006d:
					num = 5;
					break;
					IL_00da:
					num4 = num5;
					num = 4;
					break;
				}
			}
		}

		private void SetStarData(int data, StarLevelItem item, int idx)
		{
		}
	}
}
