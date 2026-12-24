namespace VGame.YIUI.Common
{
	public sealed class Item_Consumables_1 : Item_Consumables_1Base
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

		public void SetData(int itemId, int num, int needNum)
		{
			((TMP_Text)(((Item_Consumables_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (num), (needNum))), (((byte)(1))) != 0);
			((Item_CommonItem_1)(((Item_Consumables_1Base)(this)).u_UISlot_CommonItem_1)).UpdateData((itemId), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
		}
	}
}
