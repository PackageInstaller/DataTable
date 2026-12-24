namespace VGame.YIUI.Dorm
{
	public sealed class btnItem : btnItemBase, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideAnim>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public btnItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				btnItem btnItem2 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((btnItemBase)(btnItem2)).u_ComBtnItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0062:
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

		private ESystemType _systemType;

		private Action<ESystemType> _action;

		public void UpdateInfo(ESystemType eSystemType, Action<ESystemType> action)
		{
			int num = 2;
			string text = default;
			CSystemOpenConf cSystemOpenConf = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).NameTextID), (((byte)(0))) != 0);
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((TMP_Text)(((btnItemBase)(this)).u_ComCommentTextMeshProUGUI)).text = (string)(text);
					return;
				}
				_systemType = eSystemType;
				_action = action;
				cSystemOpenConf = ((TbSystemOpenConf)(((Tables)(CfgManager.tables)).TbSystemOpenConf)).Get((ESystemType)((int)_systemType));
				if (cSystemOpenConf == null)
				{
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventClickSelectAction()
		{
			int num = 2;
			Action<ESystemType> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_systemType);
					return;
				}
				Action<ESystemType> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		public void OnRelease()
		{
		}

		[AsyncStateMachine(typeof(<HideAnim>d__5))]
		public unsafe ETTask HideAnim()
		{
			<HideAnim>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
