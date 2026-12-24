namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class AT_AddBoardStarByCharacterCountHandler : ASimpleTaskHandler<AT_AddBoardStarByCharacterCount>
	{
		protected override void OnExecute(AT_AddBoardStarByCharacterCount task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0040;
			IL_0040:
			num = 3;
			goto IL_0009;
			IL_0009:
			DetailBoard detailBoard = default;
			object obj = default;
			BattleBuildConf battleBuildConf3 = default;
			BattleBuildConf battleBuildConf = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					obj = detailBoard?.curData;
					num = 2;
					continue;
				case 2:
					battleBuildConf3 = (BattleBuildConf)obj;
					if (battleBuildConf3 == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					int num2 = 0;
					List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00be:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									num2 += 1;
									break;
								default:
									if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(enumerator.Current)).type)) == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00a9;
								}
								goto IL_00be;
								continue;
								end_IL_00a9:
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
					num = 1;
					while (true)
					{
						BattleBuildConf battleBuildConf2;
						int num4;
						switch (num)
						{
						case 0:
							battleBuildConf2 = battleBuildConf;
							num4 = TraceRt.WI((num3), (518877823));
							goto IL_01c8;
						default:
							battleBuildConf2 = battleBuildConf3;
							num4 = battleBuildConf2.BoardStarBonus + ExprUtility.Multiply((num2), (task.StarPerCharacter));
							if (TraceRt.On)
							{
								num3 = num4;
								battleBuildConf = battleBuildConf2;
								num = 0;
								break;
							}
							goto IL_01c8;
						case 2:
							{
								battleBuildConf.BoardStarBonus = num3;
								return;
							}
							IL_01c8:
							num3 = num4;
							battleBuildConf = battleBuildConf2;
							num = 2;
							break;
						}
					}
				}
				}
				break;
			}
			TraceRt.E0((190661032));
			goto IL_0040;
		}
	}
}
