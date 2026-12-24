namespace VGame.YIUI.BattleGM
{
	public sealed class BattleGMAttrView : BattleGMAttrViewBase, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleGMAttrView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMAttrView battleGMAttrView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleGMAttrView)(battleGMAttrView)).AcquireFullNumerics();
								((BattleGMAttrView)(battleGMAttrView)).InitData();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0086:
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

		private readonly List<int> m_TeamIds = new List<int>();

		private readonly List<int> m_PlayerLogicIds = new List<int>();

		private List<NumericSetItemConfig> m_TeamConfigs = new List<NumericSetItemConfig>();

		private List<NumericSetItemConfig> m_UnitConfigs = new List<NumericSetItemConfig>();

		private readonly List<BattleGMAttrItem> m_TeamAttrItems = new List<BattleGMAttrItem>();

		private readonly List<BattleGMAttrItem> m_UnitAttrItems = new List<BattleGMAttrItem>();

		private int m_SelectedTeamIndex;

		private int m_SelectedPlayerIndex;

		private bool m_ItemsCreated;

		private long m_ShownSequence = -1;

		private bool m_FullNumericsOn;

		private Scene m_NumericsScene;

		private Action<NumericSetItemConfig, FP, bool> m_ApplyNumeric;

		protected override void Initialize()
		{
			m_ApplyNumeric = ApplyNumericSet;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrViewBase)(this)).u_ComButtonCloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnTeamDropdownChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnPlayerDropdownChanged)));
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrViewBase)(this)).u_ComButtonCloseUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnTeamDropdownChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnPlayerDropdownChanged)));
			((BattleGMAttrView)(this)).ReleaseFullNumerics();
		}

		protected override void OnDestroy()
		{
			((BattleGMAttrView)(this)).ReleaseFullNumerics();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void InitData()
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<NumericSetItemConfig> teamConfigs = default;
			List<NumericSetItemConfig> unitConfigs = default;
						goto __obf_state_1036_default;
			__obf_state_1036_4:
				((BattleGMAttrView)(this)).CreateAttrItems();
				m_ItemsCreated = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_0163;
			__obf_state_1036_5:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount == 0)
				{
					goto IL_0179;
				}
				goto __obf_state_1036_3;
			__obf_state_1036_2:
				Log.Warning((string)("[BattleGMAttrView] 没有战斗队伍"));
				return;
			__obf_state_1036_3:
				TraceRt.ViewEnter((29728043));
				NumericSetToolConfig.LoadGrouped(out teamConfigs, out unitConfigs);
				TraceRt.ViewExit();
				m_TeamConfigs = teamConfigs;
				m_UnitConfigs = unitConfigs;
				((BattleGMAttrView)(this)).InitTeamDropdown((BattleWorldSnapshot)(battleWorldSnapshot));
				m_SelectedTeamIndex = 0;
				((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).SetValueWithoutNotify((ExprUtility.Multiply((-1691519837), (0))));
				((BattleGMAttrView)(this)).RefreshPlayerDropdown();
				m_SelectedPlayerIndex = 0;
				((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).SetValueWithoutNotify((ExprUtility.Multiply((-1691519837), (0))));
				if (!m_ItemsCreated)
				{
					goto __obf_state_1036_4;
				}
				goto IL_0163;
			__obf_state_1036_default:
				battleWorldSnapshot = BattleGMAttrView.ReadSnapshot();
				if (battleWorldSnapshot != null)
				{
					goto __obf_state_1036_5;
				}
				goto IL_0179;
			__obf_state_1036_1:
				{
					((BattleGMAttrView)(this)).RefreshAttrItems();
					return;
				}
			IL_0163:
				goto __obf_state_1036_1;
			IL_0179:
				goto __obf_state_1036_2;


		}

		private unsafe void InitTeamDropdown(BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			default:
			{
				((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).ClearOptions();
				m_TeamIds.Clear();
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
				try
				{
					int num = 0;
					int num2 = default;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
						{
							BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
							m_TeamIds.Add(battleWorldTeam.TeamId);
							list.Add(ZString.Concat((string)("队伍"), (num2 + (1)), (string)(" (ID:"), (battleWorldTeam.TeamId), (string)(")")));
							num2 += 1;
							goto IL_006d;
						}
						default:
							num3 = ((BattleWorldSnapshot)(snapshot)).TeamCount;
							num2 = 0;
							goto IL_006d;
						case 3:
							num = ((num2 < num3) ? 2 : 1);
							break;
						case 1:
							{
								((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
								return;
							}
							IL_006d:
							num = 3;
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
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<string> list = default;
			string text = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((m_SelectedTeamIndex));
					if (battleWorldTeam.MemberCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					break;
				case 0:
					if (m_SelectedTeamIndex < 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (m_SelectedTeamIndex >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						return;
					}
					num = 3;
					break;
				default:
					((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).ClearOptions();
					m_PlayerLogicIds.Clear();
					battleWorldSnapshot = BattleGMAttrView.ReadSnapshot();
					if (battleWorldSnapshot == null)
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
						num = 8;
						while (true)
						{
							switch (num)
							{
							case 7:
								num = (string.IsNullOrEmpty(text) ? 4 : 0);
								break;
							default:
								num2 = 0;
								goto IL_01fb;
							case 4:
								list.Add(ZString.Concat((num2), (string)("号位")));
								goto IL_014c;
							case 3:
							{
								BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4));
								text = BattleAPI.Name(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)));
								goto IL_0266;
							}
							case 6:
								num2 += 1;
								goto IL_01fb;
							case 0:
								list.Add(ZString.Concat((num2), (string)("-"), (string)(text)));
								goto IL_014c;
							case 1:
							{
								int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num2));
								m_PlayerLogicIds.Add(num3);
								num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num3));
								text = null;
								if (num4 >= 0)
								{
									num = 3;
									break;
								}
								goto IL_0266;
							}
							case 2:
								num = ((num2 >= battleWorldTeam.MemberCount) ? 5 : 1);
								break;
							case 5:
								{
									((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
									return;
								}
								IL_01fb:
								num = 2;
								break;
								IL_0266:
								num = 7;
								break;
								IL_014c:
								num = 6;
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
			((BattleGMAttrView)(this)).RefreshPlayerDropdown();
			m_SelectedPlayerIndex = 0;
			((TMP_Dropdown)(((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
			((BattleGMAttrView)(this)).RefreshAttrItems();
		}

		private void OnPlayerDropdownChanged(int index)
		{
			m_SelectedPlayerIndex = index;
			((BattleGMAttrView)(this)).RefreshAttrItems();
		}

		private void CreateAttrItems()
		{
			int num = 9;
			BattleGMAttrItem battleGMAttrItem = default;
			int count2 = default;
			int num3 = default;
			int count = default;
			int num2 = default;
			BattleGMAttrItem battleGMAttrItem2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Transform)(battleGMAttrItem.OwnerRectTransform)).SetParent((Transform)(((BattleGMAttrViewBase)(this)).u_ComTeamAttrContainerRectTransform), (((byte)(0))) != 0);
					m_TeamAttrItems.Add(battleGMAttrItem);
					break;
				default:
					count2 = m_TeamConfigs.Count;
					num3 = 0;
					goto IL_0131;
				case 0:
					count = m_UnitConfigs.Count;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0125;
				case 5:
					((Transform)(battleGMAttrItem2.OwnerRectTransform)).SetParent((Transform)(((BattleGMAttrViewBase)(this)).u_ComUnitAttrContainerRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					m_UnitAttrItems.Add(battleGMAttrItem2);
					goto IL_00fb;
				case 7:
					battleGMAttrItem2 = YIUIFactory.CreateCommon<BattleGMAttrItem>();
					if (battleGMAttrItem2 != null)
					{
						num = 5;
						continue;
					}
					goto IL_00fb;
				case 3:
					num = ((num3 >= count2) ? 0 : 6);
					continue;
				case 6:
					battleGMAttrItem = YIUIFactory.CreateCommon<BattleGMAttrItem>();
					if (battleGMAttrItem != null)
					{
						num = 8;
						continue;
					}
					break;
				case 4:
					num3 += 1;
					goto IL_0131;
				case 2:
					if (num2 < count)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0125;
					}
					IL_0125:
					num = 2;
					continue;
					IL_0131:
					num = 3;
					continue;
					IL_00fb:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		private void RefreshAttrItems()
		{
			int num2 = default;
			int count3 = default;
			int num3 = default;
			int count4 = default;
			int count = default;
			int count2 = default;
						goto __obf_state_1037_default;
			__obf_state_1037_0:
				if (num2 < count3)
				{
					goto __obf_state_1037_4;
				}
				goto IL_0034;
			__obf_state_1037_3:
				if (num3 >= count4)
				{
					goto IL_012e;
				}
				goto __obf_state_1037_6;
			__obf_state_1037_7:
				count3 = m_UnitAttrItems.Count;
				count = m_UnitConfigs.Count;
				num2 = 0;
				goto IL_00d9;
			__obf_state_1037_default:
				count2 = m_TeamAttrItems.Count;
				count4 = m_TeamConfigs.Count;
				num3 = 0;
				goto IL_003d;
			__obf_state_1037_8:
				if (num3 < count2)
				{
					goto __obf_state_1037_3;
				}
				goto IL_012e;
			__obf_state_1037_4:
				if (num2 < count)
				{
					goto __obf_state_1037_5;
				}
				goto IL_0034;
			__obf_state_1037_6:
				((BattleGMAttrItem)(m_TeamAttrItems[num3])).SetData((NumericSetItemConfig)(m_TeamConfigs[num3]), (Action<NumericSetItemConfig, FP, bool>)(m_ApplyNumeric));
				num3 += 1;
				goto IL_003d;
			__obf_state_1037_5:
				((BattleGMAttrItem)(m_UnitAttrItems[num2])).SetData((NumericSetItemConfig)(m_UnitConfigs[num2]), (Action<NumericSetItemConfig, FP, bool>)(m_ApplyNumeric));
				num2 += 1;
				goto IL_00d9;
			__obf_state_1037_1:
				{
					((BattleGMAttrView)(this)).ShowCurrentValues();
					return;
				}
			IL_0034:
				goto __obf_state_1037_1;
			IL_003d:
				goto __obf_state_1037_8;
			IL_00d9:
				goto __obf_state_1037_0;
			IL_012e:
				goto __obf_state_1037_7;


		}

		private void ApplyNumericSet(NumericSetItemConfig config, FP value, bool clearOthers)
		{
			if (config == null)
			{
				return;
			}
			int num5 = default;
			int num3 = default;
			Scene scene2 = default;
						goto __obf_state_1038_default;
			__obf_state_1038_5:
				num5 = m_PlayerLogicIds[m_SelectedPlayerIndex];
				if (num5 == 0)
				{
					return;
				}
				goto IL_00cc;
			__obf_state_1038_4:
				if (m_SelectedTeamIndex >= m_TeamIds.Count)
				{
					return;
				}
				goto __obf_state_1038_6;
			__obf_state_1038_6:
				num3 = m_TeamIds[m_SelectedTeamIndex];
				num5 = ExprUtility.Multiply((-1691519837), (0));
				if (!config.bTeam)
				{
					goto __obf_state_1038_0;
				}
				goto IL_00cc;
			__obf_state_1038_2:
				if (m_SelectedTeamIndex < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1038_4;
			__obf_state_1038_7:
				if (m_SelectedPlayerIndex < m_PlayerLogicIds.Count)
				{
					goto __obf_state_1038_5;
				}
				return;
			__obf_state_1038_default:
				scene2 = BattleGMAttrView.BattleScene();
				if (scene2 == null)
				{
					return;
				}
				goto __obf_state_1038_2;
			__obf_state_1038_0:
				if (m_SelectedPlayerIndex >= 0)
				{
					goto __obf_state_1038_7;
				}
				return;
			__obf_state_1038_1:
				{
					Scene scene = scene2;
					int num2 = num3;
					int num4 = num5;
					cfg.numeric.ENumericId nid = config.nid;
					bool flag = clearOthers;
					TraceRt.ViewEnter((ExprUtility.Xor((-1386174810), (-1291320997))));
					BattleAPI.SetNumericBase((Scene)(scene), (num2), (num4), (cfg.numeric.ENumericId)((int)nid), (value), ((flag ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					return;
				}
			IL_00cc:
				goto __obf_state_1038_1;


		}

		private void ShowCurrentValues()
		{
			int num = 14;
			FP fP3 = default;
			int num5 = default;
			bool flag = default;
			bool flag2 = default;
			int num10 = default;
			int num7 = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num9 = default;
			NumericSetItemConfig numericSetItemConfig = default;
			int count = default;
			NumericSetItemConfig numericSetItemConfig2 = default;
			BattleGMAttrView battleGMAttrView2 = default;
			BattleGMAttrView battleGMAttrView3 = default;
			long shownSequence = default;
			int num8 = default;
			int count4 = default;
			int count3 = default;
			int count2 = default;
			FP fP5 = default;
			int num4 = default;
			while (true)
			{
				FP fP6;
				int num3;
				int num11;
				BattleGMAttrView battleGMAttrView;
				long num6;
				FP fP;
				switch (num)
				{
				case 16:
				{
					FP fP2 = fP3;
					((BattleGMAttrItem)(m_UnitAttrItems[num5])).ShowCurrent(((flag ? ((byte)1) : ((byte)0))) != 0, (fP2));
					num5 += 1;
					goto IL_0259;
				}
				case 11:
					if (m_SelectedPlayerIndex < m_PlayerLogicIds.Count)
					{
						num = 21;
						break;
					}
					goto IL_028f;
				case 17:
					flag2 = (byte)num10 != 0;
					if (!flag2)
					{
						fP6 = FP.Zero;
						goto IL_052c;
					}
					num = 28;
					break;
				case 25:
					if (num7 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0406;
				case 5:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num9)).NumericStart;
					goto IL_028f;
				case 22:
					numericSetItemConfig = m_UnitConfigs[num5];
					if (battleWorldSnapshot != null)
					{
						num = 13;
						break;
					}
					goto IL_0115;
				case 23:
					if (num5 < count)
					{
						num = 3;
						break;
					}
					return;
				case 19:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_053a;
				case 21:
					num9 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((m_PlayerLogicIds[m_SelectedPlayerIndex]));
					if (num9 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_028f;
				case 4:
					num11 = (((BattleWorldSnapshot)(battleWorldSnapshot)).HasNumeric((cfg.numeric.ENumericId)((int)numericSetItemConfig2.nid)) ? 1 : 0);
					goto IL_051e;
				case 6:
					battleGMAttrView = battleGMAttrView2;
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
					goto IL_050e;
				case 28:
					fP6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Numeric((num7), (cfg.numeric.ENumericId)((int)numericSetItemConfig2.nid));
					goto IL_052c;
				case 27:
					battleGMAttrView3.m_ShownSequence = shownSequence;
					num7 = -1;
					num2 = -1;
					if (battleWorldSnapshot != null)
					{
						num = 18;
						break;
					}
					goto IL_028f;
				case 12:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_051e;
				case 0:
					if (num8 < count4)
					{
						num = 29;
						break;
					}
					goto IL_00a3;
				case 2:
					count3 = m_TeamAttrItems.Count;
					count4 = m_TeamConfigs.Count;
					num8 = 0;
					goto IL_049c;
				default:
					battleWorldSnapshot = BattleGMAttrView.ReadSnapshot();
					if (battleWorldSnapshot == null)
					{
						battleGMAttrView2 = this;
						num = 26;
					}
					else
					{
						battleGMAttrView2 = this;
						num = 6;
					}
					break;
				case 1:
					count = m_UnitAttrItems.Count;
					count2 = m_UnitConfigs.Count;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0259;
				case 15:
					if (m_SelectedTeamIndex < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						num = 24;
						break;
					}
					goto IL_028f;
				case 10:
					num3 = (((BattleWorldSnapshot)(battleWorldSnapshot)).HasNumeric((cfg.numeric.ENumericId)((int)numericSetItemConfig.nid)) ? 1 : 0);
					goto IL_053a;
				case 20:
					if (num8 < count3)
					{
						num = 0;
						break;
					}
					goto IL_00a3;
				case 3:
					if (num5 < count2)
					{
						num = 22;
						break;
					}
					return;
				case 29:
					numericSetItemConfig2 = m_TeamConfigs[num8];
					if (battleWorldSnapshot != null)
					{
						num = 25;
						break;
					}
					goto IL_0406;
				case 9:
					fP = ((BattleWorldSnapshot)(battleWorldSnapshot)).Numeric((num2), (cfg.numeric.ENumericId)((int)numericSetItemConfig.nid));
					goto IL_0548;
				case 7:
				{
					FP fP4 = fP5;
					((BattleGMAttrItem)(m_TeamAttrItems[num8])).ShowCurrent(((flag2 ? ((byte)1) : ((byte)0))) != 0, (fP4));
					num8 += 1;
					goto IL_049c;
				}
				case 24:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((m_SelectedTeamIndex)).NumericStart;
					if (m_SelectedPlayerIndex >= 0)
					{
						num = 11;
						break;
					}
					goto IL_028f;
				case 26:
					battleGMAttrView = battleGMAttrView2;
					num6 = -1;
					goto IL_050e;
				case 18:
					if (m_SelectedTeamIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 15;
						break;
					}
					goto IL_028f;
				case 8:
					flag = (byte)num4 != 0;
					if (!flag)
					{
						fP = FP.Zero;
						goto IL_0548;
					}
					num = 9;
					break;
				case 13:
					{
						if (num2 >= 0)
						{
							num = 10;
							break;
						}
						goto IL_0115;
					}
					IL_053a:
					num4 = num3;
					num = 8;
					break;
					IL_0548:
					fP3 = fP;
					num = 16;
					break;
					IL_0115:
					num = 19;
					break;
					IL_0259:
					num = 23;
					break;
					IL_0406:
					num = 12;
					break;
					IL_049c:
					num = 20;
					break;
					IL_00a3:
					num = 1;
					break;
					IL_028f:
					num = 2;
					break;
					IL_050e:
					shownSequence = num6;
					battleGMAttrView3 = battleGMAttrView;
					num = 27;
					break;
					IL_051e:
					num10 = num11;
					num = 17;
					break;
					IL_052c:
					fP5 = fP6;
					num = 7;
					break;
				}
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
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence != m_ShownSequence)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((BattleGMAttrView)(this)).ShowCurrentValues();
					return;
				}
				battleWorldSnapshot = BattleGMAttrView.ReadSnapshot();
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 2;
			}
		}

		private static Scene BattleScene()
		{
			int num = 2;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return ((Scene)(scene)).CurrentScene();
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 0;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		private static BattleWorldSnapshot ReadSnapshot()
		{
			Scene scene = BattleGMAttrView.BattleScene();
			TraceRt.ViewEnter((189062000));
			BattleWorldSnapshot result = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return result;
		}

		private void AcquireFullNumerics()
		{
			Scene scene = default;
						goto __obf_state_1039_default;
			__obf_state_1039_2:
				scene = BattleGMAttrView.BattleScene();
				if (scene != null)
				{
					goto __obf_state_1039_0;
				}
				return;
			__obf_state_1039_default:
				if (m_FullNumericsOn)
				{
					return;
				}
				goto __obf_state_1039_2;
			__obf_state_1039_0:
				BattleAPI.RequestFullNumerics((Scene)(scene), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				m_NumericsScene = scene;
				m_FullNumericsOn = (byte)(1) != 0;
				return;


		}

		public void ReleaseFullNumerics()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!m_FullNumericsOn)
					{
						return;
					}
					break;
				case 0:
					BattleAPI.RequestFullNumerics((Scene)(m_NumericsScene), (((byte)(0))) != 0);
					m_NumericsScene = null;
					m_FullNumericsOn = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		private void OnClickClose()
		{
			((BaseView)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
