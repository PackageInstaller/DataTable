using CSnap.Client;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class ClientProcessDpEventReliableSystem : ClientProcessReliableMsgBaseSystem<DriftPlatformEventReliable>
{
	protected override bool ProcessSingleReliableMsg(DriftPlatformEventReliable _msg)
	{
		if (_msg.EventType == EDriftPlatformEventNotifyType.CallDpSuccess)
		{
			DoCallDpSuccess(_msg);
		}
		return true;
	}

	private void DoCallDpSuccess(DriftPlatformEventReliable _msg)
	{
		GameConst gameConst = PbConfigManager.GetTables()?.TbGameConst.Get(60003);
		if (gameConst != null && gameConst.IntArray.Count >= 1)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(gameConst.IntArray.get_Item(0));
		}
	}
}
