namespace Patch
{
	[Serializable]
	public class BundleVerifyManifest
	{
		public const string FileName = "bundle_verify_manifest.json";

		public string version;

		public string platform;

		public List<BundleVerifyEntry> bundles = new List<BundleVerifyEntry>();
	}
}
