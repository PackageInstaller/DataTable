using CSnap.Core;
using GamePlay;

namespace CustomGamePlay;

public class DropItemNotifyReliable : BaseReliableMsg
{
	public VersionList<DropItemChangeData> DataList = new VersionList<DropItemChangeData>();

	public override void OnReset()
	{
		DataList.Clear();
	}
}
