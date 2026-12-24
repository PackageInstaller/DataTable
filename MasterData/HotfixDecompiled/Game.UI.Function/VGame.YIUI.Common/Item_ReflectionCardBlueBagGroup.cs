namespace VGame.YIUI.Common
{
	public sealed class Item_ReflectionCardBlueBagGroup : Item_ReflectionCardBlueBagGroupBase, IUIBasePoolable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass25_0
		{
			public ETCancellationToken presentation;

			public Item_ReflectionCardBlueBagGroup <>4__this;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public HashSet<int> ctxSelectedIds;

			public int ctxRemainPoint;

			public Action<ReflectionBagCardData> ctxOnCardClick;

			public Action<ReflectionBagCardData, RectTransform> ctxOnCardPress;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass29_0
		{
			public Action<ReflectionBagCardData> onCardClick;

			public Action<ReflectionBagCardData, RectTransform> press;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass37_0
		{
			public Item_ReflectionCardBlueBagGroup <>4__this;

			public ReflectionBagData target;

			public Action<ReflectionBagData> callback;

			internal void <OnClickModify>b__0(string text)
			{
				((Item_ReflectionCardBlueBagGroup)(<>4__this)).OnNameConfirm((ReflectionBagData)(target), (Action<ReflectionBagData>)(callback), (string)(text));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass39_0
		{
			public NetworkComponent network;

			internal void <RenameAsync>b__0(string message, int code)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (code != -300119)
						{
							break;
						}
						return;
					case 1:
						((NetworkComponent)(network)).DefaultReceiveErrorHandler((string)(message), (code));
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchCardSlotsAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ReflectionCardBlueBagGroup <>4__this;

			public List<ReflectionBagCardData> cards;

			public Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int> bindSlot;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (item_ReflectionCardBlueBagGroup._slotMatchVersion = ExprUtility.Add((item_ReflectionCardBlueBagGroup._slotMatchVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
						item_ReflectionCardBlueBagGroup._slotsMatching = (byte)(1) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0188;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ReflectionBagCardData>)(cards), (PooledUIElementCollection<Item_ExpCard_Vary_Slot>)(item_ReflectionCardBlueBagGroup._slots), (Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int>)(bindSlot), (RectTransform)(((Item_ReflectionCardBlueBagGroupBase)(item_ReflectionCardBlueBagGroup)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0188;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
									break;
								}
								IL_0188:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (item_ReflectionCardBlueBagGroup._slotMatchVersion == <version>5__2)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								item_ReflectionCardBlueBagGroup._slotsMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
		[CompilerGenerated]
		private struct <PlayBagUnlockAnimationAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ReflectionCardBlueBagGroup <>4__this;

			public int bagID;

			private <>c__DisplayClass25_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_012d;
					}
					int num2 = 2;
					ReflectionBagData reflectionBagData2 = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 0:
							num4 = ((((reflectionBagData2.BagID == bagID) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_011e;
						case 4:
							if (num3 == 0)
							{
								break;
							}
							goto end_IL_0034;
						case 1:
						{
							ReflectionBagData reflectionBagData = ((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).ItemData;
							if (reflectionBagData == null)
							{
								reflectionBagData2 = reflectionBagData;
								num2 = 3;
							}
							else
							{
								reflectionBagData2 = reflectionBagData;
								num2 = 0;
							}
							continue;
						}
						case 3:
							num4 = 1;
							goto IL_011e;
						default:
							{
								<>8__1 = new <>c__DisplayClass25_0();
								<>8__1.<>4__this = <>4__this;
								<>8__1.presentation = item_ReflectionCardBlueBagGroup._bagUnlockPresentation;
								if (<>8__1.presentation != null)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_0034;
							}
							IL_011e:
							num3 = num4;
							num2 = 4;
							continue;
						}
						goto IL_012d;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_012d:
					try
					{
						num2 = ((num != 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_018f;
							default:
								eTTask = ((ETTask)(((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroupBase)(item_ReflectionCardBlueBagGroup)).u_UIExpCardItem)).PlayUnlockAnimationAsync((bagID), (Func<ETTask>)(new Func<ETTask>(PlayCardListAsync))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_018f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_018f:
								num2 = 0;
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
							case 2:
								((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).ResetBagUnlockPresentation();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (item_ReflectionCardBlueBagGroup._bagUnlockPresentation == <>8__1.presentation)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				[AsyncStateMachine(typeof(<>c__DisplayClass25_0.<<PlayBagUnlockAnimationAsync>g__PlayCardListAsync|0>d))]
				unsafe ETTask PlayCardListAsync()
				{
					<>c__DisplayClass25_0.<<PlayBagUnlockAnimationAsync>g__PlayCardListAsync|0>d obj = default;
					obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj.<>4__this = this;
					obj.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
				}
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
		private struct <RenameAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionBagData target;

			public string text;

			private <>c__DisplayClass39_0 <>8__1;

			public Item_ReflectionCardBlueBagGroup <>4__this;

			public Action<ReflectionBagData> callback;

			private string <newName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 23);
					Action<ReflectionBagData> action2 = default;
					ETTask<string> eTTask2 = default;
					ZoneChessBagRenameResp zoneChessBagRenameResp2 = default;
					RetInfo retInfo2 = default;
					<>c__DisplayClass39_0 obj5 = default;
					Scene scene = default;
					object obj12 = default;
					ref <RenameAsync>d__39 reference2 = default;
					ref <RenameAsync>d__39 reference3 = default;
					NetworkResult<ZoneChessBagRenameResp> networkResult = default;
					object bagName = default;
					ReflectionBagData reflectionBagData2 = default;
					int num3 = default;
					int num4 = default;
					int? num10 = default;
					ETTask<NetworkResult<ZoneChessBagRenameResp>> eTTask = default;
					<>c__DisplayClass39_0 obj14 = default;
					object network = default;
					object obj10 = default;
					string text = default;
					ref <RenameAsync>d__39 reference5 = default;
					object obj9 = default;
					object obj7 = default;
					object obj2 = default;
					while (true)
					{
						int? num7;
						<>c__DisplayClass39_0 obj4;
						object obj6;
						string text4;
						ref <RenameAsync>d__39 reference4;
						object obj8;
						ReflectionBagData reflectionBagData;
						string text3;
						ref <RenameAsync>d__39 reference;
						object obj3;
						string text2;
						switch (num2)
						{
						case 4:
						{
							Action<ReflectionBagData> action = callback;
							if (action == null)
							{
								action2 = action;
								num2 = 21;
							}
							else
							{
								action2 = action;
								num2 = 2;
							}
							continue;
						}
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 38:
						{
							RetInfo retInfo = ((ZoneChessBagRenameResp)(zoneChessBagRenameResp2)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 31;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 11;
							}
							continue;
						}
						case 0:
							((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).RefreshName();
							goto IL_0423;
						default:
							num2 = ((num == (1)) ? 26 : 22);
							continue;
						case 32:
						{
							int num11 = ExprUtility.Multiply((-1691519837), (0));
							int num12 = 0;
							TraceRt.ViewEnter((45805992));
							UIHelper.ShowTips((string)("修改名称失败"), (TipsMode)(num11), (num12));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 21:
							goto end_IL_0037;
						case 11:
							num7 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_0814;
						case 28:
							obj4 = obj5;
							obj6 = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_07be;
						case 1:
						{
							string text5 = this.text;
							if (text5 == null)
							{
								obj12 = text5;
								reference2 = ref this;
								num2 = 7;
							}
							else
							{
								obj12 = text5;
								reference2 = ref this;
								num2 = 27;
							}
							continue;
						}
						case 29:
							text4 = YIUIL10N.GetText((900015));
							goto IL_0830;
						case 6:
							eTTask2 = (ETTask<string>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_067e;
						case 31:
							num7 = null;
							goto IL_0814;
						case 34:
							reference4 = ref reference3;
							obj8 = string.Empty;
							goto IL_078e;
						case 24:
							reflectionBagData = target;
							text3 = ((ZoneChessBagRenameResp)(((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->Data)).Name;
							if (text3 == null)
							{
								bagName = text3;
								reflectionBagData2 = reflectionBagData;
								num2 = 18;
								continue;
							}
							break;
						case 35:
							num3 = num4;
							num2 = ((!((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->IsCompleteSuccess || num3 != 0) ? 17 : 24);
							continue;
						case 13:
							num4 = num10 ?? -1;
							num2 = 35;
							continue;
						case 26:
							eTTask = (ETTask<NetworkResult<ZoneChessBagRenameResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0277;
						case 2:
							action2(target);
							goto end_IL_0037;
						case 18:
							reflectionBagData = reflectionBagData2;
							text3 = <newName>5__2;
							break;
						case 36:
							obj14.network = (NetworkComponent)network;
							num2 = ((<>8__1.network != null) ? 20 : 32);
							continue;
						case 37:
						{
							<>c__DisplayClass39_0 obj13 = <>8__1;
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								obj5 = obj13;
								num2 = 3;
							}
							else
							{
								scene = clientScene;
								obj5 = obj13;
								num2 = 28;
							}
							continue;
						}
						case 22:
							<>8__1 = new <>c__DisplayClass39_0();
							if (target != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 27:
							reference = ref reference2;
							obj3 = ((string)obj12).Trim();
							goto IL_076e;
						case 16:
						{
							ZoneChessBagRenameReq zoneChessBagRenameReq = new ZoneChessBagRenameReq();
							((ZoneChessBagRenameReq)(zoneChessBagRenameReq)).BagSlot = (target.BagID);
							((ZoneChessBagRenameReq)(zoneChessBagRenameReq)).Name = (string)(<newName>5__2);
							ZoneChessBagRenameReq zoneChessBagRenameReq2 = zoneChessBagRenameReq;
							eTTask = ((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(((NetworkComponent)(<>8__1.network)).SendAsync<ZoneChessBagRenameResp>(((uint)(51425283)), (IMsg)(zoneChessBagRenameReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string message, int code) =>
							{
								int num13 = 0;
								while (true)
								{
									switch (num13)
									{
									default:
										if (code == -300119)
										{
											return;
										}
										break;
									case 1:
										((NetworkComponent)(<>8__1.network)).DefaultReceiveErrorHandler((string)(message), (code));
										return;
									}
									num13 = 1;
								}
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0277;
						}
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
						{
							object obj11 = obj10;
							int num8 = 0;
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((482711210));
							UIHelper.ShowTips((string)(obj11), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 30:
							num7 = null;
							goto IL_0814;
						case 20:
							eTTask2 = ((ETTask<string>)(TextUtils.SensitiveWordFilter((string)(this.text), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<string>)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_067e;
						case 9:
							text2 = YIUIL10N.GetText((ExprUtility.Add((-614027736), (614927751))));
							goto IL_07ce;
						case 19:
							text = ((ETTask<string>)(eTTask2)).GetResult();
							num2 = ((!(text != this.text)) ? 16 : 10);
							continue;
						case 17:
							if (num3 != -300119)
							{
								text4 = "修改名称失败";
								goto IL_0830;
							}
							num2 = 29;
							continue;
						case 15:
							reference4 = ref reference5;
							obj8 = obj9;
							if (obj8 == null)
							{
								obj7 = obj8;
								reference3 = ref reference4;
								num2 = 34;
								continue;
							}
							goto IL_078e;
						case 39:
							reflectionBagData2.BagName = (string)bagName;
							if (target == ((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).ItemData)
							{
								num2 = 0;
								continue;
							}
							goto IL_0423;
						case 33:
							reference3.<newName>5__2 = Item_ReflectionCardBlueBagGroup.RemoveControlChars((string)(obj7));
							if (!string.Equals(<newName>5__2, target.BagName, (StringComparison)(4)))
							{
								num2 = 37;
								continue;
							}
							goto end_IL_0037;
						case 3:
							obj4 = obj5;
							obj6 = null;
							goto IL_07be;
						case 10:
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 9;
								continue;
							}
							text2 = "修改名称失败";
							goto IL_07ce;
						case 7:
							reference = ref reference2;
							obj3 = null;
							goto IL_076e;
						case 25:
						{
							object obj = obj2;
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							int num6 = 0;
							TraceRt.ViewEnter((302086486));
							UIHelper.ShowTips((string)(obj), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 5:
							{
								networkResult = ((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(eTTask)).GetResult();
								ZoneChessBagRenameResp zoneChessBagRenameResp = ((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->Data;
								if (zoneChessBagRenameResp == null)
								{
									zoneChessBagRenameResp2 = zoneChessBagRenameResp;
									num2 = 30;
								}
								else
								{
									zoneChessBagRenameResp2 = zoneChessBagRenameResp;
									num2 = 38;
								}
								continue;
							}
							IL_078e:
							obj7 = obj8;
							reference3 = ref reference4;
							num2 = 33;
							continue;
							IL_067e:
							num2 = 19;
							continue;
							IL_07ce:
							obj10 = text2;
							num2 = 12;
							continue;
							IL_0830:
							obj2 = text4;
							num2 = 25;
							continue;
							IL_076e:
							obj9 = obj3;
							reference5 = ref reference;
							num2 = 15;
							continue;
							IL_0423:
							num2 = 4;
							continue;
							IL_07be:
							network = obj6;
							obj14 = obj4;
							num2 = 36;
							continue;
							IL_0277:
							num2 = 5;
							continue;
							IL_0814:
							num10 = num7;
							num2 = 13;
							continue;
						}
						bagName = text3;
						reflectionBagData2 = reflectionBagData;
						num2 = 39;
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
					<>8__1 = null;
					<newName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<newName>5__2 = null;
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

		private const int BagNameMaxLength = 8;

		private const string RenameFailTips = "修改名称失败";

		private const int TextSensitiveWord = 900015;

		private UIAlphaController _cardListAlpha;

		private ETCancellationToken _bagUnlockPresentation;

		private int _slotMatchVersion;

		private bool _slotsMatching;

		private const int SlotCount = 5;

		private PooledUIElementCollection<Item_ExpCard_Vary_Slot> _slots;

		private Action<int> _onClickAction;

		private Action<ReflectionBagData> _onRenamed;

		public ReflectionBagData ItemData { get; private set; }

		private bool CanRename
		{
			get
			{
								goto __obf_state_1274_default;
				__obf_state_1274_0:
					if (((Item_ReflectionCardBlueBagGroup)(this)).ItemData != null)
					{
						goto __obf_state_1274_2;
					}
					goto IL_002d;
				__obf_state_1274_default:
					if (_onRenamed != null)
					{
						goto __obf_state_1274_0;
					}
					goto IL_002d;
				__obf_state_1274_2:
					return ((Item_ReflectionCardBlueBagGroup)(this)).ItemData.State == 0;
				__obf_state_1274_3:
					{
						return (byte)(0) != 0;
					}
				IL_002d:
					goto __obf_state_1274_3;


			}
		}

		private string DisplayName
		{
			get
			{
				int num = 2;
				object value = default;
				ReflectionBagData reflectionBagData = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 1:
						if (!string.IsNullOrWhiteSpace((string)value))
						{
							num = 0;
							continue;
						}
						return "中继空间";
					default:
					{
						ReflectionBagData reflectionBagData2 = ((Item_ReflectionCardBlueBagGroup)(this)).ItemData;
						if (reflectionBagData2 == null)
						{
							reflectionBagData = reflectionBagData2;
							num = 3;
						}
						else
						{
							reflectionBagData = reflectionBagData2;
							num = 4;
						}
						continue;
					}
					case 3:
						obj = null;
						break;
					case 4:
						obj = reflectionBagData.BagName;
						break;
					case 0:
						return ((Item_ReflectionCardBlueBagGroup)(this)).ItemData.BagName;
					}
					value = obj;
					num = 1;
				}
			}
		}

		private string PrivilegeBagName
		{
			get
			{
				int num = 4;
				object value = default;
				ReflectionBagData reflectionBagData = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 0:
						if (!string.IsNullOrWhiteSpace((string)value))
						{
							num = 1;
							continue;
						}
						return "中继空间教练特权";
					case 2:
						obj = null;
						break;
					default:
					{
						ReflectionBagData reflectionBagData2 = ((Item_ReflectionCardBlueBagGroup)(this)).ItemData;
						if (reflectionBagData2 == null)
						{
							reflectionBagData = reflectionBagData2;
							num = 2;
						}
						else
						{
							reflectionBagData = reflectionBagData2;
							num = 3;
						}
						continue;
					}
					case 3:
						obj = reflectionBagData.BagName;
						break;
					case 1:
						return ((Item_ReflectionCardBlueBagGroup)(this)).ItemData.BagName;
					}
					value = obj;
					num = 0;
				}
			}
		}

		public void OnRelease()
		{
			((Item_ReflectionCardBlueBagGroup)(this)).ResetBagUnlockPresentation();
			((Item_ReflectionCardBlueBagGroup)(this)).ClearCardSlotMatch();
			((Item_ReflectionCardBlueBagGroup)(this)).ItemData = (ReflectionBagData)(null);
			_onRenamed = null;
			_onClickAction = null;
		}

		protected override void Initialize()
		{
			_slots = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ExpCard_Vary_Slot>((UIBase)(this));
			_cardListAlpha = ((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1UIAnimationAdapter)).GetComponent<UIAlphaController>();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComBtn_SpaceUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickModify)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickUnlockButton)));
		}

		protected override void OnDisable()
		{
			((Item_ReflectionCardBlueBagGroup)(this)).ResetBagUnlockPresentation();
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComBtn_SpaceUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickModify)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickUnlockButton)));
		}

		[AsyncStateMachine(typeof(<PlayBagUnlockAnimationAsync>d__25))]
		public unsafe ETTask PlayBagUnlockAnimationAsync(int bagID)
		{
			<PlayBagUnlockAnimationAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bagID = bagID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal void ResetBagUnlockPresentation()
		{
			int num = 1;
			ETCancellationToken bagUnlockPresentation = default;
			while (true)
			{
				switch (num)
				{
				default:
					bagUnlockPresentation = _bagUnlockPresentation;
					if (bagUnlockPresentation == null)
					{
						return;
					}
					break;
				case 0:
					_bagUnlockPresentation = null;
					((ETCancellationToken)(bagUnlockPresentation)).Cancel();
					Item_ReflectionCardBlueBag.ResetBagUnlockAffiliatedAnimation((UIAnimationAdapter)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1UIAnimationAdapter), (UIAlphaController)(_cardListAlpha), (1908845755));
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static void ShowCardTips(ReflectionBagCardData card, RectTransform cardRect)
		{
			if (card == null)
			{
				return;
			}
			cfg.Board.CChess cChess = default;
						goto __obf_state_1275_default;
			__obf_state_1275_default:
				if (card.ChessID > 0)
				{
					goto __obf_state_1275_0;
				}
				return;
			__obf_state_1275_1:
				cChess = ItemHelper.GetChessCfgByItemID((card.ChessID));
				if (cChess == null)
				{
					return;
				}
				goto __obf_state_1275_3;
			__obf_state_1275_0:
				if ((UnityEngine.Object)(cardRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1275_1;
			__obf_state_1275_3:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
				{
					confID = ((cfg.Board.CChess)(cChess)).Id,
					lv = card.Level,
					rarity = (int)((cfg.Board.CChess)(cChess)).Rarity,
					rt = cardRect,
					ShowStars = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
				}), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		public void SetData(ReflectionBagData bag, int idx, HashSet<int> selectedIds, int remainPoint, Action<ReflectionBagCardData> onCardClick, Action<ReflectionBagCardData, RectTransform> onCardPress, Action<int> onClickAction, Action<ReflectionBagData> onRenamed = null, bool prepareUnlock = false)
		{
			int num;
			if (bag != null)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_00ce;
			IL_00ce:
			num = 9;
			goto IL_000c;
			IL_000c:
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup3 = default;
			int num8 = default;
			bool flag = default;
			ReflectionBagData reflectionBagData = default;
			int? num6 = default;
			ReflectionBagCardData current = default;
			GameObject gameObject4 = default;
			int num4 = default;
			<>c__DisplayClass28_0 CS$<>8__locals11 = default;
			GameObject gameObject2 = default;
			List<ReflectionBagCardData> list2 = default;
			List<ReflectionBagCardData> list = default;
			while (true)
			{
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2;
				int num7;
				int? num2;
				switch (num)
				{
				case 10:
					item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup;
					num7 = 1;
					goto IL_0316;
				case 5:
					((Item_ReflectionCardBlueBagGroupBase)(item_ReflectionCardBlueBagGroup3)).ApplyStateEditor((Item_ReflectionCardBlueBagGroupBase.EEditor)(num8));
					((Item_ReflectionCardBlueBagGroupBase)(this)).ApplyStateShowNumber((Item_ReflectionCardBlueBagGroupBase.EShowNumber)(ExprUtility.Multiply((-1691519837), (0))));
					((Item_ReflectionCardBlueBagGroup)(this)).RefreshRenameState();
					flag = bag.State == 0;
					if (bag.ChessInfoList != null)
					{
						num = 6;
						continue;
					}
					goto IL_05b8;
				case 12:
					((Item_ReflectionCardBlueBagGroup)(this)).ClearCardSlotMatch();
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_ReflectionCardBlueBagGroup)(this)).ItemData = (ReflectionBagData)(null);
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComPrivilegeTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_ReflectionCardBlueBagGroup)(this)).RefreshCommissionOccupy();
					return;
				case 0:
				{
					ReflectionBagData reflectionBagData2 = ((Item_ReflectionCardBlueBagGroup)(this)).ItemData;
					if (reflectionBagData2 == null)
					{
						reflectionBagData = reflectionBagData2;
						num = 2;
					}
					else
					{
						reflectionBagData = reflectionBagData2;
						num = 7;
					}
					continue;
				}
				case 9:
					((Item_ReflectionCardBlueBagGroup)(this)).ResetBagUnlockPresentation();
					goto IL_00c3;
				case 11:
					if (!bag.IsPrivilegeBag)
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (bag.State == 0)
					{
						num = 11;
						continue;
					}
					break;
				case 2:
					num2 = null;
					goto IL_02ec;
				case 3:
					item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup;
					num7 = 0;
					goto IL_0316;
				case 4:
				{
					int? num5 = num6;
					int bagID = bag.BagID;
					if (ExprUtility.And(((num5.GetValueOrDefault() == bagID) ? 1 : 0), (num5.HasValue ? 1 : 0)) == 0)
					{
						break;
					}
					goto IL_00c3;
				}
				case 1:
					((Item_ReflectionCardBlueBagGroup)(this)).ItemData = (ReflectionBagData)(bag);
					_onRenamed = onRenamed;
					((TMP_Text)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ExprUtility.Add((idx), (1)).ToString("D2"));
					((Item_ReflectionCardBlueBagGroup)(this)).RefreshName();
					if (bag.State != 0)
					{
						item_ReflectionCardBlueBagGroup = this;
						num = 10;
					}
					else
					{
						item_ReflectionCardBlueBagGroup = this;
						num = 3;
					}
					continue;
				case 7:
					num2 = reflectionBagData.BagID;
					goto IL_02ec;
				case 6:
					{
						List<ReflectionBagCardData>.Enumerator enumerator = bag.ChessInfoList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0355:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										flag = (byte)(1) != 0;
										goto end_IL_033c;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_033c;
										}
										num = 0;
										continue;
									case 3:
										if (current.ChessID != 0)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0355;
									continue;
									end_IL_033c:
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
						goto IL_05b8;
					}
					IL_03ed:
					while (true)
					{
						GameObject gameObject;
						int num3;
						List<ReflectionBagCardData> list3;
						switch (num)
						{
						case 15:
							((GameObject)(gameObject4)).SetActive((((byte)num4)) != 0);
							((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton)).gameObject)).SetActive((((bag.State == 2) ? ((byte)1) : ((byte)0))) != 0);
							_onClickAction = onClickAction;
							num = ((!flag) ? 4 : 0);
							continue;
						case 14:
							if (_bagUnlockPresentation == null)
							{
								num = 3;
								continue;
							}
							goto IL_04e3;
						case 7:
							CS$<>8__locals11.ctxOnCardPress = ShowCardTips;
							goto IL_0499;
						case 6:
							if (!bag.IsPrivilegeBag)
							{
								num = 1;
								continue;
							}
							break;
						case 9:
							gameObject = gameObject2;
							num3 = ((bag.State == 2) ? 1 : 0);
							goto IL_06bc;
						default:
							if (bag.State == 0)
							{
								num = 6;
								continue;
							}
							break;
						case 11:
							list3 = new List<ReflectionBagCardData>();
							goto IL_06da;
						case 13:
							_bagUnlockPresentation = new ETCancellationToken();
							((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_04e3;
						case 16:
						{
							GameObject gameObject3 = ((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComPrivilegeTipsRectTransform)).gameObject;
							if (bag.IsPrivilegeBag)
							{
								gameObject2 = gameObject3;
								num = 9;
							}
							else
							{
								gameObject2 = gameObject3;
								num = 10;
							}
							continue;
						}
						case 0:
							CS$<>8__locals11 = new <>c__DisplayClass28_0();
							list3 = bag.ChessInfoList;
							if (list3 == null)
							{
								list2 = list3;
								num = 11;
								continue;
							}
							goto IL_06da;
						case 2:
							list = list2;
							CS$<>8__locals11.ctxSelectedIds = selectedIds;
							CS$<>8__locals11.ctxRemainPoint = remainPoint;
							CS$<>8__locals11.ctxOnCardClick = onCardClick;
							CS$<>8__locals11.ctxOnCardPress = onCardPress;
							if (CS$<>8__locals11.ctxOnCardPress == null)
							{
								num = 7;
								continue;
							}
							goto IL_0499;
						case 3:
							((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
							goto IL_04e3;
						case 10:
							gameObject = gameObject2;
							num3 = 0;
							goto IL_06bc;
						case 5:
							((ETTask)(((Item_ReflectionCardBlueBagGroup)(this)).MatchCardSlotsAsync((List<ReflectionBagCardData>)(list), (Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int>)(new Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int>(BindSlot))))).Coroutine();
							goto IL_043d;
						case 4:
							((Item_ReflectionCardBlueBagGroup)(this)).ClearCardSlotMatch();
							goto IL_043d;
						case 1:
							if (_bagUnlockPresentation == null)
							{
								num = 13;
								continue;
							}
							break;
						case 8:
							{
								((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_UIExpCardItem)).SetData((ReflectionBagData)(bag));
								((Item_ReflectionCardBlueBagGroup)(this)).RefreshCommissionOccupy();
								return;
							}
							IL_043d:
							num = 8;
							continue;
							IL_04e3:
							num = 16;
							continue;
							IL_0499:
							num = 5;
							continue;
							IL_06da:
							list2 = list3;
							num = 2;
							continue;
							IL_06bc:
							num4 = num3;
							gameObject4 = gameObject;
							num = 15;
							continue;
						}
						break;
					}
					goto IL_060e;
					IL_02ec:
					num6 = num2;
					num = 4;
					continue;
					IL_00c3:
					num = ((bag == null) ? 12 : 1);
					continue;
					IL_05b8:
					if (prepareUnlock)
					{
						num = 12;
						goto IL_03ed;
					}
					goto IL_060e;
					IL_0316:
					num8 = num7;
					item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup2;
					num = 5;
					continue;
					IL_060e:
					num = 14;
					goto IL_03ed;
				}
				break;
			}
			goto IL_00ce;
		}

		public void SetSelectedCards(ReflectionBagData bag, int idx, List<ReflectionBagCardData> selectedCards, Action<ReflectionBagCardData> onCardClick, Action<ReflectionBagCardData, RectTransform> onCardPress)
		{
			int num = 11;
			<>c__DisplayClass29_0 obj = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2 = default;
			List<ReflectionBagCardData> list = default;
			List<ReflectionBagCardData> collection = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup3 = default;
			int num3 = default;
			<>c__DisplayClass29_0 CS$<>8__locals4 = default;
			Action<ReflectionBagCardData, RectTransform> press = default;
			while (true)
			{
				<>c__DisplayClass29_0 obj2;
				Action<ReflectionBagCardData, RectTransform> action;
				List<ReflectionBagCardData> list2;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup;
				int num2;
				switch (num)
				{
				case 3:
					obj2 = obj;
					action = ShowCardTips;
					goto IL_023a;
				case 7:
					if (bag == null)
					{
						item_ReflectionCardBlueBagGroup2 = this;
						num = 6;
					}
					else
					{
						item_ReflectionCardBlueBagGroup2 = this;
						num = 5;
					}
					break;
				case 4:
					list = new List<ReflectionBagCardData>(collection);
					goto IL_0169;
				case 1:
					list.Add(null);
					goto IL_0169;
				case 12:
					((Item_ReflectionCardBlueBagGroupBase)(item_ReflectionCardBlueBagGroup3)).ApplyStateShowNumber((Item_ReflectionCardBlueBagGroupBase.EShowNumber)(num3));
					((Item_ReflectionCardBlueBagGroup)(this)).RefreshRenameState();
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(1))) != 0);
					list2 = selectedCards;
					if (list2 == null)
					{
						collection = list2;
						num = 0;
						break;
					}
					goto IL_021e;
				case 5:
					item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0202;
				case 2:
					((Item_ReflectionCardBlueBagGroup)(this)).ItemData = (ReflectionBagData)(bag);
					((TMP_Text)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)((idx + (1)).ToString("D2"));
					((Item_ReflectionCardBlueBagGroup)(this)).RefreshName();
					((Item_ReflectionCardBlueBagGroupBase)(this)).ApplyStateEditor((Item_ReflectionCardBlueBagGroupBase.EEditor)(0));
					goto IL_015e;
				case 9:
					obj2 = CS$<>8__locals4;
					action = onCardPress;
					if (action == null)
					{
						press = action;
						obj = obj2;
						num = 3;
						break;
					}
					goto IL_023a;
				default:
					CS$<>8__locals4 = new <>c__DisplayClass29_0();
					CS$<>8__locals4.onCardClick = onCardClick;
					((Item_ReflectionCardBlueBagGroup)(this)).ResetBagUnlockPresentation();
					_onRenamed = null;
					if (bag != null)
					{
						num = 2;
						break;
					}
					goto IL_015e;
				case 0:
					list2 = new List<ReflectionBagCardData>();
					goto IL_021e;
				case 8:
					num = ((list.Count < 5) ? 1 : 9);
					break;
				case 6:
					item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
					num2 = 1;
					goto IL_0202;
				case 10:
					{
						obj.press = press;
						((ETTask)(((Item_ReflectionCardBlueBagGroup)(this)).MatchCardSlotsAsync((List<ReflectionBagCardData>)(list), (Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int>)(new Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int>(BindSlot))))).Coroutine();
						((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_UIExpCardItem)).SetData((ReflectionBagData)(bag));
						((Item_ReflectionCardBlueBagGroup)(this)).RefreshCommissionOccupy();
						return;
					}
					IL_0169:
					num = 8;
					break;
					IL_015e:
					num = 7;
					break;
					IL_0202:
					num3 = num2;
					item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup;
					num = 12;
					break;
					IL_023a:
					press = action;
					obj = obj2;
					num = 10;
					break;
					IL_021e:
					collection = list2;
					num = 4;
					break;
				}
			}
		}

		public void SetAddCard(System.Action onAddCardClick)
		{
			((Item_ReflectionCardBlueBagGroup)(this)).ResetBagUnlockPresentation();
			((Item_ReflectionCardBlueBagGroup)(this)).ClearCardSlotMatch();
			_onRenamed = null;
			((Item_ReflectionCardBlueBagGroupBase)(this)).ApplyStateEditor((Item_ReflectionCardBlueBagGroupBase.EEditor)(0));
			((Item_ReflectionCardBlueBagGroupBase)(this)).ApplyStateShowNumber((Item_ReflectionCardBlueBagGroupBase.EShowNumber)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((Item_ReflectionCardBlueBagGroup)(this)).RefreshRenameState();
			((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComPrivilegeTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
			((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_UIExpCardItem)).SetAddCard((System.Action)(onAddCardClick));
			((Item_ReflectionCardBlueBagGroup)(this)).RefreshCommissionOccupy();
		}

		private void RefreshCommissionOccupy()
		{
			int num = 2;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			Scene scene = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj;
				switch (num)
				{
				case 0:
					num3 = (((ScenarioComponent)(scenarioComponent)).IsChessBagInCommission((((Item_ReflectionCardBlueBagGroup)(this)).ItemData.BagID)) ? 1 : 0);
					goto IL_00c7;
				case 3:
					obj = null;
					goto IL_00ba;
				case 1:
					scenarioComponent = (ScenarioComponent)obj2;
					num = ((((Item_ReflectionCardBlueBagGroup)(this)).ItemData != null && scenarioComponent != null) ? 0 : 6);
					continue;
				case 4:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_00ba;
				case 6:
					num3 = 0;
					goto IL_00c7;
				case 5:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_CommissionRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00c7:
					num2 = num3;
					num = 5;
					continue;
					IL_00ba:
					obj2 = obj;
					num = 1;
					continue;
				}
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
			}
		}

		[AsyncStateMachine(typeof(<MatchCardSlotsAsync>d__32))]
		private unsafe ETTask MatchCardSlotsAsync(List<ReflectionBagCardData> cards, Action<ReflectionBagCardData, Item_ExpCard_Vary_Slot, int> bindSlot)
		{
			<MatchCardSlotsAsync>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cards = cards;
			obj.bindSlot = bindSlot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearCardSlotMatch()
		{
			_slotMatchVersion += 1;
			_slotsMatching = (byte)(0) != 0;
			((PooledUIElementCollection<Item_ExpCard_Vary_Slot>)(_slots)).Clear();
		}

		private void OnClickUnlockButton()
		{
			int num = 0;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Item_ReflectionCardBlueBagGroup)(this)).ItemData != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					return;
				case 3:
				{
					Action<int> onClickAction = _onClickAction;
					if (onClickAction == null)
					{
						action = onClickAction;
						num = 2;
					}
					else
					{
						action = onClickAction;
						num = 1;
					}
					break;
				}
				case 1:
					action(((Item_ReflectionCardBlueBagGroup)(this)).ItemData.BagID);
					return;
				}
			}
		}

		private void RefreshName()
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 5:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (!((Item_ReflectionCardBlueBagGroup)(this)).ItemData.IsPrivilegeBag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 3;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					break;
				}
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((Item_ReflectionCardBlueBagGroup)(this)).PrivilegeBagName;
					goto IL_00c4;
				case 4:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				default:
					if (((Item_ReflectionCardBlueBagGroup)(this)).ItemData == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((Item_ReflectionCardBlueBagGroup)(this)).DisplayName;
					goto IL_00c4;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00c4:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
				}
			}
		}

		private void RefreshRenameState()
		{
			((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_ModifyRectTransform)).gameObject)).SetActive(((((Item_ReflectionCardBlueBagGroup)(this)).CanRename ? ((byte)1) : ((byte)0))) != 0);
			((Selectable)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComBtn_SpaceUIButton)).interactable = ((((Item_ReflectionCardBlueBagGroup)(this)).CanRename ? ((byte)1) : ((byte)0))) != 0;
		}

		private void OnClickModify()
		{
			<>c__DisplayClass37_0 obj = default;
						goto __obf_state_1276_default;
			__obf_state_1276_1:
				if (((Item_ReflectionCardBlueBagGroup)(this)).ItemData == null)
				{
					return;
				}
				goto __obf_state_1276_0;
			__obf_state_1276_default:
				obj = new <>c__DisplayClass37_0();
				obj.<>4__this = this;
				if (!((Item_ReflectionCardBlueBagGroup)(this)).CanRename)
				{
					return;
				}
				goto __obf_state_1276_1;
			__obf_state_1276_0:
				obj.target = ((Item_ReflectionCardBlueBagGroup)(this)).ItemData;
				obj.callback = _onRenamed;
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<SmallPopupPanel, SmallPopupParam>((SmallPopupParam)(new SmallPopupParam
				{
					Mode = (ESmallPopupMode)ExprUtility.Xor((-2097817526), (-2097817525)),
					Background = (ESmallPopupBackground)(1),
					Title = "修改名称",
					MaxLength = 8,
					InitialText = ((Item_ReflectionCardBlueBagGroup)(this)).DisplayName,
					OnInputConfirm = obj.<OnClickModify>b__0
				}), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		private void OnNameConfirm(ReflectionBagData target, Action<ReflectionBagData> callback, string text)
		{
			((ETTask)(((Item_ReflectionCardBlueBagGroup)(this)).RenameAsync((ReflectionBagData)(target), (Action<ReflectionBagData>)(callback), (string)(text)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RenameAsync>d__39))]
		private unsafe ETTask RenameAsync(ReflectionBagData target, Action<ReflectionBagData> callback, string text)
		{
			<RenameAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.target = target;
			obj.callback = callback;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static string RemoveControlChars(string text)
		{
			int num = 1;
			char c = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(text))
					{
						return text;
					}
					break;
				case 0:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								c = text2[num2];
								if (!char.IsControl(c))
								{
									num = 4;
									break;
								}
								goto IL_00c9;
							case 4:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)((c)));
								goto IL_00c9;
							default:
								text2 = text;
								num2 = 0;
								goto IL_00b5;
							case 0:
								num = ((num2 >= text2.Length) ? 5 : 3);
								break;
							case 2:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00b5;
							case 5:
								{
									return utf16ValueStringBuilder.ToString();
								}
								IL_00c9:
								num = 2;
								break;
								IL_00b5:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}
	}
}
