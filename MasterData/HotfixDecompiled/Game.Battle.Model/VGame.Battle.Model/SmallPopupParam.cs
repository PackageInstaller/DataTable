namespace VGame.Battle.Model
{
	public sealed class SmallPopupParam
	{
		public ESmallPopupMode Mode;

		public ESmallPopupBackground Background;

		public string Content;

		public Action<bool> OnTipsConfirm;

		public string Title;

		public int MaxLength;

		public string InitialText;

		public bool CheckSensitiveWord;

		public Action<string> OnInputConfirm;

		public System.Action OnCancel;
	}
}
