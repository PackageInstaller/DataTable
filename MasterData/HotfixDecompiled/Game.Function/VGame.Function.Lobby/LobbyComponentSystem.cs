namespace VGame.Function.Lobby
{
	[FriendOf(typeof(LobbyComponent))]
	[FriendOf(typeof(LobbyComponent))]
	public static class LobbyComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Lobby_LobbyComponent_ResetSystem : ResetSystem<LobbyComponent>
		{
			protected override void Reset(LobbyComponent self)
			{
				LobbyComponentSystem.Reset((LobbyComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ZoneCultivateLastUsedCharacterInfoMsg, int> <>9__15_0;

			internal int <RequestLastUsedCharacter>b__15_0(ZoneCultivateLastUsedCharacterInfoMsg x)
			{
				return ((ZoneCultivateLastUsedCharacterInfoMsg)(x)).IpId;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReportPlayed>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CMainActivityPerformance perform;

			public LobbyComponent self;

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
					int num2 = ((num == 0) ? 4 : 6);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask<bool>)(LobbyComponentSystem.SendReportPlayed((LobbyComponent)(self), (((CMainActivityPerformance)(perform)).ActID), (((CMainActivityPerformance)(perform)).BitSet), (((CMainActivityPerformance)(perform)).ID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_019f;
						default:
							if (perform != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00a5;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019f;
						case 2:
							if (((CMainActivityPerformance)(perform)).ActID > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 0;
								continue;
							}
							goto IL_00a5;
						case 5:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_019f:
							num2 = 5;
							continue;
							IL_00a5:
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
		private struct <RequestActivityPerformVideoKey>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CMainActivityPerformance perform;

			public LobbyComponent self;

			private Scene <scene>5__2;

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
					int num2 = ((num != 0) ? 11 : 5);
					ZoneActRunCmdResp zoneActRunCmdResp = default;
					ZoneActRunCmdOutput zoneActRunCmdOutput = default;
					VideoManager videoManager3 = default;
					VideoManager videoManager4 = default;
					ETTask<NetworkResult<ZoneActRunCmdResp>> eTTask = default;
					NetworkResult<ZoneActRunCmdResp> networkResult = default;
					ZoneAct6Output zoneAct6Output2 = default;
					VideoManager videoManager = default;
					object obj = default;
					while (true)
					{
						VideoManager videoManager5;
						object obj2;
						switch (num2)
						{
						case 13:
							flag = (byte)(0) != 0;
							break;
						case 15:
						{
							VideoManager videoManager6 = VideoManager.Instance;
							ZoneActRunCmdOutput zoneActRunCmdOutput2 = ((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput;
							if (zoneActRunCmdOutput2 == null)
							{
								zoneActRunCmdOutput = zoneActRunCmdOutput2;
								videoManager3 = videoManager6;
								num2 = 8;
							}
							else
							{
								zoneActRunCmdOutput = zoneActRunCmdOutput2;
								videoManager3 = videoManager6;
								num2 = 9;
							}
							continue;
						}
						case 4:
							if (((CMainActivityPerformance)(perform)).ActID <= ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_0123;
							}
							num2 = 17;
							continue;
						case 14:
							videoManager5 = videoManager4;
							obj2 = null;
							goto IL_049c;
						case 8:
							videoManager5 = videoManager3;
							obj2 = null;
							goto IL_049c;
						case 10:
							if (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode != 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_0084;
						case 17:
						{
							<scene>5__2 = ((Entity)(self)).ClientScene();
							ZoneActRunCmdReq zoneActRunCmdReq = new ZoneActRunCmdReq();
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).ActId = (((CMainActivityPerformance)(perform)).ActID);
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdId = (2);
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput = (ZoneActRunCmdInput)(new ZoneActRunCmdInput());
							((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput)).Act6Input = (ZoneAct6Input)(new ZoneAct6Input());
							((ZoneAct6Input)(((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput)).Act6Input)).SheetIndexId = (((CMainActivityPerformance)(perform)).ID);
							eTTask = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActRunCmdResp>(((uint)51470340), (IMsg)(zoneActRunCmdReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_014f;
						}
						case 12:
							networkResult = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 7;
								continue;
							}
							goto IL_02d4;
						default:
							if (perform != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0123;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneActRunCmdResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 2:
							Log.LogError((string)("[Act][ActivityPerform] 申请视频密钥接收失败 actId={0}, performId={1}"), (((CMainActivityPerformance)(perform)).ActID), (((CMainActivityPerformance)(perform)).ID));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 3:
							zoneActRunCmdResp = ((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->Data;
							if (((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0084;
						case 6:
							videoManager5 = videoManager4;
							obj2 = ((ZoneAct6Output)(zoneAct6Output2)).VideoKeyInfo;
							goto IL_049c;
						case 7:
							if (((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_02d4;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActRunCmdResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							VideoManager videoManager2 = videoManager3;
							ZoneAct6Output zoneAct6Output = ((ZoneActRunCmdOutput)(zoneActRunCmdOutput)).Act6Output;
							if (zoneAct6Output == null)
							{
								zoneAct6Output2 = zoneAct6Output;
								videoManager4 = videoManager2;
								num2 = 14;
							}
							else
							{
								zoneAct6Output2 = zoneAct6Output;
								videoManager4 = videoManager2;
								num2 = 6;
							}
							continue;
						}
						case 16:
							Log.LogWarning((string)("[Act][ActivityPerform] 申请视频密钥失败 actId={0}, performId={1}, retCode: {2}"), (((CMainActivityPerformance)(perform)).ActID), (((CMainActivityPerformance)(perform)).ID), (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						case 0:
							{
								((VideoManager)(videoManager)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(obj), (string)("EAct6CmdQueryStoryVideoKey"));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0084:
							num2 = 15;
							continue;
							IL_049c:
							obj = obj2;
							videoManager = videoManager5;
							num2 = 0;
							continue;
							IL_0123:
							num2 = 13;
							continue;
							IL_02d4:
							num2 = 2;
							continue;
							IL_014f:
							num2 = 12;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <RequestBanners>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LobbyComponent self;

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
					int num2 = ((num != 0) ? 10 : 5);
					ZoneGetBasicBannerResp zoneGetBasicBannerResp = default;
					NetworkResult<ZoneGetBasicBannerResp> networkResult = default;
					RetInfo retInfo = default;
					ETTask<NetworkResult<ZoneGetBasicBannerResp>> eTTask = default;
					int num5 = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 9:
						{
							zoneGetBasicBannerResp = ((NetworkResult<ZoneGetBasicBannerResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo2 = ((ZoneGetBasicBannerResp)(zoneGetBasicBannerResp)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 0;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 7;
							}
							continue;
						}
						default:
						{
							ZoneGetBasicBannerReq zoneGetBasicBannerReq = new ZoneGetBasicBannerReq();
							((ZoneGetBasicBannerReq)(zoneGetBasicBannerReq)).BannerType = (ExprUtility.Xor((-2097817526), (-2097817525)));
							eTTask = ((ETTask<NetworkResult<ZoneGetBasicBannerResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneGetBasicBannerResp>(((uint)51384345), (IMsg)(zoneGetBasicBannerReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGetBasicBannerResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_016b;
						}
						case 1:
							if (((NetworkResult<ZoneGetBasicBannerResp>*)((nint)(&networkResult)))->Data == null)
							{
								goto IL_01af;
							}
							num2 = 9;
							continue;
						case 8:
							num5 = num4;
							num2 = ((num5 == 0) ? 6 : 2);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneGetBasicBannerResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneGetBasicBannerResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 1;
								continue;
							}
							goto IL_01af;
						case 11:
							Log.LogError((string)("[Banner] 拉取主界面 banner 配置失败"));
							flag = (byte)(0) != 0;
							break;
						case 2:
							Log.LogWarning((string)("[Banner] 拉取主界面 banner 返回失败，retCode：{0}"), (num5));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
							num3 = ((RetInfo)(retInfo)).RetCode;
							goto IL_02b1;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneGetBasicBannerResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGetBasicBannerResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							num3 = 0;
							goto IL_02b1;
						case 6:
							{
								self.BannerRequested = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								self.Banners.Clear();
								self.Banners.AddRange(((ZoneGetBasicBannerResp)(zoneGetBasicBannerResp)).BannerList);
								((LobbyComponent)(self)).RefreshVisibleBanners();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_02b1:
							num4 = num3;
							num2 = 8;
							continue;
							IL_016b:
							num2 = 4;
							continue;
							IL_01af:
							num2 = 11;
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
		private struct <RequestLastUsedCharacter>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LobbyComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 7 : 8);
					ZoneCultivateLastUsedCharacterResp zoneCultivateLastUsedCharacterResp = default;
					Func<ZoneCultivateLastUsedCharacterInfoMsg, int> func = default;
					RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg> repeatedField = default;
					LobbyComponent lobbyComponent = default;
					ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>> eTTask = default;
					NetworkResult<ZoneCultivateLastUsedCharacterResp> networkResult = default;
					while (true)
					{
						LobbyComponent lobbyComponent2;
						RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg> repeatedField2;
						Func<ZoneCultivateLastUsedCharacterInfoMsg, int> func2;
						switch (num2)
						{
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							lobbyComponent2 = self;
							repeatedField2 = ((ZoneCultivateLastUsedCharacterResp)(zoneCultivateLastUsedCharacterResp)).LastUsedCharacterList;
							func2 = <>c.<>9__15_0;
							if (func2 == null)
							{
								func = func2;
								repeatedField = repeatedField2;
								lobbyComponent = lobbyComponent2;
								num2 = 5;
								continue;
							}
							goto IL_02a7;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							lobbyComponent2 = lobbyComponent;
							repeatedField2 = repeatedField;
							func2 = (<>c.<>9__15_0 = (ZoneCultivateLastUsedCharacterInfoMsg x) => ((ZoneCultivateLastUsedCharacterInfoMsg)(x)).IpId);
							goto IL_02a7;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027d;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Lobby"), (ZoneClientCmd)(1070925392 ^ 0x3CC52627));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateLastUsedCharacterReq zoneCultivateLastUsedCharacterReq = new ZoneCultivateLastUsedCharacterReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateLastUsedCharacterResp>(((uint)(1070925392 ^ 0x3CC52627)), (IMsg)(zoneCultivateLastUsedCharacterReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_027d;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateLastUsedCharacterResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateLastUsedCharacterResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 1);
							continue;
						case 1:
							zoneCultivateLastUsedCharacterResp = ((NetworkResult<ZoneCultivateLastUsedCharacterResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCultivateLastUsedCharacterResp == null) ? 4 : 6);
							continue;
						case 9:
							{
								lobbyComponent.LastUsedCharacters = ServerDataConverter.ToList((IEnumerable<ZoneCultivateLastUsedCharacterInfoMsg>)(repeatedField), (Func<ZoneCultivateLastUsedCharacterInfoMsg, int>)(func));
								flag = (byte)(1) != 0;
								break;
							}
							IL_027d:
							num2 = 2;
							continue;
							IL_02a7:
							func = func2;
							repeatedField = repeatedField2;
							lobbyComponent = lobbyComponent2;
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
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestPlayedIps>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public LobbyComponent self;

			private Scene <scene>5__2;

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
					int num2 = ((num != 0) ? 1 : 12);
					ZoneActGetInfoResp zoneActGetInfoResp = default;
					ZoneAct6Detail zoneAct6Detail2 = default;
					NetworkResult<ZoneActGetInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneActGetInfoResp>> eTTask = default;
					ByteString byteString = default;
					object obj2 = default;
					int num4 = default;
					Dictionary<int, BitArray> dictionary3 = default;
					ZoneActClientDetailInfo zoneActClientDetailInfo = default;
					Dictionary<int, BitArray> dictionary = default;
					int key = default;
					BitArray value = default;
					while (true)
					{
						object obj;
						Dictionary<int, BitArray> dictionary2;
						int num3;
						BitArray bitArray;
						switch (num2)
						{
						case 16:
							Log.LogWarning((string)("[Act][ActivityPerform] 活动详情失败 actId={0}, retCode: {1}"), (actId), (((RetInfo)(((ZoneActGetInfoResp)(zoneActGetInfoResp)).RetInfo)).RetCode));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (((RetInfo)(((ZoneActGetInfoResp)(zoneActGetInfoResp)).RetInfo)).RetCode), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						case 6:
							obj = ((ZoneAct6Detail)(zoneAct6Detail2)).StoryBitFlag;
							goto IL_041f;
						case 17:
							networkResult = ((ETTask<NetworkResult<ZoneActGetInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 8;
								continue;
							}
							goto IL_02ab;
						case 13:
						{
							byteString = (ByteString)obj2;
							Dictionary<int, BitArray> activityPerformanceFlags = self.ActivityPerformanceFlags;
							int num5 = actId;
							if (!(ByteString)(byteString) != (ByteString)(null))
							{
								num4 = num5;
								dictionary3 = activityPerformanceFlags;
								num2 = 2;
							}
							else
							{
								num4 = num5;
								dictionary3 = activityPerformanceFlags;
								num2 = 11;
							}
							continue;
						}
						case 11:
							dictionary2 = dictionary3;
							num3 = num4;
							bitArray = new BitArray(((ByteString)(byteString)).ToByteArray());
							goto IL_044d;
						case 18:
							zoneActGetInfoResp = ((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->Data;
							if (((ZoneActGetInfoResp)(zoneActGetInfoResp)).RetInfo != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0230;
						default:
							num2 = ((actId <= 0) ? 0 : 10);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActGetInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							Log.LogError((string)("[Act][ActivityPerform] 活动详情接收失败 actId={0}"), (actId));
							flag = (byte)(0) != 0;
							break;
						case 12:
							eTTask = (ETTask<NetworkResult<ZoneActGetInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 14:
						{
							ZoneActClientDetailInfo zoneActClientDetailInfo2 = ((ZoneActGetInfoResp)(zoneActGetInfoResp)).DetailInfo;
							if (zoneActClientDetailInfo2 == null)
							{
								zoneActClientDetailInfo = zoneActClientDetailInfo2;
								num2 = 19;
							}
							else
							{
								zoneActClientDetailInfo = zoneActClientDetailInfo2;
								num2 = 15;
							}
							continue;
						}
						case 9:
							if (((RetInfo)(((ZoneActGetInfoResp)(zoneActGetInfoResp)).RetInfo)).RetCode != 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_0230;
						case 5:
							obj = null;
							goto IL_041f;
						case 19:
							obj = null;
							goto IL_041f;
						case 8:
							if (((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_02ab;
						case 2:
							dictionary2 = dictionary3;
							num3 = num4;
							bitArray = new BitArray(0);
							goto IL_044d;
						case 10:
						{
							<scene>5__2 = ((Entity)(self)).ClientScene();
							ZoneActGetInfoReq zoneActGetInfoReq = new ZoneActGetInfoReq();
							((ZoneActGetInfoReq)(zoneActGetInfoReq)).ActId = (actId);
							eTTask = ((ETTask<NetworkResult<ZoneActGetInfoResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActGetInfoResp>(((uint)(0x66C41F15 ^ 1708490519)), (IMsg)(zoneActGetInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActGetInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0151;
						}
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 15:
						{
							ZoneAct6Detail zoneAct6Detail = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act6Detail;
							if (zoneAct6Detail == null)
							{
								zoneAct6Detail2 = zoneAct6Detail;
								num2 = 5;
							}
							else
							{
								zoneAct6Detail2 = zoneAct6Detail;
								num2 = 6;
							}
							continue;
						}
						case 4:
							{
								dictionary[key] = value;
								flag = (byte)(1) != 0;
								break;
							}
							IL_02ab:
							num2 = 3;
							continue;
							IL_0230:
							num2 = 14;
							continue;
							IL_044d:
							value = bitArray;
							key = num3;
							dictionary = dictionary2;
							num2 = 4;
							continue;
							IL_041f:
							obj2 = obj;
							num2 = 13;
							continue;
							IL_0151:
							num2 = 17;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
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
		private struct <SendReportPlayed>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LobbyComponent self;

			public int actId;

			public int storyBitNum;

			public int performId;

			private Scene <scene>5__2;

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
					int num2 = ((num != 0) ? 8 : 7);
					ZoneActRunCmdResp zoneActRunCmdResp = default;
					NetworkResult<ZoneActRunCmdResp> networkResult = default;
					ETTask<NetworkResult<ZoneActRunCmdResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.LogWarning((string)("[Act][ActivityPerform] 上报已播失败 actId={0}, performId={1}, bitNum={2}, retCode: {3}"), (actId), (performId), (storyBitNum), (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						case 9:
							if (((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0288;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneActRunCmdResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0294;
						case 6:
							zoneActRunCmdResp = ((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->Data;
							if (((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0088;
						default:
						{
							<scene>5__2 = ((Entity)(self)).ClientScene();
							ZoneActRunCmdReq zoneActRunCmdReq = new ZoneActRunCmdReq();
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).ActId = (actId);
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdId = (ExprUtility.Xor((-2097817526), (-2097817525)));
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput = (ZoneActRunCmdInput)(new ZoneActRunCmdInput());
							((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput)).Act6Input = (ZoneAct6Input)(new ZoneAct6Input());
							((ZoneAct6Input)(((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput)).Act6Input)).StoryBitNum = (storyBitNum);
							eTTask = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActRunCmdResp>(((uint)51470340), (IMsg)(zoneActRunCmdReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0294;
						}
						case 3:
							Log.LogError((string)("[Act][ActivityPerform] 上报已播接收失败 actId={0}, performId={1}, bitNum={2}"), (actId), (performId), (storyBitNum));
							flag = (byte)(0) != 0;
							break;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 9;
								continue;
							}
							goto IL_0288;
						case 2:
							if (((RetInfo)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo)).RetCode != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0088;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActRunCmdResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0294:
							num2 = 5;
							continue;
							IL_0288:
							num2 = 3;
							continue;
							IL_0088:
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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

		[AsyncStateMachine(typeof(<RequestBanners>d__0))]
		public unsafe static ETTask<bool> RequestBanners(this LobbyComponent self)
		{
			<RequestBanners>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<RequestBanners>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void RefreshVisibleBanners(this LobbyComponent self)
		{
			int num = 5;
			int num3 = default;
			CBannerConfig cBannerConfig = default;
			long num2 = default;
			int dayOfWeek = default;
			while (true)
			{
				switch (num)
				{
				default:
					self.VisibleBanners.Clear();
					if (!LobbyComponentSystem.IsBannerUnlocked((LobbyComponent)(self)))
					{
						return;
					}
					num = 1;
					break;
				case 4:
					num3 += 1;
					goto IL_0076;
				case 3:
					num = ((num3 >= self.Banners.Count) ? 2 : 6);
					break;
				case 6:
					cBannerConfig = self.Banners[num3];
					if (LobbyComponentSystem.IsBannerVisible((CBannerConfig)(cBannerConfig), (num2), (dayOfWeek)))
					{
						num = 0;
						break;
					}
					goto IL_007f;
				case 0:
					self.VisibleBanners.Add(cBannerConfig);
					goto IL_007f;
				case 1:
					num2 = TimeHelper.ServerNow();
					dayOfWeek = (int)DateTime.Now.DayOfWeek;
					num3 = 0;
					goto IL_0076;
				case 2:
					{
						self.VisibleBanners.Sort(CompareBannerPriority);
						return;
					}
					IL_007f:
					num = 4;
					break;
					IL_0076:
					num = 3;
					break;
				}
			}
		}

		public static int GetBannerMaxShowCount()
		{
			int num = 0;
			Tables tables = default;
			cfg.banner.TbBannerCONST tbBannerCONST = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Tables)(tables)).TbBannerCONST;
					goto IL_00bf;
				case 5:
					return 1;
				case 1:
				{
					int num2 = ((cfg.banner.TbBannerCONST)(tbBannerCONST)).MaxShowCount;
					if (num2 <= 0)
					{
						num = 5;
						continue;
					}
					return num2;
				}
				case 4:
					obj2 = null;
					goto IL_00bf;
				case 3:
					tbBannerCONST = (cfg.banner.TbBannerCONST)obj;
					num = ((tbBannerCONST == null) ? 6 : 1);
					continue;
				case 6:
					{
						return 1;
					}
					IL_00bf:
					obj = obj2;
					num = 3;
					continue;
				}
				Tables tables2 = CfgManager.tables;
				if (tables2 == null)
				{
					tables = tables2;
					num = 4;
				}
				else
				{
					tables = tables2;
					num = 2;
				}
			}
		}

		private static bool IsBannerUnlocked(LobbyComponent self)
		{
			int num = 1;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 0 : 5);
					continue;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(33));
				case 2:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0096;
				case 4:
					obj = null;
					goto IL_0096;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0096:
					obj2 = obj;
					num = 3;
					continue;
				}
				Scene scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 4;
				}
				else
				{
					scene = scene2;
					num = 2;
				}
			}
		}

		private static bool IsBannerVisible(CBannerConfig cfg, long nowMs, int wday)
		{
			int num;
			if (cfg != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 6;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (((CBannerConfig)(cfg)).EndTime > 0)
					{
						num = 7;
						continue;
					}
					goto IL_0043;
				case 7:
					if (nowMs > ExprUtility.Multiply((((CBannerConfig)(cfg)).EndTime), (ExprUtility.Multiply((654786763), (-1431824712)))))
					{
						num = 5;
						continue;
					}
					goto IL_0043;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (nowMs < ((CBannerConfig)(cfg)).BeginTime * (1000))
					{
						num = 1;
						continue;
					}
					goto IL_0080;
				case 4:
					if (((CBannerConfig)(cfg)).BeginTime > 0)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				case 8:
					{
						return LobbyComponentSystem.IsWdayMatch((IList<int>)(((CBannerConfig)(cfg)).OptWday), (wday));
					}
					IL_0043:
					num = 8;
					continue;
					IL_0080:
					num = 0;
					continue;
				}
				if (((CBannerConfig)(cfg)).IsOpen != 0)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_0060;
		}

		private static bool IsWdayMatch(IList<int> wdays, int wday)
		{
			int num;
			if (wdays != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return wdays.Contains(wday);
				}
				if (wdays.Count != 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_001c;
		}

		private static int CompareBannerPriority(CBannerConfig a, CBannerConfig b)
		{
			return ((CBannerConfig)(b)).Priority.CompareTo(((CBannerConfig)(a)).Priority);
		}

		[EntitySystem]
		private static void Reset(this LobbyComponent self)
		{
			LobbyComponentSystem.ReleaseFirstDisplay((LobbyComponent)(self));
			self.ActivityPerformanceFlags.Clear();
			self.Banners.Clear();
			self.VisibleBanners.Clear();
			self.BannerRequested = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool IsActivityPerformancePlayed(this LobbyComponent self, CMainActivityPerformance perform)
		{
			int num = 3;
			BitArray value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return value[num2];
				case 1:
					num2 = ((CMainActivityPerformance)(perform)).BitSet;
					num = ((num2 >= value.Length) ? 4 : 2);
					break;
				default:
					num = ((!self.ActivityPerformanceFlags.TryGetValue(((CMainActivityPerformance)(perform)).ActID, out value) || value == null) ? 0 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static bool TryCreateFirstDisplayWaiter(this LobbyComponent self, List<SystemStoryItem> storyList, bool skipLobbyStory, out ETTask task)
		{
			int num = 1;
			int num2 = default;
			SystemStoryItem current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
					num = (LobbyComponentSystem.IsLogicStoryRunning((LobbyComponent)(self), (num2)) ? 3 : 0);
					break;
				default:
					task = null;
					if (self.FirstDisplayTask != null)
					{
						num = 2;
						break;
					}
					goto IL_00b1;
				case 2:
					Log.LogError((string)("[Lobby][FirstDisplay] 上一次大厅首屏等待未开闸即再次进入大厅，上一轮进大厅流程存在异常"));
					LobbyComponentSystem.ReleaseFirstDisplay((LobbyComponent)(self));
					goto IL_00b1;
				case 3:
					Log.LogInfo((string)("[Lobby][FirstDisplay] 大厅剧情 {0} 已在播放，无需等待首屏"), (num2));
					return (byte)(0) != 0;
				case 0:
					{
						List<SystemStoryItem>.Enumerator enumerator = storyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0136:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (SystemStoryNotificationData.IsDispatchedBeforeLobbyEnter((SystemStoryItem)(current)))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00d6;
									case 1:
										LobbyComponentSystem.AddFirstDisplayLogic((LobbyComponent)(self), (((SystemStoryItem)(current)).LogicId));
										break;
									}
									goto IL_0136;
									continue;
									end_IL_00d6:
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
						if (!skipLobbyStory)
						{
							num = 3;
							goto IL_0170;
						}
						goto IL_01ad;
					}
					IL_01ad:
					num = 4;
					goto IL_0170;
					IL_0170:
					while (true)
					{
						switch (num)
						{
						case 4:
							if (((HashSet<int>)(self.FirstDisplayStoryIDs)).Count == 0)
							{
								if (!skipLobbyStory)
								{
									num = 0;
									continue;
								}
								goto IL_01d4;
							}
							num = 1;
							continue;
						case 0:
							Log.LogError((string)("[Lobby][FirstDisplay] 大厅首屏无候选剧情，大厅剧情 {0} 配置缺失"), (num2));
							goto IL_01d4;
						case 2:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 1:
							{
								task = ETTask.Create((((byte)(0))) != 0);
								self.FirstDisplayTask = task;
								return (byte)(1) != 0;
							}
							IL_01d4:
							num = 2;
							continue;
						}
						break;
					}
					LobbyComponentSystem.AddFirstDisplayLogic((LobbyComponent)(self), (num2));
					goto IL_01ad;
					IL_00b1:
					num = 4;
					break;
				}
			}
		}

		public static void OnFirstDisplayStoryStart(this LobbyComponent self, int storyID)
		{
						goto __obf_state_217_default;
			__obf_state_217_0:
				if (((HashSet<int>)(self.FirstDisplayStoryIDs)).Contains((storyID)))
				{
					goto __obf_state_217_1;
				}
				return;
			__obf_state_217_1:
				Log.LogInfo((string)("[Lobby][FirstDisplay] 首屏剧情 {0} 开始播放，开闸"), (storyID));
				LobbyComponentSystem.ReleaseFirstDisplay((LobbyComponent)(self));
				return;
			__obf_state_217_default:
				if (self.FirstDisplayTask == null)
				{
					return;
				}
				goto __obf_state_217_0;


		}

		public static void FailFirstDisplay(this LobbyComponent self, string reason)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.FirstDisplayTask == null)
					{
						return;
					}
					break;
				case 0:
					Log.LogError((string)("[Lobby][FirstDisplay] 大厅首屏剧情无法播放，提前放行 Loading，原因：{0}"), (string)(reason));
					LobbyComponentSystem.ReleaseFirstDisplay((LobbyComponent)(self));
					return;
				}
				num = 0;
			}
		}

		private static void ReleaseFirstDisplay(this LobbyComponent self)
		{
			int num = 1;
			ETTask firstDisplayTask = default;
			while (true)
			{
				switch (num)
				{
				default:
					((HashSet<int>)(self.FirstDisplayStoryIDs)).Clear();
					firstDisplayTask = self.FirstDisplayTask;
					if (firstDisplayTask == null)
					{
						return;
					}
					break;
				case 0:
					self.FirstDisplayTask = null;
					((ETTask)(firstDisplayTask)).SetResult();
					return;
				}
				num = 0;
			}
		}

		private static void AddFirstDisplayLogic(this LobbyComponent self, int logicID)
		{
			int num = 2;
			CTbStoryLogic value = default;
			CStoryLogicParam current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataMap.TryGetValue(logicID, out value) || value == null) ? 1 : 0);
					break;
				case 1:
					Log.LogError((string)("[Lobby][FirstDisplay] 首屏候选剧情组配置不存在，LogicID：{0}"), (logicID));
					return;
				case 0:
				{
					List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(value)).SubStoryLogicParamList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 1:
									((HashSet<int>)(self.FirstDisplayStoryIDs)).Add((((CStoryLogicParam)(current)).StoryID));
									break;
								default:
									current = enumerator.Current;
									if (((CStoryLogicParam)(current)).StoryID != 0)
									{
										num = 1;
										continue;
									}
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
		}

		private static bool IsLogicStoryRunning(this LobbyComponent self, int logicID)
		{
			int num = 3;
			StoryComponent storyComponent = default;
			CTbStoryLogic value = default;
			CStoryLogicParam current = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0062;
				case 0:
					return (byte)(0) != 0;
				case 2:
					if (((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataMap.TryGetValue(logicID, out value) && value != null)
					{
						num = 1;
						break;
					}
					goto IL_0062;
				case 1:
					{
						List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(value)).SubStoryLogicParamList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00cf:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CStoryLogicParam)(current)).StoryID != 0)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										return (byte)(1) != 0;
									case 3:
										if (((StoryComponent)(storyComponent)).IsRunning((((CStoryLogicParam)(current)).StoryID)))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b4;
										}
										num = 1;
										continue;
									}
									goto IL_00cf;
									continue;
									end_IL_00b4:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0062:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestLastUsedCharacter>d__15))]
		public unsafe static ETTask<bool> RequestLastUsedCharacter(this LobbyComponent self)
		{
			<RequestLastUsedCharacter>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<RequestLastUsedCharacter>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<int> GetLastUsedCharacter(this LobbyComponent self)
		{
			return self.LastUsedCharacters;
		}

		[AsyncStateMachine(typeof(<RequestPlayedIps>d__17))]
		public unsafe static ETTask<bool> RequestPlayedIps(this LobbyComponent self, int actId)
		{
			<RequestPlayedIps>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<RequestPlayedIps>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestActivityPerformVideoKey>d__18))]
		public unsafe static ETTask<bool> RequestActivityPerformVideoKey(this LobbyComponent self, CMainActivityPerformance perform)
		{
			<RequestActivityPerformVideoKey>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.perform = perform;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<RequestActivityPerformVideoKey>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReportPlayed>d__19))]
		public unsafe static ETTask<bool> ReportPlayed(this LobbyComponent self, CMainActivityPerformance perform)
		{
			<ReportPlayed>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.perform = perform;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<ReportPlayed>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendReportPlayed>d__20))]
		private unsafe static ETTask<bool> SendReportPlayed(this LobbyComponent self, int actId, int storyBitNum, int performId)
		{
			<SendReportPlayed>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.storyBitNum = storyBitNum;
			obj.performId = performId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyComponentSystem.<SendReportPlayed>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static LobbyComponent LobbyComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<LobbyComponent>();
		}

		public static void AssembleDomainComponents(this LobbyComponent self)
		{
		}

		public static void DisassembleDomainComponents(this LobbyComponent self)
		{
		}
	}
}
