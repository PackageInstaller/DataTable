namespace VGame.YIUI.DungeonPrep
{
	public static class DungeonDepartCarryConfirm
	{
		private enum ERecordMissingKind
		{
			None,
			HasEmptySlot,
			HigherScore
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ConfirmIfNeededAsync>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public <>c__DisplayClass10_0 <>4__this;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass10_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((ETTask)(eTTask)).GetResult();
								if (obj.dontShowAgain)
								{
									DungeonDepartCarryConfirm.MarkSuppressedToday();
								}
								num2 = 4;
								continue;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0075;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0075;
							case 4:
								{
									Complete((((style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								IL_0075:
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

			public bool completed;

			public ETTask<bool> tcs;

			public string content;

			public bool dontShowAgain;

			public Action<bool> <>9__3;

			internal void <ConfirmIfNeededAsync>b__1(object ui)
			{
				int num = 1;
				VerticalLayoutGroup verticalLayoutGroup = default;
				Item_TipsWithDontShowAgain item_TipsWithDontShowAgain = default;
				Item_TipsWithDontShowAgain item_TipsWithDontShowAgain3 = default;
				Action<bool> onCheckedChanged = default;
				while (true)
				{
					Item_TipsWithDontShowAgain item_TipsWithDontShowAgain2;
					Action<bool> action;
					switch (num)
					{
					case 0:
						((LayoutGroup)(verticalLayoutGroup)).childAlignment = (TextAnchor)(1);
						goto IL_0135;
					case 3:
						((Item_TipsWithDontShowAgain)(item_TipsWithDontShowAgain)).SetData((string)(content));
						((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_ContentTextMeshProUGUI)).horizontalAlignment = (HorizontalAlignmentOptions)(2);
						((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_TipsTextMeshProUGUI)).horizontalAlignment = (HorizontalAlignmentOptions)(2);
						verticalLayoutGroup = ((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComItem_TipsWithDontShowAgainVerticalLayoutGroup;
						if ((UnityEngine.Object)(verticalLayoutGroup) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0135;
					case 4:
						item_TipsWithDontShowAgain3.OnCheckedChanged = onCheckedChanged;
						return;
					case 5:
						item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain3;
						action = (<>9__3 = (bool v) =>
						{
							dontShowAgain = v;
						});
						goto IL_015e;
					case 2:
						((Item_TipsWithDontShowAgain)(item_TipsWithDontShowAgain)).SetChecked((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)("本日不再显示");
						item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain;
						action = <>9__3;
						if (action == null)
						{
							onCheckedChanged = action;
							item_TipsWithDontShowAgain3 = item_TipsWithDontShowAgain2;
							num = 5;
							break;
						}
						goto IL_015e;
					default:
						{
							item_TipsWithDontShowAgain = ui as Item_TipsWithDontShowAgain;
							if (item_TipsWithDontShowAgain != null)
							{
								num = 3;
								break;
							}
							return;
						}
						IL_0135:
						num = 2;
						break;
						IL_015e:
						onCheckedChanged = action;
						item_TipsWithDontShowAgain3 = item_TipsWithDontShowAgain2;
						num = 4;
						break;
					}
				}
			}

			internal void <ConfirmIfNeededAsync>b__3(bool v)
			{
				dontShowAgain = v;
			}

			[AsyncStateMachine(typeof(<<ConfirmIfNeededAsync>b__2>d))]
			internal unsafe ETTask <ConfirmIfNeededAsync>b__2(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ConfirmIfNeededAsync>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public ZoneAssistCardCardInfo card;

			internal bool <HasEquippableSkill>b__0(CAssistStarCfg x)
			{
				return ((CAssistStarCfg)(x)).Star == ((ZoneAssistCardCardInfo)(card)).Star;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CollectMissingModulesAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<string>> <>t__builder;

			public ScenarioComponent scenario;

			public int scriptId;

			public List<MemoryCardBriefData> recordIndex;

			private List<string> <missing>5__2;

			private CultivationStartupData <data>5__3;

			private bool <isStory>5__4;

			private bool <isCommission>5__5;

			private bool <checkProtocol>5__6;

			private bool <checkSkill>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<string> list;
				try
				{
					int num2 = ((num != 0) ? 1 : 17);
					ETTask<bool> eTTask2 = default;
					ref <CollectMissingModulesAsync>d__11 reference8 = default;
					ref <CollectMissingModulesAsync>d__11 reference4 = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					ERecordMissingKind eRecordMissingKind = default;
					ref <CollectMissingModulesAsync>d__11 reference7 = default;
					ETTask<ZoneAssistCardInfo> eTTask = default;
					ZoneAssistCardInfo zoneAssistCardInfo = default;
					ref <CollectMissingModulesAsync>d__11 reference5 = default;
					int num6 = default;
					ref <CollectMissingModulesAsync>d__11 reference2 = default;
					int num4 = default;
					ref <CollectMissingModulesAsync>d__11 reference = default;
					int num3 = default;
					while (true)
					{
						bool flag;
						ref <CollectMissingModulesAsync>d__11 reference3;
						int num5;
						ref <CollectMissingModulesAsync>d__11 reference10;
						int num8;
						ref <CollectMissingModulesAsync>d__11 reference9;
						int num7;
						ref <CollectMissingModulesAsync>d__11 reference6;
						switch (num2)
						{
						default:
							num2 = ((num == (1)) ? 9 : 13);
							continue;
						case 40:
							<missing>5__2.Add("【队伍成员未满】");
							goto IL_05e4;
						case 21:
							if (!<isCommission>5__5)
							{
								num2 = 38;
								continue;
							}
							goto IL_05e4;
						case 29:
							eTTask2 = ((ETTask<bool>)(DungeonDepartCarryConfirm.HasAvailableChessAsync((CultivationStartupData)(<data>5__3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_00e1;
						case 31:
							flag = DungeonDepartCarryConfirm.IsUnlocked((ESystemType)(7));
							if (flag)
							{
								num2 = 29;
								continue;
							}
							goto IL_06d1;
						case 18:
							list = <missing>5__2;
							break;
						case 41:
							if (!<isStory>5__4)
							{
								reference8 = ref this;
								num2 = 33;
							}
							else
							{
								reference8 = ref this;
								num2 = 28;
							}
							continue;
						case 14:
							<missing>5__2.Add("【协议技能】");
							goto IL_032f;
						case 23:
							reference3 = ref reference4;
							num5 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
							goto IL_06f9;
						case 35:
							eRecordMissingKind = DungeonDepartCarryConfirm.GetRecordMissingKind((scriptId), (CultivationStartupData)(<data>5__3), (List<MemoryCardBriefData>)(recordIndex));
							num2 = ((eRecordMissingKind == (ERecordMissingKind)2) ? 7 : 36);
							continue;
						case 39:
							if (<checkSkill>5__7)
							{
								num2 = 3;
								continue;
							}
							goto IL_032f;
						case 2:
							reference10 = ref reference7;
							num8 = (DungeonDepartCarryConfirm.IsUnlocked((ESystemType)(20)) ? 1 : 0);
							goto IL_075f;
						case 6:
							reference10 = ref reference7;
							num8 = 0;
							goto IL_075f;
						case 13:
							<missing>5__2 = new List<string>(5);
							<data>5__3 = scenario.StartupData;
							num2 = ((<data>5__3 == null) ? 18 : 24);
							continue;
						case 28:
							reference9 = ref reference8;
							num7 = 0;
							goto IL_0725;
						case 32:
							reference6 = ref reference7;
							if (!<isCommission>5__5)
							{
								reference7 = ref reference6;
								num2 = 2;
								continue;
							}
							goto IL_0751;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<List<string>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							list = <missing>5__2;
							break;
						case 33:
							reference9 = ref reference8;
							num7 = (DungeonDepartCarryConfirm.IsUnlocked((ESystemType)(6)) ? 1 : 0);
							goto IL_0725;
						case 4:
							eTTask = ((ETTask<ZoneAssistCardInfo>)(DungeonDepartCarryConfirm.RequestAssistInfoAsync())).GetAwaiter();
							if (!((ETTask<ZoneAssistCardInfo>)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0633;
						case 7:
							<missing>5__2.Add("【更高分的参赛记录】");
							goto IL_0522;
						case 24:
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId));
							if (cCultivationScript == null)
							{
								reference4 = ref this;
								num2 = 30;
							}
							else
							{
								reference4 = ref this;
								num2 = 23;
							}
							continue;
						case 11:
							if (DungeonDepartCarryConfirm.HasAvailableProtocol((ZoneAssistCardInfo)(zoneAssistCardInfo), (CultivationStartupData)(<data>5__3), (ScenarioComponent)(scenario)))
							{
								num2 = 0;
								continue;
							}
							goto IL_03ee;
						case 36:
							if (eRecordMissingKind == (ERecordMissingKind)(1))
							{
								num2 = 8;
								continue;
							}
							goto IL_0522;
						case 0:
							<missing>5__2.Add("【协议】");
							goto IL_03ee;
						case 3:
							if (DungeonDepartCarryConfirm.HasEquippableSkill((ZoneAssistCardInfo)(zoneAssistCardInfo)))
							{
								num2 = 14;
								continue;
							}
							goto IL_032f;
						case 34:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_06d1;
						case 9:
							eTTask = (ETTask<ZoneAssistCardInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0633;
						case 22:
							if (<checkProtocol>5__6)
							{
								num2 = 11;
								continue;
							}
							goto IL_03ee;
						case 12:
							reference5.<checkProtocol>5__6 = (byte)num6 != 0;
							reference6 = ref this;
							if (!<isStory>5__4)
							{
								reference7 = ref reference6;
								num2 = 32;
								continue;
							}
							goto IL_0751;
						case 16:
							if (!<checkSkill>5__7)
							{
								num2 = 5;
								continue;
							}
							goto IL_041c;
						case 17:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e1;
						case 19:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<string>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 30:
							reference3 = ref reference4;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_06f9;
						case 8:
							<missing>5__2.Add("【参赛记录】");
							goto IL_0522;
						case 10:
							zoneAssistCardInfo = ((ETTask<ZoneAssistCardInfo>)(eTTask)).GetResult();
							num2 = ((zoneAssistCardInfo == null) ? 37 : 22);
							continue;
						case 27:
							reference2.<checkSkill>5__7 = (byte)num4 != 0;
							if (!<checkProtocol>5__6)
							{
								num2 = 16;
								continue;
							}
							goto IL_041c;
						case 25:
							<missing>5__2.Add("【中继空间】");
							goto IL_0271;
						case 38:
							if (DungeonDepartCarryConfirm.CanAddTeamMember((List<IPCharacterData>)(((CultivationStartupData)(<data>5__3)).Characters), (ScenarioComponent)(scenario)))
							{
								num2 = 40;
								continue;
							}
							goto IL_05e4;
						case 37:
							list = <missing>5__2;
							break;
						case 15:
							reference.<isStory>5__4 = (byte)num3 != 0;
							<isCommission>5__5 = ((ScenarioComponent)(scenario)).IsMatchCommission();
							if (!<isStory>5__4)
							{
								num2 = 21;
								continue;
							}
							goto IL_05e4;
						case 26:
							{
								list = <missing>5__2;
								break;
							}
							IL_0271:
							num2 = 41;
							continue;
							IL_05e4:
							num2 = 35;
							continue;
							IL_041c:
							num2 = 4;
							continue;
							IL_06f9:
							num3 = num5;
							reference = ref reference3;
							num2 = 15;
							continue;
							IL_032f:
							num2 = 26;
							continue;
							IL_00e1:
							num2 = 34;
							continue;
							IL_03ee:
							num2 = 39;
							continue;
							IL_0522:
							num2 = 31;
							continue;
							IL_0633:
							num2 = 10;
							continue;
							IL_0751:
							reference7 = ref reference6;
							num2 = 6;
							continue;
							IL_0725:
							num6 = num7;
							reference5 = ref reference9;
							num2 = 12;
							continue;
							IL_06d1:
							if (flag)
							{
								num2 = 25;
								continue;
							}
							goto IL_0271;
							IL_075f:
							num4 = num8;
							reference2 = ref reference10;
							num2 = 27;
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
					<missing>5__2 = null;
					<data>5__3 = null;
					((ETAsyncTaskMethodBuilder<List<string>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<missing>5__2 = null;
				<data>5__3 = null;
				((ETAsyncTaskMethodBuilder<List<string>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<string>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<string>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmIfNeededAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptId;

			public List<MemoryCardBriefData> recordIndex;

			private <>c__DisplayClass10_0 <>8__1;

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
					int num2 = ((num == 0) ? 3 : 7);
					ETTask<List<string>> eTTask2 = default;
					List<string> list = default;
					ETTask<bool> eTTask = default;
					ScenarioComponent scenarioComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask2 = (ETTask<List<string>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d7;
						default:
							num2 = ((num == (1)) ? 10 : 5);
							continue;
						case 2:
						{
							<>8__1.content = ZString.Concat((string)("您还可以携带以下内容模块："), (string)(string.Join("、", list)), (string)("\n是否确认出发？"));
							<>8__1.dontShowAgain = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<>8__1.tcs = ETTask<bool>.Create((((byte)(1))) != 0);
							<>8__1.completed = (byte)(0) != 0;
							PopupData popupData = new PopupData
							{
								Title = "提示",
								Style = (MessageBoxStyle)3,
								PopupState = (CommonPopupState)(1),
								OkLabel = "确定",
								CancelLabel = "取消",
								ConfirmBtnStyle = (BtnPopupStyle)(0),
								ConfirmCutDownTime = 3,
								ContentPrefabPath = "VGameUI/Common/Prefabs/Item/Item_TipsWithDontShowAgain.prefab",
								UIType = typeof(Item_TipsWithDontShowAgain),
								SetupUIAction = (object ui) =>
								{
									int num3 = 1;
									VerticalLayoutGroup verticalLayoutGroup = default;
									Item_TipsWithDontShowAgain item_TipsWithDontShowAgain = default;
									Item_TipsWithDontShowAgain item_TipsWithDontShowAgain3 = default;
									Action<bool> onCheckedChanged = default;
									while (true)
									{
										Item_TipsWithDontShowAgain item_TipsWithDontShowAgain2;
										Action<bool> action;
										switch (num3)
										{
										case 0:
											((LayoutGroup)(verticalLayoutGroup)).childAlignment = (TextAnchor)(1);
											goto IL_0135;
										case 3:
											((Item_TipsWithDontShowAgain)(item_TipsWithDontShowAgain)).SetData((string)(<>8__1.content));
											((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_ContentTextMeshProUGUI)).horizontalAlignment = (HorizontalAlignmentOptions)(2);
											((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_TipsTextMeshProUGUI)).horizontalAlignment = (HorizontalAlignmentOptions)(2);
											verticalLayoutGroup = ((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComItem_TipsWithDontShowAgainVerticalLayoutGroup;
											if ((UnityEngine.Object)(verticalLayoutGroup) != (UnityEngine.Object)(null))
											{
												num3 = 0;
												break;
											}
											goto IL_0135;
										case 4:
											item_TipsWithDontShowAgain3.OnCheckedChanged = onCheckedChanged;
											return;
										case 5:
											item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain3;
											action = (<>8__1.<>9__3 = (bool v) =>
											{
												<>8__1.dontShowAgain = v;
											});
											goto IL_015e;
										case 2:
											((Item_TipsWithDontShowAgain)(item_TipsWithDontShowAgain)).SetChecked((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((TMP_Text)(((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)("本日不再显示");
											item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain;
											action = <>8__1.<>9__3;
											if (action == null)
											{
												onCheckedChanged = action;
												item_TipsWithDontShowAgain3 = item_TipsWithDontShowAgain2;
												num3 = 5;
												break;
											}
											goto IL_015e;
										default:
											{
												item_TipsWithDontShowAgain = ui as Item_TipsWithDontShowAgain;
												if (item_TipsWithDontShowAgain == null)
												{
													return;
												}
												num3 = 3;
												break;
											}
											IL_0135:
											num3 = 2;
											break;
											IL_015e:
											onCheckedChanged = action;
											item_TipsWithDontShowAgain3 = item_TipsWithDontShowAgain2;
											num3 = 4;
											break;
										}
									}
								},
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass10_0.<<ConfirmIfNeededAsync>b__2>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass10_0.<<ConfirmIfNeededAsync>b__2>d obj = default;
									obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj.<>4__this = <>8__1;
									obj.style = style;
									obj.close = close;
									obj.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((172512726));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(<>8__1.tcs)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0076;
						}
						case 4:
							eTTask2 = ((ETTask<List<string>>)(DungeonDepartCarryConfirm.CollectMissingModulesAsync((scriptId), (ScenarioComponent)(scenarioComponent), (List<MemoryCardBriefData>)(recordIndex)))).GetAwaiter();
							if (!((ETTask<List<string>>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03d7;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 11:
							flag = (byte)(1) != 0;
							break;
						case 9:
							if (DungeonDepartCarryConfirm.IsSuppressedToday())
							{
								goto IL_0319;
							}
							num2 = 4;
							continue;
						case 0:
							list = ((ETTask<List<string>>)(eTTask2)).GetResult();
							num2 = ((list.Count != 0) ? 2 : 6);
							continue;
						case 6:
							flag = (byte)(1) != 0;
							break;
						case 5:
							<>8__1 = new <>c__DisplayClass10_0();
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0319;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_03d7:
							num2 = 0;
							continue;
							IL_0076:
							num2 = 8;
							continue;
							IL_0319:
							num2 = 11;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <HasAvailableChessAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationStartupData data;

			private HashSet<int> <selectedIds>5__2;

			private int <remain>5__3;

			private int <selectedBagId>5__4;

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
					int num3 = default;
					int num4 = default;
					int num2;
					if (num != 0)
					{
						num2 = 0;
						MemoryCardBriefData current = default;
						while (true)
						{
							switch (num2)
							{
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								if (((CultivationStartupData)(data)).MemoryCards != null)
								{
									goto IL_007b;
								}
								break;
							case 1:
							{
								List<MemoryCardBriefData>.Enumerator enumerator = ((CultivationStartupData)(data)).MemoryCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00cb:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											case 1:
												num3 += ((MemoryCardBriefData)(current)).Point;
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_00a4;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											goto IL_00cb;
											continue;
											end_IL_00a4:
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
										default:
											if (num < 0)
											{
												goto IL_012e;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_012e:
										num2 = 0;
									}
								}
								break;
							}
							}
							break;
							IL_007b:
							num2 = 1;
						}
						num2 = 0;
						ReflectionBagCardData current2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								num4 = ExprUtility.Multiply((-1691519837), (0));
								<selectedIds>5__2 = new HashSet<int>();
								if (((CultivationStartupData)(data)).ChessCards != null)
								{
									goto IL_0168;
								}
								break;
							case 1:
							{
								List<ReflectionBagCardData>.Enumerator enumerator2 = ((CultivationStartupData)(data)).ChessCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0209:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_01d1;
												}
												num2 = 1;
												continue;
											case 3:
												((HashSet<int>)(<selectedIds>5__2)).Add((current2.ChessID));
												break;
											default:
												current2 = enumerator2.Current;
												if (current2 != null)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												num4 += current2.Cost;
												if (current2.ChessID > 0)
												{
													num2 = 3;
													continue;
												}
												break;
											}
											goto IL_0209;
											continue;
											end_IL_01d1:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
							}
							}
							break;
							IL_0168:
							num2 = 1;
						}
						num2 = 7;
					}
					else
					{
						num2 = 4;
					}
					ETTask<List<ReflectionBagData>> eTTask = default;
					List<ReflectionBagData> list = default;
					object obj = default;
					ReflectionBagData current3 = default;
					ReflectionBagCardData current4 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<List<ReflectionBagData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0444;
						case 2:
							list = ((ETTask<List<ReflectionBagData>>)(eTTask)).GetResult();
							if (list != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_030d;
						case 8:
							flag = (byte)(0) != 0;
							break;
						default:
							<remain>5__3 = num3 - num4;
							num2 = ((<remain>5__3 <= ExprUtility.Multiply((-1691519837), (0))) ? 6 : 0);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							<selectedBagId>5__4 = ((CultivationStartupData)(data)).ChessBagID;
							eTTask = ((ETTask<List<ReflectionBagData>>)(DungeonPrepFlow.RequestChessBagListAsync())).GetAwaiter();
							if (!((ETTask<List<ReflectionBagData>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0444;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 5:
							if (list.Count != 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_030d;
						case 3:
							{
								List<ReflectionBagData>.Enumerator enumerator3 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0674:
										switch (0)
										{
										default:
											if (!enumerator3.MoveNext())
											{
												break;
											}
											num2 = 2;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (obj != null)
													{
														num2 = 1;
														continue;
													}
													break;
												case 3:
													if (current3.BagID != <selectedBagId>5__4)
													{
														break;
													}
													goto IL_04b6;
												case 1:
													if (((HashSet<int>)(<selectedIds>5__2)).Count > 0)
													{
														num2 = 3;
														continue;
													}
													goto IL_04b6;
												default:
													current3 = enumerator3.Current;
													obj = current3?.ChessInfoList;
													num2 = 0;
													continue;
												case 4:
													{
														List<ReflectionBagCardData>.Enumerator enumerator2 = current3.ChessInfoList.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0592:
																num2 = 0;
																while (true)
																{
																	switch (num2)
																	{
																	case 3:
																		if (current4.Cost <= <remain>5__3)
																		{
																			num2 = 1;
																			continue;
																		}
																		break;
																	default:
																		current4 = enumerator2.Current;
																		if (current4 != null)
																		{
																			num2 = 4;
																			continue;
																		}
																		break;
																	case 4:
																		if (current4.ChessID > ExprUtility.Multiply((-1691519837), (0)))
																		{
																			num2 = 5;
																			continue;
																		}
																		break;
																	case 0:
																		if (enumerator2.MoveNext())
																		{
																			num2 = 2;
																			continue;
																		}
																		goto end_IL_051e;
																	case 5:
																		if (!((HashSet<int>)(<selectedIds>5__2)).Contains((current4.ChessID)))
																		{
																			num2 = 3;
																			continue;
																		}
																		break;
																	case 1:
																		flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																		goto end_IL_0527;
																	}
																	goto IL_0592;
																	continue;
																	end_IL_0527:
																	break;
																}
																break;
															}
															goto end_IL_0462;
															end_IL_051e:;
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
																		goto IL_064d;
																	}
																	break;
																case 1:
																	((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
																break;
																IL_064d:
																num2 = 1;
															}
														}
														break;
													}
													IL_04b6:
													num2 = 4;
													continue;
												}
												goto IL_0674;
												continue;
												end_IL_0462:
												break;
											}
											goto end_IL_02bc;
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
								flag = 0 switch
								{
									_ => (byte)(0) != 0, 
								};
								break;
							}
							IL_0444:
							num2 = 2;
							continue;
							IL_030d:
							num2 = 8;
							continue;
							end_IL_02bc:
							break;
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
					<selectedIds>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<selectedIds>5__2 = null;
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
		private struct <RequestAssistInfoAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneAssistCardInfo> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneAssistCardInfo zoneAssistCardInfo;
				try
				{
					int num2 = ((num != 0) ? 0 : 10);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = default;
					NetworkComponent networkComponent = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp == null)
							{
								zoneAssistCardInfoResp2 = zoneAssistCardInfoResp;
								num2 = 8;
							}
							else
							{
								zoneAssistCardInfoResp2 = zoneAssistCardInfoResp;
								num2 = 7;
							}
							continue;
						}
						default:
							networkComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>();
							num2 = ((networkComponent == null) ? 1 : 6);
							continue;
						case 6:
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(new ZoneAssistCardInfoReq()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_018d;
						case 7:
							obj2 = ((ZoneAssistCardInfoResp)(zoneAssistCardInfoResp2)).Info;
							goto IL_020d;
						case 10:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 1:
							zoneAssistCardInfo = null;
							break;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 5 : 9);
							continue;
						case 8:
							obj2 = null;
							goto IL_020d;
						case 5:
							zoneAssistCardInfo = null;
							break;
						case 2:
							{
								zoneAssistCardInfo = (ZoneAssistCardInfo)obj;
								break;
							}
							IL_020d:
							obj = obj2;
							num2 = 2;
							continue;
							IL_018d:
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
					((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneAssistCardInfo)(zoneAssistCardInfo));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int MaxAssistCardCount = 2;

		private const int MaxRecordSlotCount = 4;

		private const int ConfirmCutDownSeconds = 3;

		private const string SuppressKey = "DungeonDepartCarryConfirm";

		private const string nameTeamNotFull = "【队伍成员未满】";

		private const string NameRecord = "【参赛记录】";

		private const string NameRecordHigher = "【更高分的参赛记录】";

		private const string NameSpace = "【中继空间】";

		private const string NameProtocol = "【协议】";

		private const string NameProtocolSkill = "【协议技能】";

		private const string SuppressTag = "DungeonPrepPerDayTips";

		[AsyncStateMachine(typeof(<ConfirmIfNeededAsync>d__10))]
		public unsafe static ETTask<bool> ConfirmIfNeededAsync(int scriptId, List<MemoryCardBriefData> recordIndex)
		{
			<ConfirmIfNeededAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scriptId = scriptId;
			obj.recordIndex = recordIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CollectMissingModulesAsync>d__11))]
		private unsafe static ETTask<List<string>> CollectMissingModulesAsync(int scriptId, ScenarioComponent scenario, List<MemoryCardBriefData> recordIndex)
		{
			<CollectMissingModulesAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<string>>.Create();
			obj.scriptId = scriptId;
			obj.scenario = scenario;
			obj.recordIndex = recordIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<string>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<List<string>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool CanAddTeamMember(List<IPCharacterData> team, ScenarioComponent scenario)
		{
			int num;
			if (team != null)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_006e;
			IL_006e:
			num = 1;
			goto IL_000c;
			IL_000c:
			CharacterComponent characterComponent = default;
			IPCharacterData current = default;
			cfg.ip_character.CIPCharacter cIPCharacter2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					num = ((characterComponent != null) ? 2 : 3);
					continue;
				case 2:
				{
					int num2 = 0;
					using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
					{
						while (true)
						{
							IL_01e9:
							num = 1;
							while (true)
							{
								int num4;
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)current.IP));
									if (cIPCharacter == null)
									{
										cIPCharacter2 = cIPCharacter;
										num = 6;
									}
									else
									{
										cIPCharacter2 = cIPCharacter;
										num = 2;
									}
									continue;
								}
								case 6:
									num4 = ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_022f;
								case 5:
									num2 = ExprUtility.Add((num2), (1));
									if (num2 > team.Count)
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									num4 = ((((((cfg.ip_character.CIPCharacter)(cIPCharacter2)).CharacterModuleType == (cfg.ip_character.ECharacterModuleType)(1)) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_022f;
								case 7:
									if (!((ScenarioComponent)(scenario)).IsCharacterInCommission((cfg.ip_character.IPCharacterEnum)((int)current.IP)))
									{
										num = 5;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_00d0;
								case 3:
									if (num3 == 0)
									{
										num = 7;
										continue;
									}
									break;
								case 0:
									{
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									IL_022f:
									num3 = num4;
									num = 3;
									continue;
								}
								goto IL_01e9;
								continue;
								end_IL_00d0:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				if (team.Count >= ExprUtility.Add((2018297415), (-2018297411)))
				{
					break;
				}
				num = 0;
			}
			goto IL_006e;
		}

		private static ERecordMissingKind GetRecordMissingKind(int scriptId, CultivationStartupData data, List<MemoryCardBriefData> recordIndex)
		{
			int num;
			if (recordIndex != null)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_005b;
			IL_005b:
			num = 2;
			goto IL_0009;
			IL_0009:
			List<HashSet<int>> list = default;
			MemoryCardBriefData current = default;
			bool flag3 = default;
			bool flag2 = default;
			int num3 = default;
			int num2 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (ERecordMissingKind)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (ERecordMissingKind)ExprUtility.Multiply((-1691519837), (0));
				case 4:
					list = DungeonDepartCarryConfirm.BuildRecordSlotScopes((scriptId));
					num = ((list.Count == 0) ? 3 : 1);
					continue;
				case 1:
				{
					HashSet<int> hashSet = new HashSet<int>();
					MemoryCardBriefData[] array = DungeonDepartCarryConfirm.PlaceCarriedCardsToSlots((List<HashSet<int>>)(list), (List<MemoryCardBriefData>)(((CultivationStartupData)(data)).MemoryCards), (HashSet<int>)(hashSet));
					bool flag = (byte)(0) != 0;
					List<MemoryCardBriefData>.Enumerator enumerator = recordIndex.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0245:
							num = 12;
							while (true)
							{
								switch (num)
								{
								case 9:
									if (!((HashSet<int>)(hashSet)).Contains((((MemoryCardBriefData)(current)).CardID)))
									{
										num = 8;
										continue;
									}
									break;
								case 4:
									flag = (byte)(1) != 0;
									break;
								case 8:
									if (CultivationViewUtil.IsMatchRecordDurabilityEnough((MemoryCardBriefData)(current)))
									{
										num = 5;
										continue;
									}
									break;
								case 5:
									flag3 = (byte)(0) != 0;
									flag2 = (byte)(0) != 0;
									num3 = 2147483647;
									num2 = 0;
									goto IL_02b8;
								case 3:
									flag3 = (byte)(1) != 0;
									memoryCardBriefData = array[num2];
									num = ((memoryCardBriefData == null) ? 10 : 7);
									continue;
								case 14:
									if (num2 >= list.Count)
									{
										goto IL_0321;
									}
									num = 0;
									continue;
								case 11:
									if (((MemoryCardBriefData)(current)).Point > num3)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									if (DungeonDepartCarryConfirm.IsSlotScopeAllow((HashSet<int>)(list[num2]), (((MemoryCardBriefData)(current)).ScriptID)))
									{
										num = 3;
										continue;
									}
									goto IL_032d;
								case 7:
									if (((MemoryCardBriefData)(memoryCardBriefData)).Point < num3)
									{
										num = 1;
										continue;
									}
									goto IL_032d;
								case 13:
									return (ERecordMissingKind)(1);
								case 1:
									num3 = ((MemoryCardBriefData)(memoryCardBriefData)).Point;
									goto IL_032d;
								case 12:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00e3;
									}
									num = 2;
									continue;
								case 10:
									flag2 = (byte)(1) != 0;
									goto IL_0321;
								case 6:
									num2 += 1;
									goto IL_02b8;
								default:
									{
										current = enumerator.Current;
										if (current != null)
										{
											num = 9;
											continue;
										}
										break;
									}
									IL_02b8:
									num = 14;
									continue;
									IL_032d:
									num = 6;
									continue;
									IL_0321:
									if (flag3)
									{
										num = (flag2 ? 13 : 11);
										continue;
									}
									break;
								}
								goto IL_0245;
								continue;
								end_IL_00e3:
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
					if (!flag)
					{
						return 0 switch
						{
							_ => (ERecordMissingKind)(0), 
						};
					}
					return (ERecordMissingKind)2;
				}
				}
				if (recordIndex.Count != 0)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_005b;
		}

		private static List<HashSet<int>> BuildRecordSlotScopes(int scriptId)
		{
			int num = 3;
			List<HashSet<int>> list3 = default;
			int num2 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					list3 = new List<HashSet<int>>();
					num2 = DungeonDepartCarryConfirm.CalcRecordSlotCount((scriptId));
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return list3;
				case 2:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)2)
					{
						num = 1;
						continue;
					}
					goto IL_0230;
				case 1:
					list = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MemoryCardScriptID;
					if (list != null)
					{
						num = 0;
						continue;
					}
					goto IL_0258;
				case 4:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId));
					if (cCultivationScript != null)
					{
						num = 2;
						continue;
					}
					goto IL_0230;
				case 0:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f9:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e8;
										}
										num = 0;
										continue;
									}
									int current = enumerator.Current;
									List<HashSet<int>> list2 = list3;
									HashSet<int> hashSet = new HashSet<int>();
									((HashSet<int>)(hashSet)).Add((current));
									list2.Add(hashSet);
									goto IL_00f9;
									continue;
									end_IL_00e8:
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
						goto IL_0258;
					}
					IL_0230:
					num = 6;
					break;
					IL_0258:
					num = 8;
					break;
				}
				break;
			}
			int num3 = default;
			List<HashSet<int>> list5 = default;
			List<HashSet<int>> list7 = default;
			object item = default;
			while (true)
			{
				List<HashSet<int>> list6;
				List<HashSet<int>> list4;
				object obj;
				switch (num)
				{
				case 1:
					if (num3 >= num2)
					{
						goto IL_01df;
					}
					num = 3;
					continue;
				default:
					list6 = list3;
					if (list != null)
					{
						list5 = list6;
						num = 4;
						continue;
					}
					goto IL_0285;
				case 5:
					list4 = list5;
					obj = new HashSet<int>(list);
					goto IL_02a1;
				case 6:
					num3 = 0;
					goto IL_01cd;
				case 4:
					list6 = list5;
					if (list.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0285;
					}
					list5 = list6;
					num = 5;
					continue;
				case 3:
					list3.Add(null);
					num3 += 1;
					goto IL_01cd;
				case 9:
					list7.Add((HashSet<int>)item);
					goto IL_01df;
				case 0:
					list3.RemoveRange(num2, list3.Count - num2);
					break;
				case 2:
					if (list3.Count > num2)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					{
						list4 = list5;
						obj = null;
						goto IL_02a1;
					}
					IL_0285:
					list5 = list6;
					num = 7;
					continue;
					IL_01cd:
					num = 1;
					continue;
					IL_02a1:
					item = obj;
					list7 = list4;
					num = 9;
					continue;
					IL_01df:
					num = 2;
					continue;
				}
				break;
			}
			return list3;
		}

		private static bool IsSlotScopeAllow(HashSet<int> scope, int cardScriptId)
		{
			return ((scope == null) ? 1 : 0) switch
			{
				1 => (byte)(1) != 0, 
				_ => ((HashSet<int>)(scope)).Contains((cardScriptId)), 
			};
		}

		private static MemoryCardBriefData[] PlaceCarriedCardsToSlots(List<HashSet<int>> scopes, List<MemoryCardBriefData> carriedCards, HashSet<int> carriedIds)
		{
			int num = 1;
			MemoryCardBriefData[] array = default;
			int num4 = default;
			MemoryCardBriefData current = default;
			List<MemoryCardBriefData> list2 = default;
			HashSet<int> hashSet2 = default;
			int num5 = default;
			int num7 = default;
			int num2 = default;
			int num3 = default;
			MemoryCardBriefData current2 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = new MemoryCardBriefData[scopes.Count];
					if (carriedCards == null)
					{
						return array;
					}
					break;
				case 0:
				{
					List<MemoryCardBriefData> list = null;
					List<MemoryCardBriefData>.Enumerator enumerator = carriedCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0140:
							num = 8;
							while (true)
							{
								int num6;
								List<MemoryCardBriefData> list3;
								switch (num)
								{
								case 1:
									num6 = 2147483647;
									goto IL_02b8;
								case 10:
									array[num4] = current;
									break;
								case 8:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0052;
									}
									num = 4;
									continue;
								case 6:
									list3 = list;
									if (list3 == null)
									{
										list2 = list3;
										num = 17;
										continue;
									}
									goto IL_02d4;
								case 2:
									num6 = ((HashSet<int>)(hashSet2)).Count;
									goto IL_02b8;
								case 13:
								{
									HashSet<int> hashSet = scopes[num5];
									if (hashSet == null)
									{
										hashSet2 = hashSet;
										num = 1;
									}
									else
									{
										hashSet2 = hashSet;
										num = 2;
									}
									continue;
								}
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 11;
										continue;
									}
									break;
								case 0:
									if (DungeonDepartCarryConfirm.IsSlotScopeAllow((HashSet<int>)(scopes[num5]), (((MemoryCardBriefData)(current)).ScriptID)))
									{
										num = 13;
										continue;
									}
									goto IL_022d;
								case 5:
									num4 = num5;
									num7 = num2;
									goto IL_022d;
								case 11:
									((HashSet<int>)(carriedIds)).Add((((MemoryCardBriefData)(current)).CardID));
									num4 = -1;
									num7 = 2147483647;
									num5 = 0;
									goto IL_025c;
								case 17:
									list3 = (list = new List<MemoryCardBriefData>());
									goto IL_02d4;
								case 12:
									num = ((num4 >= 0) ? 10 : 6);
									continue;
								case 3:
									if (num2 < num7)
									{
										goto IL_0115;
									}
									goto IL_022d;
								case 16:
									num = ((num5 < array.Length) ? 15 : 12);
									continue;
								case 7:
									num5 += 1;
									goto IL_025c;
								case 15:
									if (array[num5] == null)
									{
										num = 0;
										continue;
									}
									goto IL_022d;
								case 9:
									list2.Add(current);
									break;
								case 14:
									{
										num2 = num3;
										if (num4 >= 0)
										{
											num = 3;
											continue;
										}
										goto IL_0115;
									}
									IL_02b8:
									num3 = num6;
									num = 14;
									continue;
									IL_0115:
									num = 5;
									continue;
									IL_025c:
									num = 16;
									continue;
									IL_02d4:
									list2 = list3;
									num = 9;
									continue;
									IL_022d:
									num = 7;
									continue;
								}
								goto IL_0140;
								continue;
								end_IL_0052:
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
					if (list != null)
					{
						switch (0)
						{
						}
						enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03a7:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										num8 = Array.IndexOf(array, null);
										if (num8 < 0)
										{
											goto end_IL_0346;
										}
										num = 0;
										continue;
									case 0:
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0346;
									}
									array[num8] = current2;
									goto IL_03a7;
									continue;
									end_IL_0346:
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
					}
					return array;
				}
				}
				num = 0;
			}
		}

		private static int CalcRecordSlotCount(int scriptId)
		{
			int num = 12;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			int val = default;
			int num5 = default;
			int num4 = default;
			List<int> list2 = default;
			int num6 = default;
			while (true)
			{
				int num7;
				int num3;
				int num2;
				switch (num)
				{
				case 4:
					num7 = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum;
					goto IL_0214;
				case 7:
					val = num5 + (1);
					goto IL_0121;
				case 8:
					val = num4;
					goto IL_0121;
				case 1:
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 14 : 9);
					break;
				case 0:
				{
					List<int> list = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MemoryCardScriptID;
					if (list == null)
					{
						list2 = list;
						num = 10;
					}
					else
					{
						list2 = list;
						num = 6;
					}
					break;
				}
				case 13:
					return 0;
				case 9:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum > 0)
					{
						num = 4;
						break;
					}
					num7 = 2;
					goto IL_0214;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId));
					num = ((cCultivationScript != null) ? 15 : 13);
					break;
				case 6:
					num3 = list2.Count;
					goto IL_01fa;
				case 3:
					val = num6;
					goto IL_0121;
				case 15:
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type != (cfg.Cultivation.EScriptType)2) ? 1 : 0);
					break;
				case 11:
					num2 = 1;
					goto IL_0207;
				case 14:
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum <= 0) ? 11 : 5);
					break;
				case 10:
					num3 = 0;
					goto IL_01fa;
				case 5:
					num2 = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum;
					goto IL_0207;
				case 2:
					{
						return Math.Min(ExprUtility.Add((2018297415), (-2018297411)), val);
					}
					IL_0207:
					num4 = num2;
					num = 8;
					break;
					IL_0121:
					num = 2;
					break;
					IL_01fa:
					num5 = num3;
					num = 7;
					break;
					IL_0214:
					num6 = num7;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HasAvailableChessAsync>d__19))]
		private unsafe static ETTask<bool> HasAvailableChessAsync(CultivationStartupData data)
		{
			<HasAvailableChessAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool HasAvailableProtocol(ZoneAssistCardInfo info, CultivationStartupData data, ScenarioComponent scenario)
		{
			int num = 6;
			List<Item_AssistCardData> list = default;
			int num3 = default;
			HashSet<int> hashSet = default;
			Item_AssistCardData current = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					num2 = list.Count;
					goto IL_00f8;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 1:
				{
					List<Item_AssistCardData> list2 = ((CultivationStartupData)(data)).AssistCards;
					if (list2 == null)
					{
						list = list2;
						num = 4;
					}
					else
					{
						list = list2;
						num = 7;
					}
					continue;
				}
				case 5:
					if (num3 < 2)
					{
						num = 3;
						continue;
					}
					goto IL_0074;
				case 3:
					hashSet = new HashSet<int>();
					if (((CultivationStartupData)(data)).AssistCards != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					if (((ZoneAssistCardInfo)(info)).CardList != null)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				case 0:
					{
						List<Item_AssistCardData>.Enumerator enumerator = ((CultivationStartupData)(data)).AssistCards.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0175:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0120;
									case 1:
										((HashSet<int>)(hashSet)).Add((current.id));
										break;
									}
									goto IL_0175;
									continue;
									end_IL_0120:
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
						break;
					}
					IL_00f8:
					num3 = num2;
					num = 5;
					continue;
					IL_0074:
					num = 2;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				using (IEnumerator<ZoneAssistCardCardInfo> enumerator2 = ((ZoneAssistCardInfo)(info)).CardList.GetEnumerator())
				{
					ZoneAssistCardCardInfo current2 = default;
					while (true)
					{
						IL_026c:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator2.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_01e5;
							default:
								current2 = enumerator2.Current;
								if (current2 != null)
								{
									num = 5;
									continue;
								}
								break;
							case 2:
								if (!((ScenarioComponent)(scenario)).IsAssistCardInCommission((((ZoneAssistCardCardInfo)(current2)).Id)))
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								if (!((HashSet<int>)(hashSet)).Contains((((ZoneAssistCardCardInfo)(current2)).Id)))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								return (byte)(1) != 0;
							case 5:
								if (((ZoneAssistCardCardInfo)(current2)).Id > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 4;
									continue;
								}
								break;
							}
							goto IL_026c;
							continue;
							end_IL_01e5:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		private static bool HasEquippableSkill(ZoneAssistCardInfo info)
		{
			int num = 3;
			int num2 = default;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((ZoneAssistCardInfo)(info)).EneryLeft + ((ZoneAssistCardInfo)(info)).EneryPrivilege;
					num = ((num2 > 0) ? 5 : 1);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 5:
					hashSet = new HashSet<int>();
					if (((ZoneAssistCardInfo)(info)).EquipAssistId != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((((ZoneAssistCardInfo)(info)).CardList == null) ? 4 : 2);
					continue;
				case 0:
				{
					using (IEnumerator<int> enumerator = ((ZoneAssistCardInfo)(info)).EquipAssistId.GetEnumerator())
					{
						while (true)
						{
							IL_00ff:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ee;
									}
									num = 1;
									continue;
								}
								int current = enumerator.Current;
								((HashSet<int>)(hashSet)).Add((current));
								goto IL_00ff;
								continue;
								end_IL_00ee:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
			}
			switch (0)
			{
			default:
			{
				using (IEnumerator<ZoneAssistCardCardInfo> enumerator2 = ((ZoneAssistCardInfo)(info)).CardList.GetEnumerator())
				{
					CAssistStarCfg cAssistStarCfg = default;
					List<CAssistStarCfg> list2 = default;
					<>c__DisplayClass21_0 obj = default;
					CAssistConf cAssistConf = default;
					object obj2 = default;
					while (true)
					{
						IL_030a:
						num = 10;
						while (true)
						{
							object obj3;
							switch (num)
							{
							case 8:
								obj3 = null;
								goto IL_0355;
							case 2:
								if (((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy <= num2)
								{
									num = 3;
									continue;
								}
								break;
							case 7:
								obj3 = list2.Find(obj.<HasEquippableSkill>b__0);
								goto IL_0355;
							case 3:
								return (byte)(1) != 0;
							case 6:
							{
								List<CAssistStarCfg> list = ((CAssistConf)(cAssistConf)).AssistStarList;
								if (list == null)
								{
									list2 = list;
									num = 8;
								}
								else
								{
									list2 = list;
									num = 7;
								}
								continue;
							}
							case 5:
								if (((ZoneAssistCardCardInfo)(obj.card)).Level >= ((CAssistConf)(cAssistConf)).MaxLevel)
								{
									num = 6;
									continue;
								}
								break;
							case 4:
								cAssistStarCfg = (CAssistStarCfg)obj2;
								if (cAssistStarCfg != null)
								{
									num = 2;
									continue;
								}
								break;
							case 10:
								if (enumerator2.MoveNext())
								{
									num = 9;
									continue;
								}
								goto end_IL_017e;
							case 1:
								if (!((HashSet<int>)(hashSet)).Contains((((ZoneAssistCardCardInfo)(obj.card)).Id)))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((((ZoneAssistCardCardInfo)(obj.card)).Id));
								if (cAssistConf != null)
								{
									num = 5;
									continue;
								}
								break;
							default:
								{
									obj = new <>c__DisplayClass21_0();
									obj.card = enumerator2.Current;
									if (obj.card != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								IL_0355:
								obj2 = obj3;
								num = 4;
								continue;
							}
							goto IL_030a;
							continue;
							end_IL_017e:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		[AsyncStateMachine(typeof(<RequestAssistInfoAsync>d__22))]
		internal unsafe static ETTask<ZoneAssistCardInfo> RequestAssistInfoAsync()
		{
			<RequestAssistInfoAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ZoneAssistCardInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsUnlocked(ESystemType type)
		{
			int num = 4;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 0 : 3);
					continue;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)type));
				case 2:
					obj = null;
					goto IL_0080;
				case 5:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0080;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0080:
					obj2 = obj;
					num = 1;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 5;
				}
			}
		}

		private static LocalStorageComponent GetStorage()
		{
			int num = 3;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_0078;
				case 1:
					obj2 = null;
					goto IL_0078;
				case 2:
					localStorageComponent = (LocalStorageComponent)obj;
					if (localStorageComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				case 4:
					{
						if (((LocalStorageComponent)(localStorageComponent)).GetAccountUid() == 0L)
						{
							goto IL_0055;
						}
						return localStorageComponent;
					}
					IL_0078:
					obj = obj2;
					num = 2;
					continue;
					IL_0055:
					return null;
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

		private static int GetServerDateValue()
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(ServerTimeUtil.GetCurrentUnixSeconds()).LocalDateTime;
			return ExprUtility.Multiply((localDateTime.Year), (10000)) + localDateTime.Month * (100) + localDateTime.Day;
		}

		private static bool IsSuppressedToday()
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("DungeonDepartCarryConfirm"), (0)) == DungeonDepartCarryConfirm.GetServerDateValue();
				}
				localStorageComponent = DungeonDepartCarryConfirm.GetStorage();
				num = ((localStorageComponent != null) ? 2 : 0);
			}
		}

		private static void MarkSuppressedToday()
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					localStorageComponent = DungeonDepartCarryConfirm.GetStorage();
					if (localStorageComponent == null)
					{
						return;
					}
					break;
				case 0:
					((LocalStorageComponent)(localStorageComponent)).SetIntAccountPref((string)("DungeonDepartCarryConfirm"), (DungeonDepartCarryConfirm.GetServerDateValue()), (string)("DungeonPrepPerDayTips"));
					return;
				}
				num = 0;
			}
		}
	}
}
