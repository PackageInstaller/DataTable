namespace VGame.YIUI.MatchRecord
{
	public sealed class BonusItem : BonusItemBase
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

		public void UpdateData(string name, string value)
		{
			((TMP_Text)(((BonusItemBase)(this)).u_ComTxt_NonusNameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((BonusItemBase)(this)).u_ComTxt_NonusNumTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(value), (((byte)(1))) != 0);
			((TMP_Text)(((BonusItemBase)(this)).u_ComTxt_NonusNameTextMeshProUGUI)).ForceMeshUpdate((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((BonusItemBase)(this)).u_ComTxt_NonusNumTextMeshProUGUI)).ForceMeshUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
		}
	}
}
