using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class UIBattleDataManager : BasePlay<EUIBattleDataEvent>
{
	public class CatchEnterMsgReceiveData
	{
		public List<CatchPetInfo> petInfo;
	}

	public int battleLimitTime = -1;

	public float battleStartTime = -1f;

	private int _comboCount;

	private float _totalDamange;

	private float _petPuzzleTime;

	private float _petPuzzleCD;

	private float _petPuzzleMaxCD = 6f;

	private float _petPuzzleMaxTime;

	private bool _petPuzzleDoing;

	private int _petPuzzleDoingEntityId;

	private Dictionary<int, EntityHandle> _monsterEntityDict = new Dictionary<int, EntityHandle>();

	private bool _isHeroInCD;

	private Dictionary<ulong, bool> _heroWarningLockDict = new Dictionary<ulong, bool>();

	private List<int> _removeEntityList = new List<int>(10);

	public CatchEnterMsgReceiveData noticeCatchEnterMsgReceiveData;

	protected override void OnCreate()
	{
		base.OnCreate();
		_petPuzzleCD = TDGameExtend.floatVal(TDGameTable.GetData("PUZZLE_CD")) / 10000f;
	}

	private void OnEventSetHeroWarningLock(BaseEventArgs args)
	{
		UnderControlWarningArgs underControlWarningArgs = args as UnderControlWarningArgs;
		if (EntityManager.GetEntity(underControlWarningArgs.entityId)?.entity is AliveEntity aliveEntity)
		{
			SetHeroWarningLock(aliveEntity.data.UUID, underControlWarningArgs.isControled);
			Dispatch(EUIBattleDataEvent.BattleHeroWaringLock, VarList.Get() < aliveEntity.data.UUID);
		}
	}

	private void OnEventRefreshSwitchCD(BaseEventArgs args)
	{
		SwitchHeroCDArgs switchHeroCDArgs = args as SwitchHeroCDArgs;
		_isHeroInCD = !switchHeroCDArgs.canSwitch;
		Dispatch(EUIBattleDataEvent.BattleHeroSwitchCD);
	}

	private void OnPlayerEventCheck(EUIEventType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EUIEventType.UnderControlWarning:
			OnEventSetHeroWarningLock(args);
			break;
		case EUIEventType.SwitchCD:
			OnEventRefreshSwitchCD(args);
			break;
		case EUIEventType.PetCatchNotice:
			OnEventPetCatchNotice(args);
			break;
		}
	}

	private void OnEventPetCatchNotice(BaseEventArgs args)
	{
		if (args is PetCatchNoticeArgs petCatchNoticeArgs && (petCatchNoticeArgs.noticeType == "noticeEnterCatch" || petCatchNoticeArgs.noticeType == "noticeCatchEnterMsgReceive"))
		{
			SetNoticeCatchEnterMsgReceiveData(petCatchNoticeArgs.petInfos);
		}
	}

	public void PlayerUnit(bool isCreate)
	{
		if (isCreate)
		{
			AzurWorld.playerMgr.myPlayerUnit?.Register3CEntityEvent(OnPlayerEventCheck);
		}
		else
		{
			AzurWorld.playerMgr.myPlayerUnit?.Unregister3CEntityEvent(OnPlayerEventCheck);
		}
	}

	public Dictionary<int, EntityHandle> GetMonsterEntityDict()
	{
		return _monsterEntityDict;
	}

	public void AddMonsterEntity(int entityId, bool isAdd, EntityHandle monsterEntity)
	{
		if (!isAdd)
		{
			if (_monsterEntityDict.ContainsKey(entityId))
			{
				_monsterEntityDict.Remove(entityId);
				return;
			}
			_removeEntityList.Clear();
			foreach (KeyValuePair<int, EntityHandle> item in _monsterEntityDict)
			{
				AliveEntity entity = item.Value.GetEntity<AliveEntity>();
				if (entity != null && !entity.isAlive)
				{
					_removeEntityList.Add(item.Key);
				}
			}
			foreach (int removeEntity in _removeEntityList)
			{
				_monsterEntityDict.Remove(removeEntity);
			}
			_removeEntityList.Clear();
		}
		else if (_monsterEntityDict.ContainsKey(entityId))
		{
			_monsterEntityDict.set_Item(entityId, monsterEntity);
		}
		else
		{
			_monsterEntityDict.Add(entityId, monsterEntity);
		}
	}

	public void SetComboEventArgs(ComboEventArgs comboEventArgs)
	{
		if (comboEventArgs == null)
		{
			_comboCount = 0;
			_totalDamange = 0f;
		}
		else
		{
			_comboCount = comboEventArgs.comboCount;
			_totalDamange = comboEventArgs.totalDamange;
		}
	}

	public void SetNoticeCatchEnterMsgReceiveData(List<CatchPetInfo> petInfos)
	{
		if (petInfos == null || petInfos.Count == 0)
		{
			noticeCatchEnterMsgReceiveData = null;
			return;
		}
		if (noticeCatchEnterMsgReceiveData == null)
		{
			noticeCatchEnterMsgReceiveData = new CatchEnterMsgReceiveData();
		}
		if (noticeCatchEnterMsgReceiveData.petInfo == null)
		{
			noticeCatchEnterMsgReceiveData.petInfo = new List<CatchPetInfo>(petInfos.Count);
		}
		else
		{
			noticeCatchEnterMsgReceiveData.petInfo.Clear();
		}
		noticeCatchEnterMsgReceiveData.petInfo.AddRange(petInfos);
	}

	public void ClearNoticeCatchEnterMsgReceiveData()
	{
		if (noticeCatchEnterMsgReceiveData?.petInfo != null)
		{
			noticeCatchEnterMsgReceiveData.petInfo.Clear();
		}
		noticeCatchEnterMsgReceiveData = null;
	}

	public int GetComboCount()
	{
		return _comboCount;
	}

	public float GetComboTotalDamange()
	{
		return _totalDamange;
	}

	public void ResetBattleLimitTime()
	{
		battleLimitTime = -1;
		battleStartTime = -1f;
		_comboCount = 0;
		_totalDamange = 0f;
	}

	public void PetDecryptRoulette(ulong uid)
	{
		PuzzleManager.CastPetDecryptSkill(uid);
	}

	public void OnPetDecryptRouletteWithEntity(EntityHandle pet, bool isSuccess)
	{
		if (pet?.entity?.data != null && pet.entity.data.entityId == _petPuzzleDoingEntityId)
		{
			SetPetPuzzleDoing(isDoing: false);
		}
		RecordPetPuzzleMaxTime();
	}

	public void OnPetDecryptRouletteeWithoutEntity(EntityHandle pet, bool isSuccess)
	{
		if (pet?.entity?.data != null && pet.entity.data.entityId == _petPuzzleDoingEntityId)
		{
			SetPetPuzzleDoing(isDoing: false);
		}
		RecordPetPuzzleMaxTime();
		EntityManager.RemoveEntityWithEntityId(pet.entity.data.entityId);
	}

	public bool CheckPetPuzzleOutMaxCD()
	{
		return TimeManager.globalTime - _petPuzzleMaxTime > _petPuzzleMaxCD;
	}

	public bool CheckPetPuzzleInCD()
	{
		if (TimeManager.globalTime - _petPuzzleTime < _petPuzzleCD)
		{
			return true;
		}
		return false;
	}

	public void RecordPetPuzzleTime()
	{
		_petPuzzleTime = TimeManager.globalTime;
	}

	public void RecordPetPuzzleMaxTime()
	{
		_petPuzzleMaxTime = TimeManager.globalTime;
	}

	public void SetPetPuzzleDoing(bool isDoing)
	{
		_petPuzzleDoing = isDoing;
	}

	public void RecordPetPuzzleDoingEntityId(int entityId)
	{
		_petPuzzleDoingEntityId = entityId;
	}

	public bool GetPetPuzzleDoing()
	{
		return _petPuzzleDoing;
	}

	public bool GetHeroInCD()
	{
		return _isHeroInCD;
	}

	private void SetHeroWarningLock(ulong heroId, bool isLock)
	{
		if (_heroWarningLockDict.ContainsKey(heroId))
		{
			_heroWarningLockDict.set_Item(heroId, isLock);
		}
		else
		{
			_heroWarningLockDict.Add(heroId, isLock);
		}
	}

	public bool GetHeroWarningLock(ulong heroId)
	{
		if (_heroWarningLockDict.ContainsKey(heroId))
		{
			return _heroWarningLockDict.get_Item(heroId);
		}
		return false;
	}

	public void TransmitCommandPetUltraSkill()
	{
		if (AzurWorld.mountMgr.IsRidingAnyMount())
		{
			return;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.IsValid())
		{
			SkillProperty.Skill skillBySlot = heroEntity.data.skillProperty.GetSkillBySlot(5);
			if (skillBySlot != null)
			{
				SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs.slot = 5;
				skillTransmitArgs.skillId = skillBySlot.id;
				skillTransmitArgs.isPetPuzzle = true;
				heroEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
				skillTransmitArgs.Free();
			}
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		ResetBattleLimitTime();
		_petPuzzleTime = 0f;
		_petPuzzleDoing = false;
		_petPuzzleDoingEntityId = 0;
		_petPuzzleMaxTime = 0f;
		ClearNoticeCatchEnterMsgReceiveData();
	}
}
