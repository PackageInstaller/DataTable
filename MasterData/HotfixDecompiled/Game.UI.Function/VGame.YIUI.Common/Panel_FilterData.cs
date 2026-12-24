namespace VGame.YIUI.Common
{
	public class Panel_FilterData
	{
		public List<FilterOptions> FilterOptionsBP = new List<FilterOptions>();

		public BindableProperty<List<FilterOptions>> SelectOptionsBP = new BindableProperty<List<FilterOptions>>(new List<FilterOptions>());

		public BindableProperty<int> SortBy = new BindableProperty<int>(0);

		public int MaxSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));

		public int MinSelectCount;

		public bool NeedClearBtn = (byte)(1) != 0;
	}
}
