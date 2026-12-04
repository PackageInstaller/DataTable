using System.Collections.Generic;

namespace CSnap.Client;

public class SettingWindowPageData
{
	public bool needDefault;

	public bool showZoneName;

	public List<SettingWindowSubPageData> pageDataList = new List<SettingWindowSubPageData>();
}
