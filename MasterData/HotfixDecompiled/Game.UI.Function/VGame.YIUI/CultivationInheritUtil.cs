namespace VGame.YIUI
{
	public class CultivationInheritUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GiveUpInherit>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public System.Action giveUpAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 13 : 11);
					PlayerComponent playerComponent = default;
					System.Action action2 = default;
					Scene scene = default;
					ETTask<bool> eTTask = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 7:
							ReflectionCardInheritService.CompleteInherit((((PlayerComponent)(playerComponent)).GID), (string)("进入继承页面前直接放弃"));
							goto IL_022c;
						case 10:
							action2();
							break;
						case 6:
							obj = ((Entity)(scene)).PlayerComp();
							goto IL_0254;
						case 0:
							break;
						case 8:
							obj = null;
							goto IL_0254;
						case 3:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 5 : 2);
							continue;
						case 9:
							playerComponent = (PlayerComponent)obj2;
							num2 = ((playerComponent != null) ? 7 : 4);
							continue;
						default:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.Instance)).CultivationComp())).NetworkComp())).RequestCultivateSaveChessCard((List<CultivateInheritResultData>)(null), (ECultivateGiveUpSaveChessType)(1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01e3;
						case 5:
							Log.Error((string)("网络错误"));
							break;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							System.Action action = giveUpAction;
							if (action == null)
							{
								action2 = action;
								num2 = 0;
							}
							else
							{
								action2 = action;
								num2 = 10;
							}
							continue;
						}
						case 4:
							Log.Error((string)("[CultivationInherit][Complete] 进入页面前放弃成功，但PlayerComponent为空，无法收束暂存"));
							goto IL_022c;
						case 2:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 8;
							}
							else
							{
								scene = clientScene;
								num2 = 6;
							}
							continue;
						}
						case 11:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e3;
							}
							IL_022c:
							num2 = 1;
							continue;
							IL_01e3:
							num2 = 3;
							continue;
							IL_0254:
							obj2 = obj;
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
		private struct <InheritProcess>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public System.Action giveUpCallback;

			public Action<CultivationInheritSourceData> callback;

			private CultivationInheritSourceData <inheritData>5__2;

			private bool <isUnlock>5__3;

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
					int num2 = ((num == 0) ? 12 : 8);
					object obj2 = default;
					int num4 = default;
					ETTask eTTask = default;
					object obj3 = default;
					int num5 = default;
					object obj5 = default;
					int num9 = default;
					int? num8 = default;
					Action<CultivationInheritSourceData> action = default;
					List<CultivationInheritChessData> list = default;
					CultivationInheritSourceData cultivationInheritSourceData = default;
					while (true)
					{
						object obj4;
						int num6;
						int? num7;
						switch (num2)
						{
						case 0:
							if (<inheritData>5__2.ChessList.Count > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_00d6;
						case 10:
							flag = (byte)(0) != 0;
							break;
						case 15:
							obj4 = obj2;
							num6 = num4;
							num7 = null;
							goto IL_0360;
						default:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							<inheritData>5__2 = ((CultivationComponent)(cultivationComponent)).GetCultivationInheritSource();
							FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
							<isUnlock>5__3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(28));
							num2 = ((<inheritData>5__2 != null) ? 13 : 10);
							continue;
						}
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ca;
						case 17:
							obj4 = obj3;
							num6 = num5;
							num7 = null;
							goto IL_0360;
						case 5:
							eTTask = ((ETTask)(CultivationInheritUtil.GiveUpInherit((System.Action)(giveUpCallback)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00ca;
						case 6:
							Log.Info((string)(ZString.Format((string)(obj5), (((byte)num9)) != 0, (num8), ((<isUnlock>5__3 ? ((byte)1) : ((byte)0))) != 0)));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 14:
						{
							Action<CultivationInheritSourceData> action2 = callback;
							if (action2 == null)
							{
								action = action2;
								num2 = 4;
							}
							else
							{
								action = action2;
								num2 = 2;
							}
							continue;
						}
						case 7:
							if (!<isUnlock>5__3)
							{
								goto IL_00d6;
							}
							num2 = 14;
							continue;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							obj4 = obj3;
							num6 = num5;
							num7 = list.Count;
							goto IL_0360;
						case 13:
							if (<inheritData>5__2.ChessList != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d6;
						case 2:
							action(<inheritData>5__2);
							goto case 4;
						case 4:
							num2 = 3;
							continue;
						case 16:
						{
							((ETTask)(eTTask)).GetResult();
							bool flag2 = <inheritData>5__2.ChessList != null;
							CultivationInheritSourceData cultivationInheritSourceData2 = <inheritData>5__2;
							if (cultivationInheritSourceData2 == null)
							{
								cultivationInheritSourceData = cultivationInheritSourceData2;
								num4 = (flag2 ? 1 : 0);
								obj2 = "[CultivationInherit][GiveUp] hasChessList:{0}, chessCount:{1}, systemUnlock:{2}";
								num2 = 15;
							}
							else
							{
								cultivationInheritSourceData = cultivationInheritSourceData2;
								num4 = (flag2 ? 1 : 0);
								obj2 = "[CultivationInherit][GiveUp] hasChessList:{0}, chessCount:{1}, systemUnlock:{2}";
								num2 = 11;
							}
							continue;
						}
						case 11:
						{
							object obj = obj2;
							int num3 = num4;
							List<CultivationInheritChessData> chessList = cultivationInheritSourceData.ChessList;
							if (chessList == null)
							{
								list = chessList;
								num5 = num3;
								obj3 = obj;
								num2 = 17;
							}
							else
							{
								list = chessList;
								num5 = num3;
								obj3 = obj;
								num2 = 1;
							}
							continue;
						}
						case 3:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00ca:
							num2 = 16;
							continue;
							IL_00d6:
							num2 = 5;
							continue;
							IL_0360:
							num8 = num7;
							num9 = num6;
							obj5 = obj4;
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
					<>1__state = -2;
					<inheritData>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<inheritData>5__2 = null;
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

		private static BoolPrefs _cultivationInheritNotified = new BoolPrefs("CultivationInheritNotified", null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

		public static void RefreshCultivationInheritRedDot()
		{
			int num = 2;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 0:
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 1:
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0096;
				case 3:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_0096:
					num3 = num6;
					num2 = num4;
					num = 3;
					continue;
				}
				CultivationInheritSourceData cultivationInheritSourceData = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetCultivationInheritSource();
				int num7 = 10;
				if (cultivationInheritSourceData != null)
				{
					num5 = num7;
					num = 0;
				}
				else
				{
					num5 = num7;
					num = 1;
				}
			}
		}

		public unsafe static bool RaiseInheritNotificationInSettle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					((BoolPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cultivationInheritNotified)))->Value = (((byte)(0))) != 0;
					num = ((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetCultivationInheritSource() != null) ? 4 : 2);
					break;
				case 1:
					((BoolPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cultivationInheritNotified)))->Value = (((byte)(1))) != 0;
					return (byte)(0) != 0;
				default:
					num = (((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NewbieGuideComponent>())).IsGuideCompleted((2200001)) ? 3 : 1);
					break;
				case 4:
					((DelayedNotificationComponent)(((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp())).Register((IDelayedNotificationData)(new DelayedCultivationInheritNotificationData()));
					((BoolPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cultivationInheritNotified)))->Value = (((byte)(1))) != 0;
					return (byte)(1) != 0;
				}
			}
		}

		public static bool RaiseInheritNotificationInLobby()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return CultivationInheritUtil.RaiseInheritNotificationInSettle();
				}
				CultivationInheritUtil.RefreshCultivationInheritRedDot();
				num = ((bool)(_cultivationInheritNotified) ? 1 : 0);
			}
		}

		[AsyncStateMachine(typeof(<InheritProcess>d__4))]
		public unsafe static ETTask<bool> InheritProcess(Action<CultivationInheritSourceData> callback, System.Action giveUpCallback)
		{
			<InheritProcess>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.callback = callback;
			obj.giveUpCallback = giveUpCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GiveUpInherit>d__5))]
		public unsafe static ETTask GiveUpInherit(System.Action giveUpAction = null)
		{
			<GiveUpInherit>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.giveUpAction = giveUpAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
