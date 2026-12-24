namespace VGame.YIUI.CultivationSurvey
{
	public sealed class TargetTaskItem : TargetTaskItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnClose>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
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

		private readonly int ShowAnimHash = Animator.StringToHash((string)("Show"));

		private readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		public void UpdateData(TargetTaskItemData data)
		{
			int num = 0;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ad;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_00ad;
				case 2:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((GameObject)(((UnityEngine.Component)(((TargetTaskItemBase)(this)).u_ComImg_CompletedRectTransform)).gameObject)).SetActive(((data.Finished ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(((TargetTaskItemBase)(this)).u_ComTxt_ClueTextMeshProUGUI)).text = (string)(data.TaskDescription);
						((TMP_Text)(((TargetTaskItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Concat((data.CurrentProgress), (string)("/"), (data.MaxProgress)));
						return;
					}
					IL_00ad:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 2;
					continue;
				}
				((UIDataValueBase<bool>)(((TargetTaskItemBase)(this)).u_DataFinished)).SetValue(((data.Finished ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
				UIStateBinder uIStateBinder4 = ((TargetTaskItemBase)(this)).u_ComClueStates;
				if (!data.Finished)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 1;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 3;
				}
			}
		}

		public float GetHeight(string text)
		{
			return ((TMP_Text)(((TargetTaskItemBase)(this)).u_ComTxt_ClueTextMeshProUGUI)).GetPreferredValues((string)(text), (-749748931), (1745069271)).y;
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnClose>d__9))]
		public unsafe ETTask OnClose()
		{
			<OnClose>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
