namespace System.Diagnostics
{
	[DefaultMember("Item")]
	public class ProcessThreadCollection : ReadOnlyCollectionBase
	{
		public ProcessThreadCollection(ProcessThread[] processThreads)
		{
			InnerList.AddRange(processThreads);
		}
	}
}
