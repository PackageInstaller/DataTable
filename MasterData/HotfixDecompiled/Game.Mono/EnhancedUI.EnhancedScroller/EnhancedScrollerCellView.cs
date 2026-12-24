namespace EnhancedUI.EnhancedScroller
{
	public class EnhancedScrollerCellView : MonoBehaviour
	{
		[SerializeField]
		public SerializableDictionary<string, GameObject> links;

		public string cellIdentifier;

		[NonSerialized]
		public int cellIndex;

		[NonSerialized]
		public int dataIndex;

		[NonSerialized]
		public bool active;

		public virtual void RefreshCellView()
		{
		}
	}
}
