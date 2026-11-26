using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class FlymsgKiboDuelArenaStart : FlymsgKiboDuelInvite
{
	public override void Created()
	{
		base.Created();
		NetManager.AddListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.SCProtoArenaRestartConfirm, OnSCProtoArenaRestartConfirm);
	}

	public override void Destroy()
	{
		base.Destroy();
		NetManager.RemoveListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.SCProtoArenaRestartConfirm, OnSCProtoArenaRestartConfirm);
	}

	private void OnSCProtoArenaRestartConfirm(int arg1, CSKiboDuelArenaRestartConfirm arg2)
	{
		if (arg2.op == CSKiboDuelArenaRestartConfirm.ConfirmOp.Reject)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_76"));
		}
		PlayAnimHide();
	}

	protected override void SetData(object data)
	{
		if (data is MultiAcceptData multiAcceptData)
		{
			acceptData = multiAcceptData;
		}
	}

	protected override void AcceptCallback()
	{
		UIManager.BackToRoot();
		LSharedCommonAlert.Shared.Close(null);
		StoreManager.GetStore<KiboArenaStore>().ReqKiboArenaPvpReStart(1);
		PlayAnimHide();
	}

	protected override void CancelCallback()
	{
		StoreManager.GetStore<KiboArenaStore>().ReqKiboArenaPvpReStart(2);
		PlayAnimHide();
	}
}
