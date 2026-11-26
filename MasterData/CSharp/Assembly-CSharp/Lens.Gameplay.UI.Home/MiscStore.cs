using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class MiscStore : BaseStore
{
	private Dictionary<uint, int> page2OpenCount = new Dictionary<uint, int>();

	public void OnSCMisc_9907(int errorCode, CSRepeatedUint32 data)
	{
		if (errorCode != 0 || data == null)
		{
			return;
		}
		page2OpenCount.Clear();
		if (data.u32s != null)
		{
			uint[] u32s = data.u32s;
			foreach (uint key in u32s)
			{
				page2OpenCount.set_Item(key, 1);
			}
		}
	}

	public int GetPageOpenCount(uint pageId)
	{
		return page2OpenCount.GetValueOrDefault(pageId, 0);
	}

	public void OnSCMisc_9908(int errorCode, CSUint32 data)
	{
		if (errorCode == 0 && data != null && data.u32 != 0)
		{
			page2OpenCount.set_Item(data.u32, 1);
		}
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		page2OpenCount.Clear();
	}
}
