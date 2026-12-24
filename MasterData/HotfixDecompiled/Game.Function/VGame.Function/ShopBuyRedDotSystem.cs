namespace VGame.Function
{
	[FriendOf(typeof(ShopBuyRedDotComponent))]
	public static class ShopBuyRedDotSystem
	{
		[EntitySystem]
		public class VGame_Model_ShopBuyRedDotComponent_AwakeSystem : AwakeSystem<ShopBuyRedDotComponent>
		{
			protected override void Awake(ShopBuyRedDotComponent self)
			{
				ShopBuyRedDotSystem.Awake((ShopBuyRedDotComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_ShopBuyRedDotComponent_DestroySystem : DestroySystem<ShopBuyRedDotComponent>
		{
			protected override void Destroy(ShopBuyRedDotComponent self)
			{
				ShopBuyRedDotSystem.Destroy((ShopBuyRedDotComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClearIfUnaffordable>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardShopComponent shop;

			public ShopBuyRedDotComponent self;

			private int <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((ReflectionCardShopComponent)(shop)).GetShopType() != (EReflectionCardShopType)(1))
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							if (ShopBuyRedDotSystem.CanAffordAny((ReflectionCardShopComponent)(shop)))
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							if (shop == null)
							{
								break;
							}
							num2 = 7;
							continue;
						case 2:
						{
							ShopBuyRedDotSystem.SetShowing((ShopBuyRedDotComponent)(self), (((byte)(0))) != 0);
							<token>5__2 = (self.SuppressToken += 1);
							self.SuppressPush = (byte)(1) != 0;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_SetRedDotCount evt_SetRedDotCount = new Evt_SetRedDotCount
							{
								Key = 23,
								Count = 0
							};
							TraceRt.ViewEnter((405968469));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b5;
						}
						case 1:
							if (self.SuppressToken == <token>5__2)
							{
								num2 = 6;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						case 8:
							((ETTask)(eTTask)).GetResult();
							if (((Entity)(self)).IsDisposed)
							{
								break;
							}
							num2 = 1;
							continue;
						case 6:
							{
								self.SuppressPush = (byte)(0) != 0;
								break;
							}
							IL_00b5:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const string StorageKey = "ShopBuyRedDot";

		private const int SuppressPushMs = 1000;

		[EntitySystem]
		private static void Awake(this ShopBuyRedDotComponent self)
		{
			self.Store = new ShopBuyRedDotStore();
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationPointsChanged>)(new Action<Evt_CultivationPointsChanged>(self.OnCultivationPointsChanged)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this ShopBuyRedDotComponent self)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationPointsChanged>)(new Action<Evt_CultivationPointsChanged>(self.OnCultivationPointsChanged)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private unsafe static void OnCultivationPointsChanged(this ShopBuyRedDotComponent self, Evt_CultivationPointsChanged evt)
		{
			ReflectionCardShopComponent reflectionCardShopComponent = default;
						goto __obf_state_138_default;
			__obf_state_138_default:
				reflectionCardShopComponent = ((Entity)(((Entity)(self)).ClientScene())).ReflectionCardShopComp();
				if (reflectionCardShopComponent == null)
				{
					return;
				}
				goto __obf_state_138_4;
			__obf_state_138_0:
				((ReflectionCardShopComponent)(reflectionCardShopComponent)).SetShopPoints((((Evt_CultivationPointsChanged*)((nint)(&evt)))->ChangeInfo.NextPoints));
				if (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopCards() != null)
				{
					goto __obf_state_138_2;
				}
				return;
			__obf_state_138_2:
				if (!((ShopBuyRedDotComponent)(self)).IsShowing())
				{
					return;
				}
				goto __obf_state_138_3;
			__obf_state_138_4:
				if (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() != (EReflectionCardShopType)(1))
				{
					return;
				}
				goto __obf_state_138_0;
			__obf_state_138_3:
				((ETTask)(((ShopBuyRedDotComponent)(self)).ClearIfUnaffordable((ReflectionCardShopComponent)(reflectionCardShopComponent)))).Coroutine();
				return;


		}

		public static int ResolveDisplayCount(this ShopBuyRedDotComponent self, int key, int count)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!self.Store.Showing) ? 3 : 6);
					continue;
				case 3:
					return 0;
				case 1:
					num = ((!self.SuppressPush) ? 0 : 7);
					continue;
				case 0:
					ShopBuyRedDotSystem.SetShowing((ShopBuyRedDotComponent)(self), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return 1;
				case 2:
					ShopBuyRedDotSystem.EnsureLoaded((ShopBuyRedDotComponent)(self));
					num = ((count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 4);
					continue;
				case 7:
					self.SuppressPush = (byte)(0) != 0;
					return ExprUtility.Multiply((-1691519837), (0));
				case 6:
					return 1;
				}
				if (key != 23)
				{
					return count;
				}
				num = 2;
			}
		}

		public static bool IsShowing(this ShopBuyRedDotComponent self)
		{
			ShopBuyRedDotSystem.EnsureLoaded((ShopBuyRedDotComponent)(self));
			return self.Store.Showing;
		}

		[AsyncStateMachine(typeof(<ClearIfUnaffordable>d__7))]
		public unsafe static ETTask ClearIfUnaffordable(this ShopBuyRedDotComponent self, ReflectionCardShopComponent shop)
		{
			<ClearIfUnaffordable>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.shop = shop;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShopBuyRedDotSystem.<ClearIfUnaffordable>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool CanAffordAny(ReflectionCardShopComponent shop)
		{
			int num = 3;
			int num2 = default;
			List<ReflectionShopCardData> list = default;
			int num3 = default;
			ReflectionShopCardData reflectionShopCardData = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((num2 < list.Count) ? 0 : 5);
					break;
				default:
					list = ((ReflectionCardShopComponent)(shop)).GetShopCards();
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_011b;
				case 1:
					num3 = ((ReflectionCardShopComponent)(shop)).GetShopPoints();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0138;
				case 4:
					if (list.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_011b;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0138;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					if (num3 >= reflectionShopCardData.Price)
					{
						num = 8;
						break;
					}
					goto IL_0068;
				case 0:
					reflectionShopCardData = list[num2];
					if (reflectionShopCardData != null)
					{
						num = 6;
						break;
					}
					goto IL_0068;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_011b:
					num = 9;
					break;
					IL_0068:
					num = 7;
					break;
					IL_0138:
					num = 2;
					break;
				}
			}
		}

		private static void SetShowing(this ShopBuyRedDotComponent self, bool showing)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					ShopBuyRedDotSystem.EnsureLoaded((ShopBuyRedDotComponent)(self));
					if (self.Store.Showing == showing)
					{
						return;
					}
					break;
				case 0:
					self.Store.Showing = showing;
					ShopBuyRedDotSystem.Save((ShopBuyRedDotComponent)(self));
					return;
				}
				num = 0;
			}
		}

		private static void EnsureLoaded(this ShopBuyRedDotComponent self)
		{
			int num = 3;
			LocalStorageComponent localStorageComponent = default;
			ulong num2 = default;
			ShopBuyRedDotComponent shopBuyRedDotComponent = default;
			ShopBuyRedDotStore store = default;
			ShopBuyRedDotComponent shopBuyRedDotComponent2 = default;
			while (true)
			{
				ShopBuyRedDotComponent shopBuyRedDotComponent3;
				ShopBuyRedDotStore shopBuyRedDotStore;
				switch (num)
				{
				default:
					localStorageComponent = ((Entity)(((Entity)(self)).ClientScene())).LocalStorageComp();
					num2 = ((LocalStorageComponent)(localStorageComponent)).GetAccountUid();
					num = ((num2 == 0L) ? 2 : 4);
					break;
				case 5:
					shopBuyRedDotComponent3 = shopBuyRedDotComponent;
					shopBuyRedDotStore = new ShopBuyRedDotStore();
					goto IL_011d;
				case 4:
					if (self.LoadedUid == num2)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					shopBuyRedDotComponent3 = self;
					shopBuyRedDotStore = ((LocalStorageComponent)(localStorageComponent)).LoadSystemData<ShopBuyRedDotStore>((string)("ShopBuyRedDot"), (((byte)(1))) != 0);
					if (shopBuyRedDotStore == null)
					{
						store = shopBuyRedDotStore;
						shopBuyRedDotComponent = shopBuyRedDotComponent3;
						num = 5;
						break;
					}
					goto IL_011d;
				case 2:
					shopBuyRedDotComponent2 = self;
					if (shopBuyRedDotComponent2.Store != null)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					shopBuyRedDotComponent2.Store = new ShopBuyRedDotStore();
					return;
				case 0:
					shopBuyRedDotComponent.Store = store;
					self.LoadedUid = num2;
					if (!self.PendingSave)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					{
						self.PendingSave = (byte)(0) != 0;
						((LocalStorageComponent)(localStorageComponent)).SaveSystemData((string)("ShopBuyRedDot"), (ShopBuyRedDotStore)(self.Store));
						return;
					}
					IL_011d:
					store = shopBuyRedDotStore;
					shopBuyRedDotComponent = shopBuyRedDotComponent3;
					num = 0;
					break;
				}
			}
		}

		private static void Save(this ShopBuyRedDotComponent self)
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					localStorageComponent = ((Entity)(((Entity)(self)).ClientScene())).LocalStorageComp();
					num = ((((LocalStorageComponent)(localStorageComponent)).GetAccountUid() != 0L) ? 2 : 0);
					break;
				case 0:
					self.PendingSave = (byte)(1) != 0;
					return;
				case 2:
					((LocalStorageComponent)(localStorageComponent)).SaveSystemData((string)("ShopBuyRedDot"), (ShopBuyRedDotStore)(self.Store));
					return;
				}
			}
		}
	}
}
