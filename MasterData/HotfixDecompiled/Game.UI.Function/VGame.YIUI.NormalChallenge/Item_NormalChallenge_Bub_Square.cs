namespace VGame.YIUI.NormalChallenge
{
	public sealed class Item_NormalChallenge_Bub_Square : Item_NormalChallenge_Bub_SquareBase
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

		public void SetBubbleText(string text)
		{
			if (text != null)
			{
				switch (0)
				{
				}
				((TMP_Text)(((Item_NormalChallenge_Bub_SquareBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(text);
			}
		}

		public void SetBubbleText(int textId)
		{
			((Item_NormalChallenge_Bub_Square)(this)).SetBubbleText((string)(Lang.GetText((textId), (((byte)(0))) != 0)));
		}
	}
}
