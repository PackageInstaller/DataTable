namespace VGame.YIUI.CultivationMain
{
	public sealed class Item_WinningPointsContent : Item_WinningPointsContentBase
	{
		public void SetData(int points, int threshold, int remaining)
		{
			int num = 0;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
				{
					EPromotion ePromotion = (EPromotion)num4;
					((Item_WinningPointsContentBase)(this)).ApplyStatePromotion((Item_WinningPointsContentBase.EPromotion)((int)ePromotion));
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComPointsLabel)).text = (string)(Lang.GetText((303093), (((byte)(0))) != 0));
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComRemainingLabel)).text = (string)(Lang.GetText((303094), (((byte)(0))) != 0));
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComPoints)).text = (string)(points.ToString());
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComThreshold)).text = (string)($"/ {threshold}");
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComRemaining)).text = (string)(remaining.ToString());
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComUnit)).text = (string)(Lang.GetText((ExprUtility.Multiply((420500081), (1314669278))), (((byte)(0))) != 0));
					switch (ePromotion)
					{
					default:
						return;
					case EPromotion.Achieved:
						num = 7;
						break;
					case EPromotion.NotAchieved:
						num = 1;
						break;
					case EPromotion.FinalMatch:
						num = 2;
						break;
					}
					break;
				}
				case 4:
					num3 = 0;
					goto IL_02f5;
				case 7:
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComStatus)).text = (string)(Lang.GetText((303095), (((byte)(0))) != 0));
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComDescription)).text = (string)(Lang.GetText((303096), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				case 5:
					num3 = 1;
					goto IL_02f5;
				case 1:
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComStatus)).text = (string)(string.Format(Lang.GetText((ExprUtility.Xor((-1926357758), (-1926593797))), (((byte)(0))) != 0), num2));
					((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComDescription)).text = (string)(string.Format(Lang.GetText((303098), (((byte)(0))) != 0), threshold));
					return;
				default:
					num2 = ExprUtility.Subtract((threshold), (points));
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 4);
					break;
				case 3:
					if (remaining != (1))
					{
						num = 5;
						break;
					}
					num3 = 2;
					goto IL_02f5;
				case 2:
					{
						((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComStatus)).text = (string)(Lang.GetText((303099), (((byte)(0))) != 0));
						((TMP_Text)(((Item_WinningPointsContentBase)(this)).u_ComDescription)).text = (string)(string.Format(Lang.GetText((ExprUtility.Add((1917447846), (-1917144745))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), num2));
						return;
					}
					IL_02f5:
					num4 = num3;
					num = 6;
					break;
				}
			}
		}
	}
}
