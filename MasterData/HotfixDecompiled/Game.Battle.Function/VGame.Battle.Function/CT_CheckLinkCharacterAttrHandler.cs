namespace VGame.Battle.Function
{
	public class CT_CheckLinkCharacterAttrHandler : AConditionTaskHandler<CT_CheckLinkCharacterAttr>
	{
		protected unsafe override bool OnCheck(CT_CheckLinkCharacterAttr task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 1;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			List<DetailChess> list = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					if (detailChess != null)
					{
						goto IL_0039;
					}
					switch (0)
					{
					default:
						Log.Error((string)("Chess Skill Owner is not chess!"));
						return (byte)(0) != 0;
					}
				case 2:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((DetailBoard)(((Entity)(detailChess)).GetParent<DetailBoard>())).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)(3), (List<DetailChess>)(list));
							bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01f0:
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) == (ECellType)(1))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											switch (task.Attribute)
											{
											case EAttributeType.Willpower:
												num = 2;
												continue;
											case EAttributeType.Logic:
												num = 5;
												continue;
											case EAttributeType.Perception:
												num = 4;
												continue;
											}
											goto IL_01ad;
										case 4:
											flag = ((((DetailChess)(current)).perception < task.Threshold) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
											goto IL_01ad;
										case 2:
											flag = ((((DetailChess)(current)).willpower < task.Threshold) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
											goto IL_01ad;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_00e6;
										case 5:
											{
												flag = ((((DetailChess)(current)).logic < task.Threshold) ? 1 : 0) == 0;
												goto IL_01ad;
											}
											IL_01ad:
											if (!flag)
											{
												break;
											}
											goto end_IL_00e6;
										}
										goto IL_01f0;
										continue;
										end_IL_00e6:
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
							return 0 switch
							{
								_ => flag, 
							};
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
				IL_0039:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Multiply((-1273759429), (-1937464861))));
			goto IL_001e;
		}
	}
}
