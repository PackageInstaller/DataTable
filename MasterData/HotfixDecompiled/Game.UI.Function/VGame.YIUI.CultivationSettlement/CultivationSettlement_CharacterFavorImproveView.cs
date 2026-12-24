namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_CharacterFavorImproveView : CultivationSettlement_CharacterFavorImproveViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_CharacterFavorImproveView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_CharacterFavorImproveView cultivationSettlement_CharacterFavorImproveView = <>4__this;
				try
				{
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						yIUI_CultivationSettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_016a;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((CultivationSettlement_CharacterFavorImproveView)(cultivationSettlement_CharacterFavorImproveView)).<>n__1());
								list.Add(((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).PlayPendingCloseTween());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_016a;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_016a:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01af;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01af:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlement_CharacterFavorImproveView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CultivationSettlement_CharacterFavorImproveView cultivationSettlement_CharacterFavorImproveView = <>4__this;
				bool flag;
				try
				{
					int num = 7;
					CultivationCycleSettleData cultivationCycleSettleData2 = default;
					int num2 = default;
					CultivationSettlement_CharacterFavorItem cultivationSettlement_CharacterFavorItem = default;
					CultivationSettleFavorData cultivationSettleFavorData = default;
					List<CultivationSettleFavorData> list = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						default:
						{
							CultivationCycleSettleData cultivationCycleSettleData = ((CultivationSettlementComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp())).GetCycleData();
							if (cultivationCycleSettleData == null)
							{
								cultivationCycleSettleData2 = cultivationCycleSettleData;
								num = 14;
							}
							else
							{
								cultivationCycleSettleData2 = cultivationCycleSettleData;
								num = 5;
							}
							continue;
						}
						case 2:
							num2 = 0;
							goto IL_00b5;
						case 3:
							((GameObject)(cultivationSettlement_CharacterFavorItem.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							goto IL_023c;
						case 10:
							num2 += 1;
							goto IL_00b5;
						case 11:
							if (((CultivationSettlement_CharacterFavorImproveViewBase)(cultivationSettlement_CharacterFavorImproveView)).CultivationSettlement_CharacterFavorItemList != null)
							{
								num = 2;
								continue;
							}
							goto IL_0192;
						case 5:
							obj = cultivationCycleSettleData2.CharacterFavorList;
							goto IL_0264;
						case 13:
							if (!((GameObject)(cultivationSettlement_CharacterFavorItem.OwnerGameObject)).activeSelf)
							{
								num = 3;
								continue;
							}
							goto IL_023c;
						case 8:
							if ((UnityEngine.Object)(cultivationSettlement_CharacterFavorItem.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num = 13;
								continue;
							}
							goto IL_023c;
						case 0:
							cultivationSettlement_CharacterFavorImproveView._shownCardIndexes.Add(num2);
							((CultivationSettlement_CharacterFavorItem)(cultivationSettlement_CharacterFavorItem)).SetItemData((CultivationSettleFavorData)(cultivationSettleFavorData));
							goto IL_01e2;
						case 12:
							list = (List<CultivationSettleFavorData>)obj2;
							cultivationSettlement_CharacterFavorImproveView._shownCardIndexes.Clear();
							if (list != null)
							{
								num = 11;
								continue;
							}
							goto IL_0192;
						case 14:
							obj = null;
							goto IL_0264;
						case 4:
							if (num2 < list.Count)
							{
								num = 6;
								continue;
							}
							goto IL_0192;
						case 6:
							cultivationSettlement_CharacterFavorItem = ((CultivationSettlement_CharacterFavorImproveViewBase)(cultivationSettlement_CharacterFavorImproveView)).CultivationSettlement_CharacterFavorItemList[num2];
							cultivationSettleFavorData = list[num2];
							if (cultivationSettlement_CharacterFavorItem != null && cultivationSettleFavorData != null)
							{
								num = 8;
								continue;
							}
							goto IL_01e2;
						case 9:
							if (num2 < ((CultivationSettlement_CharacterFavorImproveViewBase)(cultivationSettlement_CharacterFavorImproveView)).CultivationSettlement_CharacterFavorItemList.Count)
							{
								num = 4;
								continue;
							}
							goto IL_0192;
						case 1:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0192:
							num = 1;
							continue;
							IL_023c:
							num = 0;
							continue;
							IL_01e2:
							num = 10;
							continue;
							IL_00b5:
							num = 9;
							continue;
							IL_0264:
							obj2 = obj;
							num = 12;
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
		private struct <OnOpenTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_CharacterFavorImproveView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_CharacterFavorImproveView cultivationSettlement_CharacterFavorImproveView = <>4__this;
				try
				{
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent = default;
					ETTask item = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30189), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
						yIUI_CultivationSettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
						item = ((CultivationSettlement_CharacterFavorImproveView)(cultivationSettlement_CharacterFavorImproveView)).<>n__0();
						((ETTask)(((CultivationSettlement_CharacterFavorImproveView)(cultivationSettlement_CharacterFavorImproveView)).PlayCardShowSoundsAsync())).Coroutine();
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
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
								list.Add(item);
								list.Add(((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).PlayPendingBgShow());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01b8;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b8;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01b8:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01fd;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01fd:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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
		private struct <PlayCardShowSoundsAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_CharacterFavorImproveView <>4__this;

			private int <version>5__2;

			private int <i>5__3;

			private int <targetFrame>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_CharacterFavorImproveView cultivationSettlement_CharacterFavorImproveView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 9);
					int num5 = default;
					int num4 = default;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							if (<version>5__2 != cultivationSettlement_CharacterFavorImproveView._cardSoundVersion)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							break;
						case 10:
							if (!(UnityEngine.Object)(cultivationSettlement_CharacterFavorImproveView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 12;
								break;
							}
							goto end_IL_0037;
						case 4:
							num5 = cultivationSettlement_CharacterFavorImproveView._shownCardIndexes[<i>5__3];
							if (num5 >= 0)
							{
								num2 = 8;
								break;
							}
							goto IL_009d;
						case 11:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30190), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							num4 = <targetFrame>5__4;
							goto IL_009d;
						case 8:
							if (num5 < CardShowFrames.Length)
							{
								num2 = 5;
								break;
							}
							goto IL_009d;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_015d;
						default:
							<version>5__2 = (cultivationSettlement_CharacterFavorImproveView._cardSoundVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							num4 = 0;
							<i>5__3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0354;
						case 5:
							<targetFrame>5__4 = CardShowFrames[num5];
							num3 = ExprUtility.Divide(((<targetFrame>5__4 - num4) * ExprUtility.Multiply((654786763), (-1431824712))), (0x23965891 ^ 597055631));
							if (num3 > 0)
							{
								num2 = 2;
								break;
							}
							goto IL_015d;
						case 1:
						{
							int num6 = <i>5__3;
							<i>5__3 = ExprUtility.Add((num6), (1));
							goto IL_0354;
						}
						case 7:
							if (<i>5__3 < cultivationSettlement_CharacterFavorImproveView._shownCardIndexes.Count)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 12:
							if (!((UIBase)(cultivationSettlement_CharacterFavorImproveView)).ActiveSelf)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							break;
						case 2:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((num3), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_00c9;
							}
							IL_009d:
							num2 = 1;
							break;
							IL_0354:
							num2 = 7;
							break;
							IL_015d:
							num2 = 13;
							break;
							IL_00c9:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0037:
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

		private const int Play_ui_system_script_common_end_charrapport = 30189;

		private const int Play_ui_system_script_common_end_charsheet = 30190;

		private static readonly int[] CardShowFrames;

		private readonly List<int> _shownCardIndexes = new List<int>();

		private int _cardSoundVersion;

		protected override void Initialize()
		{
			switch (0)
			{
			default:
			{
				List<CultivationSettlement_CharacterFavorItem>.Enumerator enumerator = ((CultivationSettlement_CharacterFavorImproveViewBase)(this)).CultivationSettlement_CharacterFavorItemList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((UIBase)(enumerator.Current)).SetActive((((byte)(0))) != 0);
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

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__7))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCardShowSoundsAsync>d__8))]
		private unsafe ETTask PlayCardShowSoundsAsync()
		{
			<PlayCardShowSoundsAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenStart()
		{
			_cardSoundVersion = ExprUtility.Add((_cardSoundVersion), (1));
			((BaseView)(this)).OnCloseTweenStart();
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		static CultivationSettlement_CharacterFavorImproveView()
		{
			int[] array = new int[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BE2322A41387AF852D9ADD37009D2DF530AA4864B15984E1ED199192D7B2F12B), 16, 92, -629396924);
			CardShowFrames = array;
		}
	}
}
