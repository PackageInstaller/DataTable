namespace VGame.YIUI.BattleSkill
{
	[PanelEvent]
	public sealed class BattleSkillPanel : BattleSkillPanelBase, IYIUIOpen<int, (int skillId, int skillLv), int>, IYIUIOpen, IYIUIOpen<int, (int skillId, int skillLv), int, BattleSkillType, Vector2_Int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int logicId;

			public BattleSkillPanel <>4__this;

			public int op;

			public (int skillId, int skillLv) skillData;

			public BattleSkillType skillType;

			public Vector2_Int vector2_Int;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSkillPanel battleSkillPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					BattleSkillItemBelong battleSkillItemBelong = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							if (battleSkillItemBelong == (BattleSkillItemBelong)2)
							{
								goto IL_009a;
							}
							num2 = 8;
							continue;
						case 5:
							flag = (byte)(1) != 0;
							break;
						case 8:
							((BattleSkillGroup)(((BattleSkillPanelBase)(battleSkillPanel)).u_UIBattleSkillGroupRight)).AddSkillItem((BattleSkillItemBelong)((int)battleSkillItemBelong), (op), (skillData), (logicId), (BattleSkillType)((int)skillType), (vector2_Int));
							goto IL_0261;
						case 3:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((153201049));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							num2 = ((battleWorldSnapshot == null) ? 13 : 6);
							continue;
						}
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0126;
						case 4:
							if (battleSkillItemBelong != (BattleSkillItemBelong)(1))
							{
								num2 = 10;
								continue;
							}
							goto IL_009a;
						case 11:
							flag = (byte)(1) != 0;
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						default:
							num2 = ((logicId == 0) ? 11 : 3);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							battleSkillItemBelong = UIItemBelongHelper.DetermineBattleSkillItemBelong((BattleWorldSnapshot)(battleWorldSnapshot), (logicId));
							num2 = ((battleSkillItemBelong != (BattleSkillItemBelong)5) ? 4 : 5);
							continue;
						case 9:
							((BattleSkillGroup)(((BattleSkillPanelBase)(battleSkillPanel)).u_UIBattleSkillGroupLeft)).AddSkillItem((BattleSkillItemBelong)((int)battleSkillItemBelong), (op), (skillData), (logicId), (BattleSkillType)((int)skillType), (vector2_Int));
							goto IL_0261;
						case 13:
							flag = (byte)(1) != 0;
							break;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_009a:
							num2 = 9;
							continue;
							IL_0261:
							num2 = 0;
							continue;
							IL_0126:
							num2 = 12;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSkillPanel <>4__this;

			public int op;

			public (int skillId, int skillLv) skillData;

			public int logicId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSkillPanel battleSkillPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((BattleSkillPanel)(battleSkillPanel)).OnOpen((op), (skillData), (logicId), (BattleSkillType)(1), (new Vector2_Int(0, 100))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012d;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_012d:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		protected override void Initialize()
		{
			((BattleSkillGroup)(((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupLeft)).SetSkillItemPath((string)(BattleSkillPanelBase.BattleSkillItem));
			((BattleSkillGroup)(((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupLeft)).SetSkillSmallItemPath((string)(BattleSkillPanelBase.BattleSkillISmalltem));
			((BattleSkillGroup)(((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupRight)).SetSkillItemPath((string)(BattleSkillPanelBase.BattleSkillItemRight));
			((BattleSkillGroup)(((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupRight)).SetSkillSmallItemPath((string)(BattleSkillPanelBase.BattleSkillISmalltemRight));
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
			UIBasePoolManager<BattleSkillItem>.Destroy();
			UIBasePoolManager<BattleSkillISmalltem>.Destroy();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(int op, (int skillId, int skillLv) skillData, int logicId, BattleSkillType skillType, Vector2_Int vector2_Int)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.op = op;
			obj.skillData = skillData;
			obj.logicId = logicId;
			obj.skillType = skillType;
			obj.vector2_Int = vector2_Int;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(int op, (int skillId, int skillLv) skillData, int logicId)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.op = op;
			obj.skillData = skillData;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
