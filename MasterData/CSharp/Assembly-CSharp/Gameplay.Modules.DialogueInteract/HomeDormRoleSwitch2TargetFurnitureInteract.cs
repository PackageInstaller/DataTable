using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleSwitch2TargetFurnitureInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		int num = DialogueInteractData.InteractParamString.ToInt();
		bool flag = AzurWorld.HomeDormMgr.IsHasTargetFurniture(num);
		bool flag2 = AzurWorld.HomeDormMgr.CurInteractionFurnitureId == num;
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public override void OnExecute()
	{
		AzurWorld.AnniversaryManager.Req_AnnivReportDormInteract(AzurWorld.HomeDormMgr.OnGetCurRoleId(), AzurWorld.HomeDormMgr.CurInteractionFurnitureId);
		int furnitureId = DialogueInteractData.InteractParamString.ToInt();
		AzurWorld.HomeDormMgr.Switch2TargetFurniture(furnitureId, needBlack: true);
		AzurWorld.NpcDialogMgr.StopNpcDialog();
	}

	public override string GetContentDesc()
	{
		TDHomeDormFurniture data = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(DialogueInteractData.InteractParamString.ToInt());
		if (data == null)
		{
			MJLog.LogError("没有对应id:{0}的HomeDormFurniture配置", DialogueInteractData.InteractParamString.ToInt(), ELogModule.Home);
			return "";
		}
		return TDWordsTable.Get("dialogueInteract_homeDormRoleSwitch2TargetFurniture", data.name.value);
	}
}
