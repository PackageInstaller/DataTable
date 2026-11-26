using System.Collections.Generic;
using System.Text;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchLogUtil
{
	public static string GetCurrentLoadingOperationLog()
	{
		List<DebugPackageData> debugPackageData = YooAssets.GetDebugPackageData();
		new List<DebugOperationInfo>();
		List<DebugProviderInfo> list = new List<DebugProviderInfo>();
		foreach (DebugPackageData item in debugPackageData)
		{
			list.AddRange(item.ProviderInfos);
		}
		List<DebugProviderInfo> list2 = list.FindAll((DebugProviderInfo v) => v.Status == "None" || v.Status == "Processing");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DebugProviderInfo item2 in list2)
		{
			stringBuilder.AppendLine($"AssetPath: {item2.AssetPath} Status: {item2.Status} BeginTime: {item2.BeginTime} abCount: {item2.DependBundles.Count}");
		}
		return stringBuilder.ToString();
	}
}
