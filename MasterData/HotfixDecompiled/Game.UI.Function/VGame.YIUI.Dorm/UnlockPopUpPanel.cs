namespace VGame.YIUI.Dorm
{
	[PanelEvent]
	public sealed class UnlockPopUpPanel : UnlockPopUpPanelBase, IYIUIOpen<RewardData>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackFromCharacterDetail>b__21_0>d : IAsyncStateMachine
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
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00cd;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00cd;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00cd:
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
			private struct <<GoToCharacterDetail>b__20_0>d : IAsyncStateMachine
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
						int num2 = ((num == 0) ? 2 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0044;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<DormPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0044;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0044:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<ETTask> <>9__20_0;

			public static Func<ETTask> <>9__21_0;

			[AsyncStateMachine(typeof(<<GoToCharacterDetail>b__20_0>d))]
			internal unsafe ETTask <GoToCharacterDetail>b__20_0()
			{
				<<GoToCharacterDetail>b__20_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<BackFromCharacterDetail>b__21_0>d))]
			internal unsafe ETTask <BackFromCharacterDetail>b__21_0()
			{
				<<BackFromCharacterDetail>b__21_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			public StyleRewardInfo data;

			public string styleName;

			internal void <SetAwardItemData>b__0(Item_CommonItem_1_WithName originItem)
			{
				((Item_CommonItem_1_WithName)(originItem)).UpdateStyleInfo((data.ItemID), (string)(styleName));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterDetail>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UnlockPopUpPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UnlockPopUpPanel unlockPopUpPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 3);
					ETTask eTTask = default;
					int num3 = default;
					object obj = default;
					Func<ETTask> func = default;
					while (true)
					{
						int num4;
						object obj2;
						Func<ETTask> func2;
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)(num3), (string)(obj), (Func<ETTask>)(func)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f8;
						default:
							num2 = ((num == (1)) ? 5 : 7);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0168;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							num4 = num3;
							obj2 = obj;
							func2 = (<>c.<>9__21_0 = [AsyncStateMachine(typeof(<>c.<<BackFromCharacterDetail>b__21_0>d))] () =>
							{
								<>c.<<BackFromCharacterDetail>b__21_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_0257;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num4 = (int)unlockPopUpPanel._characterIP;
							obj2 = "CommonLoadingPanel";
							func2 = <>c.<>9__21_0;
							if (func2 == null)
							{
								func = func2;
								obj = obj2;
								num3 = num4;
								num2 = 9;
								continue;
							}
							goto IL_0257;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DormPanel, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)unlockPopUpPanel._characterIP), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0168;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f8:
							num2 = 1;
							continue;
							IL_0257:
							func = func2;
							obj = obj2;
							num3 = num4;
							num2 = 6;
							continue;
							IL_0168:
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
		private struct <GoToCharacterDetail>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UnlockPopUpPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UnlockPopUpPanel CS$<>8__locals5 = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 4, 
						2 => 11, 
						0 => 7, 
						_ => 1, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					int num3 = default;
					object obj = default;
					Func<ETTask> func = default;
					while (true)
					{
						int num4;
						object obj2;
						Func<ETTask> func2;
						switch (num2)
						{
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0372;
						case 10:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterDetailsPanel, int, bool, System.Action, string>(((int)CS$<>8__locals5._characterIP), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (System.Action)((System.Action)(() =>
							{
								((ETTask)(((UnlockPopUpPanel)(CS$<>8__locals5)).BackFromCharacterDetail())).Coroutine();
							})), (string)("DormPanel"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0372;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 12:
							num4 = num3;
							obj2 = obj;
							func2 = (<>c.<>9__20_0 = [AsyncStateMachine(typeof(<>c.<<GoToCharacterDetail>b__20_0>d))] () =>
							{
								<>c.<<GoToCharacterDetail>b__20_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_0390;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 8;
								continue;
							}
							break;
						default:
							((BasePanel)(CS$<>8__locals5)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)CS$<>8__locals5._characterIP)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0080;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						case 8:
							num4 = (int)CS$<>8__locals5._characterIP;
							obj2 = "CommonLoadingPanel";
							func2 = <>c.<>9__20_0;
							if (func2 == null)
							{
								func = func2;
								obj = obj2;
								num3 = num4;
								num2 = 12;
								continue;
							}
							goto IL_0390;
						case 9:
							eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)(num3), (string)(obj), (Func<ETTask>)(func)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d0;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
							num2 = 10;
							continue;
							IL_0372:
							num2 = 5;
							continue;
							IL_0390:
							func = func2;
							obj = obj2;
							num3 = num4;
							num2 = 9;
							continue;
							IL_0080:
							num2 = 6;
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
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
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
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
							IL_0088:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public UnlockPopUpPanel <>4__this;

			public RewardData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UnlockPopUpPanel unlockPopUpPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 15 : 2);
					ETTask eTTask = default;
					cfg.ip_character.CIPCharacter cIPCharacter2 = default;
					object obj = default;
					List<StyleRewardInfo> styleRewards = default;
					object obj4 = default;
					while (true)
					{
						object obj2;
						object obj3;
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_00ac;
						case 0:
							obj2 = ((cfg.ip_character.CIPCharacter)(cIPCharacter2)).Name;
							goto IL_033d;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
						{
							string text = (string)obj;
							((TMP_Text)(((UnlockPopUpPanelBase)(unlockPopUpPanel)).u_ComTxt_SubTitleTextMeshProUGUI)).text = (string)(UnlockPopUpPanel.BuildSubTitle((string)(text), (List<StyleRewardInfo>)(styleRewards)));
							eTTask = ((ETTask)(((UnlockPopUpPanel)(unlockPopUpPanel)).RefreshAwardList((List<StyleRewardInfo>)(styleRewards)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_026a;
						}
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ac;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 4 : 5);
							continue;
						case 6:
							obj3 = obj4;
							if (obj3 == null)
							{
								obj = obj3;
								num2 = 1;
								continue;
							}
							goto IL_0359;
						case 1:
							obj3 = string.Empty;
							goto IL_0359;
						case 3:
							if (styleRewards.Count != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_02a7;
						case 10:
							((UnlockPopUpPanel)(unlockPopUpPanel)).CompleteCloseWait();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 7:
						{
							cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)data.CharacterIP));
							if (cIPCharacter == null)
							{
								cIPCharacter2 = cIPCharacter;
								num2 = 14;
							}
							else
							{
								cIPCharacter2 = cIPCharacter;
								num2 = 0;
							}
							continue;
						}
						case 14:
							obj2 = null;
							goto IL_033d;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026a;
						case 13:
							((ETTask)(eTTask)).GetResult();
							unlockPopUpPanel._closeTcs = data.CloseTcs;
							unlockPopUpPanel._characterIP = data.CharacterIP;
							styleRewards = data.StyleRewards;
							if (styleRewards != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_02a7;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ac:
							num2 = 13;
							continue;
							IL_026a:
							num2 = 9;
							continue;
							IL_02a7:
							num2 = 10;
							continue;
							IL_0359:
							obj = obj3;
							num2 = 8;
							continue;
							IL_033d:
							obj4 = obj2;
							num2 = 6;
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
		private struct <RefreshAwardList>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<StyleRewardInfo> styleRewards;

			public UnlockPopUpPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UnlockPopUpPanel unlockPopUpPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0128;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<StyleRewardInfo>)(styleRewards), (PooledUIElementCollection<Item_WithScale>)(unlockPopUpPanel._awardItemList), (Action<StyleRewardInfo, Item_WithScale, int>)(new Action<StyleRewardInfo, Item_WithScale, int>(unlockPopUpPanel.SetAwardItemData)), (RectTransform)(((UnlockPopUpPanelBase)(unlockPopUpPanel)).u_ComSlot_AwardListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0128;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0128:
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

		private const float AwardItemScale = 1.52f;

		private cfg.ip_character.IPCharacterEnum _characterIP;

		private PooledUIElementCollection<Item_WithScale> _awardItemList;

		private ETTask _closeTcs;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((UnlockPopUpPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_WithScale.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_WithName.prefab");
		}

		protected override void Initialize()
		{
			_awardItemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_WithScale>((UIBase)(this));
			((UnlockPopUpPanel)(this)).BindButtons();
		}

		protected override void OnEnable()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((512688070));
			YIUI_Popup_EXPTipsComponent yIUI_Popup_EXPTipsComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_Popup_EXPTipsComponent>();
			TraceRt.ViewExit();
			((BindableProperty<bool>)(yIUI_Popup_EXPTipsComponent.eventPenetration)).Value = (((byte)(0))) != 0;
		}

		protected override void OnDisable()
		{
			int num = 1;
			PooledUIElementCollection<Item_WithScale> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PooledUIElementCollection<Item_WithScale>)(pooledUIElementCollection)).Clear();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((ExprUtility.Xor((1041308172), (1013580031))));
					YIUI_Popup_EXPTipsComponent yIUI_Popup_EXPTipsComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_Popup_EXPTipsComponent>();
					TraceRt.ViewExit();
					((BindableProperty<bool>)(yIUI_Popup_EXPTipsComponent.eventPenetration)).Value = (((byte)(1))) != 0;
					return;
				}
				}
				PooledUIElementCollection<Item_WithScale> awardItemList = _awardItemList;
				if (awardItemList == null)
				{
					pooledUIElementCollection = awardItemList;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = awardItemList;
					num = 3;
				}
			}
		}

		protected override void OnClose()
		{
			((BaseWindow)(this)).OnClose();
			((UnlockPopUpPanel)(this)).CompleteCloseWait();
		}

		protected override void OnDestroy()
		{
			int num = 3;
			PooledUIElementCollection<Item_WithScale> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((PooledUIElementCollection<Item_WithScale>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 1:
					_awardItemList = null;
					((UnlockPopUpPanel)(this)).UnbindButtons();
					((UnlockPopUpPanel)(this)).CompleteCloseWait();
					return;
				}
				PooledUIElementCollection<Item_WithScale> awardItemList = _awardItemList;
				if (awardItemList == null)
				{
					pooledUIElementCollection = awardItemList;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = awardItemList;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(RewardData data)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CompleteCloseWait()
		{
			int num = 1;
			ETTask eTTask = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ETTask)(eTTask)).SetResult();
					return;
				}
				ETTask closeTcs = _closeTcs;
				_closeTcs = null;
				if (closeTcs == null)
				{
					eTTask = closeTcs;
					num = 2;
				}
				else
				{
					eTTask = closeTcs;
					num = 0;
				}
			}
		}

		private void OnConfirm()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void OnGoToCharacterDetail()
		{
			((ETTask)(((UnlockPopUpPanel)(this)).GoToCharacterDetail())).Coroutine();
		}

		private static string BuildSubTitle(string characterName, List<StyleRewardInfo> styleRewards)
		{
			int num = 2;
			object obj9 = default;
			object obj8 = default;
			object obj7 = default;
			object obj11 = default;
			object obj13 = default;
			CCharacterStyle cCharacterStyle = default;
			object obj2 = default;
			object obj4 = default;
			object obj6 = default;
			while (true)
			{
				object obj;
				object obj3;
				object obj5;
				object obj10;
				object obj12;
				object obj14;
				switch (num)
				{
				case 3:
					return ZString.Format((string)(obj9), (string)(obj8), (string)(obj7));
				case 5:
					obj = obj9;
					obj3 = obj8;
					obj5 = string.Empty;
					goto IL_0137;
				case 6:
					obj10 = obj11;
					obj12 = obj13;
					obj14 = null;
					goto IL_0115;
				case 1:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((styleRewards[0].VTypeID), (styleRewards[ExprUtility.Multiply((-1691519837), (0))].StyleID));
					if (cCharacterStyle == null)
					{
						obj13 = characterName;
						obj11 = "{0}-{1}";
						num = 6;
					}
					else
					{
						obj13 = characterName;
						obj11 = "{0}-{1}";
						num = 0;
					}
					break;
				case 0:
					obj10 = obj11;
					obj12 = obj13;
					obj14 = ((CCharacterStyle)(cCharacterStyle)).Name;
					goto IL_0115;
				default:
					if (styleRewards.Count == (1))
					{
						num = 1;
						break;
					}
					return characterName;
				case 4:
					{
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						if (obj5 == null)
						{
							obj7 = obj5;
							obj8 = obj3;
							obj9 = obj;
							num = 5;
							break;
						}
						goto IL_0137;
					}
					IL_0115:
					obj6 = obj14;
					obj4 = obj12;
					obj2 = obj10;
					num = 4;
					break;
					IL_0137:
					obj7 = obj5;
					obj8 = obj3;
					obj9 = obj;
					num = 3;
					break;
				}
			}
		}

		private void BindButtons()
		{
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnName((string)("前往角色详情"));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(new UnityAction(OnGoToCharacterDetail)));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((Btn_Common_MidBase.Etype)(ExprUtility.Multiply((-1691519837), (0))));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnName((string)("确认"));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(new UnityAction(OnConfirm)));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnState((Btn_Common_MidBase.Etype)(1));
		}

		private void UnbindButtons()
		{
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1)).RemoveBtnAction((UnityAction)(new UnityAction(OnGoToCharacterDetail)));
			((Btn_Common_Mid)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2)).RemoveBtnAction((UnityAction)(new UnityAction(OnConfirm)));
		}

		[AsyncStateMachine(typeof(<RefreshAwardList>d__18))]
		private unsafe ETTask RefreshAwardList(List<StyleRewardInfo> styleRewards)
		{
			<RefreshAwardList>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.styleRewards = styleRewards;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetAwardItemData(StyleRewardInfo data, Item_WithScale item, int index)
		{
			int num = 0;
			<>c__DisplayClass19_0 obj8 = default;
			<>c__DisplayClass19_0 obj6 = default;
			CCharacterStyle cCharacterStyle = default;
			object styleName = default;
			Item_CommonItem_1_WithName item_CommonItem_1_WithName = default;
			<>c__DisplayClass19_0 obj3 = default;
			object obj5 = default;
			<>c__DisplayClass19_0 obj = default;
			while (true)
			{
				<>c__DisplayClass19_0 obj7;
				object obj9;
				<>c__DisplayClass19_0 obj2;
				object obj4;
				switch (num)
				{
				case 7:
					obj7 = obj8;
					obj9 = null;
					goto IL_011f;
				case 2:
					obj2 = obj6;
					obj4 = string.Empty;
					goto IL_013d;
				case 5:
					obj7 = obj8;
					obj9 = ((CCharacterStyle)(cCharacterStyle)).Name;
					goto IL_011f;
				case 4:
					obj6.styleName = (string)styleName;
					item_CommonItem_1_WithName = ((Item_WithScale)(item)).Origin as Item_CommonItem_1_WithName;
					num = ((item_CommonItem_1_WithName == null) ? 3 : 6);
					continue;
				case 1:
					obj2 = obj3;
					obj4 = obj5;
					if (obj4 == null)
					{
						styleName = obj4;
						obj6 = obj2;
						num = 2;
						continue;
					}
					goto IL_013d;
				case 6:
					((Item_CommonItem_1_WithName)(item_CommonItem_1_WithName)).UpdateStyleInfo((obj.data.ItemID), (string)(obj.styleName));
					return;
				case 3:
					{
						((Item_WithScale)(item)).LoadOrigin((string)("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_WithName.prefab"), (-2111886324), (Action<Item_CommonItem_1_WithName>)(new Action<Item_CommonItem_1_WithName>(obj.<SetAwardItemData>b__0)));
						return;
					}
					IL_011f:
					obj5 = obj9;
					obj3 = obj7;
					num = 1;
					continue;
					IL_013d:
					styleName = obj4;
					obj6 = obj2;
					num = 4;
					continue;
				}
				obj = new <>c__DisplayClass19_0();
				obj.data = data;
				cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((obj.data.VTypeID), (obj.data.StyleID));
				<>c__DisplayClass19_0 obj10 = obj;
				if (cCharacterStyle == null)
				{
					obj8 = obj10;
					num = 7;
				}
				else
				{
					obj8 = obj10;
					num = 5;
				}
			}
		}

		[AsyncStateMachine(typeof(<GoToCharacterDetail>d__20))]
		private unsafe ETTask GoToCharacterDetail()
		{
			<GoToCharacterDetail>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterDetail>d__21))]
		private unsafe ETTask BackFromCharacterDetail()
		{
			<BackFromCharacterDetail>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
