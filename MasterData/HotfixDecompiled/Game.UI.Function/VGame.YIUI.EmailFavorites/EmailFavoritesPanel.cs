namespace VGame.YIUI.EmailFavorites
{
	[PanelEvent]
	public sealed class EmailFavoritesPanel : EmailFavoritesPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<MailData> <>9__24_0;

			internal int <GetDefaultMailComparer>b__24_0(MailData lhs, MailData rhs)
			{
				return ((MailData)(rhs)).SendTime.CompareTo(((MailData)(lhs)).SendTime);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseEmailFavoritesPanel>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailFavoritesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailFavoritesPanel emailFavoritesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							emailFavoritesPanel.isBackButtonBound = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("EmailFavoritesPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e5;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e5:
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
		private struct <DoDeleteFavoriteMail>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailFavoritesPanel <>4__this;

			private int <deleteIndex>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailFavoritesPanel emailFavoritesPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_008d;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (emailFavoritesPanel.currentFavoriteMail == null)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						case 2:
							if (emailFavoritesPanel.mailComponent != null)
							{
								break;
							}
							goto end_IL_0034;
						default:
							if (!emailFavoritesPanel.isDeleting)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						}
						goto IL_008d;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_008d:
					try
					{
						num2 = ((num == 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((ETTask)(eTTask)).GetResult();
								emailFavoritesPanel.currentFavoriteMail = ((MailComponent)(emailFavoritesPanel.mailComponent)).GetFavoriteMailAfterDelete((<deleteIndex>5__2));
								if (emailFavoritesPanel.currentFavoriteMail == null)
								{
									num2 = 0;
									continue;
								}
								goto IL_022e;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f5;
							case 0:
								((EmailFavoritesPanel)(emailFavoritesPanel)).HideFavoriteMailDetailPanel();
								goto IL_022e;
							default:
							{
								emailFavoritesPanel.isDeleting = (byte)(1) != 0;
								int num5 = 2;
								ulong mailId = ((MailData)(emailFavoritesPanel.currentFavoriteMail)).MailId;
								<deleteIndex>5__2 = emailFavoritesPanel._allFavoriteMailData.FindIndex((MailData m) => ((MailData)(m)).MailId == mailId);
								List<ulong> list = new List<ulong> { mailId };
								eTTask = ((ETTask)(((MailComponent)(emailFavoritesPanel.mailComponent)).DeleteMail((num5), (List<ulong>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00f5;
							}
							case 4:
								{
									((EmailFavoritesPanel)(emailFavoritesPanel)).RefreshFavoriteMailList();
									string text = Lang.GetText((300057), (((byte)(0))) != 0);
									int num3 = ExprUtility.Multiply((-1691519837), (0));
									int num4 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((163881785));
									UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								IL_022e:
								num2 = 4;
								continue;
								IL_00f5:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch
					{
						switch (0)
						{
						default:
						{
							string text2 = Lang.GetText((300058), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num6 = 0;
							int num7 = 0;
							TraceRt.ViewEnter((0x16031EB5 ^ 298844439));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							break;
						}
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
								emailFavoritesPanel.isDeleting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
		private struct <OnBackButtonClicked>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public EmailFavoritesPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailFavoritesPanel emailFavoritesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = ((ETTask)(((EmailFavoritesPanel)(emailFavoritesPanel)).CloseEmailFavoritesPanel())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 0:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_007e:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EmailFavoritesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailFavoritesPanel emailFavoritesPanel = <>4__this;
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
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((EmailFavoritesPanel)(emailFavoritesPanel)).RefreshFavoriteMailList();
								((ETTask)(((EmailFavoritesPanel)(emailFavoritesPanel)).RefreshFavoriteMailData())).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007a:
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
		private struct <RefreshFavoriteMailData>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailFavoritesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailFavoritesPanel emailFavoritesPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_005f;
					}
					switch (0)
					{
					}
					if (emailFavoritesPanel.mailComponent != null)
					{
						goto IL_005f;
					}
					goto end_IL_002b;
					IL_005f:
					try
					{
						int num2 = ((num != 0) ? 0 : 2);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<bool>)(((MailNetworkComponent)(((MailComponent)(emailFavoritesPanel.mailComponent)).NetworkComp())).RefreshMailList((2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0103;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0103;
							case 1:
								{
									((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_0103:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("获取收藏夹邮件数据异常: {0}"), (Exception)(ex2))));
							break;
						}
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		private MailComponent mailComponent;

		private bool isBackButtonBound;

		private MailData currentFavoriteMail;

		private bool isDeleting;

		private EventDispatcherComponent eventDispatcher;

		private YIUILoopScroll<MailData, EmailFavoriteItems> _loopScrollMailList;

		private List<MailData> _allFavoriteMailData = new List<MailData>();

		private YIUILoopScroll<ItemData, Item_GoodsNew> _loopScrollAwardList;

		private List<ItemData> _allAwardData = new List<ItemData>();

		private MailData _currentMailForAwards;

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/EmailMain/Prefabs/EmailFavoriteItems.prefab");
			lstRes.Add("VGameUI/Achievement/Prefabs/DependentRes/Item/Item_GoodsNew.prefab");
		}

		protected override void Initialize()
		{
			int num = 2;
			Scene clientScene = default;
			EmailFavoritesPanel emailFavoritesPanel3 = default;
			object obj2 = default;
			EmailFavoritesPanel emailFavoritesPanel2 = default;
			Scene scene = default;
			while (true)
			{
				EmailFavoritesPanel emailFavoritesPanel;
				object obj;
				switch (num)
				{
				case 0:
					eventDispatcher = ((Entity)(clientScene)).GetComponent<EventDispatcherComponent>();
					goto IL_00b0;
				case 6:
					emailFavoritesPanel3.mailComponent = (MailComponent)obj2;
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 0;
						break;
					}
					goto IL_00b0;
				case 1:
					emailFavoritesPanel = emailFavoritesPanel2;
					obj = ((Entity)(scene)).MailComp();
					goto IL_01d6;
				case 7:
					((Panel_Back)(((EmailFavoritesPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnBackButtonClicked)));
					goto IL_00a5;
				default:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene = clientScene2;
						emailFavoritesPanel2 = this;
						num = 3;
					}
					else
					{
						scene = clientScene2;
						emailFavoritesPanel2 = this;
						num = 1;
					}
					break;
				}
				case 4:
					_loopScrollMailList = new YIUILoopScroll<MailData, EmailFavoriteItems>(((EmailFavoritesPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, FavoriteMailItemRenderer);
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(_loopScrollMailList)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<MailData, EmailFavoriteItems>.OnClickItemEvent)(new YIUILoopScroll<MailData, EmailFavoriteItems>.OnClickItemEvent(FavoriteMailItemClick)));
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(_loopScrollMailList)).ChangeMaxClickCount((1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(_loopScrollMailList)).ChangeRepetitionCancel((((byte)(0))) != 0);
					_loopScrollAwardList = new YIUILoopScroll<ItemData, Item_GoodsNew>(((EmailFavoritesPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, AwardItemRenderer);
					((Panel_Back)(((EmailFavoritesPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnBackButtonClicked)));
					if (((EmailFavoritesPanelBase)(this)).u_UIPanel_Back != null)
					{
						num = 7;
						break;
					}
					goto IL_00a5;
				case 3:
					emailFavoritesPanel = emailFavoritesPanel2;
					obj = null;
					goto IL_01d6;
				case 5:
					{
						((TMP_Text)(((EmailFavoritesPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).AddListenClickLinkPart((Action<string>)(new Action<string>(OnClickLinkCallback)), (-1719887780));
						return;
					}
					IL_00b0:
					num = 4;
					break;
					IL_00a5:
					num = 5;
					break;
					IL_01d6:
					obj2 = obj;
					emailFavoritesPanel3 = emailFavoritesPanel;
					num = 6;
					break;
				}
			}
		}

		private void OnClickLinkCallback(string linkId)
		{
			int num = 1;
			int result = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogInfo((string)("Email linkID==={0}"), (string)(linkId));
					if (!int.TryParse(linkId, out result))
					{
						return;
					}
					break;
				case 0:
					((SurveyPopupSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<SurveyPopupSDKModule>())).OpenSurveyPopup((result));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (eventDispatcher != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcher)).RegisterEvent((Action<Evt_Mail_DataUpdated>)(new Action<Evt_Mail_DataUpdated>(OnMailDataUpdated)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					currentFavoriteMail = null;
					if (eventDispatcher != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcher)).UnRegister((Action<Evt_Mail_DataUpdated>)(new Action<Evt_Mail_DataUpdated>(OnMailDataUpdated)));
					return;
				}
				num = 1;
			}
		}

		private void OnMailDataUpdated(Evt_Mail_DataUpdated evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EmailFavoritesPanel)(this)).UpdateClaimedIconsForCurrentFavoriteMail();
					return;
				}
				((EmailFavoritesPanel)(this)).RefreshFavoriteMailList();
				if (currentFavoriteMail != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateClaimedIconsForCurrentFavoriteMail()
		{
			int num = 4;
			YIUILoopScroll<ItemData, Item_GoodsNew> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentFavoriteMail == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
				{
					_currentMailForAwards = currentFavoriteMail;
					YIUILoopScroll<ItemData, Item_GoodsNew> loopScrollAwardList = _loopScrollAwardList;
					if (loopScrollAwardList == null)
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 2;
					}
					else
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 1;
					}
					break;
				}
				case 3:
					if (_loopScrollAwardList == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					return;
				case 1:
					((YIUILoopScroll<ItemData, Item_GoodsNew>)(yIUILoopScroll)).SetDataRefresh((IList<ItemData>)(_allAwardData));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnBackButtonClicked>d__20))]
		private void OnBackButtonClicked()
		{
			<OnBackButtonClicked>d__20 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<CloseEmailFavoritesPanel>d__21))]
		private unsafe ETTask CloseEmailFavoritesPanel()
		{
			<CloseEmailFavoritesPanel>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshFavoriteMailData>d__22))]
		private unsafe ETTask RefreshFavoriteMailData()
		{
			<RefreshFavoriteMailData>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshFavoriteMailList()
		{
			int num = 19;
			int num2 = default;
			YIUILoopScroll<MailData, EmailFavoriteItems> yIUILoopScroll3 = default;
			YIUILoopScroll<MailData, EmailFavoriteItems> yIUILoopScroll = default;
			MailData mailData = default;
			MailComponent mailComponent2 = default;
			YIUILoopScroll<MailData, EmailFavoriteItems> yIUILoopScroll2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = 8;
					break;
				case 2:
					((MailComponent)(this.mailComponent)).GetFavoriteMails((List<MailData>)(_allFavoriteMailData));
					_allFavoriteMailData.Sort(EmailFavoritesPanel.GetDefaultMailComparer());
					num2 = 0;
					if (currentFavoriteMail != null)
					{
						num = 7;
						break;
					}
					goto IL_0192;
				case 18:
					num = 3;
					break;
				case 4:
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(yIUILoopScroll3)).SetDataRefresh((IList<MailData>)(_allFavoriteMailData));
					goto case 16;
				case 14:
				{
					currentFavoriteMail = null;
					YIUILoopScroll<MailData, EmailFavoriteItems> loopScrollMailList2 = _loopScrollMailList;
					if (loopScrollMailList2 == null)
					{
						yIUILoopScroll3 = loopScrollMailList2;
						num = 16;
					}
					else
					{
						yIUILoopScroll3 = loopScrollMailList2;
						num = 4;
					}
					break;
				}
				case 15:
					if (!((MailComponent)(this.mailComponent)).HasMails())
					{
						goto IL_02ae;
					}
					num = 2;
					break;
				case 0:
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(yIUILoopScroll)).SetDataRefresh((IList<MailData>)(_allFavoriteMailData), (num2));
					goto case 11;
				case 12:
					num = 9;
					break;
				case 8:
					((EmailFavoritesPanel)(this)).SetupFavoriteMailDetailUI((MailData)(mailData));
					((EmailFavoritesPanel)(this)).UpdateEmptyState((((byte)(0))) != 0);
					return;
				case 9:
					((EmailFavoritesPanel)(this)).UpdateEmptyState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
				{
					YIUILoopScroll<MailData, EmailFavoriteItems> loopScrollMailList3 = _loopScrollMailList;
					if (loopScrollMailList3 == null)
					{
						yIUILoopScroll = loopScrollMailList3;
						num = 11;
					}
					else
					{
						yIUILoopScroll = loopScrollMailList3;
						num = 0;
					}
					break;
				}
				case 7:
				{
					int num3 = _allFavoriteMailData.FindIndex((MailData m) => ((MailData)(m)).MailId == ((MailData)(currentFavoriteMail)).MailId);
					if (num3 >= 0)
					{
						num2 = num3;
					}
					goto IL_0192;
				}
				case 17:
					((ETTask)(((MailComponent)(mailComponent2)).TryMarkFavoriteReadOnSelect((MailData)(mailData)))).Coroutine();
					goto case 18;
				case 6:
				{
					mailData = (currentFavoriteMail = _allFavoriteMailData[num2]);
					MailComponent mailComponent = this.mailComponent;
					if (mailComponent == null)
					{
						mailComponent2 = mailComponent;
						num = 18;
					}
					else
					{
						mailComponent2 = mailComponent;
						num = 17;
					}
					break;
				}
				case 1:
				{
					((EmailFavoritesPanel)(this)).UpdateFavoriteMailCount((0));
					((EmailFavoritesPanel)(this)).HideFavoriteMailDetailPanel();
					YIUILoopScroll<MailData, EmailFavoriteItems> loopScrollMailList = _loopScrollMailList;
					if (loopScrollMailList == null)
					{
						yIUILoopScroll2 = loopScrollMailList;
						num = 12;
					}
					else
					{
						yIUILoopScroll2 = loopScrollMailList;
						num = 10;
					}
					break;
				}
				case 10:
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(yIUILoopScroll2)).SetDataRefresh((IList<MailData>)(_allFavoriteMailData));
					goto case 12;
				case 16:
					num = 5;
					break;
				default:
					_allFavoriteMailData.Clear();
					if (this.mailComponent != null)
					{
						num = 15;
						break;
					}
					goto IL_02ae;
				case 13:
					((EmailFavoritesPanel)(this)).UpdateFavoriteMailCount((_allFavoriteMailData.Count));
					num = ((_allFavoriteMailData.Count > 0) ? 6 : 14);
					break;
				case 5:
					{
						((EmailFavoritesPanel)(this)).HideFavoriteMailDetailPanel();
						((EmailFavoritesPanel)(this)).UpdateEmptyState((((byte)(1))) != 0);
						return;
					}
					IL_02ae:
					num = 1;
					break;
					IL_0192:
					num = 13;
					break;
				}
			}
		}

		private static Comparer<MailData> GetDefaultMailComparer()
		{
			int num = 1;
			Comparison<MailData> comparison = default;
			while (true)
			{
				Comparison<MailData> comparison2;
				switch (num)
				{
				case 2:
					comparison2 = (<>c.<>9__24_0 = (MailData lhs, MailData rhs) => ((MailData)(rhs)).SendTime.CompareTo(((MailData)(lhs)).SendTime));
					goto IL_004f;
				default:
					comparison2 = <>c.<>9__24_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 2;
						break;
					}
					goto IL_004f;
				case 0:
					{
						return Comparer<MailData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 0;
					break;
				}
			}
		}

		private void FavoriteMailItemRenderer(int index, MailData data, EmailFavoriteItems item, bool select)
		{
			((EmailFavoriteItems)(item)).UpdateMailData((MailData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
			((EmailFavoriteItems)(item)).SetClickCallback((Action<EmailFavoriteItems>)(new Action<EmailFavoriteItems>(OnFavoriteMailItemClicked)));
		}

		private void FavoriteMailItemClick(int index, MailData data, EmailFavoriteItems item, bool select)
		{
			if (data != null)
			{
				switch (select ? 1 : 0)
				{
				default:
					((EmailFavoritesPanel)(this)).HandleFavoriteMailItemSelect((MailData)(data), (EmailFavoriteItems)(item));
					break;
				case 0:
					((EmailFavoriteItems)(item)).UpdateMailData((MailData)(data), (((byte)(0))) != 0);
					break;
				}
			}
		}

		private void OnFavoriteMailItemClicked(EmailFavoriteItems item)
		{
			if (item == null)
			{
				return;
			}
			int num = 0;
			YIUILoopScroll<MailData, EmailFavoriteItems> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					if (((EmailFavoriteItems)(item)).GetMailData() != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					YIUILoopScroll<MailData, EmailFavoriteItems> loopScrollMailList = _loopScrollMailList;
					if (loopScrollMailList == null)
					{
						yIUILoopScroll = loopScrollMailList;
						num = 2;
					}
					else
					{
						yIUILoopScroll = loopScrollMailList;
						num = 3;
					}
					break;
				}
				case 3:
					((YIUILoopScroll<MailData, EmailFavoriteItems>)(yIUILoopScroll)).OnClickItem((EmailFavoriteItems)(item));
					return;
				}
			}
		}

		private void HandleFavoriteMailItemSelect(MailData data, EmailFavoriteItems item)
		{
			int num = 1;
			MailComponent mailComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 0;
					break;
				default:
					currentFavoriteMail = data;
					if (((MailData)(data)).ReadStatus == 0)
					{
						num = 2;
						break;
					}
					goto case 3;
				case 2:
				{
					MailComponent mailComponent2 = this.mailComponent;
					if (mailComponent2 == null)
					{
						mailComponent = mailComponent2;
						num = 3;
					}
					else
					{
						mailComponent = mailComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					((ETTask)(((MailComponent)(mailComponent)).TryMarkFavoriteReadOnSelect((MailData)(data)))).Coroutine();
					goto case 3;
				case 0:
					((EmailFavoriteItems)(item)).UpdateMailData((MailData)(data), (((byte)(1))) != 0);
					((EmailFavoritesPanel)(this)).SetupFavoriteMailDetailUI((MailData)(data));
					return;
				}
			}
		}

		private void AwardItemRenderer(int index, ItemData data, Item_GoodsNew item, bool select)
		{
						goto __obf_state_640_default;
			__obf_state_640_1:
				if (((MailData)(_currentMailForAwards)).RecvStatus == (1))
				{
					goto __obf_state_640_3;
				}
				goto IL_002e;
			__obf_state_640_default:
				((Item_GoodsNew)(item)).InitializeByItemId((((ItemData)(data)).ItemID), ((int)((ItemData)(data)).Count));
				if (_currentMailForAwards != null)
				{
					goto __obf_state_640_1;
				}
				goto IL_002e;
			__obf_state_640_3:
				((Item_GoodsNew)(item)).ChangeStatus((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_640_0:
				{
					((Item_GoodsNew)(item)).ChangeStatus2();
					return;
				}
			IL_002e:
				goto __obf_state_640_0;


		}

		private void UpdateFavoriteMailCount(int count)
		{
			((TMP_Text)(((EmailFavoritesPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300038), (((byte)(0))) != 0)), (count)));
		}

		private void SetupFavoriteMailDetailUI(MailData mail)
		{
			int num = ((mail == null) ? 29 : 22);
			YIUILoopScroll<ItemData, Item_GoodsNew> yIUILoopScroll = default;
			DateTime dateTime = default;
			LayoutGroup layoutGroup = default;
			object obj6 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj5 = default;
			bool flag = default;
			int num5 = default;
			int num3 = default;
			List<ItemData> list = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj3 = default;
			object obj4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			while (true)
			{
				string text5;
				TextMeshProUGUI textMeshProUGUI5;
				string text3;
				int num4;
				TextMeshProUGUI textMeshProUGUI3;
				object obj2;
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 9:
					text5 = Lang.GetText((300043), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_07c1;
				case 18:
					((YIUILoopScroll<ItemData, Item_GoodsNew>)(yIUILoopScroll)).SetDataRefresh((IList<ItemData>)(_allAwardData));
					goto case 7;
				case 5:
					if (dateTime != DateTime.MinValue)
					{
						num = 19;
						break;
					}
					goto IL_0272;
				case 22:
					((GameObject)(((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComEmailContentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					currentFavoriteMail = mail;
					layoutGroup = ((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComEmailContentRectTransform)).GetComponent<LayoutGroup>();
					num = ((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null) ? 16 : 31);
					break;
				case 26:
					if ((UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0272;
				case 17:
				{
					string text4 = (string)obj6;
					((TMP_Text)(((EmailFavoritesPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text4), (((byte)(0))) != 0);
					((TMP_Text)(((EmailFavoritesPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).RefreshLinkTriggersPart((1671585825));
					goto IL_02c3;
				}
				case 11:
					textMeshProUGUI5 = textMeshProUGUI6;
					text3 = Lang.GetText((300041), (((byte)(0))) != 0);
					goto IL_077f;
				case 34:
					((TMP_Text)(((EmailFavoritesPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
					goto IL_055c;
				case 0:
				{
					_currentMailForAwards = mail;
					YIUILoopScroll<ItemData, Item_GoodsNew> loopScrollAwardList = _loopScrollAwardList;
					if (loopScrollAwardList == null)
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 7;
					}
					else
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 18;
					}
					break;
				}
				case 4:
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj5);
					goto IL_0272;
				case 16:
					num4 = (((Behaviour)(layoutGroup)).enabled ? 1 : 0);
					goto IL_0735;
				case 32:
					flag = (byte)num5 != 0;
					if ((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null))
					{
						num = 27;
						break;
					}
					goto IL_06ee;
				case 1:
					text5 = MailContentFormatter.Build((string)(((MailData)(mail)).Content), (IList<int>)(((MailData)(mail)).ContentTextIds));
					if (text5 == null)
					{
						obj6 = text5;
						num = 9;
						break;
					}
					goto IL_07c1;
				case 14:
					((Behaviour)(layoutGroup)).enabled = (((byte)(1))) != 0;
					return;
				default:
					((GameObject)(((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComEmailContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 24:
					((EmailFavoritesPanel)(this)).BindDeleteButton();
					if ((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null) & flag)
					{
						num = 14;
						break;
					}
					return;
				case 10:
					textMeshProUGUI5 = textMeshProUGUI6;
					text3 = ZString.Format((string)(Lang.GetText((300040), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (num3));
					goto IL_077f;
				case 21:
					dateTime = DateTime.MinValue;
					if (((MailData)(mail)).SendTime > 0)
					{
						num = 23;
						break;
					}
					goto IL_00a4;
				case 30:
					((GameObject)(((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComBtnGroupRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					_allAwardData.Clear();
					list = ((MailData)(mail)).GetVisibleAwardItems();
					if (list != null)
					{
						num = 3;
						break;
					}
					goto IL_011f;
				case 27:
					((Behaviour)(layoutGroup)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_06ee;
				case 23:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, ExprUtility.Xor((-2097817526), (-2097817525)), 1, 0, 0, 0, (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(((MailData)(mail)).SendTime);
					goto IL_00a4;
				case 28:
					((TMP_Text)(textMeshProUGUI4)).text = (string)((string)obj3 + (string)obj4);
					goto IL_03de;
				case 7:
					num = 24;
					break;
				case 13:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					goto IL_05d5;
				case 31:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0735;
				case 33:
					if (dateTime != DateTime.MinValue)
					{
						num = 34;
						break;
					}
					goto IL_055c;
				case 19:
				{
					int num2 = (int)(DateTime.Now.Date - dateTime.Date).TotalDays;
					num3 = (0x23965891 ^ 597055631) - num2;
					TextMeshProUGUI textMeshProUGUI8 = ((EmailFavoritesPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 11;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 10;
					}
					break;
				}
				case 15:
					if ((UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_02c3;
				case 12:
					textMeshProUGUI3 = ((EmailFavoritesPanelBase)(this)).u_ComTxt_SenderTextMeshProUGUI;
					obj2 = "发件人";
					text2 = ((MailData)(mail)).Src;
					if (text2 == null)
					{
						obj4 = text2;
						obj3 = obj2;
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 20;
						break;
					}
					goto IL_07a1;
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((300039), (((byte)(0))) != 0);
					goto IL_0753;
				case 25:
					if ((UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_05d5;
				case 3:
					_allAwardData.AddRange(list);
					goto IL_011f;
				case 20:
					textMeshProUGUI3 = textMeshProUGUI4;
					obj2 = obj3;
					text2 = Lang.GetText((ExprUtility.Add((778909760), (-778609721))), (((byte)(0))) != 0);
					goto IL_07a1;
				case 8:
					textMeshProUGUI = ((EmailFavoritesPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					text = ((MailData)(mail)).Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 2;
						break;
					}
					goto IL_0753;
				case 6:
					{
						if ((UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComTxt_SenderTextMeshProUGUI) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						goto IL_03de;
					}
					IL_0272:
					num = 6;
					break;
					IL_055c:
					num = 15;
					break;
					IL_0753:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 13;
					break;
					IL_07a1:
					obj4 = text2;
					obj3 = obj2;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 28;
					break;
					IL_077f:
					obj5 = text3;
					textMeshProUGUI7 = textMeshProUGUI5;
					num = 4;
					break;
					IL_02c3:
					num = 30;
					break;
					IL_05d5:
					num = 26;
					break;
					IL_03de:
					num = 33;
					break;
					IL_011f:
					num = 0;
					break;
					IL_00a4:
					num = 25;
					break;
					IL_06ee:
					num = 21;
					break;
					IL_0735:
					num5 = num4;
					num = 32;
					break;
					IL_07c1:
					obj6 = text5;
					num = 17;
					break;
				}
			}
		}

		private void BindDeleteButton()
		{
			(UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComBtn_DeleteUIButton) != (UnityEngine.Object)(null);
			((UnityEventBase)(((Button)(((EmailFavoritesPanelBase)(this)).u_ComBtn_DeleteUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailFavoritesPanelBase)(this)).u_ComBtn_DeleteUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnDeleteButtonClicked)));
		}

		private void OnDeleteButtonClicked()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((MailData)(currentFavoriteMail)).RecvStatus == 0)
					{
						num = 6;
						break;
					}
					goto IL_0112;
				case 6:
				{
					string text = Lang.GetText((300056), (((byte)(0))) != 0);
					int num6 = 0;
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((517365570));
					UIHelper.ShowTips((string)(text), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					if (mailComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					if (currentFavoriteMail != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					if (((MailData)(currentFavoriteMail)).HasClaimableAttachment())
					{
						num = 4;
						break;
					}
					goto IL_0112;
				default:
					if (isDeleting)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					{
						Action<MessageBoxCallbackData> action = (MessageBoxCallbackData callbackData) =>
						{
							int num8 = 0;
							while (true)
							{
								switch (num8)
								{
								default:
									if (callbackData.style != (MessageBoxStyle)(1))
									{
										return;
									}
									break;
								case 1:
									((ETTask)(((EmailFavoritesPanel)(this)).DoDeleteFavoriteMail())).Coroutine();
									return;
								}
								num8 = 1;
							}
						};
						int num2 = 3;
						int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						int num4 = 1;
						int num5 = ExprUtility.Multiply((-1691519837), (0));
						TraceRt.ViewEnter((ExprUtility.Add((-1975032751), (2072011405))));
						UIHelper.ShowMessageBox((string)("确认删除此邮件吗？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("删除"), (string)("取消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
						TraceRt.ViewExit();
						return;
					}
					IL_0112:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<DoDeleteFavoriteMail>d__34))]
		private unsafe ETTask DoDeleteFavoriteMail()
		{
			<DoDeleteFavoriteMail>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int ResolveMailType(MailData mail)
		{
			int num;
			if (mail != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (mailComponent != null)
					{
						num = 2;
						continue;
					}
					return 2;
				case 3:
					return ((MailData)(mail)).Type;
				case 2:
					return ((MailComponent)(mailComponent)).ResolveMailType((MailData)(mail), (2));
				}
				if (((MailData)(mail)).Type == 0)
				{
					break;
				}
				num = 3;
			}
			goto IL_0074;
		}

		private void HideFavoriteMailDetailPanel()
		{
			((GameObject)(((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComEmailContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			currentFavoriteMail = null;
		}

		private string ConvertTimestampToDisplayFormat(long timestamp)
		{
			int num = 4;
			DateTime dateTime = default;
			DateTime date = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, ExprUtility.Xor((-2097817526), (-2097817525)), 1, 0, 0, 0, (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(timestamp);
					date = DateTime.Now.Date;
					num = ((dateTime.Date == date) ? 1 : 0);
					break;
				case 0:
					if (!(dateTime.Date == date.AddDays(2059825081)))
					{
						num = 3;
						break;
					}
					return "昨天";
				case 1:
					return "今天 " + dateTime.ToString("HH:mm");
				default:
					if (timestamp > 0)
					{
						num = 2;
						break;
					}
					return "";
				case 3:
					return dateTime.ToString("MM-dd");
				}
			}
		}

		private void UpdateEmptyState(bool isEmpty)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((EmailFavoritesPanelBase)(this)).u_ComNode_LeftEmptyRectTransform)).gameObject)).SetActive(((isEmpty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(((EmailFavoritesPanelBase)(this)).u_ComNode_LeftEmptyRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
