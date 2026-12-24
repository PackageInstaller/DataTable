namespace VGame.YIUI.NormalChallenge
{
	public sealed class Item_NormalChallenge_CoreBox : Item_NormalChallenge_CoreBoxBase
	{
		private System.Action onClick;

		public void SetClick(System.Action click)
		{
			onClick = click;
		}

		public void SetText(string text)
		{
			if (text == null)
			{
				text = string.Empty;
			}
			switch (0)
			{
			}
			((TMP_Text)(((Item_NormalChallenge_CoreBoxBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(text);
		}

		protected override void OnEventClickCoreBoxAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (onClick != null)
					{
						break;
					}
					return;
				case 0:
					onClick();
					return;
				}
				num = 0;
			}
		}
	}
}
