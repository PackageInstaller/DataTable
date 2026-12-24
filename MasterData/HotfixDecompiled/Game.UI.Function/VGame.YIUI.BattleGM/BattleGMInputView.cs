namespace VGame.YIUI.BattleGM
{
	public sealed class BattleGMInputView : BattleGMInputViewBase, IYIUIUpdate
	{
		private enum ECategory
		{
			Atk,
			Move,
			AnyVKey,
			BonusScene,
			Change
		}

		private struct ChangeMemberInfo
		{
			public int LogicId;

			public int ConfigId;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleGMInputView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMInputView battleGMInputView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleGMInputView)(battleGMInputView)).InitData();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00bb:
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

		private List<int> m_AtkKeys = new List<int>();

		private List<int> m_MoveKeys = new List<int>();

		private List<int> m_AllKeys = new List<int>();

		private List<int> m_BonusSceneIds = new List<int>();

		private List<string> m_BonusSceneNames = new List<string>();

		private List<int> m_CurrentVKeyValues = new List<int>();

		private readonly List<ChangeMemberInfo> m_ChangeMembers = new List<ChangeMemberInfo>();

		private readonly List<int> m_ChangeSkillIds = new List<int>();

		private int m_LastChangeMember0Id = -1;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMInputViewBase)(this)).u_ComButtonCloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnCategoryChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnChangeRoleChanged)));
			((UnityEvent<bool>)(((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(OnEnemyToggleChanged)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMInputViewBase)(this)).u_ComInputButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickInput)));
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMInputViewBase)(this)).u_ComButtonCloseUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnCategoryChanged)));
			((UnityEvent<int>)(((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnChangeRoleChanged)));
			((UnityEvent<bool>)(((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle.onValueChanged)).RemoveListener((UnityAction<bool>)(new UnityAction<bool>(OnEnemyToggleChanged)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMInputViewBase)(this)).u_ComInputButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickInput)));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void InitData()
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount == 0)
					{
						goto IL_004d;
					}
					num = 0;
					break;
				case 2:
					Log.Warning((string)("[BattleGMInputView] 没有战斗队伍"));
					return;
				default:
					battleWorldSnapshot = BattleGMInputView.ReadSnapshot();
					if (battleWorldSnapshot != null)
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 0:
					{
						((BattleGMInputView)(this)).InitVKeyCategories();
						((BattleGMInputView)(this)).InitBonusSceneList();
						((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).ClearOptions();
						VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
						try
						{
							switch (0)
							{
							default:
								list.Add("Atk");
								list.Add("Move");
								list.Add("AnyVKey");
								list.Add("BonusScene");
								list.Add("Change");
								((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
								break;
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
						switch (0)
						{
						}
						((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
						((BattleGMInputView)(this)).RefreshSecondaryDropdown((0));
						return;
					}
					IL_004d:
					num = 2;
					break;
				}
			}
		}

		private void InitVKeyCategories()
		{
			switch (0)
			{
			default:
			{
				EVKeyType[] array = new EVKeyType[2];
				array[0] = (EVKeyType)2;
				array[1] = (EVKeyType)(4);
				m_AtkKeys = BattleAPI.GetVKeyByTypes((array));
				EVKeyType[] array2 = new EVKeyType[2];
				array2[0] = (EVKeyType)3;
				array2[1] = (EVKeyType)5;
				m_MoveKeys = BattleAPI.GetVKeyByTypes((array2));
				m_AllKeys.Clear();
				IEnumerator enumerator = Enum.GetValues(typeof(EInputKey)).GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						EInputKey item = (EInputKey)enumerator.Current;
						m_AllKeys.Add((int)item);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		private void InitBonusSceneList()
		{
			switch (0)
			{
			default:
			{
				m_BonusSceneIds.Clear();
				m_BonusSceneNames.Clear();
				List<CBonusScene>.Enumerator enumerator = ((TbBonusScene)(((Tables)(CfgManager.tables)).TbBonusScene)).DataList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						CBonusScene current = enumerator.Current;
						m_BonusSceneIds.Add(((CBonusScene)(current)).Id);
						m_BonusSceneNames.Add(((CBonusScene)(current)).Name);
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

		private void OnCategoryChanged(int index)
		{
			((BattleGMInputView)(this)).RefreshSecondaryDropdown((index));
		}

		private unsafe void RefreshSecondaryDropdown(int categoryIndex)
		{
			int num = 0;
			ECategory eCategory = default;
			List<string> list = default;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).gameObject)).SetActive((((byte)(0))) != 0);
					((BattleGMInputView)(this)).SetChangeDropdownsActive((((byte)(1))) != 0);
					((BattleGMInputView)(this)).RefreshChangeRoleDropdown();
					return;
				default:
					eCategory = (ECategory)categoryIndex;
					num = ((eCategory != (ECategory)(4)) ? 1 : 2);
					break;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).gameObject)).SetActive((((byte)(1))) != 0);
					((BattleGMInputView)(this)).SetChangeDropdownsActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					m_CurrentVKeyValues.Clear();
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
					try
					{
						switch (eCategory)
						{
						case ECategory.Atk:
							num = 7;
							goto IL_0102;
						case ECategory.BonusScene:
							num = 2;
							goto IL_0102;
						case ECategory.AnyVKey:
							num = 5;
							goto IL_0102;
						case ECategory.Move:
							num = 6;
							goto IL_0102;
						default:
							{
								num = 0;
								goto IL_0102;
							}
							IL_0102:
							while (true)
							{
								switch (num)
								{
								case 1:
									list.Add(m_BonusSceneNames[num2]);
									num2 += 1;
									goto IL_01e1;
								default:
									((BattleGMInputView)(this)).FillVKeyOptions((List<int>)(m_AtkKeys), (List<string>)(list));
									break;
								case 5:
									((BattleGMInputView)(this)).FillVKeyOptions((List<int>)(m_AllKeys), (List<string>)(list));
									break;
								case 2:
									count = m_BonusSceneNames.Count;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01e1;
								case 6:
									((BattleGMInputView)(this)).FillVKeyOptions((List<int>)(m_MoveKeys), (List<string>)(list));
									break;
								case 4:
									m_CurrentVKeyValues.AddRange(m_BonusSceneIds);
									break;
								case 3:
									num = ((num2 >= count) ? 4 : 1);
									continue;
								case 0:
									{
										((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).ClearOptions();
										((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
										((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
										return;
									}
									IL_01e1:
									num = 3;
									continue;
								}
								break;
							}
							goto default;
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

		private void FillVKeyOptions(List<int> keys, List<string> options)
		{
			switch (0)
			{
			default:
			{
				List<int>.Enumerator enumerator = keys.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						int current = enumerator.Current;
						m_CurrentVKeyValues.Add(current);
						EInputKey eInputKey = (EInputKey)current;
						options.Add(eInputKey.ToString());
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

		private void SetChangeDropdownsActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnEnemyToggleChanged(bool isOn)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleGMInputView)(this)).RefreshChangeRoleDropdown();
					return;
				}
				if (((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).value == 4)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void RefreshChangeRoleDropdown()
		{
			switch (0)
			{
			default:
			{
				m_ChangeMembers.Clear();
				m_LastChangeMember0Id = -1;
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
				try
				{
					int num = 5;
					BattleWorldTeam battleWorldTeam = default;
					string text = default;
					int num6 = default;
					int num7 = default;
					int configId = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num2 = default;
					int num3 = default;
					int num5 = default;
					while (true)
					{
						int num4;
						switch (num)
						{
						case 13:
							list.Add(ZString.Concat((battleWorldTeam.TeamId), (string)(" - "), (string)(text)));
							num6 = ExprUtility.Add((num6), (1));
							goto IL_01e8;
						case 7:
							m_ChangeMembers.Add(new ChangeMemberInfo
							{
								LogicId = num7,
								ConfigId = configId
							});
							if (string.IsNullOrEmpty(text))
							{
								text = "未知";
							}
							num = 13;
							break;
						case 2:
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
							goto IL_01d0;
						case 1:
							num4 = 0;
							goto IL_0382;
						case 15:
							num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num6));
							configId = 0;
							text = null;
							num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num7));
							if (num2 >= 0)
							{
								num = 10;
								break;
							}
							goto IL_01dc;
						case 14:
							if (num3 < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
							{
								num = 9;
								break;
							}
							goto IL_02ea;
						case 6:
							num4 = 1;
							goto IL_0382;
						case 4:
							m_LastChangeMember0Id = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (0));
							goto IL_0220;
						case 8:
							num6 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01e8;
						case 12:
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).ClearOptions();
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
							if (list.Count > 0)
							{
								num = 2;
								break;
							}
							goto IL_01d0;
						case 0:
							num3 = num5;
							if (battleWorldSnapshot != null)
							{
								num = 14;
								break;
							}
							goto IL_02ea;
						case 11:
							if (num6 < battleWorldTeam.MemberCount)
							{
								num = 15;
								break;
							}
							goto IL_02ea;
						default:
							battleWorldSnapshot = BattleGMInputView.ReadSnapshot();
							num = ((!((Toggle)(((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle)).isOn) ? 1 : 6);
							break;
						case 9:
							battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
							if (battleWorldTeam.MemberCount > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 4;
								break;
							}
							goto IL_0220;
						case 10:
						{
							BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
							configId = battleWorldUnit.ConfigId;
							text = BattleAPI.Name(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)));
							goto IL_01dc;
						}
						case 3:
							{
								((BattleGMInputView)(this)).RefreshChangeSkillDropdown();
								return;
							}
							IL_01dc:
							num = 7;
							break;
							IL_0382:
							num5 = num4;
							num = 0;
							break;
							IL_01d0:
							num = 3;
							break;
							IL_0220:
							num = 8;
							break;
							IL_01e8:
							num = 11;
							break;
							IL_02ea:
							num = 12;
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

		private void OnChangeRoleChanged(int index)
		{
			((BattleGMInputView)(this)).RefreshChangeSkillDropdown();
		}

		private unsafe void RefreshChangeSkillDropdown()
		{
			switch (0)
			{
			default:
			{
				m_ChangeSkillIds.Clear();
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
				try
				{
					int num = 5;
					int num3 = default;
					CChangeAtk cChangeAtk = default;
					List<CChangeAtk> list2 = default;
					int num2 = default;
					CChangeAtk cChangeAtk2 = default;
					int count = default;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (num3 < m_ChangeMembers.Count)
							{
								num = 3;
								break;
							}
							goto IL_0138;
						case 8:
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown)).ClearOptions();
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown)).AddOptions((List<string>)(list));
							if (list.Count > 0)
							{
								num = 0;
								break;
							}
							return;
						case 9:
							cChangeAtk = list2[num2];
							cChangeAtk2 = ((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).Get((((CChangeSkill)(cChangeAtk)).OwnerID), (((CChangeSkill)(cChangeAtk)).Id));
							num = ((cChangeAtk2 == null) ? 1 : 2);
							break;
						default:
							num3 = ((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).value;
							if (num3 >= 0)
							{
								num = 4;
								break;
							}
							goto IL_0138;
						case 3:
							list2 = BattleAPI.GetChangeSkillList((m_ChangeMembers[num3].ConfigId));
							count = list2.Count;
							num2 = 0;
							goto IL_0285;
						case 6:
							m_ChangeSkillIds.Add(((CChangeSkill)(cChangeAtk)).Id);
							num2 += 1;
							goto IL_0285;
						case 2:
							list.Add(ZString.Concat((((CChangeSkill)(cChangeAtk)).Id), (string)("-"), (string)(((CChangeSkill)(cChangeAtk2)).Desc)));
							goto IL_0239;
						case 7:
							if (num2 < count)
							{
								num = 9;
								break;
							}
							goto IL_0138;
						case 0:
							((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown)).SetValueWithoutNotify((0));
							return;
						case 1:
							{
								list.Add(ZString.Concat((((CChangeSkill)(cChangeAtk)).Id)));
								goto IL_0239;
							}
							IL_0239:
							num = 6;
							break;
							IL_0285:
							num = 7;
							break;
							IL_0138:
							num = 8;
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

		private unsafe void OnClickInput()
		{
			int num = 14;
			int num9 = default;
			int num2 = default;
			Scene scene2 = default;
			int num3 = default;
			EInputKey eInputKey2 = default;
			int num11 = default;
			int num14 = default;
			Scene scene4 = default;
			ECategory eCategory = default;
			int num13 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num9 = m_BonusSceneIds[num2];
					scene2 = BattleGMInputView.BattleScene();
					if (scene2 != null)
					{
						num = 11;
						break;
					}
					return;
				case 11:
				{
					Scene scene = scene2;
					int num4 = num3;
					int num5 = ExprUtility.Multiply((-1468429859), (1466438143));
					int num6 = 1;
					int num7 = 1;
					int num8 = num9;
					int num10 = 0;
					TraceRt.ViewEnter((157484138));
					BattleAPI.PostInput((Scene)(scene), (num4), (EInputKey)(num5), (((byte)num6)) != 0, (((byte)num7)) != 0, (num8), (((byte)num10)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 5:
					eInputKey2 = (EInputKey)m_CurrentVKeyValues[num11];
					if (eInputKey2 != EInputKey.None)
					{
						num = 7;
						break;
					}
					return;
				case 16:
					if (num14 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					return;
				case 8:
					if (num14 < m_ChangeSkillIds.Count)
					{
						num = 15;
						break;
					}
					return;
				case 10:
					scene4 = BattleGMInputView.BattleScene();
					if (scene4 != null)
					{
						num = 9;
						break;
					}
					return;
				case 9:
				{
					Scene scene3 = scene4;
					int num12 = num3;
					EInputKey eInputKey = eInputKey2;
					TraceRt.ViewEnter((ExprUtility.Multiply((1032495633), (523898558))));
					BattleAPI.TryManualCondition((Scene)(scene3), (num12), (EInputKey)((int)eInputKey));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					num2 = ((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).value;
					if (num2 >= 0)
					{
						num = 0;
						break;
					}
					return;
				case 12:
					eCategory = (ECategory)((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).value;
					switch (eCategory)
					{
					case ECategory.Atk:
					case ECategory.Move:
					case ECategory.AnyVKey:
						num = 2;
						break;
					default:
						return;
					case ECategory.Change:
						num = 3;
						break;
					case ECategory.BonusScene:
						num = 4;
						break;
					}
					break;
				case 15:
					((InputComponent)(InputComponent.Instance)).FreshChangeInputConf((m_ChangeSkillIds[num14]), (m_ChangeMembers[num13].LogicId), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((BattleGMInputView)(this)).PostTeamKey((num3), (EInputKey)(ExprUtility.Add((-603827156), (603827175))));
					return;
				case 3:
					num13 = ((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown)).value;
					num14 = ((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown)).value;
					if (num13 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 7:
					num = ((eCategory != (ECategory)2) ? 17 : 10);
					break;
				case 1:
					if (num13 < m_ChangeMembers.Count)
					{
						num = 16;
						break;
					}
					return;
				case 13:
					if (num11 < m_CurrentVKeyValues.Count)
					{
						num = 5;
						break;
					}
					return;
				case 17:
					((BattleGMInputView)(this)).PostTeamKey((num3), (EInputKey)((int)eInputKey2));
					return;
				case 2:
					num11 = ((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown)).value;
					if (num11 >= 0)
					{
						num = 13;
						break;
					}
					return;
				default:
					flag = ((Toggle)(((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle)).isOn;
					if (!BattleGMInputView.TryTeamId(((flag ? ((byte)1) : ((byte)0))) != 0, out num3))
					{
						return;
					}
					num = 12;
					break;
				case 0:
					if (num2 < m_BonusSceneIds.Count)
					{
						num = 6;
						break;
					}
					return;
				}
			}
		}

		private void PostTeamKey(int teamId, EInputKey key)
		{
			int num = 1;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene2 = BattleGMInputView.BattleScene();
					if (scene2 == null)
					{
						return;
					}
					break;
				case 0:
				{
					Scene scene = scene2;
					int num2 = 1;
					int num3 = 1;
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((398702219));
					BattleAPI.PostInput((Scene)(scene), (teamId), (EInputKey)((int)key), (((byte)num2)) != 0, (((byte)num3)) != 0, (num4), (((byte)num5)) != 0);
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe void OnUpdate()
		{
			int num = 2;
			int num2 = default;
			int num5 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference = default;
			int num4 = default;
			while (true)
			{
				int num3;
				int num6;
				switch (num)
				{
				case 4:
					((BattleGMInputView)(this)).RefreshChangeRoleDropdown();
					return;
				case 5:
					num2 = num5;
					if (num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					if (reference.MemberCount > 0)
					{
						num = 1;
						break;
					}
					num3 = -1;
					goto IL_019d;
				case 0:
					battleWorldSnapshot = BattleGMInputView.ReadSnapshot();
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 8;
					break;
				default:
					if (((TMP_Dropdown)(((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown)).value != 4)
					{
						return;
					}
					num = 0;
					break;
				case 9:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0190;
				case 7:
					num6 = 0;
					goto IL_0190;
				case 1:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_019d;
				case 3:
					if (num4 != m_LastChangeMember0Id)
					{
						num = 4;
						break;
					}
					return;
				case 8:
					{
						num = (((Toggle)(((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle)).isOn ? 9 : 7);
						break;
					}
					IL_0190:
					num5 = num6;
					num = 5;
					break;
					IL_019d:
					num4 = num3;
					num = 3;
					break;
				}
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
				case 1:
					return null;
				case 0:
					return ((Scene)(scene)).CurrentScene();
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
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
			Scene scene = BattleGMInputView.BattleScene();
			TraceRt.ViewEnter((408798961));
			BattleWorldSnapshot result = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return result;
		}

		private static bool TryTeamId(bool enemy, out int teamId)
		{
			int num = 3;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					if (num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						goto IL_002a;
					}
					num = 1;
					break;
				case 5:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c9;
				default:
					teamId = 0;
					battleWorldSnapshot = BattleGMInputView.ReadSnapshot();
					num = ((!enemy) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num2 = num4;
					if (battleWorldSnapshot != null)
					{
						num = 4;
						break;
					}
					goto IL_002a;
				case 2:
					num3 = 0;
					goto IL_00c9;
				case 1:
					{
						teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TeamId;
						return (byte)(1) != 0;
					}
					IL_00c9:
					num4 = num3;
					num = 6;
					break;
					IL_002a:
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
