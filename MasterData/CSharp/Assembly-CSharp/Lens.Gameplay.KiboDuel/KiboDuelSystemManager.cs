using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.KiboDuel;

public class KiboDuelSystemManager : BasePlay<EKiboDuelEvent>
{
	private class PetNameInfo
	{
		public string name;

		public int index;
	}

	public Queue<KiboDuelFormationPetInfo> formationQueue = new Queue<KiboDuelFormationPetInfo>();

	public bool isRapid;

	public ECampType playerCampType = ECampType.Blue;

	public ECampType enemyCampType = ECampType.Red;

	public List<RuntimeKiboduelPetData> playerKiBo = new List<RuntimeKiboduelPetData>();

	public List<RuntimeKiboduelPetData> enemyKiBo = new List<RuntimeKiboduelPetData>();

	public bool isShowStatistics = true;

	public bool isQuit;

	public bool isBirdView;

	private ESummonStatus summonStatus;

	public ESkillStatus skillReleaseStatus;

	public int curSkillSlot;

	private EntityHandle pveFieldEntity;

	private EntityHandle bluePlayer;

	private EntityHandle redPlayer;

	public EntityHandle blueTower;

	public EntityHandle redTower;

	private bool isInSummonFiled;

	private LuaTable _petDuelStore;

	private Dictionary<ulong, string> petGuid2PetNameInfo = new Dictionary<ulong, string>();

	private Dictionary<ulong, string> petGuid2PetEnemyName = new Dictionary<ulong, string>();

