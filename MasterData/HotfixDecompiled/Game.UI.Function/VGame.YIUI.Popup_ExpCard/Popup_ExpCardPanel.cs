namespace VGame.YIUI.Popup_ExpCard
{
	[PanelEvent]
	public sealed class Popup_ExpCardPanel : Popup_ExpCardPanelBase, IYIUIOpen<Popup_ExpCardPanelData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a1:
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
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_ExpCardPanel <>4__this;

			public Popup_ExpCardPanelData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_ExpCardPanel popup_ExpCardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					ETTask eTTask = default;
					TipsExtraBounds tipsExtraBounds = default;
					bool flag2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							UITipsHelper.ShowLeftOrRight((RectTransform)(p1.rt), (RectTransform)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_Feature.OwnerRectTransform), (1913848805), (1913848805), (tipsExtraBounds));
							if (flag2)
							{
								num2 = 2;
								continue;
							}
							goto IL_007e;
						case 2:
							((Popup_ExpCardPanel)(popup_ExpCardPanel)).LayoutTipsUnlockCondition();
							goto IL_007e;
						default:
						{
							((ClickEventPenetration)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_ComBGCloseClickEventPenetration)).SetEventPenetration(((p1.IsClickPenetration ? ((byte)1) : ((byte)0))) != 0);
							((ClickEventPenetration)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_ComBGCloseClickEventPenetration)).SetBlockRoot((Transform)(p1.rt));
							ChessSaveInfo chessSaveInfo = new ChessSaveInfo
							{
								id = p1.confID,
								level = p1.lv
							};
							cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((p1.confID));
							int num5 = Math.Clamp(p1.lv, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
							int num6 = ((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[num5 - (1)])).Star;
							((Tips_Feature)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_Feature)).SetData((chessSaveInfo), (num6), (null), (null), (null));
							((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_Feature)).u_ComStarsRectTransform)).gameObject)).SetActive(((p1.ShowStars ? ((byte)1) : ((byte)0))) != 0);
							flag2 = (string.IsNullOrEmpty(p1.unlockConditionText) ? 1 : 0) == 0;
							((UIBase)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_UnlockCondition)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							tipsExtraBounds = default;
							if (flag2)
							{
								num2 = 0;
								continue;
							}
							goto IL_0075;
						}
						case 1:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0063;
						case 0:
						{
							((Tips_UnlockCondition)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_UnlockCondition)).SetData((string)(p1.unlockConditionText));
							((Tips_UnlockConditionBase)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_UnlockCondition)).ApplyStateSwitchBackground((Tips_UnlockConditionBase.ESwitchBackground)(0));
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_UnlockCondition.OwnerRectTransform));
							RectTransform rectTransform = ((Tips_UnlockConditionBase)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_UnlockCondition)).u_ComImg_BgRectTransform;
							float num3 = 1913848805;
							Rect rect = ((RectTransform)(rectTransform)).rect;
							float num4 = ((Rect*)((nint)(&rect)))->width;
							rect = ((RectTransform)(((Popup_ExpCardPanelBase)(popup_ExpCardPanel)).u_UITips_Feature.OwnerRectTransform)).rect;
							float right = Mathf.Max((num3), (num4 - ((Rect*)((nint)(&rect)))->width));
							float left = 1913848805;
							rect = ((RectTransform)(rectTransform)).rect;
							tipsExtraBounds = new TipsExtraBounds(left, right, ((Rect*)((nint)(&rect)))->height, 1913848805);
							goto IL_0075;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0075:
							num2 = 7;
							continue;
							IL_0063:
							num2 = 3;
							continue;
							IL_007e:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Popup_ExpCardPanelBase)(this)).u_ComBGCloseClickEventPenetration) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((ClickEventPenetration)(((Popup_ExpCardPanelBase)(this)).u_ComBGCloseClickEventPenetration)).ClearBlockRoots();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(Popup_ExpCardPanelData p1)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void LayoutTipsUnlockCondition()
		{
			RectTransform ownerRectTransform = ((Popup_ExpCardPanelBase)(this)).u_UITips_Feature.OwnerRectTransform;
			RectTransform ownerRectTransform2 = ((Popup_ExpCardPanelBase)(this)).u_UITips_UnlockCondition.OwnerRectTransform;
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
			float y = ((RectTransform)(ownerRectTransform)).anchoredPosition.y;
			Rect rect = ((RectTransform)(ownerRectTransform)).rect;
			float y2 = ExprUtility.Add((y), (((Rect*)((nint)(&rect)))->height / -1492999995));
			float x = ((RectTransform)(ownerRectTransform)).anchoredPosition.x;
			rect = ((RectTransform)(ownerRectTransform)).rect;
			float x2 = x - ((Rect*)((nint)(&rect)))->width / -1492999995;
			((RectTransform)(ownerRectTransform2)).anchoredPosition = (new Vector2(x2, y2));
		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}
	}
}
