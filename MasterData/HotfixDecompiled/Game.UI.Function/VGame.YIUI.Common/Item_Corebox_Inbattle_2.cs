namespace VGame.YIUI.Common
{
	public sealed class Item_Corebox_Inbattle_2 : Item_Corebox_Inbattle_2Base
	{
		protected override void Initialize()
		{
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

		public void SetData(int boardID, int characterCnt)
		{
			int num = 5;
			ref Color reference = default;
			cfg.Board.CBoard cBoard = default;
			ECoreColor eCoreColor = default;
			Image[] array = default;
			int num2 = default;
			ref Color reference2 = default;
			float a = default;
			Color color = default;
			while (true)
			{
				ref Color reference3;
				float num3;
				switch (num)
				{
				case 14:
					reference3 = ref reference;
					num3 = 1908845755;
					break;
				default:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
					num = ((cBoard != null) ? 8 : 2);
					continue;
				case 10:
					eCoreColor = (ECoreColor)(4);
					goto IL_02c6;
				case 7:
				{
					((Item_Corebox_Inbattle_2Base)(this)).ApplyStateCoreColor((Item_Corebox_Inbattle_2Base.ECoreColor)((int)eCoreColor));
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					Image[] array2 = new Image[3];
					array2[0] = ((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_1Image;
					array2[1] = ((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_2Image;
					array2[2] = ((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_Member_3Image;
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				}
				case 4:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 9:
					eCoreColor = (ECoreColor)3;
					goto IL_02c6;
				case 12:
					eCoreColor = (ECoreColor)(1);
					goto IL_02c6;
				case 13:
					reference3 = ref reference;
					num3 = -1116974225;
					break;
				case 8:
					((TMP_Text)(((Item_Corebox_Inbattle_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_Corebox_Inbattle_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					num = ((cfg.Board.CBoard)(cBoard)).Rarity switch
					{
						cfg.Board.EBoardRarityType.C => 9, 
						cfg.Board.EBoardRarityType.S => 6, 
						cfg.Board.EBoardRarityType.A => 12, 
						cfg.Board.EBoardRarityType.D => 11, 
						cfg.Board.EBoardRarityType.B => 0, 
						_ => 10, 
					};
					continue;
				case 11:
					eCoreColor = (ECoreColor)ExprUtility.Add((2018297415), (-2018297411));
					goto IL_02c6;
				case 1:
					reference2.a = a;
					((Graphic)(array[num2])).color = (color);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009a;
				case 0:
					eCoreColor = (ECoreColor)2;
					goto IL_02c6;
				case 6:
					eCoreColor = (ECoreColor)(0);
					goto IL_02c6;
				case 3:
					{
						((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).SetActive((((num2 < ((cfg.Board.CBoard)(cBoard)).MaxMember) ? ((byte)1) : ((byte)0))) != 0);
						color = ((Graphic)(array[num2])).color;
						if (num2 >= characterCnt)
						{
							reference = ref color;
							num = 13;
						}
						else
						{
							reference = ref color;
							num = 14;
						}
						continue;
					}
					IL_02c6:
					num = 7;
					continue;
					IL_009a:
					num = 4;
					continue;
				}
				a = num3;
				reference2 = ref reference3;
				num = 1;
			}
		}
	}
}
