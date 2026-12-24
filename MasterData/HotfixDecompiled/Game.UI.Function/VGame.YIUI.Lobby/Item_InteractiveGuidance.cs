namespace VGame.YIUI.Lobby
{
	public sealed class Item_InteractiveGuidance : Item_InteractiveGuidanceBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCollectItemAction>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_InteractiveGuidance <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_InteractiveGuidance item_InteractiveGuidance = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						case 5:
							DisplayCameraUtil.JumpToSlot((num3));
							goto IL_007a;
						case 3:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a2;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (((Item_InteractiveGuidance)(item_InteractiveGuidance)).TryGetJumpableTargetSlot(out num3))
							{
								num2 = 5;
								continue;
							}
							goto IL_007a;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a2:
							num2 = 0;
							continue;
							IL_007a:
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
		private struct <PlayAllAnimByEvent>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d1;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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
		private struct <PlayHideAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_InteractiveGuidance <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_InteractiveGuidance item_InteractiveGuidance = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(item_InteractiveGuidance)).PlayAnimation((string)("UI_Item_InteractiveGuidance_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ff;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if ((UnityEngine.Object)(item_InteractiveGuidance.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (version == item_InteractiveGuidance._animVersion)
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ff;
						case 5:
							{
								item_InteractiveGuidance._hiding = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								((GameObject)(item_InteractiveGuidance.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_00ff:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_InteractiveGuidance <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_InteractiveGuidance item_InteractiveGuidance = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (version != item_InteractiveGuidance._animVersion)
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c9;
						default:
							item_InteractiveGuidance._selfActivating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((GameObject)(item_InteractiveGuidance.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							item_InteractiveGuidance._selfActivating = (byte)(0) != 0;
							eTTask = ((ETTask)(((UIBase)(item_InteractiveGuidance)).PlayAnimation((string)("UI_Item_InteractiveGuidance_Show"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01c9;
						case 5:
							if (!(UnityEngine.Object)(item_InteractiveGuidance.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							{
								((ETTask)(((UIBase)(item_InteractiveGuidance)).PlayAnimation((string)("UI_Item_InteractiveGuidance_Loop_Arrow"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
								break;
							}
							IL_01c9:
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

		private const string ShowAnimName = "UI_Item_InteractiveGuidance_Show";

		private const string LoopArrowAnimName = "UI_Item_InteractiveGuidance_Loop_Arrow";

		private const string HideAnimName = "UI_Item_InteractiveGuidance_Hide";

		private EGuidanceTarget _target;

		private string _iconName;

		private bool _iconApplied;

		private int _animVersion;

		private bool _hiding;

		private bool _selfActivating;

		protected override void Initialize()
		{
			LobbyAvatarCameraGuideHold.RegisterInteractionGuidanceItemRoot((Transform)(OwnerRectTransform));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_823_default;
			__obf_state_823_0:
				if (!_hiding)
				{
					goto __obf_state_823_4;
				}
				return;
			__obf_state_823_2:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_823_1;
				}
				return;
			__obf_state_823_default:
				if (_selfActivating)
				{
					return;
				}
				goto __obf_state_823_2;
			__obf_state_823_1:
				if (((GameObject)(OwnerGameObject)).activeSelf)
				{
					goto __obf_state_823_0;
				}
				return;
			__obf_state_823_4:
				((ETTask)(((Item_InteractiveGuidance)(this)).PlayShowAsync((_animVersion += 1)))).Coroutine();
				return;


		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			LobbyAvatarCameraGuideHold.UnregisterInteractionGuidanceItemRoot((Transform)(OwnerRectTransform));
		}

		[AsyncStateMachine(typeof(<OnEventClickCollectItemAction>d__14))]
		protected unsafe override ETTask OnEventClickCollectItemAction()
		{
			<OnEventClickCollectItemAction>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetTarget(EGuidanceTarget target)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					_target = target;
					num = ((target == (EGuidanceTarget)(1)) ? 1 : 0);
					break;
				case 0:
					if (target != (EGuidanceTarget)2)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					((Item_InteractiveGuidanceBase)(this)).ApplyStateArrowDirection((Item_InteractiveGuidanceBase.EArrowDirection)(0));
					return;
				case 2:
					((Item_InteractiveGuidanceBase)(this)).ApplyStateArrowDirection((Item_InteractiveGuidanceBase.EArrowDirection)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			}
		}

		public unsafe void Refresh()
		{
			int num2 = default;
			bool flag = default;
						goto __obf_state_824_default;
			__obf_state_824_0:
				((Item_InteractiveGuidance)(this)).ApplyIcon((num2));
				goto IL_0022;
			__obf_state_824_default:
				flag = ((Item_InteractiveGuidance)(this)).TryGetJumpableTargetSlot(out num2);
				if (flag)
				{
					goto __obf_state_824_0;
				}
				goto IL_0022;
			__obf_state_824_2:
				{
					((Item_InteractiveGuidance)(this)).ApplyVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_824_2;


		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__17))]
		protected unsafe override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayAllAnimByEvent>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyVisible(bool visible)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!_hiding)
					{
						return;
					}
					goto IL_00c3;
				case 2:
					if (!((GameObject)(OwnerGameObject)).activeSelf)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					_hiding = (byte)(0) != 0;
					((ETTask)(((Item_InteractiveGuidance)(this)).PlayShowAsync((num2)))).Coroutine();
					return;
				case 0:
					num = (((GameObject)(OwnerGameObject)).activeInHierarchy ? 6 : 8);
					break;
				case 5:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 3;
						break;
					}
					goto IL_00c3;
				default:
					num2 = (_animVersion += 1);
					num = (visible ? 5 : 2);
					break;
				case 4:
					if (_hiding)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 6:
					{
						_hiding = (byte)(1) != 0;
						((ETTask)(((Item_InteractiveGuidance)(this)).PlayHideAsync((num2)))).Coroutine();
						return;
					}
					IL_00c3:
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__19))]
		private unsafe ETTask PlayShowAsync(int version)
		{
			<PlayShowAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAsync>d__20))]
		private unsafe ETTask PlayHideAsync(int version)
		{
			<PlayHideAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe bool TryGetJumpableTargetSlot(out int slotIndex)
		{
			int num = 2;
			EGuidanceTarget target = default;
			while (true)
			{
				switch (num)
				{
				default:
					target = _target;
					num = ((target == (EGuidanceTarget)(1)) ? 4 : 1);
					break;
				case 1:
					num = ((target == (EGuidanceTarget)2) ? 3 : 0);
					break;
				case 4:
					return DisplayCameraUtil.TryGetJumpableFlowSlot<LobbyActivityPerformanceFlow>(out slotIndex);
				case 3:
					return DisplayCameraUtil.TryGetJumpableFlowSlot<LobbyPersonalStoryAvatarFlow>(out slotIndex);
				case 0:
					slotIndex = -1;
					return (byte)(0) != 0;
				}
			}
		}

		private void ApplyIcon(int avatarSlotIndex)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_iconApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_iconName = text;
					num = ((!string.IsNullOrEmpty(text)) ? 1 : 3);
					break;
				default:
					text = LobbyAvatarCameraGuideHold.GetSlotGuideIconName((avatarSlotIndex));
					if (_iconApplied)
					{
						num = 2;
						break;
					}
					goto IL_0074;
				case 2:
					if (_iconName == text)
					{
						return;
					}
					goto IL_0074;
				case 3:
					Log.Warning((string)(ZString.Format((string)("[Item_InteractiveGuidance] 未找到 AvatarGuideIcon slot:{0}"), (avatarSlotIndex))));
					((Behaviour)(((Item_InteractiveGuidanceBase)(this)).u_ComIconImage)).enabled = (((byte)(0))) != 0;
					return;
				case 1:
					{
						((Behaviour)(((Item_InteractiveGuidanceBase)(this)).u_ComIconImage)).enabled = (((byte)(1))) != 0;
						((ETTask)(((Image)(((Item_InteractiveGuidanceBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_0074:
					num = 4;
					break;
				}
			}
		}
	}
}