	private static readonly string[] nameEnumList = new string[26]
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
		"U", "V", "W", "X", "Y", "Z"
	};

	public ulong summonGuid;

	public EntityHandle nestTowerEntity;

	private List<ulong> swapGuids;

	public bool isWaitingSwapSummon;

	public bool isInSwapSummon;

	public bool isPlayingAnimation { get; set; }

	public bool isDraggingCard { get; set; }

	public bool isDragSummoning { get; set; }

	public bool isInCard { get; set; }

	public bool isNestCoop => IsInNestCoop();

	private LuaTable PetDuelStore
	{
		get
		{
			if (_petDuelStore != null)
			{
				return _petDuelStore;
			}
			_petDuelStore = LuaManager.GetTable("L_PetDuelStore");
			return _petDuelStore;
		}
	}

	public static KiBoDuelStore kiboDuelStore => StoreManager.GetStore<KiBoDuelStore>();

	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}

	public bool IsInNestCoop()
	{
		return false;
	}

	public void StartDuel()
	{
		EntityManager.RemoveOnEntityDyingHandler(OnEvent_EntityDead);
		EntityManager.AddOnEntityDyingHandler(OnEvent_EntityDead);
		ExternalManager.RemoveEvent(EExternalEventType.RobotKiBoSummon, OnRobotKiBoSummon);
		ExternalManager.AddEvent(EExternalEventType.RobotKiBoSummon, OnRobotKiBoSummon);
		RecordManager.RemoveKillEvent(OnKiBoKill);
		RecordManager.AddKillEvent(OnKiBoKill);
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.kiboKillEvent, OnkiboKillEvent);
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.kiboKillEvent, OnkiboKillEvent);
		RecordManager.RemoverefreshStatisticsEvent(OnRefreshStatistics);
		RecordManager.AddrefreshStatisticsEvent(OnRefreshStatistics);
		ExternalManager.RemoveEvent(EExternalEventType.CompleteGuide, OnTargetCompeleted);
		ExternalManager.AddEvent(EExternalEventType.CompleteGuide, OnTargetCompeleted);
		OnRefreshStatistics();
	}

	public void ExitDuel()
	{
		EntityManager.RemoveOnEntityDyingHandler(OnEvent_EntityDead);
		ExternalManager.RemoveEvent(EExternalEventType.RobotKiBoSummon, OnRobotKiBoSummon);
		RecordManager.RemoveKillEvent(OnKiBoKill);
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.kiboKillEvent, OnkiboKillEvent);
		RecordManager.RemoverefreshStatisticsEvent(OnRefreshStatistics);
		ExternalManager.RemoveEvent(EExternalEventType.CompleteGuide, OnTargetCompeleted);
		AzurWorld.KiboArenaSystemMgr.ExitKiboArena();
		StoreManager.GetStore<KiBoDuelStore>().ClearRecordData();
		nestTowerEntity = null;
		isInSwapSummon = false;
		isWaitingSwapSummon = false;
		isRapid = false;
		isQuit = false;
		isBirdView = false;
		isDraggingCard = false;
		playerKiBo?.Clear();
		enemyKiBo?.Clear();
		summonGuid = 0uL;
		isPlayingAnimation = false;
		ChangeSkillStatus(0, ESkillStatus.Normal);
	}

	public void OnEvent_EntityDead(EntityHandle entityhandle)
	{
		if (entityhandle == null || entityhandle.entity == null)
		{
			return;
		}
		Entity entity = entityhandle.GetEntity<Entity>();
		if (entity.data.entityType != EEntityType.KiBo)
		{
			return;
		}
		ECampType campType = entity.data.campType;
		if (campType == enemyCampType)
		{
			for (int i = 0; i < enemyKiBo.Count; i++)
			{
				int entityId = enemyKiBo.get_Item(i).entityId;
				if (entityId == entity.data.entityId)
				{
					enemyKiBo.RemoveAt(i);
					Dispatch(EKiboDuelEvent.RefreshKiboList, VarList.Get() < value: false < entityId < value: false < value: false);
					break;
				}
			}
		}
		else
		{
			if (campType != playerCampType)
			{
				return;
			}
			for (int j = 0; j < playerKiBo.Count; j++)
			{
				int entityId2 = playerKiBo.get_Item(j).entityId;
				if (entityId2 == entity.data.entityId)
				{
					playerKiBo.RemoveAt(j);
					Dispatch(EKiboDuelEvent.RefreshKiboList, VarList.Get() < value: false < entityId2 < value: true < value: false);
					break;
				}
			}
		}
	}

	public void OnKiBoKill(RecordData attackerRecord, RecordData executorRecord)
	{
		if (attackerRecord != null && executorRecord != null && attackerRecord.configId != 0 && executorRecord.configId != 0)
		{
			KiBoKillInfo kiBoKillInfo = new KiBoKillInfo();
			RecordData recordData = attackerRecord;
			RecordData recordData2 = executorRecord;
			if (executorRecord.campType == playerCampType)
			{
				recordData = executorRecord;
				recordData2 = attackerRecord;
			}
			kiBoKillInfo.player = new KiboKillEntityInfo
			{
				petConfigId = recordData.configId,
				guid = recordData.guid,
				notRecord = recordData.notRecord,
				entityType = recordData.entityType
			};
			kiBoKillInfo.enemy = new KiboKillEntityInfo
			{
				petConfigId = recordData2.configId,
				guid = recordData2.guid,
				notRecord = recordData2.notRecord,
				entityType = recordData2.entityType
			};
			if (recordData.dead)
			{
				kiBoKillInfo.isWin = false;
			}
			else
			{
				kiBoKillInfo.isWin = true;
			}
			Dispatch(EKiboDuelEvent.RefreshDuelResult, VarList.Get() < kiBoKillInfo);
		}
	}

	private void OnkiboKillEvent(EKiboDuelStoreEvent e, VarList v)
	{
		KiboDuelKillEvent.Detail detail = v.GetObject(0) as KiboDuelKillEvent.Detail;
		KiboDuelKillEvent.Detail detail2 = v.GetObject(1) as KiboDuelKillEvent.Detail;
		if (detail != null && detail2 != null)
		{
			KiboDuelKillEvent.Detail detail3 = (((ulong)detail.camp == (ulong)playerCampType) ? detail : detail2);
			KiboDuelKillEvent.Detail detail4 = (((ulong)detail.camp != (ulong)playerCampType) ? detail : detail2);
			KiBoKillInfo kiBoKillInfo = new KiBoKillInfo();
			kiBoKillInfo.isWin = (ulong)detail.camp == (ulong)playerCampType;
			if (StoreManager.GetStore<KiboArenaStore>().GetScore(!kiBoKillInfo.isWin) <= 0)
			{
				AzurWorld.KiboDuelArenaMgr.m_lastKillTactic.SetFollowAimTargetEntity(AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(ResolvePetGuid(detail2.uuid)), AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(ResolvePetGuid(detail.uuid)));
				AzurWorld.KiboDuelArenaMgr.ApplyTimeScaleChange();
				AzurWorld.KiboDuelArenaMgr.FocusOn((int)detail2.camp);
			}
			kiBoKillInfo.player = new KiboKillEntityInfo
			{
				petConfigId = (int)detail3.confId,
				guid = (long)ResolvePetGuid(detail3.uuid),
				notRecord = false,
				entityType = SwitchFightObjType2EEntityType(detail3.foType)
			};
			kiBoKillInfo.enemy = new KiboKillEntityInfo
			{
				petConfigId = (int)detail4.confId,
				guid = (long)ResolvePetGuid(detail4.uuid),
				notRecord = false,
				entityType = SwitchFightObjType2EEntityType(detail4.foType)
			};
			Dispatch(EKiboDuelEvent.RefreshDuelResult, VarList.Get() < kiBoKillInfo);
		}
	}

	private ulong ResolvePetGuid(ulong uuid)
	{
		if (uuid == 0L)
		{
			return 0uL;
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUID(uuid)?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.source_pet_guid != 0L)
		{
			return aliveEntity.data.source_pet_guid;
		}
		return uuid;
	}

	private EEntityType SwitchFightObjType2EEntityType(uint type)
	{
		if (type == 20)
		{
			return EEntityType.KiBo;
		}
		return EEntityType.None;
	}

	public void OnRobotKiBoSummon(BaseEventArgs args)
	{
		if (!(args is CommonTwoIntEventArgs { int1Arg: var int1Arg, int2Arg: var int2Arg }))
		{
			return;
		}
		enemyKiBo.Clear();
		foreach (EntityHandle kiBo in EntityManager.GetKiBoList(EEntityType.KiBo))
		{
			if (kiBo.entity.data.campType == enemyCampType)
			{
				enemyKiBo.Add(new RuntimeKiboduelPetData
				{
					petConfigId = kiBo.GetEntity<Entity>().data.configId,
					entityId = kiBo.GetEntity<Entity>().data.entityId
				});
			}
		}
		Dispatch(EKiboDuelEvent.KiBoSummoned, VarList.Get() < 0uL < int2Arg < value: false);
		Dispatch(EKiboDuelEvent.RefreshKiboList, VarList.Get() < value: true < int1Arg < value: false < value: false);
	}

	public void OnRefreshStatistics()
	{
		Dispatch(EKiboDuelEvent.RefreshStatistics);
	}

	private void OnTargetCompeleted(BaseEventArgs data)
	{
		CommonIntEventArgs e = data as CommonIntEventArgs;
		Dispatch(EKiboDuelEvent.TaskCompeleted, VarList.Get() < e.intArg);
	}

	public void HandleKiBoSummoned(int petConfigId, ulong guid, bool isPlayer, ulong sourcePetGuid = 0uL)
	{
		Dispatch(EKiboDuelEvent.KiBoSummoned, VarList.Get() < guid < petConfigId < isPlayer < sourcePetGuid);
	}

	public void PlayerSummonKiBo(KiboDuelFormationPetInfo petInfo)
	{
		if (petInfo == null)
		{
			return;
		}
		ulong id = petInfo.id;
		int petId;
		if (petInfo.is_trial)
		{
			petId = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)id).trialPet;
		}
		else
		{
			petId = StoreManager.GetStore<PetStore>().GetPet(id).configId;
		}
		UniTask.Void(async () =>
		{
			await UniTask.DelayFrame(2);
			KiBoDuelData duelData = KiBoDuelLuaWrapper.GetDuelData();
			if (duelData != null)
			{
				foreach (KeyValuePair<ulong, int> item in duelData.guid2EntityIdDict)
				{
					ulong key = item.Key;
					int value = item.Value;
					if (key == petInfo.guid)
					{
						for (int num = playerKiBo.Count - 1; num >= 0; num--)
						{
							if (playerKiBo.get_Item(num).guid == key)
							{
								playerKiBo.RemoveAt(num);
								break;
							}
						}
						playerKiBo.Add(new RuntimeKiboduelPetData
						{
							guid = petInfo.guid,
							petConfigId = petId,
							entityId = value
						});
						Dispatch(EKiboDuelEvent.RefreshKiboList, VarList.Get() < value: true < value < value: true);
						HandleKiBoSummoned(petId, petInfo.guid, isPlayer: true, petInfo.id);
					}
				}
			}
		});
	}

	public void HandSwitchSkillInfo(KiBoDuelInfoType infoType)
	{
		if (summonStatus == ESummonStatus.InSummon)
		{
			Dispatch(EKiboDuelEvent.SkillInfoSwicth, VarList.Get() < (int)infoType);
		}
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			Dispatch(EKiboDuelEvent.SkillInfoSwicth, VarList.Get() < (int)infoType);
		}
	}

	public void SetIsPlayAnimation(bool isPlay)
	{
		isPlayingAnimation = isPlay;
	}

	public bool GetIsPlayAnimation()
	{
		return isPlayingAnimation;
	}

	public void HandleKiBoSummonStart(int index, bool isDrag = false)
	{
		if ((!isNestCoop || summonStatus != ESummonStatus.WaitCallBack) && skillReleaseStatus != ESkillStatus.WaitConfirm && KiBoDuelLuaWrapper.CanSummon() && (formationQueue.Count != 0 || isNestCoop) && !isPlayingAnimation)
		{
			Dispatch(EKiboDuelEvent.KiBoSummonStart, VarList.Get() < index < isDrag);
		}
	}

	public void HandleKiBoSummonConfirm(bool isMobile = false, bool isDrag = false)
	{
		if ((CameraManager.showCursor && !isBirdView && !isMobile && !isDrag) || summonStatus != ESummonStatus.InSummon)
		{
			return;
		}
		if (!KiBoDuelLuaWrapper.IsSummonPosValid())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_06"));
			if (isDrag)
			{
				HandleKiBoSummonCancel();
			}
		}
		else if (!isPlayingAnimation)
		{
			if (isNestCoop)
			{
				SetSummonStatus(ESummonStatus.WaitCallBack);
			}
			KiBoDuelLuaWrapper.KiBoSummonConfirm();
			if (!isNestCoop)
			{
				SetSummonStatus(ESummonStatus.Normal);
				Dispatch(EKiboDuelEvent.KiBoSummonConfirm);
			}
		}
	}

	public void HandleKiBoSummonCancel(bool isForce = false)
	{
		if (summonStatus == ESummonStatus.InSummon || isForce)
		{
			SetSummonGuid(0uL);
			KiBoDuelLuaWrapper.KiBoSummonCancel();
			SetSummonStatus(ESummonStatus.Normal);
			Dispatch(EKiboDuelEvent.KiBoSummonCancel);
		}
	}

	public ESummonStatus GetSummonStatus()
	{
		return summonStatus;
	}

	public void SetSummonStatus(ESummonStatus status, bool isDrag = false)
	{
		bool flag = status != summonStatus;
		summonStatus = status;
		isDragSummoning = isDrag;
		if (flag)
		{
			Dispatch(EKiboDuelEvent.SummonStatusChange);
		}
	}

	public bool IsInSummon()
	{
		if (summonStatus != ESummonStatus.InSummon)
		{
			return summonStatus == ESummonStatus.WaitCallBack;
		}
		return true;
	}

	public List<KiboDuelFormationPetInfo> GetCurPetDuelFormationPetGuids()
	{
		LuaTable luaTable = PetDuelStore.DoFunc<LuaTable>("getCurPetDuelFormationPetGuids");
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		luaTable.ForEach((object k, object v) =>
		{
			if (v is LuaTable luaTable2)
			{
				KiboDuelFormationPetInfo i = new KiboDuelFormationPetInfo();
				luaTable2.ForEach((string key, object value) =>
				{
					if (value != null)
					{
						switch (key)
						{
						case "guid":
							i.guid = Convert.ToUInt64(value);
							break;
						case "id":
							i.id = Convert.ToUInt64(value);
							break;
						case "is_trial":
							i.is_trial = (bool)value;
							break;
						}
					}
				});
				list.Add(i);
			}
		});
		return list;
	}

	public List<KiboDuelFormationPetInfo> GetKiboDuelFormationInfo()
	{
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		List<KiboDuelFormationPetInfo> list2 = null;
		int num = PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
		if (IsTrialDuel(num))
		{
			list2 = new List<KiboDuelFormationPetInfo>();
			foreach (int kibo in TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(num).kiboList)
			{
				list2.Add(new KiboDuelFormationPetInfo
				{
					petConfigId = kibo,
					id = (ulong)kibo,
					is_trial = true
				});
			}
		}
		if (list2 == null)
		{
			list2 = GetCurPetDuelFormationPetGuids();
		}
		for (int i = 0; i < list2.Count; i++)
		{
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = list2.get_Item(i);
			if (kiboDuelFormationPetInfo.id == 0)
			{
				continue;
			}
			ulong guid = PetDuelStore.DoFunc<ulong, ulong>("getTrialPetGuid", kiboDuelFormationPetInfo.id);
			int petConfigId = 0;
			if (kiboDuelFormationPetInfo.is_trial)
			{
				petConfigId = (int)kiboDuelFormationPetInfo.id;
			}
			else
			{
				Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(kiboDuelFormationPetInfo.id);
				if (pet != null)
				{
					petConfigId = pet.configId;
				}
			}
			list.Add(new KiboDuelFormationPetInfo
			{
				petConfigId = petConfigId,
				slotId = i,
				is_trial = kiboDuelFormationPetInfo.is_trial,
				id = kiboDuelFormationPetInfo.id,
				guid = guid
			});
		}
		return list;
	}

	public Queue<KiboDuelFormationPetInfo> GetFormationGuid()
	{
		List<KiboDuelFormationPetInfo> kiboDuelFormationInfo = GetKiboDuelFormationInfo();
		formationQueue.Clear();
		Shuffle(kiboDuelFormationInfo);
		List<KiboDuelFormationPetInfo> list = DealHandList(kiboDuelFormationInfo);
		foreach (KiboDuelFormationPetInfo item in list)
		{
			formationQueue.Enqueue(item);
		}
		InitKiboDuelPetName(list);
		return formationQueue;
	}

	public static void Shuffle<T>(IList<T> list)
	{
		for (int num = list.Count - 1; num > 0; num--)
		{
			int num2 = UnityEngine.Random.Range(0, num + 1);
			int index = num;
			int index2 = num2;
			T val = list.get_Item(num2);
			T val2 = list.get_Item(num);
			T val3;
			list.set_Item(index, val3 = val);
			list.set_Item(index2, val3 = val2);
		}
	}

	public bool IsTrialDuel(int id)
	{
		foreach (KeyValuePair<int, TDTrainTask> item in TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance())
		{
			TDTrainTask value = item.Value;
			if (value.groupType == 3 && value.dungeonId == id)
			{
				return true;
			}
		}
		return false;
	}

	private List<KiboDuelFormationPetInfo> DealHandList(List<KiboDuelFormationPetInfo> data)
	{
		List<int> handList = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(PetDuelStore.DoFunc<int>("getCurChallengeLevelId")).handList;
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		for (int i = 0; i < handList.Count; i++)
		{
			for (int j = 0; j < data.Count; j++)
			{
				KiboDuelFormationPetInfo kiboDuelFormationPetInfo = data.get_Item(j);
				int num = 0;
				if (kiboDuelFormationPetInfo.is_trial)
				{
					num = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)kiboDuelFormationPetInfo.id).trialPet;
				}
				else
				{
					Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(kiboDuelFormationPetInfo.guid);
					if (pet != null)
					{
						num = pet.configId;
					}
				}
				if (num == handList.get_Item(i))
				{
					list.Add(kiboDuelFormationPetInfo);
					data.RemoveAt(j);
					break;
				}
			}
		}
		list.AddRange(data);
		return list;
	}

	public int GetSlotIdByGuid(ulong guid)
	{
		List<KiboDuelFormationPetInfo> curPetDuelFormationPetGuids = GetCurPetDuelFormationPetGuids();
		for (int i = 0; i < curPetDuelFormationPetGuids.Count; i++)
		{
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = curPetDuelFormationPetGuids.get_Item(i);
			if (kiboDuelFormationPetInfo.is_trial && PetDuelStore.DoFunc<ulong, ulong>("getTrialPetGuid", kiboDuelFormationPetInfo.id) == guid)
			{
				return i;
			}
			if (kiboDuelFormationPetInfo.id == guid)
			{
				return i;
			}
		}
		Debug.LogError("不该走到这里");
		return -1;
	}

	public List<KiboDuelFormationPetInfo> GetPetGuids()
	{
		if (AzurWorld.KiboArenaSystemMgr != null && AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
			int num = 0;
			{
				foreach (KeyValuePair<ulong, ArenaKiboInfo> item in AzurWorld.KiboArenaSystemMgr.allFormationKiboInfo)
				{
					list.Add(new KiboDuelFormationPetInfo
					{
						slotId = num,
						guid = item.Value.guid,
						id = item.Value.guid,
						petConfigId = item.Value.formationInfo.petConfigId,
						is_trial = false
					});
					num++;
				}
				return list;
			}
		}
		List<KiboDuelFormationPetInfo> list2 = new List<KiboDuelFormationPetInfo>();
		List<KiboDuelFormationPetInfo> curPetDuelFormationPetGuids = GetCurPetDuelFormationPetGuids();
		int num2 = 0;
		foreach (KiboDuelFormationPetInfo item2 in curPetDuelFormationPetGuids)
		{
			if (item2.id != 0)
			{
				ulong guid = PetDuelStore.DoFunc<ulong, ulong>("getTrialPetGuid", item2.id);
				list2.Add(new KiboDuelFormationPetInfo
				{
					slotId = num2,
					guid = guid,
					is_trial = item2.is_trial,
					id = item2.id
				});
			}
			num2++;
		}
		return list2;
	}

	public void UpdateDuelCost(BaseEventArgs arg)
	{
		KiBoVersusCostNoticeArgs kiBoVersusCostNoticeArgs = arg as KiBoVersusCostNoticeArgs;
		Dispatch(EKiboDuelEvent.RefreshKiBoDuelCost, VarList.Get() < kiBoVersusCostNoticeArgs.curCost);
	}

	public void UpdatePetHealingIcon()
	{
		Dispatch(EKiboDuelEvent.RefreshKiBoHealing);
	}

	public void onCreateKiBoPVEFieldEntityEnd(EntityHandle entity)
	{
		pveFieldEntity = entity;
		if (pveFieldEntity != null && pveFieldEntity.entity != null && pveFieldEntity.entity.data != null)
		{
			bluePlayer = pveFieldEntity.GetData<KiBoFieldData>().bluePlayer;
			redPlayer = pveFieldEntity.GetData<KiBoFieldData>().redPlayer;
		}
		RegisterC2lEventHandler(isAdd: true);
		Dispatch(EKiboDuelEvent.KiBoDuelEntityCreated);
	}

	public void SendArenaRestart(Action onRestart = null)
	{
		if (AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignRestart, null, (int code, object obj) =>
			{
				onRestart?.Invoke();
			});
			return;
		}
		if (AzurWorld.KiboDuelArenaMgr.IsEnemyLeave)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_77"));
			return;
		}
		uint value = 0u;
		string arg = string.Empty;
		foreach (KiboDuelPVPPlayerInfo playerInfo in AzurWorld.KiboDuelArenaMgr.playerInfos)
		{
			if (playerInfo.playerId != AzurWorld.playerMgr.myPlayerId)
			{
				value = playerInfo.playerId;
				arg = playerInfo.name;
				break;
			}
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("playerId", value);
		luaTable.Set("title", TDWordsTable.GetValue("ui_kiboDuel_15"));
		luaTable.Set("content", string.Format(TDWordsTable.GetValue("ui_kiboDuel_80"), arg));
		luaTable.Set("showMode", 2);
		UIManager.Open<PageKiboDuelReStartWaiting>(ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		StoreManager.GetStore<KiboArenaStore>().ReqKiboArenaPvpReStart(0);
	}

	public bool CheckValidArenaFormationAndTip()
	{
		if (!ValidateArenaFormation())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_91"));
			return false;
		}
		return true;
	}

	private bool ValidateArenaFormation()
	{
		Lens.Gameplay.KiboArenaSystem.PetDuelGroupInfo kiboArenaDuelFormationData = AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationData();
		if (kiboArenaDuelFormationData == null || kiboArenaDuelFormationData.petGuids == null)
		{
			return false;
		}
		if (!AzurWorld.KiboArenaSystemMgr.isPVE && kiboArenaDuelFormationData.petGuids.Count != 8)
		{
			return false;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		bool flag = TDGameTable.GetData("KIBO_DUEL_PVP_SAME_CARD").intVal == 0;
		for (int i = 0; i < kiboArenaDuelFormationData.petGuids.Count; i++)
		{
			TrialPet trialPet = kiboArenaDuelFormationData.petGuids.get_Item(i);
			if (trialPet.id == 0)
			{
				return false;
			}
			int num2 = 0;
			if (trialPet.isTrial)
			{
				num2 = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)trialPet.id).trialPet;
				if (!hashSet.Add(num2) & flag)
				{
					return false;
				}
			}
			else
			{
				Lens.Gameplay.UI.PetData pet = store.GetPet(trialPet.id);
				if (pet == null)
				{
					return false;
				}
				num2 = pet.configId;
				if (!hashSet.Add(num2) & flag)
				{
					return false;
				}
			}
			if (num2 > 0)
			{
				num += LuaShitManager.L_PetStore.DoFunc<int, int>("getPetOriginalCost", num2);
			}
		}
		int intVal = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_COST_LIMIT").intVal;
		if (num > intVal)
		{
			return false;
		}
		return true;
	}

	public void RestartKiBoDuel()
	{
		playerKiBo.Clear();
		enemyKiBo.Clear();
		isPlayingAnimation = false;
		isDraggingCard = false;
		isQuit = false;
		petGuid2PetNameInfo.Clear();
		petGuid2PetEnemyName.Clear();
		SetSummonStatus(ESummonStatus.Normal);
		Dispatch(EKiboDuelEvent.RestartKiBoDuel);
	}

	public void OnUnloadKiBoDuel()
	{
		RegisterC2lEventHandler();
		pveFieldEntity = null;
		bluePlayer = null;
		redPlayer = null;
		blueTower = null;
		redTower = null;
		petGuid2PetNameInfo.Clear();
		petGuid2PetEnemyName.Clear();
		summonStatus = ESummonStatus.Normal;
	}

	public void RegisterC2lEventHandler(bool isAdd = false)
	{
		if (pveFieldEntity == null || pveFieldEntity.entity == null || pveFieldEntity.entity.data == null)
		{
			return;
		}
		KiBoFieldData data = pveFieldEntity.GetData<KiBoFieldData>();
		if (data.bluePlayer != null)
		{
			data.bluePlayer.GetEntity<PlayerEntity>().handler.RemoveUIEventHandler(CostHandler);
			if (isAdd)
			{
				data.bluePlayer.GetEntity<PlayerEntity>().handler.AddUIEventHandler(CostHandler);
			}
		}
		if (data.blueBaseTower != null)
		{
			data.blueBaseTower.GetEntity<BaseTowerEntity>().handler.hpChangeEvent.Remove(BlueTowerHpHandler);
			if (isAdd)
			{
				data.blueBaseTower.GetEntity<BaseTowerEntity>().handler.hpChangeEvent.Add(BlueTowerHpHandler);
			}
			blueTower = data.blueBaseTower;
		}
		if (data.redBaseTower != null)
		{
			data.redBaseTower.GetEntity<BaseTowerEntity>().handler.hpChangeEvent.Remove(RedTowerHpHandler);
			if (isAdd)
			{
				data.redBaseTower.GetEntity<BaseTowerEntity>().handler.hpChangeEvent.Add(RedTowerHpHandler);
			}
			redTower = data.redBaseTower;
		}
	}

	public void BlueTowerHpHandler(int currentHp)
	{
		Dispatch(EKiboDuelEvent.RefreshTowerHp, VarList.Get() < currentHp < value: true);
	}

	public void RedTowerHpHandler(int currentHp)
	{
		Dispatch(EKiboDuelEvent.RefreshTowerHp, VarList.Get() < currentHp < value: false);
	}

	public void CostHandler(EUIEventType type, BaseEventArgs args)
	{
		if (type == EUIEventType.KiBoVersusCostChange)
		{
			UpdateDuelCost(args);
		}
	}

	public bool CheckIsPetOnBattle(ulong guid)
	{
		if (bluePlayer == null)
		{
			return false;
		}
		KiBoDuelData duelData = KiBoDuelLuaWrapper.GetDuelData();
		if (duelData == null)
		{
			return false;
		}
		foreach (KeyValuePair<ulong, int> item in duelData.guid2EntityIdDict)
		{
			if (item.Key == guid)
			{
				return true;
			}
		}
		return false;
	}

	public void QuitKiBoDuel()
	{
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelSurrender);
		}
		if (pveFieldEntity != null && pveFieldEntity.IsValid())
		{
			pveFieldEntity.GetEntity<KiBoFieldEntity>().DoForceOut();
		}
		_ = Macro.IsKiboRingSimulator;
		isQuit = true;
	}

	public float GetDuelTime()
	{
		if (pveFieldEntity != null && pveFieldEntity.IsValid())
		{
			return pveFieldEntity.GetData<KiBoFieldData>().kiBoPveProperty.battleTimeStamp;
		}
		return 0f;
	}

	public void GetTowerMaxHp(out float blueHp, out float redHp)
	{
		if (blueTower != null && redTower != null && blueTower.GetData<TowerData>() != null && redTower.GetData<TowerData>() != null)
		{
			blueHp = blueTower.GetData<TowerData>().aliveProperty.maxHp;
			redHp = redTower.GetData<TowerData>().aliveProperty.maxHp;
		}
		else
		{
			blueHp = 0f;
			redHp = 0f;
		}
	}

	public EntityHandle GetMyPlayerControllingEntity()
	{
		if (pveFieldEntity != null && pveFieldEntity.IsValid())
		{
			EntityHandle entityHandle = ((KiboDuelDefine.SelfCamp == ECampType.Blue) ? bluePlayer : redPlayer);
			if (entityHandle != null && entityHandle.IsValid())
			{
				return entityHandle.GetData<Lens.Gameplay.Modules.BigWorld.PlayerData>().controllingEntity;
			}
		}
		return null;
	}

	public EntityHandle GetEnemyPlayerControllingEntity()
	{
		if (pveFieldEntity != null && pveFieldEntity.IsValid())
		{
			EntityHandle entityHandle = ((KiboDuelDefine.SelfCamp == ECampType.Red) ? bluePlayer : redPlayer);
			if (entityHandle != null && entityHandle.IsValid())
			{
				return entityHandle.GetData<Lens.Gameplay.Modules.BigWorld.PlayerData>().controllingEntity;
			}
		}
		return null;
	}

	public void RefreshKiBoSummonFieldStatus(bool isIn)
	{
		isInSummonFiled = isIn;
		Dispatch(EKiboDuelEvent.RefreshSummonField);
	}

	public bool GetSummonFieldStatus()
	{
		return isInSummonFiled;
	}

	public void openTestKiBoDuel()
	{
	}

	public void GetCostData(out float costRecoverPer, out float costRecoverState)
	{
		if (bluePlayer != null && bluePlayer.IsValid())
		{
			costRecoverPer = bluePlayer.GetData<Lens.Gameplay.Modules.BigWorld.PlayerData>().kiBoCostRecoverPer;
			costRecoverState = bluePlayer.GetData<Lens.Gameplay.Modules.BigWorld.PlayerData>().kiBoCostRecoverState;
		}
		else
		{
			costRecoverPer = 0f;
			costRecoverState = 0f;
		}
	}

	public void SetRapidState(bool isRapid)
	{
		if (this.isRapid != isRapid)
		{
			this.isRapid = isRapid;
			Dispatch(EKiboDuelEvent.StartRapidState, VarList.Get() < isRapid);
		}
	}

	public bool GetRapidState()
	{
		return isRapid;
	}

	public PetStatisticsTotalData GetPetStatistics(ERecordValueType type, int count, PetStatisticsTotalData refData = null)
	{
		PetStatisticsTotalData petStatisticsTotalData = refData ?? new PetStatisticsTotalData();
		List<RecordData> entityRecordL = kiboDuelStore.GetEntityRecordL(type, count);
		List<PetStatisticsData> list = new List<PetStatisticsData>();
		List<PetStatisticsData> list2 = new List<PetStatisticsData>();
		foreach (RecordData item in entityRecordL)
		{
			if (item.entityType != EEntityType.DefenseTower && item.entityType != EEntityType.BaseTower)
			{
				List<PetStatisticsData> list3 = null;
				if (item.campType == enemyCampType)
				{
					list3 = list;
				}
				else if (item.campType == playerCampType)
				{
					list3 = list2;
				}
				if (list3 != null)
				{
					PetStatisticsData petStatisticsData = new PetStatisticsData();
					petStatisticsData.entityType = item.entityType;
					petStatisticsData.level = item.level;
					petStatisticsData.petConfigId = item.configId;
					petStatisticsData.guid = item.guid;
					petStatisticsData.damgeValue = item.recordDamageValue;
					petStatisticsData.damgeTakenValue = item.recordReceiveDamageValue;
					petStatisticsData.healingValue = item.recordHealValue;
					petStatisticsData.killedPetCount = item.recordKilledPetCount;
					petStatisticsData.desDefTowerCount = item.recordDesDefTowerCount;
					petStatisticsData.desBaseTowerCount = item.recordDesBaseTowerCount;
					list3.Add(petStatisticsData);
				}
			}
		}
		Comparison<PetStatisticsData> comparison = (PetStatisticsData a, PetStatisticsData b) =>
		{
			if (a.damgeValue != b.damgeValue)
			{
				return b.damgeValue.CompareTo(a.damgeValue);
			}
			return (a.damgeTakenValue != b.damgeTakenValue) ? b.damgeTakenValue.CompareTo(a.damgeTakenValue) : b.healingValue.CompareTo(a.healingValue);
		};
		list.Sort(comparison);
		list2.Sort(comparison);
		petStatisticsTotalData.playerData = list2;
		petStatisticsTotalData.enemyData = list;
		return petStatisticsTotalData;
	}

	public void GetMaxValues(List<PetStatisticsData> data, out float maxDamge, out float maxDamgeTaken, out float maxHealing)
	{
		maxDamge = 0f;
		maxDamgeTaken = 0f;
		maxHealing = 0f;
		foreach (PetStatisticsData datum in data)
		{
			maxDamge += datum.damgeValue;
			maxDamgeTaken += datum.damgeTakenValue;
			maxHealing += datum.healingValue;
		}
	}

	public void ChangeSkillStatus(int slot, ESkillStatus status)
	{
		if (summonStatus == ESummonStatus.InSummon || summonStatus == ESummonStatus.WaitCallBack || !KiBoDuelLuaWrapper.CanSkill())
		{
			return;
		}
		if (slot != 0)
		{
			EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
			if (playerMainControl == null)
			{
				return;
			}
			SkillProperty.Skill skillBySlot = playerMainControl.GetData<AliveData>().skillProperty.GetSkillBySlot(slot);
			if (skillBySlot != null)
			{
				CoolDown coolDown = skillBySlot.coolDown;
				if (!coolDown.Ready() || coolDown.currentChargeCount <= 0)
				{
					return;
				}
			}
		}
		skillReleaseStatus = status;
		curSkillSlot = slot;
		Dispatch(EKiboDuelEvent.ChangeSkillStatus, VarList.Get() < slot < status);
		if (status == ESkillStatus.WaitConfirm)
		{
			InputManager.SetInputmap(EInputMapType.KiBoDuelSkill, enableUI: true);
			KiBoDuelLuaWrapper.EnterKiBoVersusCommonSkill(slot);
		}
		else
		{
			InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			KiBoDuelLuaWrapper.OutKiBoVersusCommonSkill();
		}
	}

	public bool IsInReleaseSkill()
	{
		return skillReleaseStatus == ESkillStatus.WaitConfirm;
	}

	public void HandleConfirmSkillRelease()
	{
		if (curSkillSlot == 701)
		{
			KiBoDuelLuaWrapper.DoKiBoVersusCommonSkill1();
		}
		else if (curSkillSlot == 702)
		{
			KiBoDuelLuaWrapper.DoKiBoVersusCommonSkill2();
		}
		ChangeSkillStatus(0, ESkillStatus.Normal);
	}

	public void HandleCancelSkillRelease()
	{
		ChangeSkillStatus(0, ESkillStatus.Normal);
	}

	public bool GetIsShowStatistics()
	{
		return isShowStatistics;
	}

	public void SetIsShowStatistics(bool isShow)
	{
		isShowStatistics = isShow;
	}

	public void SetPlayercampType(uint campType)
	{
		switch (campType)
		{
		case 1u:
			playerCampType = ECampType.Blue;
			enemyCampType = ECampType.Red;
			KiboDuelDefine.SelfCamp = ECampType.Blue;
			KiboDuelDefine.EnemyCamp = ECampType.Red;
			break;
		case 2u:
			playerCampType = ECampType.Red;
			enemyCampType = ECampType.Blue;
			KiboDuelDefine.SelfCamp = ECampType.Red;
			KiboDuelDefine.EnemyCamp = ECampType.Blue;
			break;
		default:
			playerCampType = ECampType.Blue;
			enemyCampType = ECampType.Red;
			KiboDuelDefine.SelfCamp = ECampType.Blue;
			KiboDuelDefine.EnemyCamp = ECampType.Red;
			break;
		}
	}

	public bool IsCurrentTrialDuel()
	{
		int curChallengeLevelId = getCurChallengeLevelId();
		return IsTrialDuel(curChallengeLevelId);
	}

	private int getCurChallengeLevelId()
	{
		return StoreManager.GetStore<KiBoDuelStore>().curChallengeLevelId;
	}

	public string GetTrialPetName(int slotIndex)
	{
		List<int> kiboList = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(PetDuelStore.DoFunc<int>("getCurChallengeLevelId")).kiboList;
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		int num = 0;
		foreach (int item in kiboList)
		{
			ulong guid = PetDuelStore.DoFunc<ulong, ulong>("getTrialPetGuid", (ulong)item);
			list.Add(new KiboDuelFormationPetInfo
			{
				slotId = num,
				guid = guid,
				is_trial = true,
				id = (ulong)item
			});
			num++;
		}
		return GetPetName(list).get_Item(slotIndex);
	}

	public string GetPetNameBySlot(int slotIndex)
	{
		int id = PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
		if (IsTrialDuel(id))
		{
			return GetTrialPetName(slotIndex);
		}
		List<KiboDuelFormationPetInfo> curPetDuelFormationPetGuids = GetCurPetDuelFormationPetGuids();
		return GetPetName(curPetDuelFormationPetGuids).get_Item(slotIndex);
	}

	public void OnSwitchBirdView()
	{
		KiBoDuelLuaWrapper.SwitchBirdView();
	}

	public void SetBirdView(bool flag)
	{
		isBirdView = flag;
	}

	public void SetCameraInitial()
	{
		CameraManager.BirdViewRotateNewEaseToInitial();
	}

	public void SetCameraBest()
	{
		CameraManager.BirdViewRotateNewEaseToBest();
	}

	public bool GetBirdView()
	{
		return isBirdView;
	}

	public void OnResume()
	{
		if (isBirdView)
		{
			KiBoDuelLuaWrapper.ResumeKiboDuel(flag: true);
		}
	}

	public void OnPause()
	{
		if (isBirdView)
		{
			KiBoDuelLuaWrapper.ResumeKiboDuel(flag: false);
		}
	}

	public List<string> GetPetName(List<KiboDuelFormationPetInfo> data)
	{
		Dictionary<int, List<PetNameInfo>> petInfo = new Dictionary<int, List<PetNameInfo>>();
		List<string> list = new List<string>();
		for (int i = 0; i < data.Count; i++)
		{
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = data.get_Item(i);
			if (kiboDuelFormationPetInfo.id == 0)
			{
				list.Add(string.Empty);
				continue;
			}
			if (kiboDuelFormationPetInfo.is_trial)
			{
				int trialPet = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)kiboDuelFormationPetInfo.id).trialPet;
				string value = TDBaseTable<TDPetTable, TDPet, int>.GetData(trialPet).name.value;
				int num = CheckRepeat(trialPet, value);
				if (num > 0)
				{
					if (num == 1)
					{
						list.set_Item(petInfo.get_Item(trialPet).get_Item(0).index, value + nameEnumList[0]);
					}
					string item = value + nameEnumList[num];
					if (!petInfo.ContainsKey(trialPet))
					{
						petInfo.set_Item(trialPet, new List<PetNameInfo>());
					}
					petInfo.get_Item(trialPet).Add(new PetNameInfo
					{
						name = value,
						index = i
					});
					list.Add(item);
				}
				else
				{
					petInfo.set_Item(trialPet, new List<PetNameInfo>());
					petInfo.get_Item(trialPet).Add(new PetNameInfo
					{
						name = value,
						index = i
					});
					list.Add(value);
				}
				continue;
			}
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(kiboDuelFormationPetInfo.id);
			if (pet == null)
			{
				list.Add(string.Empty);
				continue;
			}
			int configId = pet.configId;
			string value2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).name.value;
			int num2 = CheckRepeat(configId, value2);
			if (num2 > 0)
			{
				if (num2 == 1)
				{
					list.set_Item(petInfo.get_Item(configId).get_Item(0).index, value2 + nameEnumList[0]);
				}
				string item2 = value2 + nameEnumList[num2];
				if (!petInfo.ContainsKey(configId))
				{
					petInfo.set_Item(configId, new List<PetNameInfo>());
				}
				petInfo.get_Item(configId).Add(new PetNameInfo
				{
					name = value2,
					index = i
				});
				list.Add(item2);
			}
			else
			{
				petInfo.set_Item(configId, new List<PetNameInfo>());
				petInfo.get_Item(configId).Add(new PetNameInfo
				{
					name = value2,
					index = i
				});
				list.Add(value2);
			}
		}
		return list;
		int CheckRepeat(int cfgId, string name)
		{
			int num3 = 0;
			if (petInfo.ContainsKey(cfgId))
			{
				foreach (PetNameInfo item3 in petInfo.get_Item(cfgId))
				{
					if (item3.name == name)
					{
						num3++;
					}
				}
			}
			return num3;
		}
	}

	public void InitKiboDuelPetName(List<KiboDuelFormationPetInfo> data)
	{
		BuildPetNameDict(petGuid2PetNameInfo, data);
	}

	public void InitEnemyKiboDuelPetName(List<KiboDuelFormationPetInfo> data)
	{
		BuildPetNameDict(petGuid2PetEnemyName, data);
	}

	public void BuildPetNameDict(Dictionary<ulong, string> targetDict, List<KiboDuelFormationPetInfo> data)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		targetDict.Clear();
		foreach (KiboDuelFormationPetInfo datum in data)
		{
			ulong guid = datum.guid;
			string text = null;
			Lens.Gameplay.UI.PetData pet = store.GetPet(guid);
			if (pet != null)
			{
				TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(datum.petConfigId);
				text = pet.petName;
				int isSpecial = (int)pet.IsSpecialPet();
				if (string.IsNullOrEmpty(text))
				{
					text = data2.GetName(isSpecial);
				}
				if (pet.colorMatId != 0 && text == data2.GetName(isSpecial))
				{
					string text2 = data2.GetPetNameColorful()?.ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						text = text2;
					}
				}
			}
			else
			{
				text = TDBaseTable<TDPetTable, TDPet, int>.GetData(datum.petConfigId).GetName();
			}
			targetDict.set_Item(guid, text);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KiboDuelFormationPetInfo datum2 in data)
		{
			string petNameCountKey = GetPetNameCountKey(datum2.petConfigId, targetDict.get_Item(datum2.guid));
			dictionary.TryGetValue(petNameCountKey, out var value);
			dictionary.set_Item(petNameCountKey, value + 1);
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KiboDuelFormationPetInfo datum3 in data)
		{
			string text3 = targetDict.get_Item(datum3.guid);
			if (dictionary.get_Item(GetPetNameCountKey(datum3.petConfigId, text3)) <= 1)
			{
				hashSet.Add(text3);
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (KiboDuelFormationPetInfo datum4 in data)
		{
			ulong guid2 = datum4.guid;
			string text4 = targetDict.get_Item(guid2);
			string petNameCountKey2 = GetPetNameCountKey(datum4.petConfigId, text4);
			if (dictionary.get_Item(petNameCountKey2) <= 1)
			{
				continue;
			}
			if (!dictionary2.ContainsKey(petNameCountKey2))
			{
				dictionary2.set_Item(petNameCountKey2, 0);
			}
			string text5;
			do
			{
				int num = dictionary2.get_Item(petNameCountKey2);
				if (num >= nameEnumList.Length)
				{
					text5 = text4;
					break;
				}
				text5 = text4 + nameEnumList[num];
				dictionary2.get_Item(petNameCountKey2)++;
			}
			while (hashSet.Contains(text5));
			hashSet.Add(text5);
			targetDict.set_Item(guid2, text5);
		}
	}

	private static string GetPetNameCountKey(int petConfigId, string petName)
	{
		return $"{petConfigId}_{petName}";
	}

	public string GetPetNameByGuid(ulong guid, bool isPlayer = true)
	{
		if (petGuid2PetNameInfo.TryGetValue(guid, out var value))
		{
			return value;
		}
		if (petGuid2PetEnemyName.TryGetValue(guid, out var value2))
		{
			return value2;
		}
		return string.Empty;
	}

	public List<int> GetNestNpcCards(int npcId, int level)
	{
		TDKiboDuelNpc data = TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetData(npcId);
		if (data == null)
		{
			return new List<int>();
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		switch (level)
		{
		case 1:
			dictionary = data.lv1enemy;
			break;
		case 2:
			dictionary = data.lv2enemy;
			break;
		case 3:
			dictionary = data.lv3enemy;
			break;
		default:
			Debug.LogError($"[奇波对战系统] KiboDuelSystemManager GetNestNpcCards level error npcId:{npcId} level:{level}");
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public bool IsSoloNest()
	{
		return StoreManager.GetStore<KiBoDuelStore>().npcNestPetDict.Count > 0;
	}

	public void OpenSocialQuickRoulette()
	{
		if (isNestCoop)
		{
			if (summonStatus == ESummonStatus.Normal && skillReleaseStatus != ESkillStatus.WaitConfirm && !isDraggingCard)
			{
				UIManager.Open<PageSocialQuickRoulette>();
			}
		}
		else if (AzurWorld.KiboArenaSystemMgr.isInArena && !AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			UIManager.Open<PageSocialQuickRoulette>();
		}
	}

	public int GetHeroIdByPlayerId(ulong playerId)
	{
		MultiNestExternalData multiTeamExternalData = AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>();
		if (multiTeamExternalData != null)
		{
			NestCoopPetDuelData data = new NestCoopPetDuelData();
			if (multiTeamExternalData.TryGetPetDuelData(playerId, ref data))
			{
				return data.HeroId;
			}
		}
		return 0;
	}

	public List<uint> GetAllNestNpcId()
	{
		return StoreManager.GetStore<NestCoopStore>().GetNpcList();
	}

	public IReadOnlyDictionary<ulong, CNestCoopNpcInfo> GetAllNestNpcInfo()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetAllNestNpcInfo();
	}

	public int GetNestNpcPos(uint npcId)
	{
		StoreManager.GetStore<NestCoopStore>().TryGetPosByNpcId(npcId, out var info);
		return info;
	}

	public void GetNestNpcInfoByPos(int pos, out int npcId, out ulong npcGuid)
	{
		foreach (KeyValuePair<ulong, CNestCoopNpcInfo> item in GetAllNestNpcInfo())
		{
			uint npc_id = item.Value.npc_id;
			ulong npc_guid = item.Value.npc_guid;
			if (GetNestNpcPos(npc_id) + 1 == pos)
			{
				npcId = (int)npc_id;
				npcGuid = npc_guid;
				return;
			}
		}
		npcId = 0;
		npcGuid = 0uL;
	}

	public int GetNestNpcIdByGuid(ulong guid)
	{
		foreach (KeyValuePair<ulong, CNestCoopNpcInfo> item in GetAllNestNpcInfo())
		{
			uint npc_id = item.Value.npc_id;
			ulong npc_guid = item.Value.npc_guid;
			if (guid == npc_guid)
			{
				return (int)npc_id;
			}
		}
		return 0;
	}

	public int GetNestLevelId()
	{
		if (isNestCoop)
		{
			return StoreManager.GetStore<MultiTeamStore>().GetCurrentLevelId();
		}
		return 0;
	}

	public int GetNestSiteId()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetNestSiteId();
	}

	public int GetNestCost()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetSelfPlayerNestCost().costValue;
	}

	public List<int> GetPetEntityIdByPlayerId(ulong guid)
	{
		AzurWorld.NestCoopKiboDuelMgr.GetAllPlayerPetDict().TryGetValue(guid, out var value);
		return value;
	}

	public List<int> GetPetEntityIdByNpcId(ulong guid)
	{
		AzurWorld.NestCoopKiboDuelMgr.GetAllNpcPetDict().TryGetValue(guid, out var value);
		return value;
	}

	public List<KiboDuelFormationPetInfo> GetNestHandCards()
	{
		if (!isNestCoop)
		{
			MJLog.LogError("非巢穴模式去获取了奇波手牌", ELogModule.NestCoop);
			return null;
		}
		bool flag = IsTrialNest(GetNestLevelId());
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		List<ulong> selfPlayerNestCards = StoreManager.GetStore<KiBoDuelStore>().GetSelfPlayerNestCards();
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		for (int i = 0; i < 5 && i < selfPlayerNestCards.Count; i++)
		{
			ulong num = selfPlayerNestCards.get_Item(i);
			ulong id = num;
			Lens.Gameplay.UI.PetData nestPet = store.GetNestPet(num);
			if (flag)
			{
				id = (ulong)nestPet.configId;
			}
			list.Add(new KiboDuelFormationPetInfo
			{
				petConfigId = nestPet.configId,
				slotId = i,
				id = id,
				guid = num,
				is_trial = flag
			});
		}
		if (list.Count < 5)
		{
			MJLog.LogError("巢穴手牌数量小于5", ELogModule.NestCoop);
		}
		return list;
	}

	public Lens.Gameplay.UI.PetData GetNestPet(ulong guid)
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetNestPet(guid);
	}

	public bool IsTrialNest(int levelId)
	{
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(levelId);
		if (data == null)
		{
			return false;
		}
		return data.levelType == 2;
	}

	public void SetSummonGuid(ulong guid)
	{
		summonGuid = guid;
	}

	public void OnNestKiBoSummoned(EWorldEvent e, VarList varList)
	{
		bool flag = varList.GetBool(0);
		ulong num = varList.GetUlong(1);
		if ((num != summonGuid) & flag)
		{
			return;
		}
		summonGuid = 0uL;
		if (flag)
		{
			if (isWaitingSwapSummon)
			{
				isWaitingSwapSummon = false;
				Dispatch(EKiboDuelEvent.ConfirmSwapSummon, VarList.Get() < num);
			}
			SetSummonStatus(ESummonStatus.Normal);
			Dispatch(EKiboDuelEvent.KiBoSummonConfirm);
		}
		else
		{
			if (isWaitingSwapSummon)
			{
				isWaitingSwapSummon = false;
				HandleSwapSummonCancel();
			}
			SetSummonStatus(ESummonStatus.Normal);
			HandleKiBoSummonCancel(isForce: true);
		}
		isInSwapSummon = false;
		InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
	}

	public void OnNestCostChanged(EKiboDuelStoreEvent e, VarList varList)
	{
		Dispatch(EKiboDuelEvent.RefreshKiBoDuelCost, VarList.Get() < (float)varList.GetInt(0));
	}

	public void OnNestTowerCreate(ENestCoopEvent e, VarList varList)
	{
		EntityHandle entity = EntityManager.GetEntity(varList.GetInt(0));
		SetNestTower(entity);
	}

	protected void SetNestTower(EntityHandle e)
	{
		if (nestTowerEntity == null || !nestTowerEntity.IsValid())
		{
			nestTowerEntity = e;
			nestTowerEntity.GetEntity<BaseTowerEntity>().handler.hpChangeEvent.Add(OnNestTowerHpChanged);
			if (nestTowerEntity.entity.data is AliveData aliveData)
			{
				OnNestTowerHpChanged(Mathf.FloorToInt(aliveData.aliveProperty.hp));
			}
		}
	}

	public void OnNestTowerHpChanged(int curHp)
	{
		Dispatch(EKiboDuelEvent.RefreshNestTowerHp, VarList.Get() < curHp);
	}

	public void OnNestPlayerStateChanged(ENestCoopEvent e, VarList varList)
	{
		int num = varList.GetInt(0);
		NestCoopPlayerState nestCoopPlayerState = (NestCoopPlayerState)varList.GetObject(1);
		if (num != AzurWorld.playerMgr.myPlayerId && nestCoopPlayerState == NestCoopPlayerState.NcpsQuit)
		{
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPlayerId(EMultiTeamType.MultiNest, (ulong)num, out var data);
			if (data != null)
			{
				string playerName = data.PlayerName;
				WorldAdapter.ShowFlyMsg(string.Format(TDWordsTable.GetValue("notice_nestcoop_combat_member_quit"), playerName));
			}
		}
	}

	public float GetNestTowerMaxHp()
	{
		if (nestTowerEntity == null || nestTowerEntity.entity == null)
		{
			return 0f;
		}
		return nestTowerEntity.GetData<TowerData>().aliveProperty.maxHp;
	}

	public void StartSwapSummon(Dictionary<ulong, int> guid2EntityIDDict)
	{
		swapGuids = new List<ulong>(guid2EntityIDDict.Keys);
		InputManager.SetInputmap(EInputMapType.NestSwapSummon, enableUI: true);
		isInSwapSummon = true;
		Dispatch(EKiboDuelEvent.StartSwapSummon, VarList.Get() < swapGuids < guid2EntityIDDict);
	}

	public void HandleSwapSummonCancel()
	{
		if (!isWaitingSwapSummon)
		{
			swapGuids.Clear();
			isInSwapSummon = false;
			InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			Dispatch(EKiboDuelEvent.CancelSwapSummon);
			HandleKiBoSummonCancel(isForce: true);
		}
	}

	public void HandleSwapSummonConfirmByIndex(int index)
	{
		if (!isWaitingSwapSummon && swapGuids.Count != 0)
		{
			ulong guid = swapGuids.get_Item(index - 1);
			HandleSwapSummonConfirm(guid);
		}
	}

	public void HandleSwapSummonConfirm(ulong guid)
	{
		if (!isWaitingSwapSummon)
		{
			Dispatch(EKiboDuelEvent.ClickConfirmSwapSummon, VarList.Get() < guid);
			isWaitingSwapSummon = true;
			KiBoSummonReplace kiBoSummonReplace = new KiBoSummonReplace();
			kiBoSummonReplace.srcGuid = guid;
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.NestCoopKiBoSummonReplace, kiBoSummonReplace);
			swapGuids.Clear();
		}
	}

	public List<PetStatisticsData> GetNestPetStatistics(ERecordValueType type = ERecordValueType.Damage)
	{
		List<PetStatisticsData> list = new List<PetStatisticsData>(StoreManager.GetStore<KiBoDuelStore>().GetNestStatisticsData().Values);
		GetMaxValues(list, out var maxDamge, out var maxDamgeTaken, out var maxHealing);
		foreach (PetStatisticsData item in list)
		{
			item.maxDamge = maxDamge;
			item.maxDamgeTaken = maxDamgeTaken;
			item.maxHealing = maxHealing;
		}
		Comparison<PetStatisticsData> comparison = (PetStatisticsData a, PetStatisticsData b) =>
		{
			switch (type)
			{
			case ERecordValueType.Damage:
				if (a.damgeValue != b.damgeValue)
				{
					return b.damgeValue.CompareTo(a.damgeValue);
				}
				if (a.damgeTakenValue != b.damgeTakenValue)
				{
					return b.damgeTakenValue.CompareTo(a.damgeTakenValue);
				}
				return b.healingValue.CompareTo(a.healingValue);
			case ERecordValueType.ReceiveDamage:
				if (a.damgeTakenValue != b.damgeTakenValue)
				{
					return b.damgeTakenValue.CompareTo(a.damgeTakenValue);
				}
				if (a.damgeValue != b.damgeValue)
				{
					return b.damgeValue.CompareTo(a.damgeValue);
				}
				return b.healingValue.CompareTo(a.healingValue);
			case ERecordValueType.Heal:
				if (a.healingValue != b.healingValue)
				{
					return b.healingValue.CompareTo(a.healingValue);
				}
				if (a.damgeValue != b.damgeValue)
				{
					return b.damgeValue.CompareTo(a.damgeValue);
				}
				return b.damgeTakenValue.CompareTo(a.damgeTakenValue);
			default:
				if (a.damgeValue != b.damgeValue)
				{
					return b.damgeValue.CompareTo(a.damgeValue);
				}
				if (a.damgeTakenValue != b.damgeTakenValue)
				{
					return b.damgeTakenValue.CompareTo(a.damgeTakenValue);
				}
				return b.healingValue.CompareTo(a.healingValue);
			}
		};
		list.Sort(comparison);
		return list;
	}

	public void InitNestPetNames()
	{
		PetStore store = StoreManager.GetStore<PetStore>();
		KiBoDuelStore store2 = StoreManager.GetStore<KiBoDuelStore>();
		petGuid2PetNameInfo.Clear();
		List<ulong> selfPlayerNestCards = kiboDuelStore.GetSelfPlayerNestCards();
		foreach (ulong item in selfPlayerNestCards)
		{
			string text = null;
			Lens.Gameplay.UI.PetData nestPet = store2.GetNestPet(item);
			Lens.Gameplay.UI.PetData pet = store.GetPet(item);
			if (pet != null)
			{
				text = pet.petName;
				if (string.IsNullOrEmpty(text))
				{
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(nestPet.configId);
					uint isSpecial = nestPet.IsSpecialPet();
					text = data.GetName((int)isSpecial);
				}
			}
			else
			{
				TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(nestPet.configId);
				uint isSpecial2 = nestPet.IsSpecialPet();
				text = data2.GetName((int)isSpecial2);
			}
			petGuid2PetNameInfo.set_Item(item, text);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string value in petGuid2PetNameInfo.Values)
		{
			if (dictionary.ContainsKey(value))
			{
				dictionary.get_Item(value)++;
			}
			else
			{
				dictionary.set_Item(value, 1);
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			if (item2.Value > 1)
			{
				hashSet.Add(item2.Key);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (string value2 in petGuid2PetNameInfo.Values)
		{
			if (!hashSet.Contains(value2))
			{
				hashSet2.Add(value2);
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (ulong item3 in selfPlayerNestCards)
		{
			string text2 = petGuid2PetNameInfo.get_Item(item3);
			if (hashSet.Contains(text2))
			{
				if (!dictionary2.ContainsKey(text2))
				{
					dictionary2.set_Item(text2, 0);
				}
				string text3;
				do
				{
					int num = dictionary2.get_Item(text2);
					text3 = text2 + nameEnumList[num];
					dictionary2.get_Item(text2)++;
				}
				while (hashSet2.Contains(text3));
				hashSet2.Add(text3);
				petGuid2PetNameInfo.set_Item(item3, text3);
			}
		}
	}
}
