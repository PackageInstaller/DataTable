using System.Collections.Generic;
using System.Linq;
using System.Text;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerData : AzurPlayerData
{
	public Dictionary<ulong, OtherPlayerFormationHero> formationHeroes = new Dictionary<ulong, OtherPlayerFormationHero>();

	private OtherPlayerFormationHero m_MainControlFormationHero;

	public readonly PlayerUnitMount mountData = new PlayerUnitMount();

	private int m_MainControlEntityId;

	private EPlayerStatus m_PlayerStatus;

	public HeroSwitchInfoData switchInfoData = new HeroSwitchInfoData();

	private string m_PlayerName = string.Empty;

	public AvatarData avatarData = new AvatarData();

	public OtherPlayerFormationHero mainControlFormationHero
	{
		get
		{
			return m_MainControlFormationHero;
		}
		set
		{
			OtherPlayerFormationHero otherPlayerFormationHero = m_MainControlFormationHero;
			m_MainControlFormationHero = value;
			bool flag = false;
			if (otherPlayerFormationHero != null && mapData != null)
			{
				flag = !mapData.GetHeroGuids().Contains(otherPlayerFormationHero.heroGuid);
			}
			if (playerEntity != null && playerEntity.IsValid())
			{
				AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerHeroRefresh, VarList.Get() < otherPlayerFormationHero < m_MainControlFormationHero < flag);
			}
		}
	}

	public int mainControlEntityId
	{
		get
		{
			return m_MainControlEntityId;
		}
		set
		{
			int num = m_MainControlEntityId;
			m_MainControlEntityId = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerMainControlEntityIdRefresh, VarList.Get() < num < m_MainControlEntityId);
		}
	}

	public Vector3 position
	{
		get
		{
			return mainControlFormationHero.createData.position;
		}
		set
		{
			if (mainControlFormationHero != null)
			{
				Vector3 vector = mainControlFormationHero.createData.position;
				mainControlFormationHero.createData.position = value;
				AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerPositionRefresh, VarList.Get() < vector < mainControlFormationHero.createData.position);
			}
		}
	}

	public Quaternion rotation
	{
		get
		{
			return mainControlFormationHero.createData.rotation;
		}
		set
		{
			if (mainControlFormationHero != null)
			{
				Quaternion quaternion = mainControlFormationHero.createData.rotation;
				mainControlFormationHero.createData.rotation = value;
				AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerRotationRefresh, VarList.Get() < quaternion < mainControlFormationHero.createData.rotation);
			}
		}
	}

	public ulong petUuid
	{
		set
		{
			ulong petGuid = mainControlFormationHero.createData.petGuid;
			mainControlFormationHero.createData.petGuid = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerPetRefresh, VarList.Get() < petGuid < mainControlFormationHero.createData.petGuid);
		}
	}

	public ulong mountUuid
	{
		set
		{
			ulong mountGuid = mountData.mountGuid;
			mountData.mountGuid = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerMountRefresh, VarList.Get() < mountGuid < mountData.mountGuid);
		}
	}

	public int mountSkinId
	{
		set
		{
			int num = mountData.mountSkinId;
			mountData.mountSkinId = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerMountSkinRefresh, VarList.Get() < num < mountData.mountSkinId);
		}
	}

	public EPlayerStatus playerStatus
	{
		get
		{
			return m_PlayerStatus;
		}
		set
		{
			EPlayerStatus ePlayerStatus = m_PlayerStatus;
			m_PlayerStatus = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerStatusRefresh, VarList.Get() < (int)ePlayerStatus < (int)m_PlayerStatus);
		}
	}

	public WorldMapPlayerMountStatusType mountStatus
	{
		set
		{
			WorldMapPlayerMountStatusType worldMapPlayerMountStatusType = mountData.mountStatus;
			mountData.mountStatus = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerMountStatusRefresh, VarList.Get() < worldMapPlayerMountStatusType < mountData.mountStatus);
		}
	}

	public string playerName
	{
		get
		{
			return m_PlayerName;
		}
		set
		{
			string text = ((m_PlayerName == null) ? string.Empty : m_PlayerName);
			m_PlayerName = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerNameRefresh, VarList.Get() < text < m_PlayerName);
		}
	}

	public OtherPlayerData(uint pId)
	{
		playerId = pId;
		modeType = EPlayerModeType.OtherPlayer;
	}

	public void GetNowPlayerHeroData(List<PlayerFormationDatas> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		IReadOnlyList<ulong> heroGuids = mapData.GetHeroGuids();
		IReadOnlyList<ulong> petGuids = mapData.GetPetGuids();
		IReadOnlyList<uint> petConfigIds = mapData.GetPetConfigIds();
		if (heroGuids != null && heroGuids.Count != 0)
		{
			for (int i = 0; i < heroGuids.Count; i++)
			{
				result.Add(new PlayerFormationDatas
				{
					heroGuid = heroGuids.get_Item(i),
					petGuid = (petGuids?.SafeGetData(i, 0uL) ?? 0),
					petConfigId = (petConfigIds?.SafeGetData(i, 0u) ?? 0)
				});
			}
		}
	}

	public override void Clear()
	{
		mapData.Clear();
		ResetUnitData();
	}

	public override void ResetUnitData()
	{
		m_MainControlEntityId = 0;
		EntityManager.RemoveEntityWithEntityId(mountData.mountEntityId);
		mountData.Clear();
		foreach (OtherPlayerFormationHero value in formationHeroes.Values)
		{
			value.Dispose();
		}
		formationHeroes.Clear();
		m_MainControlFormationHero = null;
	}

	public void Populate(MapViewOtherPlayerInfo info)
	{
		GetNowPlayerHeroData(AzurWorld.playerMgr.myPlayerData.heroDataIds);
		playerStatus = (EPlayerStatus)info.playerInfo.status;
		playerName = Encoding.UTF8.GetString(info.playerInfo.name);
		if (info.playerInfo.face != null)
		{
			PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
			playerWardrobeData.Populate(info.playerInfo.face);
			playerWardrobeData.PopulateDecorate(info.playerInfo.clothesInfo);
			AvatarData avatarData = new AvatarData();
			avatarData.Refresh(playerWardrobeData);
			int sexByHeroId = (int)GameUtil.GetSexByHeroId((int)info.hero.confId);
			if (info.playerInfo.face.parts.Count == 0)
			{
				avatarData.SetDefaultAvatarData(sexByHeroId, bClearCloth: false);
			}
			this.avatarData = avatarData.Freeze();
		}
		if (info.mountBaseInfo != null && mountData.mountGuid == info.mountBaseInfo.guid)
		{
			mountSkinId = (int)info.mountBaseInfo.wearSkinId;
		}
		if (info.petBaseInfo != null && mainControlFormationHero != null && mainControlFormationHero.createData.petGuid == info.petBaseInfo.guid)
		{
			int petSkinId = mainControlFormationHero.createData.petSkinId;
			int wearSkinId = (int)info.petBaseInfo.wearSkinId;
			mainControlFormationHero.createData.petSkinId = wearSkinId;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerPetSkinRefresh, VarList.Get() < petSkinId < wearSkinId);
		}
		if (info.mount != null)
		{
			mountUuid = info.mount.mountUid;
			Lens.Gameplay.UI.PetData pet = AzurWorld.playerMgr.myPlayerData.petData.GetPet(info.mount.mountUid);
			if (pet != null)
			{
				mountData.mountSkinId = (int)pet.wearSkinId;
			}
			mountStatus = (WorldMapPlayerMountStatusType)info.mount.mountStatus;
		}
		if (info.hero != null)
		{
			bool num = mainControlFormationHero == null || mainControlFormationHero.heroGuid != info.hero.guid;
			if (!formationHeroes.ContainsKey(info.hero.guid))
			{
				formationHeroes.Add(info.hero.guid, new OtherPlayerFormationHero(playerId, info.hero.guid));
			}
			OtherPlayerFormationHero otherPlayerFormationHero = formationHeroes.get_Item(info.hero.guid);
			HeroCreateData createData = otherPlayerFormationHero.createData;
			HeroCreateData data = new HeroCreateData();
			MyPlayerHelper.GetHeroCreateDataByGuid(info.hero.guid, ref data);
			if (GameUtil.IsMainHero(data.heroConfigId))
			{
				data.avatarData = this.avatarData;
			}
			else
			{
				data.avatarData = null;
			}
			data.clothingId = ((info.hero.ShouldSerializeHeroSkin() && info.hero.heroSkin != 0) ? ((int)info.hero.heroSkin) : AzurWorld.heroMgr.GetUsingClothingId(info.hero.guid, data.heroConfigId));
			if (info.playerInfo.moves.Count > 0)
			{
				data.position = info.playerInfo.moves.get_Item(0).pos.ToClientPos();
				data.rotation = Quaternion.Euler(info.playerInfo.moves.get_Item(0).angle.ToClientRot());
			}
			if (info.hero.petId == 0L)
			{
				data.petGuid = 0uL;
				data.petSkinId = 0;
			}
			else if (info.petBaseInfo != null)
			{
				data.petGuid = info.petBaseInfo.guid;
				data.petConfigId = (int)info.petBaseInfo.configId;
				data.petSkinId = (int)info.petBaseInfo.wearSkinId;
			}
			else if (info.petFullAttr != null)
			{
				data.petGuid = info.petFullAttr.guid;
			}
			otherPlayerFormationHero.champData = HeroHelper.GetOtherHeroChampionData(info.hero.guid);
			if (num)
			{
				otherPlayerFormationHero.createData = data;
				if (IsHeroAppearanceChanged(createData, data))
				{
					otherPlayerFormationHero.Clear();
				}
				else if (IsPetAppearanceChanged(createData, data))
				{
					otherPlayerFormationHero.ClearPetEntity();
				}
				mainControlFormationHero = otherPlayerFormationHero;
			}
			else
			{
				HeroCreateData createData2 = mainControlFormationHero.createData;
				mainControlFormationHero.createData = data;
				bool flag = AzurWorld.playerMgr.GetPlayerUnit(playerId) != null;
				if (!flag && IsHeroAppearanceChanged(createData2, data))
				{
					otherPlayerFormationHero.Clear();
				}
				else if (!flag && IsPetAppearanceChanged(createData2, data))
				{
					otherPlayerFormationHero.ClearPetEntity();
				}
				AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnOtherPlayerHeroCreateDataRefresh, VarList.Get() < createData2 < mainControlFormationHero.createData);
			}
		}
		if (info.playerInfo.moves.Count > 0)
		{
			Vector3 vector = info.playerInfo.moves.get_Item(0).pos.ToClientPos();
			position = vector;
			rotation = Quaternion.Euler(info.playerInfo.moves.get_Item(0).angle.ToClientRot());
		}
	}

	public static bool IsHeroAppearanceChanged(HeroCreateData oldData, HeroCreateData newData)
	{
		if (oldData != null && newData != null)
		{
			if (oldData.heroConfigId == newData.heroConfigId && oldData.clothingId == newData.clothingId && (oldData.avatarData?.GetClothId() ?? 0) == (newData.avatarData?.GetClothId() ?? 0))
			{
				return (oldData.avatarData?.GetWeaponId() ?? 0) != (newData.avatarData?.GetWeaponId() ?? 0);
			}
			return true;
		}
		return false;
	}

	private static bool IsPetAppearanceChanged(HeroCreateData oldData, HeroCreateData newData)
	{
		if (oldData != null && newData != null)
		{
			if (oldData.petGuid == newData.petGuid && oldData.petConfigId == newData.petConfigId)
			{
				return oldData.petSkinId != newData.petSkinId;
			}
			return true;
		}
		return false;
	}
}
