namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CellBoxShopCardFeatureHandler : AEvent<Evt_UI_CellBoxShopCardFeatureVisible>
	{
		private Transform _tipsOriginParent;

		protected override void Run(Scene scene, Evt_UI_CellBoxShopCardFeatureVisible evt)
		{
			int num = 7;
			Transform transform = default;
			BoardEditorPanelPanel boardEditorPanelPanel2 = default;
			CardShop cardShop2 = default;
			RectTransform rectTransform = default;
			object obj = default;
			ChessPiece chessPiece = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj2;
				switch (num)
				{
				case 2:
					obj4 = ((UnityEngine.Component)(transform)).GetComponent<ChessPiece>();
					goto IL_021d;
				case 8:
				{
					CardShop cardShop = ((BoardEditorPanelPanelBase)(boardEditorPanelPanel2)).u_UICardShop;
					if (cardShop == null)
					{
						cardShop2 = cardShop;
						num = 10;
					}
					else
					{
						cardShop2 = cardShop;
						num = 9;
					}
					break;
				}
				case 6:
					transform = ((Transform)(((Transform)(rectTransform)).GetChild((evt.Index - (1))))).Find((string)("ChessRoot/Feature"));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						obj4 = null;
						goto IL_021d;
					}
					num = 2;
					break;
				default:
				{
					BoardEditorPanelPanel boardEditorPanelPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BoardEditorPanelPanel>();
					if (boardEditorPanelPanel == null)
					{
						boardEditorPanelPanel2 = boardEditorPanelPanel;
						num = 5;
					}
					else
					{
						boardEditorPanelPanel2 = boardEditorPanelPanel;
						num = 8;
					}
					break;
				}
				case 9:
					obj2 = ((CardShopBase)(cardShop2)).u_ComBuyContentRectTransform;
					goto IL_020f;
				case 5:
					obj2 = null;
					goto IL_020f;
				case 12:
					if (evt.Index < (1))
					{
						return;
					}
					num = 3;
					break;
				case 11:
					rectTransform = (RectTransform)obj;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 12;
					break;
				case 1:
					chessPiece = (ChessPiece)obj3;
					if (!(UnityEngine.Object)(chessPiece) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					if (evt.Index > ((Transform)(rectTransform)).childCount)
					{
						return;
					}
					num = 6;
					break;
				case 10:
					obj2 = null;
					goto IL_020f;
				case 0:
					num = ((!evt.ShowFeature) ? 13 : 4);
					break;
				case 4:
					((ChessPiece)(chessPiece)).ShowTips((null));
					((CellBoxShopCardFeatureHandler)(this)).BringFeatureTipsAboveShopItems((ChessPiece)(chessPiece));
					return;
				case 13:
					{
						((CellBoxShopCardFeatureHandler)(this)).RestoreFeatureTipsParent((ChessPiece)(chessPiece));
						((ChessPiece)(chessPiece)).SwitchShowTips((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_020f:
					obj = obj2;
					num = 11;
					break;
					IL_021d:
					obj3 = obj4;
					num = 1;
					break;
				}
			}
		}

		private void BringFeatureTipsAboveShopItems(ChessPiece chess)
		{
			Transform transform = default;
			Transform transform2 = default;
						goto __obf_state_115_default;
			__obf_state_115_default:
				if (!(UnityEngine.Object)(chess.FeatureTipsRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_115_2;
				}
				return;
			__obf_state_115_3:
				_tipsOriginParent = ((Transform)(transform)).parent;
				((Transform)(transform)).SetParent((Transform)(transform2), (((byte)(1))) != 0);
				goto IL_0042;
			__obf_state_115_2:
				if (!(UnityEngine.Object)(((ChessPiece)(chess)).board) == (UnityEngine.Object)(null))
				{
					goto __obf_state_115_4;
				}
				return;
			__obf_state_115_4:
				transform = ((GameObject)(chess.FeatureTipsRoot)).transform;
				transform2 = ((UnityEngine.Component)(((ChessPiece)(chess)).board)).transform;
				if ((UnityEngine.Object)(((Transform)(transform)).parent) != (UnityEngine.Object)(transform2))
				{
					goto __obf_state_115_3;
				}
				goto IL_0042;
			__obf_state_115_1:
				{
					((Transform)(transform)).SetAsLastSibling();
					return;
				}
			IL_0042:
				goto __obf_state_115_1;


		}

		private void RestoreFeatureTipsParent(ChessPiece chess)
		{
						goto __obf_state_116_default;
			__obf_state_116_0:
				if ((UnityEngine.Object)(_tipsOriginParent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_116_1;
			__obf_state_116_default:
				if ((UnityEngine.Object)(chess.FeatureTipsRoot) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_116_0;
			__obf_state_116_1:
				((Transform)(((GameObject)(chess.FeatureTipsRoot)).transform)).SetParent((Transform)(_tipsOriginParent), (((byte)(0))) != 0);
				_tipsOriginParent = null;
				return;


		}
	}
}
