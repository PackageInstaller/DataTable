using System.Collections.Generic;

public class BaseTabsCtrl : WMBaseDialog
{
	protected IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _shopsTabsConfig;

	public virtual void InitShow(int firstJumpTabId = 0)
	{
		_shopsTabsConfig = LogicCache.DicShopsTabsConfig;
		Common.InitFullRect(transform);
	}

	protected static bool CheckTabIsOpen(string tabIdStr)
	{
		long serverTime = RpcClient.inst.ServerTime;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicShopsTabsConfig.get_Item(tabIdStr);
		return (string.IsNullOrEmpty(readOnlyDictionary.get_Item("open_time").Trim()) || serverTime >= LogicUtils.DateTimeToUnixTimeStamp(readOnlyDictionary.get_Item("open_time").Trim())) && (string.IsNullOrEmpty(readOnlyDictionary.get_Item("close_time").Trim()) || serverTime <= LogicUtils.DateTimeToUnixTimeStamp(readOnlyDictionary.get_Item("close_time").Trim()));
	}
}
