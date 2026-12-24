namespace VGame.YIUI.DormStory
{
	public sealed class ScoreLineView : ScoreLineViewBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPlotRecapAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScoreLineView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScoreLineView scoreLineView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 6);
					PlotRecapComponent plotRecapComponent = default;
					Scene clientScene = default;
					ETTask eTTask = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							plotRecapComponent = ((Entity)(clientScene)).PlotRecapComp();
							num2 = ((plotRecapComponent == null) ? 1 : 13);
							continue;
						case 13:
							((PlotRecapComponent)(plotRecapComponent)).SetPendingOssEnterChannel((EOssPlotRecapEnterChannel)(1));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPanel, int, Cfg.Cultivation.EScriptType>((scoreLineView._scriptId), (Cfg.Cultivation.EScriptType)(1), (EWindowOpenOption)(9)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_01fe;
						default:
							if (scoreLineView._ipCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 12;
								continue;
							}
							goto IL_02df;
						case 2:
							Log.LogError((string)("[ScoreLineView] 剧本配置缺失 ScriptID={0} IP={1}"), (scoreLineView._scriptId), (cfg.ip_character.IPCharacterEnum)((int)scoreLineView._ipCharacterEnum));
							break;
						case 12:
							if (scoreLineView._scriptId > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_02df;
						case 9:
							clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								break;
							}
							num2 = 7;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fe;
						case 8:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((493135035));
							UIHelper.ShowTips((string)("差分线尚未解锁"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scoreLineView._scriptId));
							num2 = ((cCultivationScript != null) ? 3 : 2);
							continue;
						case 0:
							if (scoreLineView._unlocked)
							{
								num2 = 4;
								continue;
							}
							goto IL_02df;
						case 10:
							Log.LogError((string)("[ScoreLineView] 差分线剧本类型应为 Story，实际={0} ScriptID={1}"), (cfg.Cultivation.EScriptType)((int)((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type), (scoreLineView._scriptId));
							break;
						case 3:
							num2 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 9 : 10);
							continue;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							Log.Error((string)("[ScoreLineView] PlotRecapComponent 未初始化"));
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01fe:
							num2 = 5;
							continue;
							IL_02df:
							num2 = 8;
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScoreLineView <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScoreLineView scoreLineView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							scoreLineView._ipCharacterEnum = ip;
							scoreLineView._component.CurrentIP = ip;
							((ScoreLineView)(scoreLineView)).RefreshView();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00bb:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScoreLineView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScoreLineView scoreLineView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask<bool> eTTask = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<bool>)(((ScoreLineView)(scoreLineView)).OnOpen((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0058;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							flag = (byte)(0) != 0;
							break;
						default:
							iPCharacterEnum = ((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).GetCurrentDormCharacter();
							num2 = ((iPCharacterEnum == cfg.ip_character.IPCharacterEnum.None) ? 0 : 3);
							continue;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 5:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0058:
							num2 = 5;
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
		private struct <PlayHideAnimation>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScoreLineView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScoreLineView scoreLineView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScoreLineViewBase)(scoreLineView)).u_ComUIAnimationAdapter)).Play((string)("UI_ScoreLineView_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_015f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015f;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015f:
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
		private struct <PlayShowAnimation>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScoreLineView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScoreLineView scoreLineView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScoreLineViewBase)(scoreLineView)).u_ComUIAnimationAdapter)).Play((string)("UI_ScoreLineView_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0147;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0147;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(((ScoreLineViewBase)(scoreLineView)).u_ComUIAnimationAdapter)).Play((string)("UI_ScoreLineView_Loop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0147:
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

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private YIUI_DormStoryComponent _component;

		private int _scriptId;

		private bool _unlocked;

		private const string ShowAnim = "UI_ScoreLineView_Show";

		private const string HideAnim = "UI_ScoreLineView_Hide";

		private const string LoopAnim = "UI_ScoreLineView_Loop";

		private const string LockedTitle = "差分线未解锁";

		public bool HasContent { get; private set; } = (byte)(1) != 0;

		protected override void Initialize()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((ExprUtility.Add((160738480), (147020327))));
			YIUI_DormStoryComponent component = ((Entity)(instance)).GetOrAddComponent<YIUI_DormStoryComponent>();
			TraceRt.ViewExit();
			_component = component;
			((Btn_Common_Mid)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).SetBtnState((Btn_Common_MidBase.Etype)(ExprUtility.Multiply((-1691519837), (0))));
			((Btn_Common_Mid)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).SetBtnName((string)("前往查看"));
			((Btn_Common_Mid)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(OnClickEnter)));
		}

		protected override void OnEnable()
		{
			((ETTask)(((ScoreLineView)(this)).PlayShowAnimation())).Coroutine();
		}

		protected override void OnDisable()
		{
			((ETTask)(((ScoreLineView)(this)).PlayHideAnimation())).Coroutine();
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Mid)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickEnter)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool HasScoreLine(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			int num7 = default;
			DormitoryComponent dormitoryComponent = default;
			Scene scene = default;
			object obj4 = default;
			CPlotProgress cPlotProgress = default;
			CBasic cBasic = default;
			object obj2 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num8;
				int num9;
				object obj3;
				object obj;
				int num10;
				switch (num)
				{
				case 6:
					num8 = num7;
					num9 = (((DormitoryComponent)(dormitoryComponent)).HasAnyScoreLineScript(((int)ip)) ? 1 : 0);
					goto IL_0183;
				case 11:
					obj3 = ((Entity)(scene)).DormitoryComp();
					goto IL_013d;
				case 9:
					obj3 = null;
					goto IL_013d;
				case 3:
					dormitoryComponent = (DormitoryComponent)obj4;
					cPlotProgress = ScoreLineView.FindScoreLinePlot((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cPlotProgress != null)
					{
						num = 8;
						break;
					}
					obj = null;
					goto IL_014b;
				case 7:
					num8 = num7;
					num9 = 0;
					goto IL_0183;
				case 2:
					num10 = 0;
					goto IL_0159;
				default:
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
						num = 11;
					}
					break;
				}
				case 10:
					num10 = ((((CBasic)(cBasic)).ScriptID > 0) ? 1 : 0);
					goto IL_0159;
				case 1:
					cBasic = (CBasic)obj2;
					num = ((cBasic == null) ? 2 : 10);
					break;
				case 4:
				{
					int num5 = num6;
					if (dormitoryComponent != null)
					{
						num7 = num5;
						num = 6;
					}
					else
					{
						num7 = num5;
						num = 7;
					}
					break;
				}
				case 8:
					obj = ScoreLineView.FindFirstScoreLineBasic((cfg.ip_character.IPCharacterEnum)((int)ip), (List<TagType>)(((CPlotProgress)(cPlotProgress)).TagList));
					goto IL_014b;
				case 5:
					{
						int num2 = num3;
						bool flag = (byte)num4 != 0;
						return (byte)ExprUtility.Or((num2), (flag ? 1 : 0)) != 0;
					}
					IL_014b:
					obj2 = obj;
					num = 1;
					break;
					IL_0183:
					num4 = num9;
					num3 = num8;
					num = 5;
					break;
					IL_013d:
					obj4 = obj3;
					num = 3;
					break;
					IL_0159:
					num6 = num10;
					num = 4;
					break;
				}
			}
		}

		private void RefreshView()
		{
			int num = 10;
			DormitoryComponent dormitoryComponent = default;
			int num11 = default;
			int num10 = default;
			CBasic cBasic = default;
			CPlotProgress cPlotProgress = default;
			Scene scene = default;
			object obj3 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			ScoreLineView scoreLineView3 = default;
			int num13 = default;
			int num5 = default;
			object obj6 = default;
			int num8 = default;
			int num4 = default;
			object obj2 = default;
			ScoreLineView scoreLineView = default;
			object obj = default;
			while (true)
			{
				int num12;
				int num9;
				object obj5;
				int num6;
				object obj7;
				object obj8;
				int num2;
				ScoreLineView scoreLineView2;
				object obj4;
				switch (num)
				{
				case 13:
					num12 = (((DormitoryComponent)(dormitoryComponent)).HasScoreLineScript(((int)_ipCharacterEnum), (num11)) ? 1 : 0);
					goto IL_044d;
				case 16:
					num9 = num10;
					obj5 = null;
					goto IL_0477;
				case 18:
					num6 = ((CBasic)(cBasic)).ScriptID;
					goto IL_043f;
				case 4:
					obj7 = ScoreLineView.FindFirstScoreLineBasic((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (List<TagType>)(((CPlotProgress)(cPlotProgress)).TagList));
					goto IL_0423;
				case 26:
					obj8 = ((Entity)(scene)).DormitoryComp();
					goto IL_0415;
				case 9:
					_scriptId = num11;
					_unlocked = ((DormitoryComponent)(dormitoryComponent)).IsScoreLineScriptUnlocked(((int)_ipCharacterEnum), (num11));
					num = (_unlocked ? 25 : 24);
					break;
				case 12:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_043f;
				case 19:
					num2 = ((((CBasic)(cBasic)).ScriptID > 0) ? 1 : 0);
					goto IL_0431;
				case 1:
					cBasic = (CBasic)obj3;
					num = ((cBasic == null) ? 0 : 19);
					break;
				case 25:
					((ScoreLineViewBase)(this)).ApplyStateLocked((ScoreLineViewBase.ELocked)(ExprUtility.Multiply((-1691519837), (0))));
					((TMP_Text)(((ScoreLineViewBase)(this)).u_ComStoryNameTextMeshProUGUI)).text = (string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name), (((byte)(0))) != 0));
					((TMP_Text)(((ScoreLineViewBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).text = (string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Desc), (((byte)(0))) != 0));
					if (cBasic == null)
					{
						scoreLineView3 = this;
						num = 23;
					}
					else
					{
						scoreLineView3 = this;
						num = 3;
					}
					break;
				case 11:
				{
					int num14 = num13;
					if (num11 <= 0)
					{
						num10 = num14;
						num = 16;
					}
					else
					{
						num10 = num14;
						num = 22;
					}
					break;
				}
				case 15:
					num11 = num5;
					num = ((dormitoryComponent != null) ? 13 : 8);
					break;
				case 22:
					num9 = num10;
					obj5 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num11));
					goto IL_0477;
				case 5:
					((ScoreLineView)(this)).ApplyLockedState((CBasic)(cBasic));
					return;
				case 3:
					scoreLineView2 = scoreLineView3;
					obj4 = ((CBasic)(cBasic)).Icon;
					goto IL_04a3;
				case 14:
					obj8 = null;
					goto IL_0415;
				default:
					_scriptId = 0;
					_unlocked = (byte)(0) != 0;
					num = ((!ScoreLineView.HasScoreLine((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum))) ? 2 : 7);
					break;
				case 8:
					num12 = 0;
					goto IL_044d;
				case 24:
					((ScoreLineView)(this)).ApplyLockedState((CBasic)(cBasic));
					return;
				case 17:
					dormitoryComponent = (DormitoryComponent)obj6;
					cPlotProgress = ScoreLineView.FindScoreLinePlot((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					if (cPlotProgress == null)
					{
						obj7 = null;
						goto IL_0423;
					}
					num = 4;
					break;
				case 7:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 14;
					}
					else
					{
						scene = clientScene;
						num = 26;
					}
					break;
				}
				case 6:
				{
					int num7 = num8;
					((ScoreLineView)(this)).SetScoreLineContentVisible((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ScoreLineView)(this)).NotifyPanelEmpty((((byte)(0))) != 0);
					num = ((num7 != 0) ? 18 : 12);
					break;
				}
				case 2:
					((ScoreLineView)(this)).ApplyEmptyState();
					return;
				case 23:
					scoreLineView2 = scoreLineView3;
					obj4 = null;
					goto IL_04a3;
				case 21:
				{
					int num3 = num4;
					cCultivationScript = (cfg.Cultivation.CCultivationScript)obj2;
					num = ((num3 == 0 || cCultivationScript == null) ? 5 : 9);
					break;
				}
				case 0:
					num2 = 0;
					goto IL_0431;
				case 20:
					{
						((ScoreLineView)(scoreLineView)).SetScoreLineIcon((string)(obj));
						return;
					}
					IL_043f:
					num5 = num6;
					num = 15;
					break;
					IL_0477:
					obj2 = obj5;
					num4 = num9;
					num = 21;
					break;
					IL_0431:
					num8 = num2;
					num = 6;
					break;
					IL_044d:
					num13 = num12;
					num = 11;
					break;
					IL_04a3:
					obj = obj4;
					scoreLineView = scoreLineView2;
					num = 20;
					break;
					IL_0415:
					obj6 = obj8;
					num = 17;
					break;
					IL_0423:
					obj3 = obj7;
					num = 1;
					break;
				}
			}
		}

		private void ApplyEmptyState()
		{
			_scriptId = 0;
			_unlocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ScoreLineView)(this)).SetScoreLineContentVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ScoreLineView)(this)).NotifyPanelEmpty((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SetScoreLineContentVisible(bool visible)
		{
			((GameObject)(((UnityEngine.Component)(((ScoreLineViewBase)(this)).u_ComLocked)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((ScoreLineViewBase)(this)).u_ComImg_PictureImage)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((ScoreLineViewBase)(this)).u_ComStoryNameTextMeshProUGUI)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((ScoreLineViewBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((UIBase)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		private void NotifyPanelEmpty(bool empty)
		{
			int num = 1;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ScoreLineView)(this)).HasContent = ((((empty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
					if (dormStoryPanel != null)
					{
						break;
					}
					return;
				case 0:
					((DormStoryPanel)(dormStoryPanel)).SetContentEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void ApplyLockedState(CBasic basic)
		{
			int num = 6;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj3 = default;
			ScoreLineView scoreLineView3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			ScoreLineView scoreLineView = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				TextMeshProUGUI textMeshProUGUI3;
				ScoreLineView scoreLineView2;
				object obj2;
				switch (num)
				{
				case 0:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj3);
					if (basic == null)
					{
						scoreLineView3 = this;
						num = 7;
					}
					else
					{
						scoreLineView3 = this;
						num = 3;
					}
					break;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0124;
				case 2:
					textMeshProUGUI3 = textMeshProUGUI2;
					if (((CBasic)(basic)).LockedText <= 0)
					{
						goto IL_010c;
					}
					textMeshProUGUI2 = textMeshProUGUI3;
					num = 4;
					break;
				default:
					((ScoreLineViewBase)(this)).ApplyStateLocked((ScoreLineViewBase.ELocked)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((TMP_Text)(((ScoreLineViewBase)(this)).u_ComStoryNameTextMeshProUGUI)).text = (string)("差分线未解锁");
					textMeshProUGUI3 = ((ScoreLineViewBase)(this)).u_ComTxt_DetailTextMeshProUGUI;
					if (basic != null)
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 2;
						break;
					}
					goto IL_010c;
				case 7:
					scoreLineView2 = scoreLineView3;
					obj2 = null;
					goto IL_014b;
				case 4:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((((CBasic)(basic)).LockedText), (((byte)(0))) != 0);
					goto IL_0124;
				case 3:
					scoreLineView2 = scoreLineView3;
					obj2 = ((CBasic)(basic)).Icon;
					goto IL_014b;
				case 5:
					{
						((ScoreLineView)(scoreLineView)).SetScoreLineIcon((string)(obj));
						return;
					}
					IL_014b:
					obj = obj2;
					scoreLineView = scoreLineView2;
					num = 5;
					break;
					IL_0124:
					obj3 = text;
					textMeshProUGUI4 = textMeshProUGUI;
					num = 0;
					break;
					IL_010c:
					textMeshProUGUI2 = textMeshProUGUI3;
					num = 1;
					break;
				}
			}
		}

		private void SetScoreLineIcon(string icon)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(icon) ? 2 : 0);
					break;
				case 2:
					((Image)(((ScoreLineViewBase)(this)).u_ComImg_PictureImage)).sprite = (Sprite)(null);
					return;
				case 0:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((ScoreLineViewBase)(this)).u_ComImg_PictureImage), (string)(icon), (string)("ScoreLineView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private static CPlotProgress FindScoreLinePlot(cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
				try
				{
					ModuleDorm moduleDorm = default;
					CPlotProgress current = default;
					while (true)
					{
						IL_0079:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_004a;
							case 0:
								if (((ModuleDorm)(moduleDorm)).IpId == ip)
								{
									num = 2;
									continue;
								}
								break;
							case 4:
								if (((ModuleDorm)(moduleDorm)).DormNavigation == (DormNavigation)2)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								return current;
							default:
								current = enumerator.Current;
								moduleDorm = ((CPlotProgress)(current)).ModuleSystem as ModuleDorm;
								if (moduleDorm != null)
								{
									num = 4;
									continue;
								}
								break;
							}
							goto IL_0079;
							continue;
							end_IL_004a:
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
				return null;
			}
			}
		}

		private static CBasic FindFirstScoreLineBasic(cfg.ip_character.IPCharacterEnum ip, List<TagType> plotTags)
		{
			switch (0)
			{
			default:
			{
				CBasic cBasic = null;
				List<CBasic>.Enumerator enumerator = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).DataList.GetEnumerator();
				try
				{
					CBasic current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!ScoreLineView.ContainsAnyTag((List<TagType>)(((CBasic)(current)).TagList), (List<TagType>)(plotTags)))
								{
									break;
								}
								if (cBasic != null)
								{
									num = 0;
									continue;
								}
								goto IL_008c;
							default:
								current = enumerator.Current;
								if (ScoreLineView.ContainsIp((List<cfg.ip_character.IPCharacterEnum>)(((CBasic)(current)).IpIds), (cfg.ip_character.IPCharacterEnum)((int)ip)))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (((CBasic)(current)).StoryID >= ((CBasic)(cBasic)).StoryID)
								{
									break;
								}
								goto IL_008c;
							case 1:
								{
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return cBasic;
								}
								IL_008c:
								cBasic = current;
								break;
							}
							break;
						}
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

		private static bool ContainsIp(List<cfg.ip_character.IPCharacterEnum> ipIds, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = ((ipIds != null) ? 1 : 5);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 < ipIds.Count) ? 0 : 3);
					break;
				case 2:
					num2 += 1;
					goto IL_00a7;
				case 0:
					num = ((ipIds[num2] != ip) ? 2 : 4);
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a7;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00a7:
					num = 6;
					break;
				}
			}
		}

		private static bool ContainsAnyTag(List<TagType> basicTags, List<TagType> plotTags)
		{
			int num = ((basicTags != null && plotTags != null) ? 0 : 4);
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((num3 < basicTags.Count) ? 6 : 8);
					break;
				case 1:
					num = ((num2 >= plotTags.Count) ? 3 : 5);
					break;
				case 6:
					num2 = 0;
					goto IL_0075;
				case 0:
					num3 = 0;
					goto IL_00b1;
				case 3:
					num3 += 1;
					goto IL_00b1;
				case 5:
					num = ((basicTags[num3] != plotTags[num2]) ? 7 : 9);
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0075;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_00b1:
					num = 2;
					break;
					IL_0075:
					num = 1;
					break;
				}
			}
		}

		private void OnClickEnter()
		{
			((ETTask)(((ScoreLineView)(this)).EnterPlotRecapAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<EnterPlotRecapAsync>d__30))]
		private unsafe ETTask EnterPlotRecapAsync()
		{
			<EnterPlotRecapAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__31))]
		private unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__32))]
		private unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
