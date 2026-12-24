namespace cfg.item
{
	public static class ItemHelper
	{
		public static bool IsBagShowType(EItemShowType showType)
		{
						goto __obf_state_1820_default;
			__obf_state_1820_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1820_default:
				if ((uint)(showType - (1)) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1820_0;
				}
				goto IL_006a;
			__obf_state_1820_2:
				return (byte)(1) != 0;
			__obf_state_1820_0:
				{
					if (showType != (EItemShowType)6)
					{
						goto __obf_state_1820_1;
					}
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_1820_2;


		}

		public static bool IsConsumableTabShowType(EItemShowType showType)
		{
						goto __obf_state_1821_default;
			__obf_state_1821_2:
				return (byte)(1) != 0;
			__obf_state_1821_0:
				if (showType != (EItemShowType)6)
				{
					goto __obf_state_1821_1;
				}
				goto IL_0034;
			__obf_state_1821_default:
				if (showType != (EItemShowType)(1))
				{
					goto __obf_state_1821_0;
				}
				goto IL_0034;
			__obf_state_1821_1:
				{
					return (byte)(0) != 0;
				}
			IL_0034:
				goto __obf_state_1821_2;


		}

		public static bool IsVirtualItem(this CItemConf item)
		{
			return ((item == null) ? 0 : 1) switch
			{
				1 => ((cfg.item.CItemConf)(item)).Type == (EItemType)ExprUtility.Xor((-2097817526), (-2097817525)), 
				_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			};
		}

		public static bool IsVirtualItem(int itemId)
		{
			return ((cfg.item.CItemConf)(((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((itemId)))).IsVirtualItem();
		}

		public static int GetChessIDByItemID(int itemID)
		{
			int num = 3;
			CItemConf cItemConf = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemID));
					num = ((cItemConf != null) ? 5 : 0);
					break;
				case 5:
					list = ((cfg.item.CItemConf)(cItemConf)).ReferenceId;
					if (list != null)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 2:
					if (list.Count != 0)
					{
						num = 4;
						break;
					}
					goto IL_002e;
				case 0:
					return 0;
				case 1:
					return 0;
				case 4:
					{
						return list[0];
					}
					IL_002e:
					num = 1;
					break;
				}
			}
		}

		public static cfg.Board.CChess GetChessCfgByItemID(int itemID)
		{
			List<int> list = default;
			CItemConf cItemConf = default;
						goto __obf_state_1822_default;
			__obf_state_1822_3:
				if (list.Count == 0)
				{
					goto IL_0080;
				}
				goto __obf_state_1822_0;
			__obf_state_1822_default:
				cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemID));
				if (cItemConf == null)
				{
					return null;
				}
				goto __obf_state_1822_1;
			__obf_state_1822_1:
				list = ((cfg.item.CItemConf)(cItemConf)).ReferenceId;
				if (list != null)
				{
					goto __obf_state_1822_3;
				}
				goto IL_0080;
			__obf_state_1822_0:
				{
					return ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((list[0]));
				}
			IL_0080:
				return null;


		}

		public static string GetChessNameByItemId(int itemId)
		{
			CItemConf cItemConf = default;
			List<int> list = default;
			cfg.Board.CChess cChess = default;
						goto __obf_state_1823_default;
			__obf_state_1823_default:
				cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (cItemConf != null)
				{
					goto __obf_state_1823_2;
				}
				return null;
			__obf_state_1823_1:
				if (list.Count == 0)
				{
					goto IL_002a;
				}
				goto __obf_state_1823_3;
			__obf_state_1823_3:
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((list[0]));
				if (cChess != null)
				{
					goto __obf_state_1823_4;
				}
				return null;
			__obf_state_1823_2:
				list = ((cfg.item.CItemConf)(cItemConf)).ReferenceId;
				if (list != null)
				{
					goto __obf_state_1823_1;
				}
				goto IL_002a;
			__obf_state_1823_4:
				{
					return ((cfg.Board.CChess)(cChess)).Name;
				}
			IL_002a:
				return null;


		}

		public static string GetBoardNameById(int id)
		{
			int num = 2;
			cfg.Board.CBoard cBoard = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((cfg.Board.CBoard)(cBoard)).BoardDisplayName;
				}
				cfg.Board.CBoard cBoard2 = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((id));
				if (cBoard2 == null)
				{
					cBoard = cBoard2;
					num = 1;
				}
				else
				{
					cBoard = cBoard2;
					num = 0;
				}
			}
		}
	}
}
