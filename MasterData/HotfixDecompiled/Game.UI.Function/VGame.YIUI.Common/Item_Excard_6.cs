namespace VGame.YIUI.Common
{
	public sealed class Item_Excard_6 : Item_Excard_6Base
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Excard_6 <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Excard_6 item_Excard_ = <>4__this;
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
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_Excard_6Base)(item_Excard_)).u_ComItem_Excard_6Animator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		private Transform _nodeSelected;

		private Transform _nodeNormal;

		private Transform _nodeNone;

		private Transform _nodeLock;

		private Transform _nodeNoneMask;

		private bool _selected;

		public bool Selected => _selected;

		protected override void Initialize()
		{
			_nodeNone = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("None"));
			_nodeLock = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("Lock"));
			_nodeSelected = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("Selected"));
			_nodeNormal = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("Normal"));
			_nodeNoneMask = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("MaskNone"));
		}

		public void SetCardState(int stateIndex)
		{
			int num = 16;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(_nodeNormal)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(_nodeLock)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00e2;
				case 4:
					if ((UnityEngine.Object)(_nodeLock) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00e2;
				case 13:
					if ((UnityEngine.Object)(_nodeNoneMask) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_014a;
				case 17:
					((GameObject)(((UnityEngine.Component)(_nodeSelected)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 9:
					((GameObject)(((UnityEngine.Component)(_nodeSelected)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01e9;
				case 0:
					((GameObject)(((UnityEngine.Component)(_nodeNoneMask)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_014a;
				case 15:
					((GameObject)(((UnityEngine.Component)(_nodeNone)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 11:
					if ((UnityEngine.Object)(_nodeNone) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0248;
				case 5:
					if ((UnityEngine.Object)(_nodeNone) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(_nodeLock)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 7:
					if ((UnityEngine.Object)(_nodeSelected) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_01e9;
				case 8:
					if ((UnityEngine.Object)(_nodeNormal) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
					_selected = stateIndex == 3;
					if ((UnityEngine.Object)(_nodeNormal) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0165;
				case 14:
					if ((UnityEngine.Object)(_nodeSelected) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 10:
					((GameObject)(((UnityEngine.Component)(_nodeNormal)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0165;
				case 12:
					((GameObject)(((UnityEngine.Component)(_nodeNone)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0248;
				case 3:
					{
						if ((UnityEngine.Object)(_nodeLock) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					}
					IL_00e2:
					num = 7;
					break;
					IL_0165:
					num = 11;
					break;
					IL_014a:
					switch (stateIndex)
					{
					default:
						return;
					case 1:
						num = 5;
						break;
					case 2:
						num = 3;
						break;
					case 0:
						num = 8;
						break;
					case 3:
						num = 14;
						break;
					}
					break;
					IL_0248:
					num = 4;
					break;
					IL_01e9:
					num = 13;
					break;
				}
			}
		}

		public void SetSelected(bool isSelected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(_nodeSelected)).gameObject)).SetActive(((_selected ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				_selected = isSelected;
				if ((UnityEngine.Object)(_nodeSelected) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void ToggleSelected()
		{
			((Item_Excard_6)(this)).SetSelected(((((_selected ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public ETTask OnCloseTween()
		{
			return ((Animator)(((Item_Excard_6Base)(this)).u_ComItem_Excard_6Animator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__13))]
		public unsafe ETTask OnOpenTween()
		{
			<OnOpenTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
