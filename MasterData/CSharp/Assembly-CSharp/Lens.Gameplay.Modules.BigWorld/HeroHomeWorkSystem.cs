using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroHomeWorkSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle _entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "HeroHomeWorkSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		_entity = entity;
		entity.entity.handler.boardCastEventHandler.Add(OnBoardCast);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract != 0 && _entity != null && _entity.entity != null)
		{
			if (!AzurWorld.HomeMgr.isInHome)
			{
				AzurWorld.HomeMgr.InteractModule.ResetHeroWateringData();
			}
			else if (_entity.entity.state.currentFsmStateType != EFsmStateType.Skill)
			{
				DoWater();
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.SkillEvent && (args as SkillEventTransmitArgs).type == ESkillEventType.InterruptSkill)
		{
			AzurWorld.HomeMgr.InteractModule.ResetHeroWateringData();
		}
	}

	private void OnBoardCast(EBoardCastEventType eType, int playerHomeSkillEffectKeyFrameValue)
	{
		if (eType == EBoardCastEventType.PlayerHomeSkillEffect)
		{
			AzurWorld.HomeMgr.DoHomeWorkEvent(playerHomeSkillEffectKeyFrameValue);
		}
	}

	public void OnReset()
	{
		_entity?.entity?.handler?.boardCastEventHandler?.Remove(OnBoardCast);
		_entity = null;
	}

	private void DoWater()
	{
		int weaponId = int.Parse(WorldAdapter.GetGameTblData("HOME_WEAPON_ID_WATERINGPOT", "0"));
		using WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
		weaponAdditionTransmitArgs.weaponId = weaponId;
		weaponAdditionTransmitArgs.add = true;
		EntityManager.ControllingEntity.entity.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
		SkillUtility.CastSkill(EntityManager.ControllingEntity, GetWaterSkillId());
		if (AzurWorld.HomeMgr.GetHomeBuild(AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract) is HomeCropBuild homeCropBuild)
		{
			homeCropBuild.OnPlantWater(isPet: false);
		}
	}

	private int GetWaterSkillId()
	{
		if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male)
		{
			return int.Parse(WorldAdapter.GetGameTblData("HOME_SKILLID_WATER_HERO", "0"));
		}
		return int.Parse(WorldAdapter.GetGameTblData("HOME_SKILLID_WATER_HEROINE", "0"));
	}
}
