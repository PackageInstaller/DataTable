namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_Data_Cell : Item_Data_CellBase
	{
		private const int TextIdDamage = 302107;

		private const int TextIdDamageTaken = 302108;

		private const int TextIdTreat = 302109;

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

		public void SetData(EDataType type, int value, int teamTotal)
		{
			int num = 7;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((Item_Data_CellBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((302107), (((byte)(0))) != 0));
					goto IL_0072;
				case 2:
					num = ((type == (EDataType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 1);
					break;
				case 6:
					((TMP_Text)(((Item_Data_CellBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Add((1088952895), (-1088650787))), (((byte)(0))) != 0));
					goto IL_0072;
				case 4:
					((TMP_Text)(((Item_Data_CellBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(value.ToString());
					num2 = 1913848805;
					if (teamTotal > 0)
					{
						num = 5;
						break;
					}
					goto IL_006a;
				case 1:
					((TMP_Text)(((Item_Data_CellBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((302109), (((byte)(0))) != 0));
					goto IL_0072;
				case 5:
					num2 = (float)value / (float)teamTotal;
					if (num2 > 1908845755)
					{
						num2 = 1908845755;
					}
					goto IL_006a;
				default:
					((Item_Data_CellBase)(this)).ApplyStateDataType((Item_Data_CellBase.EDataType)((int)type));
					num = ((type != EDataType.Damage) ? 2 : 0);
					break;
				case 3:
					{
						Vector3 vector = ((Transform)(((Item_Data_CellBase)(this)).u_ComImg_PrgRectTransform)).localScale;
						vector.x = num2;
						((Transform)(((Item_Data_CellBase)(this)).u_ComImg_PrgRectTransform)).localScale = (vector);
						return;
					}
					IL_0072:
					num = 4;
					break;
					IL_006a:
					num = 3;
					break;
				}
			}
		}
	}
}
