using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.World.WorldInteract;

public class RogueTransferAction : WorldInteractActionBase
{
	private int m_TransferIndex;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		int.TryParse(Data.overrideParam.Split(',')[0], out m_TransferIndex);
		m_TransferIndex--;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		RoomEntityData roomEntityData = AzurWorld.rogueMgr.roomEntityData;
		if (roomEntityData != null)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_NodeSelection_Click");
			if (!roomEntityData.isNotReceiveChest)
			{
				OnRogueEnterRoom();
				return;
			}
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_rogue_reward_unclaimed");
			pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
			pageCommonTipParams.showNoMoreKey = "PageRogueTransfer";
			pageCommonTipParams.confirmCallback = OnRogueEnterRoom;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnRogueEnterRoom()
	{
		if (Host.GetWorldEntity() != null)
		{
			List<uint> nextNodeList = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().nextNodeList;
			int count = nextNodeList.Count;
			uint num = 0u;
			switch (count)
			{
			case 1:
				num = nextNodeList.get_Item(0);
				break;
			case 2:
				num = ((m_TransferIndex == 0) ? nextNodeList.get_Item(0) : nextNodeList.get_Item(1));
				break;
			case 3:
				num = nextNodeList.get_Item(m_TransferIndex);
				break;
			}
			if (num == 0)
			{
				MJLog.LogError("[传送门交互][未获取到正确的跳转guid]", ELogModule.Rogue);
			}
			else
			{
				AzurWorld.rogueMgr.netReq.ReqEnterRoom(num);
			}
		}
	}
}
