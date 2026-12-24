namespace VGame.YIUI.DungeonPrep
{
	public static class DungeonDepartProtocolDuplicateConfirm
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ConfirmIfNeededAsync>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public MessageBoxStyle style;

				public <>c__DisplayClass6_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass6_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 7 : 3);
						ETTask eTTask = default;
						EProtocolDuplicateChoice eProtocolDuplicateChoice = default;
						MessageBoxStyle messageBoxStyle = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0191;
							case 2:
								eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(0);
								goto IL_00d8;
							case 1:
								if (messageBoxStyle == (MessageBoxStyle)2)
								{
									num2 = 2;
									continue;
								}
								eProtocolDuplicateChoice = (EProtocolDuplicateChoice)2;
								goto IL_00d8;
							case 0:
								((ETTask)(eTTask)).GetResult();
								messageBoxStyle = style;
								num2 = ((messageBoxStyle != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 5);
								continue;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0191;
							case 5:
								eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(1);
								goto IL_00d8;
							case 4:
								{
									Complete((EProtocolDuplicateChoice)((int)eProtocolDuplicateChoice));
									break;
								}
								IL_00d8:
								num2 = 4;
								continue;
								IL_0191:
								num2 = 0;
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

			public bool completed;

			public ETTask<EProtocolDuplicateChoice> tcs;

			[AsyncStateMachine(typeof(<<ConfirmIfNeededAsync>b__1>d))]
			internal unsafe ETTask <ConfirmIfNeededAsync>b__1(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ConfirmIfNeededAsync>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmIfNeededAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice> <>t__builder;

			public int scriptId;

			private <>c__DisplayClass6_0 <>8__1;

			private List<Item_AssistCardData> <carried>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EProtocolDuplicateChoice eProtocolDuplicateChoice;
				try
				{
					int num2 = ((num != 0) ? 33 : 14);
					int num6 = default;
					FunctionUnlockComponent functionUnlockComponent = default;
					ZoneAssistCardInfo zoneAssistCardInfo = default;
					ETTask<ZoneAssistCardInfo> eTTask2 = default;
					ETTask<EProtocolDuplicateChoice> eTTask = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					ScenarioComponent scenarioComponent = default;
					object obj2 = default;
					int num4 = default;
					int num7 = default;
					string text = default;
					string text2 = default;
					object obj3 = default;
					Scene scene = default;
					while (true)
					{
						object obj4;
						int num5;
						object obj;
						switch (num2)
						{
						case 28:
							if (num6 == 0)
							{
								num2 = 27;
								continue;
							}
							goto IL_0122;
						case 16:
							if (((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(6)))
							{
								num2 = 23;
								continue;
							}
							goto IL_0230;
						case 2:
							if (<carried>5__2.Count == 0)
							{
								goto IL_03ee;
							}
							num2 = 31;
							continue;
						case 12:
							zoneAssistCardInfo = ((ETTask<ZoneAssistCardInfo>)(eTTask2)).GetResult();
							if (zoneAssistCardInfo != null)
							{
								num2 = 21;
								continue;
							}
							obj4 = null;
							goto IL_0712;
						case 25:
							num5 = 0;
							goto IL_06da;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							if (!((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(20)))
							{
								goto IL_0230;
							}
							goto IL_023c;
						case 21:
							obj4 = ((ZoneAssistCardInfo)(zoneAssistCardInfo)).EquipAssistId;
							goto IL_0712;
						default:
							num2 = ((num != (1)) ? 22 : 17);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							num5 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
							goto IL_06da;
						case 22:
							<>8__1 = new <>c__DisplayClass6_0();
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							num2 = ((scenarioComponent == null) ? 9 : 26);
							continue;
						case 6:
							functionUnlockComponent = (FunctionUnlockComponent)obj2;
							if (functionUnlockComponent != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_023c;
						case 1:
							num4 = ((num7 == (1)) ? 300264 : 300268);
							num2 = 13;
							continue;
						case 32:
							<carried>5__2 = ((ScenarioComponent)(scenarioComponent)).GetStartupAssistCards();
							if (<carried>5__2 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_03ee;
						case 15:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(0);
							break;
						case 17:
							eTTask = (ETTask<EProtocolDuplicateChoice>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018c;
						case 19:
							num7 = DungeonDepartProtocolDuplicateConfirm.CollectDuplicateNames((List<Item_AssistCardData>)(<carried>5__2), (ZoneAssistCardInfo)(zoneAssistCardInfo), out text, out text2);
							num2 = ((num7 == 0) ? 4 : 1);
							continue;
						case 18:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(0);
							break;
						case 30:
							if (((RepeatedField<int>)(((ZoneAssistCardInfo)(zoneAssistCardInfo)).EquipAssistId)).Count != 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_01cd;
						case 27:
							if (!((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
							{
								num2 = 32;
								continue;
							}
							goto IL_0122;
						case 11:
							if (obj3 != null)
							{
								num2 = 30;
								continue;
							}
							goto IL_01cd;
						case 7:
							obj = ((Entity)(scene)).FunctionUnlockComp();
							goto IL_0704;
						case 29:
							obj = null;
							goto IL_0704;
						case 3:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(0);
							break;
						case 26:
						{
							cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId));
							if (cCultivationScript2 == null)
							{
								cCultivationScript = cCultivationScript2;
								num2 = 25;
							}
							else
							{
								cCultivationScript = cCultivationScript2;
								num2 = 10;
							}
							continue;
						}
						case 4:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)ExprUtility.Multiply((-1691519837), (0));
							break;
						case 14:
							eTTask2 = (ETTask<ZoneAssistCardInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b5;
						case 31:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 29;
							}
							else
							{
								scene = clientScene;
								num2 = 7;
							}
							continue;
						}
						case 5:
							eTTask2 = ((ETTask<ZoneAssistCardInfo>)(DungeonDepartCarryConfirm.RequestAssistInfoAsync())).GetAwaiter();
							if (!((ETTask<ZoneAssistCardInfo>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01b5;
						case 13:
						{
							int num3 = num4;
							<>8__1.tcs = ETTask<EProtocolDuplicateChoice>.Create((((byte)(1))) != 0);
							<>8__1.completed = (byte)(0) != 0;
							PopupData popupData = new PopupData
							{
								PopupState = (CommonPopupState)(1),
								Title = Lang.GetText((300267), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								Style = (MessageBoxStyle)3,
								CancelLabel = Lang.GetText((300265), (((byte)(0))) != 0),
								OkLabel = Lang.GetText((300266), (((byte)(0))) != 0),
								ContentText = ZString.Format((string)(Lang.GetText((num3), (((byte)(0))) != 0)), (string)(text), (string)(text2)),
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass6_0.<<ConfirmIfNeededAsync>b__1>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass6_0.<<ConfirmIfNeededAsync>b__1>d obj5 = default;
									obj5.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj5.<>4__this = <>8__1;
									obj5.style = style;
									obj5.close = close;
									obj5.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj5.<>t__builder)))->Start(ref obj5);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj5.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((0xE426ABC ^ 517690047));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							eTTask = ((ETTask<EProtocolDuplicateChoice>)(<>8__1.tcs)).GetAwaiter();
							if (!((ETTask<EProtocolDuplicateChoice>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018c;
						}
						case 24:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)ExprUtility.Multiply((-1691519837), (0));
							break;
						case 9:
							eProtocolDuplicateChoice = (EProtocolDuplicateChoice)(0);
							break;
						case 20:
							{
								eProtocolDuplicateChoice = ((ETTask<EProtocolDuplicateChoice>)(eTTask)).GetResult();
								break;
							}
							IL_03ee:
							num2 = 15;
							continue;
							IL_01b5:
							num2 = 12;
							continue;
							IL_0704:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_01cd:
							num2 = 24;
							continue;
							IL_023c:
							num2 = 5;
							continue;
							IL_018c:
							num2 = 20;
							continue;
							IL_06da:
							num6 = num5;
							num2 = 28;
							continue;
							IL_0122:
							num2 = 18;
							continue;
							IL_0712:
							obj3 = obj4;
							num2 = 11;
							continue;
							IL_0230:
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
					<>8__1 = null;
					<carried>5__2 = null;
					((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<carried>5__2 = null;
				((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EProtocolDuplicateChoice)((int)eProtocolDuplicateChoice));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int TextIdContentSingle = 300264;

		private const int TextIdContentDouble = 300268;

		private const int TextIdLeftBtn = 300265;

		private const int TextIdRightBtn = 300266;

		private const int TextIdTitle = 300267;

		private const int MaxDuplicateNameCount = 2;

		[AsyncStateMachine(typeof(<ConfirmIfNeededAsync>d__6))]
		public unsafe static ETTask<EProtocolDuplicateChoice> ConfirmIfNeededAsync(int scriptId)
		{
			<ConfirmIfNeededAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>.Create();
			obj.scriptId = scriptId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EProtocolDuplicateChoice>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static int CollectDuplicateNames(List<Item_AssistCardData> carried, ZoneAssistCardInfo info, out string name1, out string name2)
		{
			switch (0)
			{
			default:
			{
				name1 = string.Empty;
				name2 = string.Empty;
				HashSet<int> hashSet = default;
				VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
				try
				{
					switch (0)
					{
					default:
					{
						using (IEnumerator<int> enumerator = ((ZoneAssistCardInfo)(info)).EquipAssistId.GetEnumerator())
						{
							while (true)
							{
								IL_00ae:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0070;
										}
										num = 1;
										continue;
									}
									int current = enumerator.Current;
									((HashSet<int>)(hashSet)).Add((current));
									goto IL_00ae;
									continue;
									end_IL_0070:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							List<string> list = default;
							VGame.Core.Pool.PooledObject<List<string>> pooledObject2 = VGame.Core.Pool.ListPool<string>.Get(out list);
							try
							{
								switch (0)
								{
								default:
								{
									List<Item_AssistCardData>.Enumerator enumerator2 = carried.GetEnumerator();
									int num;
									try
									{
										Item_AssistCardData current2 = default;
										CAssistConf cAssistConf = default;
										List<string> list4 = default;
										object item = default;
										List<string> list3 = default;
										string text2 = default;
										object obj2 = default;
										while (true)
										{
											IL_0275:
											num = 7;
											while (true)
											{
												List<string> list2;
												string text;
												object obj;
												switch (num)
												{
												case 4:
												{
													CAssistConf cAssistConf2 = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((current2.id));
													if (cAssistConf2 == null)
													{
														cAssistConf = cAssistConf2;
														num = 2;
													}
													else
													{
														cAssistConf = cAssistConf2;
														num = 0;
													}
													continue;
												}
												default:
													current2 = enumerator2.Current;
													if (current2 != null)
													{
														num = 9;
														continue;
													}
													break;
												case 1:
													list4.Add((string)item);
													if (list.Count < 2)
													{
														break;
													}
													goto end_IL_0126;
												case 10:
													list2 = list3;
													text = text2;
													goto IL_02c7;
												case 2:
													obj = null;
													goto IL_029d;
												case 3:
													list2 = list3;
													text = current2.id.ToString();
													goto IL_02c7;
												case 8:
												{
													text2 = (string)obj2;
													List<string> list5 = list;
													if (!string.IsNullOrEmpty(text2))
													{
														list3 = list5;
														num = 10;
													}
													else
													{
														list3 = list5;
														num = 3;
													}
													continue;
												}
												case 6:
													if (((HashSet<int>)(hashSet)).Remove((current2.id)))
													{
														num = 4;
														continue;
													}
													break;
												case 9:
													if (current2.id > 0)
													{
														num = 6;
														continue;
													}
													break;
												case 7:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0126;
													}
													num = 5;
													continue;
												case 0:
													{
														obj = ((CAssistConf)(cAssistConf)).Name;
														goto IL_029d;
													}
													IL_02c7:
													item = text;
													list4 = list2;
													num = 1;
													continue;
													IL_029d:
													obj2 = obj;
													num = 8;
													continue;
												}
												goto IL_0275;
												continue;
												end_IL_0126:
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
									while (true)
									{
										switch (num)
										{
										case 0:
											name2 = list[1];
											goto IL_0381;
										case 4:
											name1 = list[ExprUtility.Multiply((-1691519837), (0))];
											if (list.Count > (1))
											{
												num = 0;
												break;
											}
											goto IL_0381;
										default:
											num = ((list.Count == 0) ? 2 : 4);
											break;
										case 2:
											return ExprUtility.Multiply((-1691519837), (0));
										case 3:
											{
												return list.Count;
											}
											IL_0381:
											num = 3;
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
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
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
		}
	}
}
