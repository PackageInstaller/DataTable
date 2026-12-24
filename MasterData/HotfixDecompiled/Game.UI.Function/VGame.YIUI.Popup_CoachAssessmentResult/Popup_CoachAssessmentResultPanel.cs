namespace VGame.YIUI.Popup_CoachAssessmentResult
{
	[PanelEvent]
	public sealed class Popup_CoachAssessmentResultPanel : Popup_CoachAssessmentResultPanelBase, IYIUIOpen<EnumFightResult>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public int displayedLevel;

			public Popup_CoachAssessmentResultPanel <>4__this;

			public int value;

			internal int <PlayQualifyNumRoll>b__1()
			{
				return value;
			}

			internal void <PlayQualifyNumRoll>b__2(int x)
			{
				value = x;
				RefreshLevel((value));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_CoachAssessmentResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_CoachAssessmentResultPanel popup_CoachAssessmentResultPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((Popup_CoachAssessmentResultPanel)(popup_CoachAssessmentResultPanel)).SetNewSeason();
								flag = (byte)(1) != 0;
								break;
							}
							IL_009f:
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Popup_CoachAssessmentResultPanel <>4__this;

			public EnumFightResult result;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_CoachAssessmentResultPanel popup_CoachAssessmentResultPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d3;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((Popup_CoachAssessmentResultPanel)(popup_CoachAssessmentResultPanel)).SetResult((EnumFightResult)((int)result));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d3:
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

		private CoachComponent _coachComponent;

		private Tween _qualifyNumTween;

		protected override void Initialize()
		{
			_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
			((Btn_Common_Mid)(((Popup_CoachAssessmentResultPanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(CloseCallback)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 2;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Tween)(tween)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				Tween qualifyNumTween = _qualifyNumTween;
				if (qualifyNumTween == null)
				{
					tween = qualifyNumTween;
					num = 1;
				}
				else
				{
					tween = qualifyNumTween;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					return;
				}
				Tween qualifyNumTween = _qualifyNumTween;
				if (qualifyNumTween == null)
				{
					tween = qualifyNumTween;
					num = 1;
				}
				else
				{
					tween = qualifyNumTween;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(EnumFightResult result)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.result = result;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30222), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		private void SetResult(EnumFightResult result)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					((UIStateBinder)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComResultsColor)).ApplyState((0));
					((TMP_Text)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyTitleText)).text = (string)("教练等级已提升");
					int num2 = ExprUtility.Subtract((_coachComponent.CoachLevel), (1));
					int num3 = CoachUtil.GetDisplayCoachLevel((num2));
					((Popup_CoachAssessmentResultPanel)(this)).PlayQualifyNumRoll((CoachUtil.GetDisplayCoachLevel((num2 - (1)))), (num3), (1908845755));
					return;
				}
				case 0:
					((UIStateBinder)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComResultsColor)).ApplyState((1));
					((TMP_Text)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_FailedTitleText)).text = (string)("考核未通过");
					return;
				}
				switch (ExprUtility.Subtract(((int)result), (1)))
				{
				default:
					return;
				case 1:
				case 3:
					num = 0;
					break;
				case 0:
				case 2:
					num = 2;
					break;
				}
			}
		}

		private void SetNewSeason()
		{
			((UIStateBinder)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComResultsColor)).ApplyState((0));
			((TMP_Text)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyContentText)).text = (string)(Lang.GetText((ExprUtility.Xor((-330800222), (-330500293))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			int num = _coachComponent.CoachLevel - (1);
			((TMP_Text)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyNumText)).text = (string)(ZString.Format((string)("{0}"), (CoachUtil.GetDisplayCoachLevel((num)))));
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComLayoutQualifyRectTransform));
		}

		private void PlayQualifyNumRoll(int fromLevel, int targetLevel, float duration = 1f)
		{
			int num = 2;
			Tween tween = default;
			<>c__DisplayClass12_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (fromLevel < 0)
					{
						num = 5;
						continue;
					}
					goto IL_0099;
				case 5:
					fromLevel = 0;
					goto IL_0099;
				case 0:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 4:
					{
						obj.value = fromLevel;
						obj.displayedLevel = -2147483648;
						RefreshLevel((fromLevel));
						TweenerCore<int, int, NoOptions> tweenerCore = ((TweenerCore<int, int, NoOptions>)(DOTween.To((DOGetter<int>)(new DOGetter<int>(obj.<PlayQualifyNumRoll>b__1)), (DOSetter<int>)(new DOSetter<int>(obj.<PlayQualifyNumRoll>b__2)), (targetLevel), (duration)))).SetEase((Ease)(5));
						Tweener tweener = ((Transform)(((TMP_Text)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyNumText)).transform)).DOPunchScale((new Vector3(-1446002369, -1446002369, -1446002369)), (-1116974225), (6), (1671585825));
						_qualifyNumTween = ((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).Append((Tween)(tweenerCore)))).Append((Tween)(tweener));
						return;
					}
					IL_0099:
					num = 4;
					continue;
				}
				obj = new <>c__DisplayClass12_0();
				obj.<>4__this = this;
				Tween qualifyNumTween = _qualifyNumTween;
				if (qualifyNumTween == null)
				{
					tween = qualifyNumTween;
					num = 1;
				}
				else
				{
					tween = qualifyNumTween;
					num = 0;
				}
			}
		}

		private void CloseCallback()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-1048512837), (-636274648))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
			((DelayedNotificationComponent)(((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(16));
		}
	}
}
