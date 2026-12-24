namespace VGame.YIUI.NormalChallenge
{
	public sealed class Item_NormalChallenge_Bub_Roun : Item_NormalChallenge_Bub_RounBase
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
				((TMP_Text)(((Item_NormalChallenge_Bub_RounBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(text);
			}
		}

		public void SetBubbleText(int textId)
		{
			((Item_NormalChallenge_Bub_Roun)(this)).SetBubbleText((string)(Lang.GetText((textId), (((byte)(0))) != 0)));
		}
	}
}
