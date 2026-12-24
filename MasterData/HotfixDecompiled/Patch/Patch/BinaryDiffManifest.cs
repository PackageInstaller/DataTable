namespace Patch
{
	[Serializable]
	public class BinaryDiffManifest
	{
		public string oldVersion;

		public string newVersion;

		public string platform;

		public string buildTime;

		public List<BinaryDiffEntry> entries = new List<BinaryDiffEntry>();

		public List<string> unchangedBundles = new List<string>();
	}
}
