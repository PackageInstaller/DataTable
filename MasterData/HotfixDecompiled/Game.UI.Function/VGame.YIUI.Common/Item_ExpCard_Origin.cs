namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_Origin : Item_ExpCard_OriginBase
	{
		private Item_ExpCard_OriginData item_ExpCard_OriginData;

		private Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> clickCallback;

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

		public void UpdateData(Item_ExpCard_OriginData data)
		{
			int num = 4;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((Item_ExpCard_OriginBase)(this)).u_ComItem_RefCardIcon_1UIStateBinder)).gameObject)).SetActive((((byte)(1))) != 0);
					cfg.Board.CChessTag cChessTag = ((cfg.Board.CChess)(cChess)).Tags[0];
					((UIStateBinder)(((Item_ExpCard_OriginBase)(this)).u_ComItem_RefCardIcon_1UIStateBinder)).ApplyState((ExprUtility.Subtract(((int)((cfg.Board.CChessTag)(cChessTag)).Tag), (1))));
					goto IL_01d7;
				}
				case 3:
					((ETTask)(((Image)(((Item_ExpCard_OriginBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_ExpCard_OriginBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((((cfg.Board.CChess)(cChess)).Tags.Count > 0) ? 1 : 2);
					continue;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_ExpCard_OriginBase)(this)).u_ComItem_RefCardIcon_1UIStateBinder)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_01d7;
				case 0:
					{
						((UIStateBinder)(((Item_ExpCard_OriginBase)(this)).u_ComImg_ItemRankUIStateBinder)).ApplyState(((int)((cfg.Board.CChess)(cChess)).Rarity));
						return;
					}
					IL_01d7:
					num = 0;
					continue;
				}
				item_ExpCard_OriginData = data;
				int confID = data.confID;
				_ = data.lv;
				_ = data.rarity;
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((confID));
				if (cChess == null)
				{
					return;
				}
				num = 3;
			}
		}

		public void SetClickCallback(Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> callback)
		{
			clickCallback = callback;
		}

		public void SetLockState(bool locked)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_ExpCard_OriginBase)(this)).u_ComLockRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_ExpCard_OriginBase)(this)).u_ComLockRectTransform)).gameObject)).SetActive(((locked ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventSelectAction()
		{
			int num = 1;
			Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(this, item_ExpCard_OriginData);
					return;
				}
				Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> action2 = clickCallback;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}
	}
}
