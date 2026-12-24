namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_4 : Item_ExpCard_4Base, IRecycleUI
	{
		private List<Image> TagsImage;

		private Action<RectTransform, string, string> tipscall;

		private string name;

		private string desc;

		public unsafe void UpdateData(int ChessID, Action<RectTransform, string, string> tipscall)
		{
			int num = 8;
			List<cfg.Board.CChessTag> list = default;
			int num2 = default;
			CChessTagColorConf cChessTagColorConf = default;
			cfg.Board.CChessTagConf cChessTagConf = default;
			TextMeshProUGUI textMeshProUGUI = default;
			cfg.Board.CChess cChess = default;
			Color color2 = default;
			string text = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.Board.CChessTag cChessTag = list[num2];
					cChessTagColorConf = ((TbChessTagColorConf)(((Tables)(CfgManager.tables)).TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTag)(cChessTag)).TagColor));
					cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					if (cChessTagConf != null)
					{
						num = 7;
						break;
					}
					goto IL_0142;
				}
				case 6:
					num = ((num2 < list.Count) ? 1 : 10);
					break;
				case 9:
					((TMP_Text)(textMeshProUGUI)).text = (string)(name);
					return;
				default:
					this.tipscall = tipscall;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((ChessID));
					if (cChess == null)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					num2 += 1;
					goto IL_0107;
				case 2:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(cChess)).Rarity)))).Color), out color2);
					((Graphic)(((Item_ExpCard_4Base)(this)).u_ComImg_DecoImage)).color = (color2);
					list = ((cfg.Board.CChess)(cChess)).Tags;
					text = ((cfg.Board.CChess)(cChess)).Icon;
					num2 = 0;
					goto IL_0107;
				case 7:
					((GameObject)(((UnityEngine.Component)(TagsImage[num2])).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(TagsImage[num2])).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CChessTagColorConf)(cChessTagColorConf)).Color), out color);
					((Graphic)(TagsImage[num2])).color = (color);
					goto IL_0142;
				case 5:
					if (num2 < 3)
					{
						num = 6;
						break;
					}
					goto IL_003f;
				case 4:
					if (num2 >= TagsImage.Count)
					{
						goto IL_003f;
					}
					goto IL_0048;
				case 0:
					((ETTask)(((Image)(((Item_ExpCard_4Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					name = ((cfg.Board.CChess)(cChess)).Name;
					textMeshProUGUI = ((GameObject)(OwnerGameObject)).GetComponentInChildren<TextMeshProUGUI>((((byte)(1))) != 0);
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 10:
					{
						((GameObject)(((UnityEngine.Component)(TagsImage[num2])).gameObject)).SetActive((((byte)(0))) != 0);
						goto IL_0048;
					}
					IL_0048:
					num = 3;
					break;
					IL_003f:
					num = 0;
					break;
					IL_0107:
					num = 5;
					break;
					IL_0142:
					num = 4;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			TagsImage = new List<Image>
			{
				((Item_ExpCard_4Base)(this)).u_ComPic_state_1Image,
				((Item_ExpCard_4Base)(this)).u_ComPic_state_2Image,
				((Item_ExpCard_4Base)(this)).u_ComPic_state_3Image
			};
		}

		protected override void OnEventOpenTipsAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (tipscall != null)
					{
						break;
					}
					return;
				case 0:
					tipscall(OwnerRectTransform, name, desc);
					return;
				}
				num = 0;
			}
		}

		public void Recycle()
		{
		}
	}
}
