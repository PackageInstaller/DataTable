namespace VGame.Model.NewbieGuide
{
	public sealed class LoadGuideGraphJob<TGraph> : DeserializeJobBase where TGraph : class
	{
		public string Path;

		public TGraph Result;

		protected override void OnDeserialize()
		{
			try
			{
				string path = Path;
				TraceRt.ViewEnter((292974592));
				TGraph result = GraphFactory.CreateGraph<TGraph>(path);
				TraceRt.ViewExit();
				Result = result;
			}
			catch (Exception ex)
			{
				Log.Error((Exception)(ex));
				Result = null;
			}
		}
	}
}
