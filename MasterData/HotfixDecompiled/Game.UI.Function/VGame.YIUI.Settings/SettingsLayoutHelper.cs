namespace VGame.YIUI.Settings
{
	internal static class SettingsLayoutHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FillAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public IReadOnlyList<List<CClientSetting>> groups;

			public PooledUIElementCollection<SettingsUnitItem> items;

			public Action<List<CClientSetting>, SettingsUnitItem, int> setData;

			public RectTransform content;

			private object <>u__1;

			private int <i>5__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					switch (num)
					{
					case 0:
						break;
					case 1:
						goto IL_02b9;
					case 3:
						goto IL_02e5;
					default:
						goto IL_034c;
					case 2:
						goto IL_0626;
					case 4:
						goto IL_0674;
					case 5:
						goto IL_0966;
					}
					int num2 = 4;
					goto IL_0030;
					IL_0808:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							break;
						case 4:
							goto IL_0874;
						case 2:
							if (((GameObject)(((UnityEngine.Component)(content)).gameObject)).activeInHierarchy)
							{
								num2 = 12;
								continue;
							}
							goto IL_097e;
						case 12:
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(content));
							goto IL_097e;
						default:
							if ((UnityEngine.Object)(content) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_09f6;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_092b;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_092b;
						case 0:
							goto IL_098a;
						case 1:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (((GameObject)(((UnityEngine.Component)(content)).gameObject)).activeInHierarchy)
							{
								num2 = 11;
								continue;
							}
							goto IL_09f6;
						case 11:
							LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(content));
							goto IL_09f6;
						case 13:
							if ((UnityEngine.Object)(content) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_097e;
						case 3:
							goto end_IL_0808;
						case 5:
							goto IL_0a9b;
						case 9:
							{
								flag = (byte)(1) != 0;
								goto end_IL_0024;
							}
							IL_09f6:
							num2 = 0;
							continue;
							IL_092b:
							num2 = 5;
							continue;
							IL_097e:
							num2 = 9;
							continue;
						}
						if (<i>5__2 >= groups.Count)
						{
							num2 = 13;
							continue;
						}
						goto IL_03e0;
						IL_0a9b:
						((ETTask)(eTTask)).GetResult();
						goto IL_0850;
						IL_098a:
						if (<i>5__2 < groups.Count - (1))
						{
							num2 = 4;
							continue;
						}
						goto IL_0850;
						IL_0874:
						if (ET.Singleton<TimerComponent>.Instance != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0850;
						continue;
						end_IL_0808:
						break;
					}
					int num3 = <i>5__2;
					<i>5__2 = ExprUtility.Add((num3), (1));
					goto IL_08ca;
					IL_02b9:
					num2 = 21;
					goto IL_0030;
					IL_0626:
					num2 = 9;
					goto IL_0030;
					IL_02e5:
					num2 = 11;
					goto IL_0030;
					IL_0966:
					num2 = 14;
					goto IL_0808;
					IL_034c:
					num2 = 14;
					goto IL_0030;
					IL_0030:
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					List<CClientSetting>[] array = default;
					int num4 = default;
					List<CClientSetting> list = default;
					while (true)
					{
						YIUIAsyncMatchResult yIUIAsyncMatchResult;
						switch (num2)
						{
						case 9:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_059d;
						case 1:
							flag = (byte)(0) != 0;
							goto end_IL_0024;
						case 4:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018c;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							break;
						case 22:
							goto IL_0198;
						case 19:
							goto IL_01ad;
						case 24:
							((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							eTTask = ((ETTask)(SettingsLayoutHelper.RepairAsync((PooledUIElementCollection<SettingsUnitItem>)(items), (RectTransform)(content)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_05a9;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05a9;
						case 13:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.AppendAsync((IReadOnlyList<List<CClientSetting>>)(array), (PooledUIElementCollection<SettingsUnitItem>)(items), (Action<List<CClientSetting>, SettingsUnitItem, int>)(setData), (RectTransform)(content), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_0455;
						case 26:
							goto IL_0315;
						case 16:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<List<CClientSetting>>)(groups), (PooledUIElementCollection<SettingsUnitItem>)(items), (Action<List<CClientSetting>, SettingsUnitItem, int>)(setData), (RectTransform)(content), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_018c;
						case 10:
							goto IL_03af;
						case 28:
							goto end_IL_0030;
						case 11:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0455;
						case 8:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<List<CClientSetting>>)(array), (PooledUIElementCollection<SettingsUnitItem>)(items), (Action<List<CClientSetting>, SettingsUnitItem, int>)(setData), (RectTransform)(content), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_059d;
						case 20:
							goto IL_046d;
						case 23:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0024;
						case 25:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							goto IL_03a3;
						case 3:
							goto IL_04d1;
						case 17:
							goto IL_04e2;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							goto IL_03a3;
						default:
							goto IL_0536;
						case 5:
							goto IL_0546;
						case 27:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto end_IL_0024;
						case 0:
							goto IL_063e;
							IL_03a3:
							num2 = ((yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed) ? 1 : 0);
							continue;
							IL_018c:
							num2 = 24;
							continue;
							IL_0455:
							num2 = 25;
							continue;
							IL_059d:
							num2 = 2;
							continue;
							IL_05a9:
							num2 = 6;
							continue;
						}
						if (setData != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_00e1;
						IL_063e:
						num4 = ((PooledUIElementCollection<SettingsUnitItem>)(items)).Count - (1);
						if (num4 >= 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_09bd;
						IL_0315:
						List<CClientSetting>[] array2 = new List<CClientSetting>[1];
						array2[ExprUtility.Multiply((-1691519837), (0))] = list;
						array = array2;
						num2 = ((<i>5__2 == 0) ? 8 : 13);
						continue;
						IL_0546:
						list = groups[<i>5__2];
						if (list != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0850;
						IL_0198:
						if (groups.Count == 0)
						{
							goto IL_00e1;
						}
						num2 = 19;
						continue;
						IL_0536:
						if (groups != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_00e1;
						IL_00e1:
						num2 = 23;
						continue;
						IL_04e2:
						if (items != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_00e1;
						IL_01ad:
						num2 = ((((PooledUIElementCollection<SettingsUnitItem>)(items)).Count > ExprUtility.Multiply((-1691519837), (0))) ? 16 : 28);
						continue;
						IL_04d1:
						if (list.Count != 0)
						{
							num2 = 26;
							continue;
						}
						goto IL_0850;
						IL_03af:
						if (!(UnityEngine.Object)(content) == (UnityEngine.Object)(null))
						{
							num2 = 22;
							continue;
						}
						goto IL_00e1;
						continue;
						end_IL_0030:
						break;
					}
					<i>5__2 = 0;
					goto IL_08ca;
					IL_046d:
					SettingsUnitItem settingsUnitItem = ((PooledUIElementCollection<SettingsUnitItem>)(items))[(num4)];
					if (settingsUnitItem != null)
					{
						goto IL_0674;
					}
					goto IL_09bd;
					IL_09bd:
					num2 = 6;
					goto IL_0808;
					IL_0674:
					try
					{
						num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0731;
							case 3:
								num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num2 = ((num != ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 2);
								continue;
							case 1:
								eTTask = ((ETTask)(((SettingsUnitItem)(settingsUnitItem)).PendingUpdate)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0731;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0731:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					catch (ObjectDisposedException)
					{
						flag = 0 switch
						{
							_ => (byte)(0) != 0, 
						};
						goto end_IL_0024;
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex2));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						goto end_IL_0024;
					}
					goto IL_09bd;
					IL_08ca:
					num2 = 7;
					goto IL_0808;
					IL_0850:
					num2 = 3;
					goto IL_0808;
					IL_03e0:
					num2 = 5;
					goto IL_0030;
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <RepairAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PooledUIElementCollection<SettingsUnitItem> items;

			public RectTransform content;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(content));
							break;
						case 3:
							eTTask = ((ETTask<bool>)(SettingsLayoutHelper.TryWaitAndRebuildAsync((PooledUIElementCollection<SettingsUnitItem>)(items)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0180;
						case 0:
							if (((GameObject)(((UnityEngine.Component)(content)).gameObject)).activeInHierarchy)
							{
								num2 = 8;
								continue;
							}
							break;
						case 6:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0180;
						case 2:
							if ((UnityEngine.Object)(content) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							if (!(UnityEngine.Object)(content) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						default:
							{
								if (items == null)
								{
									break;
								}
								num2 = 4;
								continue;
							}
							IL_0180:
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
		private struct <TryWaitAndRebuildAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PooledUIElementCollection<SettingsUnitItem> items;

			private int <count>5__2;

			private int <i>5__3;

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
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 7 : 8);
							int num4 = default;
							int num5 = default;
							ETTask eTTask = default;
							SettingsUnitItem settingsUnitItem = default;
							SettingsUnitItem settingsUnitItem3 = default;
							while (true)
							{
								switch (num2)
								{
								case 12:
									num2 = ((num4 >= num5) ? 4 : 3);
									continue;
								case 9:
									eTTask = ((ETTask)(((SettingsUnitItem)(settingsUnitItem)).PendingUpdate)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 13;
										continue;
									}
									goto IL_00d5;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00d5;
								case 13:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									((SettingsUnitItem)(settingsUnitItem3)).RebuildLayout();
									goto case 6;
								case 5:
									num5 = ((PooledUIElementCollection<SettingsUnitItem>)(items)).Count;
									num4 = 0;
									goto IL_00ed;
								case 11:
									num2 = ((<i>5__3 >= <count>5__2) ? 5 : 10);
									continue;
								case 6:
									num2 = 2;
									continue;
								case 14:
									((ETTask)(eTTask)).GetResult();
									goto IL_01ad;
								case 3:
								{
									SettingsUnitItem settingsUnitItem2 = ((PooledUIElementCollection<SettingsUnitItem>)(items))[(num4)];
									if (settingsUnitItem2 == null)
									{
										settingsUnitItem3 = settingsUnitItem2;
										num2 = 6;
									}
									else
									{
										settingsUnitItem3 = settingsUnitItem2;
										num2 = 0;
									}
									continue;
								}
								case 10:
									settingsUnitItem = ((PooledUIElementCollection<SettingsUnitItem>)(items))[(<i>5__3)];
									if (settingsUnitItem != null)
									{
										num2 = 9;
										continue;
									}
									goto IL_01ad;
								default:
									<count>5__2 = ((PooledUIElementCollection<SettingsUnitItem>)(items)).Count;
									<i>5__3 = 0;
									goto IL_00e1;
								case 2:
									num4 += 1;
									goto IL_00ed;
								case 1:
								{
									int num3 = <i>5__3;
									<i>5__3 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_00e1;
								}
								case 4:
									{
										flag = (byte)(1) != 0;
										break;
									}
									IL_00e1:
									num2 = 11;
									continue;
									IL_01ad:
									num2 = 1;
									continue;
									IL_00d5:
									num2 = 14;
									continue;
									IL_00ed:
									num2 = 12;
									continue;
								}
								break;
							}
						}
						catch (ObjectDisposedException)
						{
							flag = 0 switch
							{
								_ => (byte)(0) != 0, 
							};
						}
						catch (Exception ex2)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex2));
								flag = (byte)(1) != 0;
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[AsyncStateMachine(typeof(<FillAsync>d__0))]
		public unsafe static ETTask<bool> FillAsync(IReadOnlyList<List<CClientSetting>> groups, PooledUIElementCollection<SettingsUnitItem> items, Action<List<CClientSetting>, SettingsUnitItem, int> setData, RectTransform content)
		{
			<FillAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.groups = groups;
			obj.items = items;
			obj.setData = setData;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RepairAsync>d__1))]
		public unsafe static ETTask RepairAsync(PooledUIElementCollection<SettingsUnitItem> items, RectTransform content)
		{
			<RepairAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.items = items;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryWaitAndRebuildAsync>d__2))]
		private unsafe static ETTask<bool> TryWaitAndRebuildAsync(PooledUIElementCollection<SettingsUnitItem> items)
		{
			<TryWaitAndRebuildAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.items = items;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
