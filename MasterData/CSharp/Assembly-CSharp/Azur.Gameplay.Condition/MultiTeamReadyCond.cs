using System.Collections.Generic;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class MultiTeamReadyCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.MultiDungeonReady;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		if (AirStatus())
		{
			return false;
		}
		if (IsBattle())
		{
			return false;
		}
		if (IsDeath())
		{
			return false;
		}
		if (IsRevive())
		{
			return false;
		}
		if (IsPlayable())
		{
			return false;
		}
		if (IsStory())
		{
			return false;
		}
		if (IsIncubation())
		{
			return false;
		}
		if (IsDecryptPet())
		{
			return false;
		}
		if (IsFishing())
		{
			return false;
		}
		if (IsBlockAccept())
		{
			return false;
		}
		return true;
	}

	protected override void OnClear()
	{
	}

	protected override string OnShowMsg()
	{
		if (AirStatus())
		{
			return GetStr("notice_cannot_goscene2");
		}
		if (IsBattle())
		{
			return GetStr("notice_cannot_goscene3");
		}
		if (IsDeath())
		{
			return GetStr("notice_cannot_goscene3");
		}
		if (IsRevive())
		{
			return GetStr("notice_cannot_goscene3");
		}
		if (IsPlayable())
		{
			return GetStr("notice_cannot_goscene4");
		}
		if (IsIncubation())
		{
			return GetStr("notice_cannot_goscene5");
		}
		if (IsStory())
		{
			return GetStr("notice_cannot_goscene7");
		}
		if (IsDecryptPet())
		{
			return GetStr("notice_cannot_goscene4");
		}
		if (IsFishing())
		{
			return GetStr("notice_cannot_goscene4");
		}
		return string.Empty;
	}

	private string GetStr(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(key);
		if (data == null)
		{
			return string.Empty;
		}
		return data.words.value;
	}

	private bool AirStatus()
	{
		if (EntityManager.ControllingEntity == null)
		{
			return false;
		}
		if (EntityManager.ControllingEntity.entity.data.entityType != EEntityType.Mount && !EntityManager.ControllingEntity.entity.state.IsSwimming() && EntityManager.ControllingEntity.entity is HeroEntity heroEntity && !heroEntity.data.characterControlProperty.IsGrounded())
		{
			return true;
		}
		return false;
	}

	private bool IsBattle()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			return true;
		}
		return false;
	}

	private bool IsDeath()
	{
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.entity is HeroEntity heroEntity && heroEntity.data.aliveState != EEntityAliveState.Alive && heroEntity.data.aliveProperty.hp <= 0f)
		{
			return true;
		}
		return false;
	}

	private bool IsRevive()
	{
		bool flag = true;
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(value.heroEntityId);
			if (aliveEntity?.entity != null && aliveEntity.entity is HeroEntity heroEntity)
			{
				flag = false;
				if (heroEntity.data.aliveState == EEntityAliveState.Alive || heroEntity.data.aliveProperty.hp > 0f)
				{
					return false;
				}
			}
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	private bool IsPlayable()
	{
		bool flag = FunctionJumpManager.Instance.Open(50001);
		FunctionJumpManager.Instance.Close(50001);
		return !flag;
	}

	private bool IsStory()
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return true;
		}
		return false;
	}

	private bool IsIncubation()
	{
		if (EggTakeupProcessor.IsRunning)
		{
			return true;
		}
		return false;
	}

	private bool IsDecryptPet()
	{
		if (EntityManager.ControllingPetEntity != null)
		{
			EntityHandle controllingPetEntity = EntityManager.ControllingPetEntity;
			if (controllingPetEntity != null && controllingPetEntity.GetEntity<PetEntity>()?.data?.petState == 1)
			{
				return true;
			}
		}
		return EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.HaveDecryptPetEntity();
	}

	private bool IsFishing()
	{
		if (AzurWorld.fishingMgr.isFishing)
		{
			return true;
		}
		return false;
	}

	private bool IsBlockAccept()
	{
		return AzurWorld.MultiTeamMgr.IsBlockAcceptInvite();
	}
}
