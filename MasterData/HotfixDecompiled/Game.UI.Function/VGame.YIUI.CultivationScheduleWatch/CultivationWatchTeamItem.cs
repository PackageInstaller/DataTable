namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationWatchTeamItem : CultivationWatchTeamItemBase, ICultivationWatchItem, IUIElement<ICultivationWatchItemData>
	{
		public bool isShowAnim;

		public ICultivationWatchItemData Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		public void Update(int idx)
		{
			int num = 1;
			CultivationWatchTeamData cultivationWatchTeamData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					CultivationWatchItemAnimHelper.PlayItemShowAnim((Animator)(((CultivationWatchTeamItemBase)(this)).u_ComCultivationWatchTeamItemAnimator), (idx));
					isShowAnim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 3:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationWatchTeamItem)(this)).Update((CultivationWatchTeamData)(cultivationWatchTeamData));
					if (!isShowAnim)
					{
						num = 0;
						break;
					}
					return;
				default:
					cultivationWatchTeamData = ((CultivationWatchTeamItem)(this)).Data as CultivationWatchTeamData;
					num = ((cultivationWatchTeamData != null) ? 3 : 2);
					break;
				}
			}
		}

		private void Update(CultivationWatchTeamData data)
		{
			int num = 10;
			cfg.Board.CChess cChess = default;
			UIDataValueInt uIDataValueInt4 = default;
			UIDataValueInt uIDataValueInt = default;
			int num2 = default;
			while (true)
			{
				UIDataValueInt uIDataValueInt2;
				int num3;
				switch (num)
				{
				case 6:
					((UIDataValueBase<int>)(((CultivationWatchTeamItemBase)(this)).u_DataType)).SetValue((3), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("心得卡");
					cChess = ItemHelper.GetChessCfgByItemID((data.ReflectionCard.ChessID));
					num = ((cChess == null) ? 8 : 1);
					break;
				case 4:
					uIDataValueInt2 = uIDataValueInt4;
					num3 = 0;
					goto IL_0303;
				case 3:
					uIDataValueInt2 = uIDataValueInt4;
					num3 = 1;
					goto IL_0303;
				default:
					num = ((data.Fans <= 0) ? 2 : 7);
					break;
				case 8:
					Log.Error((string)("conf == null"));
					goto IL_0041;
				case 0:
				{
					UIDataValueInt uIDataValueInt3 = ((CultivationWatchTeamItemBase)(this)).u_DataExtra;
					if (!((CultivationWatchTeamData)(data)).GreatSuccess)
					{
						uIDataValueInt4 = uIDataValueInt3;
						num = 4;
					}
					else
					{
						uIDataValueInt4 = uIDataValueInt3;
						num = 3;
					}
					break;
				}
				case 11:
					if (data.ReflectionCard != null)
					{
						num = 6;
						break;
					}
					goto IL_0041;
				case 7:
					((UIDataValueBase<int>)(((CultivationWatchTeamItemBase)(this)).u_DataType)).SetValue((1), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("粉丝");
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (data.Fans)));
					goto IL_0041;
				case 2:
					num = ((data.Points <= 0) ? 11 : 5);
					break;
				case 5:
					((UIDataValueBase<int>)(((CultivationWatchTeamItemBase)(this)).u_DataType)).SetValue((2), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("积分");
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}<size=20>PT</size> "), (data.Points)));
					goto IL_0041;
				case 1:
					((TMP_Text)(((CultivationWatchTeamItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(((cfg.Board.CChess)(cChess)).Name);
					((UIStateBinder)(((CultivationWatchTeamItemBase)(this)).u_ComCultivationWatchTeamItemUIStateBinder)).ApplyState(((int)((cfg.Board.CChess)(cChess)).Rarity));
					goto IL_0041;
				case 9:
					{
						((UIDataValueBase<int>)(uIDataValueInt)).SetValue((num2), (((byte)(0))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0303:
					num2 = num3;
					uIDataValueInt = uIDataValueInt2;
					num = 9;
					break;
					IL_0041:
					num = 0;
					break;
				}
			}
		}

		public void SetData(ICultivationWatchItemData data, int idx)
		{
			((CultivationWatchTeamItem)(this)).Data = (ICultivationWatchItemData)(data);
			((CultivationWatchTeamItem)(this)).Update((idx));
		}
	}
}
