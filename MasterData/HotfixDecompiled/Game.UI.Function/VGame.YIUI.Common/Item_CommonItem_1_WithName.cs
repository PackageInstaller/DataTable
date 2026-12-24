namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_1_WithName : Item_CommonItem_1_WithNameBase, IUIBasePoolable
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

		public void OnRelease()
		{
			((Item_CommonItem_1)(((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1)).OnRelease();
			((TMP_Text)(((Item_CommonItem_1_WithNameBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)("");
		}

		public void UpdateInfoAndDesc(int itemId, string name, int count)
		{
			((Item_CommonItem_1)(((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1)).UpdateData((itemId), (count), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
			((TMP_Text)(((Item_CommonItem_1_WithNameBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(name);
		}

		public void UpdateStyleInfo(int itemId, string styleName)
		{
			((Item_CommonItem_1)(((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1)).UpdateDormStyleData((itemId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((Item_CommonItem_1_WithNameBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(styleName);
		}
	}
}
