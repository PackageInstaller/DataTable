using System.Collections.Generic;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchInputAction : PlayerSkillInputAction, IInputUpdate
{
	private const float k_SuspiciousBlockSeconds = 10f;

	private const float k_BlockSequenceGapSeconds = 10f;

	private readonly Dictionary<string, float> m_gateBlockFirstTime = new Dictionary<string, float>();

	private readonly Dictionary<string, float> m_gateBlockLastTime = new Dictionary<string, float>();

	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnPetCatch(isPress);
	}

	private void OnPetCatch(bool ispress)
	{
		if (ispress)
		{
			MJLog.LogImportant("奇波捕获[流程控制]: 已按下G快捷键准备进入星结", ELogModule.PetCatch);
		}
		if (PetCatchManager.UseRealTimePetCatch)
		{
			RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr.GetRealTimePetCatchInstance();
			if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
			{
				if (ispress)
				{
					MJLog.LogImportant("奇波捕获[流程控制]: 按G退出实时瞄准", ELogModule.PetCatch);
				}
				AzurWorld.PetCatchManagerMgr.TryRealTimePetCatch();
				return;
			}
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			AzurWorld.PetCatchManagerMgr.TryNestCoopPetCatch();
		}
		else if (PetCatchManager.UseRealTimePetCatch)
		{
			if (CheckRealTimePetCatchConditions())
			{
				m_gateBlockFirstTime.Clear();
				m_gateBlockLastTime.Clear();
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
				AzurWorld.PetCatchManagerMgr.TryRealTimePetCatch();
			}
		}
		else if (CheckSinglePetCatchConditions())
		{
			m_gateBlockFirstTime.Clear();
			m_gateBlockLastTime.Clear();
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			AzurWorld.PetCatchManagerMgr.TrySinglePetCatch();
		}
	}

	private bool CheckCommonPetCatchConditions()
	{
		if (AzurWorld.QuickItemMgr.isClickMainQuickItemBar)
		{
			BlockAndLog("主快捷栏展开中", "奇波捕获[拦截]: G快捷键被拦截 - 主快捷栏展开中");
			return false;
		}
		if (AzurWorld.MultiPlayerCityMgr != null && AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			WorldAdapter.ShowFlyMsg("ui_multimaincity_starlinktip", isWordsKey: true);
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_Forbid);
			return false;
		}
		if (UIManager.IsPageShowed("pageMountRoulette") || UIManager.IsPageShowed("pagePetDecryptRoulette"))
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_Forbid);
			return false;
		}
		if (PetCatchManager.IsRunningPetCatchInterruptPlayable())
		{
			BlockAndLog("互斥玩法进行中", "奇波捕获[拦截]: G快捷键被拦截 - 相机/变身互斥类玩法进行中拦截");
			return false;
		}
		if (!WorldAdapter.CheckCanCatchPet())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_System);
			return false;
		}
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.PetCatch, isRefuseReq: true))
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_Forbid);
			return false;
		}
		if (!m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignorePetCatch))
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_SkillInput);
			LogSkillInputIgnoreResidue();
			return false;
		}
		if (!m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreEvade))
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_SkillInput, "_Evade");
			LogSkillInputIgnoreResidue();
			return false;
		}
		AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.entity as AliveEntity;
		AliveEntity aliveEntity2 = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
		if (aliveEntity == null || aliveEntity2 == null)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_NotHeroEntity);
			return false;
		}
		if (aliveEntity.data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_SkillInput, "_JointStrike");
			return false;
		}
		if (aliveEntity2.data.aliveProperty.LocalHp <= 0f || !aliveEntity2.isAlive)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_HeroEntityDead);
			return false;
		}
		if (aliveEntity2.state.IsSwimming() && !aliveEntity2.state.IsMountSwimming())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_IsSwimming);
			return false;
		}
		if (CameraManager.haveCameraEffectCount)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_HasCameraEffectCount);
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>().CheckIsInSwitchHero())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_IsInSwitch);
			return false;
		}
		if (AzurWorld.HomeDormMgr.IsInDorm)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_InPetCatchInIsDorm);
			return false;
		}
		if (AzurWorld.UIBattleDataMgr.GetPetPuzzleDoing() && !AzurWorld.UIBattleDataMgr.CheckPetPuzzleOutMaxCD())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_PetPuzzleDoing);
			return false;
		}
		if (InputManager.GetKeyCache(EInputKeyType.EMainCountermeasures))
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_SkillInput, "_BlockKey");
			return false;
		}
		return true;
	}

	private bool CheckRealTimePetCatchConditions()
	{
		if (!CheckCommonPetCatchConditions())
		{
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsMountTransitioning())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_HasMountData);
			return false;
		}
		return true;
	}

	private void LogSkillInputIgnoreResidue()
	{
		List<string> skillInputIgnoreDebugLines = m_playerEntity.GetEntity<PlayerEntity>().data.GetSkillInputIgnoreDebugLines();
		if (skillInputIgnoreDebugLines.Count > 0)
		{
			MJLog.LogImportant("奇波捕获[拦截]: 输入忽略残留 {0}", string.Join(";", skillInputIgnoreDebugLines), ELogModule.PetCatch);
		}
	}

	private void BlockAndLog(EPetCatchInputInterceptType type, string keySuffix = null)
	{
		AzurWorld.PetCatchManagerMgr.PrintInputInterceptLogInfo(type);
		TrackGateBlock((keySuffix == null) ? type.ToString() : (type.ToString() + keySuffix));
	}

	private void BlockAndLog(string gateKey, string content)
	{
		MJLog.LogImportant(content, ELogModule.PetCatch);
		TrackGateBlock(gateKey);
	}

	private void TrackGateBlock(string gateKey)
	{
		float time = Time.time;
		if (!m_gateBlockFirstTime.TryGetValue(gateKey, out var value) || (m_gateBlockLastTime.TryGetValue(gateKey, out var value2) && time - value2 > 10f))
		{
			value = time;
			m_gateBlockFirstTime.set_Item(gateKey, time);
		}
		m_gateBlockLastTime.set_Item(gateKey, time);
		float num = time - value;
		if (num >= 10f)
		{
			MJLog.LogImportant("奇波捕获[拦截]: 闸门[{0}] 连续拦截 {1:F1}s，疑似状态卡住", gateKey, num, ELogModule.PetCatch);
		}
	}

	private bool CheckSinglePetCatchConditions()
	{
		if (!CheckCommonPetCatchConditions())
		{
			return false;
		}
		if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.playerMouseLock)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_InMouseLock);
			return false;
		}
		if (!(EntityManager.ControllingHeroEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (!aliveEntity.data.moveProperty.OnAnyGround)
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_NotOnAnyGround);
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount() || AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerInMountStatus())
		{
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_HasMountData);
			return false;
		}
		if (!FunctionJumpManager.Instance.Open(40001))
		{
			WorldAdapter.ShowFlyMsg("ui_multimaincity_starlinktip", isWordsKey: true);
			BlockAndLog(EPetCatchInputInterceptType.Input_Catch_Forbid);
			return false;
		}
		return true;
	}

	public new void Update(float deltaTime)
	{
		if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity != null)
		{
			m_playerEntity.GetEntity<PlayerEntity>().data.UpdateCatchCoolDown(deltaTime);
		}
	}
}
