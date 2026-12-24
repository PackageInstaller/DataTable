namespace Exceptionless
{
	public class ExtendedDataInfo
	{
		public string Name { get; set; }

		public object Data { get; set; }

		public int? MaxDepthToSerialize { get; set; }

		public ICollection<string> ExcludedPropertyNames { get; set; }

		public bool IgnoreSerializationErrors { get; set; }

		public ExtendedDataInfo()
		{
			ExcludedPropertyNames = new List<string>();
		}
	}
}
