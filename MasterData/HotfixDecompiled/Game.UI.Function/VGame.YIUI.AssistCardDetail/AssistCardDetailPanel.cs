namespace VGame.YIUI.AssistCardDetail
{
	[PanelEvent]
	public sealed class AssistCardDetailPanel : AssistCardDetailPanelBase, IYIUIOpen<AssistCardDetailOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAdditionalEffectsAsync>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardDetailPanel <>4__this;

			private RectTransform <slot>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardDetailPanel assistCardDetailPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						default:
							<slot>5__2 = ((AssistCardDetailPanelBase)(assistCardDetailPanel)).u_ComAdditional_ListYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_CardEffectData>)(assistCardDetailPanel.item_CardEffectDatas), (PooledUIElementCollection<Item_CardEffect>)(assistCardDetailPanel._additionalEffectItems), (Action<Item_CardEffectData, Item_CardEffect, int>)(new Action<Item_CardEffectData, Item_CardEffect, int>(assistCardDetailPanel.SetAdditionalEffectData)), (RectTransform)(<slot>5__2), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						case 2:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() == YIUIAsyncMatchResult.Committed)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							{
								YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_CardEffect>)(assistCardDetailPanel._additionalEffectItems), (RectTransform)(<slot>5__2), (UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
								((AssistCardDetailPanel)(assistCardDetailPanel)).UpdateShadowVisible((Vector2.zero));
								break;
							}
							IL_0054:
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
		private struct <OnOpen>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardDetailPanel <>4__this;

			public AssistCardDetailOpenArgs args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardDetailPanel assistCardDetailPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					GameObject gameObject2 = default;
					Item_AssistCardData item_AssistCardData = default;
					object format = default;
					int? num7 = default;
					AssistCardDetailPanel assistCardDetailPanel2 = default;
					ETTask eTTask = default;
					AssistCardDetailPanel assistCardDetailPanel4 = default;
					int readOnly = default;
					object obj2 = default;
					AssistCardDetailOpenArgs assistCardDetailOpenArgs3 = default;
					GameObject gameObject3 = default;
					int num6 = default;
					AssistCardDetailOpenArgs assistCardDetailOpenArgs2 = default;
					while (true)
					{
						GameObject gameObject;
						int num5;
						AssistCardDetailPanel assistCardDetailPanel3;
						int num3;
						object obj;
						int? num4;
						switch (num2)
						{
						case 7:
							gameObject = gameObject2;
							num5 = (((assistCardDetailPanel._readOnly ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_0355;
						default:
							item_AssistCardData = ((AssistCardDetailPanel)(assistCardDetailPanel)).ResolveCardData((AssistCardDetailOpenArgs)(args));
							num2 = ((item_AssistCardData != null) ? 12 : 13);
							continue;
						case 11:
							Log.Error((string)(string.Format((string)format, num7)));
							flag = (byte)(0) != 0;
							break;
						case 0:
							assistCardDetailPanel3 = assistCardDetailPanel2;
							num3 = 0;
							goto IL_0329;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ee;
						case 9:
						{
							assistCardDetailPanel4._readOnly = (byte)readOnly != 0;
							assistCardDetailPanel.assistCardDetailContext.CurrentCardData = item_AssistCardData;
							assistCardDetailPanel.assistCardDetailContext.CardConfig = AssistCardCfgHelper.GetAssistConf((item_AssistCardData.id));
							((AssistCardDetailContext)(assistCardDetailPanel.assistCardDetailContext)).Reset();
							GameObject gameObject4 = ((UnityEngine.Component)(((AssistCardDetailPanelBase)(assistCardDetailPanel)).u_ComPanel_BtmRectTransform)).gameObject;
							if (assistCardDetailPanel.assistCardDetailContext.CurrentCardData.isHave)
							{
								gameObject2 = gameObject4;
								num2 = 7;
							}
							else
							{
								gameObject2 = gameObject4;
								num2 = 10;
							}
							continue;
						}
						case 3:
							obj = obj2;
							num4 = null;
							goto IL_02f9;
						case 13:
						{
							AssistCardDetailOpenArgs assistCardDetailOpenArgs4 = args;
							if (assistCardDetailOpenArgs4 == null)
							{
								assistCardDetailOpenArgs3 = assistCardDetailOpenArgs4;
								obj2 = "[AssistCardDetail] 打开参数无法定位协议卡，CardId: {0}";
								num2 = 3;
							}
							else
							{
								assistCardDetailOpenArgs3 = assistCardDetailOpenArgs4;
								obj2 = "[AssistCardDetail] 打开参数无法定位协议卡，CardId: {0}";
								num2 = 4;
							}
							continue;
						}
						case 6:
							((GameObject)(gameObject3)).SetActive((((byte)num6)) != 0);
							AssistCardRedPointHelper.DismissCardNew((item_AssistCardData.id));
							((AssistCardDetailPanel)(assistCardDetailPanel)).RefreshAllDisplay();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01ee;
						case 5:
							assistCardDetailPanel3 = assistCardDetailPanel2;
							num3 = (assistCardDetailOpenArgs2.ReadOnly ? 1 : 0);
							goto IL_0329;
						case 10:
							gameObject = gameObject2;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0355;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							obj = obj2;
							num4 = assistCardDetailOpenArgs3.CardId;
							goto IL_02f9;
						case 12:
						{
							AssistCardDetailOpenArgs assistCardDetailOpenArgs = args;
							if (assistCardDetailOpenArgs == null)
							{
								assistCardDetailOpenArgs2 = assistCardDetailOpenArgs;
								assistCardDetailPanel2 = assistCardDetailPanel;
								num2 = 0;
							}
							else
							{
								assistCardDetailOpenArgs2 = assistCardDetailOpenArgs;
								assistCardDetailPanel2 = assistCardDetailPanel;
								num2 = 5;
							}
							continue;
						}
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01ee:
							num2 = 14;
							continue;
							IL_0329:
							readOnly = num3;
							assistCardDetailPanel4 = assistCardDetailPanel3;
							num2 = 9;
							continue;
							IL_02f9:
							num7 = num4;
							format = obj;
							num2 = 11;
							continue;
							IL_0355:
							num6 = num5;
							gameObject3 = gameObject;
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
		private struct <RequestNetworkAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardDetailPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardDetailPanel assistCardDetailPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
					object obj = default;
					Item_AssistCardData item_AssistCardData = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 5:
							Log.Error((string)("[协议卡详情] 请求协助卡信息失败，能量总槽位使用默认值"));
							break;
						case 0:
							assistCardDetailPanel._ownedCards = new Dictionary<int, Item_AssistCardData>();
							goto IL_00b4;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0294;
						case 9:
							assistCardDetailPanel._ownedCards.Clear();
							if (((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp2 == null)
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 2;
							}
							else
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 8;
							}
							continue;
						}
						case 10:
							assistCardDetailPanel._energyTotalSlots = ((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).EneryTotal + ((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).EneryPrivilege;
							if (assistCardDetailPanel._ownedCards == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b4;
						case 8:
							obj2 = ((ZoneAssistCardInfoResp)(zoneAssistCardInfoResp)).Info;
							goto IL_02c8;
						default:
						{
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0294;
						}
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 12 : 5);
							continue;
						case 2:
							obj2 = null;
							goto IL_02c8;
						case 4:
							if (obj != null)
							{
								num2 = 10;
								continue;
							}
							break;
						case 6:
							{
								IEnumerator<ZoneAssistCardCardInfo> enumerator = ((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_031b:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0306;
												}
												num2 = 1;
												continue;
											default:
												item_AssistCardData = ServerDataConverter.GetAssistCardData((ZoneAssistCardCardInfo)(enumerator.Current));
												if (item_AssistCardData != null)
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												assistCardDetailPanel._ownedCards[item_AssistCardData.id] = item_AssistCardData;
												break;
											}
											goto IL_031b;
											continue;
											end_IL_0306:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								break;
							}
							IL_02c8:
							obj = obj2;
							num2 = 4;
							continue;
							IL_0294:
							num2 = 3;
							continue;
							IL_00b4:
							num2 = 9;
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

		public List<Item_CardEffectData> item_CardEffectDatas = new List<Item_CardEffectData>();

		private Item_CardEffectData _mainEffectData;

		private PooledUIElementCollection<Item_CardEffect> _additionalEffectItems;

		private const int CenteredEffectCountLimit = 4;

		private const float CardEffectItemHeight = 96f;

		private const float DetailHeightPadding = 0f;

		private Vector2 _detailDefaultPos;

		private float _detailDefaultSizeDeltaY;

		private float _detailCenteredPosY;

		private float _detailFixedBlockHeight;

		private float _detailListSpacing;

		private float _detailListPadding;

		private float _detailSectionPadding;

		private bool _readOnly;

		private bool _pendingRefreshOnShow;

		private AssistCardDetailContext assistCardDetailContext = new AssistCardDetailContext();

		private const int Max_Solo_Slots = 20;

		private const int DefaultEnergyTotalSlots = 20;

		private int _energyTotalSlots;

		private Dictionary<int, Item_AssistCardData> _ownedCards;

		private ScrollRect _scrollRect;

		private static readonly Vector3[] s_corners = new Vector3[4];

		private const int Play_ui_system_agreement_card_check = 30049;

		private const int Play_ui_system_common_confirm = 30008;

		private const int Play_ui_common_back = 30028;

		private bool IsMaxLevel
		{
			get
			{
								goto __obf_state_1075_default;
				__obf_state_1075_default:
					if (assistCardDetailContext.CurrentCardData != null)
					{
						goto __obf_state_1075_1;
					}
					goto IL_0054;
				__obf_state_1075_1:
					if (assistCardDetailContext.CardConfig != null)
					{
						goto __obf_state_1075_3;
					}
					goto IL_0054;
				__obf_state_1075_3:
					return ((assistCardDetailContext.CurrentCardData.level < ((CAssistConf)(assistCardDetailContext.CardConfig)).MaxLevel) ? 1 : 0) == 0;
				__obf_state_1075_2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0054:
					goto __obf_state_1075_2;


			}
		}

		private bool IsMaxStar
		{
			get
			{
								goto __obf_state_1076_default;
				__obf_state_1076_1:
					if (assistCardDetailContext.CardConfig != null)
					{
						goto __obf_state_1076_0;
					}
					goto IL_0031;
				__obf_state_1076_0:
					if (((CAssistConf)(assistCardDetailContext.CardConfig)).AssistStarList != null)
					{
						goto __obf_state_1076_4;
					}
					goto IL_0031;
				__obf_state_1076_default:
					if (assistCardDetailContext.CurrentCardData != null)
					{
						goto __obf_state_1076_1;
					}
					goto IL_0031;
				__obf_state_1076_4:
					return ((((CAssistConf)(assistCardDetailContext.CardConfig)).AssistStarList.Count > assistCardDetailContext.CurrentCardData.star) ? 1 : 0) == 0;
				__obf_state_1076_2:
					{
						return (byte)(0) != 0;
					}
				IL_0031:
					goto __obf_state_1076_2;


			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((AssistCardDetailPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CardEffect.prefab");
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__26))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
			int num = 0;
			AssistCardDetailPanel assistCardDetailPanel2 = default;
			AssistCardDetailPanel assistCardDetailPanel3 = default;
			object scrollRect = default;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				AssistCardDetailPanel assistCardDetailPanel;
				object obj;
				switch (num)
				{
				case 6:
					assistCardDetailPanel = assistCardDetailPanel2;
					obj = null;
					goto IL_0247;
				case 4:
					((UnityEvent<Vector2>)(((ScrollRect)(_scrollRect)).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(UpdateShadowVisible)));
					goto IL_003d;
				case 2:
					return;
				case 7:
					assistCardDetailPanel3._scrollRect = (ScrollRect)scrollRect;
					if ((UnityEngine.Object)(_scrollRect) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_003d;
				case 5:
					assistCardDetailPanel = assistCardDetailPanel2;
					obj = ((GameObject)(OwnerGameObject)).GetComponentInChildren<ScrollRect>((((byte)(1))) != 0);
					goto IL_0247;
				case 1:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_AssistCardChange>((System.Action)(new System.Action(OnAssistCardChange)), (((byte)(0))) != 0);
					RedPointComponent redPointComponent3 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
					if (redPointComponent3 == null)
					{
						redPointComponent2 = redPointComponent3;
						num = 2;
					}
					else
					{
						redPointComponent2 = redPointComponent3;
						num = 3;
					}
					continue;
				}
				case 3:
					{
						RedPointComponent redPointComponent = redPointComponent2;
						System.Action action = OnCardRedPointChanged;
						int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[0] = ExprUtility.Xor((-246486711), (-246486657));
						((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
						return;
					}
					IL_0247:
					scrollRect = obj;
					assistCardDetailPanel3 = assistCardDetailPanel;
					num = 7;
					continue;
					IL_003d:
					num = 1;
					continue;
				}
				_additionalEffectItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CardEffect>((UIBase)(this));
				((AssistCardDetailPanel)(this)).CacheDetailLayout();
				((Item_AssistCard_Big)(((AssistCardDetailPanelBase)(this)).u_UIItem_AssistCard_Big)).PlayStarAnimOnShowHide = (((byte)(0))) != 0;
				((Item_AssistCard_Big)(((AssistCardDetailPanelBase)(this)).u_UIItem_AssistCard_Big)).SetZoomOutHitAreaVisible((((byte)(1))) != 0);
				((Panel_Back)(((AssistCardDetailPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBackButton)));
				((Btn_Common_Big)(((AssistCardDetailPanelBase)(this)).u_UIBtn_UpLevel)).SetBtnAction((UnityAction)(new UnityAction(OnClickUpLevel)));
				((Btn_Common_Big)(((AssistCardDetailPanelBase)(this)).u_UIBtn_UpStar)).SetBtnAction((UnityAction)(new UnityAction(OnClickUpStar)));
				((Btn_Common_Big)(((AssistCardDetailPanelBase)(this)).u_UIBtn_UpLevel)).SetBtnAudio((30014));
				((Btn_Common_Big)(((AssistCardDetailPanelBase)(this)).u_UIBtn_UpStar)).SetBtnAudio((30014));
				if (!(UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					assistCardDetailPanel2 = this;
					num = 6;
				}
				else
				{
					assistCardDetailPanel2 = this;
					num = 5;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 9;
			Scene scene = default;
			Scene scene2 = default;
			RedPointComponent redPointComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 0:
					return;
				default:
				{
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
					break;
				}
				case 2:
				case 6:
					num = 1;
					break;
				case 1:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene2 = clientScene2;
						num = 0;
					}
					else
					{
						scene2 = clientScene2;
						num = 8;
					}
					break;
				}
				case 8:
				{
					RedPointComponent redPointComponent2 = ((Entity)(scene2)).RedPointComp();
					if (redPointComponent2 == null)
					{
						redPointComponent = redPointComponent2;
						num = 3;
					}
					else
					{
						redPointComponent = redPointComponent2;
						num = 4;
					}
					break;
				}
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 6;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 7;
					}
					break;
				}
				case 7:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_AssistCardChange>((System.Action)(new System.Action(OnAssistCardChange)));
					goto case 2;
				case 4:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnCardRedPointChanged)));
					return;
				}
			}
		}

		private void OnCardRedPointChanged()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (assistCardDetailContext.CurrentCardData == null)
					{
						return;
					}
					break;
				case 0:
					((AssistCardDetailPanel)(this)).RefreshUpgradeButtonsState();
					return;
				}
				num = 0;
			}
		}

		private void OnClickUpLevel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((209263489));
					UIHelper.ShowTips((string)("已达到最大等级"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					num = ((!((AssistCardDetailPanel)(this)).IsMaxLevel) ? 3 : 1);
					break;
				default:
					if (!_readOnly)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardStarUpgradePanel, AssistCardStarUpgradeOpenArgs>((AssistCardStarUpgradeOpenArgs)(new AssistCardStarUpgradeOpenArgs
					{
						Card = assistCardDetailContext.CurrentCardData,
						Mode = (EAssistCardUpgradeMode)ExprUtility.Multiply((-1691519837), (0)),
						EnergyTotalSlots = _energyTotalSlots
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private void OnClickUpStar()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((-1336109382), (1671628311))));
					UIHelper.ShowTips((string)("已满星级"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					if (!_readOnly)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					num = ((!((AssistCardDetailPanel)(this)).IsMaxStar) ? 1 : 0);
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardStarUpgradePanel, AssistCardStarUpgradeOpenArgs>((AssistCardStarUpgradeOpenArgs)(new AssistCardStarUpgradeOpenArgs
					{
						Card = assistCardDetailContext.CurrentCardData,
						Mode = (EAssistCardUpgradeMode)ExprUtility.Xor((-2097817526), (-2097817525)),
						EnergyTotalSlots = _energyTotalSlots
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private void OnClickBackButton()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30028), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnClose()
		{
			assistCardDetailContext.CurrentCardData = null;
			assistCardDetailContext.CardConfig = null;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 4;
			Scene scene = default;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				switch (num)
				{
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
						num = 1;
					}
					break;
				}
				case 1:
				{
					RedPointComponent redPointComponent3 = ((Entity)(scene)).RedPointComp();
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
					break;
				}
				case 3:
					return;
				case 2:
					return;
				case 0:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnCardRedPointChanged;
					int[] array = new int[1];
					array[0] = 54;
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					return;
				}
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
						goto __obf_state_1077_default;
			__obf_state_1077_2:
				_pendingRefreshOnShow = (byte)(0) != 0;
				if (assistCardDetailContext.CurrentCardData == null)
				{
					return;
				}
				goto __obf_state_1077_1;
			__obf_state_1077_default:
				((BasePanel)(this)).OnOpenTweenStart();
				if (_pendingRefreshOnShow)
				{
					goto __obf_state_1077_2;
				}
				return;
			__obf_state_1077_1:
				((AssistCardDetailPanel)(this)).RefreshAllDisplay();
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30049), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				return;


		}

		protected override void OnDisable()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__38))]
		public unsafe ETTask<bool> OnOpen(AssistCardDetailOpenArgs args)
		{
			<OnOpen>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private Item_AssistCardData ResolveCardData(AssistCardDetailOpenArgs args)
		{
			if (args == null)
			{
				return null;
			}
			int num = 5;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_ownedCards != null)
					{
						num = 2;
						break;
					}
					goto IL_00d0;
				case 4:
					cAssistConf = AssistCardCfgHelper.GetAssistConf((args.CardId));
					if (cAssistConf != null)
					{
						num = 0;
						break;
					}
					return null;
				case 2:
				{
					if (_ownedCards.TryGetValue(args.CardId, out var value))
					{
						return value;
					}
					goto IL_00d0;
				}
				case 1:
					if (args.CardId > 0)
					{
						num = 3;
						break;
					}
					return null;
				case 0:
					return ServerDataConverter.GetAssistCardData((CAssistConf)(cAssistConf));
				case 6:
					return args.Card;
				default:
					{
						num = ((args.Card != null) ? 6 : 1);
						break;
					}
					IL_00d0:
					num = 4;
					break;
				}
			}
		}

		public static object[] CreateOpenParams(string[] configParams)
		{
			if (configParams != null)
			{
				int num = 0;
				int result = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (int.TryParse(configParams[0], (NumberStyles)7, CultureInfo.InvariantCulture, out result))
						{
							num = 1;
							continue;
						}
						return null;
					case 1:
						if (((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((result)) != null)
						{
							num = 2;
							continue;
						}
						return null;
					case 2:
					{
						object[] array = new object[1];
						array[0] = new AssistCardDetailOpenArgs
						{
							CardId = result
						};
						return array;
					}
					}
					if (configParams.Length == (1))
					{
						num = 3;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private void OnAssistCardChange()
		{
						goto __obf_state_1078_default;
			__obf_state_1078_default:
				if (assistCardDetailContext.CurrentCardData == null)
				{
					return;
				}
				goto __obf_state_1078_2;
			__obf_state_1078_2:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1078_4;
				}
				goto IL_0022;
			__obf_state_1078_3:
				_pendingRefreshOnShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			__obf_state_1078_4:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_1078_1;
				}
				goto IL_0022;
			__obf_state_1078_1:
				{
					((AssistCardDetailPanel)(this)).RefreshAllDisplay();
					return;
				}
			IL_0022:
				goto __obf_state_1078_3;


		}

		private void RefreshAllDisplay()
		{
			((AssistCardDetailPanel)(this)).UpdateCardEffects();
			((AssistCardDetailPanel)(this)).UpdateLvExpBarGroup();
			((AssistCardDetailPanel)(this)).UpdateEnergyDisplay();
			((AssistCardDetailPanel)(this)).UpdateAssistCardBigDisplay();
			((AssistCardDetailPanel)(this)).RefreshUpgradeButtonsState();
			((AssistCardDetailPanel)(this)).UpdateLevelTenLabel();
			((AssistCardDetailPanel)(this)).UpdateShadowVisible((Vector2.zero));
		}

		private void UpdateLevelTenLabel()
		{
			int num = 0;
			Item_LevelTenLabel item_LevelTenLabel3 = default;
			Item_AssistCardData currentCardData = default;
			Item_LevelTenLabel item_LevelTenLabel = default;
			int num2 = default;
			while (true)
			{
				Item_LevelTenLabel item_LevelTenLabel2;
				int num3;
				switch (num)
				{
				case 2:
					item_LevelTenLabel2 = item_LevelTenLabel3;
					num3 = ((currentCardData.level < ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel) ? 1 : 0);
					goto IL_009a;
				case 3:
					item_LevelTenLabel2 = item_LevelTenLabel3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				case 1:
					{
						((UIBase)(item_LevelTenLabel)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_009a:
					num2 = num3;
					item_LevelTenLabel = item_LevelTenLabel2;
					num = 1;
					continue;
				}
				currentCardData = assistCardDetailContext.CurrentCardData;
				Item_LevelTenLabel item_LevelTenLabel4 = ((AssistCardDetailPanelBase)(this)).u_UIItem_LevelTenLabel;
				if (currentCardData != null)
				{
					item_LevelTenLabel3 = item_LevelTenLabel4;
					num = 2;
				}
				else
				{
					item_LevelTenLabel3 = item_LevelTenLabel4;
					num = 3;
				}
			}
		}

		private void UpdateShadowVisible(Vector2 _)
		{
			int num = 2;
			RectTransform rectTransform2 = default;
			while (true)
			{
				RectTransform rectTransform3;
				switch (num)
				{
				case 5:
					rectTransform3 = (RectTransform)((UnityEngine.Component)(_scrollRect)).transform;
					goto IL_00d4;
				case 0:
					rectTransform3 = ((ScrollRect)(_scrollRect)).viewport;
					goto IL_00d4;
				case 3:
					if (!(UnityEngine.Object)(((ScrollRect)(_scrollRect)).content) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num = ((!(UnityEngine.Object)(((ScrollRect)(_scrollRect)).viewport) != (UnityEngine.Object)(null)) ? 5 : 0);
					break;
				default:
					if (!(UnityEngine.Object)(_scrollRect) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					{
						RectTransform rectTransform = rectTransform2;
						((RectTransform)(((ScrollRect)(_scrollRect)).content)).GetWorldCorners((s_corners));
						float y = s_corners[ExprUtility.Multiply((-1691519837), (0))].y;
						((RectTransform)(rectTransform)).GetWorldCorners((s_corners));
						float y2 = s_corners[0].y;
						((GameObject)(((UnityEngine.Component)(((AssistCardDetailPanelBase)(this)).u_ComImg_ShadowImage)).gameObject)).SetActive((((y < ExprUtility.Subtract((y2), (1671585825))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d4:
					rectTransform2 = rectTransform3;
					num = 1;
					break;
				}
			}
		}

		private void RefreshUpgradeButtonsState()
		{
			int num = 3;
			GameObject gameObject3 = default;
			Btn_Common_Big btn_Common_Big3 = default;
			Btn_Common_Big btn_Common_Big6 = default;
			RectTransform rectTransform2 = default;
			Btn_Common_Big btn_Common_Big7 = default;
			int num5 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				GameObject gameObject2;
				int num6;
				Btn_Common_Big btn_Common_Big4;
				int num4;
				Btn_Common_Big btn_Common_Big8;
				int num7;
				switch (num)
				{
				case 8:
					gameObject4 = gameObject3;
					if (assistCardDetailContext.CurrentCardData.isHave)
					{
						gameObject3 = gameObject4;
						num = 2;
						break;
					}
					goto IL_01df;
				case 2:
					gameObject2 = gameObject3;
					num6 = (AssistCardRedPointHelper.IsStarUpRed((assistCardDetailContext.CurrentCardData.id)) ? 1 : 0);
					goto IL_01ec;
				case 7:
					return;
				case 6:
					btn_Common_Big4 = btn_Common_Big3;
					num4 = 2;
					goto IL_019c;
				case 1:
					btn_Common_Big4 = btn_Common_Big3;
					num4 = 3;
					goto IL_019c;
				case 4:
					btn_Common_Big8 = btn_Common_Big6;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0175;
				case 5:
					gameObject4 = ((UnityEngine.Component)(rectTransform2)).gameObject;
					if (!_readOnly)
					{
						gameObject3 = gameObject4;
						num = 8;
						break;
					}
					goto IL_01df;
				case 12:
					gameObject2 = gameObject3;
					num6 = 0;
					goto IL_01ec;
				case 11:
				{
					((Btn_Common_Big)(btn_Common_Big7)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num5));
					RectTransform rectTransform = ((AssistCardDetailPanelBase)(this)).u_ComNode_StarUpRed;
					if ((object)rectTransform == null)
					{
						rectTransform2 = rectTransform;
						num = 7;
					}
					else
					{
						rectTransform2 = rectTransform;
						num = 5;
					}
					break;
				}
				case 9:
					btn_Common_Big8 = btn_Common_Big6;
					num7 = 2;
					goto IL_0175;
				default:
				{
					Btn_Common_Big btn_Common_Big5 = ((AssistCardDetailPanelBase)(this)).u_UIBtn_UpLevel;
					if (!((AssistCardDetailPanel)(this)).IsMaxLevel)
					{
						btn_Common_Big6 = btn_Common_Big5;
						num = 4;
					}
					else
					{
						btn_Common_Big6 = btn_Common_Big5;
						num = 9;
					}
					break;
				}
				case 10:
				{
					((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num3));
					Btn_Common_Big btn_Common_Big2 = ((AssistCardDetailPanelBase)(this)).u_UIBtn_UpStar;
					if (!((AssistCardDetailPanel)(this)).IsMaxStar)
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 1;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 6;
					}
					break;
				}
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_019c:
					num5 = num4;
					btn_Common_Big7 = btn_Common_Big4;
					num = 11;
					break;
					IL_01ec:
					num2 = num6;
					gameObject = gameObject2;
					num = 0;
					break;
					IL_01df:
					gameObject3 = gameObject4;
					num = 12;
					break;
					IL_0175:
					num3 = num7;
					btn_Common_Big = btn_Common_Big8;
					num = 10;
					break;
				}
			}
		}

		public void UpdateAssistCardBigDisplay()
		{
			((Item_AssistCard_Big)(((AssistCardDetailPanelBase)(this)).u_UIItem_AssistCard_Big)).UpdateData((Item_AssistCardData)(assistCardDetailContext.CurrentCardData));
		}

		private void UpdateCardLvAndExpBar()
		{
			int num = 6;
			CAssistUpgrad cAssistUpgrad2 = default;
			Item_AssistCardData currentCardData = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = 100;
					goto IL_0135;
				case 4:
					num4 = ((CAssistUpgrad)(cAssistUpgrad2)).Exp;
					goto IL_0135;
				case 0:
					if (assistCardDetailContext.CardConfig == null)
					{
						return;
					}
					num = 1;
					break;
				case 7:
					((Panel_ExpBar)(((AssistCardDetailPanelBase)(this)).u_UIPanel_ExpBar)).SetMax();
					return;
				case 2:
				{
					CAssistUpgrad cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((currentCardData.id), (currentCardData.level + ExprUtility.Xor((-2097817526), (-2097817525))));
					if (cAssistUpgrad == null)
					{
						cAssistUpgrad2 = cAssistUpgrad;
						num = 3;
					}
					else
					{
						cAssistUpgrad2 = cAssistUpgrad;
						num = 4;
					}
					break;
				}
				case 1:
					currentCardData = assistCardDetailContext.CurrentCardData;
					num = ((currentCardData.level < ((CAssistConf)(assistCardDetailContext.CardConfig)).MaxLevel) ? 2 : 7);
					break;
				default:
					if (assistCardDetailContext.CurrentCardData != null)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					{
						int num2 = num3;
						((Panel_ExpBar)(((AssistCardDetailPanelBase)(this)).u_UIPanel_ExpBar)).SetExp((currentCardData.exp), (num2));
						return;
					}
					IL_0135:
					num3 = num4;
					num = 5;
					break;
				}
			}
		}

		public void UpdateLvExpBarGroup()
		{
			((AssistCardDetailPanel)(this)).UpdateCardLvAndExpBar();
		}

		public void UpdateCardEffects()
		{
			((AssistCardDetailPanel)(this)).UpdateEffectDataList();
			((AssistCardDetailPanel)(this)).UpdateDetailLayout();
			((AssistCardDetailPanel)(this)).UpdateMainEffect();
			((ETTask)(((AssistCardDetailPanel)(this)).MatchAdditionalEffectsAsync())).Coroutine();
		}

		private void CacheDetailLayout()
		{
			int num = 16;
			VerticalLayoutGroup verticalLayoutGroup = default;
			AssistCardDetailPanel assistCardDetailPanel5 = default;
			float num4 = default;
			RectTransform rectTransform4 = default;
			object obj7 = default;
			RectTransform rectTransform2 = default;
			AssistCardDetailPanel assistCardDetailPanel4 = default;
			object obj2 = default;
			Panel_ExpBar panel_ExpBar2 = default;
			object obj10 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform3 = default;
			AssistCardDetailPanel assistCardDetailPanel2 = default;
			object obj6 = default;
			AssistCardDetailPanel assistCardDetailPanel = default;
			float num2 = default;
			object obj = default;
			while (true)
			{
				AssistCardDetailPanel assistCardDetailPanel6;
				float num5;
				object obj3;
				object obj8;
				object obj5;
				object obj9;
				AssistCardDetailPanel assistCardDetailPanel7;
				object obj4;
				switch (num)
				{
				case 15:
					_detailListSpacing = ((HorizontalOrVerticalLayoutGroup)(verticalLayoutGroup)).spacing;
					_detailListPadding = ((RectOffset)(((LayoutGroup)(verticalLayoutGroup)).padding)).vertical;
					goto IL_00a4;
				case 4:
					assistCardDetailPanel6 = assistCardDetailPanel5;
					num5 = num4;
					obj3 = null;
					goto IL_0355;
				case 0:
					rectTransform4 = (RectTransform)obj7;
					if (!(UnityEngine.Object)(rectTransform4) != (UnityEngine.Object)(null))
					{
						obj8 = null;
						goto IL_02fb;
					}
					num = 9;
					break;
				case 5:
					assistCardDetailPanel6 = assistCardDetailPanel5;
					num5 = num4;
					obj3 = ((Transform)(rectTransform2)).parent;
					goto IL_0355;
				case 10:
				{
					AssistCardDetailPanel assistCardDetailPanel3 = assistCardDetailPanel4;
					float num3 = AssistCardDetailPanel.GetGroupPadding((Transform)(obj2));
					if (!(UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num4 = num3;
						assistCardDetailPanel5 = assistCardDetailPanel3;
						num = 4;
					}
					else
					{
						num4 = num3;
						assistCardDetailPanel5 = assistCardDetailPanel3;
						num = 5;
					}
					break;
				}
				case 3:
					obj5 = panel_ExpBar2.OwnerRectTransform;
					goto IL_02df;
				case 7:
				{
					RectTransform rectTransform5 = (RectTransform)obj10;
					_detailFixedBlockHeight = ExprUtility.Add((ExprUtility.Add((AssistCardDetailPanel.GetBlockHeight((RectTransform)(((AssistCardDetailPanelBase)(this)).u_ComTitleRectTransform)) + AssistCardDetailPanel.GetBlockHeight((RectTransform)(rectTransform5))), (AssistCardDetailPanel.GetBlockHeight((RectTransform)(rectTransform2))))), (AssistCardDetailPanel.GetBlockHeight((RectTransform)(rectTransform))));
					if (!(UnityEngine.Object)(((AssistCardDetailPanelBase)(this)).u_ComAdditional_ListYIUIMatchUIElementSlot) != (UnityEngine.Object)(null))
					{
						obj9 = null;
						goto IL_02ed;
					}
					num = 6;
					break;
				}
				default:
					rectTransform3 = ((AssistCardDetailPanelBase)(this)).u_ComAssistCardDetailRectTransform;
					if (!(UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 6:
					obj9 = ((AssistCardDetailPanelBase)(this)).u_ComAdditional_ListYIUIMatchUIElementSlot.rectTransform;
					goto IL_02ed;
				case 9:
					obj8 = ((UnityEngine.Component)(rectTransform4)).GetComponent<VerticalLayoutGroup>();
					goto IL_02fb;
				case 12:
					assistCardDetailPanel7 = assistCardDetailPanel2;
					obj4 = null;
					goto IL_0325;
				case 8:
				{
					_detailDefaultPos = ((RectTransform)(rectTransform3)).anchoredPosition;
					_detailDefaultSizeDeltaY = ((RectTransform)(rectTransform3)).sizeDelta.y;
					_detailCenteredPosY = ExprUtility.Negate((((Transform)(rectTransform3)).localPosition.y - _detailDefaultPos.y));
					rectTransform2 = ((AssistCardDetailPanelBase)(this)).u_ComPanel_KeySkillsRectTransform;
					rectTransform = ((AssistCardDetailPanelBase)(this)).u_ComTitle_AdditionalRectTransform;
					Panel_ExpBar panel_ExpBar = ((AssistCardDetailPanelBase)(this)).u_UIPanel_ExpBar;
					if (panel_ExpBar == null)
					{
						panel_ExpBar2 = panel_ExpBar;
						num = 14;
					}
					else
					{
						panel_ExpBar2 = panel_ExpBar;
						num = 3;
					}
					break;
				}
				case 1:
					verticalLayoutGroup = (VerticalLayoutGroup)obj6;
					if ((UnityEngine.Object)(verticalLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_00a4;
				case 14:
					obj5 = null;
					goto IL_02df;
				case 13:
					assistCardDetailPanel7 = assistCardDetailPanel2;
					obj4 = ((Transform)(rectTransform)).parent;
					goto IL_0325;
				case 2:
					if (!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						assistCardDetailPanel2 = this;
						num = 12;
					}
					else
					{
						assistCardDetailPanel2 = this;
						num = 13;
					}
					break;
				case 11:
					{
						assistCardDetailPanel._detailSectionPadding = num2 + AssistCardDetailPanel.GetGroupPadding((Transform)(obj));
						return;
					}
					IL_0355:
					obj = obj3;
					num2 = num5;
					assistCardDetailPanel = assistCardDetailPanel6;
					num = 11;
					break;
					IL_0325:
					obj2 = obj4;
					assistCardDetailPanel4 = assistCardDetailPanel7;
					num = 10;
					break;
					IL_02fb:
					obj6 = obj8;
					num = 1;
					break;
					IL_02ed:
					obj7 = obj9;
					num = 0;
					break;
					IL_00a4:
					num = 2;
					break;
					IL_02df:
					obj10 = obj5;
					num = 7;
					break;
				}
			}
		}

		private unsafe static float GetBlockHeight(RectTransform rect)
		{
			LayoutElement layoutElement = default;
						goto __obf_state_1079_default;
			__obf_state_1079_0:
				if (!(((LayoutElement)(layoutElement)).minHeight >= 1913848805))
				{
					goto IL_0036;
				}
				goto __obf_state_1079_4;
			__obf_state_1079_1:
				layoutElement = ((UnityEngine.Component)(rect)).GetComponent<LayoutElement>();
				if ((UnityEngine.Object)(layoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1079_0;
				}
				goto IL_0036;
			__obf_state_1079_default:
				if (!(UnityEngine.Object)(rect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1079_1;
				}
				return 1913848805;
			__obf_state_1079_3:
				{
					Rect rect2 = ((RectTransform)(rect)).rect;
					return ((Rect*)((nint)(&rect2)))->height;
				}
			__obf_state_1079_4:
				{
					return ((LayoutElement)(layoutElement)).minHeight;
				}
			IL_0036:
				goto __obf_state_1079_3;


		}

		private static float GetGroupPadding(Transform node)
		{
			int num = 1;
			VerticalLayoutGroup verticalLayoutGroup = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((UnityEngine.Component)(node)).GetComponent<VerticalLayoutGroup>();
					goto IL_008b;
				case 2:
					return (float)((RectOffset)(((LayoutGroup)(verticalLayoutGroup)).padding)).vertical + ((HorizontalOrVerticalLayoutGroup)(verticalLayoutGroup)).spacing;
				default:
					if ((UnityEngine.Object)(node) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					obj2 = null;
					goto IL_008b;
				case 3:
					{
						verticalLayoutGroup = (VerticalLayoutGroup)obj;
						if (!(UnityEngine.Object)(verticalLayoutGroup) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return 1913848805;
					}
					IL_008b:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private float CalcDetailHeight(int additionalCount)
		{
			return ExprUtility.Add((_detailFixedBlockHeight + (float)additionalCount * -1154438380 + ExprUtility.Multiply((Mathf.Max((0), (additionalCount - (1)))), (_detailListSpacing)) + _detailListPadding + _detailSectionPadding), (1913848805));
		}

		private unsafe void UpdateDetailLayout()
		{
			int num = 8;
			float num4 = default;
			Vector2 vector = default;
			Vector2 detailDefaultPos = default;
			int num5 = default;
			int num6 = default;
			RectTransform rectTransform = default;
			int num8 = default;
			RectTransform rectTransform2 = default;
			while (true)
			{
				int num7;
				int num9;
				float num2;
				switch (num)
				{
				case 4:
				{
					float num3 = num4;
					vector.y = Mathf.Max((1908845755), (((AssistCardDetailPanel)(this)).CalcDetailHeight((item_CardEffectDatas.Count)))) - num3;
					detailDefaultPos.y = _detailCenteredPosY;
					goto IL_0091;
				}
				case 5:
					if (num5 + num6 <= 4)
					{
						num = 3;
						break;
					}
					goto IL_0091;
				case 6:
				{
					detailDefaultPos = _detailDefaultPos;
					vector = ((RectTransform)(rectTransform)).sizeDelta;
					vector.y = _detailDefaultSizeDeltaY;
					int count = item_CardEffectDatas.Count;
					if (_mainEffectData == null)
					{
						num8 = count;
						num = 1;
					}
					else
					{
						num8 = count;
						num = 7;
					}
					break;
				}
				case 7:
					num7 = num8;
					num9 = 1;
					goto IL_01d8;
				case 1:
					num7 = num8;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d8;
				case 3:
					rectTransform2 = ((Transform)(rectTransform)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					num2 = 1913848805;
					goto IL_01e8;
				default:
					rectTransform = ((AssistCardDetailPanelBase)(this)).u_ComAssistCardDetailRectTransform;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 2:
				{
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					num2 = ((Rect*)((nint)(&rect)))->height * (((RectTransform)(rectTransform)).anchorMax.y - ((RectTransform)(rectTransform)).anchorMin.y);
					goto IL_01e8;
				}
				case 0:
					{
						((RectTransform)(rectTransform)).sizeDelta = (vector);
						((RectTransform)(rectTransform)).anchoredPosition = (detailDefaultPos);
						return;
					}
					IL_0091:
					num = 0;
					break;
					IL_01e8:
					num4 = num2;
					num = 4;
					break;
					IL_01d8:
					num6 = num9;
					num5 = num7;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchAdditionalEffectsAsync>d__59))]
		private unsafe ETTask MatchAdditionalEffectsAsync()
		{
			<MatchAdditionalEffectsAsync>d__59 obj = default;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(((AssistCardDetailPanelBase)(this)).u_UIItem_CardEffect_1)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = ((_mainEffectData != null) ? 0 : 2);
					break;
				case 0:
					((UIBase)(((AssistCardDetailPanelBase)(this)).u_UIItem_CardEffect_1)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CardEffect)(((AssistCardDetailPanelBase)(this)).u_UIItem_CardEffect_1)).SetData((Item_CardEffectData)(_mainEffectData));
					return;
				}
			}
		}

		private void UpdateEffectDataList()
		{
			int num = 2;
			Item_AssistCardData currentCardData = default;
			CAssistConf cardConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					currentCardData = assistCardDetailContext.CurrentCardData;
					cardConfig = assistCardDetailContext.CardConfig;
					num = ((currentCardData == null || cardConfig == null) ? 1 : 0);
					break;
				case 1:
					_mainEffectData = null;
					item_CardEffectDatas.Clear();
					return;
				case 0:
					currentCardData.level = Mathf.Min((currentCardData.level), (((CAssistConf)(cardConfig)).MaxLevel));
					_mainEffectData = AssistCardCfgHelper.BuildEffectPreview((CAssistConf)(cardConfig), (currentCardData.star), (currentCardData.level), (List<Item_CardEffectData>)(item_CardEffectDatas), (null));
					return;
				}
			}
		}

		public void UpdateEnergyDisplay()
		{
			int num = 1;
			int equipCostEnergy = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PowerProgress40)(((AssistCardDetailPanelBase)(this)).u_UIPowerProgress40)).SetProgress((equipCostEnergy), (num2), (-1));
					return;
				case 2:
				{
					equipCostEnergy = assistCardDetailContext.CurrentCardData.EquipCostEnergy;
					((TMP_Text)(((AssistCardDetailPanelBase)(this)).u_ComTxt_EnergyTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}P"), (equipCostEnergy)));
					num2 = Mathf.Max((equipCostEnergy), (((AssistCardDetailPanel)(this)).ResolveEnergyTotalSlots()));
					bool flag = num2 > 20;
					((UIBase)(((AssistCardDetailPanelBase)(this)).u_UIPowerProgress20)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((AssistCardDetailPanelBase)(this)).u_UIPowerProgress40)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 3 : 0);
					break;
				}
				default:
					if (assistCardDetailContext.CurrentCardData == null)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					((PowerProgress20)(((AssistCardDetailPanelBase)(this)).u_UIPowerProgress20)).SetProgress((equipCostEnergy), (num2), (-1));
					return;
				}
			}
		}

		private int ResolveEnergyTotalSlots()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-875938825), (1760768908));
				case 2:
					return _energyTotalSlots;
				}
				num = ((_energyTotalSlots > 0) ? 2 : 0);
			}
		}
	}
}
