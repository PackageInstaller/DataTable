namespace VGame.YIUI.AssistCard
{
	[PanelEvent]
	public sealed class AssistCardPanel : AssistCardPanelBase, IYIUIOpen<AssistCardPanelOpenArgs>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public Item_AssistCardData cardData;

			internal bool <ApplyServerInfo>b__0(CAssistStarCfg x)
			{
				return ((CAssistStarCfg)(x)).Star == cardData.star;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_0
		{
			public bool pinSelected;

			public Dictionary<int, int> selectedRank;

			public List<AssistCardFilterType> sortTypes;

			public int sign;

			internal int <SortByTypes>b__0(Item_AssistCardData a, Item_AssistCardData b)
			{
				int num = 8;
				int num6 = default;
				int num7 = default;
				int num5 = default;
				int num8 = default;
				int num3 = default;
				int num2 = default;
				while (true)
				{
					int num4;
					int num9;
					switch (num)
					{
					case 3:
						return 1;
					case 2:
					{
						if (selectedRank.TryGetValue(a.id, out var value2))
						{
							num4 = value2;
							goto IL_0104;
						}
						num = 0;
						break;
					}
					case 1:
						num6 = num7;
						if (num5 != num6)
						{
							num = 7;
							break;
						}
						goto IL_0034;
					case 0:
						num4 = 2147483647;
						goto IL_0104;
					default:
						if (pinSelected)
						{
							num = 2;
							break;
						}
						goto IL_0034;
					case 6:
						num9 = 2147483647;
						goto IL_0112;
					case 5:
					{
						num5 = num8;
						if (selectedRank.TryGetValue(b.id, out var value))
						{
							num9 = value;
							goto IL_0112;
						}
						num = 6;
						break;
					}
					case 7:
						if (num5 < num6)
						{
							return -1;
						}
						num = 3;
						break;
					case 4:
						{
							List<AssistCardFilterType>.Enumerator enumerator = sortTypes.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0204:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											num3 = a.rarity.CompareTo(b.rarity);
											goto IL_01ec;
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0139;
											}
											num = 5;
											continue;
										case 6:
											num3 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_01ec;
										case 2:
											break;
										case 7:
											num3 = AssistCardPanel.CompareIsHave((Item_AssistCardData)(a), (Item_AssistCardData)(b));
											goto IL_01ec;
										case 3:
											num3 = a.level.CompareTo(b.level);
											goto IL_01ec;
										case 4:
											return ExprUtility.Multiply((num2), (sign));
										default:
											{
												num = enumerator.Current switch
												{
													AssistCardFilterType.CardRarity => 1, 
													AssistCardFilterType.IsHave => 7, 
													AssistCardFilterType.Lv => 3, 
													_ => 6, 
												};
												continue;
											}
											IL_01ec:
											num = 2;
											continue;
										}
										num2 = num3;
										if (num2 != 0)
										{
											num = 4;
											continue;
										}
										goto IL_0204;
										continue;
										end_IL_0139:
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
								_ => a.id.CompareTo(b.id), 
							};
						}
						IL_0034:
						num = 4;
						break;
						IL_0112:
						num7 = num9;
						num = 1;
						break;
						IL_0104:
						num8 = num4;
						num = 5;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardPanel assistCardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						default:
							((AssistCardPanel)(assistCardPanel)).ApplyOpenArgs((AssistCardPanelOpenArgs)(DefaultOpenArgs));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a6;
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
							IL_00a6:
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
		private struct <OnOpen>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardPanel <>4__this;

			public AssistCardPanelOpenArgs args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardPanel assistCardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((AssistCardPanel)(assistCardPanel)).ApplyOpenArgs((AssistCardPanelOpenArgs)(args));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e7;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e7;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e7:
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
		private struct <RequestNetworkAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardPanel assistCardPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((385720828));
							UIHelper.ShowTips((string)("请求协助卡背包数据失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						default:
						{
							((AssistCardPanel)(assistCardPanel)).LoadAllCardsFromConfig();
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)ExprUtility.Multiply((-1242949557), (1489580387))), (IMsg)(zoneAssistCardInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_010b;
						}
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 3);
							continue;
						case 0:
							{
								((AssistCardPanel)(assistCardPanel)).ApplyServerInfo((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info));
								break;
							}
							IL_010b:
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
		private struct <RequestNetworkAsyncAndUpdate>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardPanel <>4__this;

			public bool keepScrollPos;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardPanel assistCardPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((BasePanel)(assistCardPanel)).RequestNetworkAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f2;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((AssistCardPanel)(assistCardPanel)).RefreshDisplay(((keepScrollPos ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_00f2:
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

		private const int MaxSelectCount = 2;

		private YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect> _loopScroll;

		private List<Item_AssistCardData> _allDatas;

		private bool _pendingRefreshOnShow;

		private bool _facePopTriggeredOnEnter;

		private readonly List<Item_AssistCardData> _showDatas = new List<Item_AssistCardData>();

		private int _skillEnergyTotal;

		private int _skillEnergyPrivilege;

		private int skillEnergyUsed;

		private static readonly AssistCardPanelOpenArgs DefaultOpenArgs = new AssistCardPanelOpenArgs();

		private AssistCardPanelOpenArgs _openArgs = DefaultOpenArgs;

		private Panel_FilterData _panelFilterData = new Panel_FilterData();

		private readonly List<int> _selectedCardIds = new List<int>();

		private const int Play_ui_system_agreement_card_expansion = 30048;

		private AssistCardPanelMode Mode => _openArgs.Mode;

		private List<int> RestrictCardIds => _openArgs.CardIds;

		private static void FireGuideComplete(string key)
		{
			DungeonNewbieGuide.FireComplete((string)(key));
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/AssistCard/Prefabs/DependentRes/Item_AssistCardSelect.prefab");
			lstRes.Add("VGameUI/AssistCard/Prefabs/DependentRes/Item_AssCardSkill.prefab");
			lstRes.Add(AssistCardPanelBase.Btn_MenuPath);
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__20))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyServerInfo(ZoneAssistCardInfo info)
		{
			switch (0)
			{
			}
			List<Item_AssistCardData> list = ServerDataConverter.ToList((IEnumerable<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(info)).CardList), (Func<ZoneAssistCardCardInfo, Item_AssistCardData>)(new Func<ZoneAssistCardCardInfo, Item_AssistCardData>(GetCultivateAssistCardInfo)));
			HashSet<int> hashSet = new HashSet<int>();
			Dictionary<int, Item_AssistCardData> dictionary = new Dictionary<int, Item_AssistCardData>();
			List<Item_AssistCardData>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (true)
				{
					IL_00a0:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0059;
							}
							num = 1;
							continue;
						}
						Item_AssistCardData current = enumerator.Current;
						((HashSet<int>)(hashSet)).Add((current.id));
						dictionary[current.id] = current;
						goto IL_00a0;
						continue;
						end_IL_0059:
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
			switch (0)
			{
			}
			enumerator = _allDatas.GetEnumerator();
			try
			{
				<>c__DisplayClass21_0 obj2 = default;
				CAssistStarCfg cAssistStarCfg = default;
				object obj5 = default;
				CAssistConf cAssistConf = default;
				List<CAssistStarCfg> list2 = default;
				Scene scene = default;
				Item_AssistCardData item_AssistCardData4 = default;
				ScenarioComponent scenarioComponent = default;
				object obj3 = default;
				Item_AssistCardData item_AssistCardData2 = default;
				int isOccupied = default;
				while (true)
				{
					IL_02f6:
					int num = 5;
					while (true)
					{
						object obj4;
						Item_AssistCardData item_AssistCardData3;
						int num2;
						object obj;
						switch (num)
						{
						case 8:
							obj2.cardData.EquipCostEnergy = ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
							break;
						case 14:
							cAssistStarCfg = (CAssistStarCfg)obj5;
							if (cAssistStarCfg != null)
							{
								num = 8;
								continue;
							}
							break;
						case 4:
						{
							List<CAssistStarCfg> list3 = ((CAssistConf)(cAssistConf)).AssistStarList;
							if (list3 == null)
							{
								list2 = list3;
								num = 9;
							}
							else
							{
								list2 = list3;
								num = 15;
							}
							continue;
						}
						case 5:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0114;
							}
							num = 13;
							continue;
						case 6:
							obj2.cardData.isHave = (byte)(0) != 0;
							obj2.cardData.level = 1;
							obj2.cardData.exp = 0;
							obj2.cardData.star = 1;
							goto IL_02b7;
						case 2:
							obj4 = ((Entity)(scene)).ScenarioComp();
							goto IL_0418;
						case 10:
							item_AssistCardData3 = item_AssistCardData4;
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0442;
						case 3:
							obj4 = null;
							goto IL_0418;
						case 9:
							obj = null;
							goto IL_046e;
						default:
							obj2 = new <>c__DisplayClass21_0();
							obj2.cardData = enumerator.Current;
							num = (((HashSet<int>)(hashSet)).Contains((obj2.cardData.id)) ? 0 : 6);
							continue;
						case 11:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num = 3;
							}
							else
							{
								scene = clientScene;
								num = 2;
							}
							continue;
						}
						case 1:
						{
							scenarioComponent = (ScenarioComponent)obj3;
							Item_AssistCardData item_AssistCardData5 = obj2.cardData;
							if (scenarioComponent != null)
							{
								item_AssistCardData4 = item_AssistCardData5;
								num = 7;
							}
							else
							{
								item_AssistCardData4 = item_AssistCardData5;
								num = 10;
							}
							continue;
						}
						case 7:
							item_AssistCardData3 = item_AssistCardData4;
							num2 = (((ScenarioComponent)(scenarioComponent)).IsAssistCardInCommission((obj2.cardData.id)) ? 1 : 0);
							goto IL_0442;
						case 12:
							item_AssistCardData2.isOccupied = (byte)isOccupied != 0;
							cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((obj2.cardData.id));
							if (cAssistConf != null)
							{
								num = 4;
								continue;
							}
							break;
						case 0:
						{
							Item_AssistCardData item_AssistCardData = dictionary[obj2.cardData.id];
							obj2.cardData.isHave = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							obj2.cardData.level = item_AssistCardData.level;
							obj2.cardData.exp = item_AssistCardData.exp;
							obj2.cardData.star = item_AssistCardData.star;
							obj2.cardData.EquipCostEnergy = item_AssistCardData.EquipCostEnergy;
							goto IL_02b7;
						}
						case 15:
							{
								obj = list2.Find(obj2.<ApplyServerInfo>b__0);
								goto IL_046e;
							}
							IL_0418:
							obj3 = obj4;
							num = 1;
							continue;
							IL_02b7:
							num = 11;
							continue;
							IL_046e:
							obj5 = obj;
							num = 14;
							continue;
							IL_0442:
							isOccupied = num2;
							item_AssistCardData2 = item_AssistCardData3;
							num = 12;
							continue;
						}
						goto IL_02f6;
						continue;
						end_IL_0114:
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
			switch (0)
			{
			}
			((AssistCardPanel)(this)).SetEquipStatus((RepeatedField<int>)(((ZoneAssistCardInfo)(info)).EquipAssistId));
			_skillEnergyTotal = ((ZoneAssistCardInfo)(info)).EneryTotal;
			_skillEnergyPrivilege = ((ZoneAssistCardInfo)(info)).EneryPrivilege;
			skillEnergyUsed = AssistCardHelper.CalcSkillEnergyUsed((ZoneAssistCardInfo)(info));
			((AssistCardPanel)(this)).RefreshSkillNumText();
			AssistCardRedPointHelper.RefreshRedPointPrecise((List<Item_AssistCardData>)(_allDatas));
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsyncAndUpdate>d__22))]
		public unsafe ETTask RequestNetworkAsyncAndUpdate(bool keepScrollPos = false)
		{
			<RequestNetworkAsyncAndUpdate>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.keepScrollPos = keepScrollPos;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void LoadAllCardsFromConfig()
		{
			int num = 1;
			List<CAssistConf> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					_allDatas = new List<Item_AssistCardData>();
					list = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).DataList;
					if (list == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<CAssistConf>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							CAssistConf current = enumerator.Current;
							Item_AssistCardData item = new Item_AssistCardData
							{
								id = ((CAssistConf)(current)).CardId,
								level = (1),
								exp = ExprUtility.Multiply((-1691519837), (0)),
								isHave = ((byte)(0) != 0),
								isOn = ((byte)(0) != 0),
								rarity = (int)((CAssistConf)(current)).Rarity,
								star = (1)
							};
							_allDatas.Add(item);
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
				num = 0;
			}
		}

		private void RefreshDisplay(bool keepScrollPos = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!((Behaviour)(((AssistCardPanelBase)(this)).u_ComPanel_CardLoopVerticalScrollRect)).isActiveAndEnabled)
					{
						num = 1;
						break;
					}
					goto IL_00ae;
				case 8:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ClearSelect((((byte)(0))) != 0);
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).SetDataRefresh((IList<Item_AssistCardData>)(_showDatas));
					((AssistCardPanelBase)(this)).ApplyStateisEmpty((AssistCardPanelBase.EisEmpty)(ExprUtility.Multiply((-1691519837), (0))));
					((AssistCardPanel)(this)).RefreshConfirmBtn();
					return;
				case 3:
					if (_loopScroll == null)
					{
						return;
					}
					if (keepScrollPos)
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 7:
					((AssistCardPanel)(this)).RebuildShowDatas();
					if (((AssistCardPanel)(this)).Mode != (AssistCardPanelMode)(1))
					{
						num = 2;
						break;
					}
					goto IL_0122;
				case 4:
					num = ((_showDatas.Count != 0) ? 5 : 8);
					break;
				case 2:
					_selectedCardIds.Clear();
					((AssistCardPanel)(this)).RefreshSelectedState();
					goto IL_0122;
				case 1:
					_pendingRefreshOnShow = (byte)(1) != 0;
					goto IL_00ae;
				default:
					if ((UnityEngine.Object)(((AssistCardPanelBase)(this)).u_ComIsEmpty) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 5:
					{
						((AssistCardPanelBase)(this)).ApplyStateisEmpty((AssistCardPanelBase.EisEmpty)(1));
						((AssistCardPanel)(this)).RefreshWithFilterAndSort((List<FilterOptions>)(((BindableProperty<List<FilterOptions>>)(_panelFilterData.SelectOptionsBP)).Value), (((BindableProperty<int>)(_panelFilterData.SortBy)).Value), ((keepScrollPos ? ((byte)1) : ((byte)0))) != 0);
						((AssistCardPanel)(this)).RefreshConfirmBtn();
						return;
					}
					IL_00ae:
					num = 7;
					break;
					IL_0122:
					num = 4;
					break;
				}
			}
		}

		private void RebuildShowDatas()
		{
			int num = 2;
			List<int> list = default;
			Item_AssistCardData current2 = default;
			int current = default;
			Item_AssistCardData item_AssistCardData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list = ((AssistCardPanel)(this)).RestrictCardIds;
					if (list != null)
					{
						num = 1;
						break;
					}
					switch (0)
					{
					default:
					{
						List<Item_AssistCardData>.Enumerator enumerator2 = _allDatas.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!current2.isHave)
										{
											break;
										}
										goto IL_01ac;
									default:
										current2 = enumerator2.Current;
										if (((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)(1))
										{
											num = 0;
											continue;
										}
										goto IL_01ac;
									case 1:
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										{
											_showDatas.Add(current2);
											break;
										}
										IL_01ac:
										num = 3;
										continue;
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				default:
					_showDatas.Clear();
					if (_allDatas == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									item_AssistCardData = ((AssistCardPanel)(this)).FindCardData((current));
									num = ((item_AssistCardData != null) ? 3 : 1);
									continue;
								case 3:
									_showDatas.Add(item_AssistCardData);
									break;
								case 1:
									Log.Error((string)(ZString.Concat((string)("AssistCardPanel 白名单里的协议卡在配置表中不存在 id="), (current))));
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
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
		}

		public static Item_AssistCardData GetCultivateAssistCardInfo(ZoneAssistCardCardInfo cardInfo)
		{
			return new Item_AssistCardData
			{
				id = ((ZoneAssistCardCardInfo)(cardInfo)).Id,
				level = ((ZoneAssistCardCardInfo)(cardInfo)).Level,
				exp = ((ZoneAssistCardCardInfo)(cardInfo)).Exp,
				star = ((ZoneAssistCardCardInfo)(cardInfo)).Star,
				isHave = ((byte)(1) != 0)
			};
		}

		private void SetEquipStatus(RepeatedField<int> equipAssistIds)
		{
			int num;
			if (equipAssistIds != null)
			{
				num = 1;
				goto IL_0008;
			}
			HashSet<int> hashSet = new HashSet<int>();
			goto IL_0034;
			IL_0034:
			HashSet<int> hashSet2 = hashSet;
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				HashSet<int> hashSet3 = hashSet2;
				List<Item_AssistCardData>.Enumerator enumerator = _allDatas.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0093:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0055;
								}
								num = 1;
								continue;
							}
							Item_AssistCardData current = enumerator.Current;
							current.isOn = ((HashSet<int>)(hashSet3)).Contains((current.id));
							goto IL_0093;
							continue;
							end_IL_0055:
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
				switch (0)
				{
				}
				((AssistCardPanel)(this)).PruneSelectedCardIds();
				((AssistCardPanel)(this)).RefreshSelectedState();
				return;
			}
			}
			hashSet = new HashSet<int>(equipAssistIds);
			goto IL_0034;
		}

		private void PruneSelectedCardIds()
		{
			int num = 3;
			int num2 = default;
			Item_AssistCardData item_AssistCardData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					continue;
				default:
					if (_allDatas == null)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					_selectedCardIds.RemoveAt(num2);
					break;
				case 7:
					num2 -= 1;
					goto IL_00e4;
				case 1:
					num2 = _selectedCardIds.Count - (1);
					goto IL_00e4;
				case 4:
					if (item_AssistCardData.isHave)
					{
						num = 2;
						continue;
					}
					goto IL_00ef;
				case 2:
					if (!item_AssistCardData.isOccupied)
					{
						break;
					}
					goto IL_00ef;
				case 6:
					{
						item_AssistCardData = ((AssistCardPanel)(this)).FindCardData((_selectedCardIds[num2]));
						if (item_AssistCardData != null)
						{
							num = 4;
							continue;
						}
						goto IL_00ef;
					}
					IL_00ef:
					num = 5;
					continue;
					IL_00e4:
					num = 0;
					continue;
				}
				num = 7;
			}
		}

		private Item_AssistCardData FindCardData(int cardId)
		{
			int num = 0;
			Item_AssistCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_allDatas == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<Item_AssistCardData>.Enumerator enumerator = _allDatas.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0065:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 0;
									continue;
								case 2:
									return current;
								}
								current = enumerator.Current;
								if (current.id == cardId)
								{
									num = 2;
									continue;
								}
								goto IL_0065;
								continue;
								end_IL_0046:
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
					return null;
				}
				}
				num = 1;
			}
		}

		private void RefreshSelectedState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_allDatas == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<Item_AssistCardData>.Enumerator enumerator = _allDatas.GetEnumerator();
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
							Item_AssistCardData current = enumerator.Current;
							current.isSelected = _selectedCardIds.Contains(current.id);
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
				num = 1;
			}
		}

		protected override void Initialize()
		{
			int num = 1;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnCardRedPointChanged;
					int[] array = new int[2];
					array[0] = 55;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = ExprUtility.Xor((-246486711), (-246486657));
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					return;
				}
				}
				_loopScroll = new YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>(((AssistCardPanelBase)(this)).u_ComPanel_CardLoopVerticalScrollRect, ItemRenderer);
				((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>.OnClickItemEvent)(new YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>.OnClickItemEvent(ItemClick)));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickBtnBig)));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30008));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1)).SetBtnAction((UnityAction)(new UnityAction(OnClickBtnSkill)));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1)).SetBtnAudio((30014));
				FilterOptions filterOptions = new FilterOptions
				{
					id = 2,
					name = "已拥有"
				};
				FilterOptions item = new FilterOptions
				{
					id = ExprUtility.Multiply((-1691519837), (0)),
					name = "稀有度"
				};
				FilterOptions item2 = new FilterOptions
				{
					id = (1),
					name = "等级"
				};
				((BindableProperty<bool>)(filterOptions.isSelect)).Value = (((byte)(1))) != 0;
				List<FilterOptions> defaultValue = new List<FilterOptions> { filterOptions, item, item2 };
				_panelFilterData.FilterOptionsBP = (BindableProperty<List<FilterOptions>>)(new BindableProperty<List<FilterOptions>>(defaultValue));
				_panelFilterData.MaxSelectCount = 1;
				_panelFilterData.MinSelectCount = 1;
				((Panel_Filter)(((AssistCardPanelBase)(this)).u_UIPanel_Filter)).Init((Panel_FilterData)(_panelFilterData));
				((BindableProperty<int>)(_panelFilterData.SortBy)).Register((Action<int>)(new Action<int>(OnSortByChange)));
				((BindableProperty<List<FilterOptions>>)(_panelFilterData.SelectOptionsBP)).RegisterWithInitValue((Action<List<FilterOptions>>)(new Action<List<FilterOptions>>(OnFilterOptionsChange)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AssistCardChange>)(new Action<Evt_AssistCardChange>(OnAssistCardLevelUp)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				RedPointComponent redPointComponent3 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent3 == null)
				{
					redPointComponent2 = redPointComponent3;
					num = 2;
				}
				else
				{
					redPointComponent2 = redPointComponent3;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__32))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__33))]
		public unsafe ETTask<bool> OnOpen(AssistCardPanelOpenArgs args)
		{
			<OnOpen>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyOpenArgs(AssistCardPanelOpenArgs args)
		{
			int num = 1;
			AssistCardPanelOpenArgs openArgs = default;
			AssistCardPanel assistCardPanel = default;
			while (true)
			{
				AssistCardPanel assistCardPanel2;
				AssistCardPanelOpenArgs assistCardPanelOpenArgs;
				switch (num)
				{
				default:
					assistCardPanel2 = this;
					assistCardPanelOpenArgs = args;
					if (assistCardPanelOpenArgs == null)
					{
						openArgs = assistCardPanelOpenArgs;
						assistCardPanel = assistCardPanel2;
						num = 0;
						break;
					}
					goto IL_003d;
				case 0:
					assistCardPanel2 = assistCardPanel;
					assistCardPanelOpenArgs = DefaultOpenArgs;
					goto IL_003d;
				case 2:
					{
						assistCardPanel._openArgs = openArgs;
						((AssistCardPanel)(this)).InitializeByMode();
						((AssistCardPanel)(this)).RefreshTopBarByArgs();
						((AssistCardPanel)(this)).RefreshCommissionTips();
						((AssistCardPanel)(this)).SeedSelectedCards((List<Item_AssistCardData>)(_openArgs.SelectedCards));
						((AssistCardPanel)(this)).RefreshDisplay((((byte)(0))) != 0);
						((ETTask)(((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
						return;
					}
					IL_003d:
					openArgs = assistCardPanelOpenArgs;
					assistCardPanel = assistCardPanel2;
					num = 2;
					break;
				}
			}
		}

		private void SeedSelectedCards(List<Item_AssistCardData> selectedCards)
		{
			int num = 0;
			Item_AssistCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_selectedCardIds.Clear();
					if (selectedCards != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					List<Item_AssistCardData>.Enumerator enumerator = selectedCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_006c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (_selectedCardIds.Count >= 2)
									{
										goto end_IL_0048;
									}
									num = 0;
									continue;
								case 2:
									if (!_selectedCardIds.Contains(current.id))
									{
										num = 4;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_0048;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									_selectedCardIds.Add(current.id);
									break;
								}
								goto IL_006c;
								continue;
								end_IL_0048:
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
				}
				break;
				IL_0016:
				num = 1;
			}
			switch (0)
			{
			}
			((AssistCardPanel)(this)).PruneSelectedCardIds();
			((AssistCardPanel)(this)).RefreshSelectedState();
		}

		private void InitializeByMode()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeMaxClickCount((2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeRepetitionCancel((((byte)(1))) != 0);
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeAutoCancelLast((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((AssistCardPanelBase)(this)).u_ComPanel_BtmBarRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((RectOffset)(((LayoutGroup)(((AssistCardPanelBase)(this)).u_ComContentGridLayoutGroup)).padding)).bottom = (160);
					goto IL_010f;
				default:
					switch (((AssistCardPanel)(this)).Mode)
					{
					case AssistCardPanelMode.Selection:
						num = 1;
						goto end_IL_0007;
					case AssistCardPanelMode.Browse:
					case AssistCardPanelMode.ReadOnly:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_010f;
				case 3:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeMaxClickCount((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeRepetitionCancel((((byte)(1))) != 0);
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ChangeAutoCancelLast((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((AssistCardPanelBase)(this)).u_ComPanel_BtmBarRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((RectOffset)(((LayoutGroup)(((AssistCardPanelBase)(this)).u_ComContentGridLayoutGroup)).padding)).bottom = (0);
					goto IL_010f;
				case 2:
					{
						((AssistCardPanel)(this)).RefreshConfirmBtn();
						return;
					}
					IL_010f:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void RefreshTopBarByArgs()
		{
			int num = 2;
			Panel_Filter panel_Filter = default;
			Btn_Common_Big btn_Common_Big = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return;
				case 4:
					((UIBase)(panel_Filter)).SetActive((((((AssistCardPanel)(this)).RestrictCardIds == null) ? ((byte)1) : ((byte)0))) != 0);
					goto case 0;
				default:
				{
					Panel_Filter panel_Filter2 = ((AssistCardPanelBase)(this)).u_UIPanel_Filter;
					if (panel_Filter2 == null)
					{
						panel_Filter = panel_Filter2;
						num = 0;
					}
					else
					{
						panel_Filter = panel_Filter2;
						num = 4;
					}
					break;
				}
				case 3:
				{
					Btn_Common_Big btn_Common_Big2 = ((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1;
					if (btn_Common_Big2 == null)
					{
						btn_Common_Big = btn_Common_Big2;
						num = 5;
					}
					else
					{
						btn_Common_Big = btn_Common_Big2;
						num = 1;
					}
					break;
				}
				case 0:
					num = 3;
					break;
				case 1:
					((UIBase)(btn_Common_Big)).SetActive((((((((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			Scene scene = default;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					RedPointComponent redPointComponent3 = ((Entity)(scene)).RedPointComp();
					if (redPointComponent3 == null)
					{
						redPointComponent2 = redPointComponent3;
						num = 3;
					}
					else
					{
						redPointComponent2 = redPointComponent3;
						num = 1;
					}
					continue;
				}
				case 4:
					return;
				case 3:
					return;
				case 1:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnCardRedPointChanged;
					int[] array = new int[2];
					array[0] = 55;
					array[1] = 54;
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					return;
				}
				}
				((AssistCardPanel)(this)).RefreshSkillNumText();
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 4;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			int num = 5;
			YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_pendingRefreshOnShow = (byte)(0) != 0;
					((AssistCardPanel)(this)).RefreshDisplay((((byte)(1))) != 0);
					goto case 1;
				case 0:
				{
					YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect> loopScroll = _loopScroll;
					if (loopScroll == null)
					{
						yIUILoopScroll = loopScroll;
						num = 1;
					}
					else
					{
						yIUILoopScroll = loopScroll;
						num = 3;
					}
					break;
				}
				case 3:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(yIUILoopScroll)).RefreshCells();
					goto case 1;
				default:
					((BasePanel)(this)).OnOpenTweenStart();
					num = ((!_pendingRefreshOnShow) ? 0 : 4);
					break;
				case 1:
					num = 2;
					break;
				case 2:
					_facePopTriggeredOnEnter = DungeonNewbieGuide.TryTriggerOnAssistCardEnter((Func<bool>)(new Func<bool>(IsOpenedFromDungeonPrep)));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30048), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}

		private void RefreshCommissionTips()
		{
			CultivationViewUtil.RefreshMatchCommissionTips((RectTransform)(((AssistCardPanelBase)(this)).u_ComCommissionTipsRectTransform));
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 1;
			Scene scene = default;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 2:
					return;
				case 3:
				{
					RedPointComponent redPointComponent2 = ((Entity)(scene)).RedPointComp();
					if (redPointComponent2 == null)
					{
						redPointComponent = redPointComponent2;
						num = 4;
					}
					else
					{
						redPointComponent = redPointComponent2;
						num = 0;
					}
					continue;
				}
				case 0:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnCardRedPointChanged)));
					return;
				}
				((BindableProperty<List<FilterOptions>>)(_panelFilterData.SelectOptionsBP)).UnRegister((Action<List<FilterOptions>>)(new Action<List<FilterOptions>>(OnFilterOptionsChange)));
				((BindableProperty<int>)(_panelFilterData.SortBy)).UnRegister((Action<int>)(new Action<int>(OnSortByChange)));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickBtnBig)));
				((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickBtnSkill)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AssistCardChange>)(new Action<Evt_AssistCardChange>(OnAssistCardLevelUp)));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		private void OnCardRedPointChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_showDatas.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					_pendingRefreshOnShow = (byte)(1) != 0;
					return;
				case 4:
					num = ((!((Behaviour)(((AssistCardPanelBase)(this)).u_ComPanel_CardLoopVerticalScrollRect)).isActiveAndEnabled) ? 1 : 2);
					break;
				default:
					if (_loopScroll == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).RefreshCells();
					return;
				}
			}
		}

		private void OnAssistCardLevelUp(Evt_AssistCardChange evt)
		{
						goto __obf_state_1080_default;
			__obf_state_1080_default:
				if (evt.Info != null)
				{
					goto __obf_state_1080_1;
				}
				goto IL_00b4;
			__obf_state_1080_2:
				if (((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(evt.Info)).CardList)).Count > 0)
				{
					goto __obf_state_1080_0;
				}
				goto IL_00b4;
			__obf_state_1080_1:
				if (((ZoneAssistCardInfo)(evt.Info)).CardList != null)
				{
					goto __obf_state_1080_2;
				}
				goto IL_00b4;
			__obf_state_1080_0:
				((AssistCardPanel)(this)).ApplyServerInfo((ZoneAssistCardInfo)(evt.Info));
				((AssistCardPanel)(this)).RefreshDisplay((((byte)(1))) != 0);
				return;
			__obf_state_1080_3:
				{
					((ETTask)(((AssistCardPanel)(this)).RequestNetworkAsyncAndUpdate((((byte)(1))) != 0))).Coroutine();
					return;
				}
			IL_00b4:
				goto __obf_state_1080_3;


		}

		protected override void OnOpenTweenEnd()
		{
			int num = 2;
			YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 4;
					break;
				case 4:
					if (_facePopTriggeredOnEnter)
					{
						return;
					}
					num = 1;
					break;
				default:
					((BasePanel)(this)).OnOpenTweenEnd();
					if (((AssistCardPanel)(this)).Mode == AssistCardPanelMode.Browse)
					{
						num = 0;
						break;
					}
					goto case 5;
				case 0:
				{
					AssistCardRedPointHelper.ConsumeServerNewMarks();
					YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect> loopScroll = _loopScroll;
					if (loopScroll == null)
					{
						yIUILoopScroll = loopScroll;
						num = 5;
					}
					else
					{
						yIUILoopScroll = loopScroll;
						num = 3;
					}
					break;
				}
				case 3:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(yIUILoopScroll)).RefreshCells();
					goto case 5;
				case 1:
					DungeonNewbieGuide.TryTriggerOnAssistCardOpened((Func<bool>)(new Func<bool>(IsOpenedFromDungeonPrep)));
					return;
				}
			}
		}

		private bool IsOpenedFromDungeonPrep()
		{
						goto __obf_state_1081_default;
			__obf_state_1081_0:
				if (((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)(1))
				{
					goto __obf_state_1081_4;
				}
				goto IL_0022;
			__obf_state_1081_3:
				return ((GameObject)(OwnerGameObject)).activeInHierarchy;
			__obf_state_1081_default:
				if (_openArgs != null)
				{
					goto __obf_state_1081_0;
				}
				goto IL_0022;
			__obf_state_1081_4:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1081_3;
				}
				goto IL_0022;
			__obf_state_1081_2:
				{
					return (byte)(0) != 0;
				}
			IL_0022:
				goto __obf_state_1081_2;


		}

		private void OnClickBtnBig()
		{
			int num = 0;
			Item_AssistCardData item_AssistCardData = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((AssistCardPanel)(this)).Mode != (AssistCardPanelMode)(1))
					{
						return;
					}
					break;
				case 1:
				{
					AssistCardPanel.FireGuideComplete((string)("AssistCard_confirmBtn_click"));
					List<Item_AssistCardData> list = new List<Item_AssistCardData>(_selectedCardIds.Count);
					List<int>.Enumerator enumerator = _selectedCardIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a3:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									list.Add(item_AssistCardData);
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007a;
									}
									num = 0;
									continue;
								default:
								{
									int current = enumerator.Current;
									item_AssistCardData = ((AssistCardPanel)(this)).FindCardData((current));
									if (item_AssistCardData != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								}
								goto IL_00a3;
								continue;
								end_IL_007a:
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
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							num = ((_openArgs.OnComplete == null) ? 1 : 2);
							break;
						case 2:
						{
							Action<List<Item_AssistCardData>> onComplete = _openArgs.OnComplete;
							_openArgs.OnComplete = null;
							onComplete(list);
							((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							return;
						}
						case 1:
							((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							return;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void OnFilterOptionsChange(List<FilterOptions> filterOptions)
		{
			((AssistCardPanel)(this)).RefreshWithFilterAndSort((List<FilterOptions>)(filterOptions), (((BindableProperty<int>)(_panelFilterData.SortBy)).Value), (((byte)(0))) != 0);
		}

		private void OnSortByChange(int sortBy)
		{
			((AssistCardPanel)(this)).RefreshWithFilterAndSort((List<FilterOptions>)(((BindableProperty<List<FilterOptions>>)(_panelFilterData.SelectOptionsBP)).Value), (sortBy), (((byte)(0))) != 0);
		}

		private void ItemClick(int index, Item_AssistCardData data, Item_AssistCardSelect item, bool select)
		{
			if (data == null)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AssistCardPanel)(this)).HandleBrowseModeClick((Item_AssistCardData)(data), (Item_AssistCardSelect)(item), ((select ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 0:
					((AssistCardPanel)(this)).HandleSelectionModeClick((index), (Item_AssistCardData)(data), (Item_AssistCardSelect)(item), ((select ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				switch (((AssistCardPanel)(this)).Mode)
				{
				default:
					return;
				case AssistCardPanelMode.Browse:
				case AssistCardPanelMode.ReadOnly:
					num = 1;
					break;
				case AssistCardPanelMode.Selection:
					num = 0;
					break;
				}
			}
		}

		private void HandleBrowseModeClick(Item_AssistCardData data, Item_AssistCardSelect item, bool select)
		{
						goto __obf_state_1082_default;
			__obf_state_1082_2:
				((AssistCardPanel)(this)).OnClickItemDetail((Item_AssistCardData)(data));
				return;
			__obf_state_1082_0:
				((Item_AssistCardSelect)(item)).Select((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0028;
			__obf_state_1082_default:
				{
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ClearSelect((((byte)(0))) != 0);
					data.isSelected = (byte)(0) != 0;
					if (item != null)
					{
						goto __obf_state_1082_0;
					}
					goto IL_0028;
				}
			IL_0028:
				if (select)
				{
					goto __obf_state_1082_2;
				}
				return;


		}

		private void HandleSelectionModeClick(int index, Item_AssistCardData data, Item_AssistCardSelect item, bool select)
		{
			int num = 1;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).RemoveSelectIndexRefresh((index));
					goto IL_013a;
				case 4:
					if (data.isOccupied)
					{
						goto IL_020f;
					}
					num = (select ? 10 : 0);
					break;
				case 12:
					((AssistCardPanel)(this)).RefreshConfirmBtn();
					return;
				default:
					if (data.isHave)
					{
						num = 4;
						break;
					}
					goto IL_020f;
				case 9:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30040), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					_selectedCardIds.Add(data.id);
					data.isSelected = (byte)(1) != 0;
					if (item != null)
					{
						num = 6;
						break;
					}
					goto IL_00af;
				case 5:
					obj2 = (data.isHave ? "该协议正在委托中" : "未拥有该协议");
					num = 11;
					break;
				case 3:
					data.isSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (item != null)
					{
						num = 8;
						break;
					}
					goto IL_01a8;
				case 8:
					((Item_AssistCardSelect)(item)).Select((((byte)(0))) != 0);
					goto IL_01a8;
				case 0:
					if (_selectedCardIds.Remove(data.id))
					{
						num = 3;
						break;
					}
					return;
				case 10:
					if (_selectedCardIds.Contains(data.id))
					{
						return;
					}
					num = 9;
					break;
				case 6:
					((Item_AssistCardSelect)(item)).Select((((byte)(1))) != 0);
					goto IL_00af;
				case 11:
				{
					object obj = obj2;
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((425246120));
					UIHelper.ShowTips((string)(obj), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					{
						((AssistCardPanel)(this)).RefreshConfirmBtn();
						AssistCardPanel.FireGuideComplete((string)("AssistCardInSelectList" + ExprUtility.Add((index), (ExprUtility.Xor((-2097817526), (-2097817525))))));
						return;
					}
					IL_00af:
					num = 7;
					break;
					IL_01a8:
					num = 12;
					break;
					IL_020f:
					if (select)
					{
						num = 2;
						break;
					}
					goto IL_013a;
					IL_013a:
					num = 5;
					break;
				}
			}
		}

		private void RefreshConfirmBtn()
		{
						goto __obf_state_1083_default;
			__obf_state_1083_0:
				if (((AssistCardPanel)(this)).Mode != (AssistCardPanelMode)(1))
				{
					return;
				}
				goto __obf_state_1083_1;
			__obf_state_1083_default:
				if (((AssistCardPanelBase)(this)).u_UIBtn_Common_Big != null)
				{
					goto __obf_state_1083_0;
				}
				return;
			__obf_state_1083_1:
				{
					int count = _selectedCardIds.Count;
					((Btn_Common_BigBase)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(1));
					((TMP_Text)(((Btn_Common_BigBase)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big)).u_ComTxt_NumberTextMeshProUGUI)).text = (string)(ZString.Concat((count), (string)("/"), (2)));
					return;
				}


		}

		private void OnClickItemDetail(Item_AssistCardData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (DungeonNewbieGuide.IsProtocolPickRunning ? 2 : 0);
					break;
				case 2:
				{
					string text = Lang.GetText((1433019), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((-878457731), (-568521742))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardDetailPanel, AssistCardDetailOpenArgs>((AssistCardDetailOpenArgs)(new AssistCardDetailOpenArgs
					{
						Card = data,
						ReadOnly = (((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)2)
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private void OnClickBtnSkill()
		{
			int num = 0;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					scenarioComponent = (ScenarioComponent)obj2;
					if (scenarioComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_00b9;
				case 2:
				{
					string text = Lang.GetText((300755), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((361519500));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_0106;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				case 3:
					obj = null;
					goto IL_0106;
				case 1:
					if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
					{
						num = 2;
						break;
					}
					goto IL_00b9;
				case 5:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<RubbingAssistPanel>((EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00b9:
					num = 5;
					break;
					IL_0106:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private void OnClickBtnMid()
		{
		}

		private void RefreshSkillNumText()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1 == null)
					{
						return;
					}
					break;
				case 1:
					((Btn_Common_Big)(((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1)).SetBtnNumber((string)(AssistCardHelper.FormatSkillCapacityText((skillEnergyUsed), (_skillEnergyTotal), (_skillEnergyPrivilege))));
					return;
				}
				num = 1;
			}
		}

		private void RefreshWithFilterAndSort(List<FilterOptions> filterOptions, int sortBy, bool keepScrollPos = false)
		{
			int num = 0;
			List<AssistCardFilterType> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (filterOptions.Count != 0)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					if (_showDatas.Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					list = new List<AssistCardFilterType>();
					if (filterOptions != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					if (_loopScroll != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					List<FilterOptions>.Enumerator enumerator = filterOptions.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ce:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0091;
									}
									num = 1;
									continue;
								}
								FilterOptions current = enumerator.Current;
								list.Add((AssistCardFilterType)current.id);
								goto IL_00ce;
								continue;
								end_IL_0091:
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
					num = 0;
					while (true)
					{
						List<int> list2;
						switch (num)
						{
						default:
							if (list.Count > 0)
							{
								num = 1;
								break;
							}
							goto IL_0163;
						case 3:
							((AssistCardPanel)(this)).SortByTypes((List<AssistCardFilterType>)(list), (List<Item_AssistCardData>)(_showDatas), (sortBy));
							goto IL_0163;
						case 1:
							if (((AssistCardPanel)(this)).RestrictCardIds == null)
							{
								num = 3;
								break;
							}
							goto IL_0163;
						case 2:
							{
								((AssistCardPanel)(this)).RefreshSelectedState();
								((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).ClearSelect((((byte)(0))) != 0);
								list2 = new List<int>(_selectedCardIds.Count);
								List<int>.Enumerator enumerator2 = _selectedCardIds.GetEnumerator();
								try
								{
									while (true)
									{
										IL_023b:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 1:
												list2.Add(num2);
												break;
											default:
											{
												int cardId = enumerator2.Current;
												num2 = _showDatas.FindIndex((Item_AssistCardData x) => x.id == cardId);
												if (num2 >= 0)
												{
													num = 1;
													continue;
												}
												break;
											}
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_01d1;
											}
											goto IL_023b;
											continue;
											end_IL_01d1:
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
								if (keepScrollPos)
								{
									num = 2;
									goto IL_0294;
								}
								goto IL_02a9;
							}
							IL_02a9:
							num = 0;
							goto IL_0294;
							IL_0294:
							while (true)
							{
								switch (num)
								{
								case 1:
									((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).SetDefaultSelectItems((List<int>)(list2));
									((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).UpdateDataOnly((IList<Item_AssistCardData>)(_showDatas));
									((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).RefreshCells();
									return;
								case 0:
									((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).SetDataRefresh((IList<Item_AssistCardData>)(_showDatas), (List<int>)(list2));
									return;
								}
								if (((YIUILoopScroll<Item_AssistCardData, Item_AssistCardSelect>)(_loopScroll)).TotalCount != _showDatas.Count)
								{
									break;
								}
								num = 1;
							}
							goto IL_02a9;
							IL_0163:
							num = 2;
							break;
						}
					}
				}
				}
			}
		}

		private void SortByTypes(List<AssistCardFilterType> sortTypes, List<Item_AssistCardData> dataList, int sortBy)
		{
			int num = 3;
			<>c__DisplayClass60_0 obj = default;
			<>c__DisplayClass60_0 obj4 = default;
			<>c__DisplayClass60_0 obj7 = default;
			int num2 = default;
			<>c__DisplayClass60_0 obj5 = default;
			int pinSelected = default;
			<>c__DisplayClass60_0 obj2 = default;
			int sign = default;
			while (true)
			{
				<>c__DisplayClass60_0 obj8;
				int num4;
				<>c__DisplayClass60_0 obj6;
				int num3;
				<>c__DisplayClass60_0 obj3;
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass60_0();
					obj.sortTypes = sortTypes;
					bool flag = obj.sortTypes.Contains((AssistCardFilterType)2);
					bool flag2 = obj.sortTypes.Contains((AssistCardFilterType)(0));
					bool flag3 = obj.sortTypes.Contains((AssistCardFilterType)ExprUtility.Xor((-2097817526), (-2097817525)));
					if (!flag)
					{
						if (flag2)
						{
							num = 5;
							break;
						}
						if (flag3)
						{
							num = 8;
							break;
						}
						goto IL_02a2;
					}
					num = 4;
					break;
				}
				case 6:
					obj8 = obj4;
					num4 = 0;
					goto IL_0342;
				case 0:
					obj6 = obj7;
					num3 = 1;
					goto IL_02fa;
				case 15:
					if (num2 >= _selectedCardIds.Count)
					{
						goto IL_00f0;
					}
					num = 11;
					break;
				case 16:
					obj3 = obj4;
					if (((AssistCardPanel)(this)).RestrictCardIds == null)
					{
						obj4 = obj3;
						num = 13;
						break;
					}
					goto IL_0334;
				case 11:
					obj.selectedRank[_selectedCardIds[num2]] = num2;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0157;
				case 2:
				{
					<>c__DisplayClass60_0 obj9 = obj;
					if (sortBy != (1))
					{
						obj7 = obj9;
						num = 9;
					}
					else
					{
						obj7 = obj9;
						num = 0;
					}
					break;
				}
				case 13:
					obj3 = obj4;
					if (_selectedCardIds.Count > 0)
					{
						obj4 = obj3;
						num = 10;
						break;
					}
					goto IL_0334;
				case 9:
					obj6 = obj7;
					num3 = -1;
					goto IL_02fa;
				case 10:
					obj8 = obj4;
					num4 = (((DungeonNewbieGuide.IsProtocolPickGuidePending() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0342;
				case 1:
					obj5.pinSelected = (byte)pinSelected != 0;
					obj.selectedRank = new Dictionary<int, int>();
					if (obj.pinSelected)
					{
						num = 7;
						break;
					}
					goto IL_00f0;
				case 8:
					obj.sortTypes.Add((AssistCardFilterType)2);
					obj.sortTypes.Add((AssistCardFilterType)(0));
					goto IL_02a2;
				case 4:
					obj.sortTypes.Add((AssistCardFilterType)(0));
					obj.sortTypes.Add((AssistCardFilterType)(1));
					goto IL_02a2;
				case 7:
					num2 = 0;
					goto IL_0157;
				case 5:
					obj.sortTypes.Add((AssistCardFilterType)2);
					obj.sortTypes.Add((AssistCardFilterType)(1));
					goto IL_02a2;
				case 12:
					obj2.sign = sign;
					obj3 = obj;
					if (((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)(1))
					{
						obj4 = obj3;
						num = 16;
						break;
					}
					goto IL_0334;
				case 14:
					{
						dataList.Sort(obj.<SortByTypes>b__0);
						return;
					}
					IL_02a2:
					num = 2;
					break;
					IL_02fa:
					sign = num3;
					obj2 = obj6;
					num = 12;
					break;
					IL_0342:
					pinSelected = num4;
					obj5 = obj8;
					num = 1;
					break;
					IL_0157:
					num = 15;
					break;
					IL_0334:
					obj4 = obj3;
					num = 6;
					break;
					IL_00f0:
					num = 14;
					break;
				}
			}
		}

		private static int CompareIsHave(Item_AssistCardData a, Item_AssistCardData b)
		{
			int num = 1;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 3:
					num4 = 1;
					goto IL_00a8;
				case 0:
					num6 = 0;
					goto IL_00b4;
				default:
					num = ((!a.isHave) ? 6 : 3);
					break;
				case 5:
					num6 = 1;
					goto IL_00b4;
				case 4:
					num3 = num5;
					num = (b.isHave ? 5 : 0);
					break;
				case 6:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a8;
				case 2:
					{
						int value = num2;
						return num3.CompareTo(value);
					}
					IL_00b4:
					num2 = num6;
					num = 2;
					break;
					IL_00a8:
					num5 = num4;
					num = 4;
					break;
				}
			}
		}

		public void ItemRenderer(int index, Item_AssistCardData data, Item_AssistCardSelect item, bool select)
		{
			int num = 7;
			Item_AssistCardSelect item_AssistCardSelect2 = default;
			Item_AssistCardData item_AssistCardData2 = default;
			Item_AssistCardSelect item_AssistCardSelect7 = default;
			int num10 = default;
			int num6 = default;
			Item_AssistCardSelect item_AssistCardSelect5 = default;
			Item_AssistCardData item_AssistCardData = default;
			int isSelected = default;
			Item_AssistCardSelect item_AssistCardSelect = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Item_AssistCardSelect item_AssistCardSelect3;
				int num4;
				Item_AssistCardData item_AssistCardData3;
				int num8;
				Item_AssistCardSelect item_AssistCardSelect4;
				int num5;
				int num7;
				switch (num)
				{
				case 1:
					item_AssistCardSelect3 = item_AssistCardSelect2;
					num4 = (AssistCardRedPointHelper.IsCardNew((data.id)) ? 1 : 0);
					goto IL_0187;
				case 5:
					item_AssistCardSelect3 = item_AssistCardSelect2;
					num4 = 0;
					goto IL_0187;
				default:
					((Item_AssistCardSelect)(item)).SetDetailCallback((Action<Item_AssistCardData>)(new Action<Item_AssistCardData>(OnClickItemDetail)));
					((Item_AssistCardSelect)(item)).SetDetailAudio((30013));
					((Item_AssistCardSelect)(item)).SetGuideIndex((index + (1)));
					if (((AssistCardPanel)(this)).Mode == (AssistCardPanelMode)(1))
					{
						item_AssistCardData2 = data;
						num = 0;
					}
					else
					{
						item_AssistCardData2 = data;
						num = 8;
					}
					break;
				case 4:
				{
					Item_AssistCardSelect item_AssistCardSelect6 = item_AssistCardSelect7;
					int num9 = num10;
					if (data.isHave)
					{
						num6 = num9;
						item_AssistCardSelect5 = item_AssistCardSelect6;
						num = 2;
					}
					else
					{
						num6 = num9;
						item_AssistCardSelect5 = item_AssistCardSelect6;
						num = 6;
					}
					break;
				}
				case 8:
					item_AssistCardData3 = item_AssistCardData2;
					num8 = 0;
					goto IL_0160;
				case 0:
					item_AssistCardData3 = item_AssistCardData2;
					num8 = (_selectedCardIds.Contains(data.id) ? 1 : 0);
					goto IL_0160;
				case 6:
					item_AssistCardSelect4 = item_AssistCardSelect5;
					num5 = num6;
					num7 = 0;
					goto IL_01b4;
				case 2:
					item_AssistCardSelect4 = item_AssistCardSelect5;
					num5 = num6;
					num7 = (AssistCardRedPointHelper.IsStarUpRed((data.id)) ? 1 : 0);
					goto IL_01b4;
				case 9:
					item_AssistCardData.isSelected = (byte)isSelected != 0;
					((Item_AssistCardSelect)(item)).UpdateData((Item_AssistCardData)(data));
					if (data.isHave)
					{
						item_AssistCardSelect2 = item;
						num = 1;
					}
					else
					{
						item_AssistCardSelect2 = item;
						num = 5;
					}
					break;
				case 3:
					{
						((Item_AssistCardSelect)(item_AssistCardSelect)).SetBadge((((byte)num2)) != 0, (((byte)num3)) != 0);
						((Item_AssistCardSelect)(item)).SetZoomOutVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_01b4:
					num3 = num7;
					num2 = num5;
					item_AssistCardSelect = item_AssistCardSelect4;
					num = 3;
					break;
					IL_0160:
					isSelected = num8;
					item_AssistCardData = item_AssistCardData3;
					num = 9;
					break;
					IL_0187:
					num10 = num4;
					item_AssistCardSelect7 = item_AssistCardSelect3;
					num = 4;
					break;
				}
			}
		}
	}
}
