namespace VGame.Battle.Function
{
	public class CT_CheckChessCntHandler : AConditionTaskHandler<CT_CheckChessCnt>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DetailChess, bool> <>9__0_0;

			internal bool <OnCheck>b__0_0(DetailChess x)
			{
				return ((TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(x)).type)) == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0;
			}
		}

		protected unsafe override bool OnCheck(CT_CheckChessCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0056;
			IL_0056:
			num = 1;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			EChessCheckRange eChessCheckRange = default;
			Func<DetailChess, bool> func = default;
			List<DetailChess> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						goto IL_0076;
					}
					switch (0)
					{
					default:
						Log.Error((string)("Chess Skill Owner is not chess or board!"));
						return (byte)(0) != 0;
					}
				case 2:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						num = 1;
						while (true)
						{
							List<DetailChess> list3;
							Func<DetailChess, bool> func2;
							switch (num)
							{
							case 6:
								((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)((int)eChessCheckRange), (List<DetailChess>)(list));
								list3 = list;
								func2 = <>c.<>9__0_0;
								if (func2 == null)
								{
									func = func2;
									list2 = list3;
									num = 2;
									break;
								}
								goto IL_0179;
							case 0:
								if (eChessCheckRange != (EChessCheckRange)5)
								{
									num = 3;
									break;
								}
								goto IL_00e1;
							case 5:
								detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
								goto IL_00e1;
							default:
								eChessCheckRange = task.CheckRange;
								num = ((detailChess != null) ? 5 : 0);
								break;
							case 3:
								eChessCheckRange = (EChessCheckRange)ExprUtility.Add((2018297415), (-2018297411));
								goto IL_00e1;
							case 2:
								list3 = list2;
								func2 = (<>c.<>9__0_0 = (DetailChess x) => ((TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(x)).type)) == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0);
								goto IL_0179;
							case 4:
								{
									return BattleUtil.ValueCheck((((IEnumerable<DetailChess>)(list2)).Count((Func<DetailChess, bool>)(func))), (task.Value), (ENumericCmpType)((int)task.CmpType));
								}
								IL_00e1:
								num = 6;
								break;
								IL_0179:
								func = func2;
								list2 = list3;
								num = 4;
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
				break;
				IL_0076:
				num = 2;
			}
			TraceRt.E0((127356365));
			goto IL_0056;
		}
	}
}
