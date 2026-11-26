using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaUIState_SwapSummon : IState<EKiboArenaSystemUIState>
{
	private bool isWaitingCallback;

	private ulong summonGuid;

	private ulong targetGuid;

	private bool isSwapConfirmed;

	public List<ulong> swapGuids = new List<ulong>();

	public EKiboArenaSystemUIState StateType => EKiboArenaSystemUIState.SwapSummon;

	public bool CanEnter(EKiboArenaSystemUIState fromState, VarList args)
	{
		if (fromState == EKiboArenaSystemUIState.Summon)
		{
			return true;
		}
		return false;
	}

	public bool CanExit(EKiboArenaSystemUIState toState, VarList args)
	{
		if (toState == EKiboArenaSystemUIState.Finish)
		{
			return true;
		}
		if (isWaitingCallback)
		{
			return false;
		}
		return true;
	}

	public void OnEnter(VarList args)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			InputManager.SetInputmap(EInputMapType.NestSwapSummon, enableUI: true);
			Page page = UIManager.GetPage("pagePetDuel");
			if (page != null)
			{
				page.overrideInputMap = EInputMapType.NestSwapSummon;
			}
		}
		InputManager.AddKeyListener(EInputKeyType.ENestSwapSummon1, OnKey1);
		InputManager.AddKeyListener(EInputKeyType.ENestSwapSummon2, OnKey2);
		InputManager.AddKeyListener(EInputKeyType.ENestSwapSummon3, OnKey3);
		InputManager.AddKeyListener(EInputKeyType.ECancelSwapSummon, OnKeyCancel);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboRingSimulatorSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		Dictionary<ulong, int> dictionary = args.GetObject(0) as Dictionary<ulong, int>;
		summonGuid = args.GetUlong(1);
		swapGuids = dictionary.Keys.ToList();
		isSwapConfirmed = false;
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.StartSwapSummon, VarList.Get() < swapGuids < dictionary);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnDisableSummonSatateChange);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			(CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.SetIgnoreMovementInput(ignore: true);
		}
	}

	public void CancelSummon()
	{
		if (!isWaitingCallback)
		{
			if (Macro.IsKiboRingSimulator)
			{
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoSummonCancel, null);
			}
			else
			{
				KiBoDuelLuaWrapper.KiBoSummonCancel();
			}
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonCancel);
			AzurWorld.KiboArenaSystemMgr.ChangeState(EKiboArenaSystemUIState.Normal);
		}
	}

	public void ConfirmSummonByIndex(int index)
	{
		if (index >= 0 && index < swapGuids.Count)
		{
			ConfirmSwapSummon(swapGuids.get_Item(index));
		}
	}

	public bool ConfirmSwapSummon(ulong targetGuid)
	{
		if (isWaitingCallback)
		{
			return false;
		}
		KiboArenaStore store = StoreManager.GetStore<KiboArenaStore>();
		if (!Macro.IsKiboRingSimulator && (store.GetScore(isSelf: true) <= 0 || store.GetScore(isSelf: false) <= 0))
		{
			return false;
		}
		if (!AzurWorld.KiboArenaSystemMgr.CheckCanSwap(targetGuid, out var _))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_45"));
			return false;
		}
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ClickConfirmSwapSummon, VarList.Get() < targetGuid);
		isWaitingCallback = true;
		this.targetGuid = targetGuid;
		KiboDuelAPI.KiBoSummonReplace(targetGuid);
		return true;
	}

	public void OnExit(VarList args)
	{
		if (!isSwapConfirmed)
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.CancelSwapSummon);
		}
		isSwapConfirmed = false;
		InputManager.RemoveKeyListener(EInputKeyType.ENestSwapSummon1, OnKey1);
		InputManager.RemoveKeyListener(EInputKeyType.ENestSwapSummon2, OnKey2);
		InputManager.RemoveKeyListener(EInputKeyType.ENestSwapSummon3, OnKey3);
		InputManager.RemoveKeyListener(EInputKeyType.ECancelSwapSummon, OnKeyCancel);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboRingSimulatorSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnDisableSummonSatateChange);
		swapGuids.Clear();
		isWaitingCallback = false;
		summonGuid = 0uL;
		targetGuid = 0uL;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			(CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.SetIgnoreMovementInput(ignore: false);
		}
	}

	public void OnSummonCallback(EWorldEvent e, VarList v)
	{
		bool flag = v.GetBool(0);
		if (v.GetUlong(1) != summonGuid)
		{
			return;
		}
		isWaitingCallback = false;
		if (flag)
		{
			if (Macro.IsKiboRingSimulator)
			{
				AzurWorld.KiboArenaSystemMgr.SetInSummonCd();
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonConfirm, VarList.Get() < summonGuid);
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ConfirmSwapSummon, VarList.Get() < summonGuid);
				isSwapConfirmed = true;
				List<KiboDuelFormationPetInfo> cardList = AzurWorld.KiboArenaSystemMgr.cardList;
				int num = -1;
				for (int i = 0; i < cardList.Count; i++)
				{
					if (cardList.get_Item(i).guid == summonGuid)
					{
						num = i;
						cardList.RemoveAt(i);
						break;
					}
				}
				if (num != -1 && AzurWorld.KiboArenaSystemMgr.allFormationKiboInfo.TryGetValue(targetGuid, out var value))
				{
					cardList.Insert(num, value.formationInfo);
				}
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.RefreshHandCards);
				AzurWorld.KiboArenaSystemMgr.ChangeState(EKiboArenaSystemUIState.Normal);
			}
			else
			{
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonConfirm, VarList.Get() < summonGuid);
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ConfirmSwapSummon, VarList.Get() < summonGuid);
				isSwapConfirmed = true;
				AzurWorld.KiboArenaSystemMgr.ChangeState(EKiboArenaSystemUIState.Normal);
			}
		}
		else
		{
			CancelSummon();
		}
		if (AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.DealAutoSummonResult(flag);
		}
	}

	private void OnDisableSummonSatateChange(EKiboArenaSystemEvent e, VarList v)
	{
		if (!AzurWorld.KiboArenaSystemMgr.CheckCanSummon(summonGuid, out var _))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_45"));
			if (AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
			{
				AzurWorld.KiboArenaSystemMgr.DealAutoSummonResult(b: false);
			}
			CancelSummon();
		}
	}

	private void OnKeyCancel(bool press)
	{
		CancelSummon();
	}

	private void OnKey1(bool press)
	{
		ConfirmSummonByIndex(0);
	}

	private void OnKey2(bool press)
	{
		ConfirmSummonByIndex(1);
	}

	private void OnKey3(bool press)
	{
		ConfirmSummonByIndex(2);
	}

	public void OnUpdate()
	{
	}

	public void OnDispose()
	{
	}
}
