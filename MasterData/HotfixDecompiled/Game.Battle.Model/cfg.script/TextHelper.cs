namespace cfg.script
{
	public static class TextHelper
	{
		public static string Desc(this EChessCheckRange e)
		{
			int num;
			switch (e)
			{
			default:
				return "";
			case EChessCheckRange.Around:
				num = 3;
				goto IL_0008;
			case EChessCheckRange.Self:
				num = 1;
				goto IL_0008;
			case EChessCheckRange.All:
				num = 5;
				goto IL_0008;
			case EChessCheckRange.Column:
				num = 8;
				goto IL_0008;
			case EChessCheckRange.AllBoard:
				num = 7;
				goto IL_0008;
			case EChessCheckRange.Slash:
				num = 2;
				goto IL_0008;
			case EChessCheckRange.Row:
				num = 4;
				goto IL_0008;
			case EChessCheckRange.OnBuffCell:
				num = 0;
				goto IL_0008;
			case EChessCheckRange.Link:
				{
					num = 6;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					6 => "相邻", 
					0 => "特殊格上", 
					4 => "同行", 
					8 => "同列", 
					3 => "周围", 
					2 => "斜对角", 
					7 => "芯盒内", 
					5 => "全队", 
					_ => "自身", 
				};
			}
		}

		public static string Desc(this ENumericCmpType e, bool bInvert, int Value)
		{
			int num;
			if (bInvert)
			{
				switch (e)
				{
				case ENumericCmpType.Less:
					num = 8;
					break;
				default:
					return "";
				case ENumericCmpType.PerCentGreater:
					num = 7;
					break;
				case ENumericCmpType.PerCentLess:
					num = 5;
					break;
				case ENumericCmpType.Equal:
					num = 2;
					break;
				case ENumericCmpType.Greater:
					num = 9;
					break;
				case ENumericCmpType.PerCentEqual:
					num = 0;
					break;
				}
			}
			else
			{
				switch (e)
				{
				case ENumericCmpType.Less:
					num = 6;
					break;
				case ENumericCmpType.PerCentLess:
					num = 10;
					break;
				default:
					return "";
				case ENumericCmpType.PerCentGreater:
					num = 11;
					break;
				case ENumericCmpType.Greater:
					num = 1;
					break;
				case ENumericCmpType.PerCentEqual:
					num = 4;
					break;
				case ENumericCmpType.Equal:
					num = 3;
					break;
				}
			}
			return num switch
			{
				11 => $"百分比不低于[[{ExprUtility.Add((Value), (ExprUtility.Xor((-2097817526), (-2097817525))))}]]", 
				6 => $"不高于[[{ExprUtility.Subtract((Value), (1))}]]", 
				10 => $"百分比不高于[[{Value - ExprUtility.Xor((-2097817526), (-2097817525))}]]", 
				0 => $"百分比不等于[[{Value}]]", 
				4 => $"百分比等于[[{Value}]]", 
				5 => $"百分比大于等于[[{Value}]]", 
				9 => $"不超过[[{Value}]]", 
				7 => $"百分比小于等于[[{Value}]]", 
				1 => $"不低于[[{ExprUtility.Add((Value), (1))}]]", 
				2 => $"不等于[[{Value}]]", 
				8 => $"不低于[[{Value}]]", 
				_ => $"等于[[{Value}]]", 
			};
		}

		public static string Desc(this cfg.Board.EChessTagColor e)
		{
			int num;
			switch (e)
			{
			case cfg.Board.EChessTagColor.Focus:
				num = 2;
				goto IL_0008;
			case cfg.Board.EChessTagColor.Dodge:
				num = 4;
				goto IL_0008;
			case cfg.Board.EChessTagColor.AllColor:
				num = 1;
				goto IL_0008;
			case cfg.Board.EChessTagColor.Crush:
				num = 3;
				goto IL_0008;
			case cfg.Board.EChessTagColor.Block:
				num = 0;
				goto IL_0008;
			default:
				{
					return "";
				}
				IL_0008:
				return num switch
				{
					4 => "闪避", 
					2 => "会心", 
					3 => "破招", 
					0 => "格挡", 
					_ => "", 
				};
			}
		}

		public static string Desc(this cfg.Board.EChessTag e)
		{
			int num = e switch
			{
				cfg.Board.EChessTag.Dodge => 6, 
				cfg.Board.EChessTag.Focus => 8, 
				cfg.Board.EChessTag.Block => 1, 
				cfg.Board.EChessTag.AllTag => 11, 
				cfg.Board.EChessTag.Crush => 10, 
				_ => 2, 
			};
			while (true)
			{
				switch (num)
				{
				case 1:
					return "格挡";
				case 11:
					return "";
				case 4:
					if (e != (cfg.Board.EChessTag)(2001))
					{
						return "";
					}
					num = 5;
					break;
				case 10:
					return "破招";
				case 12:
					return "后期战神";
				case 7:
					return "神来之笔";
				case 9:
					return "绝地反击";
				case 0:
					return "跃跃欲试";
				case 8:
					return "会心";
				default:
					num = (e - ExprUtility.Add((-825284718), (825285719))) switch
					{
						cfg.Board.EChessTag.Crush => 9, 
						cfg.Board.EChessTag.Block => 3, 
						cfg.Board.EChessTag.Focus => 7, 
						cfg.Board.EChessTag.Dodge => 0, 
						cfg.Board.EChessTag.AllTag => 12, 
						_ => 4, 
					};
					break;
				case 6:
					return "闪避";
				case 5:
					return "策略卡";
				case 3:
					return "红温模式";
				}
			}
		}

		public static string Desc(this ECheckLogicType e)
		{
			int num = ((e != ECheckLogicType.Any) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					return "任意";
				default:
					if (e != (ECheckLogicType)(1))
					{
						return "";
					}
					break;
				case 0:
					return "所有";
				}
				num = 0;
			}
		}

		public static string Desc(this cfg.numeric.ENumericId e)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return "感知";
				case 2:
					return "逻辑";
				case 3:
					return "意志";
				}
				switch (e - 123)
				{
				case cfg.numeric.ENumericId.RealGuard:
					num = 3;
					break;
				case cfg.numeric.ENumericId.None:
					num = 2;
					break;
				case cfg.numeric.ENumericId.RealTeamHp:
					num = 0;
					break;
				default:
					return "【BuffDescTextDef 未定义数值】";
				}
			}
		}
	}
}
