namespace VGame.Function.ReflectionCard
{
	[FriendOf(typeof(ReflectionCardShopComponent))]
	public static class ReflectionCardShopComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationEffectData, bool> <>9__27_0;

			public static Comparison<ReflectionShopCardData> <>9__28_0;

			internal bool <GetBuyDiscount>b__27_0(CultivationEffectData x)
			{
				return ((CultivationEffectBase)(x.Effect)).ChessCardBatchBuyDiscount != null;
			}

			internal int <SortShopCards>b__28_0(ReflectionShopCardData a, ReflectionShopCardData b)
			{
				return b.Rarity.CompareTo(a.Rarity);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCardRefresh>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public ReflectionShopCardData data;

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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateCardRefresh((ReflectionCardShopComponent)(self), (data.InstanceID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e3;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00e3:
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
		private struct <RequestCultivateCardRefresh>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int instanceId;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num == 0) ? 2 : 4);
					ZoneCultivateShopRefreshItemResp zoneCultivateShopRefreshItemResp = default;
					NetworkResult<ZoneCultivateShopRefreshItemResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num2 = ((((ZoneCultivateShopRefreshItemResp)(zoneCultivateShopRefreshItemResp)).Card != null) ? 3 : 8);
							continue;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51388434));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("InstanceId={0}"), (instanceId));
							ZoneCultivateShopRefreshItemReq zoneCultivateShopRefreshItemReq = new ZoneCultivateShopRefreshItemReq();
							((ZoneCultivateShopRefreshItemReq)(zoneCultivateShopRefreshItemReq)).InstanceId = (instanceId);
							ZoneCultivateShopRefreshItemReq zoneCultivateShopRefreshItemReq2 = zoneCultivateShopRefreshItemReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateShopRefreshItemResp>(((uint)(51388434)), (IMsg)(zoneCultivateShopRefreshItemReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00b3;
						}
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b3;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateShopRefreshItemResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateShopRefreshItemResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 9 : 5);
							continue;
						case 9:
							zoneCultivateShopRefreshItemResp = ((NetworkResult<ZoneCultivateShopRefreshItemResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCultivateShopRefreshItemResp == null) ? 1 : 6);
							continue;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ReflectionShopCardData reflectionShopCardData = ServerDataConverter.GetReflectionCardData((ChessCardShopCardInfo)(((ZoneCultivateShopRefreshItemResp)(zoneCultivateShopRefreshItemResp)).Card));
								((ReflectionCardShopComponent)(self)).SyncFromRefresh((ReflectionShopCardData)(reflectionShopCardData), (instanceId));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b3:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestCultivateCardTrade>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> buyList;

			public List<int> sellList;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 16 : 6);
					ref NetLogContext reference5 = default;
					object obj6 = default;
					int num6 = default;
					List<int> list2 = default;
					ETTask<NetworkResult<ZoneCultivateShopTradeResp>> eTTask = default;
					NetworkResult<ZoneCultivateShopTradeResp> networkResult = default;
					ZoneCultivateShopTradeResp zoneCultivateShopTradeResp2 = default;
					List<int> list3 = default;
					object obj3 = default;
					ref NetLogContext reference2 = default;
					ref NetLogContext reference6 = default;
					object obj7 = default;
					int num7 = default;
					int num8 = default;
					ChessCardShopInfo chessCardShopInfo = default;
					ShopBuyRedDotComponent shopBuyRedDotComponent = default;
					object obj9 = default;
					ref NetLogContext reference4 = default;
					object obj5 = default;
					int num5 = default;
					while (true)
					{
						ref NetLogContext reference7;
						object obj8;
						int num9;
						int num10;
						object obj;
						ref NetLogContext reference;
						object obj2;
						int num3;
						switch (num2)
						{
						case 12:
							reference7 = ref reference5;
							obj8 = obj6;
							num9 = num6;
							num10 = list2.Count;
							goto IL_0492;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateShopTradeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
						{
							ZoneCultivateShopTradeResp zoneCultivateShopTradeResp = ((NetworkResult<ZoneCultivateShopTradeResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateShopTradeResp == null)
							{
								zoneCultivateShopTradeResp2 = zoneCultivateShopTradeResp;
								num2 = 11;
							}
							else
							{
								zoneCultivateShopTradeResp2 = zoneCultivateShopTradeResp;
								num2 = 2;
							}
							continue;
						}
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(0xDD9742C ^ 248075327));
							ref NetLogContext reference8 = ref <log>5__2;
							List<int> list4 = buyList;
							if (list4 == null)
							{
								list3 = list4;
								obj3 = "BuyCount={0}, SellCount={1}";
								reference2 = ref reference8;
								num2 = 19;
							}
							else
							{
								list3 = list4;
								obj3 = "BuyCount={0}, SellCount={1}";
								reference2 = ref reference8;
								num2 = 3;
							}
							continue;
						}
						case 20:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference6)))->RequestStart((string)(obj7), (num7), (num8));
							ZoneCultivateShopTradeReq zoneCultivateShopTradeReq = new ZoneCultivateShopTradeReq();
							((RepeatedField<int>)(((ZoneCultivateShopTradeReq)(zoneCultivateShopTradeReq)).BuyCardList)).Add((IEnumerable<int>)(buyList));
							((RepeatedField<int>)(((ZoneCultivateShopTradeReq)(zoneCultivateShopTradeReq)).SellCardList)).Add((IEnumerable<int>)(sellList));
							ZoneCultivateShopTradeReq zoneCultivateShopTradeReq2 = zoneCultivateShopTradeReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateShopTradeResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateShopTradeResp>(((uint)(0xDD9742C ^ 248075327)), (IMsg)(zoneCultivateShopTradeReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateShopTradeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ab;
						}
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateShopTradeResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateShopTradeResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 14);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((ReflectionCardShopComponent)(self)).SyncFromCultivateCardTrade((ChessCardShopInfo)(chessCardShopInfo));
							if (buyList != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0173;
						case 9:
							if (buyList.Count > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_0173;
						case 13:
							shopBuyRedDotComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<ShopBuyRedDotComponent>();
							if (shopBuyRedDotComponent != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0173;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneCultivateShopTradeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							obj = ((ZoneCultivateShopTradeResp)(zoneCultivateShopTradeResp2)).Info;
							goto IL_04c2;
						case 3:
							reference = ref reference2;
							obj2 = obj3;
							num3 = list3.Count;
							goto IL_0458;
						case 8:
							chessCardShopInfo = (ChessCardShopInfo)obj9;
							num2 = ((chessCardShopInfo == null) ? 1 : 7);
							continue;
						case 18:
							reference7 = ref reference5;
							obj8 = obj6;
							num9 = num6;
							num10 = 0;
							goto IL_0492;
						case 17:
							((ETTask)(((ShopBuyRedDotComponent)(shopBuyRedDotComponent)).ClearIfUnaffordable((ReflectionCardShopComponent)(self)))).Coroutine();
							goto IL_0173;
						case 10:
						{
							ref NetLogContext reference3 = ref reference4;
							object obj4 = obj5;
							int num4 = num5;
							List<int> list = sellList;
							if (list == null)
							{
								list2 = list;
								num6 = num4;
								obj6 = obj4;
								reference5 = ref reference3;
								num2 = 18;
							}
							else
							{
								list2 = list;
								num6 = num4;
								obj6 = obj4;
								reference5 = ref reference3;
								num2 = 12;
							}
							continue;
						}
						case 19:
							reference = ref reference2;
							obj2 = obj3;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0458;
						case 11:
							obj = null;
							goto IL_04c2;
						case 15:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ab:
							num2 = 5;
							continue;
							IL_0458:
							num5 = num3;
							obj5 = obj2;
							reference4 = ref reference;
							num2 = 10;
							continue;
							IL_04c2:
							obj9 = obj;
							num2 = 8;
							continue;
							IL_0492:
							num8 = num10;
							num7 = num9;
							obj7 = obj8;
							reference6 = ref reference7;
							num2 = 20;
							continue;
							IL_0173:
							num2 = 15;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestCultivateCardUpgrade>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionShopCardData data;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num == 0) ? 8 : 4);
					ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>> eTTask = default;
					ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp = default;
					NetworkResult<ZoneCultivateUpgradeChessCardResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51388436));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("InstanceId={0}"), (data.InstanceID));
							ZoneCultivateUpgradeChessCardReq zoneCultivateUpgradeChessCardReq = new ZoneCultivateUpgradeChessCardReq();
							((ZoneCultivateUpgradeChessCardReq)(zoneCultivateUpgradeChessCardReq)).InstanceId = (data.InstanceID);
							ZoneCultivateUpgradeChessCardReq zoneCultivateUpgradeChessCardReq2 = zoneCultivateUpgradeChessCardReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateUpgradeChessCardResp>(((uint)51388436), (IMsg)(zoneCultivateUpgradeChessCardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01c7;
						}
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 2:
							zoneCultivateUpgradeChessCardResp = ((NetworkResult<ZoneCultivateUpgradeChessCardResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneCultivateUpgradeChessCardResp == null) ? 0 : 6);
							continue;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 6:
							num2 = ((((ZoneCultivateUpgradeChessCardResp)(zoneCultivateUpgradeChessCardResp)).Card != null) ? 1 : 3);
							continue;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateUpgradeChessCardResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 5);
							continue;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneCultivateUpgradeChessCardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c7;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ReflectionShopCardData reflectionShopCardData = ServerDataConverter.GetReflectionCardData((ChessCardShopCardInfo)(((ZoneCultivateUpgradeChessCardResp)(zoneCultivateUpgradeChessCardResp)).Card));
								((ReflectionCardShopComponent)(self)).SyncFromCultivateCardUpgrade((ReflectionShopCardData)(reflectionShopCardData), (ZoneCultivateUpgradeChessCardResp)(zoneCultivateUpgradeChessCardResp));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_01c7:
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
		private struct <RequestCultivateShopInfo>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num == 0) ? 8 : 10);
					ChessCardShopInfo chessCardShopInfo = default;
					object obj = default;
					ETTask<NetworkResult<ZoneCultivateShopInfoResp>> eTTask = default;
					ZoneCultivateShopInfoResp zoneCultivateShopInfoResp2 = default;
					NetworkResult<ZoneCultivateShopInfoResp> networkResult = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 9:
							chessCardShopInfo = (ChessCardShopInfo)obj;
							num2 = ((chessCardShopInfo == null) ? 0 : 4);
							continue;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneCultivateShopInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						case 2:
							obj2 = ((ZoneCultivateShopInfoResp)(zoneCultivateShopInfoResp2)).Info;
							goto IL_0282;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51388433));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateShopInfoReq zoneCultivateShopInfoReq = new ZoneCultivateShopInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateShopInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateShopInfoResp>(((uint)ExprUtility.Add((2135830010), (-2084441577))), (IMsg)(zoneCultivateShopInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateShopInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00e0;
						}
						case 5:
						{
							ZoneCultivateShopInfoResp zoneCultivateShopInfoResp = ((NetworkResult<ZoneCultivateShopInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateShopInfoResp == null)
							{
								zoneCultivateShopInfoResp2 = zoneCultivateShopInfoResp;
								num2 = 7;
							}
							else
							{
								zoneCultivateShopInfoResp2 = zoneCultivateShopInfoResp;
								num2 = 2;
							}
							continue;
						}
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							obj2 = null;
							goto IL_0282;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateShopInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateShopInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 5);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateShopInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((ReflectionCardShopComponent)(self)).SyncFromCultivateShopInfo((ChessCardShopInfo)(chessCardShopInfo));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0282:
							obj = obj2;
							num2 = 9;
							continue;
							IL_00e0:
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
		private struct <RequestPvpArenaCardRefresh>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public ReflectionShopCardData data;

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
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaCardRefresh((ReflectionCardShopComponent)(self), (data.InstanceID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e3;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00e3:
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
		private struct <RequestPvpArenaCardRefresh>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int instanceId;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 9 : 0);
					ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>> eTTask = default;
					ZoneArenaShopRefreshItemResp zoneArenaShopRefreshItemResp = default;
					NetworkResult<ZoneArenaShopRefreshItemResp> networkResult = default;
					ChessCardShopCardInfo chessCardShopCardInfo = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024d;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 3:
							zoneArenaShopRefreshItemResp = ((NetworkResult<ZoneArenaShopRefreshItemResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneArenaShopRefreshItemResp != null) ? 4 : 5);
							continue;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneArenaShopRefreshItemResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 3);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							chessCardShopCardInfo = ((ZoneArenaShopRefreshItemResp)(zoneArenaShopRefreshItemResp)).CardInfo;
							num2 = ((chessCardShopCardInfo == null) ? 2 : 7);
							continue;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(ExprUtility.Multiply((-1960984443), (-371874454))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("InstanceId={0}"), (instanceId));
							ZoneArenaShopRefreshItemReq zoneArenaShopRefreshItemReq = new ZoneArenaShopRefreshItemReq();
							((ZoneArenaShopRefreshItemReq)(zoneArenaShopRefreshItemReq)).InstanceId = (instanceId);
							ZoneArenaShopRefreshItemReq zoneArenaShopRefreshItemReq2 = zoneArenaShopRefreshItemReq;
							eTTask = ((ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaShopRefreshItemResp>(((uint)(51408914)), (IMsg)(zoneArenaShopRefreshItemReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaShopRefreshItemResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_024d;
						}
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ReflectionShopCardData reflectionShopCardData = ServerDataConverter.GetReflectionCardData((ChessCardShopCardInfo)(chessCardShopCardInfo));
								((ReflectionCardShopComponent)(self)).SyncFromRefresh((ReflectionShopCardData)(reflectionShopCardData), (instanceId));
								flag = (byte)(1) != 0;
								break;
							}
							IL_024d:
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
		private struct <RequestPvpArenaCardTrade>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> buyList;

			public List<int> sellList;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 5 : 4);
					PVPArenaComponent pVPArenaComponent2 = default;
					ChessCardShopInfo chessCardShopInfo = default;
					List<int> list = default;
					object obj2 = default;
					ref NetLogContext reference2 = default;
					ETTask<NetworkResult<ZoneArenaShopTradeResp>> eTTask = default;
					ref NetLogContext reference6 = default;
					object obj8 = default;
					int num8 = default;
					int num9 = default;
					ref NetLogContext reference5 = default;
					object obj7 = default;
					int num7 = default;
					List<int> list2 = default;
					int num5 = default;
					object obj6 = default;
					ref NetLogContext reference4 = default;
					object obj4 = default;
					NetworkResult<ZoneArenaShopTradeResp> networkResult = default;
					ZoneArenaShopTradeResp zoneArenaShopTradeResp = default;
					while (true)
					{
						ref NetLogContext reference;
						object obj;
						int num3;
						ref NetLogContext reference3;
						object obj5;
						int num4;
						int num6;
						object obj3;
						switch (num2)
						{
						case 13:
							((PVPArenaComponent)(pVPArenaComponent2)).SetPoints((((ChessCardShopInfo)(chessCardShopInfo)).Points));
							goto case 6;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51408915));
							ref NetLogContext reference8 = ref <log>5__2;
							List<int> list4 = buyList;
							if (list4 == null)
							{
								list = list4;
								obj2 = "BuyCount={0}, SellCount={1}";
								reference2 = ref reference8;
								num2 = 16;
							}
							else
							{
								list = list4;
								obj2 = "BuyCount={0}, SellCount={1}";
								reference2 = ref reference8;
								num2 = 19;
							}
							continue;
						}
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaShopTradeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							num2 = 2;
							continue;
						case 10:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference6)))->RequestStart((string)(obj8), (num8), (num9));
							ZoneArenaShopTradeReq zoneArenaShopTradeReq = new ZoneArenaShopTradeReq();
							((RepeatedField<int>)(((ZoneArenaShopTradeReq)(zoneArenaShopTradeReq)).BuyCardList)).Add((IEnumerable<int>)(buyList));
							((RepeatedField<int>)(((ZoneArenaShopTradeReq)(zoneArenaShopTradeReq)).SellCardList)).Add((IEnumerable<int>)(sellList));
							ZoneArenaShopTradeReq zoneArenaShopTradeReq2 = zoneArenaShopTradeReq;
							eTTask = ((ETTask<NetworkResult<ZoneArenaShopTradeResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaShopTradeResp>(((uint)51408915), (IMsg)(zoneArenaShopTradeReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaShopTradeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_00e5;
						}
						case 19:
							reference = ref reference2;
							obj = obj2;
							num3 = list.Count;
							goto IL_03ef;
						case 0:
						{
							ref NetLogContext reference7 = ref reference5;
							object obj9 = obj7;
							int num10 = num7;
							List<int> list3 = sellList;
							if (list3 == null)
							{
								list2 = list3;
								num5 = num10;
								obj6 = obj9;
								reference4 = ref reference7;
								num2 = 8;
							}
							else
							{
								list2 = list3;
								num5 = num10;
								obj6 = obj9;
								reference4 = ref reference7;
								num2 = 15;
							}
							continue;
						}
						case 1:
							chessCardShopInfo = (ChessCardShopInfo)obj4;
							num2 = ((chessCardShopInfo != null) ? 9 : 10);
							continue;
						case 12:
							networkResult = ((ETTask<NetworkResult<ZoneArenaShopTradeResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneArenaShopTradeResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 17 : 18);
							continue;
						case 15:
							reference3 = ref reference4;
							obj5 = obj6;
							num4 = num5;
							num6 = list2.Count;
							goto IL_0429;
						case 16:
							reference = ref reference2;
							obj = obj2;
							num3 = 0;
							goto IL_03ef;
						case 18:
						{
							ZoneArenaShopTradeResp zoneArenaShopTradeResp2 = ((NetworkResult<ZoneArenaShopTradeResp>*)((nint)(&networkResult)))->Data;
							if (zoneArenaShopTradeResp2 == null)
							{
								zoneArenaShopTradeResp = zoneArenaShopTradeResp2;
								num2 = 11;
							}
							else
							{
								zoneArenaShopTradeResp = zoneArenaShopTradeResp2;
								num2 = 3;
							}
							continue;
						}
						case 8:
							reference3 = ref reference4;
							obj5 = obj6;
							num4 = num5;
							num6 = 0;
							goto IL_0429;
						case 3:
							obj3 = ((ZoneArenaShopTradeResp)(zoneArenaShopTradeResp)).ShopInfo;
							goto IL_0459;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneArenaShopTradeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 11:
							obj3 = null;
							goto IL_0459;
						case 17:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((ReflectionCardShopComponent)(self)).SyncFromCultivateCardTrade((ChessCardShopInfo)(chessCardShopInfo));
							PVPArenaComponent pVPArenaComponent = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
							if (pVPArenaComponent == null)
							{
								pVPArenaComponent2 = pVPArenaComponent;
								num2 = 6;
							}
							else
							{
								pVPArenaComponent2 = pVPArenaComponent;
								num2 = 13;
							}
							continue;
						}
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0459:
							obj4 = obj3;
							num2 = 1;
							continue;
							IL_03ef:
							num7 = num3;
							obj7 = obj;
							reference5 = ref reference;
							num2 = 0;
							continue;
							IL_0429:
							num9 = num6;
							num8 = num4;
							obj8 = obj5;
							reference6 = ref reference3;
							num2 = 7;
							continue;
							IL_00e5:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestPvpArenaCardUpgrade>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionShopCardData data;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 9 : 4);
					ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>> eTTask = default;
					NetworkResult<ZoneArenaShopUpgradeChessCardResp> networkResult = default;
					ZoneArenaShopUpgradeChessCardResp zoneArenaShopUpgradeChessCardResp = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneArenaShopUpgradeChessCardResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 6 : 5);
							continue;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016a;
						case 1:
							num2 = ((((ZoneArenaShopUpgradeChessCardResp)(zoneArenaShopUpgradeChessCardResp)).Card != null) ? 2 : 7);
							continue;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51408916));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("InstanceId={0}"), (data.InstanceID));
							ZoneArenaShopUpgradeChessCardReq zoneArenaShopUpgradeChessCardReq = new ZoneArenaShopUpgradeChessCardReq();
							((ZoneArenaShopUpgradeChessCardReq)(zoneArenaShopUpgradeChessCardReq)).InstanceId = (data.InstanceID);
							ZoneArenaShopUpgradeChessCardReq zoneArenaShopUpgradeChessCardReq2 = zoneArenaShopUpgradeChessCardReq;
							eTTask = ((ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaShopUpgradeChessCardResp>(((uint)51408916), (IMsg)(zoneArenaShopUpgradeChessCardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaShopUpgradeChessCardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_016a;
						}
						case 5:
							zoneArenaShopUpgradeChessCardResp = ((NetworkResult<ZoneArenaShopUpgradeChessCardResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneArenaShopUpgradeChessCardResp == null) ? 8 : 1);
							continue;
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ReflectionShopCardData reflectionShopCardData = ServerDataConverter.GetReflectionCardData((ChessCardShopCardInfo)(((ZoneArenaShopUpgradeChessCardResp)(zoneArenaShopUpgradeChessCardResp)).Card));
								((ReflectionCardShopComponent)(self)).SyncFromCultivateCardUpgrade((ReflectionShopCardData)(reflectionShopCardData), (ZoneCultivateUpgradeChessCardResp)(null));
								flag = (byte)(1) != 0;
								break;
							}
							IL_016a:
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
		private struct <RequestPvpArenaShopInfo>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 5 : 6);
					ETTask<NetworkResult<ZoneArenaShopInfoResp>> eTTask = default;
					NetworkResult<ZoneArenaShopInfoResp> networkResult = default;
					ZoneArenaShopInfoResp zoneArenaShopInfoResp = default;
					ChessCardShopInfo chessCardShopInfo = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaShopInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							ZoneArenaShopInfoResp zoneArenaShopInfoResp2 = ((NetworkResult<ZoneArenaShopInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneArenaShopInfoResp2 == null)
							{
								zoneArenaShopInfoResp = zoneArenaShopInfoResp2;
								num2 = 1;
							}
							else
							{
								zoneArenaShopInfoResp = zoneArenaShopInfoResp2;
								num2 = 4;
							}
							continue;
						}
						case 1:
							obj2 = null;
							goto IL_028b;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneArenaShopInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneArenaShopInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 9);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneArenaShopInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 4:
							obj2 = ((ZoneArenaShopInfoResp)(zoneArenaShopInfoResp)).ShopInfo;
							goto IL_028b;
						case 10:
							chessCardShopInfo = (ChessCardShopInfo)obj;
							num2 = ((chessCardShopInfo == null) ? 7 : 8);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("ReflectionCardShop"), (ZoneClientCmd)(51408913));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneArenaShopInfoReq zoneArenaShopInfoReq = new ZoneArenaShopInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneArenaShopInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaShopInfoResp>(((uint)(51408913)), (IMsg)(zoneArenaShopInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaShopInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009b;
						}
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((ReflectionCardShopComponent)(self)).SyncFromCultivateShopInfo((ChessCardShopInfo)(chessCardShopInfo));
								flag = (byte)(1) != 0;
								break;
							}
							IL_028b:
							obj = obj2;
							num2 = 10;
							continue;
							IL_009b:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestReflectionCardRefresh>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public int instanceID;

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
					int num2 = ((num == 0) ? 9 : 7);
					ETTask<bool> eTTask = default;
					EReflectionCardShopType shopType = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 1:
							shopType = self.ShopType;
							num2 = ((shopType == (EReflectionCardShopType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 10);
							continue;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013c;
						default:
							num2 = ((num != (1)) ? 1 : 4);
							continue;
						case 2:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 10:
							num2 = ((shopType == (EReflectionCardShopType)2) ? 6 : 3);
							continue;
						case 6:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaCardRefresh((ReflectionCardShopComponent)(self), (instanceID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_013c;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01be;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateCardRefresh((ReflectionCardShopComponent)(self), (instanceID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01be;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_01be:
							num2 = 8;
							continue;
							IL_013c:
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
		private struct <RequestReflectionCardRefresh>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public ReflectionShopCardData data;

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
					int num2 = ((num != 0) ? 4 : 7);
					ETTask<bool> eTTask = default;
					EReflectionCardShopType shopType = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0257;
						case 8:
							shopType = self.ShopType;
							num2 = ((shopType != (EReflectionCardShopType)(1)) ? 11 : 6);
							continue;
						case 11:
							num2 = ((shopType == (EReflectionCardShopType)2) ? 5 : 3);
							continue;
						case 9:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num == (1)) ? 2 : 8);
							continue;
						case 10:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 5:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaCardRefresh((ReflectionCardShopComponent)(self), (ReflectionShopCardData)(data)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0151;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateCardRefresh((ReflectionCardShopComponent)(self), (ReflectionShopCardData)(data)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0257;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0257:
							num2 = 9;
							continue;
							IL_0151:
							num2 = 10;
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
		private struct <RequestReflectionCardShopInfo>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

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
					int num2 = ((num != 0) ? 6 : 11);
					ETTask<bool> eTTask = default;
					EReflectionCardShopType shopType = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01df;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0163;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 9);
							continue;
						case 4:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 2:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaShopInfo((ReflectionCardShopComponent)(self)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01df;
						case 8:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 0:
							num2 = ((shopType == (EReflectionCardShopType)2) ? 2 : 1);
							continue;
						case 3:
							shopType = self.ShopType;
							num2 = ((shopType == (EReflectionCardShopType)(1)) ? 10 : 0);
							continue;
						case 10:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateShopInfo((ReflectionCardShopComponent)(self)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0163;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_01df:
							num2 = 4;
							continue;
							IL_0163:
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
		private struct <RequestReflectionCardTrade>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public List<int> buyList;

			public List<int> sellList;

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
					int num2 = ((num != 0) ? 5 : 0);
					ETTask<bool> eTTask = default;
					EReflectionCardShopType shopType = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0069;
						default:
							num2 = ((num == (1)) ? 4 : 2);
							continue;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0234;
						case 1:
							num2 = ((shopType == (EReflectionCardShopType)2) ? 11 : 3);
							continue;
						case 9:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateCardTrade((ReflectionCardShopComponent)(self), (List<int>)(buyList), (List<int>)(sellList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0069;
						case 2:
							shopType = self.ShopType;
							num2 = ((shopType != (EReflectionCardShopType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 9);
							continue;
						case 11:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaCardTrade((ReflectionCardShopComponent)(self), (List<int>)(buyList), (List<int>)(sellList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0234;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 8:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_0069:
							num2 = 10;
							continue;
							IL_0234:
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
		private struct <RequestReflectionCardUpgrade>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardShopComponent self;

			public ReflectionShopCardData data;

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
					int num2 = ((num == 0) ? 11 : 5);
					ETTask<bool> eTTask = default;
					EReflectionCardShopType shopType = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestPvpArenaCardUpgrade((ReflectionCardShopComponent)(self), (ReflectionShopCardData)(data)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_007e;
						case 9:
							eTTask = ((ETTask<bool>)(ReflectionCardShopComponentSystem.RequestCultivateCardUpgrade((ReflectionCardShopComponent)(self), (ReflectionShopCardData)(data)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_013f;
						case 1:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num == (1)) ? 6 : 3);
							continue;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 3:
							shopType = self.ShopType;
							num2 = ((shopType != (EReflectionCardShopType)(1)) ? 7 : 9);
							continue;
						case 10:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 7:
							num2 = ((shopType != (EReflectionCardShopType)2) ? 2 : 4);
							continue;
						case 2:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_007e:
							num2 = 10;
							continue;
							IL_013f:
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

		public static ChessSaveInfo GetChessSaveInfo(ReflectionShopCardData data)
		{
			return new ChessSaveInfo
			{
				id = ItemHelper.GetChessIDByItemID((data.ChessID)),
				level = data.Level,
				instanceID = data.InstanceID,
				bCommodity = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
		}

		internal static void SyncFromCultivateInfo(this ReflectionCardShopComponent self, ZoneCultivateChessCardUpgradeInfo info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				self.Level = ((ZoneCultivateChessCardUpgradeInfo)(info)).ShopLevel;
				self.IsUpgradeUnlocked = ((ZoneCultivateChessCardUpgradeInfo)(info)).ChessCardUpgradeUnlocked;
				self.UpgradedCount = ((ZoneCultivateChessCardUpgradeInfo)(info)).ChessCardUpgradeTimes;
				self.MaxUpgradeCount = ((ZoneCultivateChessCardUpgradeInfo)(info)).ChessCardUpgradeMaxTimes;
				self.NextUpgradeCost = ((ZoneCultivateChessCardUpgradeInfo)(info)).NextUpgradeCost;
			}
		}

		internal static void SyncFromCultivateShopInfo(this ReflectionCardShopComponent self, ChessCardShopInfo info)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					self.Points = ((ChessCardShopInfo)(info)).Points;
					self.Level = ((ChessCardShopInfo)(info)).Level;
					self.RefreshedCount = ((ChessCardShopInfo)(info)).RefreshCount;
					self.MaxRefreshCount = ((ChessCardShopInfo)(info)).AllRefreshCount;
					self.ShopCards = ServerDataConverter.ToList((IEnumerable<ChessCardShopCardInfo>)(((ChessCardShopInfo)(info)).CardList), (Func<ChessCardShopCardInfo, ReflectionShopCardData>)(new Func<ChessCardShopCardInfo, ReflectionShopCardData>(ServerDataConverter.GetReflectionCardData)));
					self.BackpackCards = ServerDataConverter.ToList((IEnumerable<ChessCardShopCardInfo>)(((ChessCardShopInfo)(info)).BackpackList), (Func<ChessCardShopCardInfo, ReflectionShopCardData>)(new Func<ChessCardShopCardInfo, ReflectionShopCardData>(ServerDataConverter.GetReflectionCardData)));
					if (self.ShopType == (EReflectionCardShopType)(1))
					{
						break;
					}
					return;
				case 1:
					ReflectionCardShopComponentSystem.SyncCultivationPoints((ReflectionCardShopComponent)(self), (((ChessCardShopInfo)(info)).Points));
					return;
				}
				num = 1;
			}
		}

		internal static void SyncFromCultivateCardTrade(this ReflectionCardShopComponent self, ChessCardShopInfo info)
		{
						goto __obf_state_184_default;
			__obf_state_184_default:
				self.Points = ((ChessCardShopInfo)(info)).Points;
				self.Level = ((ChessCardShopInfo)(info)).Level;
				self.RefreshedCount = ((ChessCardShopInfo)(info)).RefreshCount;
				self.MaxRefreshCount = ((ChessCardShopInfo)(info)).AllRefreshCount;
				self.ShopCards = ServerDataConverter.ToList((IEnumerable<ChessCardShopCardInfo>)(((ChessCardShopInfo)(info)).CardList), (Func<ChessCardShopCardInfo, ReflectionShopCardData>)(new Func<ChessCardShopCardInfo, ReflectionShopCardData>(ServerDataConverter.GetReflectionCardData)));
				self.BackpackCards = ServerDataConverter.ToList((IEnumerable<ChessCardShopCardInfo>)(((ChessCardShopInfo)(info)).BackpackList), (Func<ChessCardShopCardInfo, ReflectionShopCardData>)(new Func<ChessCardShopCardInfo, ReflectionShopCardData>(ServerDataConverter.GetReflectionCardData)));
				if (self.ShopType == (EReflectionCardShopType)(1))
				{
					goto __obf_state_184_0;
				}
				goto IL_002a;
			__obf_state_184_0:
				ReflectionCardShopComponentSystem.SyncCultivationPoints((ReflectionCardShopComponent)(self), (((ChessCardShopInfo)(info)).Points));
				goto IL_002a;
			__obf_state_184_1:
				{
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ReflectionShopCardTraded
					{
						Points = self.Points
					}));
					return;
				}
			IL_002a:
				goto __obf_state_184_1;


		}

		internal static void SyncFromRefresh(this ReflectionCardShopComponent self, ReflectionShopCardData data, int requestInstanceId)
		{
			int num = 24;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ReflectionShopCardRefreshed reference2 = default;
			Evt_ReflectionShopCardRefreshed evt_ReflectionShopCardRefreshed = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_ReflectionShopCardRefreshed reference = default;
			int cardInstanceID = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_ReflectionShopCardRefreshed reference3;
				int num5;
				switch (num)
				{
				default:
					if (self.ShopCards == null || data == null)
					{
						return;
					}
					num = 25;
					break;
				case 1:
					num4 = 0;
					goto IL_00da;
				case 17:
					if (num4 >= self.ShopCards.Count)
					{
						goto IL_021b;
					}
					num = 16;
					break;
				case 2:
					if (num3 >= self.ShopCards.Count)
					{
						goto IL_0258;
					}
					num = 5;
					break;
				case 4:
					data.InstanceID = requestInstanceId;
					goto IL_02ab;
				case 9:
					if (data.CardPoolID == 0)
					{
						num = 18;
						break;
					}
					goto IL_031b;
				case 19:
					self.ShopCards[num2] = data;
					goto IL_02c3;
				case 20:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num5 = data.InstanceID;
					goto IL_03b4;
				case 16:
					num = ((self.ShopCards[num4].InstanceID == data.InstanceID) ? 0 : 3);
					break;
				case 15:
					Log.LogError((string)("[ReflectionCardShop] 刷新后的心得卡未写入商店列表，请求实例 ID {0}，回包实例 ID {1}"), (requestInstanceId), (data.InstanceID));
					goto IL_02c3;
				case 25:
					if (data.InstanceID == 0)
					{
						num = 4;
						break;
					}
					goto IL_02ab;
				case 12:
					data.InstanceID = requestInstanceId;
					goto IL_0227;
				case 7:
					num2 = -1;
					num3 = 0;
					goto IL_0233;
				case 21:
					if (self.ShopType == (EReflectionCardShopType)(1))
					{
						num = 9;
						break;
					}
					goto IL_031b;
				case 11:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num5 = requestInstanceId;
					goto IL_03b4;
				case 13:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 0:
					num2 = num4;
					goto IL_021b;
				case 8:
					num2 = num3;
					goto IL_0258;
				case 3:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00da;
				case 22:
					if (num2 < 0)
					{
						num = 6;
						break;
					}
					goto IL_021b;
				case 6:
					if (data.InstanceID != requestInstanceId)
					{
						num = 1;
						break;
					}
					goto IL_021b;
				case 10:
					if (num2 >= 0)
					{
						if (requestInstanceId != 0)
						{
							num = 12;
							break;
						}
						goto IL_0227;
					}
					num = 15;
					break;
				case 5:
					num = ((self.ShopCards[num3].InstanceID != requestInstanceId) ? 13 : 8);
					break;
				case 18:
					data.CardPoolID = self.ShopCards[num2].CardPoolID;
					goto IL_031b;
				case 14:
				{
					self.RefreshedCount += 1;
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_ReflectionShopCardRefreshed = default;
					if (requestInstanceId == 0)
					{
						reference2 = ref evt_ReflectionShopCardRefreshed;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 20;
					}
					else
					{
						reference2 = ref evt_ReflectionShopCardRefreshed;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 11;
					}
					break;
				}
				case 23:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.CardInstanceID = cardInstanceID;
						evt_ReflectionShopCardRefreshed.RefreshedCount = self.RefreshedCount;
						evt_ReflectionShopCardRefreshed.MaxRefreshCount = self.MaxRefreshCount;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_ReflectionShopCardRefreshed));
						return;
					}
					IL_02c3:
					num = 14;
					break;
					IL_031b:
					num = 19;
					break;
					IL_02ab:
					num = 7;
					break;
					IL_0258:
					num = 22;
					break;
					IL_00da:
					num = 17;
					break;
					IL_0233:
					num = 2;
					break;
					IL_0227:
					num = 21;
					break;
					IL_021b:
					num = 10;
					break;
					IL_03b4:
					cardInstanceID = num5;
					reference = ref reference3;
					eventDispatcherComponent2 = eventDispatcherComponent5;
					num = 23;
					break;
				}
			}
		}

		internal static void SyncFromCultivateCardUpgrade(this ReflectionCardShopComponent self, ReflectionShopCardData data, ZoneCultivateUpgradeChessCardResp resp = null)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					ReflectionCardShopComponentSystem.DeductUpgradeCostPoints((ReflectionCardShopComponent)(self));
					self.UpgradedCount += 1;
					goto IL_0112;
				default:
					if (self.BackpackCards != null)
					{
						num = 6;
						break;
					}
					goto IL_0184;
				case 1:
					self.BackpackCards[num2] = data;
					goto IL_0184;
				case 3:
					num = ((self.BackpackCards[num2].InstanceID == data.InstanceID) ? 1 : 7);
					break;
				case 4:
					if (num2 >= self.BackpackCards.Count)
					{
						goto IL_0184;
					}
					num = 3;
					break;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011d;
				case 7:
					num2 += 1;
					goto IL_011d;
				case 8:
					self.UpgradedCount = ((ZoneCultivateUpgradeChessCardResp)(resp)).ChessCardUpgradeTimes;
					self.MaxUpgradeCount = ((ZoneCultivateUpgradeChessCardResp)(resp)).ChessCardUpgradeMaxTimes;
					self.NextUpgradeCost = ((ZoneCultivateUpgradeChessCardResp)(resp)).NextUpgradeCost;
					self.Points = ((ZoneCultivateUpgradeChessCardResp)(resp)).RemainPoints;
					ReflectionCardShopComponentSystem.SyncCultivationPoints((ReflectionCardShopComponent)(self), (((ZoneCultivateUpgradeChessCardResp)(resp)).RemainPoints));
					goto IL_0112;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ReflectionShopCardUpgraded
						{
							CardInstanceID = data.InstanceID,
							UpgradedCount = self.UpgradedCount,
							MaxUpgradeCount = self.MaxUpgradeCount
						}));
						return;
					}
					IL_011d:
					num = 4;
					break;
					IL_0112:
					num = 5;
					break;
					IL_0184:
					num = ((resp != null) ? 8 : 0);
					break;
				}
			}
		}

		private unsafe static void SyncCultivationPoints(this ReflectionCardShopComponent self, int points)
		{
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			BackpackComponent backpackComponent = default;
						goto __obf_state_185_default;
			__obf_state_185_2:
				num2 = ((CultivationComponent)(cultivationComponent)).GetPoints();
				if (num2 == points)
				{
					return;
				}
				goto __obf_state_185_3;
			__obf_state_185_1:
				if (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1003000001)) != points)
				{
					goto __obf_state_185_4;
				}
				goto IL_002b;
			__obf_state_185_4:
				((BackpackComponent)(backpackComponent)).SetItemCount((1003000001), (points));
				goto IL_002b;
			__obf_state_185_0:
				backpackComponent = ((Entity)(((Entity)(self)).ClientScene())).BackpackComp();
				if (backpackComponent != null)
				{
					goto __obf_state_185_1;
				}
				goto IL_002b;
			__obf_state_185_default:
				cultivationComponent = ((Entity)(self)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).ScriptComp() == null)
				{
					return;
				}
				goto __obf_state_185_0;
			__obf_state_185_3:
				{
					((CultivationComponent)(cultivationComponent)).SetPoints((points));
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_CultivationPointsChanged evt_CultivationPointsChanged = default;
					((Evt_CultivationPointsChanged*)((nint)(&evt_CultivationPointsChanged)))->CmdID = (51388436);
					((Evt_CultivationPointsChanged*)((nint)(&evt_CultivationPointsChanged)))->ChangeInfo = (new CultivationPointsChangeInfo
					{
						PrevPoints = num2,
						NextPoints = points
					});
					Evt_CultivationPointsChanged evt_CultivationPointsChanged2 = evt_CultivationPointsChanged;
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_CultivationPointsChanged2));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					TraceRt.ViewEnter((ExprUtility.Add((-1999991418), (-2006944681))));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationPointsChanged2));
					TraceRt.ViewExit();
					return;
				}
			IL_002b:
				goto __obf_state_185_2;


		}

		private static void DeductUpgradeCostPoints(this ReflectionCardShopComponent self)
		{
			int num = 6;
			List<int> list = default;
			int num2 = default;
			int num4 = default;
			ReflectionCardShopComponent reflectionCardShopComponent3 = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			int points = default;
			while (true)
			{
				ReflectionCardShopComponent reflectionCardShopComponent2;
				int num3;
				switch (num)
				{
				default:
					list = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).ChessCardUpgradeCostPT;
					if (list == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0037;
				case 3:
					num2 = self.UpgradedCount;
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_0037;
				case 0:
					if (list.Count == 0)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					num4 = list[num2];
					if (self.Points <= num4)
					{
						reflectionCardShopComponent3 = self;
						num = 8;
					}
					else
					{
						reflectionCardShopComponent3 = self;
						num = 4;
					}
					break;
				case 8:
					reflectionCardShopComponent2 = reflectionCardShopComponent3;
					num3 = 0;
					goto IL_015e;
				case 4:
					reflectionCardShopComponent2 = reflectionCardShopComponent3;
					num3 = self.Points - num4;
					goto IL_015e;
				case 7:
					if (num2 >= list.Count)
					{
						num = 5;
						break;
					}
					goto IL_00a5;
				case 5:
					num2 = ExprUtility.Subtract((list.Count), (1));
					goto IL_00a5;
				case 9:
					{
						reflectionCardShopComponent.Points = points;
						return;
					}
					IL_00a5:
					num = 1;
					break;
					IL_015e:
					points = num3;
					reflectionCardShopComponent = reflectionCardShopComponent2;
					num = 9;
					break;
					IL_0037:
					num = 7;
					break;
				}
			}
		}

		public static void SetShopType(this ReflectionCardShopComponent self, EReflectionCardShopType shopType)
		{
			self.ShopType = shopType;
		}

		public static EReflectionCardShopType GetShopType(this ReflectionCardShopComponent self)
		{
			return self.ShopType;
		}

		public static void SetShopPoints(this ReflectionCardShopComponent self, int points)
		{
			self.Points = points;
		}

		public static int GetShopPoints(this ReflectionCardShopComponent self)
		{
			return self.Points;
		}

		public static int GetShopLevel(this ReflectionCardShopComponent self)
		{
			return self.Level;
		}

		public static int GetRefreshedCount(this ReflectionCardShopComponent self)
		{
			return self.RefreshedCount;
		}

		public static int GetMaxRefreshCount(this ReflectionCardShopComponent self)
		{
			return self.MaxRefreshCount;
		}

		public static bool IsUpgradeUnlocked(this ReflectionCardShopComponent self)
		{
			return self.IsUpgradeUnlocked;
		}

		public static int GetUpgradedCount(this ReflectionCardShopComponent self)
		{
			return self.UpgradedCount;
		}

		public static int GetMaxUpgradeCount(this ReflectionCardShopComponent self)
		{
			return self.MaxUpgradeCount;
		}

		public static int GetNextUpgradeCost(this ReflectionCardShopComponent self)
		{
			return self.NextUpgradeCost;
		}

		public static List<ReflectionShopCardData> GetShopCards(this ReflectionCardShopComponent self)
		{
			return self.ShopCards;
		}

		public static int GetShopTipsTextID(this ReflectionCardShopComponent self)
		{
			switch (0)
			{
			default:
			{
				int result = ExprUtility.Xor((156902774), (157201243));
				int result2 = 302114;
				if (self.ShopType != (EReflectionCardShopType)2)
				{
					return result;
				}
				return result2;
			}
			}
		}

		public static ReflectionShopCardData GetShopCardByInstanceID(this ReflectionCardShopComponent self, int instanceID)
		{
			int num = 1;
			ReflectionShopCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.ShopCards == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<ReflectionShopCardData>.Enumerator enumerator = self.ShopCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_006d:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 1;
									continue;
								case 0:
									return current;
								}
								current = enumerator.Current;
								if (current.InstanceID == instanceID)
								{
									num = 0;
									continue;
								}
								goto IL_006d;
								continue;
								end_IL_0046:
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
				num = 0;
			}
		}

		public static List<ReflectionShopCardData> GetBackpackCards(this ReflectionCardShopComponent self)
		{
			return self.BackpackCards;
		}

		public static ReflectionShopCardData GetBackpackCardByInstanceID(this ReflectionCardShopComponent self, int instanceID)
		{
			int num = 1;
			ReflectionShopCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.BackpackCards == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<ReflectionShopCardData>.Enumerator enumerator = self.BackpackCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008a:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 1;
									continue;
								case 0:
									return current;
								}
								current = enumerator.Current;
								if (current.InstanceID == instanceID)
								{
									num = 0;
									continue;
								}
								goto IL_008a;
								continue;
								end_IL_0046:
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
				num = 0;
			}
		}

		public static int GetSellPrice(this ReflectionCardShopComponent self, int sellCardID)
		{
			int num = 2;
			EReflectionCardShopType shopType = default;
			cfg.Board.CChessLevel cChessLevel = default;
			ReflectionShopCardData reflectionShopCardData = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					shopType = self.ShopType;
					num = ((shopType != (EReflectionCardShopType)(1)) ? 5 : 0);
					break;
				case 4:
					return ((cfg.Board.CChessLevel)(cChessLevel)).ArenaShopExchangeItemCount;
				default:
					reflectionShopCardData = ((ReflectionCardShopComponent)(self)).GetBackpackCardByInstanceID((sellCardID));
					num = ((reflectionShopCardData == null) ? 6 : 3);
					break;
				case 0:
					return ((cfg.Board.CChessLevel)(cChessLevel)).CultivateShopExchangeItemCount;
				case 1:
					Log.LogError((string)("[ReflectionCardShop] 心得卡 {0} 等级 {1} 未配置升级数据"), (reflectionShopCardData.ChessID), (reflectionShopCardData.Level));
					return 0;
				case 6:
					Log.LogError((string)("[ReflectionCardShop] 无法从商店背包中获取指定实例 ID {0} 的心得卡"), (sellCardID));
					return 0;
				case 3:
					cChessLevel = ((ReflectionShopCardData)(reflectionShopCardData)).GetCurrentLevelConfig();
					num = ((cChessLevel == null) ? 1 : 8);
					break;
				case 5:
					num = ((shopType != (EReflectionCardShopType)2) ? 7 : 4);
					break;
				case 7:
					return 0;
				}
			}
		}

		public static int GetBuyPrice(this ReflectionCardShopComponent self, int instanceID)
		{
			int num = 1;
			ReflectionShopCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.ShopCards != null)
					{
						goto IL_0016;
					}
					break;
				case 0:
				{
					List<ReflectionShopCardData>.Enumerator enumerator = self.ShopCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0092:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0047;
									}
									num = 0;
									continue;
								case 1:
									return current.Price;
								}
								current = enumerator.Current;
								if (current.InstanceID == instanceID)
								{
									num = 1;
									continue;
								}
								goto IL_0092;
								continue;
								end_IL_0047:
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
				IL_0016:
				num = 0;
			}
			return 0 switch
			{
				_ => 0, 
			};
		}

		public static (bool canTrade, int price) GetTradePrice(this ReflectionCardShopComponent self, List<int> buyList, List<int> sellList)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				int num2 = 0;
				List<int>.Enumerator enumerator = buyList.GetEnumerator();
				try
				{
					int current = default;
					ReflectionShopCardData reflectionShopCardData = default;
					while (true)
					{
						IL_00dc:
						int num3 = 3;
						while (true)
						{
							switch (num3)
							{
							case 2:
								Log.LogError((string)("[ReflectionCardShop] 无法从商店列表中获取指定实例 ID {0} 的心得卡"), (current));
								break;
							default:
								current = enumerator.Current;
								reflectionShopCardData = ((ReflectionCardShopComponent)(self)).GetShopCardByInstanceID((current));
								num3 = ((reflectionShopCardData != null) ? 0 : 2);
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0049;
								}
								num3 = 1;
								continue;
							case 0:
								num = ExprUtility.Add((num), (reflectionShopCardData.Price));
								num2 += 1;
								break;
							}
							goto IL_00dc;
							continue;
							end_IL_0049:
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
				switch (0)
				{
				default:
				{
					int num4 = 0;
					enumerator = sellList.GetEnumerator();
					int num3;
					try
					{
						while (true)
						{
							IL_016d:
							num3 = 0;
							while (true)
							{
								switch (num3)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0151;
									}
									num3 = 1;
									continue;
								}
								int current2 = enumerator.Current;
								num4 += ((ReflectionCardShopComponent)(self)).GetSellPrice((current2));
								goto IL_016d;
								continue;
								end_IL_0151:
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
					num3 = 3;
					int num5 = default;
					int item = default;
					while (true)
					{
						int num6;
						switch (num3)
						{
						case 2:
							num5 = num4 - num;
							num3 = ((num5 < 0) ? 1 : 0);
							break;
						case 4:
							num = 0;
							goto IL_025f;
						case 0:
							num6 = 1;
							goto IL_02a0;
						default:
							num = ReflectionCardShopComponentSystem.GetBuyDiscount((ReflectionCardShopComponent)(self), (num), (num2));
							if (num < ExprUtility.Multiply((-1691519837), (0)))
							{
								num3 = 4;
								break;
							}
							goto IL_025f;
						case 1:
							num6 = ((((Math.Abs(num5) > self.Points) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_02a0;
						case 5:
							{
								return (canTrade: (byte)item != 0, price: num5);
							}
							IL_02a0:
							item = num6;
							num3 = 5;
							break;
							IL_025f:
							num3 = 2;
							break;
						}
					}
				}
				}
			}
			}
		}

		private static int GetBuyDiscount(this ReflectionCardShopComponent self, int totalPrice, int totalCount)
		{
			int num = 7;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			int num5 = default;
			Func<CultivationEffectData, bool> func2 = default;
			IEnumerable<CultivationEffectData> enumerable = default;
			object obj2 = default;
			CultivationScriptComponent cultivationScriptComponent3 = default;
			CultivationEffectData current = default;
			int num3 = default;
			while (true)
			{
				object obj;
				CultivationScriptComponent cultivationScriptComponent;
				int num4;
				Func<CultivationEffectData, bool> func;
				switch (num)
				{
				case 1:
					obj = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetActiveAssistCardEffects((((byte)num5)) != 0, (Func<CultivationEffectData, bool>)(func2), (Func<Item_AssistCardData, bool>)(null));
					goto IL_0122;
				case 5:
					enumerable = (IEnumerable<CultivationEffectData>)obj2;
					if (enumerable == null)
					{
						return totalPrice;
					}
					num = 4;
					break;
				case 6:
					cultivationScriptComponent = cultivationScriptComponent2;
					num4 = num5;
					func = (<>c.<>9__27_0 = (CultivationEffectData x) => ((CultivationEffectBase)(x.Effect)).ChessCardBatchBuyDiscount != null);
					goto IL_0110;
				case 0:
				{
					CultivationScriptComponent cultivationScriptComponent4 = ((CultivationComponent)(((Entity)(self)).CultivationComp())).ScriptComp();
					if (cultivationScriptComponent4 == null)
					{
						cultivationScriptComponent3 = cultivationScriptComponent4;
						num = 3;
					}
					else
					{
						cultivationScriptComponent3 = cultivationScriptComponent4;
						num = 2;
					}
					break;
				}
				case 2:
					cultivationScriptComponent = cultivationScriptComponent3;
					num4 = 1;
					func = <>c.<>9__27_0;
					if (func == null)
					{
						func2 = func;
						num5 = num4;
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 6;
						break;
					}
					goto IL_0110;
				default:
					if (self.ShopType == (EReflectionCardShopType)(1))
					{
						num = 0;
						break;
					}
					return totalPrice;
				case 3:
					obj = null;
					goto IL_0122;
				case 4:
					{
						int num2 = totalPrice;
						using IEnumerator<CultivationEffectData> enumerator = enumerable.GetEnumerator();
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									ChessCardBatchBuyDiscount chessCardBatchBuyDiscount = ((CultivationEffectBase)(current.Effect)).ChessCardBatchBuyDiscount;
									if (totalCount >= ((ChessCardBatchBuyDiscount)(chessCardBatchBuyDiscount)).BuyCountThreshold)
									{
										num = 3;
										continue;
									}
									break;
								}
								case 2:
									num3 = current.ModificationValue;
									goto IL_016a;
								case 4:
									num3 = (int)((float)totalPrice * (1908845755 + ExprUtility.Divide((current.ModificationValue), (-606114301))));
									goto IL_016a;
								case 3:
								{
									Cfg.Cultivation.EValueModifierType modificationType = current.ModificationType;
									switch (ExprUtility.Subtract(((int)modificationType), (ExprUtility.Xor((-2097817526), (-2097817525)))))
									{
									case 0:
										num = 4;
										continue;
									case 2:
										num = 2;
										continue;
									case 1:
										num = 6;
										continue;
									}
									num3 = totalPrice;
									goto IL_016a;
								}
								case 1:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return num2;
								case 0:
									if (num3 < num2)
									{
										num2 = num3;
									}
									break;
								case 6:
									{
										num3 = totalPrice + current.ModificationValue;
										goto IL_016a;
									}
									IL_016a:
									num = 0;
									continue;
								}
								break;
							}
						}
					}
					IL_0110:
					func2 = func;
					num5 = num4;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 1;
					break;
					IL_0122:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		public static void SortShopCards(this ReflectionCardShopComponent self)
		{
			int num = 1;
			Comparison<ReflectionShopCardData> comparison = default;
			List<ReflectionShopCardData> list = default;
			while (true)
			{
				List<ReflectionShopCardData> list2;
				Comparison<ReflectionShopCardData> comparison2;
				switch (num)
				{
				default:
					list2 = self.ShopCards;
					comparison2 = <>c.<>9__28_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					list2 = list;
					comparison2 = (<>c.<>9__28_0 = (ReflectionShopCardData a, ReflectionShopCardData b) => b.Rarity.CompareTo(a.Rarity));
					goto IL_0057;
				case 0:
					{
						list.Sort(comparison);
						return;
					}
					IL_0057:
					comparison = comparison2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestReflectionCardShopInfo>d__29))]
		public unsafe static ETTask<bool> RequestReflectionCardShopInfo(this ReflectionCardShopComponent self)
		{
			<RequestReflectionCardShopInfo>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestReflectionCardShopInfo>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateShopInfo>d__30))]
		private unsafe static ETTask<bool> RequestCultivateShopInfo(this ReflectionCardShopComponent self)
		{
			<RequestCultivateShopInfo>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestCultivateShopInfo>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestPvpArenaShopInfo>d__31))]
		private unsafe static ETTask<bool> RequestPvpArenaShopInfo(this ReflectionCardShopComponent self)
		{
			<RequestPvpArenaShopInfo>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestPvpArenaShopInfo>d__31*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestReflectionCardTrade>d__32))]
		public unsafe static ETTask<bool> RequestReflectionCardTrade(this ReflectionCardShopComponent self, List<int> buyList, List<int> sellList)
		{
			<RequestReflectionCardTrade>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.buyList = buyList;
			obj.sellList = sellList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestReflectionCardTrade>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCardTrade>d__33))]
		private unsafe static ETTask<bool> RequestCultivateCardTrade(this ReflectionCardShopComponent self, List<int> buyList, List<int> sellList)
		{
			<RequestCultivateCardTrade>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.buyList = buyList;
			obj.sellList = sellList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestCultivateCardTrade>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestPvpArenaCardTrade>d__34))]
		private unsafe static ETTask<bool> RequestPvpArenaCardTrade(this ReflectionCardShopComponent self, List<int> buyList, List<int> sellList)
		{
			<RequestPvpArenaCardTrade>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.buyList = buyList;
			obj.sellList = sellList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestPvpArenaCardTrade>d__34*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestReflectionCardRefresh>d__35))]
		public unsafe static ETTask<bool> RequestReflectionCardRefresh(this ReflectionCardShopComponent self, int instanceID)
		{
			<RequestReflectionCardRefresh>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.instanceID = instanceID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestReflectionCardRefresh>d__35*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestReflectionCardRefresh>d__36))]
		public unsafe static ETTask<bool> RequestReflectionCardRefresh(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestReflectionCardRefresh>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestReflectionCardRefresh>d__36*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCardRefresh>d__37))]
		private unsafe static ETTask<bool> RequestCultivateCardRefresh(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestCultivateCardRefresh>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestCultivateCardRefresh>d__37*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCardRefresh>d__38))]
		private unsafe static ETTask<bool> RequestCultivateCardRefresh(this ReflectionCardShopComponent self, int instanceId)
		{
			<RequestCultivateCardRefresh>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.instanceId = instanceId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestCultivateCardRefresh>d__38*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestPvpArenaCardRefresh>d__39))]
		private unsafe static ETTask<bool> RequestPvpArenaCardRefresh(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestPvpArenaCardRefresh>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestPvpArenaCardRefresh>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestPvpArenaCardRefresh>d__40))]
		private unsafe static ETTask<bool> RequestPvpArenaCardRefresh(this ReflectionCardShopComponent self, int instanceId)
		{
			<RequestPvpArenaCardRefresh>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.instanceId = instanceId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestPvpArenaCardRefresh>d__40*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestReflectionCardUpgrade>d__41))]
		public unsafe static ETTask<bool> RequestReflectionCardUpgrade(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestReflectionCardUpgrade>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestReflectionCardUpgrade>d__41*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCardUpgrade>d__42))]
		private unsafe static ETTask<bool> RequestCultivateCardUpgrade(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestCultivateCardUpgrade>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestCultivateCardUpgrade>d__42*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestPvpArenaCardUpgrade>d__43))]
		private unsafe static ETTask<bool> RequestPvpArenaCardUpgrade(this ReflectionCardShopComponent self, ReflectionShopCardData data)
		{
			<RequestPvpArenaCardUpgrade>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReflectionCardShopComponentSystem.<RequestPvpArenaCardUpgrade>d__43*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).CrossDomainComp())).GetComponent<ReflectionCardShopComponent>();
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationArchiveComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationBattleComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationCacheComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationCheckerComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationNetworkComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationScheduleComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationScriptComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationSettlementComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationSnapshotComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this CultivationStoryComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(2));
		}

		public static ReflectionCardShopComponent ReflectionCardShopComp(this PVPArenaComponent self)
		{
			return ((SystemDomainComponent)(((Entity)(self)).SystemDomainComp())).GetCrossComponent<ReflectionCardShopComponent>((ESystemDomainType)(5));
		}
	}
}
