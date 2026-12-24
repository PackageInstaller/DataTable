namespace VGame.YIUI.CharacterDetails
{
	[FriendOf(typeof(YIUI_CharacterDetailsComponent))]
	public static class YIUI_CharacterDetailsComponentSystem
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public YIUI_CharacterDetailsComponent self;

			internal bool <UpdateCharacterData>b__0(IPCharacterData x)
			{
				return x.IP == ((YIUI_CharacterDetailsComponent)(self)).IPCharacterEnum;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateCharacterData>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_CharacterDetailsComponent self;

			public cfg.ip_character.IPCharacterEnum ip;

			private <>c__DisplayClass0_0 <>8__1;

			private CharacterComponent <characterComponent>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.self = self;
							<characterComponent>5__2 = ((Entity)(<>8__1.self)).CharacterComp();
							Log.Info((string)(ZString.Format((string)("[CharacterDetailsComponentSystem IPCharacterEnum: {0}->{1}]"), (cfg.ip_character.IPCharacterEnum)((int)((YIUI_CharacterDetailsComponent)(<>8__1.self)).IPCharacterEnum), (cfg.ip_character.IPCharacterEnum)((int)ip))));
							((YIUI_CharacterDetailsComponent)(<>8__1.self)).IPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((int)ip);
							eTTask = ((ETTask<bool>)(((CharacterComponent)(<characterComponent>5__2)).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)((YIUI_CharacterDetailsComponent)(<>8__1.self)).IPCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						case 4:
							Log.Error((string)(ZString.Format((string)("[CharacterDetailsComponentSystem GetIPCharacterData: {0}]"), (cfg.ip_character.IPCharacterEnum)((int)((YIUI_CharacterDetailsComponent)(<>8__1.self)).IPCharacterEnum))));
							goto end_IL_0029;
						case 2:
							((ETTask<bool>)(eTTask)).GetResult();
							((YIUI_CharacterDetailsComponent)(<>8__1.self)).IpCharacterData = (IPCharacterData)(((CharacterComponent)(<characterComponent>5__2)).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == ((YIUI_CharacterDetailsComponent)(<>8__1.self)).IPCharacterEnum))));
							if (((YIUI_CharacterDetailsComponent)(<>8__1.self)).IpCharacterData == null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0029;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						}
						num2 = 2;
						continue;
						end_IL_0029:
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
					<>8__1 = null;
					<characterComponent>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<characterComponent>5__2 = null;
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

		[AsyncStateMachine(typeof(<UpdateCharacterData>d__0))]
		public unsafe static ETTask UpdateCharacterData(this YIUI_CharacterDetailsComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			<UpdateCharacterData>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
