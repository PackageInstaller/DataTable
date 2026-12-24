namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_Reward_Text : Item_Reward_TextBase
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

		public void SetData(string title, string value, ETextColot state)
		{
			((TMP_Text)(((Item_Reward_TextBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
			((TMP_Text)(((Item_Reward_TextBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Item_Reward_TextBase)(this)).ApplyStateTextColot((Item_Reward_TextBase.ETextColot)((int)state));
		}
	}
}
