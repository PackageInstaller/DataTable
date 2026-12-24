namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/TaskEvent/点击 【Click String】 UITaskEventBindClickString")]
	public class UITaskEventBindClickString : UITaskEventBindClick
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnUIEvent>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UITaskEventBindClickString <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UITaskEventBindClickString uITaskEventBindClickString = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uITaskEventBindClickString.m_UIEvent.InvokeAsync(uITaskEventBindClickString.m_ExtraParam).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private string m_ExtraParam;

		[NonSerialized]
		private new List<EUIEventParamType> m_BaseFilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1329))
			{
				return WrappersManagerImpl.GetPatch(1329).__Gen_Wrap_274(this);
			}
			return m_BaseFilterParamType;
		}

		[AsyncStateMachine(typeof(<OnUIEvent>d__3))]
		protected override ETTask OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1330))
			{
				return WrappersManagerImpl.GetPatch(1330).__Gen_Wrap_275(this, eventData);
			}
			<OnUIEvent>d__3 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public List<EUIEventParamType> <>iFixBaseProxy_GetFilterParamType()
		{
			return base.GetFilterParamType();
		}

		public ETTask <>iFixBaseProxy_OnUIEvent(PointerEventData P0)
		{
			return base.OnUIEvent(P0);
		}
	}
}
