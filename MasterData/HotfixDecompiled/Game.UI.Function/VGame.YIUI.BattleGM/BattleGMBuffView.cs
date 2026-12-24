namespace VGame.YIUI.BattleGM
{
	public sealed class BattleGMBuffView : BattleGMBuffViewBase, IYIUIUpdate
	{
		private struct BuffRow
		{
			public int ConfigId;

			public string Name;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleGMBuffView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMBuffView battleGMBuffView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleGMBuffView)(battleGMBuffView)).InitData();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00df:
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

		private readonly List<int> m_TeamIds = new List<int>();

		private readonly List<int> m_PlayerLogicIds = new List<int>();

		private readonly List<BuffRow> m_BuffDataList = new List<BuffRow>();

		private readonly List<PassiveSkill> m_AvailableBuffList = new List<PassiveSkill>();

		private int m_SelectedTeamIndex;

		private int m_SelectedPlayerIndex;

		private long m_ShownSequence = -1;

		private Action<int> m_OnBuffRemove;

		private YIUILoopScroll<BuffRow, BattleGMBuffItem> m_LoopScroll;

		protected override void Initialize()
		{
			m_OnBuffRemove = OnBuffItemRemove;
			m_LoopScroll = new YIUILoopScroll<BuffRow, BattleGMBuffItem>(((BattleGMBuffViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, OnBuffItemRenderer);
			((YIUILoopScroll<BattleGMBuffView.BuffRow, BattleGMBuffItem>)(m_LoopScroll)).AddItemReleaseListener((YIUILoopScroll<BattleGMBuffView.BuffRow, BattleGMBuffItem>.ListItemRelease)(new YIUILoopScroll<BuffRow, BattleGMBuffItem>.ListItemRelease(OnBuffItemRelease)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffViewBase)(this)).u_ComButtonCloseButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffViewBase)(this)).u_ComConfirmButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickConfirm)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnTeamDropdownChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnPlayerDropdownChanged)));
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffViewBase)(this)).u_ComButtonCloseButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffViewBase)(this)).u_ComConfirmButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickConfirm)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnTeamDropdownChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnPlayerDropdownChanged)));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitData()
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_1040_default;
			__obf_state_1040_0:
				Log.Warning((string)("[BattleGMBuffView] 没有战斗队伍"));
				return;
			__obf_state_1040_default:
				battleWorldSnapshot = BattleGMBuffView.ReadSnapshot();
				if (battleWorldSnapshot != null)
				{
					goto __obf_state_1040_2;
				}
				goto IL_005d;
			__obf_state_1040_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount == 0)
				{
					goto IL_005d;
				}
				goto __obf_state_1040_3;
			__obf_state_1040_3:
				{
					((BattleGMBuffView)(this)).InitTeamDropdown((BattleWorldSnapshot)(battleWorldSnapshot));
					m_SelectedTeamIndex = 0;
					((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).SetValueWithoutNotify((ExprUtility.Multiply((-1691519837), (0))));
					((BattleGMBuffView)(this)).RefreshPlayerDropdown();
					m_SelectedPlayerIndex = ExprUtility.Multiply((-1691519837), (0));
					((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).SetValueWithoutNotify((ExprUtility.Multiply((-1691519837), (0))));
					((BattleGMBuffView)(this)).RefreshBuffList((((byte)(1))) != 0);
					((BattleGMBuffView)(this)).RefreshBuffDropdown();
					return;
				}
			IL_005d:
				goto __obf_state_1040_0;


		}

		private unsafe void InitTeamDropdown(BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			default:
			{
				((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).ClearOptions();
				m_TeamIds.Clear();
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
				try
				{
					int num = 3;
					int num3 = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							num = ((num3 >= num2) ? 0 : 2);
							break;
						case 2:
						{
							BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
							m_TeamIds.Add(battleWorldTeam.TeamId);
							list.Add(ZString.Concat((string)("队伍"), (num3 + ExprUtility.Xor((-2097817526), (-2097817525))), (string)(" (ID:"), (battleWorldTeam.TeamId), (string)(")")));
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0076;
						}
						default:
							num2 = ((BattleWorldSnapshot)(snapshot)).TeamCount;
							num3 = 0;
							goto IL_0076;
						case 0:
							{
								((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
								return;
							}
							IL_0076:
							num = 1;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe void RefreshPlayerDropdown()
		{
			int num = 1;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			List<string> list = default;
			List<string> list3 = default;
			int num2 = default;
			int num3 = default;
			string text2 = default;
			int num4 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).ClearOptions();
					m_PlayerLogicIds.Clear();
					battleWorldSnapshot = BattleGMBuffView.ReadSnapshot();
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					if (m_SelectedTeamIndex >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((m_SelectedTeamIndex));
					if (battleWorldTeam.MemberCount > 0)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					if (m_SelectedTeamIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					break;
				case 4:
				{
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
					try
					{
						num = 2;
						while (true)
						{
							List<string> list2;
							string text;
							switch (num)
							{
							case 3:
								list2 = list3;
								text = "";
								goto IL_0263;
							case 7:
								num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num3));
								m_PlayerLogicIds.Add(num2);
								text2 = null;
								num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num2));
								if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 5;
									break;
								}
								goto IL_013d;
							case 4:
								num = ((num3 < battleWorldTeam.MemberCount) ? 7 : 1);
								break;
							case 5:
							{
								BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4));
								text2 = BattleAPI.Name(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)));
								goto IL_013d;
							}
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01b1;
							case 6:
								list3.Add(ZString.Concat((string)(obj), (string)(" (ID:"), (num2), (string)(")")));
								num3 += 1;
								goto IL_01b1;
							case 0:
								list2 = list;
								text = text2;
								if (text == null)
								{
									obj = text;
									list3 = list2;
									num = 3;
									break;
								}
								goto IL_0263;
							case 1:
								{
									((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
									return;
								}
								IL_0263:
								obj = text;
								list3 = list2;
								num = 6;
								break;
								IL_01b1:
								num = 4;
								break;
								IL_013d:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private void OnTeamDropdownChanged(int index)
		{
			m_SelectedTeamIndex = index;
			((BattleGMBuffView)(this)).RefreshPlayerDropdown();
			m_SelectedPlayerIndex = 0;
			((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
			((BattleGMBuffView)(this)).RefreshBuffList((((byte)(1))) != 0);
			((BattleGMBuffView)(this)).RefreshBuffDropdown();
		}

		private void OnPlayerDropdownChanged(int index)
		{
			m_SelectedPlayerIndex = index;
			((BattleGMBuffView)(this)).RefreshBuffList((((byte)(1))) != 0);
			((BattleGMBuffView)(this)).RefreshBuffDropdown();
		}

		private void RefreshBuffList(bool force)
		{
			int num = 5;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleGMBuffView battleGMBuffView2 = default;
			int num2 = default;
			int num3 = default;
			BattleWorldUnit battleWorldUnit = default;
			int num4 = default;
			BattleGMBuffView battleGMBuffView3 = default;
			long shownSequence = default;
			while (true)
			{
				BattleGMBuffView battleGMBuffView;
				long num5;
				switch (num)
				{
				case 3:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((m_PlayerLogicIds[m_SelectedPlayerIndex]));
					if (num6 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_00d2;
				case 4:
					if (m_SelectedPlayerIndex < m_PlayerLogicIds.Count)
					{
						num = 3;
						break;
					}
					goto IL_00d2;
				case 2:
					battleGMBuffView = battleGMBuffView2;
					num5 = -1;
					goto IL_02c4;
				case 10:
				{
					BattleWorldLogicBuff battleWorldLogicBuff = ((BattleWorldSnapshot)(battleWorldSnapshot)).LogicBuffAt((num2 + num3));
					m_BuffDataList.Add(new BuffRow
					{
						ConfigId = battleWorldLogicBuff.ConfigId,
						Name = battleWorldLogicBuff.Name
					});
					num3 += 1;
					goto IL_00b9;
				}
				case 14:
					num2 = battleWorldUnit.LogicBuffStart;
					num4 = battleWorldUnit.LogicBuffCount;
					goto IL_00d2;
				case 0:
					battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6));
					if (battleWorldUnit.LogicBuffCount > 0)
					{
						num = 9;
						break;
					}
					goto IL_00d2;
				case 12:
					num = ((num3 >= num4) ? 6 : 10);
					break;
				default:
					battleWorldSnapshot = BattleGMBuffView.ReadSnapshot();
					if (battleWorldSnapshot == null)
					{
						battleGMBuffView2 = this;
						num = 2;
					}
					else
					{
						battleGMBuffView2 = this;
						num = 8;
					}
					break;
				case 11:
					m_BuffDataList.Clear();
					num3 = 0;
					goto IL_00b9;
				case 13:
					battleGMBuffView3.m_ShownSequence = shownSequence;
					num2 = 0;
					num4 = 0;
					if (battleWorldSnapshot != null)
					{
						num = 7;
						break;
					}
					goto IL_00d2;
				case 9:
					if (battleWorldUnit.LogicBuffStart >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					goto IL_00d2;
				case 8:
					battleGMBuffView = battleGMBuffView2;
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
					goto IL_02c4;
				case 1:
					if (((BattleGMBuffView)(this)).SameBuffs((BattleWorldSnapshot)(battleWorldSnapshot), (num2), (num4)))
					{
						return;
					}
					goto IL_00ad;
				case 7:
					if (m_SelectedPlayerIndex >= 0)
					{
						num = 4;
						break;
					}
					goto IL_00d2;
				case 6:
					{
						((YIUILoopScroll<BattleGMBuffView.BuffRow, BattleGMBuffItem>)(m_LoopScroll)).SetDataRefresh((IList<BattleGMBuffView.BuffRow>)(m_BuffDataList));
						return;
					}
					IL_00b9:
					num = 12;
					break;
					IL_02c4:
					shownSequence = num5;
					battleGMBuffView3 = battleGMBuffView;
					num = 13;
					break;
					IL_00d2:
					if (!force)
					{
						num = 1;
						break;
					}
					goto IL_00ad;
					IL_00ad:
					num = 11;
					break;
				}
			}
		}

		private bool SameBuffs(BattleWorldSnapshot snapshot, int start, int count)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f9;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((num2 >= count) ? 7 : 0);
					break;
				default:
					num = ((m_BuffDataList.Count == count) ? 4 : 5);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num2 = 0;
					goto IL_00f9;
				case 0:
					num = ((((BattleWorldSnapshot)(snapshot)).LogicBuffAt((ExprUtility.Add((start), (num2)))).ConfigId == m_BuffDataList[num2].ConfigId) ? 1 : 6);
					break;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_00f9:
					num = 3;
					break;
				}
			}
		}

		private void OnBuffItemRenderer(int index, BuffRow data, BattleGMBuffItem item, bool select)
		{
			((BattleGMBuffItem)(item)).SetData((data.ConfigId), (string)(data.Name), (Action<int>)(m_OnBuffRemove));
		}

		private void OnBuffItemRelease(int index, BattleGMBuffItem item)
		{
			((BattleGMBuffItem)(item)).ClearData();
		}

		private unsafe void OnBuffItemRemove(int configId)
		{
			int num = 1;
			Scene scene2 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleGMBuffView)(this)).TrySelected(out scene2, out num3, out num5))
					{
						return;
					}
					break;
				case 0:
				{
					Scene scene = scene2;
					int num2 = num3;
					int num4 = num5;
					TraceRt.ViewEnter((188559474));
					BattleAPI.RemoveBuff((Scene)(scene), (num2), (num4), (configId));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public void OnUpdate()
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence != m_ShownSequence)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((BattleGMBuffView)(this)).RefreshBuffList((((byte)(0))) != 0);
					return;
				}
				battleWorldSnapshot = BattleGMBuffView.ReadSnapshot();
				if (battleWorldSnapshot != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void RefreshBuffDropdown()
		{
			int num = 5;
			BattleWorldUnit battleWorldUnit = default;
			TeamPresetComponent teamPresetComponent = default;
			object obj = default;
			Scene scene = default;
			List<CNumericSkill> value = default;
			List<string> list = default;
			PassiveSkill passiveSkill = default;
			CNumericSkill cNumericSkill = default;
			int count = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					obj2 = null;
					goto IL_010a;
				default:
					((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComBuffDropdownTMP_Dropdown)).ClearOptions();
					m_AvailableBuffList.Clear();
					if (!((BattleGMBuffView)(this)).TrySelectedUnit(out battleWorldUnit))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					teamPresetComponent = (TeamPresetComponent)obj;
					if (teamPresetComponent == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					obj2 = ((Entity)(scene)).GetComponent<TeamPresetComponent>();
					goto IL_010a;
				case 3:
				{
					Vector2_Int key = new Vector2_Int(battleWorldUnit.ConfigId, battleWorldUnit.Style);
					if (!((TeamPresetComponent)(teamPresetComponent)).numericSkillList.TryGetValue(key, out value) || value == null)
					{
						return;
					}
					num = 4;
					break;
				}
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 4:
					{
						VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 4:
									passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel));
									if (passiveSkill != null)
									{
										num = 7;
										break;
									}
									goto IL_0168;
								default:
									count = value.Count;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_025c;
								case 5:
									if (((CNumericSkill)(cNumericSkill)).PSkillID != 0)
									{
										num = 4;
										break;
									}
									goto IL_0168;
								case 7:
									m_AvailableBuffList.Add(passiveSkill);
									list.Add(ZString.Concat((((PassiveSkill)(passiveSkill)).Id), (string)("-"), (string)(((PassiveSkill)(passiveSkill)).Name)));
									goto IL_0168;
								case 6:
									cNumericSkill = value[num2];
									if (cNumericSkill != null)
									{
										num = 5;
										break;
									}
									goto IL_0168;
								case 2:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_025c;
								case 1:
									num = ((num2 < count) ? 6 : 3);
									break;
								case 3:
									{
										((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComBuffDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
										return;
									}
									IL_025c:
									num = 1;
									break;
									IL_0168:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_010a:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private unsafe void OnClickConfirm()
		{
			int num2 = default;
			Scene scene2 = default;
			int num4 = default;
			int num6 = default;
						goto __obf_state_1041_default;
			__obf_state_1041_default:
				num2 = ((TMP_Dropdown)(((BattleGMBuffViewBase)(this)).u_ComBuffDropdownTMP_Dropdown)).value;
				if (num2 >= 0)
				{
					goto __obf_state_1041_0;
				}
				goto IL_0024;
			__obf_state_1041_0:
				if (num2 < m_AvailableBuffList.Count)
				{
					goto __obf_state_1041_1;
				}
				goto IL_0024;
			__obf_state_1041_3:
				Log.Warning((string)("[BattleGMBuffView] 未选中有效的 Buff"));
				return;
			__obf_state_1041_1:
				if (((BattleGMBuffView)(this)).TrySelected(out scene2, out num4, out num6))
				{
					goto __obf_state_1041_4;
				}
				return;
			__obf_state_1041_4:
				{
					PassiveSkill passiveSkill = m_AvailableBuffList[num2];
					Scene scene = scene2;
					int num3 = num4;
					int num5 = num6;
					int num7 = ((PassiveSkill)(passiveSkill)).Id;
					int num8 = ((PassiveSkill)(passiveSkill)).Level;
					TraceRt.ViewEnter((361232460));
					BattleAPI.AddBuff((Scene)(scene), (num3), (num5), (num7), (num8));
					TraceRt.ViewExit();
					return;
				}
			IL_0024:
				goto __obf_state_1041_3;


		}

		private static Scene BattleScene()
		{
			int num = 1;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((Scene)(scene)).CurrentScene();
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		private static BattleWorldSnapshot ReadSnapshot()
		{
			Scene scene = BattleGMBuffView.BattleScene();
			TraceRt.ViewEnter((282026605));
			BattleWorldSnapshot result = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return result;
		}

		private bool TrySelected(out Scene scene, out int teamId, out int logicId)
		{
						goto __obf_state_1042_default;
			__obf_state_1042_1:
				return (byte)(0) != 0;
			__obf_state_1042_0:
				return (byte)(0) != 0;
			__obf_state_1042_3:
				if (m_SelectedTeamIndex >= m_TeamIds.Count)
				{
					goto IL_00fe;
				}
				goto __obf_state_1042_4;
			__obf_state_1042_5:
				if (m_SelectedPlayerIndex >= m_PlayerLogicIds.Count)
				{
					goto IL_0109;
				}
				goto __obf_state_1042_7;
			__obf_state_1042_4:
				if (m_SelectedPlayerIndex >= 0)
				{
					goto __obf_state_1042_5;
				}
				goto IL_0109;
			__obf_state_1042_default:
				scene = BattleGMBuffView.BattleScene();
				teamId = ExprUtility.Multiply((-1691519837), (0));
				logicId = 0;
				if (scene != null)
				{
					goto __obf_state_1042_2;
				}
				goto IL_00fe;
			__obf_state_1042_2:
				if (m_SelectedTeamIndex >= 0)
				{
					goto __obf_state_1042_3;
				}
				goto IL_00fe;
			__obf_state_1042_7:
				{
					teamId = m_TeamIds[m_SelectedTeamIndex];
					logicId = m_PlayerLogicIds[m_SelectedPlayerIndex];
					return (uint)logicId > (uint)(0);
				}
			IL_00fe:
				goto __obf_state_1042_1;
			IL_0109:
				goto __obf_state_1042_0;


		}

		private bool TrySelectedUnit(out BattleWorldUnit unit)
		{
			int num = 1;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((m_PlayerLogicIds[m_SelectedPlayerIndex]));
					num = ((num2 < 0) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					if (m_SelectedPlayerIndex < m_PlayerLogicIds.Count)
					{
						num = 6;
						break;
					}
					goto IL_0092;
				case 6:
					battleWorldSnapshot = BattleGMBuffView.ReadSnapshot();
					num = ((battleWorldSnapshot == null) ? 7 : 4);
					break;
				default:
					unit = default;
					if (m_SelectedPlayerIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_0092;
				case 5:
					{
						unit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
						return (byte)(1) != 0;
					}
					IL_0092:
					num = 0;
					break;
				}
			}
		}

		private void OnClickClose()
		{
			((BaseView)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}
	}
}
