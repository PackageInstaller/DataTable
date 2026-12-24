namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_Vary : Item_ExpCard_VaryBase
	{
		private System.Action _onClick;

		private System.Action _onPress;

		private EIconStyle _defaultIconStyle;

		protected override void Initialize()
		{
			_defaultIconStyle = (EIconStyle)((UIStateBinder)(((Item_ExpCard_VaryBase)(this)).u_ComItem_RefCardIconUIStateBinder)).CurrentState;
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				System.Action onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 2;
				}
				else
				{
					action = onClick;
					num = 0;
				}
			}
		}

		protected override void OnEventPressAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action onPress = _onPress;
				if (onPress == null)
				{
					action = onPress;
					num = 1;
				}
				else
				{
					action = onPress;
					num = 2;
				}
			}
		}

		public unsafe void SetData(ReflectionBagCardData data, cfg.Board.CChess conf)
		{
			if (data == null || conf == null)
			{
				return;
			}
			int num = 0;
			Item_ExpCard_Vary item_ExpCard_Vary3 = default;
			EIconStyle eIconStyle2 = default;
			Item_ExpCard_Vary item_ExpCard_Vary = default;
			int num2 = default;
			while (true)
			{
				Item_ExpCard_Vary item_ExpCard_Vary2;
				EIconStyle eIconStyle;
				switch (num)
				{
				case 2:
					item_ExpCard_Vary2 = item_ExpCard_Vary3;
					eIconStyle = _defaultIconStyle;
					goto IL_01bf;
				case 1:
					((TMP_Text)(((Item_ExpCard_VaryBase)(this)).u_ComTxt_CardNameTextMeshProUGUI)).text = (string)(((cfg.Board.CChess)(conf)).Name);
					((TMP_Text)(((Item_ExpCard_VaryBase)(this)).u_ComTxt_CardLevelTextMeshProUGUI)).text = (string)(ZString.Concat((string)("等级"), (data.Level)));
					((TMP_Text)(((Item_ExpCard_VaryBase)(this)).u_ComText_PtTextMeshProUGUI)).text = (string)(data.Cost.ToString());
					((Item_ExpCard_VaryBase)(this)).ApplyStateTypeColor((Item_ExpCard_VaryBase.ETypeColor)((int)Item_ExpCard_Vary.GetTypeColor((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(conf)).Rarity))));
					if (!Item_ExpCard_Vary.TryGetIconStyle((cfg.Board.CChess)(conf), out eIconStyle2))
					{
						item_ExpCard_Vary3 = this;
						num = 2;
					}
					else
					{
						item_ExpCard_Vary3 = this;
						num = 4;
					}
					break;
				case 3:
					((ETTask)(((Image)(((Item_ExpCard_VaryBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(conf)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_002e;
				case 4:
					item_ExpCard_Vary2 = item_ExpCard_Vary3;
					eIconStyle = eIconStyle2;
					goto IL_01bf;
				default:
					((Image)(((Item_ExpCard_VaryBase)(this)).u_ComPic_IconImage)).sprite = (Sprite)(null);
					((Behaviour)(((Item_ExpCard_VaryBase)(this)).u_ComPic_IconImage)).enabled = (((byte)(0))) != 0;
					if (!string.IsNullOrWhiteSpace(((cfg.Board.CChess)(conf)).Icon))
					{
						num = 3;
						break;
					}
					goto IL_002e;
				case 5:
					{
						((Item_ExpCard_VaryBase)(item_ExpCard_Vary)).ApplyStateIconStyle((Item_ExpCard_VaryBase.EIconStyle)(num2));
						return;
					}
					IL_01bf:
					num2 = (int)eIconStyle;
					item_ExpCard_Vary = item_ExpCard_Vary2;
					num = 5;
					break;
					IL_002e:
					num = 1;
					break;
				}
			}
		}

		public void SetAction(System.Action onClick, System.Action onPress)
		{
			_onClick = onClick;
			_onPress = onPress;
		}

		public void SetPointExceed(bool exceed)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ExpCard_VaryBase)(this)).u_ComText_PtTextMeshProUGUI)).gameObject)).SetActive(((((exceed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private static ETypeColor GetTypeColor(cfg.Board.ERarityType rarity)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ETypeColor)ExprUtility.Add((2018297415), (-2018297411));
				case 0:
					return (ETypeColor)(1);
				case 3:
					return (ETypeColor)(0);
				}
				switch (rarity - (1))
				{
				default:
					num = 3;
					break;
				case cfg.Board.ERarityType.Epic:
					num = 1;
					break;
				case cfg.Board.ERarityType.Nan:
					num = 0;
					break;
				case cfg.Board.ERarityType.Rare:
					return (ETypeColor)3;
				case cfg.Board.ERarityType.Normal:
					return (ETypeColor)2;
				}
			}
		}

		private static bool TryGetIconStyle(cfg.Board.CChess conf, out EIconStyle style)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					style = (EIconStyle)(0);
					return (byte)(1) != 0;
				case 4:
					style = (EIconStyle)3;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					style = (EIconStyle)(0);
					if (((cfg.Board.CChess)(conf)).Tags != null)
					{
						num = 8;
						break;
					}
					goto IL_00e4;
				case 7:
					style = (EIconStyle)(1);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					style = (EIconStyle)2;
					return (byte)(1) != 0;
				case 6:
				{
					cfg.Board.EChessTag eChessTag = ((cfg.Board.CChessTag)(((cfg.Board.CChess)(conf)).Tags[0])).Tag;
					num = (eChessTag - (1)) switch
					{
						cfg.Board.EChessTag.Block => 7, 
						cfg.Board.EChessTag.Dodge => 3, 
						cfg.Board.EChessTag.AllTag => 2, 
						cfg.Board.EChessTag.Focus => 4, 
						_ => 1, 
					};
					break;
				}
				case 8:
					if (((cfg.Board.CChess)(conf)).Tags.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_00e4;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00e4:
					num = 5;
					break;
				}
			}
		}
	}
}
