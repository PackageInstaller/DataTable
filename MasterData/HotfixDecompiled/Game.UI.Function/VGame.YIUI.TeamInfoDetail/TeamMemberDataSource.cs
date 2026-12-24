namespace VGame.YIUI.TeamInfoDetail
{
	public class TeamMemberDataSource
	{
		private readonly BattleBuildConf _battleConf;

		private readonly TeamAttrBuildReult _attrResult;

		private readonly List<int> _tacticFeatureIds;

		private readonly List<int> _featureIds;

		private bool _inBattle;

		private int _liveTeamId;

		private readonly Dictionary<cfg.numeric.ENumericId, FP> _teamAttrDic;

		private readonly int _fans;

		private bool _teamAttrReady;

		private int[] _liveMemberOrder;

		public int MemberCount
		{
			get
			{
				int num = 3;
				int num2 = default;
				int num3 = default;
				BattleBuildConf battleBuildConf = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 13:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0171;
					case 11:
						if (num3 >= 3)
						{
							break;
						}
						num = 6;
						continue;
					case 9:
					{
						BattleBuildConf battleConf = _battleConf;
						if (battleConf == null)
						{
							battleBuildConf = battleConf;
							num = 4;
						}
						else
						{
							battleBuildConf = battleConf;
							num = 10;
						}
						continue;
					}
					case 7:
						return _liveMemberOrder.Length;
					case 5:
						num = ((_liveMemberOrder != null) ? 7 : 8);
						continue;
					case 6:
						if (_battleConf.CharacterConfs[num3] != null)
						{
							num = 13;
							continue;
						}
						goto IL_0171;
					case 0:
						num3 = ExprUtility.Add((num3), (1));
						goto IL_004d;
					case 4:
						obj2 = null;
						goto IL_01e9;
					default:
						num = (_inBattle ? 5 : 9);
						continue;
					case 12:
						return 0;
					case 8:
						return 0;
					case 2:
						num2 = 0;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_004d;
					case 10:
						obj2 = battleBuildConf.CharacterConfs;
						goto IL_01e9;
					case 1:
						if (num3 < _battleConf.CharacterConfs.Count)
						{
							num = 11;
							continue;
						}
						break;
					case 14:
						{
							num = ((obj != null) ? 2 : 12);
							continue;
						}
						IL_01e9:
						obj = obj2;
						num = 14;
						continue;
						IL_004d:
						num = 1;
						continue;
						IL_0171:
						num = 0;
						continue;
					}
					break;
				}
				return num2;
			}
		}

		public unsafe int BoardId
		{
			get
			{
				int num = 6;
				BattleBuildConf battleBuildConf = default;
				BattleWorldTeam battleWorldTeam = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						BattleBuildConf battleConf = _battleConf;
						if (battleConf == null)
						{
							battleBuildConf = battleConf;
							num = 0;
						}
						else
						{
							battleBuildConf = battleConf;
							num = 5;
						}
						break;
					}
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					case 3:
						num = ((!((TeamMemberDataSource)(this)).TeamField(out battleWorldTeam)) ? 2 : 4);
						break;
					case 2:
						return 0;
					case 4:
						return battleWorldTeam.BoardId;
					default:
						num = (_inBattle ? 3 : 1);
						break;
					case 5:
						return battleBuildConf.boardID;
					}
				}
			}
		}

		public unsafe int TotalCost
		{
			get
			{
				int num = 4;
				BattleWorldTeam battleWorldTeam = default;
				BattleBuildConf battleBuildConf = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 1:
						num = (((TeamMemberDataSource)(this)).TeamField(out battleWorldTeam) ? 3 : 5);
						break;
					default:
						num = ((!_inBattle) ? 2 : 1);
						break;
					case 5:
						return ExprUtility.Multiply((-1691519837), (0));
					case 2:
					{
						BattleBuildConf battleConf = _battleConf;
						if (battleConf == null)
						{
							battleBuildConf = battleConf;
							num = 0;
						}
						else
						{
							battleBuildConf = battleConf;
							num = 6;
						}
						break;
					}
					case 3:
						return battleWorldTeam.TotalCost;
					case 6:
						return battleBuildConf.TotalCost;
					}
				}
			}
		}

		public BattleBuildConf BattleConf => _battleConf;

		public TeamMemberDataSource(TeamSaveData saveData, VGame.Battle.Model.TeamExtraBuildData extraData)
		{
			int num = 0;
			TeamMemberDataSource teamMemberDataSource3 = default;
			TeamMemberDataSource teamMemberDataSource = default;
			int fans = default;
			while (true)
			{
				TeamMemberDataSource teamMemberDataSource2;
				int num2;
				switch (num)
				{
				case 3:
					teamMemberDataSource2 = teamMemberDataSource3;
					num2 = extraData.fans;
					goto IL_00fd;
				case 2:
					teamMemberDataSource2 = teamMemberDataSource3;
					num2 = 0;
					goto IL_00fd;
				case 1:
					{
						teamMemberDataSource._fans = fans;
						return;
					}
					IL_00fd:
					fans = num2;
					teamMemberDataSource = teamMemberDataSource2;
					num = 1;
					continue;
				}
				_tacticFeatureIds = new List<int>();
				_featureIds = new List<int>();
				_teamAttrDic = new Dictionary<cfg.numeric.ENumericId, FP>();
				base..ctor();
				TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
				_battleConf = new BattleBuildConf();
				BattleBuildConf battleConf = _battleConf;
				TraceRt.ViewEnter((226103065));
				BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleConf), (TeamSaveData)(saveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(extraData));
				TraceRt.ViewExit();
				BattleBuildConf battleConf2 = _battleConf;
				TraceRt.ViewEnter((471776053));
				TeamAttrBuildReult attrResult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleConf2));
				TraceRt.ViewExit();
				_attrResult = attrResult;
				if (extraData == null)
				{
					teamMemberDataSource3 = this;
					num = 2;
				}
				else
				{
					teamMemberDataSource3 = this;
					num = 3;
				}
			}
		}

		public unsafe TeamMemberDataSource(int liveTeamId, BattleTeamBuild build)
		{
			int num = 13;
			TeamMemberDataSource teamMemberDataSource5 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = default;
			TeamMemberDataSource teamMemberDataSource2 = default;
			int num3 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num8 = default;
			int[] array2 = default;
			TeamMemberDataSource teamMemberDataSource3 = default;
			object battleConf = default;
			int num2 = default;
			TeamMemberDataSource teamMemberDataSource6 = default;
			int fans = default;
			int[] array = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				TeamMemberDataSource teamMemberDataSource4;
				int num9;
				TeamMemberDataSource teamMemberDataSource;
				object obj;
				int[] array3;
				int num10;
				int num11;
				switch (num)
				{
				case 4:
					teamMemberDataSource4 = teamMemberDataSource5;
					num9 = teamExtraBuildData2.fans;
					goto IL_0363;
				case 17:
					teamMemberDataSource4 = teamMemberDataSource5;
					num9 = 0;
					goto IL_0363;
				case 7:
					teamMemberDataSource = teamMemberDataSource2;
					obj = ((BattleTeamBuild)(build)).Conf;
					goto IL_0333;
				case 5:
					if (num3 >= battleWorldTeam.MemberCount)
					{
						return;
					}
					num = 11;
					continue;
				case 11:
				{
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num3))));
					int[] liveMemberOrder = _liveMemberOrder;
					int num7 = num3;
					if (num6 < 0)
					{
						num8 = num7;
						array2 = liveMemberOrder;
						num = 3;
					}
					else
					{
						num8 = num7;
						array2 = liveMemberOrder;
						num = 8;
					}
					continue;
				}
				case 12:
					teamMemberDataSource3._battleConf = (BattleBuildConf)battleConf;
					num = ((build != null) ? 10 : 9);
					continue;
				case 6:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((_liveTeamId));
					if (num2 < 0)
					{
						return;
					}
					num = 14;
					continue;
				case 16:
					teamMemberDataSource6._fans = fans;
					goto IL_02c1;
				case 10:
				{
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					TraceRt.ViewEnter((197279013));
					TeamAttrBuildReult attrResult = ((BattleTeamBuild)(build)).GetAttr((TeamPresetComponent)(teamPresetComponent));
					TraceRt.ViewExit();
					_attrResult = attrResult;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((BattleTeamBuild)(build)).Extra;
					if (teamExtraBuildData == null)
					{
						teamExtraBuildData2 = teamExtraBuildData;
						teamMemberDataSource5 = this;
						num = 17;
					}
					else
					{
						teamExtraBuildData2 = teamExtraBuildData;
						teamMemberDataSource5 = this;
						num = 4;
					}
					continue;
				}
				case 8:
					array3 = array2;
					num10 = num8;
					num11 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6)).ConfigId;
					break;
				case 3:
					array3 = array2;
					num10 = num8;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					break;
				default:
					_tacticFeatureIds = new List<int>();
					_featureIds = new List<int>();
					_teamAttrDic = new Dictionary<cfg.numeric.ENumericId, FP>();
					base..ctor();
					_inBattle = (byte)(1) != 0;
					_liveTeamId = liveTeamId;
					if (build == null)
					{
						teamMemberDataSource2 = this;
						num = 0;
					}
					else
					{
						teamMemberDataSource2 = this;
						num = 7;
					}
					continue;
				case 15:
					array[num4] = num5;
					num3 += 1;
					goto IL_0085;
				case 9:
					_attrResult = default;
					goto IL_02c1;
				case 2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((62985271));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 14:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					_liveMemberOrder = new int[battleWorldTeam.MemberCount];
					num3 = 0;
					goto IL_0085;
				case 0:
					teamMemberDataSource = teamMemberDataSource2;
					obj = null;
					goto IL_0333;
				case 1:
					{
						if (_liveTeamId == 0)
						{
							return;
						}
						num = 6;
						continue;
					}
					IL_0333:
					battleConf = obj;
					teamMemberDataSource3 = teamMemberDataSource;
					num = 12;
					continue;
					IL_0085:
					num = 5;
					continue;
					IL_02c1:
					num = 2;
					continue;
					IL_0363:
					fans = num9;
					teamMemberDataSource6 = teamMemberDataSource4;
					num = 16;
					continue;
				}
				num5 = num11;
				num4 = num10;
				array = array3;
				num = 15;
			}
		}

		public unsafe bool TryGetTeamHp(BattleWorldSnapshot snapshot, out int value, out int max)
		{
			int num;
			if (snapshot != null)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_00dc;
			IL_00dc:
			num = 4;
			goto IL_0009;
			IL_0009:
			ref BattleWorldTeam reference = default;
			int num2 = default;
			Dictionary<cfg.numeric.ENumericId, FP> dictionary = default;
			FP value2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					FP fP = reference.Hp;
					value = ((FP*)((nint)(&fP)))->AsInt();
					fP = reference.HpMax;
					max = ((FP*)((nint)(&fP)))->AsInt();
					return (byte)(1) != 0;
				}
				case 2:
					return (byte)(0) != 0;
				case 0:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((_liveTeamId));
					if (num2 >= 0)
					{
						num = 7;
						continue;
					}
					break;
				default:
					if (_liveTeamId != 0)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (!dictionary.TryGetValue((cfg.numeric.ENumericId)(10), out value2))
					{
						goto IL_0160;
					}
					num = 3;
					continue;
				case 7:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					if ((reference.HpMax) > (FP.Zero))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					dictionary = ((TeamMemberDataSource)(this)).TeamAttrDic();
					value = 0;
					max = 0;
					if (dictionary != null)
					{
						num = 5;
						continue;
					}
					goto IL_0160;
				case 3:
					{
						max = ((FP*)((nint)(&value2)))->AsInt();
						value = max;
						return max > 0;
					}
					IL_0160:
					num = 2;
					continue;
				}
				break;
			}
			goto IL_00dc;
		}

		private Dictionary<cfg.numeric.ENumericId, FP> TeamAttrDic()
		{
			int num = 3;
			TeamPresetComponent teamPresetComponent5 = default;
			int num8 = default;
			BattleBuildConf battleBuildConf = default;
			TeamPresetComponent teamPresetComponent3 = default;
			TeamPresetComponent teamPresetComponent2 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				TeamPresetComponent teamPresetComponent4;
				int num7;
				int num6;
				switch (num)
				{
				case 6:
					teamPresetComponent4 = teamPresetComponent5;
					num7 = num8;
					num6 = ((BattleBuildConf)(battleBuildConf)).TeamHpBonus;
					goto IL_00ef;
				case 2:
					return _teamAttrDic;
				case 0:
					return _teamAttrDic;
				case 1:
					teamPresetComponent4 = teamPresetComponent5;
					num7 = num8;
					num6 = 0;
					goto IL_00ef;
				case 4:
				{
					TeamPresetComponent teamPresetComponent6 = teamPresetComponent3;
					int fans = _fans;
					BattleBuildConf battleConf = _battleConf;
					if (battleConf == null)
					{
						battleBuildConf = battleConf;
						num8 = fans;
						teamPresetComponent5 = teamPresetComponent6;
						num = 1;
					}
					else
					{
						battleBuildConf = battleConf;
						num8 = fans;
						teamPresetComponent5 = teamPresetComponent6;
						num = 6;
					}
					break;
				}
				default:
					num = ((!_teamAttrReady) ? 5 : 2);
					break;
				case 5:
					_teamAttrReady = (byte)(1) != 0;
					teamPresetComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					num = ((teamPresetComponent3 == null) ? 0 : 4);
					break;
				case 7:
					{
						TeamPresetComponent teamPresetComponent = teamPresetComponent2;
						int num2 = num3;
						int num4 = num5;
						Dictionary<cfg.numeric.ENumericId, FP> teamAttrDic = _teamAttrDic;
						TraceRt.ViewEnter((47118700));
						BattleAPI.GetTeamAttrData((TeamPresetComponent)(teamPresetComponent), (num2), (num4), (Dictionary<cfg.numeric.ENumericId, FP>)(teamAttrDic));
						TraceRt.ViewExit();
						return _teamAttrDic;
					}
					IL_00ef:
					num5 = num6;
					num3 = num7;
					teamPresetComponent2 = teamPresetComponent4;
					num = 7;
					break;
				}
			}
		}

		private bool TeamField(out BattleWorldTeam team)
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
				{
					team = default;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((280609710));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 2;
						break;
					}
					goto IL_004a;
				}
				case 5:
					return (byte)(0) != 0;
				case 1:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((_liveTeamId));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 5);
					break;
				case 2:
					if (_liveTeamId != 0)
					{
						num = 1;
						break;
					}
					goto IL_004a;
				case 3:
					{
						team = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
						return (byte)(1) != 0;
					}
					IL_004a:
					num = 0;
					break;
				}
			}
		}

		private BattleCharacterConf FindConfByVType(int vtypeId)
		{
			int num = 2;
			object obj2 = default;
			int num2 = default;
			BattleCharacterConf battleCharacterConf = default;
			BattleBuildConf battleBuildConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (obj2 == null)
					{
						return null;
					}
					num = 7;
					continue;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003b;
				case 5:
					battleCharacterConf = _battleConf.CharacterConfs[num2];
					if (battleCharacterConf != null)
					{
						num = 6;
						continue;
					}
					goto IL_00e8;
				case 3:
					num2 += 1;
					goto IL_003b;
				case 6:
					if (battleCharacterConf.Info.VTypeID == vtypeId)
					{
						return battleCharacterConf;
					}
					goto IL_00e8;
				case 1:
					if (num2 < _battleConf.CharacterConfs.Count)
					{
						num = 5;
						continue;
					}
					return null;
				case 0:
					obj = null;
					goto IL_010b;
				case 8:
					{
						obj = battleBuildConf.CharacterConfs;
						goto IL_010b;
					}
					IL_010b:
					obj2 = obj;
					num = 4;
					continue;
					IL_00e8:
					num = 3;
					continue;
					IL_003b:
					num = 1;
					continue;
				}
				BattleBuildConf battleConf = _battleConf;
				if (battleConf == null)
				{
					battleBuildConf = battleConf;
					num = 0;
				}
				else
				{
					battleBuildConf = battleConf;
					num = 8;
				}
			}
		}

		public unsafe MemberView GetMember(int idx)
		{
			int num = 17;
			MemberView memberView4 = default;
			MemberView memberView6 = default;
			int totalScore = default;
			BattleBuildConf battleBuildConf = default;
			int willpower = default;
			FP value2 = default;
			int vTypeID = default;
			FP value3 = default;
			object obj2 = default;
			BattleCharacterConf battleCharacterConf = default;
			Dictionary<cfg.numeric.ENumericId, FP> value = default;
			int num3 = default;
			Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> dictionary = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			MemberView memberView = default;
			MemberView memberView2 = default;
			int liveTeamId = default;
			while (true)
			{
				MemberView memberView3;
				MemberView memberView5;
				int num2;
				object obj;
				switch (num)
				{
				case 20:
					memberView3 = memberView4;
					memberView5 = memberView6;
					num2 = 0;
					goto IL_04a7;
				case 24:
					if (_liveMemberOrder != null)
					{
						num = 5;
						break;
					}
					goto IL_0207;
				case 1:
					if (idx >= _battleConf.CharacterConfs.Count)
					{
						goto IL_0398;
					}
					num = 15;
					break;
				case 5:
					if (idx >= 0)
					{
						num = 26;
						break;
					}
					goto IL_0207;
				case 0:
					if (idx >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0398;
				case 7:
					totalScore = ExprUtility.Multiply((-1691519837), (0));
					if (_attrResult.AttrTotalScore != null)
					{
						num = 25;
						break;
					}
					goto IL_00e4;
				case 9:
					obj = battleBuildConf.CharacterConfs;
					goto IL_045d;
				case 21:
					willpower = (int)(long)(value2);
					goto IL_0321;
				case 25:
					if (_attrResult.AttrTotalScore.TryGetValue(vTypeID, out value3))
					{
						num = 16;
						break;
					}
					goto IL_00e4;
				case 3:
					if (obj2 != null)
					{
						num = 23;
						break;
					}
					return null;
				case 4:
					memberView3 = memberView4;
					memberView5 = memberView6;
					num2 = _liveTeamId;
					goto IL_04a7;
				case 11:
				{
					MemberView memberView7 = new MemberView
					{
						ConfigId = vTypeID,
						StyleId = battleCharacterConf.Info.StyleID,
						Willpower = willpower,
						TotalScore = totalScore,
						AttrDic = value,
						LiveLogicId = num3
					};
					if (num3 == 0)
					{
						memberView6 = memberView7;
						memberView4 = memberView7;
						num = 20;
					}
					else
					{
						memberView6 = memberView7;
						memberView4 = memberView7;
						num = 4;
					}
					break;
				}
				case 2:
				{
					vTypeID = battleCharacterConf.Info.VTypeID;
					value = null;
					Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> result2 = _attrResult.result;
					if (result2 == null)
					{
						dictionary = result2;
						num = 19;
					}
					else
					{
						dictionary = result2;
						num = 14;
					}
					break;
				}
				case 27:
					if (_liveTeamId != 0)
					{
						num = 10;
						break;
					}
					goto IL_038c;
				case 10:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((586345877), (-1238460678))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 13;
						break;
					}
					goto IL_038c;
				}
				case 14:
					dictionary.TryGetValue(vTypeID, out value);
					goto case 19;
				case 12:
					num3 = 0;
					if (_inBattle)
					{
						num = 27;
						break;
					}
					goto IL_038c;
				case 13:
					num3 = TeamMemberDataSource.FindLogicId((BattleWorldSnapshot)(battleWorldSnapshot), (_liveTeamId), (idx), (vTypeID));
					goto IL_038c;
				default:
				{
					BattleBuildConf battleConf = _battleConf;
					if (battleConf == null)
					{
						battleBuildConf = battleConf;
						num = 6;
					}
					else
					{
						battleBuildConf = battleConf;
						num = 9;
					}
					break;
				}
				case 23:
					num = (_inBattle ? 24 : 0);
					break;
				case 16:
					totalScore = ((FP*)((nint)(&value3)))->AsInt();
					goto IL_00e4;
				case 15:
					battleCharacterConf = _battleConf.CharacterConfs[idx];
					goto IL_02f5;
				case 19:
					if (value == null)
					{
						value = new Dictionary<cfg.numeric.ENumericId, FP>();
					}
					num = 8;
					break;
				case 26:
					if (idx < _liveMemberOrder.Length)
					{
						num = 22;
						break;
					}
					goto IL_0207;
				case 22:
					battleCharacterConf = ((TeamMemberDataSource)(this)).FindConfByVType((_liveMemberOrder[idx]));
					goto IL_02f5;
				case 6:
					obj = null;
					goto IL_045d;
				case 8:
					willpower = 0;
					if (value.TryGetValue((cfg.numeric.ENumericId)ExprUtility.Multiply((1101543975), (1751648955)), out value2))
					{
						num = 21;
						break;
					}
					goto IL_0321;
				case 18:
					{
						MemberView result = memberView;
						memberView2.LiveTeamId = liveTeamId;
						return result;
					}
					IL_02f5:
					if (battleCharacterConf == null)
					{
						return null;
					}
					num = 2;
					break;
					IL_0398:
					return null;
					IL_0321:
					num = 7;
					break;
					IL_045d:
					obj2 = obj;
					num = 3;
					break;
					IL_00e4:
					num = 12;
					break;
					IL_038c:
					num = 11;
					break;
					IL_04a7:
					liveTeamId = num2;
					memberView2 = memberView5;
					memberView = memberView3;
					num = 18;
					break;
					IL_0207:
					return null;
				}
			}
		}

		private unsafe static int FindLogicId(BattleWorldSnapshot snapshot, int teamId, int slotIndex, int configId)
		{
			int num = 0;
			ref BattleWorldTeam reference = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return 0;
				case 7:
					if (slotIndex >= reference.MemberCount)
					{
						goto IL_00af;
					}
					num = 2;
					break;
				case 5:
					return 0;
				case 1:
					return 0;
				case 2:
					num4 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (slotIndex));
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num4));
					num = ((num3 >= 0) ? 6 : 1);
					break;
				case 8:
					return 0;
				case 6:
					if (((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).ConfigId != configId)
					{
						num = 3;
						break;
					}
					return num4;
				case 4:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_00af;
				default:
					{
						num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
						num = ((num2 < 0) ? 8 : 4);
						break;
					}
					IL_00af:
					num = 5;
					break;
				}
			}
		}

		public unsafe List<int> GetCurTacticFeatureIds(BattleWorldSnapshot snapshot = null)
		{
			int num = 1;
			BattleBuildConf battleBuildConf = default;
			BattleWorldTeam battleWorldTeam = default;
			EAgainstTag eAgainstTag = default;
			int num4 = default;
			int num3 = default;
			int num6 = default;
			int num5 = default;
			object obj = default;
			while (true)
			{
				int num2;
				object obj2;
				switch (num)
				{
				case 13:
				{
					BattleBuildConf battleConf = _battleConf;
					if (battleConf == null)
					{
						battleBuildConf = battleConf;
						num = 17;
					}
					else
					{
						battleBuildConf = battleConf;
						num = 0;
					}
					break;
				}
				case 12:
					_tacticFeatureIds.Add(((BattleWorldSnapshot)(snapshot)).TacticFeatureAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (EAgainstTag)((int)eAgainstTag), (num4)));
					num4 += 1;
					goto IL_0077;
				case 14:
					if (_battleConf.Tactic.Count == 0)
					{
						goto IL_00c5;
					}
					num = 10;
					break;
				case 11:
					num2 = 1;
					goto IL_02d3;
				case 15:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((376198368));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					snapshot = battleWorldSnapshot;
					goto IL_025f;
				}
				case 16:
					return _tacticFeatureIds;
				case 4:
					num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((_liveTeamId));
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					num = 3;
					break;
				case 6:
					num2 = ((BattleWorldSnapshot)(snapshot)).CurRound;
					goto IL_02d3;
				case 2:
				{
					int num7 = num6;
					eAgainstTag = TeamMemberDataSource.TacticTag((BattleWorldSnapshot)(snapshot), (_liveTeamId), (num7));
					num5 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureCountOf(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (EAgainstTag)((int)eAgainstTag));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0077;
				}
				case 0:
					obj2 = battleBuildConf.TacticFeatureDic;
					goto IL_02fd;
				case 9:
					if (_battleConf.Tactic != null)
					{
						num = 14;
						break;
					}
					goto IL_00c5;
				case 3:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					num = ((((BattleWorldSnapshot)(snapshot)).CurRound <= 0) ? 11 : 6);
					break;
				case 17:
					obj2 = null;
					goto IL_02fd;
				case 5:
					if (obj == null)
					{
						return null;
					}
					num = 9;
					break;
				case 8:
					num = ((num4 >= num5) ? 16 : 12);
					break;
				default:
					num = (_inBattle ? 7 : 13);
					break;
				case 7:
					_tacticFeatureIds.Clear();
					if (_liveTeamId != 0)
					{
						if (snapshot == null)
						{
							num = 15;
							break;
						}
						goto IL_025f;
					}
					return null;
				case 10:
					{
						_battleConf.TacticFeatureDic.TryGetValue(_battleConf.Tactic[ExprUtility.Multiply((-1691519837), (0))].type, out var value);
						return value;
					}
					IL_00c5:
					return null;
					IL_025f:
					if (snapshot != null)
					{
						num = 4;
						break;
					}
					return null;
					IL_0077:
					num = 8;
					break;
					IL_02d3:
					num6 = num2;
					num = 2;
					break;
					IL_02fd:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public List<int> GetFeatureIds(BattleWorldSnapshot snapshot = null)
		{
			int num = 8;
			BattleBuildConf battleBuildConf = default;
			int num4 = default;
			BattleBuildConf battleBuildConf2 = default;
			object obj2 = default;
			object obj = default;
			int num2 = default;
			BattleTeamBuild battleTeamBuild = default;
			List<int> list = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 0:
				{
					BattleBuildConf battleConf = _battleConf;
					if (battleConf == null)
					{
						battleBuildConf = battleConf;
						num = 14;
					}
					else
					{
						battleBuildConf = battleConf;
						num = 9;
					}
					break;
				}
				case 16:
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((_liveTeamId));
					if (num4 < 0)
					{
						return null;
					}
					num = 15;
					break;
				case 1:
					return _featureIds;
				case 12:
					_featureIds.Clear();
					if (_liveTeamId == 0)
					{
						return null;
					}
					if (snapshot == null)
					{
						num = 2;
						break;
					}
					goto IL_01f9;
				case 10:
					battleBuildConf2 = (BattleBuildConf)obj2;
					obj = battleBuildConf2?.FeatureList;
					num = 5;
					break;
				case 6:
					_featureIds.Add(num2);
					goto IL_01b5;
				case 17:
					obj3 = ((BattleTeamBuild)(battleTeamBuild)).Conf;
					goto IL_0296;
				case 7:
					num2 = list[num3];
					if (battleBuildConf2.Features[num2].bSelected)
					{
						num = 6;
						break;
					}
					goto IL_01b5;
				case 11:
					num = ((num3 < list.Count) ? 7 : 1);
					break;
				case 15:
				{
					BattleTeamBuild build = ((BattleWorldSnapshot)(snapshot)).TeamAt((num4)).Build;
					if (build == null)
					{
						battleTeamBuild = build;
						num = 13;
					}
					else
					{
						battleTeamBuild = build;
						num = 17;
					}
					break;
				}
				case 13:
					obj3 = null;
					goto IL_0296;
				default:
					num = (_inBattle ? 12 : 0);
					break;
				case 2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((359297344));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					snapshot = battleWorldSnapshot;
					goto IL_01f9;
				}
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0176;
				case 14:
					return null;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0176;
				case 5:
					list = (List<int>)obj;
					if (list != null)
					{
						num = 4;
						break;
					}
					return null;
				case 9:
					{
						return battleBuildConf.FeatureList;
					}
					IL_0296:
					obj2 = obj3;
					num = 10;
					break;
					IL_0176:
					num = 11;
					break;
					IL_01b5:
					num = 3;
					break;
					IL_01f9:
					if (snapshot == null)
					{
						return null;
					}
					num = 16;
					break;
				}
			}
		}

		public unsafe HashSet<int> GetAgainstWinFeatureIds(IReadOnlyList<int> featureIds)
		{
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_178_default;
			__obf_state_178_4:
				num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((_liveTeamId));
				if (num2 < 0)
				{
					return new HashSet<int>();
				}
				goto __obf_state_178_3;
			__obf_state_178_5:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Add((-734191995), (839354253))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_178_1;
					}
					goto IL_0064;
				}
			__obf_state_178_2:
				if (_liveTeamId != 0)
				{
					goto __obf_state_178_5;
				}
				goto IL_00e8;
			__obf_state_178_default:
				if (_inBattle && featureIds != null)
				{
					goto __obf_state_178_2;
				}
				goto IL_00e8;
			__obf_state_178_1:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
				{
					goto __obf_state_178_4;
				}
				goto IL_0064;
			__obf_state_178_3:
				{
					BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					return BattleTopHudHelper.GetAgainstWinFeatureIds((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (IReadOnlyList<int>)(featureIds));
				}
			IL_0064:
				return new HashSet<int>();
			IL_00e8:
				return new HashSet<int>();


		}

		private static EAgainstTag TacticTag(BattleWorldSnapshot snapshot, int teamId, int round)
		{
			int num;
			if (snapshot != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0088;
			IL_0088:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (EAgainstTag)(0);
				case 1:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 4);
					continue;
				case 4:
					return (EAgainstTag)(0);
				case 5:
					return (EAgainstTag)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					num = ((round > reference.TacticCount) ? 5 : 3);
					continue;
				case 3:
					return (EAgainstTag)((BattleWorldSnapshot)(snapshot)).TacticAt((reference.TacticStart + round - (1)));
				}
				if (round > 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0088;
		}
	}
}
