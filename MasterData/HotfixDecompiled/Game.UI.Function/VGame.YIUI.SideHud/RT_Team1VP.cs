namespace VGame.YIUI.SideHud
{
	public sealed class RT_Team1VP : RT_Team1VPBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SwitchDisplayModeInternal>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RT_Team1VP <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				RT_Team1VP rT_Team1VP = <>4__this;
				try
				{
					switch (0)
					{
					default:
						((VGameAudioManager)(VGameAudioManager.Instance)).PlayBtnClick();
						((Behaviour)(((RT_Team1VPBase)(rT_Team1VP)).u_ComW_T1Button)).enabled = (((byte)(0))) != 0;
						((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(rT_Team1VP)).u_ComPnl_CardExpandRectTransform)).gameObject)).Active(((rT_Team1VP.bTDetail ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(rT_Team1VP)).u_ComPnl_CardCollapseRectTransform)).gameObject)).Active(((((rT_Team1VP.bTDetail ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						((RT_Team1VP)(rT_Team1VP)).ApplyDisplayModeAnimation();
						((Behaviour)(((RT_Team1VPBase)(rT_Team1VP)).u_ComW_T1Button)).enabled = (((byte)(1))) != 0;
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

		public static int CollapseHash = Animator.StringToHash((string)("Collapse"));

		public static int ExplainHash = Animator.StringToHash((string)("Explain"));

		public static int ActiveHash = Animator.StringToHash((string)("Active"));

		public static int Active_LoopHash = Animator.StringToHash((string)("Active_Loop"));

		private bool bTDetail;

		private bool displayModeAnimationPending;

		public int teamId;

		private Evt_TacticUIView _lastEvtTacticUIView;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((RT_Team1VPBase)(this)).u_ComW_T1Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClicku_ComW_T1Button)));
			_lastEvtTacticUIView = default;
			((ETTask)(((Animator)(((RT_Team1VPBase)(this)).u_ComW_T1Animator)).PlayAndWaitAnimation((UIAnimNameDefine.NormalHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (displayModeAnimationPending)
					{
						break;
					}
					return;
				case 1:
					((RT_Team1VP)(this)).ApplyDisplayModeAnimation();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetTeam(int id)
		{
			teamId = id;
		}

		private void OnClicku_ComW_T1Button()
		{
			bTDetail = (bTDetail ? 1 : 0) == 0;
			((ETTask)(((RT_Team1VP)(this)).SwitchDisplayModeInternal())).Coroutine();
		}

		[AsyncStateMachine(typeof(<SwitchDisplayModeInternal>d__15))]
		private unsafe ETTask SwitchDisplayModeInternal()
		{
			<SwitchDisplayModeInternal>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyDisplayModeAnimation()
		{
			int num = 6;
			RT_Team1VP rT_Team1VP3 = default;
			int num5 = default;
			Animator animator4 = default;
			Animator animator2 = default;
			RT_Team1VP rT_Team1VP2 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator5;
				int num4;
				RT_Team1VP rT_Team1VP;
				int num3;
				switch (num)
				{
				case 1:
					rT_Team1VP3.displayModeAnimationPending = (byte)num5 != 0;
					if (displayModeAnimationPending)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					animator5 = animator4;
					num4 = ExplainHash;
					goto IL_0100;
				case 4:
					animator5 = animator4;
					num4 = CollapseHash;
					goto IL_0100;
				default:
					animator2 = ((RT_Team1VPBase)(this)).u_ComW_T1Animator;
					if (!(UnityEngine.Object)(animator2) == (UnityEngine.Object)(null))
					{
						rT_Team1VP2 = this;
						num = 7;
					}
					else
					{
						rT_Team1VP2 = this;
						num = 2;
					}
					break;
				case 2:
					rT_Team1VP = rT_Team1VP2;
					num3 = 1;
					goto IL_00d8;
				case 0:
				{
					Animator animator3 = animator2;
					if (!bTDetail)
					{
						animator4 = animator3;
						num = 4;
					}
					else
					{
						animator4 = animator3;
						num = 5;
					}
					break;
				}
				case 7:
					rT_Team1VP = rT_Team1VP2;
					num3 = (((((Behaviour)(animator2)).isActiveAndEnabled ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00d8;
				case 3:
					{
						((Animator)(animator)).Play((num2), (2), (1913848805));
						return;
					}
					IL_00d8:
					num5 = num3;
					rT_Team1VP3 = rT_Team1VP;
					num = 1;
					break;
					IL_0100:
					num2 = num4;
					animator = animator5;
					num = 3;
					break;
				}
			}
		}

		public void RefreshTacticUIView(Evt_TacticUIView argv)
		{
			int num = 3;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Animator)(((RT_Team1VPBase)(this)).u_ComW_T1Animator)).Play((Active_LoopHash), (1), (1913848805));
					return;
				case 8:
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ExprUtility.Multiply((num2), (-1148162845)).ToString("F0"));
					((Progress)(((RT_Team1VPBase)(this)).u_ComProgressProgress)).SetProgress((num2));
					goto IL_0035;
				case 7:
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_Num_1TextMeshProUGUI)).SetText((string)(argv.curNum.ToString()), (((byte)(1))) != 0);
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_Num_2TextMeshProUGUI)).SetText((string)(argv.maxNum.ToString()), (((byte)(1))) != 0);
					((DynamicGridGenerator)(((RT_Team1VPBase)(this)).u_ComProgressDynamicGridGenerator)).UpdateMaxGridCount((argv.maxNum));
					((Progress)(((RT_Team1VPBase)(this)).u_ComTimesProgressProgress)).SetProgress((argv.curNum), (argv.maxNum));
					goto IL_0035;
				case 1:
					if (argv.anim == "Success")
					{
						num = 0;
						break;
					}
					goto IL_0189;
				case 4:
					if (argv.anim == "SuccessFlash")
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((UIStateBinder)(((RT_Team1VPBase)(this)).u_ComTeam1CardState)).ApplyState(((int)argv.type));
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComPnl_CardExpandRectTransform)).gameObject)).Active(((bTDetail ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComPnl_CardCollapseRectTransform)).gameObject)).Active(((((bTDetail ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					_lastEvtTacticUIView = argv;
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_CardNameTextMeshProUGUI)).SetText((string)(argv.text), (((byte)(1))) != 0);
					switch (argv.type)
					{
					case ETacticUIType.Progress:
						num = 8;
						goto end_IL_0007;
					case ETacticUIType.Number:
						num = 7;
						goto end_IL_0007;
					}
					goto IL_0035;
				case 0:
					((Animator)(((RT_Team1VPBase)(this)).u_ComW_T1Animator)).Play((ActiveHash), (ExprUtility.Xor((-2097817526), (-2097817525))), (1913848805));
					goto IL_0189;
				case 6:
					num2 = ExprUtility.Divide((1908845755 * (float)argv.curNum), (argv.maxNum));
					goto IL_0303;
				default:
					{
						num2 = 1908845755;
						if (argv.maxNum <= 0)
						{
							num2 = 1908845755;
							goto IL_0303;
						}
						num = 6;
						break;
					}
					IL_0303:
					num = 2;
					break;
					IL_0035:
					num = 1;
					break;
					IL_0189:
					num = 4;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public void FreshTeamTactic()
		{
			((RT_Team1VP)(this)).FreshTeamTactic((BattleWorldSnapshot)(RT_Team1VP.ReadSnap()));
		}

		public void FreshTeamTactic(BattleWorldSnapshot snap)
		{
			int num = ((YIUIComponent.ClientScene == null) ? 7 : 8);
			CTactic cTactic = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComW_T1_EmptyRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComW_T1Button)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComW_T1_EmptyRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComW_T1Button)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)((RT_Team1VP)(this)).TacticType((BattleWorldSnapshot)(snap), (((BattleWorldSnapshot)(snap)).CurRound))));
					((Image)(((RT_Team1VPBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_CardNameTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
					((TMP_Text)(((RT_Team1VPBase)(this)).u_ComTxt_CardExplainTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(((CTactic)(cTactic)).Desc), (((byte)(1))) != 0);
					if (_lastEvtTacticUIView.Equals(default(Evt_TacticUIView)))
					{
						num = 4;
						break;
					}
					goto IL_02e1;
				case 4:
					_lastEvtTacticUIView = new Evt_TacticUIView
					{
						teamNum = ExprUtility.Multiply((-1691519837), (0)),
						TeamId = teamId,
						text = ((CTactic)(cTactic)).Name,
						anim = "Idle"
					};
					goto IL_02e1;
				default:
					Log.Error((string)("ClientScene == null"));
					return;
				case 0:
					num = ((((BattleWorldSnapshot)(snap)).CurRound - (1) < 0) ? 1 : 6);
					break;
				case 8:
					if (((Scene)(YIUIComponent.ClientScene)).CurrentScene() != null)
					{
						if (snap == null)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 2;
					}
					break;
				case 2:
					Log.Error((string)("CurrentScene == null"));
					return;
				case 3:
					if (teamId == 0)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					{
						((ETTask)(((RT_Team1VP)(this)).SwitchDisplayModeInternal())).Coroutine();
						((RT_Team1VP)(this)).OnUIView((_lastEvtTacticUIView));
						return;
					}
					IL_02e1:
					num = 5;
					break;
				}
			}
		}

		private EAgainstTag TacticType(BattleWorldSnapshot snap, int round)
		{
			int num = 0;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					reference = ref ((BattleWorldSnapshot)(snap)).TeamAt((num2));
					num = ((reference.TacticCount >= round) ? 4 : 3);
					break;
				default:
					num2 = ((BattleWorldSnapshot)(snap)).TeamIndexOf((teamId));
					if (num2 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0091;
				case 2:
					if (round > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0091;
				case 3:
					return (EAgainstTag)(0);
				case 1:
					return (EAgainstTag)(0);
				case 4:
					{
						return (EAgainstTag)((BattleWorldSnapshot)(snap)).TacticAt((reference.TacticStart + round - (1)));
					}
					IL_0091:
					num = 1;
					break;
				}
			}
		}

		private static BattleWorldSnapshot ReadSnap()
		{
			int num = 1;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 2:
					obj3 = ((Scene)(scene)).CurrentScene();
					goto IL_0054;
				case 3:
					obj3 = null;
					goto IL_0054;
				case 0:
					{
						object obj = obj2;
						TraceRt.ViewEnter((369347284));
						BattleWorldSnapshot result = BattleWorldView.Read((Scene)(obj));
						TraceRt.ViewExit();
						return result;
					}
					IL_0054:
					obj2 = obj3;
					num = 0;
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
					num = 2;
				}
			}
		}

		public void OnUIView(Evt_TacticUIView argv)
		{
			((RT_Team1VP)(this)).RefreshTacticUIView((argv));
		}

		public void Close()
		{
			((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComPnl_CardCollapseRectTransform)).gameObject)).Active((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((RT_Team1VPBase)(this)).u_ComPnl_CardExpandRectTransform)).gameObject)).Active((((byte)(0))) != 0);
		}
	}
}
