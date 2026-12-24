namespace VGame.YIUI.Common
{
	public sealed class StrategyTipsColumn : MonoBehaviour
	{
		[SerializeField]
		private VerticalLayoutGroup columnLayout;

		[SerializeField]
		private VerticalLayoutGroup featureRows;

		[SerializeField]
		private RectTransform title;

		[SerializeField]
		private RectTransform intro;

		[SerializeField]
		private RectTransform titleBackground;

		public VerticalLayoutGroup ColumnLayout => columnLayout;

		public VerticalLayoutGroup FeatureRows => featureRows;

		public RectTransform Title => title;

		public RectTransform Intro => intro;

		public RectTransform TitleBackground => titleBackground;
	}
}
