namespace VGame.YIUI.Common
{
	public sealed class Item_CoreBox : Item_CoreBoxBase, IRecycleUI
	{
		private Action<RectTransform, int> _tipShow;

		private Action<RectTransform, int, bool> _clickAction;

		private int chessBoxID;

		private bool _unlocked;

		protected override void Initialize()
		{
			_tipShow = DefaultTisShowAction;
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

		public void SetData(int boardID, bool isUnlocked = true, Action<RectTransform, int> tipShow = null, Action<RectTransform, int, bool> clickAction = null)
		{
			int num = 1;
			int num2 = default;
			UIStateBinder uIStateBinder2 = default;
			int num4 = default;
			cfg.Board.CBoard cBoard = default;
			int num7 = default;
			UIStateBinder uIStateBinder3 = default;
			int num8 = default;
			while (true)
			{
				int num3;
				UIStateBinder uIStateBinder;
				int num5;
				int num6;
				switch (num)
				{
				case 3:
				{
					int num9 = num2;
					UIStateBinder uIStateBinder4 = ((Item_CoreBoxBase)(this)).u_ComState;
					if (!isUnlocked)
					{
						uIStateBinder2 = uIStateBinder4;
						num4 = num9;
						num = 2;
					}
					else
					{
						uIStateBinder2 = uIStateBinder4;
						num4 = num9;
						num = 0;
					}
					break;
				}
				case 0:
					num3 = num4;
					uIStateBinder = uIStateBinder2;
					num5 = 1;
					goto IL_022e;
				case 7:
				{
					((TMP_Text)(((Item_CoreBoxBase)(this)).u_ComTxt_nameTextMeshProUGUI)).text = (string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName);
					((ETTask)(((Image)(((Item_CoreBoxBase)(this)).u_ComPic_coreImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					CBoardRarityConf cBoardRarityConf = ((TbBoardRarityConf)(((Tables)(CfgManager.tables)).TbBoardRarityConf)).GetOrDefault((cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					((ETTask)(((Image)(((Item_CoreBoxBase)(this)).u_ComImg_CoreRankImage)).SetImageSpriteByIconStr((string)(((CBoardRarityConf)(cBoardRarityConf)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((Item_CoreBoxBase)(this)).ApplyStateColor((Item_CoreBoxBase.EColor)((int)Item_CoreBox.RarityToColor((cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(cBoard)).Rarity))));
					if (tipShow != null)
					{
						num = 4;
						break;
					}
					return;
				}
				default:
					_clickAction = clickAction;
					_unlocked = isUnlocked;
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
					num6 = ((cBoard != null) ? 1 : 0);
					chessBoxID = boardID;
					if ((UnityEngine.Object)(((Item_CoreBoxBase)(this)).u_ComState) != (UnityEngine.Object)(null))
					{
						num2 = num6;
						num = 3;
						break;
					}
					goto IL_023f;
				case 2:
					num3 = num4;
					uIStateBinder = uIStateBinder2;
					num5 = 2;
					goto IL_022e;
				case 4:
					_tipShow = tipShow;
					return;
				case 6:
					num6 = num7;
					((UIStateBinder)(uIStateBinder3)).ApplyState((num8));
					goto IL_023f;
				case 5:
					{
						if (num2 != 0)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_022e:
					num8 = num5;
					uIStateBinder3 = uIStateBinder;
					num7 = num3;
					num = 6;
					break;
					IL_023f:
					num2 = num6;
					num = 5;
					break;
				}
			}
		}

		private static EColor RarityToColor(cfg.Board.EBoardRarityType rarity)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (EColor)(1);
				case 2:
					return (EColor)3;
				case 0:
					return (EColor)(0);
				case 4:
					return (EColor)2;
				case 1:
					return (EColor)(4);
				}
				num = (rarity - (1)) switch
				{
					cfg.Board.EBoardRarityType.D => 5, 
					cfg.Board.EBoardRarityType.A => 2, 
					cfg.Board.EBoardRarityType.C => 4, 
					cfg.Board.EBoardRarityType.B => 0, 
					_ => 1, 
				};
			}
		}

		private void DefaultTisShowAction(RectTransform rect, int id)
		{
			UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(OwnerRectTransform), (chessBoxID), (string)(null), (TipsAlignCorner)(4), (TipsAlignDir)(1));
		}

		protected override void OnEventTipsShowAction()
		{
			int num = 0;
			Action<RectTransform, int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(OwnerRectTransform, chessBoxID);
					return;
				}
				Action<RectTransform, int> tipShow = _tipShow;
				if (tipShow == null)
				{
					action = tipShow;
					num = 1;
				}
				else
				{
					action = tipShow;
					num = 2;
				}
			}
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			Action<RectTransform, int, bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(OwnerRectTransform, chessBoxID, _unlocked);
					return;
				}
				Action<RectTransform, int, bool> clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 0;
				}
				else
				{
					action = clickAction;
					num = 2;
				}
			}
		}

		public void Recycle()
		{
		}
	}
}
