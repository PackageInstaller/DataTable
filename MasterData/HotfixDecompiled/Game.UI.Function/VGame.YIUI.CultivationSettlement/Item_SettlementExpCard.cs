namespace VGame.YIUI.CultivationSettlement
{
	public sealed class Item_SettlementExpCard : Item_SettlementExpCardBase
	{
		public void SetData(ReflectionBriefCardData cardData)
		{
			int num = 3;
			cfg.Board.CChess cChess = default;
			UIPointerEventCapture uIPointerEventCapture = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_ExpCard_Origin)(((Item_SettlementExpCardBase)(this)).u_UIItem_ExpCard_Origin)).UpdateData((Item_ExpCard_OriginData)(new Item_ExpCard_OriginData
					{
						confID = ((cfg.Board.CChess)(cChess)).Id,
						lv = cardData.Level,
						rarity = (int)((cfg.Board.CChess)(cChess)).Rarity
					}));
					((UIStateBinder)(((Item_ExpCard_OriginBase)(((Item_SettlementExpCardBase)(this)).u_UIItem_ExpCard_Origin)).u_ComShadow)).ApplyState((1));
					((Item_ExpCard_Origin)(((Item_SettlementExpCardBase)(this)).u_UIItem_ExpCard_Origin)).SetClickCallback((Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>)(new Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>(ShopItemDetail)));
					uIPointerEventCapture = ((UnityEngine.Component)(((Item_SettlementExpCardBase)(this)).u_UIItem_ExpCard_Origin.OwnerRectTransform)).GetComponentInChildren<UIPointerEventCapture>();
					if ((UnityEngine.Object)(uIPointerEventCapture) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					Log.LogError((string)("无法根据心得卡物品 ID {0} 找到对应的配置"), (cardData.ChessID));
					return;
				default:
					cChess = ItemHelper.GetChessCfgByItemID((cardData.ChessID));
					num = ((cChess != null) ? 1 : 0);
					break;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(uIPointerEventCapture));
					return;
				}
			}
		}

		private void ShopItemDetail(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData rt)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-646701605), (646731645))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
			{
				confID = rt.confID,
				lv = rt.lv,
				rarity = rt.rarity,
				rt = cardItem.OwnerRectTransform,
				ShowStars = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
