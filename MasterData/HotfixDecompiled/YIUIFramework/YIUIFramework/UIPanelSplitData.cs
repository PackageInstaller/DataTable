namespace YIUIFramework
{
	[Serializable]
	[SerializeField]
	public sealed class UIPanelSplitData
	{
		[HideInInspector]
		[SerializeField]
		public GameObject Panel;

		[SerializeField]
		public RectTransform AllViewParent;

		public List<RectTransform> AllCommonView = new List<RectTransform>();

		public List<RectTransform> AllCreateView = new List<RectTransform>();

		[SerializeField]
		public RectTransform DefaultOpenView;

		[SerializeField]
		public RectTransform AllPopupViewParent;

		public List<RectTransform> AllPopupView = new List<RectTransform>();
	}
}
