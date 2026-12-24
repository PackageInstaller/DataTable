namespace VGame.YIUI.Panel_SmallTips
{
	public class Panel_SmallTipsPanelData
	{
		public RectTransform target;

		public string title = "";

		public string desc = "";

		public bool useSkillDetail;

		public bool allowClickThrough = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public Func<Vector2, bool> trySwitchOnMaskClick;

		public List<(string title, string content)> contentList;

		public TipsAlignCorner corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525));

		public TipsAlignDir dir;

		public bool pivotOnVisualCorner;

		public Vector2 offset = Vector2.zero;

		public string unlockConditionText = "";

		public string warnTipText = "";

		public Transform trigger;

		public Panel_SmallTipsBase.EWidth? fixedWidth;

		public float minHeightOverride;

		public string descriptionText = "";
	}
}
