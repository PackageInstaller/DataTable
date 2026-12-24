namespace VGame.YIUI.Panel_SmallTips
{
	public class Panel_SmallTipsParagraphData
	{
		public RectTransform target;

		public Vector3 anchor;

		public int textId;

		public string content;

		public string title = "";

		public bool useSkillDetail;

		public TipsAlignCorner corner = (TipsAlignCorner)(1);

		public TipsAlignDir dir;

		public bool pivotOnVisualCorner;

		public Vector2 offset = Vector2.zero;

		public TipsExtraBounds extra;

		public Transform trigger;
	}
}
