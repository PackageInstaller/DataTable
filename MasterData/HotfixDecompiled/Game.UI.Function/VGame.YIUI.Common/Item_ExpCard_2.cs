namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_2 : Item_ExpCard_2Base
	{
		public List<Image> TagsImage = new List<Image>();

		protected override void Initialize()
		{
			TagsImage.Add(((Item_ExpCard_2Base)(this)).u_ComPic_state_1Image);
			TagsImage.Add(((Item_ExpCard_2Base)(this)).u_ComPic_state_2Image);
			TagsImage.Add(((Item_ExpCard_2Base)(this)).u_ComPic_state_3Image);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public unsafe void SetData(int id, int lv)
		{
			int num = ((id == 0) ? 8 : 11);
			int num2 = default;
			cfg.Board.CChessTagConf cChessTagConf = default;
			CChessTagColorConf cChessTagColorConf = default;
			Color color = default;
			List<cfg.Board.CChessTag> list = default;
			cfg.Board.CChess cChess = default;
			string text = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(TagsImage[num2])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(TagsImage[num2])).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CChessTagColorConf)(cChessTagColorConf)).Color), out color);
					((Graphic)(TagsImage[num2])).color = (color);
					goto IL_02bd;
				default:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0321;
				case 2:
					num2 += 1;
					goto IL_0284;
				case 5:
					list = ((cfg.Board.CChess)(cChess)).Tags;
					text = ((cfg.Board.CChess)(cChess)).Icon;
					num2 = 0;
					goto IL_0284;
				case 4:
					if (num2 < TagsImage.Count)
					{
						goto IL_0290;
					}
					goto IL_0314;
				case 7:
				{
					cfg.Board.CChessTag cChessTag = list[num2];
					cChessTagColorConf = ((TbChessTagColorConf)(((Tables)(CfgManager.tables)).TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTag)(cChessTag)).TagColor));
					cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					if (cChessTagConf != null)
					{
						num = 1;
						break;
					}
					goto IL_02bd;
				}
				case 9:
				{
					int num5 = num4;
					((UIStateBinder)(((Item_ExpCard_2Base)(this)).u_ComState)).ApplyState((num5));
					if (num5 != (1))
					{
						num = 6;
						break;
					}
					return;
				}
				case 12:
					num = ((num2 >= list.Count) ? 0 : 7);
					break;
				case 6:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((id));
					if (cChess != null)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					num3 = 0;
					goto IL_0321;
				case 10:
					if (num2 < 3)
					{
						num = 12;
						break;
					}
					goto IL_0314;
				case 0:
					((GameObject)(((UnityEngine.Component)(TagsImage[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0290;
				case 3:
					{
						((ETTask)(((Image)(((Item_ExpCard_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_0284:
					num = 10;
					break;
					IL_0321:
					num4 = num3;
					num = 9;
					break;
					IL_02bd:
					num = 4;
					break;
					IL_0290:
					num = 2;
					break;
					IL_0314:
					num = 3;
					break;
				}
			}
		}
	}
}
