namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamCharacter : Item_TeamCharacterBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHintAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamCharacter <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamCharacter item_TeamCharacter = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_TeamCharacterBase)(item_TeamCharacter)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamCharacter_Hint"), (((byte)(1))) != 0, (delayFrame), (((byte)(0))) != 0, (1), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0055;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0055:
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
		private struct <PlayShowAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamCharacter <>4__this;

			public int delayFrame;

			public bool isInitHide;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamCharacter item_TeamCharacter = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_TeamCharacterBase)(item_TeamCharacter)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamCharacter_Show"), (((byte)(1))) != 0, (delayFrame), ((isInitHide ? ((byte)1) : ((byte)0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0125;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0125:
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

		private const string AnimShow = "UI_Item_TeamCharacter_Show";

		private const string AnimHint = "UI_Item_TeamCharacter_Hint";

		private const int HintLayer = 1;

		private readonly ETTask[] _showHintTasks = new ETTask[2];

		public bool IsEmpty { get; private set; } = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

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

		public void Empty()
		{
			((Item_TeamCharacter)(this)).IsEmpty = (((byte)(1))) != 0;
			((Item_TeamCharacterBase)(this)).ApplyStateIsEmpty((Item_TeamCharacterBase.EIsEmpty)(0));
		}

		public void SetData(int vTypeId, bool dancePerformance)
		{
			int num = 1;
			Item_TeamCharacter item_TeamCharacter3 = default;
			Item_TeamCharacter item_TeamCharacter = default;
			int num2 = default;
			while (true)
			{
				Item_TeamCharacter item_TeamCharacter2;
				int num3;
				switch (num)
				{
				case 3:
					item_TeamCharacter2 = item_TeamCharacter3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ee;
				case 0:
					item_TeamCharacter2 = item_TeamCharacter3;
					num3 = 0;
					goto IL_00ee;
				case 2:
					{
						((Item_TeamCharacterBase)(item_TeamCharacter)).ApplyStateIsChampion((Item_TeamCharacterBase.EIsChampion)(num2));
						return;
					}
					IL_00ee:
					num2 = num3;
					item_TeamCharacter = item_TeamCharacter2;
					num = 2;
					continue;
				}
				((Item_TeamCharacter)(this)).IsEmpty = (((byte)(0))) != 0;
				((Item_TeamCharacterBase)(this)).ApplyStateIsEmpty((Item_TeamCharacterBase.EIsEmpty)(ExprUtility.Xor((-2097817526), (-2097817525))));
				((ETTask)(((Image)(((Item_TeamCharacterBase)(this)).u_ComImg_CharacterImage)).SetCharacterIconByID((vTypeId), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
				if (!dancePerformance)
				{
					item_TeamCharacter3 = this;
					num = 3;
				}
				else
				{
					item_TeamCharacter3 = this;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__15))]
		public unsafe ETTask PlayShowAsync(int delayFrame = 0, bool isInitHide = false)
		{
			<PlayShowAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.isInitHide = isInitHide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHintAsync>d__16))]
		public unsafe ETTask PlayHintAsync(int delayFrame = 0)
		{
			<PlayHintAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask PlayShowAndHintAsync(int delayFrame = 0, bool isInitHide = false)
		{
			_showHintTasks[ExprUtility.Multiply((-1691519837), (0))] = ((Item_TeamCharacter)(this)).PlayShowAsync((delayFrame), ((isInitHide ? ((byte)1) : ((byte)0))) != 0);
			_showHintTasks[1] = ((Item_TeamCharacter)(this)).PlayHintAsync((delayFrame));
			return ETTaskHelper.WaitAll((_showHintTasks));
		}
	}
}
