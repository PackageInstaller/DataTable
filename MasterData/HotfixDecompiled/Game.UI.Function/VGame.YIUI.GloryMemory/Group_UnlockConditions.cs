namespace VGame.YIUI.GloryMemory
{
	public sealed class Group_UnlockConditions : Group_UnlockConditionsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchConditionsAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<GloryMemoryConditionProgressData> conditionList;

			public Group_UnlockConditions <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Group_UnlockConditions group_UnlockConditions = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<GloryMemoryConditionProgressData>)(conditionList), (PooledUIElementCollection<Item_UnlockCondition>)(group_UnlockConditions._conditionItems), (Action<GloryMemoryConditionProgressData, Item_UnlockCondition, int>)(new Action<GloryMemoryConditionProgressData, Item_UnlockCondition, int>(group_UnlockConditions.SetConditionItemData)), (RectTransform)(((Group_UnlockConditionsBase)(group_UnlockConditions)).u_ComConditionYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d0;
						case 3:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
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

		private PooledUIElementCollection<Item_UnlockCondition> _conditionItems;

		protected override void Initialize()
		{
			_conditionItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_UnlockCondition>((UIBase)(this));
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

		public void SetData(GloryMemoryChapterProgressData data)
		{
			int num = ((data != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogError((string)("[GloryMemory][UI][Group_UnlockConditions] 章节进度数据为空"));
					return;
				case 0:
					num = ((data.ConditionList == null) ? 3 : 2);
					break;
				case 3:
					Log.LogError((string)("[GloryMemory][UI][Group_UnlockConditions] 章节条件进度列表为空: chapterId={0}"), (data.ChapterId));
					return;
				case 2:
					((ETTask)(((Group_UnlockConditions)(this)).MatchConditionsAsync((List<GloryMemoryConditionProgressData>)(data.ConditionList)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchConditionsAsync>d__7))]
		private unsafe ETTask MatchConditionsAsync(List<GloryMemoryConditionProgressData> conditionList)
		{
			<MatchConditionsAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.conditionList = conditionList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetConditionItemData(GloryMemoryConditionProgressData condition, Item_UnlockCondition item, int index)
		{
			int num = 1;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			while (true)
			{
				switch (num)
				{
				default:
					cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((condition.ConditionId));
					num = ((cGloryMemoryBadge != null) ? 0 : 2);
					break;
				case 2:
					Log.LogError((string)("[GloryMemory][UI][Group_UnlockConditions] 条件对应勋章配置不存在: conditionId={0}"), (condition.ConditionId));
					return;
				case 0:
					((Item_UnlockCondition)(item)).SetData(((condition.IsSatisfied ? ((byte)1) : ((byte)0))) != 0, (string)(ZString.Format((string)("{0} {1}/{2}"), (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Name), (condition.CurrentValue), (condition.TargetValue))));
					return;
				}
			}
		}
	}
}
