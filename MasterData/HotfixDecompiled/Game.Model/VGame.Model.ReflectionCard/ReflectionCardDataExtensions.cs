namespace VGame.Model.ReflectionCard
{
	public static class ReflectionCardDataExtensions
	{
		public static cfg.Board.CChessLevel GetCurrentLevelConfig(this ReflectionShopCardData self)
		{
			if (self != null)
			{
				return 0 switch
				{
					_ => ReflectionCardDataExtensions.GetLevelConfig((ReflectionShopCardData)(self), (self.Level)), 
				};
			}
			return null;
		}

		public static bool CanUpgrade(this ReflectionShopCardData self)
		{
			return ((self != null) ? 0 : 1) switch
			{
				0 => ReflectionCardDataExtensions.GetLevelConfig((ReflectionShopCardData)(self), (ExprUtility.Add((self.Level), (1)))) != null, 
				_ => (byte)(0) != 0, 
			};
		}

		private static cfg.Board.CChessLevel GetLevelConfig(ReflectionShopCardData self, int level)
		{
			int num = 0;
			cfg.Board.CChess cChess = default;
			int num2 = default;
			List<cfg.Board.CChessLevel> list = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (level >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					return null;
				case 2:
					obj = null;
					goto IL_00ca;
				case 4:
				{
					cfg.Board.CChess cChess2 = ItemHelper.GetChessCfgByItemID((self.ChessID));
					if (cChess2 == null)
					{
						cChess = cChess2;
						num = 2;
					}
					else
					{
						cChess = cChess2;
						num = 6;
					}
					break;
				}
				case 5:
					if (num2 < list.Count)
					{
						num = 1;
						break;
					}
					goto IL_0096;
				case 3:
					list = (List<cfg.Board.CChessLevel>)obj2;
					num2 = level - (1);
					if (list != null)
					{
						num = 5;
						break;
					}
					goto IL_0096;
				case 6:
					obj = ((cfg.Board.CChess)(cChess)).LevelList;
					goto IL_00ca;
				case 1:
					{
						return list[num2];
					}
					IL_0096:
					return null;
					IL_00ca:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}
	}
}
