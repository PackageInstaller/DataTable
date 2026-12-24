namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckCharacterAttrHandler : AConditionTaskHandler<CT_CheckCharacterAttr>
	{
		protected override bool OnCheck(CT_CheckCharacterAttr task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0065;
			IL_0065:
			num = 0;
			goto IL_0009;
			IL_0009:
			DetailBoard detailBoard = default;
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailBoard != null)
					{
						goto IL_003e;
					}
					num = 2;
					goto IL_012a;
				case 1:
					{
						List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0098:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0083;
										}
										num = 2;
										continue;
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									DetailChess current = enumerator.Current;
									if (((CT_CheckCharacterAttrHandler)(this)).CheckChess((CT_CheckCharacterAttr)(task), (DetailChess)(current)))
									{
										num = 0;
										continue;
									}
									goto IL_0098;
									continue;
									end_IL_0083:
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
						goto IL_0188;
					}
					IL_0188:
					num = 1;
					goto IL_012a;
					IL_012a:
					while (true)
					{
						switch (num)
						{
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 0:
							return ((CT_CheckCharacterAttrHandler)(this)).CheckChess((CT_CheckCharacterAttr)(task), (DetailChess)(detailChess));
						}
						detailChess = ((Task)(task)).Agent<DetailChess>();
						if (detailChess == null)
						{
							break;
						}
						num = 0;
					}
					goto IL_0188;
				}
				break;
				IL_003e:
				num = 1;
			}
			TraceRt.E0((4758866));
			goto IL_0065;
		}

		protected bool CheckChess(CT_CheckCharacterAttr task, DetailChess chess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_013f;
			IL_013f:
			num = 10;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num2 = ((DetailChess)(chess)).willpower;
					goto IL_0126;
				case 5:
					if (((DetailChess)(chess)).CheckIpid((IPCharacterEnum)((int)task.Ipid)))
					{
						num = 3;
						continue;
					}
					goto IL_00a2;
				case 4:
					switch (task.Attribute)
					{
					case EAttributeType.Logic:
						num = 0;
						continue;
					case EAttributeType.Perception:
						num = 1;
						continue;
					case EAttributeType.Willpower:
						num = 6;
						continue;
					}
					goto IL_0126;
				case 3:
					num = ((!((DetailChess)(chess)).HasCellBuff((ECellBuff)((int)task.BuffType))) ? 7 : 4);
					continue;
				case 1:
					num2 = ((DetailChess)(chess)).perception;
					goto IL_0126;
				case 0:
					num2 = ((DetailChess)(chess)).logic;
					goto IL_0126;
				case 10:
					num2 = 0;
					if (((DetailChess)(chess)).type == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						continue;
					}
					goto IL_00a2;
				case 7:
					return (byte)(0) != 0;
				case 9:
					{
						return BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType));
					}
					IL_0126:
					num = 9;
					continue;
					IL_00a2:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((169133809));
			goto IL_013f;
		}
	}
}
