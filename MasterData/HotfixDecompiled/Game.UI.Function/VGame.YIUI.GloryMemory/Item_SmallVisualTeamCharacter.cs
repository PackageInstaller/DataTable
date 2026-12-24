namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_SmallVisualTeamCharacter : Item_SmallVisualTeamCharacterBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHintAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SmallVisualTeamCharacter <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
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
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamCharacter)(item_SmallVisualTeamCharacter)).AnimAdapter)).Play((string)("UI_Item_SmallVisualTeamCharacter_Hint"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (delayFrame), (((byte)(0))) != 0, (1), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0088;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0088:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SmallVisualTeamCharacter <>4__this;

			public int delayFrame;

			public bool isInitHide;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamCharacter)(item_SmallVisualTeamCharacter)).AnimAdapter)).Play((string)("UI_Item_SmallVisualTeamCharacter_Show"), (((byte)(1))) != 0, (delayFrame), ((isInitHide ? ((byte)1) : ((byte)0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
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
							IL_008d:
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

		private const string AnimShow = "UI_Item_SmallVisualTeamCharacter_Show";

		private const string AnimHint = "UI_Item_SmallVisualTeamCharacter_Hint";

		private const int HintLayer = 1;

		private readonly ETTask[] _showHintTasks = new ETTask[2];

		private UIAnimationAdapter _animAdapter;

		public bool IsEmpty { get; private set; } = (byte)(1) != 0;

		private UIAnimationAdapter AnimAdapter
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return _animAdapter = ((GameObject)(OwnerGameObject)).GetComponent<UIAnimationAdapter>();
					case 2:
						return _animAdapter;
					}
					num = ((!(UnityEngine.Object)(_animAdapter) != (UnityEngine.Object)(null)) ? 1 : 2);
				}
			}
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

		public void SetData(int vtype, bool isChampion)
		{
			int num = 2;
			Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter3 = default;
			Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter = default;
			int num2 = default;
			while (true)
			{
				Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter2;
				int num3;
				switch (num)
				{
				case 1:
					item_SmallVisualTeamCharacter2 = item_SmallVisualTeamCharacter3;
					num3 = 1;
					goto IL_00db;
				case 3:
					item_SmallVisualTeamCharacter2 = item_SmallVisualTeamCharacter3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				case 0:
					{
						((Item_SmallVisualTeamCharacterBase)(item_SmallVisualTeamCharacter)).ApplyStateIsChampion((Item_SmallVisualTeamCharacterBase.EIsChampion)(num2));
						return;
					}
					IL_00db:
					num2 = num3;
					item_SmallVisualTeamCharacter = item_SmallVisualTeamCharacter2;
					num = 0;
					continue;
				}
				((Item_SmallVisualTeamCharacter)(this)).Empty((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((ETTask)(((Image)(((Item_SmallVisualTeamCharacterBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((vtype), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				if (!isChampion)
				{
					item_SmallVisualTeamCharacter3 = this;
					num = 1;
				}
				else
				{
					item_SmallVisualTeamCharacter3 = this;
					num = 3;
				}
			}
		}

		public void Empty(bool isEmpty)
		{
			int num = 0;
			Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter3 = default;
			Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter = default;
			int num2 = default;
			while (true)
			{
				Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter2;
				int num3;
				switch (num)
				{
				case 2:
					item_SmallVisualTeamCharacter2 = item_SmallVisualTeamCharacter3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006f;
				case 3:
					item_SmallVisualTeamCharacter2 = item_SmallVisualTeamCharacter3;
					num3 = 0;
					goto IL_006f;
				case 1:
					{
						((Item_SmallVisualTeamCharacterBase)(item_SmallVisualTeamCharacter)).ApplyStateIsEmpty((Item_SmallVisualTeamCharacterBase.EIsEmpty)(num2));
						return;
					}
					IL_006f:
					num2 = num3;
					item_SmallVisualTeamCharacter = item_SmallVisualTeamCharacter2;
					num = 1;
					continue;
				}
				((Item_SmallVisualTeamCharacter)(this)).IsEmpty = ((isEmpty ? ((byte)1) : ((byte)0))) != 0;
				if (!isEmpty)
				{
					item_SmallVisualTeamCharacter3 = this;
					num = 2;
				}
				else
				{
					item_SmallVisualTeamCharacter3 = this;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__18))]
		public unsafe ETTask PlayShowAsync(int delayFrame = 0, bool isInitHide = false)
		{
			<PlayShowAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.isInitHide = isInitHide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHintAsync>d__19))]
		public unsafe ETTask PlayHintAsync(int delayFrame = 0)
		{
			<PlayHintAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask PlayShowAndHintAsync(int delayFrame = 0, bool isInitHide = false)
		{
			_showHintTasks[0] = ((Item_SmallVisualTeamCharacter)(this)).PlayShowAsync((delayFrame), ((isInitHide ? ((byte)1) : ((byte)0))) != 0);
			_showHintTasks[1] = ((Item_SmallVisualTeamCharacter)(this)).PlayHintAsync((delayFrame));
			return ETTaskHelper.WaitAll((_showHintTasks));
		}
	}
}
