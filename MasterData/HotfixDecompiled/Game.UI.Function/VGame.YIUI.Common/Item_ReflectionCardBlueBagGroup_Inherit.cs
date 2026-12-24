namespace VGame.YIUI.Common
{
	public sealed class Item_ReflectionCardBlueBagGroup_Inherit : Item_ReflectionCardBlueBagGroup_InheritBase, IUIBasePoolable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass38_0
		{
			public int version;

			public Item_ReflectionCardBlueBagGroup_Inherit <>4__this;

			public ReflectionInheritController controller;

			public ReflectionBagData target;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			public Item_ReflectionCardBlueBagGroup_Inherit <>4__this;

			public ETCancellationToken presentation;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayBagUnlockAnimationAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ReflectionCardBlueBagGroup_Inherit <>4__this;

			public int bagID;

			private <>c__DisplayClass44_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00b6;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass44_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.presentation = item_ReflectionCardBlueBagGroup_Inherit._bagUnlockPresentation;
							if (<>8__1.presentation == null)
							{
								goto end_IL_0037;
							}
							goto IL_0048;
						case 1:
							if (((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).BagID == bagID)
							{
								break;
							}
							goto end_IL_0037;
						}
						goto IL_00b6;
						IL_0048:
						num2 = 1;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_00b6:
					try
					{
						num2 = ((num == 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010f;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).u_UIBagState)).PlayUnlockAnimationAsync((bagID), (Func<ETTask>)(new Func<ETTask>(PlayCardListAsync))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_010f;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_010f:
								num2 = 2;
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
								if (item_ReflectionCardBlueBagGroup_Inherit._bagUnlockPresentation == <>8__1.presentation)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).ResetBagUnlockPresentation();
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				[AsyncStateMachine(typeof(<>c__DisplayClass44_0.<<PlayBagUnlockAnimationAsync>g__PlayCardListAsync|0>d))]
				unsafe ETTask PlayCardListAsync()
				{
					<>c__DisplayClass44_0.<<PlayBagUnlockAnimationAsync>g__PlayCardListAsync|0>d obj = default;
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

			public Item_ReflectionCardBlueBagGroup_Inherit <>4__this;

			public string text;

			public int version;

			public ReflectionInheritController controller;

			private string <newName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 28 : 24);
					NetworkResult<ZoneChessBagRenameResp> networkResult = default;
					ZoneChessBagRenameResp zoneChessBagRenameResp = default;
					object bagName = default;
					ReflectionBagData reflectionBagData = default;
					ETTask<NetworkResult<ZoneChessBagRenameResp>> eTTask = default;
					NetworkComponent networkComponent = default;
					object obj7 = default;
					ref <RenameAsync>d__39 reference5 = default;
					Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit6 = default;
					object obj6 = default;
					Scene scene = default;
					int num6 = default;
					int? num9 = default;
					ref <RenameAsync>d__39 reference4 = default;
					Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit5 = default;
					object obj5 = default;
					RetInfo retInfo2 = default;
					ref <RenameAsync>d__39 reference = default;
					Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2 = default;
					object obj = default;
					while (true)
					{
						ReflectionBagData reflectionBagData2;
						string text2;
						int? num3;
						ref <RenameAsync>d__39 reference2;
						Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit3;
						object obj2;
						object obj3;
						ref <RenameAsync>d__39 reference3;
						Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit4;
						object obj4;
						switch (num2)
						{
						case 4:
						{
							ZoneChessBagRenameResp zoneChessBagRenameResp2 = ((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->Data;
							if (zoneChessBagRenameResp2 == null)
							{
								zoneChessBagRenameResp = zoneChessBagRenameResp2;
								num2 = 7;
							}
							else
							{
								zoneChessBagRenameResp = zoneChessBagRenameResp2;
								num2 = 8;
							}
							continue;
						}
						case 20:
							reflectionBagData2 = target;
							text2 = ((ZoneChessBagRenameResp)(((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->Data)).Name;
							if (text2 == null)
							{
								bagName = text2;
								reflectionBagData = reflectionBagData2;
								num2 = 11;
								continue;
							}
							goto IL_05b4;
						default:
							if (target == null)
							{
								break;
							}
							num2 = 15;
							continue;
						case 28:
							eTTask = (ETTask<NetworkResult<ZoneChessBagRenameResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025a;
						case 7:
							num3 = null;
							goto IL_0588;
						case 2:
							networkComponent = (NetworkComponent)obj7;
							num2 = ((networkComponent == null) ? 6 : 25);
							continue;
						case 23:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(eTTask)).GetResult();
							if (version != item_ReflectionCardBlueBagGroup_Inherit._bindingVersion)
							{
								break;
							}
							num2 = 10;
							continue;
						case 25:
						{
							ZoneChessBagRenameReq zoneChessBagRenameReq = new ZoneChessBagRenameReq();
							((ZoneChessBagRenameReq)(zoneChessBagRenameReq)).BagSlot = (target.BagID);
							((ZoneChessBagRenameReq)(zoneChessBagRenameReq)).Name = (string)(<newName>5__2);
							ZoneChessBagRenameReq zoneChessBagRenameReq2 = zoneChessBagRenameReq;
							eTTask = ((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneChessBagRenameResp>(((uint)(51425283)), (IMsg)(zoneChessBagRenameReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagRenameResp>>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_025a;
						}
						case 10:
							if (controller != item_ReflectionCardBlueBagGroup_Inherit._controller)
							{
								break;
							}
							num2 = 12;
							continue;
						case 19:
							reference2 = ref reference5;
							item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit6;
							obj2 = ((string)obj6).Trim();
							goto IL_04f0;
						case 3:
							obj3 = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0542;
						case 16:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 13;
							}
							else
							{
								scene = clientScene;
								num2 = 3;
							}
							continue;
						}
						case 17:
							num6 = num9 ?? -1;
							num2 = 0;
							continue;
						case 11:
							reflectionBagData2 = reflectionBagData;
							text2 = <newName>5__2;
							goto IL_05b4;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							reference4.<newName>5__2 = ((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit5)).RemoveControlChars((string)(obj5));
							if (string.Equals(<newName>5__2, target.BagName, (StringComparison)(4)))
							{
								break;
							}
							num2 = 16;
							continue;
						case 15:
						{
							string text = this.text;
							if (text == null)
							{
								obj6 = text;
								item_ReflectionCardBlueBagGroup_Inherit6 = item_ReflectionCardBlueBagGroup_Inherit;
								reference5 = ref this;
								num2 = 5;
							}
							else
							{
								obj6 = text;
								item_ReflectionCardBlueBagGroup_Inherit6 = item_ReflectionCardBlueBagGroup_Inherit;
								reference5 = ref this;
								num2 = 19;
							}
							continue;
						}
						case 12:
							if (((NetworkResult<ZoneChessBagRenameResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 4;
								continue;
							}
							goto IL_0483;
						case 5:
							reference2 = ref reference5;
							item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit6;
							obj2 = null;
							goto IL_04f0;
						case 6:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((366322307));
							UIHelper.ShowTips((string)("修改名称失败"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							reference3 = ref reference4;
							item_ReflectionCardBlueBagGroup_Inherit4 = item_ReflectionCardBlueBagGroup_Inherit5;
							obj4 = string.Empty;
							goto IL_0514;
						case 22:
							num3 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_0588;
						case 0:
							if (num6 == 0)
							{
								num2 = 20;
								continue;
							}
							goto IL_0483;
						case 21:
						{
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((63914859));
							UIHelper.ShowTips((string)("修改名称失败"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							break;
						}
						case 9:
							reference3 = ref reference;
							item_ReflectionCardBlueBagGroup_Inherit4 = item_ReflectionCardBlueBagGroup_Inherit2;
							obj4 = obj;
							if (obj4 == null)
							{
								obj5 = obj4;
								item_ReflectionCardBlueBagGroup_Inherit5 = item_ReflectionCardBlueBagGroup_Inherit4;
								reference4 = ref reference3;
								num2 = 1;
								continue;
							}
							goto IL_0514;
						case 13:
							obj3 = null;
							goto IL_0542;
						case 27:
							num3 = null;
							goto IL_0588;
						case 8:
						{
							RetInfo retInfo = ((ZoneChessBagRenameResp)(zoneChessBagRenameResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 27;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 22;
							}
							continue;
						}
						case 18:
							{
								reflectionBagData.BagName = (string)bagName;
								((ReflectionInheritController)(controller)).UpdateBagName((target.BagID), (string)(target.BagName));
								break;
							}
							IL_04f0:
							obj = obj2;
							item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
							reference = ref reference2;
							num2 = 9;
							continue;
							IL_025a:
							num2 = 23;
							continue;
							IL_0514:
							obj5 = obj4;
							item_ReflectionCardBlueBagGroup_Inherit5 = item_ReflectionCardBlueBagGroup_Inherit4;
							reference4 = ref reference3;
							num2 = 26;
							continue;
							IL_0483:
							num2 = 21;
							continue;
							IL_05b4:
							bagName = text2;
							reflectionBagData = reflectionBagData2;
							num2 = 18;
							continue;
							IL_0588:
							num9 = num3;
							num2 = 17;
							continue;
							IL_0542:
							obj7 = obj3;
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
					<newName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private CanvasGroup _canvasGroup;

		private ReflectionInheritController _controller;

		private bool _bound;

		private bool _interactable;

		private int _bindingVersion;

		private UIAlphaController _cardListAlpha;

		private ETCancellationToken _bagUnlockPresentation;

		private const int BagNameMaxLength = 8;

		private const string RenameFailTips = "修改名称失败";

		public int BagID { get; private set; } = -1;

		public bool IsUnlocked { get; private set; }

		public ReflectionBagData ItemData { get; private set; }

		private string DisplayName
		{
			get
			{
				int num = 0;
				ReflectionBagData reflectionBagData = default;
				object value = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 4:
						obj = reflectionBagData.BagName;
						goto IL_007c;
					case 3:
						obj = null;
						goto IL_007c;
					case 2:
						if (!string.IsNullOrWhiteSpace((string)value))
						{
							num = 1;
							continue;
						}
						return "中继空间";
					case 1:
						{
							return ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.BagName;
						}
						IL_007c:
						value = obj;
						num = 2;
						continue;
					}
					ReflectionBagData reflectionBagData2 = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData;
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
				}
			}
		}

		private string PrivilegeBagName
		{
			get
			{
				int num = 1;
				object value = default;
				ReflectionBagData reflectionBagData2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 2:
						if (!string.IsNullOrWhiteSpace((string)value))
						{
							num = 4;
							continue;
						}
						return "中继空间教练特权";
					case 0:
						obj = null;
						break;
					case 4:
						return ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.BagName;
					case 3:
						obj = reflectionBagData2.BagName;
						break;
					default:
					{
						ReflectionBagData reflectionBagData = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData;
						if (reflectionBagData == null)
						{
							reflectionBagData2 = reflectionBagData;
							num = 0;
						}
						else
						{
							reflectionBagData2 = reflectionBagData;
							num = 3;
						}
						continue;
					}
					}
					value = obj;
					num = 2;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 2;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2;
				CanvasGroup canvasGroup2;
				switch (num)
				{
				case 1:
					item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
					goto IL_0062;
				default:
					((UIBase)(this)).Initialize();
					item_ReflectionCardBlueBagGroup_Inherit2 = this;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>();
					if ((object)canvasGroup2 == null)
					{
						canvasGroup = canvasGroup2;
						item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
						num = 1;
						break;
					}
					goto IL_0062;
				case 0:
					{
						item_ReflectionCardBlueBagGroup_Inherit._canvasGroup = canvasGroup;
						_cardListAlpha = ((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListUIAnimationAdapter)).GetComponent<UIAlphaController>();
						return;
					}
					IL_0062:
					canvasGroup = canvasGroup2;
					item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
					num = 0;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).SetInputEnabled(((_interactable ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnDisable()
		{
			switch (0)
			{
			default:
			{
				((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ResetBagUnlockPresentation();
				List<Item_ExpCard_Record_Slot>.Enumerator enumerator = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
						((Item_ExpCard_Record_Slot)(enumerator.Current)).SetInputEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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

		protected override void OnDestroy()
		{
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).Release();
			((UIBase)(this)).OnDestroy();
		}

		public void Render(ReflectionInheritBagData data, int index, ReflectionInheritController controller, bool interactable)
		{
			int num = 23;
			int num5 = default;
			int num25 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit4 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot12 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot11 = default;
			ReflectionInheritEntryData reflectionInheritEntryData7 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit8 = default;
			object obj2 = default;
			int num15 = default;
			int num13 = default;
			ReflectionInheritController reflectionInheritController2 = default;
			int num11 = default;
			ReflectionInheritEntryData reflectionInheritEntryData4 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot8 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot6 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			GameObject gameObject3 = default;
			int num23 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit7 = default;
			int num21 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit9 = default;
			int num24 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot10 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot9 = default;
			ReflectionInheritEntryData reflectionInheritEntryData5 = default;
			int num20 = default;
			ReflectionInheritController reflectionInheritController3 = default;
			int num19 = default;
			int num18 = default;
			int num17 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot14 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot16 = default;
			int num26 = default;
			object obj6 = default;
			ReflectionInheritEntryData reflectionInheritEntryData6 = default;
			object obj5 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit6 = default;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot4 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj3 = default;
			GameObject gameObject2 = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				int num4;
				int num6;
				object obj4;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit3;
				int num3;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot13;
				int num22;
				GameObject gameObject;
				int num9;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot3;
				ReflectionInheritEntryData reflectionInheritEntryData;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit5;
				object obj;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit;
				int num2;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot5;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot7;
				ReflectionInheritEntryData reflectionInheritEntryData3;
				int num10;
				ReflectionInheritController reflectionInheritController;
				int num12;
				int num14;
				int num16;
				switch (num)
				{
				case 27:
					num4 = num5;
					num6 = data.BagID;
					goto IL_04ef;
				case 34:
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ResetBagUnlockPresentation();
					_bindingVersion += 1;
					goto IL_00b4;
				case 29:
					obj4 = data.Slots[num25];
					goto IL_05af;
				case 24:
					_bound = data != null;
					_controller = controller;
					if (data == null)
					{
						item_ReflectionCardBlueBagGroup_Inherit4 = this;
						num = 31;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit4 = this;
						num = 5;
					}
					break;
				case 5:
					item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit4;
					num3 = data.BagID;
					goto IL_0518;
				case 20:
				{
					Item_ExpCard_Record_Slot item_ExpCard_Record_Slot17 = item_ExpCard_Record_Slot12;
					Item_ExpCard_Record_Slot item_ExpCard_Record_Slot18 = item_ExpCard_Record_Slot11;
					ReflectionInheritEntryData reflectionInheritEntryData9 = reflectionInheritEntryData7;
					ReflectionInheritCardTag reflectionInheritCardTag = ((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit8)).GetDisplayTag((ReflectionInheritCardData)(obj2));
					int num27 = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).BagID;
					int num28 = num25;
					if (interactable)
					{
						num15 = num28;
						num13 = num27;
						reflectionInheritController2 = controller;
						num11 = (int)reflectionInheritCardTag;
						reflectionInheritEntryData4 = reflectionInheritEntryData9;
						item_ExpCard_Record_Slot8 = item_ExpCard_Record_Slot18;
						item_ExpCard_Record_Slot6 = item_ExpCard_Record_Slot17;
						num = 19;
					}
					else
					{
						num15 = num28;
						num13 = num27;
						reflectionInheritController2 = controller;
						num11 = (int)reflectionInheritCardTag;
						reflectionInheritEntryData4 = reflectionInheritEntryData9;
						item_ExpCard_Record_Slot8 = item_ExpCard_Record_Slot18;
						item_ExpCard_Record_Slot6 = item_ExpCard_Record_Slot17;
						num = 4;
					}
					break;
				}
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text = (index + (1)).ToString("D2");
					goto IL_056a;
				case 22:
					((GameObject)(gameObject3)).SetActive((((byte)num23)) != 0);
					num25 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04c0;
				case 21:
					((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit7)).IsUnlocked = (((byte)num21)) != 0;
					if (!((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
					{
						num = 17;
						break;
					}
					goto IL_03af;
				case 9:
					((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit9)).BagID = (num24);
					if (data != null)
					{
						item_ReflectionCardBlueBagGroup_Inherit2 = this;
						num = 7;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit2 = this;
						num = 33;
					}
					break;
				case 1:
				{
					Item_ExpCard_Record_Slot item_ExpCard_Record_Slot19 = item_ExpCard_Record_Slot10;
					((Item_ExpCard_Record_Slot)(item_ExpCard_Record_Slot9)).Render((ReflectionInheritEntryData)(reflectionInheritEntryData5), (ReflectionInheritCardTag)(num20), (ReflectionInheritController)(reflectionInheritController3), (num19), (num18), (((byte)num17)) != 0);
					if (_bound)
					{
						item_ExpCard_Record_Slot14 = item_ExpCard_Record_Slot19;
						num = 16;
					}
					else
					{
						item_ExpCard_Record_Slot14 = item_ExpCard_Record_Slot19;
						num = 6;
					}
					break;
				}
				case 26:
					((UIBase)(item_ExpCard_Record_Slot16)).SetActive((((byte)num26)) != 0);
					num25 += 1;
					goto IL_04c0;
				case 8:
				{
					int num29 = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).BagID;
					if (data == null)
					{
						num5 = num29;
						num = 32;
					}
					else
					{
						num5 = num29;
						num = 27;
					}
					break;
				}
				case 10:
				{
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData = (ReflectionBagData)(((Item_ReflectionCardBlueBagGroup_Inherit)(this)).GetReflectionBagDataFromInherit((ReflectionInheritBagData)(data), (5)));
					TextMeshProUGUI textMeshProUGUI4 = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (!_bound)
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 14;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 3;
					}
					break;
				}
				case 13:
					if (obj6 != null)
					{
						num = 11;
						break;
					}
					goto IL_018e;
				case 6:
					item_ExpCard_Record_Slot13 = item_ExpCard_Record_Slot14;
					num22 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_065e;
				case 15:
					if (num25 >= ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList.Count)
					{
						num = 2;
						break;
					}
					obj6 = data?.Slots;
					num = 13;
					break;
				case 25:
				{
					reflectionInheritEntryData6 = (ReflectionInheritEntryData)obj5;
					Item_ExpCard_Record_Slot item_ExpCard_Record_Slot15 = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList[num25];
					ReflectionInheritEntryData reflectionInheritEntryData8 = reflectionInheritEntryData6;
					if (reflectionInheritEntryData6 == null)
					{
						item_ReflectionCardBlueBagGroup_Inherit6 = this;
						reflectionInheritEntryData2 = reflectionInheritEntryData8;
						item_ExpCard_Record_Slot4 = item_ExpCard_Record_Slot15;
						item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot15;
						num = 28;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit6 = this;
						reflectionInheritEntryData2 = reflectionInheritEntryData8;
						item_ExpCard_Record_Slot4 = item_ExpCard_Record_Slot15;
						item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot15;
						num = 35;
					}
					break;
				}
				case 11:
					if (num25 < data.Slots.Count)
					{
						num = 29;
						break;
					}
					goto IL_018e;
				case 0:
				{
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj3);
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).RefreshName();
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).RefreshBagTag();
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).RefreshBagState();
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComPrivilegeTipsRectTransform)).gameObject;
					if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.IsPrivilegeBag)
					{
						gameObject2 = gameObject4;
						num = 12;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 18;
					}
					break;
				}
				case 12:
					gameObject = gameObject2;
					num9 = ((((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.State == 2) ? 1 : 0);
					goto IL_0593;
				case 16:
					item_ExpCard_Record_Slot13 = item_ExpCard_Record_Slot14;
					num22 = (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? 1 : 0);
					goto IL_065e;
				case 35:
					item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
					item_ExpCard_Record_Slot3 = item_ExpCard_Record_Slot4;
					reflectionInheritEntryData = reflectionInheritEntryData2;
					item_ReflectionCardBlueBagGroup_Inherit5 = item_ReflectionCardBlueBagGroup_Inherit6;
					obj = reflectionInheritEntryData6.Card;
					goto IL_05e2;
				case 14:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_056a;
				case 33:
					item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
					num2 = 0;
					goto IL_0541;
				case 4:
					item_ExpCard_Record_Slot5 = item_ExpCard_Record_Slot6;
					item_ExpCard_Record_Slot7 = item_ExpCard_Record_Slot8;
					reflectionInheritEntryData3 = reflectionInheritEntryData4;
					num10 = num11;
					reflectionInheritController = reflectionInheritController2;
					num12 = num13;
					num14 = num15;
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0629;
				case 19:
					item_ExpCard_Record_Slot5 = item_ExpCard_Record_Slot6;
					item_ExpCard_Record_Slot7 = item_ExpCard_Record_Slot8;
					reflectionInheritEntryData3 = reflectionInheritEntryData4;
					num10 = num11;
					reflectionInheritController = reflectionInheritController2;
					num12 = num13;
					num14 = num15;
					num16 = (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? 1 : 0);
					goto IL_0629;
				case 32:
					num4 = num5;
					num6 = -1;
					goto IL_04ef;
				case 28:
					item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
					item_ExpCard_Record_Slot3 = item_ExpCard_Record_Slot4;
					reflectionInheritEntryData = reflectionInheritEntryData2;
					item_ReflectionCardBlueBagGroup_Inherit5 = item_ReflectionCardBlueBagGroup_Inherit6;
					obj = null;
					goto IL_05e2;
				case 18:
					gameObject = gameObject2;
					num9 = 0;
					goto IL_0593;
				case 30:
					if (num7 == num8)
					{
						goto IL_00b4;
					}
					goto IL_00ef;
				default:
					if (_controller == controller)
					{
						num = 8;
						break;
					}
					goto IL_00ef;
				case 17:
					((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ResetBagUnlockPresentation();
					goto IL_03af;
				case 31:
					item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit4;
					num3 = -1;
					goto IL_0518;
				case 7:
					item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
					num2 = (data.Unlocked ? 1 : 0);
					goto IL_0541;
				case 2:
					{
						((Item_ReflectionCardBlueBagGroup_Inherit)(this)).SetInputEnabled(((interactable ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00ef:
					num = 34;
					break;
					IL_0629:
					num17 = num16;
					num18 = num14;
					num19 = num12;
					reflectionInheritController3 = reflectionInheritController;
					num20 = num10;
					reflectionInheritEntryData5 = reflectionInheritEntryData3;
					item_ExpCard_Record_Slot9 = item_ExpCard_Record_Slot7;
					item_ExpCard_Record_Slot10 = item_ExpCard_Record_Slot5;
					num = 1;
					break;
					IL_0541:
					num21 = num2;
					item_ReflectionCardBlueBagGroup_Inherit7 = item_ReflectionCardBlueBagGroup_Inherit;
					num = 21;
					break;
					IL_05e2:
					obj2 = obj;
					item_ReflectionCardBlueBagGroup_Inherit8 = item_ReflectionCardBlueBagGroup_Inherit5;
					reflectionInheritEntryData7 = reflectionInheritEntryData;
					item_ExpCard_Record_Slot11 = item_ExpCard_Record_Slot3;
					item_ExpCard_Record_Slot12 = item_ExpCard_Record_Slot;
					num = 20;
					break;
					IL_0593:
					num23 = num9;
					gameObject3 = gameObject;
					num = 22;
					break;
					IL_04ef:
					num8 = num6;
					num7 = num4;
					num = 30;
					break;
					IL_05af:
					obj5 = obj4;
					num = 25;
					break;
					IL_03af:
					num = 10;
					break;
					IL_056a:
					obj3 = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 0;
					break;
					IL_04c0:
					num = 15;
					break;
					IL_065e:
					num26 = num22;
					item_ExpCard_Record_Slot16 = item_ExpCard_Record_Slot13;
					num = 26;
					break;
					IL_018e:
					obj4 = null;
					goto IL_05af;
					IL_00b4:
					num = 24;
					break;
					IL_0518:
					num24 = num3;
					item_ReflectionCardBlueBagGroup_Inherit9 = item_ReflectionCardBlueBagGroup_Inherit3;
					num = 9;
					break;
				}
			}
		}

		private void RefreshBagState()
		{
						goto __obf_state_1277_default;
			__obf_state_1277_default:
				((Item_ReflectionCardBlueBag)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIBagState)).SetData((ReflectionBagData)(((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData));
				if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
				{
					goto __obf_state_1277_2;
				}
				goto IL_0065;
			__obf_state_1277_1:
				((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListRectTransform)).gameObject)).SetActive(((((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_002e;
			__obf_state_1277_2:
				if (_bagUnlockPresentation != null)
				{
					goto IL_002e;
				}
				goto IL_0065;
			__obf_state_1277_0:
				{
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComUnlockRectTransform)).gameObject)).SetActive(((((((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_002e:
				goto __obf_state_1277_0;
			IL_0065:
				goto __obf_state_1277_1;


		}

		private void RefreshBagTag()
		{
			int num = 1;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit3 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit5 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit4 = default;
			int num4 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			int num2 = default;
			while (true)
			{
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2;
				int num3;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit6;
				int num5;
				switch (num)
				{
				case 4:
					item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
					num3 = 0;
					goto IL_00b1;
				case 0:
					item_ReflectionCardBlueBagGroup_Inherit6 = item_ReflectionCardBlueBagGroup_Inherit5;
					num5 = 0;
					goto IL_00d8;
				default:
					if (!_bound)
					{
						item_ReflectionCardBlueBagGroup_Inherit3 = this;
						num = 3;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit3 = this;
						num = 4;
					}
					break;
				case 2:
					item_ReflectionCardBlueBagGroup_Inherit6 = item_ReflectionCardBlueBagGroup_Inherit5;
					num5 = 1;
					goto IL_00d8;
				case 6:
					((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit4)).ApplyStateBagTag_ShowNumber((Item_ReflectionCardBlueBagGroup_InheritBase.EBagTag_ShowNumber)(num4));
					if (!((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
					{
						item_ReflectionCardBlueBagGroup_Inherit5 = this;
						num = 2;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit5 = this;
						num = 0;
					}
					break;
				case 3:
					item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
					num3 = 1;
					goto IL_00b1;
				case 5:
					{
						((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).ApplyStateBagTag_Editor((Item_ReflectionCardBlueBagGroup_InheritBase.EBagTag_Editor)(num2));
						return;
					}
					IL_00d8:
					num2 = num5;
					item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit6;
					num = 5;
					break;
					IL_00b1:
					num4 = num3;
					item_ReflectionCardBlueBagGroup_Inherit4 = item_ReflectionCardBlueBagGroup_Inherit2;
					num = 6;
					break;
				}
			}
		}

		private void RefreshName()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					return;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).PrivilegeBagName;
					goto IL_00d0;
				case 5:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (!((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.IsPrivilegeBag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 3;
					}
					break;
				}
				case 0:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).DisplayName;
					goto IL_00d0;
				default:
					{
						if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData == null)
						{
							return;
						}
						num = 0;
						break;
					}
					IL_00d0:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					break;
				}
			}
		}

		public void SetInputEnabled(bool enabled)
		{
			int num = 1;
			bool flag = default;
			int num5 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot2 = default;
			int num3 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					((CanvasGroup)(_canvasGroup)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((CanvasGroup)(_canvasGroup)).blocksRaycasts = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_002a;
				case 5:
					num4 = (_bound ? 1 : 0);
					goto IL_00cc;
				case 2:
					num4 = 0;
					goto IL_00cc;
				default:
					_interactable = enabled;
					num = ((!enabled) ? 2 : 5);
					break;
				case 3:
					flag = (byte)num5 != 0;
					if ((UnityEngine.Object)(_canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_002a;
				case 0:
					if (((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					{
						List<Item_ExpCard_Record_Slot>.Enumerator enumerator = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									Item_ExpCard_Record_Slot item_ExpCard_Record_Slot;
									int num2;
									switch (num)
									{
									default:
									{
										Item_ExpCard_Record_Slot current = enumerator.Current;
										if (flag)
										{
											item_ExpCard_Record_Slot2 = current;
											num = 1;
										}
										else
										{
											item_ExpCard_Record_Slot2 = current;
											num = 3;
										}
										continue;
									}
									case 1:
										item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
										num2 = (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? 1 : 0);
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 2:
										goto end_IL_00f1;
									case 3:
										item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
										num2 = 0;
										break;
									}
									num3 = num2;
									item_ExpCard_Record_Slot3 = item_ExpCard_Record_Slot;
									num = 2;
									continue;
									end_IL_00f1:
									break;
								}
								((Item_ExpCard_Record_Slot)(item_ExpCard_Record_Slot3)).SetInputEnabled((((byte)num3)) != 0);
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
					IL_00cc:
					num5 = num4;
					num = 3;
					break;
					IL_002a:
					num = 0;
					break;
				}
			}
		}

		public void OnRelease()
		{
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).Release();
		}

		private void Release()
		{
			switch (0)
			{
			}
			_bindingVersion = ExprUtility.Add((_bindingVersion), (1));
			_bound = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_controller = null;
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData = (ReflectionBagData)(null);
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).BagID = (-1);
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked = (((byte)(0))) != 0;
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ResetBagUnlockPresentation();
			((Item_ReflectionCardBlueBagGroup_Inherit)(this)).SetInputEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			List<Item_ExpCard_Record_Slot>.Enumerator enumerator = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0109:
					int num = 1;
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
							goto end_IL_00d1;
						}
						((Item_ExpCard_Record_Slot)(enumerator.Current)).Release();
						goto IL_0109;
						continue;
						end_IL_00d1:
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
			((TMP_Text)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(string.Empty);
			((TMP_Text)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(string.Empty);
		}

		protected override void OnEventUnlockBagAction()
		{
			int num = 3;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
					{
						return;
					}
					num = 5;
					break;
				case 7:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 0;
					}
					else
					{
						reflectionInheritController = controller;
						num = 6;
					}
					break;
				}
				default:
					if (!_interactable)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (_bound)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				case 4:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((500404165), (-1316771089))));
					UIHelper.ShowTips((string)("解锁需要开启特权背包"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					num = (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData.IsPrivilegeBag ? 4 : 7);
					break;
				case 6:
					((ReflectionInheritController)(reflectionInheritController)).Unlock((((Item_ReflectionCardBlueBagGroup_Inherit)(this)).BagID));
					return;
				}
			}
		}

		protected override void OnEventReNameBagAction()
		{
						goto __obf_state_1278_default;
			__obf_state_1278_default:
				if (_interactable)
				{
					goto __obf_state_1278_1;
				}
				return;
			__obf_state_1278_2:
				if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
				{
					goto __obf_state_1278_3;
				}
				return;
			__obf_state_1278_1:
				if (_bound)
				{
					goto __obf_state_1278_2;
				}
				return;
			__obf_state_1278_3:
				((Item_ReflectionCardBlueBagGroup_Inherit)(this)).OnClickModify();
				return;


		}

		private void OnClickModify()
		{
			<>c__DisplayClass38_0 CS$<>8__locals12 = default;
						goto __obf_state_1279_default;
			__obf_state_1279_1:
				if (_controller != null)
				{
					goto __obf_state_1279_3;
				}
				return;
			__obf_state_1279_default:
				CS$<>8__locals12 = new <>c__DisplayClass38_0();
				CS$<>8__locals12.<>4__this = this;
				if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked)
				{
					goto __obf_state_1279_2;
				}
				return;
			__obf_state_1279_2:
				if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData != null)
				{
					goto __obf_state_1279_1;
				}
				return;
			__obf_state_1279_3:
				CS$<>8__locals12.target = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).ItemData;
				CS$<>8__locals12.controller = _controller;
				CS$<>8__locals12.version = _bindingVersion;
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<SmallPopupPanel, SmallPopupParam>((SmallPopupParam)(new SmallPopupParam
				{
					Mode = (ESmallPopupMode)(1),
					Background = (ESmallPopupBackground)(1),
					Title = "修改名称",
					MaxLength = 8,
					InitialText = ((Item_ReflectionCardBlueBagGroup_Inherit)(this)).DisplayName,
					OnInputConfirm = ConfirmName
				}), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RenameAsync>d__39))]
		private unsafe ETTask RenameAsync(ReflectionBagData target, ReflectionInheritController controller, int version, string text)
		{
			<RenameAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.target = target;
			obj.controller = controller;
			obj.version = version;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe string RemoveControlChars(string text)
		{
			int num = 1;
			string text2 = default;
			int num2 = default;
			char c = default;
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
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								text2 = text;
								num2 = 0;
								goto IL_00b3;
							case 5:
								num2 += 1;
								goto IL_00b3;
							case 1:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)((c)));
								goto IL_00e5;
							case 3:
								c = text2[num2];
								if (!char.IsControl(c))
								{
									num = 1;
									break;
								}
								goto IL_00e5;
							case 0:
								num = ((num2 >= text2.Length) ? 4 : 3);
								break;
							case 4:
								{
									return utf16ValueStringBuilder.ToString();
								}
								IL_00b3:
								num = 0;
								break;
								IL_00e5:
								num = 5;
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

		private ReflectionInheritCardTag GetDisplayTag(ReflectionInheritCardData card)
		{
			int num = ((card != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (ReflectionInheritCardTag)(0);
				case 0:
					num = (card.IsOriginal ? 3 : 2);
					break;
				case 3:
					return (ReflectionInheritCardTag)(0);
				case 2:
					if (!card.ReplacedOriginal)
					{
						return (ReflectionInheritCardTag)2;
					}
					return (ReflectionInheritCardTag)3;
				case 1:
					num = (card.UpgradeClientInstanceID.HasValue ? 5 : 0);
					break;
				case 5:
					return (ReflectionInheritCardTag)(4);
				}
			}
		}

		private ReflectionBagData GetReflectionBagDataFromInherit(ReflectionInheritBagData bag, int maxCount = 5)
		{
			if (bag == null)
			{
				return null;
			}
			int num = 13;
			List<ReflectionBagCardData> list5 = default;
			ReflectionBagCardData reflectionBagCardData8 = default;
			ReflectionBagCardData reflectionBagCardData10 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			int num5 = default;
			List<ReflectionBagCardData> list3 = default;
			ReflectionBagCardData reflectionBagCardData6 = default;
			ReflectionBagCardData reflectionBagCardData5 = default;
			int chessID = default;
			ReflectionBagData reflectionBagData3 = default;
			ReflectionBagData reflectionBagData2 = default;
			List<ReflectionBagCardData> list2 = default;
			ReflectionBagCardData reflectionBagCardData2 = default;
			ReflectionBagCardData reflectionBagCardData4 = default;
			object obj2 = default;
			ReflectionBagData reflectionBagData6 = default;
			List<ReflectionBagCardData> list7 = default;
			ReflectionBagCardData reflectionBagCardData13 = default;
			ReflectionBagCardData reflectionBagCardData12 = default;
			int level = default;
			ReflectionBagData reflectionBagData8 = default;
			ReflectionBagData reflectionBagData7 = default;
			int state = default;
			while (true)
			{
				List<ReflectionBagCardData> list4;
				ReflectionBagCardData reflectionBagCardData7;
				ReflectionBagCardData reflectionBagCardData9;
				int num4;
				object obj;
				ReflectionBagData reflectionBagData4;
				ReflectionBagData reflectionBagData5;
				int num3;
				List<ReflectionBagCardData> list;
				ReflectionBagCardData reflectionBagCardData;
				ReflectionBagCardData reflectionBagCardData3;
				int num2;
				switch (num)
				{
				case 12:
					list4 = list5;
					reflectionBagCardData7 = reflectionBagCardData8;
					reflectionBagCardData9 = reflectionBagCardData10;
					num4 = reflectionInheritCardData.Level;
					goto IL_026e;
				case 9:
					obj = bag.Slots[num5].Card;
					goto IL_020a;
				case 8:
				{
					List<ReflectionBagCardData> list6 = list3;
					ReflectionBagCardData reflectionBagCardData11 = reflectionBagCardData6;
					reflectionBagCardData5.ChessID = chessID;
					if (reflectionInheritCardData == null)
					{
						reflectionBagCardData10 = reflectionBagCardData11;
						reflectionBagCardData8 = reflectionBagCardData11;
						list5 = list6;
						num = 10;
					}
					else
					{
						reflectionBagCardData10 = reflectionBagCardData11;
						reflectionBagCardData8 = reflectionBagCardData11;
						list5 = list6;
						num = 12;
					}
					break;
				}
				case 11:
					reflectionBagData4 = reflectionBagData3;
					reflectionBagData5 = reflectionBagData2;
					num3 = 2;
					goto IL_01f9;
				case 1:
					list = list2;
					reflectionBagCardData = reflectionBagCardData2;
					reflectionBagCardData3 = reflectionBagCardData4;
					num2 = reflectionInheritCardData.ChessID;
					goto IL_0239;
				case 0:
				{
					reflectionInheritCardData = (ReflectionInheritCardData)obj2;
					List<ReflectionBagCardData> chessInfoList = reflectionBagData6.ChessInfoList;
					ReflectionBagCardData reflectionBagCardData14 = new ReflectionBagCardData();
					if (reflectionInheritCardData == null)
					{
						reflectionBagCardData4 = reflectionBagCardData14;
						reflectionBagCardData2 = reflectionBagCardData14;
						list2 = chessInfoList;
						num = 7;
					}
					else
					{
						reflectionBagCardData4 = reflectionBagCardData14;
						reflectionBagCardData2 = reflectionBagCardData14;
						list2 = chessInfoList;
						num = 1;
					}
					break;
				}
				case 2:
				{
					List<ReflectionBagCardData> list8 = list7;
					ReflectionBagCardData item = reflectionBagCardData13;
					reflectionBagCardData12.Level = level;
					list8.Add(item);
					num5 += 1;
					goto IL_0075;
				}
				case 6:
				{
					ReflectionBagData reflectionBagData9 = reflectionBagData8;
					reflectionBagData7.State = state;
					reflectionBagData9.IsPrivilegeBag = bag.IsPrivilegeBag;
					reflectionBagData9.ChessInfoList = new List<ReflectionBagCardData>(maxCount);
					reflectionBagData6 = reflectionBagData9;
					num5 = 0;
					goto IL_0075;
				}
				case 3:
					if (num5 >= bag.Slots.Count)
					{
						obj = null;
						goto IL_020a;
					}
					num = 9;
					break;
				case 4:
					if (num5 < maxCount)
					{
						num = 3;
						break;
					}
					return reflectionBagData6;
				case 5:
					reflectionBagData4 = reflectionBagData3;
					reflectionBagData5 = reflectionBagData2;
					num3 = 0;
					goto IL_01f9;
				case 10:
					list4 = list5;
					reflectionBagCardData7 = reflectionBagCardData8;
					reflectionBagCardData9 = reflectionBagCardData10;
					num4 = 0;
					goto IL_026e;
				default:
				{
					ReflectionBagData reflectionBagData = new ReflectionBagData
					{
						BagID = bag.BagID,
						BagName = bag.Name
					};
					if (!bag.Unlocked)
					{
						reflectionBagData2 = reflectionBagData;
						reflectionBagData3 = reflectionBagData;
						num = 11;
					}
					else
					{
						reflectionBagData2 = reflectionBagData;
						reflectionBagData3 = reflectionBagData;
						num = 5;
					}
					break;
				}
				case 7:
					{
						list = list2;
						reflectionBagCardData = reflectionBagCardData2;
						reflectionBagCardData3 = reflectionBagCardData4;
						num2 = 0;
						goto IL_0239;
					}
					IL_0239:
					chessID = num2;
					reflectionBagCardData5 = reflectionBagCardData3;
					reflectionBagCardData6 = reflectionBagCardData;
					list3 = list;
					num = 8;
					break;
					IL_01f9:
					state = num3;
					reflectionBagData7 = reflectionBagData5;
					reflectionBagData8 = reflectionBagData4;
					num = 6;
					break;
					IL_026e:
					level = num4;
					reflectionBagCardData12 = reflectionBagCardData9;
					reflectionBagCardData13 = reflectionBagCardData7;
					list7 = list4;
					num = 2;
					break;
					IL_0075:
					num = 4;
					break;
					IL_020a:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		internal void PrepareBagUnlockAnimation(bool force = false)
		{
						goto __obf_state_1280_default;
			__obf_state_1280_default:
				if (_bagUnlockPresentation != null)
				{
					return;
				}
				goto __obf_state_1280_1;
			__obf_state_1280_1:
				if (((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked && !force)
				{
					return;
				}
				goto __obf_state_1280_2;
			__obf_state_1280_2:
				_bagUnlockPresentation = new ETCancellationToken();
				((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;


		}

		[AsyncStateMachine(typeof(<PlayBagUnlockAnimationAsync>d__44))]
		internal unsafe ETTask PlayBagUnlockAnimationAsync(int bagID)
		{
			<PlayBagUnlockAnimationAsync>d__44 obj = default;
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
					Item_ReflectionCardBlueBag.ResetBagUnlockAffiliatedAnimation((UIAnimationAdapter)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListUIAnimationAdapter), (UIAlphaController)(_cardListAlpha), (1908845755));
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListRectTransform)).gameObject)).SetActive(((((Item_ReflectionCardBlueBagGroup_Inherit)(this)).IsUnlocked ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
