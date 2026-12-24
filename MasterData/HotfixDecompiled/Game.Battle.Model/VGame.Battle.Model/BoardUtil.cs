namespace VGame.Battle.Model
{
	public static class BoardUtil
	{
		public static bool CanSetChess(List<RowData> data, List<Vector2_Int> releaseList, int x, int y, cfg.Board.ECellType cell, int groupID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_0178;
			IL_0178:
			num = 4;
			goto IL_0008;
			IL_0008:
			CSlotCell cSlotCell = default;
			cfg.Board.ESlotType eSlotType = default;
			CellData cellData = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return ((CSlotCell)(cSlotCell)).CellMap[cell];
				case 0:
					if (!releaseList.Contains(new Vector2_Int(x, y)))
					{
						goto IL_0052;
					}
					goto IL_0162;
				case 1:
					cSlotCell = ((TbSlotCell)(((Tables)(CfgManager.tables)).TbSlotCell)).GetOrDefault((cfg.Board.ESlotType)((int)eSlotType));
					if (cSlotCell != null)
					{
						num = 5;
						continue;
					}
					goto IL_0157;
				case 4:
					cellData = data[x].elements[y];
					eSlotType = (cfg.Board.ESlotType)cellData.type;
					if (cellData.bHasLock)
					{
						if (releaseList != null)
						{
							num = 0;
							continue;
						}
						goto IL_0052;
					}
					goto IL_0162;
				case 8:
					if (groupID != -1)
					{
						num = 7;
						continue;
					}
					goto IL_019e;
				case 5:
					if (((CSlotCell)(cSlotCell)).CellMap.ContainsKey(cell))
					{
						num = 9;
						continue;
					}
					goto IL_0157;
				case 6:
					return (byte)(0) != 0;
				case 7:
					if (groupID != cellData.group)
					{
						num = 2;
						continue;
					}
					goto IL_019e;
				case 2:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0157:
					num = 3;
					continue;
					IL_019e:
					num = 1;
					continue;
					IL_0052:
					num = 6;
					continue;
					IL_0162:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E3((106591553), (x), (y), (groupID));
			goto IL_0178;
		}

		public static Vector2_Int GetChessSize(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((id));
				return new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY);
			}
			}
			TraceRt.E1((330318989), (id));
			goto IL_002a;
		}

		public static int GetTotalCfgLockCell(List<RowData> rowDatas)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			RowData current = default;
			CellData current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (rowDatas != null)
					{
						goto IL_0032;
					}
					return num2;
				case 0:
				{
					List<RowData>.Enumerator enumerator = rowDatas.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (enumerator.MoveNext())
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											goto IL_0097;
										}
										break;
									case 0:
									{
										List<CellData>.Enumerator enumerator2 = current.elements.GetEnumerator();
										try
										{
											while (true)
											{
												IL_011c:
												num = 3;
												while (true)
												{
													switch (num)
													{
													default:
														current2 = enumerator2.Current;
														if (current2 != null)
														{
															num = 2;
															continue;
														}
														break;
													case 3:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_00d3;
														}
														num = 1;
														continue;
													case 2:
														if (current2.bHasLock)
														{
															num = 0;
															continue;
														}
														break;
													case 0:
														num2 += 1;
														break;
													}
													goto IL_011c;
													continue;
													end_IL_00d3:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_0097:
									num = 0;
								}
								continue;
							}
							return num2;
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
				break;
				IL_0032:
				num = 0;
			}
			TraceRt.E0((455653624));
			goto IL_0029;
		}
	}
}
