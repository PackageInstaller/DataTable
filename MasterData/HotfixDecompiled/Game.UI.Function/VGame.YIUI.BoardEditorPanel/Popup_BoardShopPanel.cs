namespace VGame.YIUI.BoardEditorPanel
{
	[PanelEvent]
	public sealed class Popup_BoardShopPanel : Popup_BoardShopPanelBase, IYIUIOpen<ShopPopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_BoardShopPanel <>4__this;

			public ShopPopupData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_BoardShopPanel popup_BoardShopPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 9);
					Btn_Battle_CommonBig btn_Battle_CommonBig4 = default;
					object obj = default;
					Btn_Battle_CommonBig btn_Battle_CommonBig2 = default;
					ETTask eTTask = default;
					while (true)
					{
						Btn_Battle_CommonBig btn_Battle_CommonBig;
						string text;
						switch (num2)
						{
						case 7:
							((Btn_Battle_CommonBig)(btn_Battle_CommonBig4)).SetText((string)(obj));
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetGray((((byte)(1))) != 0, (((byte)(0))) != 0);
							goto IL_0247;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 11:
							((UnityEngine.Events.UnityEvent)(((Button)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(popup_BoardShopPanel.OnClickClose)));
							((GameObject)(((UnityEngine.Component)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_ComBtn_CloseUIButton)).gameObject)).SetActive((((popup_BoardShopPanel._data.CancelCallback != null) ? ((byte)1) : ((byte)0))) != 0);
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_1)).SetText((string)(popup_BoardShopPanel._data.CancelText));
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_1)).SetOnClick((System.Action)(new System.Action(popup_BoardShopPanel.OnClickCancel)));
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).InitState((0));
							num2 = ((p1.cost + p1.totolPT < 0) ? 10 : 4);
							continue;
						case 4:
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetText((string)(popup_BoardShopPanel._data.ConfirmText));
							((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetGray((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0247;
						case 8:
							btn_Battle_CommonBig = btn_Battle_CommonBig2;
							text = "余额不足";
							goto IL_03d9;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0218;
						case 10:
						{
							Btn_Battle_CommonBig btn_Battle_CommonBig3 = ((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2;
							if (!Popup_BoardShopPanel.IsPvpShop())
							{
								btn_Battle_CommonBig2 = btn_Battle_CommonBig3;
								num2 = 8;
							}
							else
							{
								btn_Battle_CommonBig2 = btn_Battle_CommonBig3;
								num2 = 0;
							}
							continue;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-306137355), (-1519430481))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							popup_BoardShopPanel._data = p1;
							num2 = ((popup_BoardShopPanel._data == null) ? 5 : 11);
							continue;
						case 0:
							btn_Battle_CommonBig = btn_Battle_CommonBig2;
							text = Lang.GetText((ExprUtility.Xor((-518086777), (-518388797))), (((byte)(0))) != 0);
							goto IL_03d9;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0218;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							{
								((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetOnClick((System.Action)(new System.Action(popup_BoardShopPanel.OnClickConfirm)));
								((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetShowPT((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((Btn_Battle_CommonBig)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_UIBtn_Battle_CommonBig_2)).SetPT((p1.cost), (p1.totolPT));
								((Popup_BoardShopPanel)(popup_BoardShopPanel)).SetListView((RectTransform)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_ComBuyRootRectTransform), (List<ChessSaveInfo>)(p1.buyList), (((byte)(1))) != 0, (TeamSaveData)(p1.savedata));
								((Popup_BoardShopPanel)(popup_BoardShopPanel)).SetListView((RectTransform)(((Popup_BoardShopPanelBase)(popup_BoardShopPanel)).u_ComRecycleRootRectTransform), (List<ChessSaveInfo>)(p1.sellList), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (TeamSaveData)(p1.savedata));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0247:
							num2 = 6;
							continue;
							IL_0218:
							num2 = 1;
							continue;
							IL_03d9:
							obj = text;
							btn_Battle_CommonBig4 = btn_Battle_CommonBig;
							num2 = 7;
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
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e7;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e7;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e7:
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

		private ShopPopupData _data;

		private bool bClosing;

		private const int MinCount = 7;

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

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected void OnClickCancel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_data.CancelCallback();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30009), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				if (_data.CancelCallback != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected void OnClickClose()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected void OnClickConfirm()
		{
			int num = 9;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
				{
					object obj2 = obj;
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((126202581));
					UIHelper.ShowTips((string)(obj2), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					bClosing = (byte)(1) != 0;
					return;
				case 0:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					if (_data.ConfirmCallback != null)
					{
						num = 7;
						break;
					}
					goto IL_008f;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((_data.cost + _data.totolPT < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 3);
					break;
				case 6:
					if (!bClosing)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					if (_data.CheckFunc())
					{
						goto IL_0182;
					}
					return;
				case 5:
					if (!Popup_BoardShopPanel.IsPvpShop())
					{
						text = "余额不足无法购买";
						goto IL_022b;
					}
					num = 8;
					break;
				case 8:
					text = Lang.GetText((ExprUtility.Multiply((-487156223), (-146429906))), (((byte)(0))) != 0);
					goto IL_022b;
				case 7:
					_data.ConfirmCallback();
					goto IL_008f;
				case 3:
					{
						if (_data.CheckFunc != null)
						{
							num = 2;
							break;
						}
						goto IL_0182;
					}
					IL_008f:
					num = 1;
					break;
					IL_022b:
					obj = text;
					num = 4;
					break;
					IL_0182:
					num = 6;
					break;
				}
			}
		}

		private static bool IsPvpShop()
		{
			int num = 1;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					return ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)2;
				case 2:
					reflectionCardShopComponent = (ReflectionCardShopComponent)obj2;
					num = ((reflectionCardShopComponent != null) ? 0 : 5);
					continue;
				case 4:
					obj = ((Entity)(scene)).ReflectionCardShopComp();
					goto IL_0086;
				case 3:
					obj = null;
					goto IL_0086;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0086:
					obj2 = obj;
					num = 2;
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

		public void SetListView(RectTransform root, List<ChessSaveInfo> infos, bool bBuy, TeamSaveData savedata)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<ChessSaveInfo>.Enumerator enumerator = infos.GetEnumerator();
				try
				{
					Item_CoreCard item_CoreCard = default;
					ChessSaveInfo current = default;
					while (true)
					{
						IL_00f5:
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 4:
								item_CoreCard = YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(root)).GetChild((num)))).gameObject));
								goto IL_0101;
							default:
								current = enumerator.Current;
								item_CoreCard = null;
								num2 = ((num < ((Transform)(root)).childCount) ? 4 : 3);
								continue;
							case 0:
								break;
							case 3:
								item_CoreCard = YIUIFactory.Instantiate<Item_CoreCard>((RectTransform)(root));
								goto IL_0101;
							case 2:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_003c;
									}
									num2 = 1;
									continue;
								}
								IL_0101:
								num2 = 0;
								continue;
							}
							((GameObject)(item_CoreCard.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							((Item_CoreCard)(item_CoreCard)).InitOnlyInfo((current), ((bBuy ? ((byte)1) : ((byte)0))) != 0, (TeamSaveData)(savedata));
							num += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00f5;
							continue;
							end_IL_003c:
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
				Item_CoreCard item_CoreCard3 = default;
				while (true)
				{
					int num2 = 5;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (num >= 7)
							{
								goto IL_027e;
							}
							num2 = 1;
							continue;
						case 6:
							item_CoreCard3 = YIUIFactory.Instantiate<Item_CoreCard>((RectTransform)(root));
							goto IL_0215;
						case 2:
							item_CoreCard3 = YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(root)).GetChild((num)))).gameObject));
							goto IL_0215;
						default:
							item_CoreCard3 = null;
							num2 = ((num < ((Transform)(root)).childCount) ? 2 : 6);
							continue;
						case 4:
							if (num >= ((Transform)(root)).childCount)
							{
								return;
							}
							num2 = 3;
							continue;
						case 0:
							break;
						case 3:
							{
								Item_CoreCard item_CoreCard2 = YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(root)).GetChild((num)))).gameObject));
								((Item_CoreCard)(item_CoreCard2)).InitOnlyInfo((new ChessSaveInfo
								{
									id = -1
								}), ((bBuy ? ((byte)1) : ((byte)0))) != 0, (TeamSaveData)(savedata));
								((GameObject)(item_CoreCard2.OwnerGameObject)).SetActive((((byte)(0))) != 0);
								num += 1;
								goto IL_027e;
							}
							IL_0215:
							num2 = 0;
							continue;
							IL_027e:
							num2 = 4;
							continue;
						}
						break;
					}
					((GameObject)(item_CoreCard3.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CoreCard)(item_CoreCard3)).InitOnlyInfo((new ChessSaveInfo
					{
						id = -1
					}), ((bBuy ? ((byte)1) : ((byte)0))) != 0, (TeamSaveData)(savedata));
					num += 1;
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(ShopPopupData p1)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
