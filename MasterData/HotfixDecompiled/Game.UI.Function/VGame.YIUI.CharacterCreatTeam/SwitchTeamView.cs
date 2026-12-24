namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class SwitchTeamView : SwitchTeamViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public cfg.ip_character.IPCharacterEnum ip;

			internal bool <GetCharacter>b__0(IPCharacterData x)
			{
				return x.IP == ip;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							goto IL_00d8;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d8:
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

		private const int DefaultMaxTeamerCount = 4;

		private int _maxTeamerCount = 4;

		private const int MinTeamerCount = 3;

		private static readonly HashSet<cfg.TeamName.TeamID> ExcludedTeamIDs;

		private YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> _teamScroll;

		private readonly List<CTeamsNameConf> _teamConfigs = new List<CTeamsNameConf>();

		private readonly HashSet<cfg.TeamName.TeamID> _disabledIDs = new HashSet<cfg.TeamName.TeamID>();

		private cfg.TeamName.TeamID _selectedID;

		private List<IPCharacterData> _pendingMembers;

		private readonly List<IPCharacterData> _candidatePool = new List<IPCharacterData>();

		protected override void Initialize()
		{
			_teamScroll = new YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>(((SwitchTeamViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, OnTeamItemRenderer);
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
			_teamConfigs.Clear();
			((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Clear();
			_candidatePool.Clear();
			_pendingMembers = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update(int selectedTeamNameID)
		{
			int num = 5;
			SwitchTeamView switchTeamView2 = default;
			SwitchTeamView switchTeamView3 = default;
			int selectedID = default;
			YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> yIUILoopScroll = default;
			while (true)
			{
				SwitchTeamView switchTeamView;
				int num2;
				switch (num)
				{
				case 2:
					return;
				case 0:
					switchTeamView = switchTeamView2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ae;
				case 1:
				{
					switchTeamView3._selectedID = (cfg.TeamName.TeamID)selectedID;
					_pendingMembers = null;
					((SwitchTeamView)(this)).LoadTeamConfigs();
					((SwitchTeamView)(this)).RefreshDisabled();
					YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> teamScroll = _teamScroll;
					if (teamScroll == null)
					{
						yIUILoopScroll = teamScroll;
						num = 2;
					}
					else
					{
						yIUILoopScroll = teamScroll;
						num = 4;
					}
					break;
				}
				default:
					if (selectedTeamNameID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						switchTeamView2 = this;
						num = 0;
					}
					else
					{
						switchTeamView2 = this;
						num = 3;
					}
					break;
				case 3:
					switchTeamView = switchTeamView2;
					num2 = selectedTeamNameID;
					goto IL_00ae;
				case 4:
					{
						((YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>)(yIUILoopScroll)).SetDataRefresh((IList<CTeamsNameConf>)(_teamConfigs));
						return;
					}
					IL_00ae:
					selectedID = num2;
					switchTeamView3 = switchTeamView;
					num = 1;
					break;
				}
			}
		}

		public List<IPCharacterData> TakePendingMembers()
		{
			List<IPCharacterData> pendingMembers = _pendingMembers;
			_pendingMembers = null;
			return pendingMembers;
		}

		public void SetMaxTeamCount(int maxTeamCount)
		{
			int num = 2;
			SwitchTeamView switchTeamView3 = default;
			SwitchTeamView switchTeamView = default;
			int maxTeamerCount = default;
			while (true)
			{
				SwitchTeamView switchTeamView2;
				int num2;
				switch (num)
				{
				case 1:
					switchTeamView2 = switchTeamView3;
					num2 = 4;
					goto IL_0064;
				case 3:
					switchTeamView2 = switchTeamView3;
					num2 = maxTeamCount;
					goto IL_0064;
				case 0:
					{
						switchTeamView._maxTeamerCount = maxTeamerCount;
						return;
					}
					IL_0064:
					maxTeamerCount = num2;
					switchTeamView = switchTeamView2;
					num = 0;
					continue;
				}
				if (maxTeamCount <= ExprUtility.Multiply((-1691519837), (0)))
				{
					switchTeamView3 = this;
					num = 1;
				}
				else
				{
					switchTeamView3 = this;
					num = 3;
				}
			}
		}

		public void RefreshSelection(int selectedTeamNameID)
		{
			int num = 3;
			SwitchTeamView switchTeamView = default;
			YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> yIUILoopScroll = default;
			SwitchTeamView switchTeamView3 = default;
			int selectedID = default;
			while (true)
			{
				SwitchTeamView switchTeamView2;
				int num2;
				switch (num)
				{
				case 6:
					switchTeamView2 = switchTeamView;
					num2 = selectedTeamNameID;
					goto IL_00e2;
				case 0:
					return;
				case 5:
					switchTeamView2 = switchTeamView;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				case 4:
				{
					YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> teamScroll = _teamScroll;
					if (teamScroll == null)
					{
						yIUILoopScroll = teamScroll;
						num = 0;
					}
					else
					{
						yIUILoopScroll = teamScroll;
						num = 2;
					}
					break;
				}
				case 7:
					((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Remove((cfg.TeamName.TeamID)((int)_selectedID));
					goto IL_00ae;
				case 1:
					switchTeamView3._selectedID = (cfg.TeamName.TeamID)selectedID;
					_pendingMembers = null;
					if (_selectedID != cfg.TeamName.TeamID.None)
					{
						num = 7;
						break;
					}
					goto IL_00ae;
				default:
					if (selectedTeamNameID <= 0)
					{
						switchTeamView = this;
						num = 5;
					}
					else
					{
						switchTeamView = this;
						num = 6;
					}
					break;
				case 2:
					{
						((YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>)(yIUILoopScroll)).RefreshCells();
						return;
					}
					IL_00e2:
					selectedID = num2;
					switchTeamView3 = switchTeamView2;
					num = 1;
					break;
					IL_00ae:
					num = 4;
					break;
				}
			}
		}

		public void RefreshAvailability()
		{
			int num = 3;
			YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 0:
					((SwitchTeamView)(this)).LoadTeamConfigs();
					goto IL_0025;
				case 2:
				{
					((SwitchTeamView)(this)).RefreshDisabled();
					YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> teamScroll = _teamScroll;
					if (teamScroll == null)
					{
						yIUILoopScroll = teamScroll;
						num = 4;
					}
					else
					{
						yIUILoopScroll = teamScroll;
						num = 1;
					}
					break;
				}
				default:
					if (_teamConfigs.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_0025;
				case 1:
					{
						((YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>)(yIUILoopScroll)).RefreshCells();
						return;
					}
					IL_0025:
					num = 2;
					break;
				}
			}
		}

		private void LoadTeamConfigs()
		{
			int num = 4;
			TBTeamsNameConf tBTeamsNameConf = default;
			List<CTeamsNameConf> list = default;
			object obj2 = default;
			CTeamsNameConf current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((TBTeamsNameConf)(tBTeamsNameConf)).DataList;
					goto IL_00a9;
				case 3:
				{
					TBTeamsNameConf tBTeamsNameConf2 = ((Tables)(CfgManager.tables)).TBTeamsNameConf;
					if (tBTeamsNameConf2 == null)
					{
						tBTeamsNameConf = tBTeamsNameConf2;
						num = 5;
					}
					else
					{
						tBTeamsNameConf = tBTeamsNameConf2;
						num = 0;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_00a9;
				case 1:
					list = (List<CTeamsNameConf>)obj2;
					if (list == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (_teamConfigs.Count <= 0)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						List<CTeamsNameConf>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (!((HashSet<cfg.TeamName.TeamID>)(ExcludedTeamIDs)).Contains((cfg.TeamName.TeamID)((int)((CTeamsNameConf)(current)).Id)))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (((CTeamsNameConf)(current)).IsStoryScriptOnly == 0)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										if (!((CTeamsNameConf)(current)).NarrateOnly)
										{
											num = 5;
											continue;
										}
										break;
									case 1:
										_teamConfigs.Add(current);
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									break;
								}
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
					IL_00a9:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void RefreshDisabled()
		{
			switch (0)
			{
			default:
			{
				((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Clear();
				List<CTeamsNameConf>.Enumerator enumerator = _teamConfigs.GetEnumerator();
				try
				{
					CTeamsNameConf current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Add((cfg.TeamName.TeamID)((int)((CTeamsNameConf)(current)).Id));
								break;
							case 1:
								if (((SwitchTeamView)(this)).ResolveMembers((CTeamsNameConf)(current)) == null)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if (((CTeamsNameConf)(current)).Id != _selectedID)
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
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

		private List<IPCharacterData> ResolveMembers(CTeamsNameConf conf)
		{
			object obj;
			if (conf == null)
			{
				obj = null;
				goto IL_01bd;
			}
			int num = 6;
			goto IL_000c;
			IL_000c:
			int num8 = default;
			cfg.ip_character.IPCharacterEnum[] array = default;
			int num3 = default;
			List<IPCharacterData> list = default;
			int num5 = default;
			int num7 = default;
			IPCharacterData iPCharacterData = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			object obj2 = default;
			int num6 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num8 = Mathf.Min((array.Length), (_maxTeamerCount));
					num3 = Mathf.Min((num8), (3));
					list = new List<IPCharacterData>(num8);
					num5 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 7:
					iPCharacterData = SwitchTeamView.GetCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					if (SwitchTeamView.IsAvailable((IPCharacterData)(iPCharacterData)))
					{
						num = 2;
						continue;
					}
					goto IL_01a3;
				case 10:
					num = ((num7 < num8) ? 0 : 1);
					continue;
				case 4:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a3;
				case 2:
					list.Add(iPCharacterData);
					goto IL_01a3;
				case 8:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_00cf;
				case 0:
					iPCharacterEnum = array[num7];
					num = ((iPCharacterEnum != (cfg.ip_character.IPCharacterEnum)-1) ? 7 : 4);
					continue;
				case 5:
					array = (cfg.ip_character.IPCharacterEnum[])obj2;
					if (array != null)
					{
						num = 9;
						continue;
					}
					goto IL_0142;
				case 9:
					if (array.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0142;
				case 1:
					{
						((SwitchTeamView)(this)).CollectCandidatePool();
						List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0220:
								num = 0;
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
										goto end_IL_01e7;
									}
									IPCharacterData current = enumerator.Current;
									((SwitchTeamView)(this)).RemoveFromCandidatePool((cfg.ip_character.IPCharacterEnum)((int)current.IP));
									goto IL_0220;
									continue;
									end_IL_01e7:
									break;
								}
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
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								((SwitchTeamView)(this)).ShuffleCandidatePool();
								int num4 = Mathf.Min((num5), (_candidatePool.Count));
								num6 = Mathf.Max((0), (num3 - list.Count));
								num2 = num4;
								goto IL_0304;
							}
							case 2:
								num = ((num2 < num6) ? 5 : 1);
								break;
							case 0:
								_candidatePool.Clear();
								return list;
							case 1:
								num = (((SwitchTeamView)(this)).FillWildcards((List<IPCharacterData>)(list), (num2), (ExprUtility.Multiply((-1691519837), (0))), (cfg.TeamName.TeamID)((int)((CTeamsNameConf)(conf)).Id), (num3)) ? 0 : 4);
								break;
							case 4:
								num2 -= 1;
								goto IL_0304;
							case 5:
								{
									_candidatePool.Clear();
									return null;
								}
								IL_0304:
								num = 2;
								break;
							}
						}
					}
					IL_01a3:
					num = 8;
					continue;
					IL_0142:
					return null;
					IL_00cf:
					num = 10;
					continue;
				}
				break;
			}
			obj = ((CTeamsNameConf)(conf)).TeamMember;
			goto IL_01bd;
			IL_01bd:
			obj2 = obj;
			num = 5;
			goto IL_000c;
		}

		private bool FillWildcards(List<IPCharacterData> members, int remain, int startIndex, cfg.TeamName.TeamID selfID, int minCount)
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((remain > 0) ? 6 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					members.RemoveAt(members.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
					num2 += 1;
					goto IL_016d;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				default:
					num = ((!CultivationUtil.HitsSmallerNonNarrateTeam((List<IPCharacterData>)(members), ((int)selfID))) ? 1 : 0);
					break;
				case 10:
					return CultivationUtil.GetTeamNameID((List<IPCharacterData>)(members), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) == (int)selfID;
				case 11:
					num = ((ExprUtility.Add((num2), (remain)) <= _candidatePool.Count) ? 2 : 8);
					break;
				case 5:
					num = ((members.Count < minCount) ? 3 : 10);
					break;
				case 6:
					num2 = startIndex;
					goto IL_016d;
				case 2:
					members.Add(_candidatePool[num2]);
					num = ((!((SwitchTeamView)(this)).FillWildcards((List<IPCharacterData>)(members), (remain - (1)), (num2 + (1)), (cfg.TeamName.TeamID)((int)selfID), (minCount))) ? 4 : 7);
					break;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_016d:
					num = 11;
					break;
				}
			}
		}

		private void CollectCandidatePool()
		{
			int num = 0;
			CharacterComponent characterComponent = default;
			List<IPCharacterData> list = default;
			object obj2 = default;
			IPCharacterData current = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_008b;
				default:
				{
					_candidatePool.Clear();
					CharacterComponent characterComponent2 = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent2 == null)
					{
						characterComponent = characterComponent2;
						num = 4;
					}
					else
					{
						characterComponent = characterComponent2;
						num = 2;
					}
					break;
				}
				case 1:
					list = (List<IPCharacterData>)obj2;
					if (list != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					obj = ((CharacterComponent)(characterComponent)).GetFullIPCharacters();
					goto IL_008b;
				case 3:
					{
						List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										_candidatePool.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (SwitchTeamView.IsAvailable((IPCharacterData)(current)))
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)current.IP));
										if (cIPCharacter != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return;
									case 2:
										if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).CharacterModuleType == (cfg.ip_character.ECharacterModuleType)(1))
										{
											num = 0;
											continue;
										}
										break;
									}
									break;
								}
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
					IL_008b:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void ShuffleCandidatePool()
		{
			int num3 = default;
						goto __obf_state_875_default;
			__obf_state_875_default:
				num3 = _candidatePool.Count - (1);
				goto IL_0048;
			__obf_state_875_2:
				if (num3 > 0)
				{
					goto __obf_state_875_0;
				}
				return;
			__obf_state_875_0:
				{
					int num2 = UnityEngine.Random.Range((0), (ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					List<IPCharacterData> candidatePool = _candidatePool;
					int index = num3;
					List<IPCharacterData> candidatePool2 = _candidatePool;
					int index2 = num2;
					IPCharacterData iPCharacterData = _candidatePool[num2];
					IPCharacterData iPCharacterData2 = _candidatePool[num3];
					IPCharacterData iPCharacterData3 = (candidatePool[index] = iPCharacterData);
					iPCharacterData3 = (candidatePool2[index2] = iPCharacterData2);
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_875_2;


		}

		private void RemoveFromCandidatePool(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_candidatePool.RemoveAt(num2);
					return;
				}
				num2 = _candidatePool.FindIndex((IPCharacterData x) => x.IP == ip);
				if (num2 >= 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static IPCharacterData GetCharacter(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			CharacterComponent characterComponent = default;
			<>c__DisplayClass28_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((CharacterComponent)(characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<GetCharacter>b__0)));
				}
				obj = new <>c__DisplayClass28_0();
				obj.ip = ip;
				CharacterComponent characterComponent2 = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				if (characterComponent2 == null)
				{
					characterComponent = characterComponent2;
					num = 2;
				}
				else
				{
					characterComponent = characterComponent2;
					num = 1;
				}
			}
		}

		private static bool IsAvailable(IPCharacterData data)
		{
			return ((data != null) ? 0 : 1) switch
			{
				1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => data.Unlocked, 
			};
		}

		private void OnTeamItemRenderer(int index, CTeamsNameConf data, Item_SwitchItem item, bool select)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((Item_SwitchItem)(item)).Update((CTeamsNameConf)(data), (Item_SwitchItemBase.ETeamStatus)((int)((SwitchTeamView)(this)).GetStatus((CTeamsNameConf)(data))), (Action<CTeamsNameConf>)(new Action<CTeamsNameConf>(OnTeamItemClick)));
			}
		}

		private void OnTeamItemClick(CTeamsNameConf data)
		{
			if (data == null)
			{
				return;
			}
			int num = 5;
			YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> yIUILoopScroll2 = default;
			List<IPCharacterData> list = default;
			YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 7:
				{
					((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Add((cfg.TeamName.TeamID)((int)((CTeamsNameConf)(data)).Id));
					YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> teamScroll2 = _teamScroll;
					if (teamScroll2 == null)
					{
						yIUILoopScroll2 = teamScroll2;
						num = 4;
					}
					else
					{
						yIUILoopScroll2 = teamScroll2;
						num = 3;
					}
					break;
				}
				case 3:
					((YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>)(yIUILoopScroll2)).RefreshCells();
					return;
				case 0:
					list = ((SwitchTeamView)(this)).ResolveMembers((CTeamsNameConf)(data));
					num = ((list == null) ? 7 : 2);
					break;
				case 2:
				{
					_pendingMembers = list;
					_selectedID = ((CTeamsNameConf)(data)).Id;
					YIUILoopScroll<CTeamsNameConf, Item_SwitchItem> teamScroll = _teamScroll;
					if (teamScroll == null)
					{
						yIUILoopScroll = teamScroll;
						num = 1;
					}
					else
					{
						yIUILoopScroll = teamScroll;
						num = 6;
					}
					break;
				}
				case 1:
					return;
				default:
					if (!((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Contains((cfg.TeamName.TeamID)((int)((CTeamsNameConf)(data)).Id)))
					{
						num = 0;
						break;
					}
					return;
				case 6:
					((YIUILoopScroll<CTeamsNameConf, Item_SwitchItem>)(yIUILoopScroll)).RefreshCells();
					return;
				}
			}
		}

		private Item_SwitchItemBase.ETeamStatus GetStatus(CTeamsNameConf conf)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CTeamsNameConf)(conf)).Id != _selectedID)
					{
						num = 1;
						break;
					}
					return (Item_SwitchItemBase.ETeamStatus)2;
				default:
					num = (((HashSet<cfg.TeamName.TeamID>)(_disabledIDs)).Contains((cfg.TeamName.TeamID)((int)((CTeamsNameConf)(conf)).Id)) ? 2 : 0);
					break;
				case 2:
					return (Item_SwitchItemBase.ETeamStatus)(1);
				case 1:
					return (Item_SwitchItemBase.ETeamStatus)(0);
				}
			}
		}

		static SwitchTeamView()
		{
			HashSet<cfg.TeamName.TeamID> hashSet = new HashSet<cfg.TeamName.TeamID>();
			((HashSet<cfg.TeamName.TeamID>)(hashSet)).Add((cfg.TeamName.TeamID)(1000));
			ExcludedTeamIDs = hashSet;
		}
	}
}
