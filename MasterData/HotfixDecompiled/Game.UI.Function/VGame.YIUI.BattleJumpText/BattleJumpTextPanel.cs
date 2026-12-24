namespace VGame.YIUI.BattleJumpText
{
	[PanelEvent]
	public sealed class BattleJumpTextPanel : BattleJumpTextPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0076;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0076:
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

		private YIUI_BattleJumpTextComponent comp;

		public static Dictionary<JumpTextDurationType, JumpTextDurationStrategyBase> DurationStrategies = new Dictionary<JumpTextDurationType, JumpTextDurationStrategyBase>
		{
			{
				(JumpTextDurationType)ExprUtility.Multiply((-1691519837), (0)),
				new NormalDurationStrategy()
			},
			{
				(JumpTextDurationType)ExprUtility.Xor((-2097817526), (-2097817525)),
				new ReplaceDurationStrategy()
			},
			{
				(JumpTextDurationType)2,
				new NormalDurationStrategy()
			}
		};

		private readonly JumpTextGroupTracker groupTracker = new JumpTextGroupTracker();

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					lstRes.Add("VGameUI/BattleJumpText/Prefabs/Modification_New.prefab");
					if (BattleJumpTextPanel.DeferJumpTextToTurnRes())
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<string, int>.Enumerator enumerator = BattleJumpTextPreloadSetting.PreloadResCountDic.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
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
							lstRes.Add(enumerator.Current.Key);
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
				num = 1;
			}
		}

		private static bool DeferJumpTextToTurnRes()
		{
			return BattleTurnResComponentSystem.ExpectLead((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene()));
		}

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!BattleJumpTextPanel.DeferJumpTextToTurnRes())
					{
						goto IL_0029;
					}
					break;
				case 0:
				{
					Dictionary<string, int>.Enumerator enumerator = BattleJumpTextPreloadSetting.PreloadResCountDic.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ba:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004f;
									}
									num = 0;
									continue;
								}
								KeyValuePair<string, int> current = enumerator.Current;
								GameObjectPoolHelper.InitPool((string)(current.Key), (current.Value), (PoolInflationType)(0), (PoolEvictPolicy)(ExprUtility.Multiply((-1691519837), (0))), (1625819369));
								goto IL_00ba;
								continue;
								end_IL_004f:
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
					break;
				}
				}
				break;
				IL_0029:
				num = 0;
			}
			switch (0)
			{
			}
			Dictionary<JumpTextDurationType, JumpTextDurationStrategyBase>.Enumerator enumerator2 = DurationStrategies.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0134:
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0123;
						}
						enumerator2.Current.Value.parent = OwnerRectTransform;
						goto IL_0134;
						continue;
						end_IL_0123:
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
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			comp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleJumpTextComponent>();
			HeadJumpTextMount.FallbackParent = (Transform)(OwnerRectTransform);
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockUpRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockUpRectTransform));
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockLeftDownRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockLeftDownRectTransform));
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockRightDownRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockRightDownRectTransform));
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockDownRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockDownRectTransform));
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockLeftRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockLeftRectTransform));
			comp.BlockArea[((UnityEngine.Object)(((BattleJumpTextPanelBase)(this)).u_ComBlockRightRectTransform)).name] = ((YIUI_BattleJumpTextComponent)(comp)).GetUIScreenRect((RectTransform)(((BattleJumpTextPanelBase)(this)).u_ComBlockRightRectTransform));
			((BindableProperty<JumpTextData>)(comp.NewJumpTextDataProp)).Register((Action<JumpTextData>)(new Action<JumpTextData>(OnNewJumpTextDataProp)));
			((YIUI_BattleJumpTextComponent)(comp)).RegisterEvent();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleFinishTurnStart>)(new Action<Evt_OnBattleFinishTurnStart>(OnBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnBattleEnd(Evt_OnBattleFinishTurnStart argv)
		{
			((GameObject)(OwnerGameObject)).activeSelf;
		}

		private void OnNewJumpTextDataProp(JumpTextData jumpTextData)
		{
						goto __obf_state_1014_default;
			__obf_state_1014_default:
				if (((JumpTextGroupTracker)(groupTracker)).Prepare((JumpTextData)(jumpTextData)))
				{
					return;
				}
				goto __obf_state_1014_3;
			__obf_state_1014_0:
				((JumpTextDurationStrategyBase)(DurationStrategies[(JumpTextDurationType)ExprUtility.Multiply((-1691519837), (0))])).PlayEnd();
				((JumpTextDurationStrategyBase)(DurationStrategies[(JumpTextDurationType)2])).PlayEnd();
				((JumpTextGroupTracker)(groupTracker)).Reset();
				goto IL_0026;
			__obf_state_1014_3:
				if (jumpTextData.jumpTextDurationType == (JumpTextDurationType)(1))
				{
					goto __obf_state_1014_0;
				}
				goto IL_0026;
			__obf_state_1014_1:
				{
					JumpTextDurationStrategyBase jumpTextDurationStrategyBase = DurationStrategies[jumpTextData.jumpTextDurationType];
					((JumpTextDurationStrategyBase)(jumpTextDurationStrategyBase)).ShowJumpText((JumpTextData)(jumpTextData));
					((JumpTextGroupTracker)(groupTracker)).Track((JumpTextData)(jumpTextData), (JumpTextCountDownHandler)(((JumpTextDurationStrategyBase)(jumpTextDurationStrategyBase)).LastShownHandler));
					return;
				}
			IL_0026:
				goto __obf_state_1014_1;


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
			switch (0)
			{
			default:
			{
				((YIUI_BattleJumpTextComponent)(comp)).UnRegisterEvent();
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnBattleFinishTurnStart>)(new Action<Evt_OnBattleFinishTurnStart>(OnBattleEnd)));
				((BindableProperty<JumpTextData>)(comp.NewJumpTextDataProp)).UnRegister((Action<JumpTextData>)(new Action<JumpTextData>(OnNewJumpTextDataProp)));
				((JumpTextGroupTracker)(groupTracker)).Reset();
				Dictionary<JumpTextDurationType, JumpTextDurationStrategyBase>.Enumerator enumerator = DurationStrategies.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_00d1:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0093;
							}
							((JumpTextDurationStrategyBase)(enumerator.Current.Value)).Destroy();
							goto IL_00d1;
							continue;
							end_IL_0093:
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
				num = 0;
				YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
					{
						YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent = yIUI_BattleJumpTextComponent2;
						TraceRt.ViewEnter((ExprUtility.Add((22712027), (384876925))));
						((DisposeObject)(yIUI_BattleJumpTextComponent)).Dispose();
						TraceRt.ViewExit();
						return;
					}
					}
					ComponentPoolManager<BattleJumpTextItem>.Destroy();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					HeadJumpTextMount.FallbackParent = (Transform)(null);
					YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent3 = comp;
					if (yIUI_BattleJumpTextComponent3 == null)
					{
						yIUI_BattleJumpTextComponent2 = yIUI_BattleJumpTextComponent3;
						num = 2;
					}
					else
					{
						yIUI_BattleJumpTextComponent2 = yIUI_BattleJumpTextComponent3;
						num = 1;
					}
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
