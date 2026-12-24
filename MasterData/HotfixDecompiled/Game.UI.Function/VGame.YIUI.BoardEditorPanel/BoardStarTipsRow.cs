namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class BoardStarTipsRow : MonoBehaviour
	{
		[SerializeField]
		private RectTransform cardHeader;

		[SerializeField]
		private Image cardIcon;

		[SerializeField]
		private Image againstIcon;

		[SerializeField]
		private TextMeshProUGUI cardName;

		[SerializeField]
		private TextMeshProUGUI result;

		[SerializeField]
		private TextMeshProUGUI sources;

		public RectTransform CardHeader => cardHeader;

		public Image CardIcon => cardIcon;

		public Image AgainstIcon => againstIcon;

		public TextMeshProUGUI CardName => cardName;

		public TextMeshProUGUI Result => result;

		public TextMeshProUGUI Sources => sources;
	}
}
