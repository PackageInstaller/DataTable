namespace Patch
{
	public struct IFixCdnPatch
	{
		public string Url;

		public string FileName;

		public string LocalPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(208))
				{
					return WrappersManagerImpl.GetPatch(208).__Gen_Wrap_58(ref this);
				}
				return Path.Combine(PatchPathLayout.IFixPlatformRoot, FileName);
			}
		}
	}
}
