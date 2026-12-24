namespace VGame.YIUI.AssistCardStarUpgrade
{
	public sealed class AssistCardLvUpgradeView : AssistCardLvUpgradeViewBase, IYIUIOpen<Item_AssistCardData>, IYIUIOpen
	{
		public class ExpStock
		{
			public int Value;

			public int AvailableCount;

			public ExpStock(int value, int count)
			{
				Value = value;
				AvailableCount = count;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAdditionalEffectsAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardLvUpgradeView <>4__this;

			private RectTransform <slot>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardLvUpgradeView assistCardLvUpgradeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							assistCardLvUpgradeView._effectsShowPending = (byte)(0) != 0;
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_CardEffect>)(assistCardLvUpgradeView._additionalEffectItems), (RectTransform)(<slot>5__2), (UIAnimationAdapter.UIAnimEvent)(0));
							goto IL_00f6;
						default:
							<slot>5__2 = ((AssistCardLvUpgradeViewBase)(assistCardLvUpgradeView)).u_ComAdditional_ListYIUIMatchUIElementSlot_1.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_CardEffectData>)(assistCardLvUpgradeView.item_CardEffectDatas), (PooledUIElementCollection<Item_CardEffect>)(assistCardLvUpgradeView._additionalEffectItems), (Action<Item_CardEffectData, Item_CardEffect, int>)(new Action<Item_CardEffectData, Item_CardEffect, int>(assistCardLvUpgradeView.SetAdditionalEffectData)), (RectTransform)(<slot>5__2), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0146;
						case 1:
							if (assistCardLvUpgradeView._effectsShowPending)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f6;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 6:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((AssistCardLvUpgradeView)(assistCardLvUpgradeView)).UpdateShadowVisible((Vector2.zero));
								break;
							}
							IL_0146:
							num2 = 6;
							continue;
							IL_00f6:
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
					<slot>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<slot>5__2 = null;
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardLvUpgradeView <>4__this;

			public Item_AssistCardData cardData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardLvUpgradeView assistCardLvUpgradeView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 2);
					AssistCardLvUpgradeView assistCardLvUpgradeView4 = default;
					ETTask eTTask = default;
					AssistCardLvUpgradeView assistCardLvUpgradeView2 = default;
					object cardConfig = default;
					while (true)
					{
						AssistCardLvUpgradeView assistCardLvUpgradeView3;
						object obj;
						switch (num2)
						{
						case 3:
							assistCardLvUpgradeView3 = assistCardLvUpgradeView4;
							obj = AssistCardCfgHelper.GetAssistConf((cardData.id));
							goto IL_01f1;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							assistCardLvUpgradeView3 = assistCardLvUpgradeView4;
							obj = null;
							goto IL_01f1;
						case 8:
							if (assistCardLvUpgradeView._cardConfig == null)
							{
								goto IL_00cf;
							}
							num2 = 1;
							continue;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 1:
							assistCardLvUpgradeView._effectsShowPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((AssistCardLvUpgradeView)(assistCardLvUpgradeView)).LoadExpItemIds();
							((AssistCardLvUpgradeView)(assistCardLvUpgradeView)).ResetSelect();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01bd;
						default:
							assistCardLvUpgradeView._cardData = cardData;
							if (cardData == null)
							{
								assistCardLvUpgradeView4 = assistCardLvUpgradeView;
								num2 = 4;
							}
							else
							{
								assistCardLvUpgradeView4 = assistCardLvUpgradeView;
								num2 = 3;
							}
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bd;
						case 0:
							assistCardLvUpgradeView2._cardConfig = (CAssistConf)cardConfig;
							if (assistCardLvUpgradeView._cardData != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00cf;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01f1:
							cardConfig = obj;
							assistCardLvUpgradeView2 = assistCardLvUpgradeView3;
							num2 = 0;
							continue;
							IL_01bd:
							num2 = 6;
							continue;
							IL_00cf:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <UseExpItemAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardLvUpgradeView <>4__this;

			public int useCount;

			public int itemId;

			private int <maxLevel>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardLvUpgradeView assistCardLvUpgradeView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 15 : 17);
					BackpackComponent backpackComponent = default;
					object obj = default;
					NetworkResult<ZoneAssistCardUpgradeResp> networkResult = default;
					ref <UseExpItemAsync>d__46 reference2 = default;
					ETTask<NetworkResult<ZoneAssistCardUpgradeResp>> eTTask = default;
					ref <UseExpItemAsync>d__46 reference3 = default;
					int num4 = default;
					NetworkComponent networkComponent = default;
					Scene scene = default;
					ZoneAssistCardCardInfo zoneAssistCardCardInfo = default;
					while (true)
					{
						ref <UseExpItemAsync>d__46 reference;
						int num3;
						object obj2;
						switch (num2)
						{
						case 12:
							backpackComponent = (BackpackComponent)obj;
							if (backpackComponent == null)
							{
								break;
							}
							num2 = 16;
							continue;
						case 1:
							if (((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 2:
							reference = ref reference2;
							num3 = 2147483647;
							goto IL_0449;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(eTTask)).GetResult();
							if (!((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								break;
							}
							num2 = 1;
							continue;
						case 4:
						{
							reference3.<maxLevel>5__2 = num4;
							int num5 = Math.Min(assistCardLvUpgradeView._cardData.level + assistCardLvUpgradeView._upgradeLevelCount, <maxLevel>5__2);
							ZoneAssistCardUpgradeReq zoneAssistCardUpgradeReq = new ZoneAssistCardUpgradeReq();
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).CardId = (assistCardLvUpgradeView._cardData.id);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).UpgradeMode = (1);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).TargetGrade = (num5);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).ObjId = (itemId);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).Count = (useCount);
							ZoneAssistCardUpgradeReq zoneAssistCardUpgradeReq2 = zoneAssistCardUpgradeReq;
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAssistCardUpgradeResp>(((uint)ExprUtility.Multiply((1555234581), (1744990330))), (IMsg)(zoneAssistCardUpgradeReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01e1;
						}
						case 18:
							reference = ref reference2;
							num3 = ((CAssistConf)(assistCardLvUpgradeView._cardConfig)).MaxLevel;
							goto IL_0449;
						case 17:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e1;
						case 9:
							obj2 = null;
							goto IL_041f;
						case 11:
							if (useCount > 0)
							{
								num2 = 14;
								continue;
							}
							break;
						case 8:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 9;
							}
							else
							{
								scene = clientScene;
								num2 = 0;
							}
							continue;
						}
						case 0:
							obj2 = ((Entity)(scene)).BackpackComp();
							goto IL_041f;
						case 7:
							zoneAssistCardCardInfo = ((ZoneAssistCardUpgradeResp)(((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data)).Info;
							if (((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Id != assistCardLvUpgradeView._cardData.id)
							{
								break;
							}
							num2 = 6;
							continue;
						default:
							if (assistCardLvUpgradeView._cardData == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 13:
							if (assistCardLvUpgradeView._cardConfig == null)
							{
								reference2 = ref this;
								num2 = 2;
							}
							else
							{
								reference2 = ref this;
								num2 = 18;
							}
							continue;
						case 16:
							if (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((itemId)) < useCount)
							{
								break;
							}
							num2 = 13;
							continue;
						case 14:
							networkComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>();
							if (networkComponent != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (((ZoneAssistCardUpgradeResp)(((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data)).Info != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 6:
							{
								assistCardLvUpgradeView._cardData.level = Mathf.Min((((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Level), (<maxLevel>5__2));
								assistCardLvUpgradeView._cardData.exp = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Exp;
								assistCardLvUpgradeView._cardData.star = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Star;
								assistCardLvUpgradeView._cardData.EquipCostEnergy = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).EnergyCount;
								break;
							}
							IL_041f:
							obj = obj2;
							num2 = 12;
							continue;
							IL_01e1:
							num2 = 5;
							continue;
							IL_0449:
							num4 = num3;
							reference3 = ref reference;
							num2 = 4;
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
		private struct <UseMultipleExpItemsForUpgradeAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardLvUpgradeView <>4__this;

			public Dictionary<int, ExpItemUseCount> usePlan;

			private int <oldLevel>5__2;

			private Dictionary<int, ExpItemUseCount>.Enumerator <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardLvUpgradeView assistCardLvUpgradeView = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 6;
						Scene scene = default;
						object obj2 = default;
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 5:
								if (usePlan != null)
								{
									num2 = 7;
									continue;
								}
								goto end_IL_002b;
							case 0:
								if (assistCardLvUpgradeView._cardData != null)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_002b;
							case 4:
								break;
							case 9:
							{
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = 0;
								TraceRt.ViewEnter((137369888));
								UIHelper.ShowTips((string)("背包组件未初始化"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								goto end_IL_002b;
							}
							case 1:
								goto IL_00f6;
							case 8:
								goto end_IL_0034;
							case 2:
								obj = null;
								goto IL_01cd;
							case 3:
								obj = ((Entity)(scene)).BackpackComp();
								goto IL_01cd;
							case 7:
								if (usePlan.Count != 0)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_002b;
							default:
								goto IL_017d;
								IL_01cd:
								obj2 = obj;
								num2 = 4;
								continue;
							}
							num2 = ((obj2 != null) ? 8 : 9);
							continue;
							IL_017d:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 0;
								continue;
							}
							goto IL_03d8;
							IL_00f6:
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 2;
							}
							else
							{
								scene = clientScene;
								num2 = 3;
							}
							continue;
							end_IL_0034:
							break;
						}
						<oldLevel>5__2 = assistCardLvUpgradeView._cardData.level;
						<>7__wrap2 = usePlan.GetEnumerator();
					}
					ETTask eTTask = default;
					try
					{
						if (num != 0)
						{
							goto IL_026d;
						}
						num2 = 6;
						goto IL_01e8;
						IL_01e8:
						KeyValuePair<int, ExpItemUseCount> current = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								if (current.Value.actualUseCount != 0)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
								eTTask = ((ETTask)(((AssistCardLvUpgradeView)(assistCardLvUpgradeView)).UseExpItemAsync((current.Key), (current.Value.actualUseCount)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_02ce;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ce;
							default:
								current = <>7__wrap2.Current;
								if (current.Key > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 4;
									continue;
								}
								break;
							case 2:
								if (!<>7__wrap2.MoveNext())
								{
									goto end_IL_01e8;
								}
								num2 = 0;
								continue;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_02ce:
								num2 = 5;
								continue;
							}
							goto IL_026d;
							continue;
							end_IL_01e8:
							break;
						}
						goto end_IL_01dc;
						IL_026d:
						num2 = 2;
						goto IL_01e8;
						end_IL_01dc:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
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
					num2 = 5;
					goto IL_03ae;
					IL_03ae:
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03cf;
						default:
							<>7__wrap2 = default;
							if (assistCardLvUpgradeView._cardData == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardStarRatingPanel, AssistCardStarRatingOpenArgs>((AssistCardStarRatingOpenArgs)(new AssistCardStarRatingOpenArgs
							{
								Card = assistCardLvUpgradeView._cardData,
								Status = (AssistCardStarRatingPanelBase.ETwoStatus)ExprUtility.Xor((-2097817526), (-2097817525)),
								BeforeLevel = <oldLevel>5__2
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_03cf;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							bool flag = assistCardLvUpgradeView._cardData.level > <oldLevel>5__2;
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							((AssistCardLvUpgradeView)(assistCardLvUpgradeView)).ResetSelect();
							if (flag)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03cf:
							num2 = 2;
							continue;
						}
						break;
					}
					goto end_IL_002b;
					IL_03d8:
					num2 = 1;
					goto IL_03ae;
					end_IL_002b:;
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

		private Item_AssistCardData _cardData;

		private CAssistConf _cardConfig;

		private readonly Dictionary<int, ExpItemUseCount> _selectedItems = new Dictionary<int, ExpItemUseCount>();

		private int _upgradeLevelCount;

		private readonly List<int> _expItemIds = new List<int>();

		private const int MaxExpItemSlotCount = 2;

		private Item_CardEffectData _mainEffectData;

		private PooledUIElementCollection<Item_CardEffect> _additionalEffectItems;

		private bool _effectsShowPending;

		private readonly List<Item_CardEffectData> item_CardEffectDatas = new List<Item_CardEffectData>();

		private ScrollRect _scrollRect;

		private static readonly Vector3[] s_corners = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		private const int Play_ui_common_cancel = 30009;

		private const int Play_ui_system_common_shortage = 30050;

		public bool IsMaxLevel
		{
			get
			{
								goto __obf_state_1065_default;
				__obf_state_1065_default:
					if (_cardData != null)
					{
						goto __obf_state_1065_2;
					}
					goto IL_0030;
				__obf_state_1065_2:
					if (_cardConfig != null)
					{
						goto __obf_state_1065_0;
					}
					goto IL_0030;
				__obf_state_1065_0:
					return ((_cardData.level < ((CAssistConf)(_cardConfig)).MaxLevel) ? 1 : 0) == 0;
				__obf_state_1065_3:
					{
						return (byte)(0) != 0;
					}
				IL_0030:
					goto __obf_state_1065_3;


			}
		}

		protected override void Initialize()
		{
			int num = 3;
			AssistCardLvUpgradeView assistCardLvUpgradeView2 = default;
			AssistCardLvUpgradeView assistCardLvUpgradeView = default;
			object scrollRect = default;
			int num2 = default;
			while (true)
			{
				AssistCardLvUpgradeView assistCardLvUpgradeView3;
				object obj;
				switch (num)
				{
				case 0:
					assistCardLvUpgradeView3 = assistCardLvUpgradeView2;
					obj = ((GameObject)(OwnerGameObject)).GetComponentInChildren<ScrollRect>((((byte)(1))) != 0);
					goto IL_01a7;
				case 1:
					assistCardLvUpgradeView._scrollRect = (ScrollRect)scrollRect;
					if ((UnityEngine.Object)(_scrollRect) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((UnityEvent<Vector2>)(((ScrollRect)(_scrollRect)).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(UpdateShadowVisible)));
					return;
				case 7:
					assistCardLvUpgradeView3 = assistCardLvUpgradeView2;
					obj = null;
					goto IL_01a7;
				case 6:
				{
					Item_CommonItem_Big item_CommonItem_Big = ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num2];
					item_CommonItem_Big.OnTargetNumChange = OnTargetNumChange;
					item_CommonItem_Big.CheckCanAdd = CheckCanAddExpItem;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0184;
				}
				default:
					_additionalEffectItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CardEffect>((UIBase)(this));
					num2 = 0;
					goto IL_0184;
				case 2:
					if (!(UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						assistCardLvUpgradeView2 = this;
						num = 7;
					}
					else
					{
						assistCardLvUpgradeView2 = this;
						num = 0;
					}
					break;
				case 5:
					{
						num = ((num2 >= ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList.Count) ? 2 : 6);
						break;
					}
					IL_01a7:
					scrollRect = obj;
					assistCardLvUpgradeView = assistCardLvUpgradeView3;
					num = 1;
					break;
					IL_0184:
					num = 5;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num2].OnTargetNumChange = null;
					((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num2].CheckCanAdd = null;
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 0:
					if (num2 >= ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(Item_AssistCardData cardData)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.cardData = cardData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool HasAnyExpItem()
		{
			int num = 2;
			int num2 = default;
			BackpackComponent backpackComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					num2 = 0;
					goto IL_0093;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0093;
				case 10:
					return (byte)(1) != 0;
				case 1:
					obj = null;
					goto IL_015f;
				case 9:
					backpackComponent = (BackpackComponent)obj2;
					num = ((backpackComponent == null) ? 7 : 6);
					continue;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					obj = ((Entity)(scene)).BackpackComp();
					goto IL_015f;
				case 3:
					num = ((num2 >= _expItemIds.Count) ? 4 : 8);
					continue;
				case 8:
					num = ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((_expItemIds[num2])) <= 0) ? 5 : 10);
					continue;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0093:
					num = 3;
					continue;
					IL_015f:
					obj2 = obj;
					num = 9;
					continue;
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

		public bool HasSelectedExpItem()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ExpItemUseCount>.Enumerator enumerator = _selectedItems.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0054:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_002e;
							}
							if (enumerator.Current.Value.actualUseCount > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 1;
								continue;
							}
							goto IL_0054;
							continue;
							end_IL_002e:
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public void AutoSelect()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((AssistCardLvUpgradeView)(this)).ValidateAutoSelectConditions())
					{
						return;
					}
					break;
				case 0:
					_upgradeLevelCount = ((AssistCardLvUpgradeView)(this)).CalculateMaxCanUpgradeLevel();
					((AssistCardLvUpgradeView)(this)).RefreshItemNeedCount();
					_upgradeLevelCount = ((AssistCardLvUpgradeView)(this)).CalcCurrentSelectItemsUpgradeLevel();
					((AssistCardLvUpgradeView)(this)).RefreshPreview();
					return;
				}
				num = 0;
			}
		}

		public void ResetSelect()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= _expItemIds.Count) ? 0 : 3);
					break;
				default:
					_upgradeLevelCount = 0;
					num2 = 0;
					goto IL_0097;
				case 3:
					_selectedItems[_expItemIds[num2]] = new ExpItemUseCount();
					num2 += 1;
					goto IL_0097;
				case 0:
					{
						((AssistCardLvUpgradeView)(this)).RefreshAll();
						return;
					}
					IL_0097:
					num = 2;
					break;
				}
			}
		}

		public void ConfirmUpgrade()
		{
			int num = 3;
			BackpackComponent backpackComponent = default;
			object obj = default;
			Scene scene = default;
			KeyValuePair<int, ExpItemUseCount> current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					num = (((AssistCardLvUpgradeView)(this)).IsMaxLevel ? 4 : 2);
					break;
				case 1:
					backpackComponent = (BackpackComponent)obj;
					num = ((backpackComponent == null) ? 5 : 7);
					break;
				case 5:
				{
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					int num8 = 0;
					TraceRt.ViewEnter((7736086));
					UIHelper.ShowTips((string)("背包组件未初始化"), (TipsMode)(num7), (num8));
					TraceRt.ViewExit();
					return;
				}
				case 4:
				{
					int num5 = 0;
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((300449707));
					UIHelper.ShowTips((string)("已达到最大等级"), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					obj2 = ((Entity)(scene)).BackpackComp();
					goto IL_015f;
				case 0:
					obj2 = null;
					goto IL_015f;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 7:
					{
						int num2 = 0;
						Dictionary<int, ExpItemUseCount>.Enumerator enumerator = _selectedItems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e1:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										num = ((current.Value.actualUseCount > ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((current.Key))) ? 2 : 0);
										continue;
									case 0:
										break;
									case 2:
									{
										int num3 = ExprUtility.Multiply((-1691519837), (0));
										int num4 = 0;
										TraceRt.ViewEnter((111536634));
										UIHelper.ShowTips((string)("道具数量不足"), (TipsMode)(num3), (num4));
										TraceRt.ViewExit();
										((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30050), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
										return;
									}
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0191;
									}
									num2 += current.Value.actualUseCount;
									goto IL_01e1;
									continue;
									end_IL_0191:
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
						if (num2 != 0)
						{
							switch (0)
							{
							}
							((ETTask)(((AssistCardLvUpgradeView)(this)).UseMultipleExpItemsForUpgradeAsync((Dictionary<int, ExpItemUseCount>)(_selectedItems)))).Coroutine();
						}
						return;
					}
					IL_015f:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		public void RefreshAll()
		{
			((AssistCardLvUpgradeView)(this)).RefreshExpItems();
			((AssistCardLvUpgradeView)(this)).RefreshPreview();
		}

		private void RefreshExpItems()
		{
			int num = 3;
			int num10 = default;
			BackpackComponent backpackComponent = default;
			ExpItemUseCount value = default;
			int num5 = default;
			int num3 = default;
			Item_CommonItem_Big item_CommonItem_Big2 = default;
			Item_CommonItem_Big item_CommonItem_Big3 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				Item_CommonItem_Big item_CommonItem_Big;
				int num2;
				int num4;
				int num6;
				object obj2;
				switch (num)
				{
				case 2:
				{
					int num11 = _expItemIds[num10];
					int num12 = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((num11));
					_selectedItems.TryGetValue(num11, out value);
					((UIBase)(((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num10])).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CommonItem_Big)(((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num10])).SetItemClickSoundId((30040));
					Item_CommonItem_Big item_CommonItem_Big4 = ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num10];
					if (value == null)
					{
						num5 = num12;
						num3 = num11;
						item_CommonItem_Big2 = item_CommonItem_Big4;
						num = 1;
					}
					else
					{
						num5 = num12;
						num3 = num11;
						item_CommonItem_Big2 = item_CommonItem_Big4;
						num = 9;
					}
					continue;
				}
				case 11:
					num10 = 0;
					goto IL_0047;
				case 7:
					((Item_CommonItem_Big)(item_CommonItem_Big3)).SetData((num7), (num8), (num9));
					goto IL_0143;
				case 9:
					item_CommonItem_Big = item_CommonItem_Big2;
					num2 = num3;
					num4 = num5;
					num6 = value.actualUseCount;
					break;
				case 8:
					obj2 = null;
					goto IL_023b;
				case 0:
					((UIBase)(((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num10])).SetActive((((byte)(0))) != 0);
					goto IL_0143;
				case 10:
					num = ((num10 >= _expItemIds.Count) ? 0 : 2);
					continue;
				case 6:
					obj2 = ((Entity)(scene)).BackpackComp();
					goto IL_023b;
				case 1:
					item_CommonItem_Big = item_CommonItem_Big2;
					num2 = num3;
					num4 = num5;
					num6 = 0;
					break;
				case 12:
					if (num10 >= ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList.Count)
					{
						return;
					}
					num = 10;
					continue;
				case 5:
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0047;
				case 4:
					backpackComponent = (BackpackComponent)obj;
					if (backpackComponent != null)
					{
						num = 11;
						continue;
					}
					return;
				default:
					{
						Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 8;
						}
						else
						{
							scene = clientScene;
							num = 6;
						}
						continue;
					}
					IL_0143:
					num = 5;
					continue;
					IL_0047:
					num = 12;
					continue;
					IL_023b:
					obj = obj2;
					num = 4;
					continue;
				}
				num9 = num6;
				num8 = num4;
				num7 = num2;
				item_CommonItem_Big3 = item_CommonItem_Big;
				num = 7;
			}
		}

		private void RefreshPreview()
		{
			int num = 10;
			int num5 = default;
			CAssistUpgrad cAssistUpgrad2 = default;
			AssistCardStarUpgradePanel assistCardStarUpgradePanel = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num = ((_cardData.level >= ((CAssistConf)(_cardConfig)).MaxLevel) ? 12 : 6);
					break;
				case 15:
					((UIBase)(((AssistCardLvUpgradeViewBase)(this)).u_UIItem_LevelTenLabel)).SetActive((((_cardData.level < ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel) ? ((byte)1) : ((byte)0))) != 0);
					((AssistCardLvUpgradeView)(this)).UpdateCardEffects();
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c3;
				case 3:
					num4 = ((CAssistUpgrad)(cAssistUpgrad2)).Exp;
					goto IL_044e;
				case 11:
					((TMP_Text)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_BeforeTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (_cardData.level)));
					((TMP_Text)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_AfterTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (ExprUtility.Add((_cardData.level), (_upgradeLevelCount)))));
					goto IL_02b1;
				case 9:
					((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).RefreshLvButtonsState();
					return;
				case 5:
				{
					bool flag = _upgradeLevelCount > 0;
					((GameObject)(((UnityEngine.Component)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_BeforeTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((AssistCardLvUpgradeViewBase)(this)).u_ComArrowRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_AfterTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_Before_MidTextMeshProUGUI)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag) ? 2 : 11);
					break;
				}
				default:
					if (_cardData == null)
					{
						return;
					}
					num = 4;
					break;
				case 12:
					((Panel_ExpBar)(((AssistCardLvUpgradeViewBase)(this)).u_UIPanel_ExpBar)).SetMax();
					goto IL_0426;
				case 4:
					if (_cardConfig != null)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					num = ((num5 < ((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList.Count) ? 13 : 0);
					break;
				case 0:
					((AssistCardLvUpgradeView)(this)).UpdateShadowVisible((Vector2.zero));
					assistCardStarUpgradePanel = ((BaseView)(this)).Owner as AssistCardStarUpgradePanel;
					if (assistCardStarUpgradePanel != null)
					{
						num = 9;
						break;
					}
					return;
				case 13:
					((Item_CommonItem_Big)(((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList[num5])).RefreshState();
					num5 = ExprUtility.Add((num5), (1));
					goto IL_01c3;
				case 14:
					num4 = 100;
					goto IL_044e;
				case 7:
				{
					int num2 = num3;
					((Panel_ExpBar)(((AssistCardLvUpgradeViewBase)(this)).u_UIPanel_ExpBar)).SetExp((_cardData.exp), (num2));
					((Panel_ExpBar)(((AssistCardLvUpgradeViewBase)(this)).u_UIPanel_ExpBar)).SetPreview((((AssistCardLvUpgradeView)(this)).CalculateTotalPreviewExp()));
					goto IL_0426;
				}
				case 6:
				{
					CAssistUpgrad cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((_cardData.id), (_cardData.level + (1)));
					if (cAssistUpgrad == null)
					{
						cAssistUpgrad2 = cAssistUpgrad;
						num = 14;
					}
					else
					{
						cAssistUpgrad2 = cAssistUpgrad;
						num = 3;
					}
					break;
				}
				case 2:
					{
						((TMP_Text)(((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_Before_MidTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (_cardData.level)));
						goto IL_02b1;
					}
					IL_02b1:
					num = 1;
					break;
					IL_044e:
					num3 = num4;
					num = 7;
					break;
					IL_0426:
					num = 15;
					break;
					IL_01c3:
					num = 8;
					break;
				}
			}
		}

		private void UpdateCardEffects()
		{
			((AssistCardLvUpgradeView)(this)).UpdateEffectDataList();
			((AssistCardLvUpgradeView)(this)).UpdateMainEffect();
			((ETTask)(((AssistCardLvUpgradeView)(this)).MatchAdditionalEffectsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchAdditionalEffectsAsync>d__28))]
		private unsafe ETTask MatchAdditionalEffectsAsync()
		{
			<MatchAdditionalEffectsAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetAdditionalEffectData(Item_CardEffectData effectData, Item_CardEffect item, int idx)
		{
			if (item != null && effectData != null)
			{
				switch (0)
				{
				}
				((Item_CardEffect)(item)).SetData((Item_CardEffectData)(effectData));
			}
		}

		private void UpdateMainEffect()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIBase)(((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CardEffect)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = ((_mainEffectData != null) ? 2 : 1);
					break;
				case 2:
					((UIBase)(((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CardEffect)).SetActive((((byte)(1))) != 0);
					((Item_CardEffect)(((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CardEffect)).SetData((Item_CardEffectData)(_mainEffectData));
					return;
				}
			}
		}

		private void UpdateEffectDataList()
		{
						goto __obf_state_1066_default;
			__obf_state_1066_default:
				if (_cardConfig != null)
				{
					goto __obf_state_1066_1;
				}
				goto IL_001e;
			__obf_state_1066_2:
				_mainEffectData = null;
				item_CardEffectDatas.Clear();
				return;
			__obf_state_1066_1:
				if (_cardData != null)
				{
					goto __obf_state_1066_0;
				}
				goto IL_001e;
			__obf_state_1066_0:
				{
					_cardData.level = Mathf.Min((_cardData.level), (((CAssistConf)(_cardConfig)).MaxLevel));
					_mainEffectData = AssistCardCfgHelper.BuildEffectPreview((CAssistConf)(_cardConfig), (_cardData.star), (_cardData.level), (List<Item_CardEffectData>)(item_CardEffectDatas), (_cardData.level + _upgradeLevelCount));
					return;
				}
			IL_001e:
				goto __obf_state_1066_2;


		}

		private void UpdateShadowVisible(Vector2 _)
		{
			int num = 5;
			RectTransform rectTransform2 = default;
			while (true)
			{
				RectTransform rectTransform3;
				switch (num)
				{
				case 3:
					num = ((!(UnityEngine.Object)(((ScrollRect)(_scrollRect)).viewport) != (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 4:
					if (!(UnityEngine.Object)(((ScrollRect)(_scrollRect)).content) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					rectTransform3 = ((ScrollRect)(_scrollRect)).viewport;
					goto IL_00d4;
				default:
					if (!(UnityEngine.Object)(_scrollRect) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					rectTransform3 = (RectTransform)((UnityEngine.Component)(_scrollRect)).transform;
					goto IL_00d4;
				case 1:
					{
						RectTransform rectTransform = rectTransform2;
						((RectTransform)(((ScrollRect)(_scrollRect)).content)).GetWorldCorners((s_corners));
						float y = s_corners[0].y;
						((RectTransform)(rectTransform)).GetWorldCorners((s_corners));
						float y2 = s_corners[0].y;
						((GameObject)(((UnityEngine.Component)(((AssistCardLvUpgradeViewBase)(this)).u_ComImg_ShadowRectTransform)).gameObject)).SetActive((((y < ExprUtility.Subtract((y2), (1671585825))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d4:
					rectTransform2 = rectTransform3;
					num = 1;
					break;
				}
			}
		}

		private void OnTargetNumChange(int itemId, int num)
		{
						goto __obf_state_1067_default;
			__obf_state_1067_0:
				_selectedItems[itemId] = new ExpItemUseCount();
				goto IL_003d;
			__obf_state_1067_default:
				if (!_selectedItems.ContainsKey(itemId))
				{
					goto __obf_state_1067_0;
				}
				goto IL_003d;
			__obf_state_1067_1:
				{
					_selectedItems[itemId].actualUseCount = num;
					_upgradeLevelCount = ((AssistCardLvUpgradeView)(this)).CalcCurrentSelectItemsUpgradeLevel();
					((AssistCardLvUpgradeView)(this)).RefreshPreview();
					return;
				}
			IL_003d:
				goto __obf_state_1067_1;


		}

		private bool CheckCanAddExpItem()
		{
			return _cardData.level + _upgradeLevelCount < ((CAssistConf)(_cardConfig)).MaxLevel;
		}

		private void LoadExpItemIds()
		{
			int num = 3;
			TbAssistItemExp tbAssistItemExp = default;
			object obj2 = default;
			CAssistItemExp current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((TbAssistItemExp)(tbAssistItemExp)).DataList;
					goto IL_0072;
				case 1:
					if (obj2 == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					_expItemIds.Clear();
					tbAssistItemExp = ((Tables)(CfgManager.tables)).TbAssistItemExp;
					if (tbAssistItemExp == null)
					{
						obj = null;
						goto IL_0072;
					}
					num = 0;
					break;
				case 2:
					{
						List<CAssistItemExp>.Enumerator enumerator = ((TbAssistItemExp)(tbAssistItemExp)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										_expItemIds.Add(((CAssistItemExp)(current)).ItemId);
										if (_expItemIds.Count >= 2)
										{
											return;
										}
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									case 1:
										if (!_expItemIds.Contains(((CAssistItemExp)(current)).ItemId))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (((CAssistItemExp)(current)).ItemId > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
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
					IL_0072:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void RefreshItemNeedCount()
		{
			int num = 10;
			int num2 = default;
			int num4 = default;
			Scene scene = default;
			int num3 = default;
			BackpackComponent backpackComponent = default;
			Dictionary<int, ExpStock> dictionary2 = default;
			Dictionary<int, int> dictionary = default;
			int num5 = default;
			int level = default;
			int exp = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					num = ((num2 < _expItemIds.Count) ? 2 : 4);
					break;
				case 13:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_01f6;
				case 1:
					obj2 = ((Entity)(scene)).BackpackComp();
					goto IL_02a3;
				case 2:
					_selectedItems[_expItemIds[num2]] = new ExpItemUseCount();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_023a;
				case 11:
				{
					int num6 = _expItemIds[num3];
					int value = AssistCardCfgHelper.GetItemExpValue((num6));
					int count = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((num6));
					dictionary2[num6] = new ExpStock(value, count);
					num3 += 1;
					goto IL_026b;
				}
				case 3:
					dictionary = AssistCardLvUpgradeView.CalculatePayment((num5), (Dictionary<int, AssistCardLvUpgradeView.ExpStock>)(dictionary2));
					num2 = 0;
					goto IL_023a;
				case 9:
					if (num4 > ((CAssistConf)(_cardConfig)).MaxLevel)
					{
						num = 8;
						break;
					}
					goto IL_021b;
				default:
					level = _cardData.level;
					exp = _cardData.exp;
					num4 = level + _upgradeLevelCount;
					if (_upgradeLevelCount == 0)
					{
						num = 13;
						break;
					}
					goto IL_01f6;
				case 14:
					num = ((num3 >= _expItemIds.Count) ? 3 : 11);
					break;
				case 12:
				{
					num5 = ((AssistCardLvUpgradeView)(this)).CalculateExpNeededForLevels((level), (exp), (num4));
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 8:
					num4 = ((CAssistConf)(_cardConfig)).MaxLevel;
					goto IL_021b;
				case 7:
					obj2 = null;
					goto IL_02a3;
				case 5:
					dictionary2 = new Dictionary<int, ExpStock>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_026b;
				case 6:
					backpackComponent = (BackpackComponent)obj;
					if (backpackComponent != null)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					{
						Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0308:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_02c3;
										}
										num = 1;
										continue;
									}
									KeyValuePair<int, int> current = enumerator.Current;
									_selectedItems[current.Key].actualUseCount = current.Value;
									goto IL_0308;
									continue;
									end_IL_02c3:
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
						((AssistCardLvUpgradeView)(this)).RefreshExpItems();
						return;
					}
					IL_026b:
					num = 14;
					break;
					IL_023a:
					num = 0;
					break;
					IL_02a3:
					obj = obj2;
					num = 6;
					break;
					IL_01f6:
					num = 9;
					break;
					IL_021b:
					num = 12;
					break;
				}
			}
		}

		public static Dictionary<TKey, int> CalculatePayment<TKey>(int amount, Dictionary<TKey, ExpStock> wallet)
		{
			Dictionary<TKey, int> dictionary = new Dictionary<TKey, int>();
			if (amount <= ExprUtility.Multiply((-1691519837), (0)) || wallet == null || wallet.Count == 0)
			{
				return dictionary;
			}
			List<KeyValuePair<TKey, ExpStock>> list = new List<KeyValuePair<TKey, ExpStock>>(wallet);
			list.Sort((KeyValuePair<TKey, ExpStock> x, KeyValuePair<TKey, ExpStock> y) => y.Value.Value.CompareTo(x.Value.Value));
			int num = amount;
			foreach (KeyValuePair<TKey, ExpStock> item in list)
			{
				TKey key = item.Key;
				int value = item.Value.Value;
				int availableCount = item.Value.AvailableCount;
				int num2 = (dictionary[key] = Math.Min((value > 0) ? (num / value) : (0), availableCount));
				num = ExprUtility.Subtract((num), (num2 * value));
				item.Value.AvailableCount -= num2;
				if (num == 0)
				{
					break;
				}
			}
			if (num > 0)
			{
				for (int num4 = list.Count - (1); num4 >= 0; num4 -= 1)
				{
					KeyValuePair<TKey, ExpStock> keyValuePair = list[num4];
					int value2 = keyValuePair.Value.Value;
					int availableCount2 = keyValuePair.Value.AvailableCount;
					int num5 = 0;
					for (int num6 = 0; num6 < availableCount2; num6 += 1)
					{
						num = ExprUtility.Subtract((num), (value2));
						num5 += 1;
						if (num <= 0)
						{
							break;
						}
					}
					if (num5 > 0)
					{
						dictionary[keyValuePair.Key] += num5;
					}
				}
			}
			return dictionary;
		}

		private int CalcCurrentSelectItemsUpgradeLevel()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<int, ExpItemUseCount>.Enumerator enumerator = _selectedItems.GetEnumerator();
				try
				{
					while (true)
					{
						IL_005a:
						int num2 = 0;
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
								goto end_IL_0047;
							}
							KeyValuePair<int, ExpItemUseCount> current = enumerator.Current;
							int num3 = AssistCardCfgHelper.GetItemExpValue((current.Key));
							num += num3 * current.Value.actualUseCount;
							goto IL_005a;
							continue;
							end_IL_0047:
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
					_ => ((AssistCardLvUpgradeView)(this)).SimulateUpgradeLevels((ExprUtility.Add((num), (_cardData.exp)))), 
				};
			}
			}
		}

		private int CalculateMaxCanUpgradeLevel()
		{
			int num = 6;
			int num3 = default;
			BackpackComponent backpackComponent = default;
			int num2 = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
				{
					int num4 = AssistCardCfgHelper.GetItemExpValue((_expItemIds[num3]));
					int num5 = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((_expItemIds[num3]));
					num2 = ExprUtility.Add((num2), (ExprUtility.Multiply((num4), (num5))));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				}
				case 5:
					num = ((num3 >= _expItemIds.Count) ? 2 : 1);
					continue;
				case 4:
					obj2 = null;
					goto IL_0169;
				case 3:
					backpackComponent = (BackpackComponent)obj;
					num = ((backpackComponent == null) ? 0 : 8);
					continue;
				case 7:
					obj2 = ((Entity)(scene)).BackpackComp();
					goto IL_0169;
				case 8:
					num2 = _cardData.exp;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0037;
				case 0:
					return 0;
				case 2:
					{
						return Mathf.Min((((AssistCardLvUpgradeView)(this)).SimulateUpgradeLevels((num2))), (ExprUtility.Subtract((((CAssistConf)(_cardConfig)).MaxLevel), (_cardData.level))));
					}
					IL_0169:
					obj = obj2;
					num = 3;
					continue;
					IL_0037:
					num = 5;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 4;
				}
				else
				{
					scene = clientScene;
					num = 7;
				}
			}
		}

		private int SimulateUpgradeLevels(int remainingExp)
		{
			int num = 2;
			int num3 = default;
			CAssistUpgrad cAssistUpgrad = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (remainingExp <= 0)
					{
						break;
					}
					num = 4;
					continue;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0029;
				case 5:
					remainingExp = ExprUtility.Subtract((remainingExp), (((CAssistUpgrad)(cAssistUpgrad)).Exp));
					if (remainingExp >= 0)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((_cardData.id), (num2));
					if (cAssistUpgrad != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num3 = 0;
					goto IL_0029;
				case 4:
					{
						num2 = ExprUtility.Add((num3), (_cardData.level)) + ExprUtility.Xor((-2097817526), (-2097817525));
						if (num2 <= ((CAssistConf)(_cardConfig)).MaxLevel)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0029:
					num = 1;
					continue;
				}
				break;
			}
			return num3;
		}

		private int CalculateTotalPreviewExp()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<int, ExpItemUseCount>.Enumerator enumerator = _selectedItems.GetEnumerator();
				try
				{
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								return num;
							}
							break;
						}
						KeyValuePair<int, ExpItemUseCount> current = enumerator.Current;
						int num3 = AssistCardCfgHelper.GetItemExpValue((current.Key));
						num += num3 * current.Value.actualUseCount;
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

		private int CalculateExpNeededForLevels(int currentLevel, int currentExp, int targetLevel)
		{
			int num3 = default;
			int num2 = default;
			CAssistUpgrad cAssistUpgrad = default;
						goto __obf_state_1068_default;
			__obf_state_1068_4:
				if (num3 > targetLevel)
				{
					goto IL_006a;
				}
				goto __obf_state_1068_3;
			__obf_state_1068_0:
				num2 += ((CAssistUpgrad)(cAssistUpgrad)).Exp;
				num3 += 1;
				goto IL_0082;
			__obf_state_1068_3:
				cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((_cardData.id), (num3));
				if (cAssistUpgrad != null)
				{
					goto __obf_state_1068_0;
				}
				goto IL_006a;
			__obf_state_1068_default:
				num2 = 0;
				num3 = ExprUtility.Add((currentLevel), (1));
				goto IL_0082;
			__obf_state_1068_2:
				{
					return ExprUtility.Subtract((num2), (currentExp));
				}
			IL_006a:
				goto __obf_state_1068_2;
			IL_0082:
				goto __obf_state_1068_4;


		}

		private bool ValidateAutoSelectConditions()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((326384599));
					UIHelper.ShowTips((string)("该协议卡没有配置经验道具"), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				default:
					if (_cardData != null)
					{
						num = 7;
						break;
					}
					goto IL_00a0;
				case 3:
				{
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((1602641390 ^ 0x4A6395EB));
					UIHelper.ShowTips((string)("卡片已达到最大等级，无法继续升级"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				case 1:
					num = ((_expItemIds.Count == 0) ? 5 : 6);
					break;
				case 7:
					if (_cardConfig == null)
					{
						goto IL_00a0;
					}
					num = 2;
					break;
				case 2:
					num = (((AssistCardLvUpgradeView)(this)).IsMaxLevel ? 3 : 1);
					break;
				case 0:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((144777811));
					UIHelper.ShowTips((string)("卡片数据异常"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00a0:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<UseMultipleExpItemsForUpgradeAsync>d__45))]
		private unsafe ETTask UseMultipleExpItemsForUpgradeAsync(Dictionary<int, ExpItemUseCount> usePlan)
		{
			<UseMultipleExpItemsForUpgradeAsync>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.usePlan = usePlan;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UseExpItemAsync>d__46))]
		private unsafe ETTask UseExpItemAsync(int itemId, int useCount)
		{
			<UseExpItemAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemId = itemId;
			obj.useCount = useCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
