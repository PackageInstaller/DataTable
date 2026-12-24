namespace VGame.Function.FacePopup
{
	[FriendOf(typeof(FacePopupComponent))]
	[FriendOf(typeof(FacePopupComponent))]
	public static class FacePopupComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_FacePopup_FacePopupComponent_ResetSystem : ResetSystem<FacePopupComponent>
		{
			protected override void Reset(FacePopupComponent self)
			{
				FacePopupComponentSystem.Reset((FacePopupComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FacePhoto, int> <>9__18_1;

			public static NetworkErrorHandle <>9__22_0;

			public static NetworkReceiveErrorHandle <>9__22_1;

			internal int <GetGroupData>b__18_1(FacePhoto x)
			{
				return ((FacePhoto)(x)).ID;
			}

			internal void <RequestLoginFacePhotos>b__22_0(NET_ERROR_TYPE errorType)
			{
				Log.LogInfo((string)("[FacePopup] 拉取拍脸图发送失败，errorType：{0}"), (NET_ERROR_TYPE)((int)errorType));
			}

			internal void <RequestLoginFacePhotos>b__22_1(string retMsg, int retCode)
			{
				Log.LogError((string)("[FacePopup] 拉取拍脸图失败，retCode：{0}，msg：{1}"), (retCode), (string)(retMsg));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public FacePopupQueueItem popupQueueItem;

			internal bool <EnqueueShow>b__1(FacePopupQueueItem x)
			{
				return ((FacePopupQueueItem)(x)).Priority > ((FacePopupQueueItem)(popupQueueItem)).Priority;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_1
		{
			public FacePopupQueueItem queueItem;

			internal bool <EnqueueShow>b__0(FacePopupQueueItem x)
			{
				return ((FacePopupQueueItem)(x)).Priority > ((FacePopupQueueItem)(queueItem)).Priority;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public FacePopupQueueItem queueItem;

			internal bool <RequestShow>b__0(FacePopupQueueItem x)
			{
				return ((FacePopupQueueItem)(x)).Priority > ((FacePopupQueueItem)(queueItem)).Priority;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public FacePopupQueueItem queueItem;

			internal bool <RequestShow>b__0(FacePopupQueueItem x)
			{
				return ((FacePopupQueueItem)(x)).Priority > ((FacePopupQueueItem)(queueItem)).Priority;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckLobbyTriggers>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FacePopupComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<ZoneGetFacePhotoResp> eTTask = default;
					ZoneGetFacePhotoResp zoneGetFacePhotoResp = default;
					List<int> list = default;
					FacePhoto facePhoto = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<ZoneGetFacePhotoResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bf;
						case 5:
							zoneGetFacePhotoResp = ((ETTask<ZoneGetFacePhotoResp>)(eTTask)).GetResult();
							if (zoneGetFacePhotoResp != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							eTTask = ((ETTask<ZoneGetFacePhotoResp>)(((FacePopupComponent)(self)).RequestLoginFacePhotos())).GetAwaiter();
							if (!((ETTask<ZoneGetFacePhotoResp>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bf;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneGetFacePhotoResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (FacePopupComponentSystem.IsPopupSystemUnlocked((FacePopupComponent)(self)))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							{
								PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
								try
								{
									num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 5:
											facePhoto = ((RepeatedField<FacePhoto>)(((ZoneGetFacePhotoResp)(zoneGetFacePhotoResp)).FacePhotoList))[(num3)];
											if (((FacePhoto)(facePhoto)).GroupID > 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_020e;
										default:
											num3 = 0;
											goto IL_01db;
										case 1:
											list.Add(((FacePhoto)(facePhoto)).GroupID);
											goto IL_020e;
										case 4:
											num3 = ExprUtility.Add((num3), (1));
											goto IL_01db;
										case 2:
											if (!list.Contains(((FacePhoto)(facePhoto)).GroupID))
											{
												num2 = 1;
												continue;
											}
											goto IL_021a;
										case 0:
											FacePopupComponentSystem.EnqueueShow((FacePopupComponent)(self), (((FacePhoto)(facePhoto)).ID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											goto IL_021a;
										case 6:
											{
												if (num3 < ((RepeatedField<FacePhoto>)(((ZoneGetFacePhotoResp)(zoneGetFacePhotoResp)).FacePhotoList)).Count)
												{
													num2 = 5;
													continue;
												}
												break;
											}
											IL_020e:
											num2 = 0;
											continue;
											IL_021a:
											num2 = 4;
											continue;
											IL_01db:
											num2 = 6;
											continue;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_02c2;
											}
											break;
										case 0:
											((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_02c2:
										num2 = 0;
									}
								}
								break;
							}
							IL_00bf:
							num2 = 5;
							continue;
						}
						break;
					}
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((148497547));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							goto end_IL_02fb;
						}
						case 0:
							self.LobbyLastOperationGuideID = ((FacePopupQueueItem)(self.PendingQueue[self.PendingQueue.Count - (1)])).Id;
							FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
							goto end_IL_02fb;
						default:
							if (self.PendingQueue.Count > 0)
							{
								num2 = 3;
								break;
							}
							goto IL_03f0;
						case 3:
							{
								if (!self.IsShowing)
								{
									num2 = 0;
									break;
								}
								goto IL_03f0;
							}
							IL_03f0:
							num2 = 2;
							break;
						}
						continue;
						end_IL_02fb:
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
		private struct <RequestLoginFacePhotos>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp> <>t__builder;

			public FacePopupComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneGetFacePhotoResp zoneGetFacePhotoResp2;
				try
				{
					int num2 = ((num == 0) ? 5 : 7);
					NetworkComponent networkComponent3 = default;
					int num14 = default;
					ZoneGetFacePhotoReq zoneGetFacePhotoReq4 = default;
					int num13 = default;
					double num12 = default;
					int num11 = default;
					NetworkErrorHandle networkErrorHandle3 = default;
					NetworkReceiveErrorHandle networkReceiveErrorHandle = default;
					NetworkErrorHandle networkErrorHandle = default;
					int num6 = default;
					double num5 = default;
					int num4 = default;
					ZoneGetFacePhotoReq zoneGetFacePhotoReq = default;
					int num3 = default;
					NetworkComponent networkComponent = default;
					ETTask<NetworkResult<ZoneGetFacePhotoResp>> eTTask = default;
					NetworkResult<ZoneGetFacePhotoResp> networkResult = default;
					while (true)
					{
						NetworkComponent networkComponent2;
						int num7;
						ZoneGetFacePhotoReq zoneGetFacePhotoReq3;
						int num8;
						double num9;
						int num10;
						NetworkErrorHandle networkErrorHandle2;
						NetworkComponent networkComponent4;
						int num15;
						ZoneGetFacePhotoReq zoneGetFacePhotoReq5;
						int num16;
						double num17;
						int num18;
						NetworkErrorHandle networkErrorHandle4;
						NetworkReceiveErrorHandle networkReceiveErrorHandle2;
						switch (num2)
						{
						case 9:
							networkComponent2 = networkComponent3;
							num7 = num14;
							zoneGetFacePhotoReq3 = zoneGetFacePhotoReq4;
							num8 = num13;
							num9 = num12;
							num10 = num11;
							networkErrorHandle2 = (<>c.<>9__22_0 = (NET_ERROR_TYPE errorType) =>
							{
								Log.LogInfo((string)("[FacePopup] 拉取拍脸图发送失败，errorType：{0}"), (NET_ERROR_TYPE)((int)errorType));
							});
							goto IL_02a1;
						case 6:
							networkComponent4 = networkComponent3;
							num15 = num14;
							zoneGetFacePhotoReq5 = zoneGetFacePhotoReq4;
							num16 = num13;
							num17 = num12;
							num18 = num11;
							networkErrorHandle4 = networkErrorHandle3;
							networkReceiveErrorHandle2 = <>c.<>9__22_1;
							if (networkReceiveErrorHandle2 == null)
							{
								networkReceiveErrorHandle = networkReceiveErrorHandle2;
								networkErrorHandle = networkErrorHandle4;
								num6 = num18;
								num5 = num17;
								num4 = num16;
								zoneGetFacePhotoReq = zoneGetFacePhotoReq5;
								num3 = num15;
								networkComponent = networkComponent4;
								num2 = 10;
								continue;
							}
							goto IL_02d7;
						case 8:
							eTTask = ((ETTask<NetworkResult<ZoneGetFacePhotoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneGetFacePhotoResp>(((uint)num3), (IMsg)(zoneGetFacePhotoReq), (((byte)num4)) != 0, (num5), (num6), (NetworkErrorHandle)(networkErrorHandle), (NetworkReceiveErrorHandle)(networkReceiveErrorHandle)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGetFacePhotoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0251;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneGetFacePhotoResp>>)(eTTask)).GetResult();
							num2 = ((((NetworkResult<ZoneGetFacePhotoResp>*)((nint)(&networkResult)))->Data != null) ? 11 : 3);
							continue;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneGetFacePhotoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0251;
						case 11:
							num2 = ((!((NetworkResult<ZoneGetFacePhotoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 4);
							continue;
						case 3:
							Log.LogInfo((string)("[FacePopup] 拉取拍脸图网络失败，errorCode：{0}"), (((NetworkResult<ZoneGetFacePhotoResp>*)((nint)(&networkResult)))->ErrorCode));
							zoneGetFacePhotoResp2 = null;
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGetFacePhotoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							networkComponent4 = networkComponent;
							num15 = num3;
							zoneGetFacePhotoReq5 = zoneGetFacePhotoReq;
							num16 = num4;
							num17 = num5;
							num18 = num6;
							networkErrorHandle4 = networkErrorHandle;
							networkReceiveErrorHandle2 = (<>c.<>9__22_1 = (string retMsg, int retCode) =>
							{
								Log.LogError((string)("[FacePopup] 拉取拍脸图失败，retCode：{0}，msg：{1}"), (retCode), (string)(retMsg));
							});
							goto IL_02d7;
						default:
						{
							ZoneGetFacePhotoReq zoneGetFacePhotoReq2 = new ZoneGetFacePhotoReq();
							networkComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>();
							num7 = 51384344;
							zoneGetFacePhotoReq3 = zoneGetFacePhotoReq2;
							num8 = ExprUtility.Multiply((-1691519837), (0));
							num9 = -652000555;
							num10 = -1;
							networkErrorHandle2 = <>c.<>9__22_0;
							if (networkErrorHandle2 == null)
							{
								networkErrorHandle3 = networkErrorHandle2;
								num11 = num10;
								num12 = num9;
								num13 = num8;
								zoneGetFacePhotoReq4 = zoneGetFacePhotoReq3;
								num14 = num7;
								networkComponent3 = networkComponent2;
								num2 = 9;
								continue;
							}
							goto IL_02a1;
						}
						case 2:
							zoneGetFacePhotoResp2 = null;
							break;
						case 4:
							{
								ZoneGetFacePhotoResp zoneGetFacePhotoResp = ((NetworkResult<ZoneGetFacePhotoResp>*)((nint)(&networkResult)))->Data;
								self.PhotoMap.Clear();
								IEnumerator<FacePhoto> enumerator = ((ZoneGetFacePhotoResp)(zoneGetFacePhotoResp)).FacePhotoList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_033e:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_032d;
											}
											FacePhoto current = enumerator.Current;
											self.PhotoMap[((FacePhoto)(current)).ID] = current;
											goto IL_033e;
											continue;
											end_IL_032d:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								zoneGetFacePhotoResp2 = 0 switch
								{
									_ => zoneGetFacePhotoResp, 
								};
								break;
							}
							IL_0251:
							num2 = 0;
							continue;
							IL_02a1:
							networkErrorHandle3 = networkErrorHandle2;
							num11 = num10;
							num12 = num9;
							num13 = num8;
							zoneGetFacePhotoReq4 = zoneGetFacePhotoReq3;
							num14 = num7;
							networkComponent3 = networkComponent2;
							num2 = 6;
							continue;
							IL_02d7:
							networkReceiveErrorHandle = networkReceiveErrorHandle2;
							networkErrorHandle = networkErrorHandle4;
							num6 = num18;
							num5 = num17;
							num4 = num16;
							zoneGetFacePhotoReq = zoneGetFacePhotoReq5;
							num3 = num15;
							networkComponent = networkComponent4;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneGetFacePhotoResp)(zoneGetFacePhotoResp2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly Dictionary<System.Type, string> s_PanelNameMap = new Dictionary<System.Type, string> { 
		{
			typeof(OperationPopupData),
			"OperationPopupPanel"
		} };

		private static string ResolvePanelName(object data)
		{
			int num = 3;
			ActivityPopupData activityPopupData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogWarning((string)("[FacePopup] 未知拍脸图预制体 {0}，拍脸图id={1}，回退 QuestionPopupPanel"), (string)(activityPopupData.Prefab), (((ActivityPopupData)(activityPopupData)).Id));
					goto IL_0022;
				case 4:
				{
					if (!s_PanelNameMap.TryGetValue(data.GetType(), out var value))
					{
						return null;
					}
					return value;
				}
				case 1:
					if (!string.IsNullOrWhiteSpace(activityPopupData.Prefab))
					{
						num = 2;
						break;
					}
					goto IL_0022;
				default:
					activityPopupData = data as ActivityPopupData;
					num = ((activityPopupData != null) ? 0 : 4);
					break;
				case 0:
					{
						if (!((ActivityPopupData)(activityPopupData)).HasSupportedFacePrefab())
						{
							num = 1;
							break;
						}
						return "CommonFacePopupPanel";
					}
					IL_0022:
					return "QuestionPopupPanel";
				}
			}
		}

		[EntitySystem]
		private static void Reset(this FacePopupComponent self)
		{
			self.PendingQueue.Clear();
			self.CurrentPopup = null;
			self.CurrentThemePopups.Clear();
			self.OnPopupClosed = null;
			self.OnJumpTriggered = null;
			self.IsShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.IsProcessingQueue = (byte)(0) != 0;
			self.LobbyLastOperationGuideID = -1;
			self.PhotoMap.Clear();
		}

		[AsyncStateMachine(typeof(<CheckLobbyTriggers>d__3))]
		public unsafe static ETTask CheckLobbyTriggers(this FacePopupComponent self)
		{
			<CheckLobbyTriggers>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FacePopupComponentSystem.<CheckLobbyTriggers>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void RequestShow(this FacePopupComponent self, OperationPopupData data, bool forceTrigger = false)
		{
			int num = 7;
			int num2 = default;
			<>c__DisplayClass4_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					self.PendingQueue.Insert(num2, obj.queueItem);
					goto IL_00f0;
				case 1:
					num2 = self.PendingQueue.FindIndex(obj.<RequestShow>b__0);
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 5);
					break;
				case 2:
					FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
					return;
				case 0:
					((OperationPopupData)(data)).ForceShow = ((forceTrigger ? ((byte)1) : ((byte)0))) != 0;
					obj.queueItem = FacePopupQueueItem.Create((OperationPopupData)(data));
					if (obj.queueItem != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					if (FacePopupCache.HasShownToday((((OperationPopupData)(data)).Id)))
					{
						return;
					}
					goto IL_012f;
				case 5:
					self.PendingQueue.Add(obj.queueItem);
					goto IL_00f0;
				default:
					obj = new <>c__DisplayClass4_0();
					if (data != null)
					{
						if (!forceTrigger)
						{
							num = 4;
							break;
						}
						goto IL_012f;
					}
					return;
				case 6:
					{
						if (!self.IsShowing)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_012f:
					num = 0;
					break;
					IL_00f0:
					num = 6;
					break;
				}
			}
		}

		public static void RequestShow(this FacePopupComponent self, ActivityPopupData data, bool forceTrigger = false)
		{
			int num = 3;
			<>c__DisplayClass5_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
					return;
				case 0:
					if (!self.IsShowing)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					if (FacePopupCache.HasShownToday((((ActivityPopupData)(data)).Id)))
					{
						return;
					}
					goto IL_00ba;
				default:
					obj = new <>c__DisplayClass5_0();
					if (data == null)
					{
						return;
					}
					if (!forceTrigger)
					{
						num = 7;
						break;
					}
					goto IL_00ba;
				case 1:
					self.PendingQueue.Add(obj.queueItem);
					goto IL_002e;
				case 2:
					num2 = self.PendingQueue.FindIndex(obj.<RequestShow>b__0);
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 5);
					break;
				case 5:
					self.PendingQueue.Insert(num2, obj.queueItem);
					goto IL_002e;
				case 4:
					{
						((ActivityPopupData)(data)).ForceShow = ((forceTrigger ? ((byte)1) : ((byte)0))) != 0;
						obj.queueItem = FacePopupQueueItem.Create((ActivityPopupData)(data));
						if (obj.queueItem == null)
						{
							return;
						}
						num = 2;
						break;
					}
					IL_00ba:
					num = 4;
					break;
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		public static void NotifyPopupClosed(this FacePopupComponent self)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CurrentPopup != null)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 1:
					FacePopupCache.MarkShownToday((num3));
					goto IL_002e;
				case 2:
					num3 = FacePopupComponentSystem.GetPopupId((self.CurrentPopup));
					if (num3 > 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 4:
					if (self.CurrentThemePopups != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						List<object>.Enumerator enumerator = self.CurrentThemePopups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										num2 = FacePopupComponentSystem.GetPopupId((enumerator.Current));
										if (num2 > 0)
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00ae;
									case 0:
										FacePopupCache.MarkShownToday((num2));
										break;
									}
									goto IL_00f7;
									continue;
									end_IL_00ae:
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
					IL_002e:
					num = 4;
					continue;
				}
				break;
			}
			num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (self.PendingQueue.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_01e8;
				case 2:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					TraceRt.ViewEnter((117961571));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					self.LobbyLastOperationGuideID = -1;
					goto IL_01e8;
				}
				case 4:
					action();
					goto case 6;
				case 6:
					num = 5;
					continue;
				case 3:
					if (self.LobbyLastOperationGuideID != -1)
					{
						num = 2;
						continue;
					}
					goto IL_01e8;
				case 1:
					if (((FacePopupQueueItem)(self.PendingQueue[0])).Id == self.LobbyLastOperationGuideID)
					{
						num = 3;
						continue;
					}
					goto IL_01e8;
				case 7:
					{
						self.CurrentPopupViewData = null;
						FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
						return;
					}
					IL_01e8:
					num = 7;
					continue;
				}
				self.IsShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				self.IsProcessingQueue = (byte)(0) != 0;
				System.Action onPopupClosed = self.OnPopupClosed;
				if (onPopupClosed == null)
				{
					action = onPopupClosed;
					num = 6;
				}
				else
				{
					action = onPopupClosed;
					num = 4;
				}
			}
		}

		public static void NotifyJumpTriggered(this FacePopupComponent self)
		{
			int num = 2;
			Action<object> action = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					action(self.CurrentPopup);
					goto case 1;
				default:
				{
					Action<object> onJumpTriggered = self.OnJumpTriggered;
					if (onJumpTriggered == null)
					{
						action = onJumpTriggered;
						num = 1;
					}
					else
					{
						action = onJumpTriggered;
						num = 4;
					}
					continue;
				}
				case 1:
					num = 3;
					continue;
				case 3:
					if (self.CurrentThemePopups != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					List<object>.Enumerator enumerator = self.CurrentThemePopups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a8:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									FacePopupCache.MarkShownToday((num2));
									break;
								default:
									num2 = FacePopupComponentSystem.GetPopupId((enumerator.Current));
									if (num2 > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_008a;
								}
								goto IL_00a8;
								continue;
								end_IL_008a:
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
			}
			switch (0)
			{
			}
			self.IsShowing = (byte)(0) != 0;
			self.CurrentPopup = null;
			self.CurrentThemePopups.Clear();
			self.CurrentThemeIndex = 0;
			self.CurrentPopupViewData = null;
		}

		private static int GetPopupId(object data)
		{
			int num = 0;
			ActivityPopupData activityPopupData = default;
			OperationPopupData operationPopupData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ActivityPopupData)(activityPopupData)).Id;
				default:
					operationPopupData = data as OperationPopupData;
					num = ((operationPopupData == null) ? 1 : 3);
					break;
				case 1:
					activityPopupData = data as ActivityPopupData;
					num = ((activityPopupData == null) ? 4 : 2);
					break;
				case 4:
					return 0;
				case 3:
					return ((OperationPopupData)(operationPopupData)).Id;
				}
			}
		}

		public static bool SwitchToNext(this FacePopupComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CurrentThemePopups != null)
					{
						num = 5;
						break;
					}
					goto IL_008f;
				case 2:
					num = ((self.CurrentThemeIndex >= self.CurrentThemePopups.Count - (1)) ? 4 : 3);
					break;
				case 5:
					if (self.CurrentThemePopups.Count == 0)
					{
						goto IL_008f;
					}
					num = 2;
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						self.CurrentThemeIndex += ExprUtility.Xor((-2097817526), (-2097817525));
						self.CurrentPopup = self.CurrentThemePopups[self.CurrentThemeIndex];
						FacePopupComponentSystem.BuildPopupViewData((FacePopupComponent)(self));
						return (byte)(1) != 0;
					}
					IL_008f:
					num = 1;
					break;
				}
			}
		}

		public static bool SwitchToPrevious(this FacePopupComponent self)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((self.CurrentThemeIndex <= 0) ? 0 : 5);
					break;
				case 3:
					if (self.CurrentThemePopups.Count == 0)
					{
						goto IL_008c;
					}
					num = 2;
					break;
				default:
					if (self.CurrentThemePopups != null)
					{
						num = 3;
						break;
					}
					goto IL_008c;
				case 5:
					{
						self.CurrentThemeIndex = ExprUtility.Subtract((self.CurrentThemeIndex), (1));
						self.CurrentPopup = self.CurrentThemePopups[self.CurrentThemeIndex];
						FacePopupComponentSystem.BuildPopupViewData((FacePopupComponent)(self));
						return (byte)(1) != 0;
					}
					IL_008c:
					num = 1;
					break;
				}
			}
		}

		public static void OnReturnToLobby(this FacePopupComponent self)
		{
			((ETTask)(((FacePopupComponent)(self)).CheckLobbyTriggers())).Coroutine();
		}

		public static void ClearQueue(this FacePopupComponent self)
		{
			self.PendingQueue.Clear();
		}

		public static int GetPendingCount(this FacePopupComponent self)
		{
			return self.PendingQueue.Count;
		}

		public static void GMResetShownToday(this FacePopupComponent self)
		{
			FacePopupCache.GMResetShownToday();
		}

		public static void GMClearAll(this FacePopupComponent self)
		{
			FacePopupCache.GMClearAll();
		}

		private static void ProcessQueue(this FacePopupComponent self)
		{
			int num = 0;
			System.Type type2 = default;
			object obj = default;
			FacePopupQueueItem facePopupQueueItem = default;
			ActivityPopupData activityPopupData = default;
			string text = default;
			OperationPopupData operationPopupData = default;
			FacePopupComponent facePopupComponent = default;
			List<object> currentThemePopups = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((self.PendingQueue.Count != 0) ? 1 : 2);
					break;
				default:
					if (!self.IsProcessingQueue)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					self.IsShowing = (byte)(0) != 0;
					self.CurrentPopup = null;
					self.CurrentThemePopups.Clear();
					self.CurrentThemeIndex = 0;
					self.CurrentPopupViewData = null;
					return;
				case 1:
					self.IsProcessingQueue = (byte)(1) != 0;
					self.IsShowing = (byte)(1) != 0;
					try
					{
						num = 2;
						while (true)
						{
							FacePopupComponent facePopupComponent2;
							List<object> list;
							switch (num)
							{
							case 13:
								Log.LogError((string)("[FacePopup] 未支持的数据类型 {0}"), (string)(type2.Name));
								goto IL_021b;
							case 12:
								obj = ((FacePopupQueueItem)(facePopupQueueItem)).Data;
								activityPopupData = obj as ActivityPopupData;
								num = ((activityPopupData != null) ? 15 : 11);
								break;
							case 15:
							{
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).ClientScene();
								Evt_ShowUIPanel<ActivityPopupData> evt_ShowUIPanel = new Evt_ShowUIPanel<ActivityPopupData>
								{
									PanelName = text,
									p1 = activityPopupData
								};
								TraceRt.ViewEnter((485656128));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								goto IL_021b;
							}
							case 6:
								FacePopupComponentSystem.BuildPopupViewData((FacePopupComponent)(self));
								type2 = ((FacePopupQueueItem)(facePopupQueueItem)).DataType;
								text = FacePopupComponentSystem.ResolvePanelName((((FacePopupQueueItem)(facePopupQueueItem)).Data));
								num = ((!string.IsNullOrEmpty(text)) ? 12 : 10);
								break;
							case 11:
								operationPopupData = obj as OperationPopupData;
								num = ((operationPopupData != null) ? 14 : 13);
								break;
							case 14:
							{
								EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
								Scene scene2 = ((Entity)(self)).ClientScene();
								Evt_ShowUIPanel<OperationPopupData> evt_ShowUIPanel2 = new Evt_ShowUIPanel<OperationPopupData>
								{
									PanelName = text,
									p1 = operationPopupData
								};
								TraceRt.ViewEnter((ExprUtility.Add((235934754), (163831799))));
								((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_ShowUIPanel2));
								TraceRt.ViewExit();
								goto IL_021b;
							}
							case 5:
								self.PendingQueue.RemoveAt(0);
								self.IsProcessingQueue = (byte)(0) != 0;
								FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
								return;
							case 4:
								facePopupComponent2 = facePopupComponent;
								list = new List<object> { ((FacePopupQueueItem)(facePopupQueueItem)).Data };
								goto IL_049f;
							case 7:
								self.CurrentThemePopups = new List<object> { ((FacePopupQueueItem)(facePopupQueueItem)).Data };
								self.CurrentThemeIndex = 0;
								goto IL_0306;
							default:
								facePopupQueueItem = self.PendingQueue[0];
								if (!((FacePopupQueueItem)(facePopupQueueItem)).ForceShow)
								{
									num = 3;
									break;
								}
								goto IL_0312;
							case 8:
								facePopupComponent2 = self;
								list = FacePopupComponentSystem.GetGroupData((FacePopupComponent)(self), (((FacePopupQueueItem)(facePopupQueueItem)).GroupId));
								if (list == null)
								{
									currentThemePopups = list;
									facePopupComponent = facePopupComponent2;
									num = 4;
									break;
								}
								goto IL_049f;
							case 9:
								facePopupComponent.CurrentThemePopups = currentThemePopups;
								self.CurrentThemeIndex = 0;
								goto IL_0306;
							case 10:
								Log.LogError((string)("[FacePopup] 未找到数据类型 {0} 对应的面板映射"), (string)(type2.Name));
								self.PendingQueue.RemoveAt(0);
								self.IsProcessingQueue = (byte)(0) != 0;
								FacePopupComponentSystem.ProcessQueue((FacePopupComponent)(self));
								return;
							case 0:
								self.CurrentPopup = ((FacePopupQueueItem)(facePopupQueueItem)).Data;
								num = ((((FacePopupQueueItem)(facePopupQueueItem)).TotalInTheme <= (1)) ? 7 : 8);
								break;
							case 3:
								if (FacePopupCache.HasShownToday((((FacePopupQueueItem)(facePopupQueueItem)).Id)))
								{
									num = 5;
									break;
								}
								goto IL_0312;
							case 1:
								{
									self.PendingQueue.RemoveAt(0);
									return;
								}
								IL_021b:
								num = 1;
								break;
								IL_0312:
								num = 0;
								break;
								IL_0306:
								num = 6;
								break;
								IL_049f:
								currentThemePopups = list;
								facePopupComponent = facePopupComponent2;
								num = 9;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[FacePopup] ProcessQueue异常: {0}"), (string)(ex2.Message));
						self.IsShowing = (byte)(0) != 0;
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							self.IsProcessingQueue = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
			}
		}

		private static void BuildPopupViewData(this FacePopupComponent self)
		{
			int num = 1;
			OperationPopupData operationPopupData = default;
			object currentPopup = default;
			ActivityPopupData activityPopupData = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CurrentPopup == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					self.CurrentPopupViewData.MainHeadingId = operationPopupData.MainHeadingId;
					self.CurrentPopupViewData.ExplanatoryTextId = operationPopupData.ExplanatoryTextId;
					self.CurrentPopupViewData.NumTextId = operationPopupData.NumTextId;
					return;
				case 3:
					self.CurrentPopupViewData = new PopupViewData();
					currentPopup = self.CurrentPopup;
					operationPopupData = currentPopup as OperationPopupData;
					num = ((operationPopupData == null) ? 4 : 2);
					break;
				case 4:
					activityPopupData = currentPopup as ActivityPopupData;
					if (activityPopupData == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					self.CurrentPopupViewData.MainHeadingId = activityPopupData.MainHeadingId;
					self.CurrentPopupViewData.ExplanatoryTextId = activityPopupData.ExplanatoryTextId;
					return;
				}
			}
		}

		private static List<object> GetGroupData(this FacePopupComponent self, int groupId)
		{
			int num = 6;
			List<FacePhoto> list = default;
			IEnumerable<FacePhoto> enumerable = default;
			Func<FacePhoto, int> func = default;
			int num2 = default;
			List<object> list2 = default;
			object obj = default;
			while (true)
			{
				IEnumerable<FacePhoto> enumerable2;
				Func<FacePhoto, int> func2;
				switch (num)
				{
				case 1:
					list = ((IEnumerable<FacePhoto>)(((IEnumerable<FacePhoto>)(enumerable)).OrderBy((Func<FacePhoto, int>)(func)))).ToList();
					if (list.Count == 0)
					{
						return null;
					}
					num = 4;
					break;
				case 2:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__18_1 = (FacePhoto x) => ((FacePhoto)(x)).ID);
					goto IL_018e;
				default:
					enumerable2 = ((IEnumerable<FacePhoto>)(self.PhotoMap.Values)).Where((Func<FacePhoto, bool>)((Func<FacePhoto, bool>)((FacePhoto x) => ((FacePhoto)(x)).GroupID == groupId)));
					func2 = <>c.<>9__18_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 2;
						break;
					}
					goto IL_018e;
				case 5:
					if (num2 < list.Count)
					{
						num = 0;
						break;
					}
					return list2;
				case 3:
					num2 += 1;
					goto IL_0030;
				case 7:
					list2.Add(obj);
					goto IL_00cd;
				case 4:
					list2 = new List<object>();
					num2 = 0;
					goto IL_0030;
				case 0:
					{
						obj = FacePopupDataFactory.Create((FacePhoto)(list[num2]), (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))), (list.Count));
						if (obj != null)
						{
							num = 7;
							break;
						}
						goto IL_00cd;
					}
					IL_00cd:
					num = 3;
					break;
					IL_0030:
					num = 5;
					break;
					IL_018e:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		private static bool IsPopupSystemUnlocked(this FacePopupComponent self)
		{
			int num = 0;
			FunctionUnlockComponent functionUnlockComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(32));
				case 1:
					return (byte)(1) != 0;
				}
				functionUnlockComponent = ((Entity)(((Entity)(self)).ClientScene())).FunctionUnlockComp();
				num = ((functionUnlockComponent == null) ? 1 : 2);
			}
		}

		private static void EnqueueShow(this FacePopupComponent self, int facePopupId, bool forceTrigger = false)
		{
			int num = 3;
			int num3 = default;
			<>c__DisplayClass20_0 obj2 = default;
			OperationPopupData operationPopupData = default;
			object obj3 = default;
			FacePhoto value = default;
			ActivityPopupData activityPopupData = default;
			<>c__DisplayClass20_1 obj = default;
			List<object> list = default;
			int num2 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 8:
					self.PendingQueue.Insert(num3, obj2.popupQueueItem);
					return;
				case 10:
					operationPopupData = obj3 as OperationPopupData;
					num = ((operationPopupData != null) ? 0 : 18);
					break;
				case 2:
					obj3 = FacePopupDataFactory.Create((FacePhoto)(value), (1), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (obj3 == null)
					{
						return;
					}
					num = 14;
					break;
				case 4:
					if (((FacePhoto)(value)).GroupID > 0)
					{
						num = 12;
						break;
					}
					goto IL_033f;
				case 14:
					obj2.popupQueueItem = FacePopupComponentSystem.CreateQueueItemFromData((obj3), ((forceTrigger ? ((byte)1) : ((byte)0))) != 0);
					if (obj2.popupQueueItem != null)
					{
						num = 10;
						break;
					}
					return;
				case 0:
					flag = ((OperationPopupData)(operationPopupData)).TotalInTheme > (1);
					goto IL_028e;
				case 18:
					activityPopupData = obj3 as ActivityPopupData;
					num = ((activityPopupData == null) ? 5 : 11);
					break;
				case 16:
				{
					obj = new <>c__DisplayClass20_1();
					object obj4 = list[ExprUtility.Multiply((-1691519837), (0))];
					obj.queueItem = FacePopupComponentSystem.CreateQueueItemFromData((obj4), ((forceTrigger ? ((byte)1) : ((byte)0))) != 0);
					if (obj.queueItem == null)
					{
						return;
					}
					num = 7;
					break;
				}
				case 19:
					FacePopupComponentSystem.EnqueueShow((FacePopupComponent)(self), (((FacePopupQueueItem)(obj2.popupQueueItem)).Id), ((forceTrigger ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
					flag = (byte)(0) != 0;
					goto IL_028e;
				case 17:
					self.PendingQueue.Add(obj.queueItem);
					return;
				case 15:
					if (list.Count > (1))
					{
						num = 16;
						break;
					}
					goto IL_033f;
				case 12:
					list = FacePopupComponentSystem.GetGroupData((FacePopupComponent)(self), (((FacePhoto)(value)).GroupID));
					if (list != null)
					{
						num = 15;
						break;
					}
					goto IL_033f;
				case 7:
					num2 = self.PendingQueue.FindIndex(obj.<EnqueueShow>b__0);
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 17);
					break;
				case 9:
					Log.LogWarning((string)("[FacePopup] 内容未拉取，跳过入队 id={0}"), (facePopupId));
					return;
				case 11:
					flag = ((ActivityPopupData)(activityPopupData)).TotalInTheme > ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_028e;
				case 6:
					self.PendingQueue.Add(obj2.popupQueueItem);
					return;
				default:
					obj2 = new <>c__DisplayClass20_0();
					num = ((!self.PhotoMap.TryGetValue(facePopupId, out value)) ? 9 : 4);
					break;
				case 13:
					num3 = self.PendingQueue.FindIndex(obj2.<EnqueueShow>b__1);
					num = ((num3 >= 0) ? 8 : 6);
					break;
				case 1:
					{
						self.PendingQueue.Insert(num2, obj.queueItem);
						return;
					}
					IL_028e:
					num = (flag ? 19 : 13);
					break;
					IL_033f:
					num = 2;
					break;
				}
			}
		}

		private static FacePopupQueueItem CreateQueueItemFromData(object data, bool forceTrigger)
		{
			if (data == null)
			{
				return null;
			}
			int num = 3;
			ActivityPopupData activityPopupData = default;
			OperationPopupData operationPopupData = default;
			FacePopupQueueItem result = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					activityPopupData = data as ActivityPopupData;
					if (activityPopupData == null)
					{
						break;
					}
					if (!forceTrigger)
					{
						num = 4;
						continue;
					}
					goto IL_009f;
				case 1:
					if (FacePopupCache.HasShownToday((((OperationPopupData)(operationPopupData)).Id)))
					{
						return null;
					}
					goto IL_00ef;
				case 0:
					((OperationPopupData)(operationPopupData)).ForceShow = ((forceTrigger ? ((byte)1) : ((byte)0))) != 0;
					result = FacePopupQueueItem.Create((OperationPopupData)(operationPopupData));
					break;
				case 4:
					if (FacePopupCache.HasShownToday((((ActivityPopupData)(activityPopupData)).Id)))
					{
						return null;
					}
					goto IL_009f;
				case 2:
					((ActivityPopupData)(activityPopupData)).ForceShow = ((forceTrigger ? ((byte)1) : ((byte)0))) != 0;
					result = FacePopupQueueItem.Create((ActivityPopupData)(activityPopupData));
					break;
				default:
					{
						result = null;
						operationPopupData = data as OperationPopupData;
						if (operationPopupData == null)
						{
							num = 5;
							continue;
						}
						if (!forceTrigger)
						{
							num = 1;
							continue;
						}
						goto IL_00ef;
					}
					IL_009f:
					num = 2;
					continue;
					IL_00ef:
					num = 0;
					continue;
				}
				break;
			}
			return result;
		}

		[AsyncStateMachine(typeof(<RequestLoginFacePhotos>d__22))]
		public unsafe static ETTask<ZoneGetFacePhotoResp> RequestLoginFacePhotos(this FacePopupComponent self)
		{
			<RequestLoginFacePhotos>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(FacePopupComponentSystem.<RequestLoginFacePhotos>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneGetFacePhotoResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static FacePopupComponent FacePopupComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<FacePopupComponent>();
		}
	}
}
