namespace VGame.YIUI
{
	public class SubUINavUnitComponent : Entity, IAwake
	{
		public delegate void IndexRefreshDelegate(int lineIndex, int columnIndex, bool navActive, bool layerActive);

		public Func<int> OnGetLineCount;

		public Func<int> OnGetColumnCount;

		public Func<int> OnGetTotalCount;

		public IndexRefreshDelegate OnIndexRefresh;

		public int CurrentLineIndex;

		public int CurrentColumnIndex;
	}
}
