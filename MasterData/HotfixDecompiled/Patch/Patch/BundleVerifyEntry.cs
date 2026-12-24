namespace Patch
{
	[Serializable]
	public class BundleVerifyEntry
	{
		public string bundleName;

		public string hash;

		public long size;

		public string cdnUrl;
	}
}
