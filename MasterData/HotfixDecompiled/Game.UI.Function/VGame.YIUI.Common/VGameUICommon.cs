namespace VGame.YIUI.Common
{
	public class VGameUICommon
	{
		public unsafe static void ExpCardSetupById(int id, Image iconImage, List<Image> tagImages, TextMeshProUGUI nameText = null)
		{
			int num = 10;
			int num2 = default;
			List<cfg.Board.CChessTag> list = default;
			CChessTagColorConf cChessTagColorConf = default;
			cfg.Board.CChessTagConf cChessTagConf = default;
			cfg.Board.CChess cChess = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = 0;
					goto IL_013c;
				case 9:
					((GameObject)(((UnityEngine.Component)(tagImages[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0109;
				case 5:
				{
					cfg.Board.CChessTag cChessTag = list[num2];
					cChessTagColorConf = ((TbChessTagColorConf)(((Tables)(CfgManager.tables)).TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTag)(cChessTag)).TagColor));
					cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					if (cChessTagConf != null)
					{
						num = 7;
						break;
					}
					goto IL_0264;
				}
				case 6:
					((TMP_Text)(nameText)).text = (string)(((cfg.Board.CChess)(cChess)).Name);
					goto IL_0093;
				case 3:
					num = ((num2 < list.Count) ? 5 : 9);
					break;
				case 2:
					if (num2 < tagImages.Count)
					{
						goto IL_0109;
					}
					return;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013c;
				default:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((id));
					if (cChess != null)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					((GameObject)(((UnityEngine.Component)(tagImages[num2])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(tagImages[num2])).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CChessTagColorConf)(cChessTagColorConf)).Color), out color);
					((Graphic)(tagImages[num2])).color = (color);
					goto IL_0264;
				case 8:
					list = ((cfg.Board.CChess)(cChess)).Tags;
					((ETTask)(((Image)(iconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					if ((UnityEngine.Object)(nameText) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0093;
				case 0:
					{
						if (num2 < 3)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_013c:
					num = 0;
					break;
					IL_0264:
					num = 2;
					break;
					IL_0109:
					num = 4;
					break;
					IL_0093:
					num = 1;
					break;
				}
			}
		}

		public static void BoardSetupById(int id, Image iconImage, TextMeshProUGUI nameText = null, Image rankImage = null)
		{
			cfg.Board.CBoard cBoard = default;
						goto __obf_state_1341_default;
			__obf_state_1341_4:
				((TMP_Text)(nameText)).text = (string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName);
				goto IL_00ad;
			__obf_state_1341_2:
				if ((UnityEngine.Object)(rankImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1341_0;
				}
				return;
			__obf_state_1341_3:
				((ETTask)(((Image)(iconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				if ((UnityEngine.Object)(nameText) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1341_4;
				}
				goto IL_00ad;
			__obf_state_1341_0:
				{
					CBoardRarityConf cBoardRarityConf = ((TbBoardRarityConf)(((Tables)(CfgManager.tables)).TbBoardRarityConf)).GetOrDefault((cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					((ETTask)(((Image)(rankImage)).SetImageSpriteByIconStr((string)(((CBoardRarityConf)(cBoardRarityConf)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			__obf_state_1341_default:
				{
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((id));
					if (cBoard == null)
					{
						return;
					}
					goto __obf_state_1341_3;
				}
			IL_00ad:
				goto __obf_state_1341_2;


		}
	}
}
