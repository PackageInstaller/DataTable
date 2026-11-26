using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaUIState_Summon : IState<EKiboArenaSystemUIState>
{
	public bool isWaitingCallback;

	public ulong summonGuid;

	private Vector3 myPos;

	private Vector3 enemyPos;

	public bool isDrag;

	private bool m_AudioSummonStateActive;

	public EKiboArenaSystemUIState StateType => EKiboArenaSystemUIState.Summon;

	public bool CanEnter(EKiboArenaSystemUIState fromState, VarList args)
	{
		if (fromState == EKiboArenaSystemUIState.Normal)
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
		if (toState == EKiboArenaSystemUIState.Normal || toState == EKiboArenaSystemUIState.SwapSummon)
		{
			return true;
		}
		return false;
	}

	public void OnEnter(VarList args)
	{
		TDKiboDuelMap tdKiboDuelMap = KiboDuelAPI.GetMapData().tdKiboDuelMap;
		TDWorldPosPath data = TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.summonPos1.get_Item(1), tdKiboDuelMap.summonPos1.get_Item(2));
		TDWorldPosPath data2 = TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.summonPos2.get_Item(1), tdKiboDuelMap.summonPos2.get_Item(2));
		myPos = data.posPoint.ToVec3();
		enemyPos = data2.posPoint.ToVec3();
		if (KiboDuelDefine.SelfCamp == ECampType.Red)
		{
			Vector3 vector = enemyPos;
			Vector3 vector2 = myPos;
			myPos = vector;
			enemyPos = vector2;
		}
		ulong num = args.GetUlong(0);
		bool flag = args.GetBool(1);
		int fingerID = args.GetInt(2);
		bool isQuickSummon = args.GetBool(3);
		isDrag = flag;
		SetAudioSummonState(flag);
		InputManager.AddKeyListener(EInputKeyType.EConfirmKiBo, OnKeyEConfirmKiBo);
		InputManager.AddKeyListener(EInputKeyType.ECancelKiBo, OnKeyECancelKiBo);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboRingSimulatorSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		StartSummon(num, flag, fingerID, isQuickSummon);
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < -1);
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonStart, VarList.Get() < num < flag);
		if (AppConfigManager.IsMobilePlatformForUI && !flag)
		{
			(CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.SetIgnoreMovementInput(ignore: true);
			ScreenTouch.On_Drag -= OnScreenDrag;
			ScreenTouch.On_Drag += OnScreenDrag;
		}
	}

	public void OnExit(VarList args)
	{
		SetAudioSummonState(active: false);
		summonGuid = 0uL;
		isWaitingCallback = false;
		isDrag = false;
		AzurWorld.KiboDuelSystemMgr.isDragSummoning = false;
		InputManager.RemoveKeyListener(EInputKeyType.EConfirmKiBo, OnKeyEConfirmKiBo);
		InputManager.RemoveKeyListener(EInputKeyType.ECancelKiBo, OnKeyECancelKiBo);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboRingSimulatorSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		ScreenTouch.On_Drag -= OnScreenDrag;
		(CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateCameraTacticsManager)?.SetIgnoreMovementInput(ignore: false);
	}

	public bool GetIsWaitingCallback()
	{
		return isWaitingCallback;
	}

	public void StartSummon(ulong guid, bool isDrag = false, int fingerID = 0, bool isQuickSummon = false)
	{
		if (isWaitingCallback || summonGuid == guid)
		{
			return;
		}
		summonGuid = guid;
		if (AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.StartFreeSumm(guid);
		}
		else if (isQuickSummon)
		{
			if (!AzurWorld.KiboArenaSystemMgr.CheckCanSummon(summonGuid, out var _))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_45"));
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonCheckFail, VarList.Get() < guid);
				return;
			}
			float y = Quaternion.LookRotation(enemyPos - myPos).eulerAngles.y;
			KiboDuelAPI.KiBoFreeSummonStart(guid, myPos, y);
		}
		else if (AppConfigManager.IsMobilePlatformForUI && !InputManager.IsEnableGamePad && !isDrag)
		{
			float y2 = Quaternion.LookRotation(enemyPos - myPos).eulerAngles.y;
			KiboDuelAPI.KiBoFreeSummonStart(guid, myPos, y2);
		}
		else
		{
			KiBoDuelLuaWrapper.KiBoDragSummonStart(guid, fingerID);
		}
		AzurWorld.KiboDuelSystemMgr.isDragSummoning = isDrag;
	}

	public bool TryConfirm(bool isDrag)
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
		if (!AzurWorld.KiboArenaSystemMgr.CheckCanSummon(summonGuid, out var _))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_45"));
			return false;
		}
		if (!KiBoDuelLuaWrapper.IsSummonPosValid())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_06"));
			return false;
		}
		if (AzurWorld.KiboDuelSystemMgr.GetIsPlayAnimation())
		{
			return false;
		}
		isWaitingCallback = true;
		try
		{
			KiBoDuelLuaWrapper.KiBoSummonConfirm();
		}
		catch (Exception arg)
		{
			isWaitingCallback = false;
			MJLog.LogError("[奇波擂台系统] KiBoSummonConfirm 异常 {0}", arg, ELogModule.KiboArena);
			return false;
		}
		return true;
	}

	public void OnKeyEConfirmKiBo(bool press)
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			AzurWorld.KiboArenaSystemMgr.KiBoSummonTryConfirm();
		}
	}

	public void OnKeyECancelKiBo(bool press)
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
		}
	}

	public void OnSummonCallback(EWorldEvent e, VarList v)
	{
		bool flag = v.GetBool(0);
		ulong num = v.GetUlong(1);
		if (num != summonGuid)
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
				summonGuid = 0uL;
				AzurWorld.KiboArenaSystemMgr.ChangeState(EKiboArenaSystemUIState.Normal);
				List<KiboDuelFormationPetInfo> cardList = AzurWorld.KiboArenaSystemMgr.cardList;
				for (int i = 0; i < cardList.Count; i++)
				{
					if (cardList.get_Item(i).guid == num)
					{
						cardList.RemoveAt(i);
						break;
					}
				}
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.RefreshHandCards);
			}
			else
			{
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonConfirm, VarList.Get() < summonGuid);
				summonGuid = 0uL;
				AzurWorld.KiboArenaSystemMgr.ChangeState(EKiboArenaSystemUIState.Normal);
			}
		}
		else
		{
			AzurWorld.KiboArenaSystemMgr.KiboSummonCancel(force: true);
		}
		if (AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.DealAutoSummonResult(flag);
		}
	}

	private void OnScreenDrag(Gesture gesture)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			Vector2 position = gesture.position;
			Ray ray = CameraManager.mainCamera.ScreenPointToRay(position);
			if (new Plane(Vector3.up, myPos).Raycast(ray, out var enter))
			{
				KiboDuelAPI.KiBoSummonChangePos(ray.GetPoint(enter));
			}
		}
	}

	public void OnUpdate()
	{
	}

	public void OnDispose()
	{
		SetAudioSummonState(active: false);
	}

	private void SetAudioSummonState(bool active)
	{
		if (m_AudioSummonStateActive != active)
		{
			m_AudioSummonStateActive = active;
			if (active)
			{
				KiboDuelAPI.EnterKiboArenaAudioState(EKiboArenaAudioState.Summon, this);
			}
			else
			{
				KiboDuelAPI.ExitKiboArenaAudioState(EKiboArenaAudioState.Summon, this);
			}
		}
	}
}
