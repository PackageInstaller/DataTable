namespace VGame.Mono.ViewBridge
{
	public class ScrollerView : MonoBehaviour
	{
		public string scrollerViewTypeId;

		public string scrollerViewSubTypeId;

		public static Action<string, ScrollerView> Bridge;

		public List<EnhancedScrollerCellView> cells;

		public void Start()
		{
			switch ((Bridge != null) ? 0 : 1)
			{
			default:
				ClientBridge.PostDLLLoad += (Action)(new Action(Start));
				break;
			case 0:
				Bridge(scrollerViewTypeId, this);
				break;
			}
		}
	}
}
