namespace VGame.YIUI.BattleSkill
{
	public sealed class BattleSkillGroup : BattleSkillGroupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleOpClose>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSkillGroup <>4__this;

			public int logicId;

			public (int skillId, int skillLv) skillData;

			private string <skillItemKey>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSkillGroup battleSkillGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<skillItemKey>5__2 = ((BattleSkillGroup)(battleSkillGroup)).GetSkillItemKey((logicId), (skillData.skillId), (skillData.skillLv));
							eTTask = ((ETTask)(((BattleSkillGroup)(battleSkillGroup)).RemoveSkillItemGroup((string)(<skillItemKey>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0113;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								battleSkillGroup.skillItemKeyList.Remove(<skillItemKey>5__2);
								((BattleSkillGroup)(battleSkillGroup)).ProcessSkillItemListFirst();
								break;
							}
							IL_0113:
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
					<skillItemKey>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<skillItemKey>5__2 = null;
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
		private struct <RemoveSkillItemGroup>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSkillGroup <>4__this;

			public string skillItemKey;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSkillGroup battleSkillGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							BattleSkillItem item = ((BattleSkillGroup)(battleSkillGroup)).skillItemDic[skillItemKey].Item2;
							((BattleSkillGroup)(battleSkillGroup)).skillItemDic.Remove(skillItemKey);
							eTTask = ((ETTask)(((BattleSkillItem)(item)).Hide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0057;
						}
						default:
							if (((BattleSkillGroup)(battleSkillGroup)).skillItemDic.ContainsKey(skillItemKey))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0057:
							num2 = 4;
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

		public const int OpClose = 0;

		public const int OpOpen = 1;

		public const int OpToTop = 2;

		public const int OpActive = 3;

		private CoroutineHandle coroutineHandle;

		private (BattleSkillItemData, BattleSkillItem) TopSkillIData;

		private List<string> skillItemKeyList = new List<string>();

		private string _battleSkillItem;

		private string _battleSkillISmalltem;

		private Dictionary<string, (BattleSkillItemData, BattleSkillItem)> battleSkillItemState1Dic { get; set; } = new Dictionary<string, (BattleSkillItemData, BattleSkillItem)>();

		private Dictionary<string, (BattleSkillItemData, BattleSkillItem)> skillItemDic { get; set; } = new Dictionary<string, (BattleSkillItemData, BattleSkillItem)>();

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

		public void SetSkillItemPath(string battleSkillItem)
		{
			_battleSkillItem = battleSkillItem;
		}

		public void SetSkillSmallItemPath(string battleSkillISmalltem)
		{
			_battleSkillISmalltem = battleSkillISmalltem;
		}

		protected override void OnDestroy()
		{
			_ = coroutineHandle;
			Timing.KillCoroutines((coroutineHandle));
		}

		public void AddSkillItem(BattleSkillItemBelong battleSkillItemBelong, int state, (int skillId, int skillLv) skillData, int logicId, BattleSkillType skillType, Vector2_Int vector2_Int)
		{
			int num;
			switch (state)
			{
			default:
				return;
			case 0:
				num = 1;
				break;
			case 1:
				num = 0;
				break;
			case 2:
			case 3:
				return;
			}
			switch (num)
			{
			case 0:
				((BattleSkillGroup)(this)).HandleOpOpen((BattleSkillItemBelong)((int)battleSkillItemBelong), (skillData), (logicId), (BattleSkillType)((int)skillType), (vector2_Int));
				break;
			default:
				((ETTask)(((BattleSkillGroup)(this)).HandleOpClose((BattleSkillItemBelong)((int)battleSkillItemBelong), (state), (skillData), (logicId)))).Coroutine();
				break;
			}
		}

		public string GetSkillItemKey(int logicId, int skillId, int skillLv = 1)
		{
			return ZString.Format((string)("{0}{1}{2}"), (logicId), (skillId), (skillLv));
		}

		[AsyncStateMachine(typeof(<HandleOpClose>d__26))]
		private unsafe ETTask HandleOpClose(BattleSkillItemBelong battleSkillItemBelong, int state, (int skillId, int skillLv) skillData, int logicId)
		{
			<HandleOpClose>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.skillData = skillData;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase, IUIBasePoolable
		{
			T val = UIBasePoolManager<T>.GetUIBasePool(assPath, parent, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 1, 100).Get();
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
			return val;
		}

		[AsyncStateMachine(typeof(<RemoveSkillItemGroup>d__28))]
		private unsafe ETTask RemoveSkillItemGroup(string skillItemKey)
		{
			<RemoveSkillItemGroup>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.skillItemKey = skillItemKey;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public BattleSkillItemData GetSmallFirstSkillId()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, (BattleSkillItemData, BattleSkillItem)>.Enumerator enumerator = ((BattleSkillGroup)(this)).skillItemDic.GetEnumerator();
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								break;
							}
							goto end_IL_0033;
						default:
							return enumerator.Current.Value.Item1;
						}
						num = 0;
						continue;
						end_IL_0033:
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return null;
			}
			}
		}

		private void HandleOpOpen(BattleSkillItemBelong battleSkillItemBelong, (int skillId, int skillLv) skillData, int logicId, BattleSkillType skillType, Vector2_Int offset)
		{
			int num = 5;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((BattleSkillGroup)(this)).skillItemDic.ContainsKey(text)) ? 2 : 4);
					break;
				case 6:
					BattleSkillGroup.LogDuplicateSkill((logicId), (skillData.skillId), (skillData.skillLv));
					return;
				case 0:
					var (battleSkillItemData2, battleSkillItem) = TopSkillIData;
					if (battleSkillItemData2 != null || battleSkillItem != null)
					{
						num = 1;
						break;
					}
					goto IL_006b;
				case 3:
					BattleSkillGroup.LogDuplicateSkill((logicId), (skillData.skillId), (skillData.skillLv));
					return;
				case 1:
					if (TopSkillIData.Item1.skillItemKey == text)
					{
						num = 6;
						break;
					}
					goto IL_006b;
				default:
					text = ((BattleSkillGroup)(this)).GetSkillItemKey((logicId), (skillData.skillId), (skillData.skillLv));
					num = ((!((BattleSkillGroup)(this)).battleSkillItemState1Dic.ContainsKey(text)) ? 0 : 3);
					break;
				case 4:
					BattleSkillGroup.LogDuplicateSkill((logicId), (skillData.skillId), (skillData.skillLv));
					return;
				case 2:
					{
						BattleSkillItemData battleSkillItemData = new BattleSkillItemData
						{
							skillItemKey = text,
							skillId = skillData.skillId,
							skillLv = skillData.skillLv,
							battleSkillItemBelong = battleSkillItemBelong,
							logicId = logicId,
							skillType = skillType,
							offset = offset
						};
						((BattleSkillGroup)(this)).AddToGroup((BattleSkillItemData)(battleSkillItemData));
						return;
					}
					IL_006b:
					num = 7;
					break;
				}
			}
		}

		private static void LogDuplicateSkill(int logicId, int skillId, int skillLv)
		{
			Log.Info((string)(ZString.Format((string)("已经存在该技能 请勿重复创建{0}_{1}_{2}"), (BattleSkillGroup.ConfigIdOf((logicId))), (skillId), (skillLv))));
		}

		private static int ConfigIdOf(int logicId)
		{
			int num = 1;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((logicId));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 2 : 3);
					continue;
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).ConfigId;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((40731094));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				num = ((battleWorldSnapshot == null) ? 4 : 0);
			}
		}

		public void AddToGroup(BattleSkillItemData battleSkillItemData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleSkillGroup)(this)).skillItemDic.ContainsKey(battleSkillItemData.skillItemKey))
					{
						return;
					}
					break;
				case 1:
				{
					BattleSkillItem battleSkillItem = ((BattleSkillGroup)(this)).CreateItem<BattleSkillItem>((Transform)(OwnerRectTransform), (string)(_battleSkillItem));
					((BattleSkillItem)(battleSkillItem)).SetData((BattleSkillItemData)(battleSkillItemData), (Transform)(((BattleSkillGroupBase)(this)).u_ComBattleSkillItemQueRectTransform), (string)(_battleSkillItem), ((((ICollection<string>)(skillItemKeyList)).IsEmpty() ? ((byte)1) : ((byte)0))) != 0);
					skillItemKeyList.Add(battleSkillItemData.skillItemKey);
					((BattleSkillGroup)(this)).skillItemDic[battleSkillItemData.skillItemKey] = (battleSkillItemData, battleSkillItem);
					return;
				}
				}
				num = 1;
			}
		}

		private void ProcessSkillItemListFirst()
		{
			int num = 6;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((BattleSkillGroup)(this)).skillItemDic.ContainsKey(text)) ? 0 : 3);
					break;
				case 4:
					text = skillItemKeyList[num2];
					num = (string.IsNullOrEmpty(text) ? 1 : 5);
					break;
				case 3:
				{
					(BattleSkillItemData, BattleSkillItem) tuple = ((BattleSkillGroup)(this)).skillItemDic[text];
					if (tuple.Item2 == null)
					{
						num = 2;
						break;
					}
					try
					{
						switch (0)
						{
						default:
							((BattleSkillItem)(tuple.Item2)).SetIsFirst((((num2 == 0) ? ((byte)1) : ((byte)0))) != 0);
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)("ProcessSkillItemListFirst: 调用SetIsFirst失败, key=" + text + ", error=" + ex2.Message));
							break;
						}
						}
					}
					goto IL_01d7;
				}
				case 0:
					Log.Warning((string)("ProcessSkillItemListFirst: skillItemDic中不存在key=" + text));
					goto IL_01d7;
				case 2:
					Log.Warning((string)("ProcessSkillItemListFirst: BattleSkillItem为null, key=" + text));
					goto IL_01d7;
				default:
					num2 = 0;
					goto IL_01f9;
				case 1:
					{
						Log.Warning((string)($"ProcessSkillItemListFirst: skillItemKey为空 index={num2}"));
						goto IL_01d7;
					}
					IL_01f9:
					num = 0;
					goto IL_01c6;
					IL_01d7:
					num = 1;
					goto IL_01c6;
					IL_01c6:
					switch (num)
					{
					case 0:
						goto IL_0202;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01f9;
					IL_0202:
					if (num2 < skillItemKeyList.Count)
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		private void HandleOpActive(BattleSkillItemBelong battleSkillItemBelong, (int skillId, int skillLv) skillData, int logicId)
		{
			int num = 1;
			string key = default;
			while (true)
			{
				switch (num)
				{
				default:
					key = ((BattleSkillGroup)(this)).GetSkillItemKey((logicId), (skillData.skillId), (skillData.skillLv));
					if (((BattleSkillGroup)(this)).skillItemDic.ContainsKey(key))
					{
						break;
					}
					return;
				case 0:
					((BattleSkillItem)(((BattleSkillGroup)(this)).skillItemDic[key].Item2)).HandleStateOpActive();
					return;
				}
				num = 0;
			}
		}
	}
}
