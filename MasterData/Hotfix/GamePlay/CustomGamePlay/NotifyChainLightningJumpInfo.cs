using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class NotifyChainLightningJumpInfo : BaseReliableMsg
{
	public List<FNotifyChainJumpInfo> NotifyChainJumpInfoList = new List<FNotifyChainJumpInfo>();

	public override void OnReset()
	{
		NotifyChainJumpInfoList.Clear();
	}
}
