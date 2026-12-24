namespace VGame.YIUI.SkillDisplayHud
{
	public sealed class Panel_SkillGroup : Panel_SkillGroupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_SkillGroup <>4__this;

			public bool isRight;

			public BattleWorldSnapshot snapshot;

			public int teamId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SkillGroup panel_SkillGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							panel_SkillGroup.isRightSide = isRight;
							eTTask = ((ETTask)(((Panel_SkillGroup)(panel_SkillGroup)).ShowSkillAsync((BattleWorldSnapshot)(snapshot), (teamId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bb;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00bb:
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
		private struct <ShowSkillAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleWorldSnapshot snapshot;

			public Panel_SkillGroup <>4__this;

			public int teamId;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SkillGroup panel_SkillGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0209;
						case 3:
							<version>5__2 = (panel_SkillGroup.m_RequestVersion = ExprUtility.Add((panel_SkillGroup.m_RequestVersion), (1)));
							panel_SkillGroup.item_SkillDatas.Clear();
							panel_SkillGroup.item_SkillDatas2.Clear();
							((Panel_SkillGroup)(panel_SkillGroup)).CollectAllSkillData((BattleWorldSnapshot)(snapshot), (teamId));
							((Panel_SkillGroup)(panel_SkillGroup)).DistributeSkillsToLists((Queue<ItemSkillComData>)(panel_SkillGroup.skillDataQueue));
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ItemSkillComData>)(panel_SkillGroup.item_SkillDatas), (PooledUIElementCollection<ItemSkillCom>)(panel_SkillGroup.item_Skills), (Action<ItemSkillComData, ItemSkillCom, int>)(new Action<ItemSkillComData, ItemSkillCom, int>(panel_SkillGroup.SetData)), (RectTransform)(((Panel_SkillGroupBase)(panel_SkillGroup)).u_ComSkillList_1RectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_016f;
						case 4:
							if (snapshot == null)
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							num2 = ((num == (1)) ? 8 : 4);
							continue;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<version>5__2 == panel_SkillGroup.m_RequestVersion)
							{
								num2 = 5;
								continue;
							}
							break;
						case 9:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016f;
						case 5:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ItemSkillComData>)(panel_SkillGroup.item_SkillDatas2), (PooledUIElementCollection<ItemSkillCom>)(panel_SkillGroup.item_Skills2), (Action<ItemSkillComData, ItemSkillCom, int>)(new Action<ItemSkillComData, ItemSkillCom, int>(panel_SkillGroup.SetData)), (RectTransform)(((Panel_SkillGroupBase)(panel_SkillGroup)).u_ComSkillList_2RectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0209;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0209:
							num2 = 0;
							continue;
							IL_016f:
							num2 = 6;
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

		private PooledUIElementCollection<ItemSkillCom> item_Skills;

		private List<ItemSkillComData> item_SkillDatas = new List<ItemSkillComData>();

		private PooledUIElementCollection<ItemSkillCom> item_Skills2;

		private List<ItemSkillComData> item_SkillDatas2 = new List<ItemSkillComData>();

		private readonly Queue<ItemSkillComData> skillDataQueue = new Queue<ItemSkillComData>();

		private List<IReadOnlyList<ItemSkillCom>> allSkillLists;

		private const int OneListMaxCount = 20;

		private const int TwoListMaxCount = 20;

		private bool isRightSide;

		private int m_RequestVersion;

		protected override void Initialize()
		{
			item_Skills = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<ItemSkillCom>((UIBase)(this));
			item_Skills2 = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<ItemSkillCom>((UIBase)(this));
			allSkillLists = new List<IReadOnlyList<ItemSkillCom>> { item_Skills, item_Skills2 };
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

		[AsyncStateMachine(typeof(<ShowAsync>d__15))]
		public unsafe ETTask ShowAsync(BattleWorldSnapshot snapshot, int teamId, bool isRight)
		{
			<ShowAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.snapshot = snapshot;
			obj.teamId = teamId;
			obj.isRight = isRight;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowSkillAsync>d__16))]
		public unsafe ETTask ShowSkillAsync(BattleWorldSnapshot snapshot, int teamId)
		{
			<ShowSkillAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.snapshot = snapshot;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CheckSkillState(int skillId, int state)
		{
			switch (0)
			{
			}
			List<IReadOnlyList<ItemSkillCom>>.Enumerator enumerator = allSkillLists.GetEnumerator();
			try
			{
				IReadOnlyList<ItemSkillCom> current;
				do
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					}
					current = enumerator.Current;
				}
				while (!((Panel_SkillGroup)(this)).TryChangeSkillState((IReadOnlyList<ItemSkillCom>)(current), (skillId), (state)));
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
		}

		public void CloseSkillTips()
		{
			switch (0)
			{
			default:
			{
				List<IReadOnlyList<ItemSkillCom>>.Enumerator enumerator = allSkillLists.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						IReadOnlyList<ItemSkillCom> current = enumerator.Current;
						((Panel_SkillGroup)(this)).CloseSkillTipsInList((IReadOnlyList<ItemSkillCom>)(current));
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
			}
			}
		}

		private void CollectAllSkillData(BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					skillDataQueue.Clear();
					if (teamId == 0)
					{
						return;
					}
					break;
				case 0:
					((Panel_SkillGroup)(this)).CollectCharacterSkills((BattleWorldSnapshot)(snapshot), (teamId), (Queue<ItemSkillComData>)(skillDataQueue));
					return;
				}
				num = 0;
			}
		}

		private unsafe void CollectCharacterSkills(BattleWorldSnapshot snapshot, int teamId, Queue<ItemSkillComData> skillDataList)
		{
			int num3 = default;
			int num5 = default;
			ref BattleWorldTeam reference2 = default;
			int num4 = default;
			ref BattleWorldUnit reference = default;
			PassiveSkill passiveSkill = default;
			int num6 = default;
			int num2 = default;
						goto __obf_state_222_default;
			__obf_state_222_7:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_017f;
			__obf_state_222_9:
				if (num5 >= reference2.MemberCount)
				{
					return;
				}
				goto __obf_state_222_5;
			__obf_state_222_default:
				num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
				if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_222_1;
				}
				return;
			__obf_state_222_4:
				if (((Panel_SkillGroup)(this)).TryTakeSkill(in *(BattleWorldSkill*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).SkillAt((reference.SkillStart + num3)))), (EPSkillType)(2), out passiveSkill))
				{
					goto __obf_state_222_3;
				}
				goto IL_00ed;
			__obf_state_222_5:
				num6 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)), (num5));
				if (num6 != 0)
				{
					goto __obf_state_222_10;
				}
				goto IL_01fc;
			__obf_state_222_3:
				skillDataList.Enqueue(((Panel_SkillGroup)(this)).ToSkillData((PassiveSkill)(passiveSkill), (0)));
				goto IL_00ed;
			__obf_state_222_2:
				if (num3 < reference.SkillCount)
				{
					goto __obf_state_222_4;
				}
				goto IL_01fc;
			__obf_state_222_8:
				num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00a6;
			__obf_state_222_10:
				num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num6));
				if (num2 >= 0)
				{
					goto __obf_state_222_6;
				}
				goto IL_01fc;
			__obf_state_222_1:
				reference2 = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
				num5 = 0;
				goto IL_00a6;
			__obf_state_222_6:
				{
					reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017f;
				}
			IL_00a6:
				goto __obf_state_222_9;
			IL_01fc:
				goto __obf_state_222_8;
			IL_017f:
				goto __obf_state_222_2;
			IL_00ed:
				goto __obf_state_222_7;


		}

		private unsafe void CollectTeamSkills(BattleWorldSnapshot snapshot, int teamId, Queue<ItemSkillComData> skillDataList)
		{
			int num = 5;
			int num3 = default;
			ref BattleWorldTeam reference = default;
			PassiveSkill passiveSkill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 += 1;
					break;
				case 1:
					if (num3 >= reference.FeatureSkillCount)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (((Panel_SkillGroup)(this)).TryTakeSkill(in *(BattleWorldSkill*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).SkillAt((ExprUtility.Add((reference.FeatureSkillStart), (num3)))))), (EPSkillType)(3), out passiveSkill))
					{
						num = 4;
						continue;
					}
					goto IL_00d4;
				case 0:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					num3 = 0;
					break;
				default:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num2 < 0)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					{
						skillDataList.Enqueue(((Panel_SkillGroup)(this)).ToSkillData((PassiveSkill)(passiveSkill), (ExprUtility.Multiply((-1691519837), (0)))));
						goto IL_00d4;
					}
					IL_00d4:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		private bool TryTakeSkill(in BattleWorldSkill skill, EPSkillType needType, out PassiveSkill conf)
		{
			int num = 4;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					conf = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skill.SkillId), (skill.Level));
					characterPassiveSkill = conf as CharacterPassiveSkill;
					num = ((characterPassiveSkill != null) ? 2 : 0);
					break;
				case 2:
					num = ((((CharacterPassiveSkill)(characterPassiveSkill)).CharacterUIType == (ECharacterPassiveUIType)(1)) ? 5 : 1);
					break;
				default:
					conf = null;
					if (skill.SourceType == (EPSkillSourceType)(1))
					{
						num = 6;
						break;
					}
					goto IL_0107;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					if ((int)skill.Rarity < 2)
					{
						num = 3;
						break;
					}
					goto IL_0107;
				case 1:
					{
						return ((PassiveSkill)(conf)).Type == needType;
					}
					IL_0107:
					num = 7;
					break;
				}
			}
		}

		private void DistributeSkillsToLists(Queue<ItemSkillComData> tempSkillDataList)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_223_default;
			__obf_state_223_default:
				num3 = 0;
				goto IL_0147;
			__obf_state_223_3:
				if (tempSkillDataList.Count <= 0)
				{
					goto IL_013c;
				}
				goto __obf_state_223_2;
			__obf_state_223_5:
				if (num3 < 20)
				{
					goto __obf_state_223_3;
				}
				goto IL_013c;
			__obf_state_223_0:
				if (num2 < 20)
				{
					goto __obf_state_223_7;
				}
				return;
			__obf_state_223_2:
				item_SkillDatas.Add(tempSkillDataList.Dequeue());
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0147;
			__obf_state_223_4:
				item_SkillDatas2.Add(tempSkillDataList.Dequeue());
				num2 += 1;
				goto IL_0067;
			__obf_state_223_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0067;
			__obf_state_223_7:
				{
					if (tempSkillDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_223_4;
					}
					return;
				}
			IL_013c:
				goto __obf_state_223_1;
			IL_0067:
				goto __obf_state_223_0;
			IL_0147:
				goto __obf_state_223_5;


		}

		private void SetData(ItemSkillComData item_SkillData, ItemSkillCom item_Skill, int idx)
		{
			((ItemSkillCom)(item_Skill)).SetSide(((isRightSide ? ((byte)1) : ((byte)0))) != 0);
			((ItemSkillCom)(item_Skill)).SetData((Panel_SkillGroup)(this), (ItemSkillComData)(item_SkillData));
		}

		private bool TryChangeSkillState(IReadOnlyList<ItemSkillCom> skillList, int skillId, int state)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<ItemSkillCom> enumerator = skillList.GetEnumerator())
				{
					ItemSkillCom current = default;
					while (true)
					{
						IL_0073:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((ItemSkillCom)(current)).ChangeSkillState((state));
								return (byte)(1) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0029;
							}
							current = enumerator.Current;
							if (((PassiveSkill)(((ItemSkillCom)(current)).Item_SkillData.conf)).Id == skillId)
							{
								num = 2;
								continue;
							}
							goto IL_0073;
							continue;
							end_IL_0029:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private void CloseSkillTipsInList(IReadOnlyList<ItemSkillCom> skillList)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<ItemSkillCom> enumerator = skillList.GetEnumerator();
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 0;
							continue;
						}
						break;
					}
					((ItemSkillCom)(enumerator.Current)).CloseSkillTips();
				}
			}
			}
		}

		private ItemSkillComData ToSkillData(PassiveSkill conf, int characterId = 0)
		{
			return new ItemSkillComData
			{
				conf = conf,
				characterId = characterId
			};
		}
	}
}
