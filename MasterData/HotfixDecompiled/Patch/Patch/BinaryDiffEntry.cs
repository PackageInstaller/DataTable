namespace Patch
{
	[Serializable]
	public class BinaryDiffEntry
	{
		public string bundleName;

		public string oldBundleName;

		public string changeType;

		public long oldSize;

		public long newSize;

		public long diffSize;

		public string newFileHash;

		public string diffFile;

		public string pufferRelPath;

		public bool noPlatform;
	}
}
