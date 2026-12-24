namespace VGame.YIUI.Panel_CultivationScheduleTip
{
	public class Panel_CultivationScheduleTipPanelData
	{
		public CultivationCharacterData character;

		public Transform target;

		public Transform blockRoot;

		public TipsAlignCorner corner = (TipsAlignCorner)2;

		public TipsAlignDir dir;

		public Vector2 offset = Vector2.zero;

		public System.Action onClosed;
	}
}
