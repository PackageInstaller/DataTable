using System;

namespace Framework.Runtime;

public class DefaultFileSystemHelper : FileSystemHelperBase
{
	private const string PDKAIAFOELO = "jar:";

	public override LKIMADEPCBK BHBAEPMAEGO(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, bool NDDDAAMFJBO)
	{
		if (LAIGGDHAOMK.StartsWith("jar:", StringComparison.Ordinal))
		{
			return null;
		}
		return new EJOPFGBGBOA(LAIGGDHAOMK, KFAPJKBMCHH, NDDDAAMFJBO);
	}
}
