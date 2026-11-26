using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class DungeonEnterCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonEnter;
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
		if (IsInPetPuzzle())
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
			AzurWorld.UIRestoreMgr.RemoveUIRestoreData("pageDungeonEntrustEntrance");
			AzurWorld.UIRestoreMgr.RemoveUIRestoreData("pageMainEntrust");
			AzurWorld.UIRestoreMgr.RemoveUIRestoreData("pageMainEntrustDetail");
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
		if (IsInPetPuzzle())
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
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity?.data == null || entity.state == null)
		{
			return false;
		}
		if (entity.data.entityType != EEntityType.Mount && !entity.state.IsSwimming() && entity is HeroEntity heroEntity && !heroEntity.data.characterControlProperty.IsGrounded())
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
		if (EntityManager.ControllingEntity?.entity is HeroEntity heroEntity && heroEntity.data.aliveState != EEntityAliveState.Alive && heroEntity.data.aliveProperty.hp <= 0f)
		{
			return true;
		}
		return false;
	}

	private bool IsRevive()
	{
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return false;
		}
		bool flag = true;
		foreach (FormationHero value in dictionary.Values)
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
		return false;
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
			PetEntity entity = EntityManager.ControllingPetEntity.GetEntity<PetEntity>();
			if (entity != null && entity.data?.petState == 1)
			{
				return true;
			}
		}
		return EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.HaveDecryptPetEntity() == true;
	}

	private bool IsInPetPuzzle()
	{
		return PuzzleManager.IsInPetPuzzle();
	}
}
