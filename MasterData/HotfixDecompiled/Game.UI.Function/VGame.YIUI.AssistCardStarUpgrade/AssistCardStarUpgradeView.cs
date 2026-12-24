namespace VGame.YIUI.AssistCardStarUpgrade
{
	public sealed class AssistCardStarUpgradeView : AssistCardStarUpgradeViewBase, IYIUIOpen<Item_AssistCardData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardStarUpgradeView <>4__this;

			public Item_AssistCardData cardData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarUpgradeView assistCardStarUpgradeView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (assistCardStarUpgradeView._cardConfig == null)
							{
								goto IL_00a7;
							}
							num2 = 2;
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((AssistCardStarUpgradeView)(assistCardStarUpgradeView)).RefreshAll();
							((UIAnimationAdapter)(((Item_LayoutStarBase)(((AssistCardStarUpgradeViewBase)(assistCardStarUpgradeView)).u_UIItem_LayoutStar)).u_ComItem_LayoutStarUIAnimationAdapter)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0))));
							((UIAnimationAdapter)(((Item_LayoutStarBase)(((AssistCardStarUpgradeViewBase)(assistCardStarUpgradeView)).u_UIItem_LayoutStar_1)).u_ComItem_LayoutStarUIAnimationAdapter)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0));
							((ETTask)(((Item_LayoutStar)(((AssistCardStarUpgradeViewBase)(assistCardStarUpgradeView)).u_UIItem_LayoutStar)).PlayShowAnim())).Coroutine();
							((ETTask)(((Item_LayoutStar)(((AssistCardStarUpgradeViewBase)(assistCardStarUpgradeView)).u_UIItem_LayoutStar_1)).PlayShowAnim())).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0236;
						default:
							assistCardStarUpgradeView._cardData = cardData;
							assistCardStarUpgradeView._cardConfig = AssistCardCfgHelper.GetAssistConf((cardData.id));
							if (assistCardStarUpgradeView._cardData != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00a7;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0236;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a7:
							num2 = 4;
							continue;
							IL_0236:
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
		private struct <UseStarUpgradeItemsAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardStarUpgradeView <>4__this;

			public CAssistStarCfg starCfg;

			private int <oldStar>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarUpgradeView assistCardStarUpgradeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 4);
					ETTask<NetworkResult<ZoneAssistCardUpgradeResp>> eTTask2 = default;
					ETTask eTTask = default;
					NetworkResult<ZoneAssistCardUpgradeResp> networkResult = default;
					NetworkComponent networkComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
						{
							ZoneAssistCardCardInfo zoneAssistCardCardInfo = ((ZoneAssistCardUpgradeResp)(((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data)).Info;
							assistCardStarUpgradeView._cardData.level = Mathf.Min((((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Level), (((CAssistConf)(assistCardStarUpgradeView._cardConfig)).MaxLevel));
							assistCardStarUpgradeView._cardData.exp = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Exp;
							assistCardStarUpgradeView._cardData.star = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Star;
							assistCardStarUpgradeView._cardData.EquipCostEnergy = ((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).EnergyCount;
							if (assistCardStarUpgradeView._cardData.star > <oldStar>5__2)
							{
								num2 = 7;
								continue;
							}
							break;
						}
						case 14:
						{
							<oldStar>5__2 = assistCardStarUpgradeView._cardData.star;
							ZoneAssistCardUpgradeReq zoneAssistCardUpgradeReq = new ZoneAssistCardUpgradeReq();
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).CardId = (assistCardStarUpgradeView._cardData.id);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).UpgradeMode = (2);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).TargetGrade = (<oldStar>5__2 + (1));
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).ObjId = (((CAssistStarCfg)(starCfg)).ItemId);
							((ZoneAssistCardUpgradeReq)(zoneAssistCardUpgradeReq)).Count = (((CAssistStarCfg)(starCfg)).Count);
							ZoneAssistCardUpgradeReq zoneAssistCardUpgradeReq2 = zoneAssistCardUpgradeReq;
							eTTask2 = ((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAssistCardUpgradeResp>(((uint)(51429378)), (IMsg)(zoneAssistCardUpgradeReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01f0;
						}
						case 7:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							((AssistCardStarUpgradeView)(assistCardStarUpgradeView)).RefreshAll();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardStarRatingPanel, AssistCardStarRatingOpenArgs>((AssistCardStarRatingOpenArgs)(new AssistCardStarRatingOpenArgs
							{
								Card = assistCardStarUpgradeView._cardData,
								Status = (AssistCardStarRatingPanelBase.ETwoStatus)(0),
								BeforeLevel = assistCardStarUpgradeView._cardData.level,
								BeforeStar = <oldStar>5__2
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0427;
						case 11:
							eTTask2 = (ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f0;
						case 3:
							if (assistCardStarUpgradeView._cardData != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 13:
							if (((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0083;
						case 9:
							networkComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>();
							if (networkComponent == null)
							{
								break;
							}
							num2 = 14;
							continue;
						default:
							num2 = ((num != (1)) ? 3 : 2);
							continue;
						case 6:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((122883631));
							UIHelper.ShowTips((string)("升星失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 10:
							if (((ZoneAssistCardUpgradeResp)(((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->Data)).Info != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0083;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0427;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardUpgradeResp>>)(eTTask2)).GetResult();
							if (!((NetworkResult<ZoneAssistCardUpgradeResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								break;
							}
							num2 = 13;
							continue;
						case 5:
							if (starCfg != null)
							{
								num2 = 9;
								continue;
							}
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0427:
							num2 = 0;
							continue;
							IL_01f0:
							num2 = 1;
							continue;
							IL_0083:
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

		private const int Max_Solo_Slots = 20;

		private const int DefaultEnergyTotalSlots = 20;

		private const int Play_ui_system_common_shortage = 30050;

		private const string KeySkillsTitleNodeName = "Title";

		private Transform _keySkillsTitle;

		public bool IsMaxStar
		{
			get
			{
								goto __obf_state_1072_default;
				__obf_state_1072_1:
					if (((CAssistConf)(_cardConfig)).AssistStarList != null)
					{
						goto __obf_state_1072_0;
					}
					goto IL_00a0;
				__obf_state_1072_default:
					if (_cardData != null)
					{
						goto __obf_state_1072_3;
					}
					goto IL_00a0;
				__obf_state_1072_0:
					return ((((CAssistConf)(_cardConfig)).AssistStarList.Count > _cardData.star) ? 1 : 0) == 0;
				__obf_state_1072_3:
					if (_cardConfig != null)
					{
						goto __obf_state_1072_1;
					}
					goto IL_00a0;
				__obf_state_1072_4:
					{
						return (byte)(0) != 0;
					}
				IL_00a0:
					goto __obf_state_1072_4;


			}
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(Item_AssistCardData cardData)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.cardData = cardData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool IsMaterialEnough()
		{
			int num = 6;
			CAssistStarCfg cAssistStarCfg = default;
			Scene scene = default;
			BackpackComponent backpackComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_00ca;
				default:
					cAssistStarCfg = ((AssistCardStarUpgradeView)(this)).GetNextStarCfg();
					num = ((cAssistStarCfg != null) ? 4 : 5);
					break;
				case 4:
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
						num = 2;
					}
					break;
				}
				case 3:
					backpackComponent = (BackpackComponent)obj2;
					num = ((backpackComponent == null) ? 7 : 1);
					break;
				case 2:
					obj = ((Entity)(scene)).BackpackComp();
					goto IL_00ca;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					{
						return ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((CAssistStarCfg)(cAssistStarCfg)).ItemId)) < ((CAssistStarCfg)(cAssistStarCfg)).Count) ? 1 : 0) == 0;
					}
					IL_00ca:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public void ConfirmStarUpgrade()
		{
			int num = 8;
			Scene scene = default;
			BackpackComponent backpackComponent = default;
			object obj2 = default;
			CAssistStarCfg cAssistStarCfg = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((-523715675), (-1680683345))));
					UIHelper.ShowTips((string)("已满星级，无法继续升星"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 10:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 9;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 6:
					backpackComponent = (BackpackComponent)obj2;
					num = ((backpackComponent != null) ? 7 : 1);
					break;
				case 0:
					cAssistStarCfg = ((AssistCardStarUpgradeView)(this)).GetNextStarCfg();
					if (cAssistStarCfg != null)
					{
						num = 10;
						break;
					}
					return;
				case 2:
				{
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((383595086));
					UIHelper.ShowTips((string)("缺少道具，星级突破失败"), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30050), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
				default:
					num = ((!((AssistCardStarUpgradeView)(this)).IsMaxStar) ? 0 : 5);
					break;
				case 1:
				{
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((527436810));
					UIHelper.ShowTips((string)("背包组件未初始化"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					num = ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((CAssistStarCfg)(cAssistStarCfg)).ItemId)) >= ((CAssistStarCfg)(cAssistStarCfg)).Count) ? 4 : 2);
					break;
				case 9:
					obj = null;
					goto IL_0245;
				case 3:
					obj = ((Entity)(scene)).BackpackComp();
					goto IL_0245;
				case 4:
					{
						((ETTask)(((AssistCardStarUpgradeView)(this)).UseStarUpgradeItemsAsync((CAssistStarCfg)(cAssistStarCfg)))).Coroutine();
						return;
					}
					IL_0245:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		public void RefreshAll()
		{
			int num = 5;
			CAssistStarCfg cAssistStarCfg = default;
			AssistCardStarUpgradePanel assistCardStarUpgradePanel = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (_cardConfig == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big_1)).SetActive((((byte)(0))) != 0);
					num = ((cAssistStarCfg == null) ? 11 : 3);
					break;
				case 3:
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big)).SetActive((((byte)(1))) != 0);
					((Item_CommonItem_1_Big)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big)).SetClickSoundId((30040));
					((Item_CommonItem_1_Big)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big)).SetData((((CAssistStarCfg)(cAssistStarCfg)).ItemId), (((CAssistStarCfg)(cAssistStarCfg)).Count));
					((AssistCardStarUpgradeViewBase)(this)).ApplyStateMaterial((AssistCardStarUpgradeViewBase.EMaterial)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0169;
				case 11:
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0169;
				case 2:
					cAssistStarCfg = ((AssistCardStarUpgradeView)(this)).GetNextStarCfg();
					num = ((((CAssistConf)(_cardConfig)).AssistStarList != null) ? 10 : 8);
					break;
				case 8:
					num2 = 0;
					goto IL_02b6;
				case 4:
					((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).RefreshStarButtonsState();
					return;
				case 9:
					num3 = num4;
					((Item_LayoutStar)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar)).SetStarLayout((num3), (_cardData.star));
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar_1)).SetActive((((cAssistStarCfg != null) ? ((byte)1) : ((byte)0))) != 0);
					if (cAssistStarCfg != null)
					{
						num = 6;
						break;
					}
					goto IL_024e;
				case 6:
					((Item_LayoutStar)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar_1)).SetStarLayout((num3), (_cardData.star + (1)));
					goto IL_024e;
				default:
					if (_cardData != null)
					{
						num = 0;
						break;
					}
					return;
				case 10:
					num2 = ((CAssistConf)(_cardConfig)).AssistStarList.Count;
					goto IL_02b6;
				case 7:
					{
						((AssistCardStarUpgradeView)(this)).RefreshEnergyDisplay((CAssistStarCfg)(cAssistStarCfg));
						((AssistCardStarUpgradeView)(this)).RefreshNewEffect((CAssistStarCfg)(cAssistStarCfg));
						assistCardStarUpgradePanel = ((BaseView)(this)).Owner as AssistCardStarUpgradePanel;
						if (assistCardStarUpgradePanel != null)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0169:
					num = 7;
					break;
					IL_024e:
					num = 1;
					break;
					IL_02b6:
					num4 = num2;
					num = 9;
					break;
				}
			}
		}

		private void RefreshEnergyDisplay(CAssistStarCfg nextStarCfg)
		{
			int num = 1;
			CAssistStarCfg cAssistStarCfg = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num9 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				int num6;
				int num5;
				switch (num)
				{
				default:
				{
					CAssistStarCfg cAssistStarCfg2 = AssistCardCfgHelper.GetStarCfgByStar((_cardData.star), (CAssistConf)(_cardConfig));
					if (cAssistStarCfg2 == null)
					{
						cAssistStarCfg = cAssistStarCfg2;
						num = 4;
					}
					else
					{
						cAssistStarCfg = cAssistStarCfg2;
						num = 9;
					}
					break;
				}
				case 3:
					textMeshProUGUI2 = textMeshProUGUI4;
					text = ZString.Format((string)("-{0}"), (num9));
					goto IL_0285;
				case 2:
				{
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					num3 = Mathf.Max((num4), (((AssistCardStarUpgradeView)(this)).ResolveEnergyTotalSlots()));
					bool flag = num3 > ExprUtility.Multiply((-875938825), (1760768908));
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress20)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress40)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 0 : 8);
					break;
				}
				case 0:
					((PowerProgress40)(((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress40)).SetProgress((num2), (num3), (num4));
					return;
				case 11:
					textMeshProUGUI2 = textMeshProUGUI4;
					text = string.Empty;
					goto IL_0285;
				case 5:
				{
					((TMP_Text)(((AssistCardStarUpgradeViewBase)(this)).u_ComTxt_EnergyTextMeshProUGUI_1)).text = (string)(ZString.Format((string)("{0}→{1}"), (num4), (num2)));
					num9 = ExprUtility.Subtract((num4), (num2));
					TextMeshProUGUI textMeshProUGUI3 = ((AssistCardStarUpgradeViewBase)(this)).u_ComTxt_EnergyTextMeshProUGUI;
					if (num9 <= 0)
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 11;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 3;
					}
					break;
				}
				case 6:
				{
					num2 = num8;
					bool flag2 = ((num4 == num2) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((AssistCardStarUpgradeViewBase)(this)).u_ComPnl_EnergyRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (!flag2)
					{
						return;
					}
					num = 5;
					break;
				}
				case 10:
					num4 = num7;
					if (nextStarCfg != null)
					{
						num = 7;
						break;
					}
					num6 = num4;
					goto IL_025b;
				case 4:
					num5 = _cardData.EquipCostEnergy;
					goto IL_024d;
				case 7:
					num6 = ((CAssistStarCfg)(nextStarCfg)).EquipCostEnergy;
					goto IL_025b;
				case 9:
					num5 = ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
					goto IL_024d;
				case 8:
					{
						((PowerProgress20)(((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress20)).SetProgress((num2), (num3), (num4));
						return;
					}
					IL_024d:
					num7 = num5;
					num = 10;
					break;
					IL_025b:
					num8 = num6;
					num = 6;
					break;
					IL_0285:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		private int ResolveEnergyTotalSlots()
		{
			AssistCardStarUpgradePanel assistCardStarUpgradePanel = default;
						goto __obf_state_1073_default;
			__obf_state_1073_default:
				assistCardStarUpgradePanel = ((BaseView)(this)).Owner as AssistCardStarUpgradePanel;
				if (assistCardStarUpgradePanel != null)
				{
					goto __obf_state_1073_0;
				}
				goto IL_001e;
			__obf_state_1073_2:
				return ((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).EnergyTotalSlots;
			__obf_state_1073_0:
				if (((AssistCardStarUpgradePanel)(assistCardStarUpgradePanel)).EnergyTotalSlots > 0)
				{
					goto __obf_state_1073_2;
				}
				goto IL_001e;
			__obf_state_1073_3:
				{
					return ExprUtility.Multiply((-875938825), (1760768908));
				}
			IL_001e:
				goto __obf_state_1073_3;


		}

		private void RefreshNewEffect(CAssistStarCfg nextStarCfg)
		{
			int num = 1;
			Item_CardEffectData item_CardEffectData = default;
			int num4 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					num3 = 0;
					goto IL_0140;
				case 4:
					num3 = (((string.IsNullOrEmpty(item_CardEffectData.Desc) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0140;
				default:
					num4 = CommonEffectHelper.GetFirstAdditionalEffectId((CAssistStarCfg)(nextStarCfg));
					if (num4 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_0133;
				case 3:
					obj2 = AssistCardCfgHelper.CreateEffectItem((((CAssistConf)(_cardConfig)).CardId), (num4), (((CAssistStarCfg)(nextStarCfg)).Star), (((byte)(0))) != 0, (_cardData.level));
					goto IL_0133;
				case 6:
					item_CardEffectData = (Item_CardEffectData)obj;
					num = ((item_CardEffectData != null) ? 4 : 0);
					break;
				case 5:
				{
					bool flag = (byte)num2 != 0;
					((AssistCardStarUpgradeView)(this)).SetKeySkillsSectionVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CardEffect)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						return;
					}
					num = 2;
					break;
				}
				case 2:
					{
						item_CardEffectData.isNew = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((Item_CardEffect)(((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CardEffect)).SetData((Item_CardEffectData)(item_CardEffectData));
						return;
					}
					IL_0133:
					obj = obj2;
					num = 6;
					break;
					IL_0140:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		private unsafe void SetKeySkillsSectionVisible(bool visible)
		{
			int num = 8;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			ref Vector2 reference2 = default;
			float num2 = default;
			Vector2 vector = default;
			ref Vector2 reference = default;
			float y = default;
			while (true)
			{
				ref Vector2 reference3;
				float num4;
				Rect rect;
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(_keySkillsTitle)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0102;
				case 2:
					_keySkillsTitle = ((Transform)(rectTransform2)).Find((string)("Title"));
					goto IL_00c0;
				case 9:
					if ((UnityEngine.Object)(_keySkillsTitle) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00c0;
				case 3:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 7:
					reference3 = ref reference2;
					num4 = num2;
					goto IL_01d7;
				case 0:
				{
					reference3 = ref reference2;
					float num3 = num2;
					rect = ((RectTransform)(rectTransform2)).rect;
					num4 = num3 - ((Rect*)((nint)(&rect)))->height;
					goto IL_01d7;
				}
				case 1:
				{
					float y2 = ((RectTransform)(rectTransform2)).anchoredPosition.y;
					rect = ((RectTransform)(rectTransform2)).rect;
					num2 = y2 + ExprUtility.Multiply((((Rect*)((nint)(&rect)))->height), (((RectTransform)(rectTransform2)).pivot.y));
					vector = ((RectTransform)(rectTransform)).anchoredPosition;
					if (!visible)
					{
						reference2 = ref vector;
						num = 7;
					}
					else
					{
						reference2 = ref vector;
						num = 0;
					}
					break;
				}
				default:
					rectTransform2 = ((AssistCardStarUpgradeViewBase)(this)).u_ComPnl_KeySkillsRectTransform;
					rectTransform = ((AssistCardStarUpgradeViewBase)(this)).u_ComPnl_EnergyRectTransform;
					if ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 6:
					if ((UnityEngine.Object)(_keySkillsTitle) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0102;
				case 5:
					{
						reference.y = y;
						((RectTransform)(rectTransform)).anchoredPosition = (vector);
						return;
					}
					IL_0102:
					num = 1;
					break;
					IL_00c0:
					num = 6;
					break;
					IL_01d7:
					y = num4;
					reference = ref reference3;
					num = 5;
					break;
				}
			}
		}

		private CAssistStarCfg GetNextStarCfg()
		{
			int num = 6;
			CAssistConf cAssistConf = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					if (_cardData.star < ((CAssistConf)(_cardConfig)).AssistStarList.Count)
					{
						num = 0;
						continue;
					}
					return null;
				case 1:
					obj2 = ((CAssistConf)(cAssistConf)).AssistStarList;
					goto IL_00bf;
				case 2:
					obj2 = null;
					goto IL_00bf;
				case 4:
					if (_cardData != null)
					{
						num = 5;
						continue;
					}
					goto IL_007d;
				case 3:
					if (obj != null)
					{
						num = 4;
						continue;
					}
					goto IL_007d;
				case 0:
					{
						return AssistCardCfgHelper.GetStarCfgByStar((ExprUtility.Add((_cardData.star), (1))), (CAssistConf)(_cardConfig));
					}
					IL_007d:
					return null;
					IL_00bf:
					obj = obj2;
					num = 3;
					continue;
				}
				CAssistConf cardConfig = _cardConfig;
				if (cardConfig == null)
				{
					cAssistConf = cardConfig;
					num = 2;
				}
				else
				{
					cAssistConf = cardConfig;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<UseStarUpgradeItemsAsync>d__23))]
		private unsafe ETTask UseStarUpgradeItemsAsync(CAssistStarCfg starCfg)
		{
			<UseStarUpgradeItemsAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.starCfg = starCfg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
