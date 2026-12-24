namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Btn_Host : Item_Btn_HostBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAsyncAction>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Btn_Host <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Btn_Host item_Btn_Host = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask2 = default;
					ETTask eTTask = default;
					object obj2 = default;
					Func<ETTask> func = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							eTTask = (ETTask)obj2;
							if (eTTask != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 0:
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0145;
						case 4:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						default:
						{
							Func<ETTask> clickAsync = item_Btn_Host._clickAsync;
							if (clickAsync == null)
							{
								func = clickAsync;
								num2 = 5;
							}
							else
							{
								func = clickAsync;
								num2 = 6;
							}
							continue;
						}
						case 6:
							obj = func();
							break;
						case 5:
							{
								obj = null;
								break;
							}
							IL_0145:
							num2 = 1;
							continue;
						}
						obj2 = obj;
						num2 = 2;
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

		private UnityAction _click;

		private Func<ETTask> _clickAsync;

		protected override void OnEventClickAction()
		{
			int num = 0;
			UnityAction unityAction = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					unityAction();
					return;
				}
				UnityAction click = _click;
				if (click == null)
				{
					unityAction = click;
					num = 1;
				}
				else
				{
					unityAction = click;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickAsyncAction>d__3))]
		protected unsafe override ETTask OnEventClickAsyncAction()
		{
			<OnEventClickAsyncAction>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetBtnInteractable(bool interactable)
		{
			((Selectable)(((Item_Btn_HostBase)(this)).u_ComItem_Btn_HostUIButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Item_Btn_HostBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(name);
		}

		public void SetBtnAction(UnityAction action)
		{
			_click = action;
			_clickAsync = null;
		}

		public void SetBtnAudio(int soundId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_Btn_HostBase)(this)).u_ComItem_Btn_HostUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Item_Btn_HostBase)(this)).u_ComItem_Btn_HostUIButton.btnAudioId = soundId;
					return;
				}
				num = 1;
			}
		}

		public void RemoveBtnAction(UnityAction action)
		{
			_click = (UnityAction)Delegate.Remove(_click, action);
			_clickAsync = null;
		}

		public void SetBtnAsyncAction(Func<ETTask> action)
		{
			_click = null;
			_clickAsync = action;
		}

		public void RemoveAllBtnActions()
		{
			_click = null;
			_clickAsync = null;
		}
	}
}
