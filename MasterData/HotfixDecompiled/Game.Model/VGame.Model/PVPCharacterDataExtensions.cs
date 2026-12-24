namespace VGame.Model
{
	public static class PVPCharacterDataExtensions
	{
		public static cfg.numeric.CCharacterNumeric GetCharacterNumeric(this PVPBattleCharacterData self)
		{
			CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((PVPBattleCharacterData)(self)).CharacterID));
			return ((cfg.numeric.TbCharacterNumeric)(((Tables)(CfgManager.tables)).TbCharacterNumeric)).Get((((CCharacter)(cCharacter)).NumericTemplate), (((PVPBattleCharacterData)(self)).Logic));
		}

		public static PVPBattleCharacterData GetCurrentBattleCharacter(this PVPIPCharacterData self)
		{
			return ((PVPIPCharacterData)(self)).GetBattleCharacter((((PVPIPCharacterData)(self)).BattleCharacterID));
		}

		public static PVPBattleCharacterData GetBattleCharacter(this PVPIPCharacterData self, int characterID)
		{
			switch (0)
			{
			default:
			{
				List<PVPBattleCharacterData>.Enumerator enumerator = ((PVPIPCharacterData)(self)).BattleCharacters.GetEnumerator();
				try
				{
					PVPBattleCharacterData current = default;
					while (true)
					{
						IL_0076:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 0;
								continue;
							case 2:
								return current;
							}
							current = enumerator.Current;
							if (((PVPBattleCharacterData)(current)).CharacterID == characterID)
							{
								num = 2;
								continue;
							}
							goto IL_0076;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static PVPBattleCharacterStyleData GetCurrentBattleCharacterStyle(this PVPBattleCharacterData self)
		{
			switch (0)
			{
			default:
			{
				List<PVPBattleCharacterStyleData>.Enumerator enumerator = ((PVPBattleCharacterData)(self)).Styles.GetEnumerator();
				try
				{
					PVPBattleCharacterStyleData current = default;
					while (true)
					{
						IL_008a:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (((PVPBattleCharacterStyleData)(current)).StyleID == ((PVPBattleCharacterData)(self)).StyleID)
							{
								num = 1;
								continue;
							}
							goto IL_008a;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static TeamSaveData GetOnlyCharacterTeamSaveData(this PVPBattleCharacterData self, int boardID)
		{
			int num = 0;
			CCharacter cCharacter = default;
			TeamSaveData teamSaveData = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num4 = (int)((CCharacter)(cCharacter)).IpId;
					teamSaveData.characterVTypeList.Add(num4, new List<int>());
					teamSaveData.characterVTypeList[num4].Add(num2);
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(num4));
					TeamSaveData teamSaveData2 = teamSaveData;
					int num5 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID;
					int num6 = 1;
					TraceRt.ViewEnter((492924041));
					((TeamSaveData)(teamSaveData2)).AddChess((num5), (num6));
					TraceRt.ViewExit();
					((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((PVPBattleCharacterData)(self)).CharacterID), (num3));
					TeamSaveData teamSaveData3 = teamSaveData;
					int num7 = num2;
					int num8 = num3;
					TraceRt.ViewEnter((434317511));
					((TeamSaveData)(teamSaveData3)).AddOnlyCharacterBoard((boardID), (num4), (num7), (num8));
					TraceRt.ViewExit();
					break;
				}
				default:
					teamSaveData = new TeamSaveData();
					num2 = ((PVPBattleCharacterData)(self)).CharacterID;
					num3 = ((PVPBattleCharacterData)(self)).GetSelectedOrFirstUnlockedStyleId();
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					if (cCharacter != null)
					{
						goto IL_010f;
					}
					break;
				}
				break;
				IL_010f:
				num = 1;
			}
			return teamSaveData;
		}

		public static TeamSaveData GetMultiCharacterTeamSaveData(int boardID, IList<PVPBattleCharacterData> onStageCharacters, IList<PVPBattleCharacterData> backupCharacters = null)
		{
			int num = 1;
			TeamSaveData teamSaveData = default;
			BoardInfo boardInfo = default;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					teamSaveData = new TeamSaveData();
					boardInfo = new BoardInfo
					{
						boardID = boardID
					};
					teamSaveData.boardList.Add(boardInfo);
					hashSet = new HashSet<int>();
					if (onStageCharacters != null)
					{
						goto IL_004e;
					}
					break;
				case 0:
				{
					using (IEnumerator<PVPBattleCharacterData> enumerator = onStageCharacters.GetEnumerator())
					{
						while (true)
						{
							IL_00a8:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0067;
									}
									num = 0;
									continue;
								}
								PVPBattleCharacterData current = enumerator.Current;
								PVPCharacterDataExtensions.RegisterCharacterOnBoard((TeamSaveData)(teamSaveData), (BoardInfo)(boardInfo), (PVPBattleCharacterData)(current), (HashSet<int>)(hashSet), (((byte)(1))) != 0);
								goto IL_00a8;
								continue;
								end_IL_0067:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_004e:
				num = 0;
			}
			if (backupCharacters != null)
			{
				switch (0)
				{
				}
				using IEnumerator<PVPBattleCharacterData> enumerator = backupCharacters.GetEnumerator();
				while (true)
				{
					IL_0148:
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_00fe;
							}
							num = 0;
							continue;
						}
						PVPBattleCharacterData current2 = enumerator.Current;
						PVPCharacterDataExtensions.RegisterCharacterOnBoard((TeamSaveData)(teamSaveData), (BoardInfo)(boardInfo), (PVPBattleCharacterData)(current2), (HashSet<int>)(hashSet), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_0148;
						continue;
						end_IL_00fe:
						break;
					}
					break;
				}
			}
			return teamSaveData;
		}

		private static void RegisterCharacterOnBoard(TeamSaveData ret, BoardInfo board, PVPBattleCharacterData character, HashSet<int> registeredIp, bool bOnStage)
		{
			if (character == null)
			{
				return;
			}
			int num2 = default;
			int num3 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			CCharacter cCharacter = default;
			int num4 = default;
						goto __obf_state_1194_default;
			__obf_state_1194_0:
				ret.characterVTypeList[num2].Add(num3);
				goto IL_0324;
			__obf_state_1194_1:
				{
					int num7 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID;
					int num8 = 1;
					TraceRt.ViewEnter((ExprUtility.Multiply((1351717625), (1943305718))));
					((TeamSaveData)(ret)).AddChess((num7), (num8));
					TraceRt.ViewExit();
					if (!board.characterBuildData.ContainsKey(num2))
					{
						goto __obf_state_1194_11;
					}
					goto IL_0330;
				}
			__obf_state_1194_10:
				num2 = (int)((CCharacter)(cCharacter)).IpId;
				if (((HashSet<int>)(registeredIp)).Contains((num2)))
				{
					return;
				}
				goto __obf_state_1194_5;
			__obf_state_1194_5:
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(num2));
				if (cIPCharacter == null)
				{
					return;
				}
				goto __obf_state_1194_12;
			__obf_state_1194_12:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID == 0)
				{
					return;
				}
				goto __obf_state_1194_3;
			__obf_state_1194_default:
				num3 = ((PVPBattleCharacterData)(character)).CharacterID;
				num4 = ((PVPBattleCharacterData)(character)).GetSelectedOrFirstUnlockedStyleId();
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num3));
				if (cCharacter != null)
				{
					goto __obf_state_1194_10;
				}
				return;
			__obf_state_1194_11:
				board.characterBuildData[num2] = new CharacterBuildInfo();
				board.characterBuildData[num2].curVTypeID.Add(num3);
				goto IL_0330;
			__obf_state_1194_6:
				{
					int num5 = 0;
					int num6 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID;
					TraceRt.ViewEnter((199109151));
					((TeamSaveData)(ret)).AddChessOnBoard((num5), (num6));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_1194_4:
				if (!ret.characterVTypeList[num2].Contains(num3))
				{
					goto __obf_state_1194_0;
				}
				goto IL_0324;
			__obf_state_1194_9:
				if (!board.characterBuildData[num2].vTypeList.ContainsKey(num3))
				{
					goto __obf_state_1194_8;
				}
				goto IL_0164;
			__obf_state_1194_7:
				{
					CharacterVTypeInfo characterVTypeInfo = board.characterBuildData[num2].vTypeList[num3];
					int curStyleID = num4;
					TraceRt.ViewDirect((245965520));
					characterVTypeInfo.curStyleID = curStyleID;
					if (bOnStage)
					{
						goto __obf_state_1194_6;
					}
					return;
				}
			__obf_state_1194_3:
				((HashSet<int>)(registeredIp)).Add((num2));
				if (!ret.characterVTypeList.ContainsKey(num2))
				{
					goto __obf_state_1194_13;
				}
				goto IL_0067;
			__obf_state_1194_8:
				board.characterBuildData[num2].vTypeList[num3] = new CharacterVTypeInfo();
				goto IL_0164;
			__obf_state_1194_13:
				{
					ret.characterVTypeList.Add(num2, new List<int>());
					goto IL_0067;
				}
			IL_0067:
				goto __obf_state_1194_4;
			IL_0330:
				goto __obf_state_1194_9;
			IL_0164:
				goto __obf_state_1194_7;
			IL_0324:
				goto __obf_state_1194_1;


		}

		public static VGame.Battle.Model.TeamExtraBuildData GetMultiCharacterExtraBuildData(IList<PVPBattleCharacterData> onStageCharacters, IList<PVPBattleCharacterData> backupCharacters = null)
		{
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = new VGame.Battle.Model.TeamExtraBuildData();
			PVPCharacterDataExtensions.FillExtraLogic((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (IList<PVPBattleCharacterData>)(onStageCharacters));
			PVPCharacterDataExtensions.FillExtraLogic((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (IList<PVPBattleCharacterData>)(backupCharacters));
			return teamExtraBuildData;
		}

		private static void FillExtraLogic(VGame.Battle.Model.TeamExtraBuildData extra, IList<PVPBattleCharacterData> list)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<PVPBattleCharacterData> enumerator = list.GetEnumerator();
				int num2 = default;
				CCharacter cCharacter = default;
				PVPBattleCharacterData current = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 3:
							num2 = (int)((CCharacter)(cCharacter)).IpId;
							if (!extra.data.ContainsKey(num2))
							{
								num = 0;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 4;
								continue;
							}
							break;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return;
						case 4:
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((PVPBattleCharacterData)(current)).CharacterID));
							if (cCharacter != null)
							{
								num = 3;
								continue;
							}
							break;
						case 0:
						{
							VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData = new VGame.Battle.Model.CharacterExtraBuildData
							{
								ipid = num2,
								OnStageState = (VGame.Battle.Model.EOnStageState)(0)
							};
							characterExtraBuildData.Attributes[1] = ((PVPBattleCharacterData)(current)).Logic;
							extra.data[num2] = characterExtraBuildData;
							break;
						}
						}
						break;
					}
				}
			}
			}
		}
	}
}
