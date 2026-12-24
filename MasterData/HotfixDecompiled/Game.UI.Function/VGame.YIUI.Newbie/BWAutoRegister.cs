namespace VGame.YIUI.Newbie
{
	[Event(SceneType.Client)]
	public class BWAutoRegister : AAsyncEvent<Evt_BWAutoRegister>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__2_0;

			internal void <ReceiveErrorCallback>b__2_0()
			{
				TraceRt.ViewEnter((76077016));
				UIHelper.ClearMessageBox();
				TraceRt.ViewExit();
				SDKUtil.LogoutGame((((byte)(1))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public BWAutoRegister <>4__this;

			public ZoneSession zoneSession;

			public ZoneLoginReq req;

			internal void <Run>b__0(NET_ERROR_TYPE errorType)
			{
				((BWAutoRegister)(<>4__this)).SendErrorCallback((ZoneSession)(zoneSession), (NET_ERROR_TYPE)((int)errorType), (((ZoneLoginReq)(req)).LoginType));
			}

			internal void <Run>b__1(string retMsg, int retCode)
			{
				((ETTask)(((BWAutoRegister)(<>4__this)).ReceiveErrorCallback((ZoneSession)(zoneSession), (string)(retMsg), (retCode), (ZoneLoginReq)(req)))).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReceiveErrorCallback>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int retCode;

			public ZoneSession zoneSession;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 13;
					object obj3 = default;
					int num5 = default;
					Scene scene2 = default;
					string text2 = default;
					object obj = default;
					System.Action action2 = default;
					CErrorInfo cErrorInfo = default;
					object obj4 = default;
					while (true)
					{
						object obj2;
						int num4;
						Scene scene;
						System.Action action;
						string text4;
						switch (num)
						{
						case 3:
						{
							int num12 = ExprUtility.Multiply((-1691519837), (0));
							int num13 = 0;
							TraceRt.ViewEnter((122774618));
							UIHelper.ShowTips((string)("登录失败，其他问题"), (TipsMode)(num12), (num13));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 2:
							obj2 = obj3;
							num4 = num5;
							scene = scene2;
							action = (<>c.<>9__2_0 = () =>
							{
								TraceRt.ViewEnter((76077016));
								UIHelper.ClearMessageBox();
								TraceRt.ViewExit();
								SDKUtil.LogoutGame((((byte)(1))) != 0);
							});
							break;
						case 0:
						{
							string text = "名字太长" + text2;
							int num2 = 0;
							int num3 = 0;
							TraceRt.ViewEnter((497086495));
							UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 18:
							obj = ((retCode == -300107) ? "支付验证过期，请重新登录" : "你的帐号已经在别处登录!");
							num = 9;
							continue;
						case 22:
							num = ((retCode == -300120) ? 0 : 7);
							continue;
						case 1:
						{
							int num10 = 0;
							int num11 = 0;
							TraceRt.ViewEnter((199993539));
							UIHelper.ShowTips((string)("名字包含违禁词"), (TipsMode)(num10), (num11));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 20:
						{
							string text5 = "名字已存在" + text2;
							int num8 = 0;
							int num9 = 0;
							TraceRt.ViewEnter((96592411));
							UIHelper.ShowTips((string)(text5), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 6:
							NetWorkUtils.ShowErrorMessage((string)(obj3), (num5), (Scene)(scene2), (System.Action)(action2));
							goto end_IL_0006;
						case 14:
							text4 = ((CErrorInfo)(cErrorInfo)).Text;
							goto IL_0547;
						case 17:
							if ((long)((ZoneSession)(zoneSession)).LoginType == 2)
							{
								num = 15;
								continue;
							}
							goto IL_02ae;
						case 8:
							num = ((retCode == -300119) ? 1 : 22);
							continue;
						case 19:
						{
							string text6 = "DbproxyErrZoneRegMax" + text2;
							int num16 = ExprUtility.Multiply((-1691519837), (0));
							int num17 = 0;
							TraceRt.ViewEnter((473646974));
							UIHelper.ShowTips((string)(text6), (TipsMode)(num16), (num17));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 16:
						{
							int num14 = 0;
							int num15 = 0;
							TraceRt.ViewEnter((343283379));
							UIHelper.ShowTips((string)("ZoneErrClientVersion"), (TipsMode)(num14), (num15));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 9:
							text2 = (string)obj;
							((ZoneSession)(zoneSession)).ZoneDisconnect((104));
							((ZoneSession)(zoneSession)).ClearToken = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							obj2 = text2;
							num4 = retCode;
							scene = YIUIComponent.ClientScene;
							action = <>c.<>9__2_0;
							if (action == null)
							{
								action2 = action;
								scene2 = scene;
								num5 = num4;
								obj3 = obj2;
								num = 2;
								continue;
							}
							break;
						case 11:
							if (string.IsNullOrEmpty(text2))
							{
								num = 12;
								continue;
							}
							goto IL_0168;
						case 12:
							text2 = ZString.Concat((string)("高版本号登陆后回低版本，走强更逻辑:"), (retCode));
							goto IL_0168;
						case 5:
							text2 = (string)obj4;
							num = ((retCode != ExprUtility.Add((-1621374004), (1621073895))) ? 4 : 16);
							continue;
						default:
							cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((retCode));
							if (cErrorInfo == null)
							{
								text4 = string.Empty;
								goto IL_0547;
							}
							num = 14;
							continue;
						case 4:
							num = ((retCode == (-300110)) ? 11 : 17);
							continue;
						case 10:
						{
							string text3 = text2;
							int num6 = 0;
							int num7 = 0;
							TraceRt.ViewEnter((410500497));
							UIHelper.ShowTips((string)(text3), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							goto end_IL_0006;
						}
						case 21:
							num = ((retCode == -700002) ? 19 : 3);
							continue;
						case 15:
							if (NetWorkUtils.IsClientTokenError((retCode)))
							{
								num = 18;
								continue;
							}
							goto IL_02ae;
						case 7:
							{
								num = ((retCode != -700003) ? 21 : 20);
								continue;
							}
							IL_02ae:
							num = 8;
							continue;
							IL_0547:
							obj4 = text4;
							num = 5;
							continue;
							IL_0168:
							num = 10;
							continue;
						}
						action2 = action;
						scene2 = scene;
						num5 = num4;
						obj3 = obj2;
						num = 6;
						continue;
						end_IL_0006:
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
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BWAutoRegister <>4__this;

			private <>c__DisplayClass0_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 12, 
						4 => 10, 
						0 => 7, 
						3 => 6, 
						1 => 0, 
						_ => 8, 
					};
					int num6 = default;
					string text = default;
					ETTask<bool> eTTask = default;
					LocalStorageComponent localStorageComponent = default;
					object obj2 = default;
					NetworkResult<ZoneLoginResp> networkResult = default;
					uint num3 = default;
					ETTask<NetworkResult<ZoneLoginResp>> eTTask2 = default;
					Scene scene2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.<>4__this = <>4__this;
							num6 = ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>().ZoneIDCache)))->Value;
							num2 = ((num6 != 0) ? 16 : 5);
							continue;
						case 4:
							text = Define.editorOpenId;
							goto IL_0788;
						case 3:
							obj = null;
							break;
						case 18:
							eTTask = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((0x1C662E00 ^ 476456391)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_00b9;
						case 2:
							localStorageComponent = (LocalStorageComponent)obj2;
							if (localStorageComponent != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_06ac;
						case 15:
							num2 = ((!((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 13 : 21);
							continue;
						case 13:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((171823852));
							UIHelper.ShowTips((string)("注册失败"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 27:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SetZoneId((num6));
							<>8__1.zoneSession = ((Entity)(YIUIComponent.ClientScene)).GetComponent<ZoneSession>();
							num3 = (uint)(1);
							num2 = (Define.directLogin ? 4 : 11);
							continue;
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
						{
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							int num5 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((1186400584), (-1170825593))));
							UIHelper.ShowTips((string)("服务器 Zone ID 为空"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 9:
							text = Math.Abs(text.GetHashCode() % ExprUtility.Multiply((844946979), (919615360))).ToString("D7");
							<>8__1.req = LoginHelper.CreateLoginRequest((ZoneSession)(<>8__1.zoneSession), (num3), (string)(text), (EnumGenderType)(ExprUtility.Multiply((-1691519837), (0))));
							eTTask2 = ((ETTask<NetworkResult<ZoneLoginResp>>)(LoginHelper.Login((ZoneLoginReq)(<>8__1.req), (ZoneSession)(<>8__1.zoneSession), (null), (NetworkErrorHandle)((NetworkErrorHandle)((NET_ERROR_TYPE errorType) =>
							{
								((BWAutoRegister)(<>8__1.<>4__this)).SendErrorCallback((ZoneSession)(<>8__1.zoneSession), (NET_ERROR_TYPE)((int)errorType), (((ZoneLoginReq)(<>8__1.req)).LoginType));
							})), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								((ETTask)(((BWAutoRegister)(<>8__1.<>4__this)).ReceiveErrorCallback((ZoneSession)(<>8__1.zoneSession), (string)(retMsg), (retCode), (ZoneLoginReq)(<>8__1.req)))).Coroutine();
							})), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0624;
						case 24:
							networkResult = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask2)).GetResult();
							if (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 15;
								continue;
							}
							goto end_IL_0030;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04ef;
						case 23:
							((ETTask<bool>)(eTTask)).GetResult();
							eTTask = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3017)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0152;
						case 19:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							text = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
							goto IL_0788;
						case 1:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0030;
						case 22:
							obj = ((Entity)(scene2)).LocalStorageComp();
							break;
						case 12:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 25:
							((LocalStorageComponent)(localStorageComponent)).SetLongGlobalPref((string)("GID"), ((long)((PlayerComponent)(((Entity)(<>8__1.zoneSession)).PlayerComp())).GID), (string)("GID"));
							goto IL_06ac;
						case 7:
							eTTask2 = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0624;
						case 17:
							((ETTask<bool>)(eTTask)).GetResult();
							eTTask = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3018)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_04ef;
						case 26:
							((ETTask<bool>)(eTTask)).GetResult();
							eTTask = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3016)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_00dd;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0152;
						case 20:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 28:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
						{
							Scene scene = SceneUtil.FirstClientScene();
							if (scene == null)
							{
								scene2 = scene;
								num2 = 3;
							}
							else
							{
								scene2 = scene;
								num2 = 22;
							}
							continue;
						}
						case 0:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b9;
							}
							IL_00dd:
							num2 = 23;
							continue;
							IL_0788:
							num2 = 9;
							continue;
							IL_0152:
							num2 = 17;
							continue;
							IL_04ef:
							num2 = 1;
							continue;
							IL_06ac:
							num2 = 18;
							continue;
							IL_0624:
							num2 = 24;
							continue;
							IL_00b9:
							num2 = 26;
							continue;
						}
						obj2 = obj;
						num2 = 2;
						continue;
						end_IL_0030:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_BWAutoRegister evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SendErrorCallback(ZoneSession zoneSession, NET_ERROR_TYPE errorType, int loginType)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					NetWorkUtils.ShowErrorMessage((string)("登录请求超时，请重新登陆"), ((int)errorType), (Scene)(YIUIComponent.ClientScene), (System.Action)(null));
					return;
				case 2:
					if (loginType == 2)
					{
						return;
					}
					goto IL_009f;
				default:
					Log.Error((string)(ZString.Concat((string)("Send Error:"), (string)(errorType.ToString()))));
					num = ((errorType != (NET_ERROR_TYPE)3) ? 1 : 3);
					break;
				case 1:
					if (errorType == (NET_ERROR_TYPE)(4))
					{
						num = 2;
						break;
					}
					goto IL_009f;
				case 0:
					{
						NetWorkUtils.ShowErrorMessage((string)("网络连接断开"), ((int)errorType), (Scene)(YIUIComponent.ClientScene), (System.Action)(null));
						TraceRt.ViewEnter((293314224));
						UIHelper.ClearMessageBox();
						TraceRt.ViewExit();
						return;
					}
					IL_009f:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ReceiveErrorCallback>d__2))]
		private unsafe ETTask ReceiveErrorCallback(ZoneSession zoneSession, string retMsg, int retCode, ZoneLoginReq req)
		{
			<ReceiveErrorCallback>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.zoneSession = zoneSession;
			obj.retCode = retCode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
