using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.CostProfiler;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadHeroComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadHeroComponent";

	public async UniTask PreLoad(int _entityID, InjectData.ChampionFormationData championData, AvatarController avatarController, bool isMainHero, Action onStoreOver, CancellationToken? _token = null)
	{
		EntityID = _entityID;
		configID = championData.championId;
		bool flag = championData.playerNetworkState == EPlayerNetworkState.LocalControlled;
		string key = (flag ? "Battle_Hero_Model" : "Battle_OtherHero_Model");
		LoadPriority loadPriority = (flag ? AssetLoadPriority.GetDynamicObjectLoadPriority(key, 0f) : AssetLoadPriority.GetPriority(key));
		if (Priority < loadPriority)
		{
			Priority = loadPriority;
		}
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		if (token.IsCancellationRequested)
		{
			return;
		}
		CostProfiler.BeginModule("Hero", _entityID, configID);
		PreloadEffect(BattleConfigManager.Data.dodgeWitchTimeFxPath, EStreamLoadPriority.PriorityMax);
		PreloadEffect(BattleConfigManager.Data.jointStrikeSkillSlowEffectPath, EStreamLoadPriority.PriorityMax);
		PreloadEffect(BattleConfigManager.Data.jointStrikeSkillCommonEffectPath, EStreamLoadPriority.PriorityMax);
		foreach (TDPetCatchitem allPetCatchitem in TDPetCatchitemTable.GetAllPetCatchitems())
		{
			PreloadMediaPackEffect(allPetCatchitem.catchCardEffectMediaPackName);
			PreloadMediaPackEffect(allPetCatchitem.catchBulletEffectMediaPackName);
			PreloadMediaPackEffect(allPetCatchitem.catchBulletHitEffectMediaPackName);
			PreloadMediaPackEffect(allPetCatchitem.catchBulletEffectBackMediaPackName);
		}
		if (BattleConfigManager.Data.catchBulletId > 0)
		{
			PreloadBullet(BattleConfigManager.Data.catchBulletPath, 1);
		}
		if (BattleConfigManager.Data.catchBackBulletId > 0)
		{
			PreloadBullet(BattleConfigManager.Data.catchBackBulletPath, 1);
		}
		int championId = championData.championId;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(championId);
		TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(championData.serviceID, championId));
		int num = ((!(data2 == null)) ? data2.unitId : 0);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(num);
		if (data2 == null || data3 == null)
		{
			MJLog.LogError("英雄动画/模型配置加载失败 heroId:{0} clothingTpl:{1} unitConfig:{2}", championId, (data2 == null) ? "null" : "ok", (data3 == null) ? "null" : "ok", ELogModule.Entity);
			ThrowPreloadFailed(EClientErrorCode.HeroAnimationLoadFailed, string.Format("英雄动画/模型配置缺失 heroId:{0} clothingTpl:{1} unitConfig:{2}", championId, (data2 == null) ? "null" : "ok", (data3 == null) ? "null" : "ok"), $"Hero preload config missing: {championId}");
		}
		List<string> list = null;
		if (championData.customPreloadStateId > 0)
		{
			TDPreloadStateCustom data4 = TDBaseTable<TDPreloadStateCustomTable, TDPreloadStateCustom, int>.GetData(championData.customPreloadStateId);
			if (data4 != null)
			{
				list = data4.animStates;
			}
		}
		bool flag2 = championData.aiId != 0;
		int key2 = ((!flag2) ? data.leaveBehaviorId : championData.aiId);
		if (!flag2)
		{
			TDBattleBehaviortree data5 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(key2);
			if (data5 != null)
			{
				string text = string.Empty;
				if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_Simulator)
				{
					string[] kiboArenaBehaviorTree = data5.kiboArenaBehaviorTree;
					if (kiboArenaBehaviorTree != null && kiboArenaBehaviorTree.Length > 0)
					{
						text = data5.kiboArenaBehaviorTree[0];
					}
				}
				else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP)
				{
					string[] kiboArenaBehaviorTree = data5.kiboBehaviorTree;
					if (kiboArenaBehaviorTree != null && kiboArenaBehaviorTree.Length > 0)
					{
						text = data5.kiboBehaviorTree[0];
					}
				}
				else if (KiboDuelAPI.kiboDuelType != ClientKiboDuelType.NestCoop_PVE && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.NestCoop_PVP)
				{
					text = data5.behaviorTree[0];
				}
				if (!string.IsNullOrEmpty(text))
				{
					PreloadGraph(text);
				}
			}
		}
		else
		{
			TDWorldAi data6 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(key2);
			if (data6 != null)
			{
				string path = data6.GetPath();
				if (!string.IsNullOrEmpty(path))
				{
					PreloadGraph(path);
				}
			}
		}
		PreloadFsm(data3.fsmconfig[0]);
		PreloadCharacterControlConfig(data3.characterControl[0]);
		PreloadHeroWeapon(championData);
		if (data3.GetSwimEffect() != null)
		{
			foreach (string item in data3.GetSwimEffect())
			{
				PreloadMediaPackEffect(item);
			}
		}
		if (data3.GetPersonalEffect() != null)
		{
			foreach (List<string> item2 in data3.GetPersonalEffect())
			{
				PreloadMediaPackEffect(item2.get_Item(1));
			}
		}
		PreloadMediaPackEffect("pre_player_swiming_run_shuihua");
		PreloadMediaPackEffect("pre_player_swiming_run");
		PreloadMediaPackEffect("pre_player_swimming_walk_01");
		PreloadMediaPackEffect("pre_plant_seeding");
		if (!isMainHero)
		{
			string text2 = data3.model[0];
			if (string.IsNullOrEmpty(text2) || !AzurAssets.CheckLocationValid(text2))
			{
				ThrowPreloadFailed(EClientErrorCode.HeroModelLoadFailed, $"英雄模型路径无效 heroId:{championId} unitId:{num}", "Hero model path invalid: " + text2);
			}
			PreloadModel(text2);
			StateModeTypeMask stateModeTypeMask = StateModeTypeMask.Hero3C | StateModeTypeMask.HeroBeHit;
			string text3 = (AzurAssets.CheckLocationValid(data3.animatorConfig[5]) ? data3.animatorConfig[5] : data3.animatorConfig[1]);
			if (string.IsNullOrEmpty(text3) || !AzurAssets.CheckLocationValid(text3))
			{
				ThrowPreloadFailed(EClientErrorCode.HeroAnimationLoadFailed, $"英雄Animator路径无效 heroId:{championId} unitId:{num}", "Hero animator path invalid: " + text3);
			}
			if (list != null && list.Count > 0)
			{
				StateModeTypeMask modeTypeMask = ((championData.stateModeTypeMask == StateModeTypeMask.None) ? stateModeTypeMask : championData.stateModeTypeMask);
				PriorityData priorityData = new PriorityData(modeTypeMask);
				PreloadAnimatorController(text3, list.ToArray(), priorityData, priorityData);
			}
			else
			{
				PreloadAnimatorController(text3, new PriorityData(stateModeTypeMask));
			}
		}
		else
		{
			string text4 = avatarController?.AvatarData?.GetModelPath(championId);
			if (!string.IsNullOrEmpty(text4))
			{
				PreloadModel(text4);
			}
			else
			{
				int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
				int num3 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
				if (championId == num2)
				{
					string mainHeroEmptyPath = MyPlayerHelper.GetMainHeroEmptyPath(2);
					int heroModelConstId = MyPlayerHelper.GetHeroModelConstId(2);
					PreloadModel(mainHeroEmptyPath, 1, heroModelConstId);
				}
				else if (championId == num3)
				{
					string mainHeroEmptyPath2 = MyPlayerHelper.GetMainHeroEmptyPath(1);
					int heroModelConstId2 = MyPlayerHelper.GetHeroModelConstId(1);
					PreloadModel(mainHeroEmptyPath2, 1, heroModelConstId2);
				}
				else
				{
					MJLog.LogError("主角，但是非男非女？？Game表配置错误或者传入参数有问题", ELogModule.Entity);
				}
			}
			if (avatarController == null || avatarController.controller == null)
			{
				ThrowPreloadFailed(EClientErrorCode.HeroAnimationLoadFailed, $"主角AvatarController为空 heroId:{championId}", $"Hero avatar controller missing: {championId}");
			}
			PreloadAnimatorController(avatarController.controller, new PriorityData(StateModeTypeMask.Hero3C | StateModeTypeMask.HeroBeHit));
		}
		PreloadBakeAnimationConfig(data3.animBakeConfig[0]);
		StateModeTypeMask modeTypeMask2 = StateModeTypeMask.Hero3C | StateModeTypeMask.HeroBeHit;
		string text5 = (AzurAssets.CheckLocationValid(data3.animatorConfig[8]) ? data3.animatorConfig[8] : data3.animatorConfig[4]);
		if (string.IsNullOrEmpty(text5) || !AzurAssets.CheckLocationValid(text5))
		{
			ThrowPreloadFailed(EClientErrorCode.HeroAnimationLoadFailed, $"英雄AnimatorTimeline路径无效 unitId:{num}", "Hero animator timeline path invalid: " + text5);
		}
		await PreloadAnimatorTimeline(text5, token, modeTypeMask2);
		PreloadMediaPackEffect("pre_rideoff_g_diss");
		await Build(() =>
		{
			onStoreOver?.Invoke();
			CostProfiler.EndModule(_entityID);
		}, token);
	}

	protected void PreloadHeroWeapon(InjectData.ChampionFormationData formationData)
	{
		if (formationData.weaponData != null && formationData.weaponData.weaponId > 0)
		{
			TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(formationData.weaponData.weaponId);
		}
	}

	private static void ThrowPreloadFailed(EClientErrorCode code, string message, string exceptionMessage)
	{
		ClientErrorCodeManager.Throw(code, message, _pasue: true);
	}
}
