namespace VGame.YIUI.FinalChallenge
{
	public sealed class Item_Final_Bubble : Item_Final_BubbleBase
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
				((TMP_Text)(((Item_Final_BubbleBase)(this)).u_ComTxt_BubbleTextMeshProUGUI)).text = (string)(text);
			}
		}
	}
}
