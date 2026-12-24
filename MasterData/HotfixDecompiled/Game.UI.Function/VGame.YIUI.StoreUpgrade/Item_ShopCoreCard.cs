namespace VGame.YIUI.StoreUpgrade
{
	public sealed class Item_ShopCoreCard : Item_ShopCoreCardBase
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

		public void SetData(ChessSaveInfo chessInfo, bool selected, bool equipped = false)
		{
			cfg.Board.CChess cChess = default;
						goto __obf_state_203_default;
			__obf_state_203_default:
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
				if (cChess != null)
				{
					goto __obf_state_203_0;
				}
				return;
			__obf_state_203_3:
				if (((cfg.Board.CChess)(cChess)).Tags.Count > 0)
				{
					goto __obf_state_203_2;
				}
				goto IL_0152;
			__obf_state_203_0:
				((Image)(((Item_ShopCoreCardBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
				((TMP_Text)(((Item_ShopCoreCardBase)(this)).u_ComText_PtTextMeshProUGUI)).SetText((string)(ZString.Format((string)("等级{0}"), (chessInfo.level))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((Item_ShopCoreCardBase)(this)).u_ComText_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)(1))) != 0);
				((Item_ShopCoreCardBase)(this)).ApplyStateTypeColor((Item_ShopCoreCardBase.ETypeColor)((int)((cfg.Board.CChess)(cChess)).Rarity));
				if (((cfg.Board.CChess)(cChess)).Tags != null)
				{
					goto __obf_state_203_3;
				}
				goto IL_0152;
			__obf_state_203_2:
				((Item_RefCardIcon_1)(((Item_ShopCoreCardBase)(this)).u_UIItem_RefCardIcon_1)).SetTag((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(((cfg.Board.CChess)(cChess)).Tags[0])).Tag));
				goto IL_0152;
			__obf_state_203_1:
				{
					((GameObject)(((UnityEngine.Component)(((Item_ShopCoreCardBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_ShopCoreCardBase)(this)).u_ComCarryRectTransform)).gameObject)).SetActive(((equipped ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0152:
				goto __obf_state_203_1;


		}

		public void SetSelected(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_ShopCoreCardBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
