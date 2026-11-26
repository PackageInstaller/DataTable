using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class FormationManager : BasePlay<EFormationEvent>
{
	private struct AutoFormationHeroInfo
	{
		public ulong guid;

		public int configId;

		public int lv;

		public int quality;

		public ulong petGuid;

		public int heroRank;

		public int heroGrade;
	}

	private struct AutoFormationPetInfo
	{
		public ulong guid;

		public int isFree;

		public int lv;

		public int configId;

		public int grade;

		public int stage;
	}

	private Stack<int> m_FormationStack = new Stack<int>();

	private Stack<int> m_CurrentStack = new Stack<int>();

	private Dictionary<int, TemporaryFormation> m_TemporaryFormations = new Dictionary<int, TemporaryFormation>();

	private int m_NowExecuteId = int.MinValue;

	private bool m_WaitReconnectFormationRestore;

	private int m_ReconnectFormationRestoreTimerId;

	private bool m_PetIsShowBeforeTrial = true;

	private bool m_HasPetIsShowBeforeTrial;

	private PetStore m_PetStore => StoreManager.GetStore<PetStore>();

	private BattleStore m_BattleStore => StoreManager.GetStore<BattleStore>();

	public int nowExecuteId => m_NowExecuteId;

	protected override void OnCreate()
	{
		RegisterFormationEvent();
		base.OnCreate();
	}

	protected override void OnDispose()
	{
		UnregisterFormationEvent();
		base.OnDispose();
		ClearAllTemporaryFormationsDataOnly();
	}

	public int GetCurrentControlHeroLv()
	{
		uint curFormationType = GetCurFormationType();
		uint usingTeamIndex = GetUsingTeamIndex(curFormationType);
		Formation formation = GetFormation(curFormationType, usingTeamIndex);
		if (formation == null)
		{
			return -1;
		}
		ulong mainControl = formation.mainControl;
		return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(mainControl)?.lv ?? (-1);
	}

	public int GetFormationMaxLv()
	{
		Formation formation = GetFormation(GetCurFormationType());
		int num = -1;
		if (formation == null)
		{
			return num;
		}
		List<ulong> posData = formation.posData;
		for (int num2 = posData.Count - 1; num2 >= 0; num2--)
		{
			HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(posData.get_Item(num2));
			if (hero != null && num < hero.lv)
			{
				num = hero.lv;
			}
		}
		return num;
	}

	public uint GetCurFormationType()
	{
		switch (AzurWorld.proxyCenter?.curProxy?.proxyType ?? EWorldType.World)
		{
		case EWorldType.Rogue:
			return 3u;
		case EWorldType.Abyss:
			return 7u;
		case EWorldType.CulTrial:
		case EWorldType.CulMain:
			return 8u;
		default:
			return 1u;
		}
	}

	public bool GetFormationIsTemporary()
	{
		Formation formation = GetFormation(GetCurFormationType());
		if (formation == null)
		{
			return false;
		}
		return formation.index == 0;
	}

	private void RefreshMyPlayerFormationData()
	{
		TeamRefreshDriveArgs teamRefreshDriveArgs = ClassManager.Get<TeamRefreshDriveArgs>();
		Formation formation = GetFormation(GetCurFormationType());
		if (formation == null)
		{
			MJLog.LogError("RefreshMyPlayerFormationData: curUseFormation is null!");
			ClassManager.Free(teamRefreshDriveArgs);
			return;
		}
		List<ulong> posData = formation.posData;
		for (int i = 0; i < posData.Count - 1; i++)
		{
			teamRefreshDriveArgs.heroIds.Add(posData.get_Item(i));
			HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(posData.get_Item(i));
			teamRefreshDriveArgs.petIds.Add(hero?.GetWearPet() ?? 0);
		}
		DriveManager.DispatchDrive(EExternalDrive.TeamRefresh, teamRefreshDriveArgs);
		ClassManager.Free(teamRefreshDriveArgs);
	}

	public void TempDispatchSwitchToFormation(bool isForce = false)
	{
		Dispatch(EFormationEvent.ECallPlayerUnitSwitchToFormation, VarList.Get() < isForce);
	}

	public void ReqChangeFormationPosData(uint formationType, uint formationIndex, LuaTable posData, OnNetMsgCallback callback)
	{
	}

	public void ReqChangeCurFormation(uint formationType, uint formationIndex, OnNetMsgCallback callback)
	{
		CSSwitchGroup cSSwitchGroup = ProtoFactory.Get<CSSwitchGroup>();
		cSSwitchGroup.type = formationType;
		cSSwitchGroup.groupId = formationIndex;
		NetManager.SendMessage(CSProtoIDType.CSProtoSwitchWorldGroup, cSSwitchGroup, callback);
	}

	public void ReqQuickFormation(uint formationType, uint formationIndex, LuaTable wearPets, OnNetMsgCallback callback)
	{
		CSQuickChangeGroup data = ProtoFactory.Get<CSQuickChangeGroup>();
		data.type = formationType;
		data.id = formationIndex;
		wearPets.ForEach((int index, LuaTable luaTable) =>
		{
			CSWearPet cSWearPet = ProtoFactory.Get<CSWearPet>();
			cSWearPet.petGuid = luaTable.Get<ulong>("pet_guid");
			cSWearPet.heroGuid = luaTable.Get<ulong>("hero_guid");
			data.infos.Add(cSWearPet);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoQuickChangeGroupInfo, data, callback);
	}

	public void ReqQuickFormation(uint formationType, uint formationIndex, List<FormationPosData> wearPets, OnNetMsgCallback callback)
	{
		CSQuickChangeGroup cSQuickChangeGroup = ProtoFactory.Get<CSQuickChangeGroup>();
		cSQuickChangeGroup.type = formationType;
		cSQuickChangeGroup.id = formationIndex;
		for (int i = 0; i < wearPets.Count; i++)
		{
			CSWearPet cSWearPet = ProtoFactory.Get<CSWearPet>();
			cSWearPet.petGuid = wearPets.get_Item(i).pet_guid;
			cSWearPet.heroGuid = wearPets.get_Item(i).hero_guid;
			cSQuickChangeGroup.infos.Add(cSWearPet);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoQuickChangeGroupInfo, cSQuickChangeGroup, callback);
	}

	public void ReqChangeFormationMainControl(uint formationType, ulong mainControlGuid, OnNetMsgCallback callback = null)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		CSSwitchGroupControl cSSwitchGroupControl = ProtoFactory.Get<CSSwitchGroupControl>();
		cSSwitchGroupControl.type = formationType;
		cSSwitchGroupControl.control = mainControlGuid;
		cSSwitchGroupControl.pos = controllingEntity.entity.transform.position.ToServerPos();
		cSSwitchGroupControl.angle = (int)controllingEntity.entity.transform.rotation.eulerAngles.y;
		cSSwitchGroupControl.switchType = 57;
		NetManager.SendMessage(CSProtoIDType.CSProtoSwitchWorldGroupControl, cSSwitchGroupControl, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke(errorCode, rspData);
			}
			else
			{
				Dispatch(EFormationEvent.ECallFormationToCreate, VarList.Get() < value: true);
			}
		});
	}

	public void ReqChangeFormationName(uint formationType, uint formationIndex, string name, OnNetMsgCallback callback)
	{
		CSChangeGroupName cSChangeGroupName = ProtoFactory.Get<CSChangeGroupName>();
		cSChangeGroupName.type = formationType;
		cSChangeGroupName.groupId = formationIndex;
		cSChangeGroupName.name = Encoding.UTF8.GetBytes(name);
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeGroupName, cSChangeGroupName, (int errorCode, object rspData) =>
		{
			switch ((ErrCodeType)errorCode)
			{
			case ErrCodeType.ErrCodeSucc:
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
				break;
			case ErrCodeType.ErrCodeInvalidNick:
				WorldAdapter.ShowFlyMsg("notice_idcard_4", isWordsKey: true);
				break;
			default:
				WorldAdapter.ShowFlyMsg(TDErrorCodeTable.GetNameByErrCode(errorCode));
				break;
			}
		});
	}

	private void ReqChangeTrialFormation(bool open, int trialsId, OnNetMsgCallback callback = null)
	{
		CSTrialGroupChange cSTrialGroupChange = ProtoFactory.Get<CSTrialGroupChange>();
		cSTrialGroupChange.open = open;
		if (trialsId != 0)
		{
			cSTrialGroupChange.trialId = (uint)trialsId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoTrialGroupChange, cSTrialGroupChange, callback);
	}

	public void SyncMyPlayerFormationData(List<GroupManager> data)
	{
		if (data == null || data.Count <= 0)
		{
			return;
		}
		HashSet<ulong> beforeSyncHeroGuids = CollectCurFormationHeroGuids();
		AzurWorld.playerMgr.myPlayerData.SyncFormationGroupData(data);
		RefreshMyPlayerFormationData();
		uint curFormationType = GetCurFormationType();
		foreach (GroupManager datum in data)
		{
			if (datum.type == curFormationType && datum.src != GroupManagerChangeSrc.GmsSwitch)
			{
				Dispatch(EFormationEvent.ECallFormationToCreate, VarList.Get() < value: false);
				break;
			}
		}
		Dispatch(EFormationEvent.ESyncFormationServerData);
		RefreshHeroWeaponInFormationReddot(beforeSyncHeroGuids);
		LuaShitManager.L_FormationStore.DoAction("call", "onFormationDataUpdate");
	}

	private HashSet<ulong> CollectCurFormationHeroGuids()
	{
		HashSet<ulong> hashSet = new HashSet<ulong>();
		Formation formation = GetFormation(GetCurFormationType());
		if (formation?.posData == null)
		{
			return hashSet;
		}
		foreach (ulong posDatum in formation.posData)
		{
			if (posDatum != 0L)
			{
				hashSet.Add(posDatum);
			}
		}
		return hashSet;
	}

	private void RefreshHeroWeaponInFormationReddot(HashSet<ulong> beforeSyncHeroGuids)
	{
		HashSet<ulong> hashSet = CollectCurFormationHeroGuids();
		HashSet<ulong> hashSet2 = new HashSet<ulong>(beforeSyncHeroGuids);
		hashSet2.UnionWith(hashSet);
		foreach (ulong item in hashSet2)
		{
			bool flag = beforeSyncHeroGuids.Contains(item);
			bool flag2 = hashSet.Contains(item);
			if (flag != flag2)
			{
				AzurWorld.RedDotMgr.MarkDirty($"HeroWeaponInFormation_{item}");
			}
		}
	}

	public FormationGroup GetFormationGroupByType(uint formationType)
	{
		return AzurWorld.playerMgr.myPlayerData.formationData.GetFormationGroup(formationType);
	}

	public Formation GetFormation(uint formationType, uint formationIndex)
	{
		return GetFormationGroupByType(formationType)?.GetFormation(formationIndex);
	}

	public Formation GetFormation(uint formationType)
	{
		return GetFormationGroupByType(formationType)?.GetCurUseFormation();
	}

	public int GetFormationHeroCount(uint formationType, uint formationIndex)
	{
		if (GetFormationGroupByType(formationType) == null)
		{
			return 0;
		}
		int num = 0;
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null)
		{
			return num;
		}
		foreach (ulong posDatum in formation.posData)
		{
			if ((long)posDatum > 0L)
			{
				num++;
			}
		}
		return num;
	}

	public int GetFormationHeroCount(uint formationType)
	{
		int num = 0;
		Formation formation = GetFormation(formationType);
		if (formation == null)
		{
			return num;
		}
		foreach (ulong posDatum in formation.posData)
		{
			if ((long)posDatum > 0L)
			{
				num++;
			}
		}
		return num;
	}

	public int GetHeroPlaceInFormation(uint formationType, uint formationIndex, ulong heroGuid)
	{
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null)
		{
			return -1;
		}
		if (heroGuid == 0L)
		{
			return -1;
		}
		for (int i = 0; i < GetFormation(formationType, formationIndex).posData.Count; i++)
		{
			if (heroGuid == formation.posData.get_Item(i))
			{
				return i;
			}
		}
		return -1;
	}

	public int GetHeroPlaceInFormation(ulong heroGuid)
	{
		uint curFormationType = GetCurFormationType();
		FormationGroup formationGroupByType = GetFormationGroupByType(curFormationType);
		return GetHeroPlaceInFormation(curFormationType, formationGroupByType.curFormationIndex, heroGuid);
	}

	public int GetPetPlaceInFormation(uint formationType, uint formationIndex, ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return -1;
		}
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null)
		{
			return -1;
		}
		for (int i = 0; i < formation.petData.Count; i++)
		{
			if (petGuid == formation.petData.get_Item(i))
			{
				return i;
			}
		}
		return -1;
	}

	public ulong GetPetByFormationPosIndex(uint formationType, uint formationIndex, int posIndex)
	{
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null || formation.petData == null)
		{
			return 0uL;
		}
		if (posIndex < 0 || posIndex >= formation.petData.Count)
		{
			return 0uL;
		}
		return formation.petData.get_Item(posIndex);
	}

	public ulong GetHeroByFormationPosIndex(int posIndex)
	{
		uint curFormationType = GetCurFormationType();
		Formation curUseFormation = GetFormationGroupByType(curFormationType).GetCurUseFormation();
		if (curUseFormation == null)
		{
			return 0uL;
		}
		ulong num = curUseFormation.posData.get_Item(posIndex);
		if (num == 0)
		{
			return 0uL;
		}
		return num;
	}

	public int GetHeroIndexByConfigIdx(int configId)
	{
		uint curFormationType = GetCurFormationType();
		Formation curUseFormation = GetFormationGroupByType(curFormationType).GetCurUseFormation();
		if (curUseFormation == null)
		{
			return 0;
		}
		for (int i = 0; i < curUseFormation.posData.Count; i++)
		{
			ulong guid = curUseFormation.posData.get_Item(i);
			HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(guid);
			if (hero != null && hero.configId == configId)
			{
				return i;
			}
		}
		return -1;
	}

	public uint GetUsingTeamIndex(uint formationType)
	{
		return GetFormation(formationType)?.index ?? 0;
	}

	public List<ulong> GetFormationPosData(uint formationType, uint formationIndex = 0u)
	{
		formationIndex = ((formationIndex == 0) ? GetUsingTeamIndex(formationType) : formationIndex);
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null)
		{
			return new List<ulong> { 0uL, 0uL, 0uL };
		}
		List<ulong> posData = formation.posData;
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < posData.Count; i++)
		{
			if (i < 3 || (i == 3 && posData.get_Item(3) != 0L))
			{
				list.Add(posData.get_Item(i));
			}
		}
		return list;
	}

	public bool GetIsTrailFormation(uint formationType)
	{
		return GetUsingTeamIndex(formationType) == 0;
	}

	public bool CheckIsFullFormation(uint? formationType = null)
	{
		formationType = formationType ?? GetCurFormationType();
		return GetCurTeamValidHeroes(formationType.Value).Count >= 3;
	}

	public List<ulong> GetCurTeamValidHeroes(uint formationType)
	{
		List<ulong> formationPosData = GetFormationPosData(formationType);
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < formationPosData.Count; i++)
		{
			if (formationPosData.get_Item(i) != 0)
			{
				list.Add(formationPosData.get_Item(i));
			}
		}
		return list;
	}

	public List<FormationPosData> GetAllPosData(uint formationType, uint formationIndex = 0u)
	{
		formationIndex = ((formationIndex == 0) ? GetUsingTeamIndex(formationType) : formationIndex);
		List<ulong> formationPosData = GetFormationPosData(formationType, formationIndex);
		List<FormationPosData> list = new List<FormationPosData>();
		for (int i = 0; i < formationPosData.Count; i++)
		{
			list.Add(new FormationPosData
			{
				hero_guid = formationPosData.get_Item(i),
				pet_guid = GetPetByFormationPosIndex(formationType, formationIndex, i)
			});
		}
		return list;
	}

	public string GetFormationName(uint formationType, uint formationIndex = 0u)
	{
		formationIndex = ((formationIndex == 0) ? GetUsingTeamIndex(formationType) : formationIndex);
		Formation formation = GetFormation(formationType, formationIndex);
		if (formation == null || string.IsNullOrEmpty(formation.formationName))
		{
			return TDWordsTable.GetValue($"ui_formaiton_default_name_{formationIndex}");
		}
		return formation.formationName;
	}

	public int GetHeroPlaceInTeamLua(uint formationType, uint formationIndex, ulong heroGuid)
	{
		return GetHeroPlaceInFormation(formationType, formationIndex, heroGuid) + 1;
	}

	public int GetPetPlaceInTeamLua(uint formationType, uint formationIndex, ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return 0;
		}
		return GetPetPlaceInFormation(formationType, formationIndex, petGuid) + 1;
	}

	public float GetAverageHeroLevelOfCurFormation(uint? formationType = null)
	{
		formationType = formationType ?? GetCurFormationType();
		List<ulong> curTeamValidHeroes = GetCurTeamValidHeroes(formationType.Value);
		if (curTeamValidHeroes.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		HeroStore heroData = AzurWorld.playerMgr.myPlayerData.heroData;
		foreach (ulong item in curTeamValidHeroes)
		{
			HeroData hero = heroData.GetHero(item);
			if (hero != null)
			{
				num += (float)hero.lv;
			}
		}
		return num / (float)curTeamValidHeroes.Count;
	}

	public float GetFormationHeroHp(ulong heroGuid)
	{
		float attValueByHeroGuid = Singleton<AttributeManager>.Instance.GetAttValueByHeroGuid(heroGuid, 5);
		LuaTable luaTable = LuaShitManager.L_BattleStore.DoFunc<ulong, LuaTable>("getObjBattleInfo", heroGuid);
		if (luaTable != null)
		{
			object obj = luaTable.Get<object>("hp");
			if (obj != null)
			{
				return Convert.ToSingle(obj);
			}
		}
		return attValueByHeroGuid;
	}

	private static int GetPetStage(int configId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		if (data == null)
		{
			return 0;
		}
		return data.petStage;
	}

	public void DoAutoQuickFormation(List<FormationPosData> selectPosData)
	{
		Dictionary<ulong, HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		List<AutoFormationHeroInfo> list = new List<AutoFormationHeroInfo>();
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value == null || value.GetIsTrialHero() || (value.guid & 0xFFFFFFFFu) != AzurWorld.playerMgr.myPlayerData.playerId)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < selectPosData.Count; i++)
			{
				if (selectPosData.get_Item(i).hero_guid == value.guid)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(value.configId);
				list.Add(new AutoFormationHeroInfo
				{
					guid = value.guid,
					configId = value.configId,
					lv = value.lv,
					quality = data.rarity,
					petGuid = value.GetWearPet(),
					heroRank = value.heroRank,
					heroGrade = value.heroGrade
				});
			}
		}
		list.Sort((AutoFormationHeroInfo a, AutoFormationHeroInfo b) =>
		{
			int num8 = b.lv.CompareTo(a.lv);
			if (num8 != 0)
			{
				return num8;
			}
			num8 = b.heroRank.CompareTo(a.heroRank);
			if (num8 != 0)
			{
				return num8;
			}
			num8 = b.quality.CompareTo(a.quality);
			return (num8 != 0) ? num8 : b.configId.CompareTo(a.configId);
		});
		int num = 0;
		bool flag2 = false;
		int count = list.Count;
		for (int num2 = 0; num2 < selectPosData.Count; num2++)
		{
			if (selectPosData.get_Item(num2).hero_guid == 0L && num < count)
			{
				ulong num3 = list.get_Item(num).petGuid;
				if (num3 != 0L)
				{
					for (int num4 = 0; num4 < selectPosData.Count; num4++)
					{
						if (num4 != num2 && selectPosData.get_Item(num4).pet_guid == num3)
						{
							num3 = 0uL;
							break;
						}
					}
				}
				selectPosData.set_Item(num2, new FormationPosData
				{
					hero_guid = list.get_Item(num).guid,
					pet_guid = num3
				});
				num++;
			}
			if (selectPosData.get_Item(num2).hero_guid != 0 && selectPosData.get_Item(num2).pet_guid == 0L)
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			return;
		}
		Dictionary<ulong, Lens.Gameplay.UI.PetData> ownPetDic = StoreManager.GetStore<PetStore>().GetOwnPetDic();
		List<AutoFormationPetInfo> list2 = new List<AutoFormationPetInfo>();
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item2 in ownPetDic)
		{
			Lens.Gameplay.UI.PetData value2 = item2.Value;
			if (value2 == null)
			{
				continue;
			}
			bool flag3 = false;
			for (int num5 = 0; num5 < selectPosData.Count; num5++)
			{
				if (selectPosData.get_Item(num5).pet_guid == value2.guid)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				PetState gamePlayStatus = value2.GetGamePlayStatus();
				if (gamePlayStatus == PetState.PetNormal || gamePlayStatus == PetState.PetRide || gamePlayStatus == PetState.PetRoulette)
				{
					int petStage = GetPetStage(value2.configId);
					list2.Add(new AutoFormationPetInfo
					{
						guid = value2.guid,
						isFree = ((gamePlayStatus == PetState.PetNormal) ? 1 : 0),
						lv = value2.lv,
						configId = value2.configId,
						grade = (int)value2.grade,
						stage = petStage
					});
				}
			}
		}
		list2.Sort((AutoFormationPetInfo a, AutoFormationPetInfo b) =>
		{
			int num8 = b.lv.CompareTo(a.lv);
			if (num8 != 0)
			{
				return num8;
			}
			num8 = b.stage.CompareTo(a.stage);
			if (num8 != 0)
			{
				return num8;
			}
			num8 = b.grade.CompareTo(a.grade);
			return (num8 != 0) ? num8 : b.configId.CompareTo(a.configId);
		});
		int num6 = 0;
		int count2 = list2.Count;
		for (int num7 = 0; num7 < selectPosData.Count; num7++)
		{
			if (selectPosData.get_Item(num7).hero_guid != 0 && selectPosData.get_Item(num7).pet_guid == 0L && num6 < count2)
			{
				selectPosData.set_Item(num7, new FormationPosData
				{
					hero_guid = selectPosData.get_Item(num7).hero_guid,
					pet_guid = list2.get_Item(num6).guid
				});
				num6++;
			}
		}
	}

	public void RegisterFormationEvent()
	{
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
	}

	public void UnregisterFormationEvent()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnReconnectSceneLoaded);
		StopReconnectFormationRestoreTimer();
		m_WaitReconnectFormationRestore = false;
	}

	private void IsNetConnected(EGameConnectStatus id, VarList args)
	{
		if (m_TemporaryFormations.ContainsKey(m_NowExecuteId) && !m_WaitReconnectFormationRestore)
		{
			StopReconnectFormationRestoreTimer();
			m_WaitReconnectFormationRestore = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnReconnectSceneLoaded);
		}
	}

	private void OnReconnectSceneLoaded(EWorldEvent id, VarList args)
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnReconnectSceneLoaded);
		if (m_WaitReconnectFormationRestore)
		{
			m_WaitReconnectFormationRestore = false;
			m_ReconnectFormationRestoreTimerId = TimerMgr.instance.Once(OnReconnectFormationRestoreTimer, 0f, "FormationReconnectRestore");
		}
	}

	private void OnReconnectFormationRestoreTimer(float deltaTime)
	{
		m_ReconnectFormationRestoreTimerId = 0;
		if (m_TemporaryFormations.TryGetValue(m_NowExecuteId, out var _))
		{
			ChangeNowTeam();
		}
	}

	private void StopReconnectFormationRestoreTimer()
	{
		if (m_ReconnectFormationRestoreTimerId != 0)
		{
			TimerMgr.instance.Stop(m_ReconnectFormationRestoreTimerId);
			m_ReconnectFormationRestoreTimerId = 0;
		}
	}

	public int InsertTemporaryFormation(TemporaryFormation tempFormation)
	{
		if (m_TemporaryFormations.ContainsKey(tempFormation.sId))
		{
			return tempFormation.sId;
		}
		if (m_NowExecuteId < 0)
		{
			m_NowExecuteId = tempFormation.sId;
		}
		else
		{
			m_FormationStack.Push(m_NowExecuteId);
			m_NowExecuteId = tempFormation.sId;
		}
		m_TemporaryFormations.set_Item(tempFormation.sId, tempFormation);
		ChangeNowTeam();
		return tempFormation.sId;
	}

	public void ChangeTemporaryFormation(int sId)
	{
		if (!m_TemporaryFormations.ContainsKey(sId))
		{
			return;
		}
		if (m_NowExecuteId == sId)
		{
			if (!GetFormationIsTemporary())
			{
				ChangeNowTeam();
			}
			return;
		}
		bool flag = false;
		int num = 0;
		while (m_FormationStack.Count > 0)
		{
			int num2 = m_FormationStack.Pop();
			if (num2 == sId)
			{
				flag = true;
				num = num2;
				break;
			}
			m_CurrentStack.Push(num2);
		}
		while (m_CurrentStack.Count > 0)
		{
			m_FormationStack.Push(m_CurrentStack.Pop());
		}
		if (flag)
		{
			m_FormationStack.Push(m_NowExecuteId);
			m_NowExecuteId = num;
		}
		ChangeNowTeam();
	}

	public void ClearAllTemporaryFormations()
	{
		if (m_TemporaryFormations.Count > 0)
		{
			ClearAllTemporaryFormationsDataOnly();
			ChangeNowTeam();
		}
	}

	private void ClearAllTemporaryFormationsDataOnly()
	{
		m_FormationStack.Clear();
		m_CurrentStack.Clear();
		if (m_TemporaryFormations != null)
		{
			foreach (KeyValuePair<int, TemporaryFormation> temporaryFormation in m_TemporaryFormations)
			{
				TemporaryFormation.FreeFormation(temporaryFormation.Value);
			}
			m_TemporaryFormations.Clear();
		}
		m_NowExecuteId = -1;
	}

	public void RemoveCurrentTemporaryFormation()
	{
		RemoveTemporaryFormation(GetCurrentFormation()?.sId ?? (-1));
	}

	public void RemoveTemporaryFormation(int sId)
	{
		if (!m_TemporaryFormations.ContainsKey(sId))
		{
			return;
		}
		if (m_NowExecuteId == sId)
		{
			TemporaryFormation.FreeFormation(m_TemporaryFormations.get_Item(sId));
			m_TemporaryFormations.Remove(sId);
			if (m_FormationStack.Count > 0)
			{
				m_NowExecuteId = m_FormationStack.Pop();
			}
			else
			{
				m_NowExecuteId = int.MinValue;
			}
			ChangeNowTeam();
			return;
		}
		TemporaryFormation.FreeFormation(m_TemporaryFormations.get_Item(sId));
		m_TemporaryFormations.Remove(sId);
		while (m_FormationStack.Count > 0)
		{
			int num = m_FormationStack.Pop();
			if (num == sId)
			{
				break;
			}
			m_CurrentStack.Push(num);
		}
		while (m_CurrentStack.Count > 0)
		{
			m_FormationStack.Push(m_CurrentStack.Pop());
		}
	}

	public void RefreshCurrentFormation()
	{
		ChangeNowTeam();
	}

	public TemporaryFormation GetCurrentFormation()
	{
		if (m_NowExecuteId < 0 || !m_TemporaryFormations.ContainsKey(m_NowExecuteId))
		{
			return null;
		}
		return m_TemporaryFormations.get_Item(m_NowExecuteId);
	}

	public int AddNewFormation(int trialsId, OnNetMsgCallback callback = null)
	{
		TemporaryFormation temporaryFormation = TemporaryFormation.Get();
		temporaryFormation.trialsId = trialsId;
		temporaryFormation.trueCallback = callback;
		return InsertTemporaryFormation(temporaryFormation);
	}

	private void BeginTrialPetShowState()
	{
		Lens.Gameplay.Modules.BigWorld.PlayerData playerData = AzurWorld.playerMgr?.myPlayerData?.playerEntity?.GetEntity<PlayerEntity>()?.data;
		if (!m_HasPetIsShowBeforeTrial)
		{
			m_PetIsShowBeforeTrial = playerData?.petIsShow ?? true;
			m_HasPetIsShowBeforeTrial = true;
		}
		if (playerData != null)
		{
			playerData.petIsShow = true;
		}
	}

	private void RestoreTrialPetShowState()
	{
		if (m_HasPetIsShowBeforeTrial)
		{
			m_HasPetIsShowBeforeTrial = false;
			Lens.Gameplay.Modules.BigWorld.PlayerData playerData = AzurWorld.playerMgr?.myPlayerData?.playerEntity?.GetEntity<PlayerEntity>()?.data;
			if (playerData != null)
			{
				playerData.petIsShow = m_PetIsShowBeforeTrial;
			}
		}
	}

	private void ChangeNowTeam()
	{
		if (m_NowExecuteId < 0)
		{
			RestoreTrialPetShowState();
			ReqChangeTrialFormation(open: false, 0);
		}
		else
		{
			RequestNew();
		}
	}

	private void RequestNew()
	{
		if (m_TemporaryFormations.ContainsKey(m_NowExecuteId))
		{
			TemporaryFormation temporaryFormation = m_TemporaryFormations.get_Item(m_NowExecuteId);
			BeginTrialPetShowState();
			ReqChangeTrialFormation(open: true, temporaryFormation.trialsId, temporaryFormation.trueCallback);
		}
	}
}
