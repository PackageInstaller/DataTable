using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI.PetDuelArena;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaUIState_InitPick : IState<EKiboArenaSystemUIState>
{
	private ulong selectGuid;

	public EKiboArenaSystemUIState StateType => EKiboArenaSystemUIState.InitPick;

	public bool CanEnter(EKiboArenaSystemUIState fromState, VarList args)
	{
		return true;
	}

	public bool CanExit(EKiboArenaSystemUIState toState, VarList args)
	{
		if (toState == EKiboArenaSystemUIState.Normal)
		{
			return true;
		}
		return false;
	}

	public void OnEnter(VarList args)
	{
		UIManager.Open<PageKiboArenaInitPick>();
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SelectInitPet, OnSelectInitPet);
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EnterInitPick);
		SmartTriggerManager.Trigger(ETriggerType.KiBoArenaInitPickStart, null);
	}

	public void OnExit(VarList args)
	{
		if (Macro.IsKiboRingSimulator)
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.FinishInitPick);
		}
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SelectInitPet, OnSelectInitPet);
		if (Macro.IsKiboRingSimulator)
		{
			selectGuid = AzurWorld.KiboArenaSystemMgr.simulatorFirstGuid;
			ulong tempGuid = selectGuid;
			UniTask.Void(async () =>
			{
				KiboDuelSimulatorManager.instance.ResetDebugAllKiboEntityLogic();
				await UniTask.Delay(4600);
				KiBoDuelLuaWrapper.KiBoSummonStart(tempGuid);
				KiBoDuelLuaWrapper.KiBoSummonConfirm();
				KiBoDuelLuaWrapper.RingKiboFirstDebugSummon();
			});
			List<KiboDuelFormationPetInfo> cardList = AzurWorld.KiboArenaSystemMgr.cardList;
			for (int num = 0; num < cardList.Count; num++)
			{
				if (cardList.get_Item(num).guid == selectGuid)
				{
					cardList.RemoveAt(num);
					break;
				}
			}
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.RefreshHandCards);
		}
		selectGuid = 0uL;
	}

	public void OnSelectInitPet(EKiboArenaSystemEvent e, VarList args)
	{
		ulong num = args.GetUlong(0);
		if (Macro.IsKiboRingSimulator)
		{
			selectGuid = num;
		}
	}

	public void OnUpdate()
	{
	}

	public void OnDispose()
	{
	}
}
