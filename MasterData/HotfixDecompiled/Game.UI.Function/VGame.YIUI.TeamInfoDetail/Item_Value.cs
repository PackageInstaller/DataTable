namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class Item_Value : Item_ValueBase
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

		public void SetName(string name)
		{
			((TMP_Text)(((Item_ValueBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(name);
		}

		public void SetValue(string value)
		{
			((TMP_Text)(((Item_ValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(value);
		}
	}
}
