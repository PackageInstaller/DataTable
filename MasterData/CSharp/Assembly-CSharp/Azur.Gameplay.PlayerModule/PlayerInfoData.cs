using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerInfoData : IStoreData<PlayerBasicInfo>
{
	public uint id;

	public int zoneId;

	public string playerName;

	public EPlayerSexType sex;

	public int level;

	public int offlineTime;

	public int onlineTime;

	public bool isBusy;

	public PlayerSimpleModData modData = new PlayerSimpleModData();

	public PlayerDecorateData decoData = new PlayerDecorateData();

	public string playerSign;

	public int registrationTime;

	public int exp;

	public PlayerDisplayInfo displayInfo = new PlayerDisplayInfo();

	public uint preffixTitle;

	public uint suffixTitle;

	public string head;

	public uint lastChangeNameTime;

	public PlayerBirthday birthday = new PlayerBirthday();

	public uint worldTime;

	public HeroSendGiftInfo giftInfo = new HeroSendGiftInfo();

	public bool isNewPlayer;

	public Dictionary<int, int> decorates = new Dictionary<int, int>();

	public List<DungeonUnlock> dungeonUnlocks;

	public void Populate(PlayerBasicInfo basicInfo)
	{
		if (basicInfo != null)
		{
			if (basicInfo.ShouldSerializeId() && basicInfo.id != 0)
			{
				id = basicInfo.id;
			}
			if (basicInfo.ShouldSerializeZoneId() && basicInfo.zoneId != 0)
			{
				zoneId = (int)basicInfo.zoneId;
			}
			if (basicInfo.ShouldSerializeName() && !string.IsNullOrEmpty(Encoding.UTF8.GetString(basicInfo.name)))
			{
				playerName = Encoding.UTF8.GetString(basicInfo.name);
			}
			if (basicInfo.ShouldSerializeSex() && basicInfo.sex != 0)
			{
				sex = (EPlayerSexType)basicInfo.sex;
			}
			if (basicInfo.ShouldSerializeLv() && basicInfo.lv != 0)
			{
				int value = level;
				level = (int)basicInfo.lv;
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.ERefreshPlayerLevelEvent, VarList.Get().AddInt(value));
			}
			if (basicInfo.ShouldSerializeOfflinetm() && basicInfo.offlinetm != 0)
			{
				offlineTime = (int)basicInfo.offlinetm;
			}
			if (basicInfo.ShouldSerializeOnlinetm() && basicInfo.onlinetm != 0)
			{
				onlineTime = (int)basicInfo.onlinetm;
			}
			if (basicInfo.ShouldSerializeIsBusy())
			{
				isBusy = basicInfo.isBusy;
			}
			if (basicInfo.wardrobe != null)
			{
				modData.Populate(basicInfo.wardrobe);
			}
			if (basicInfo.clothesInfo != null)
			{
				decoData.Populate(basicInfo.clothesInfo);
			}
			if (basicInfo.ShouldSerializeSign() && !string.IsNullOrEmpty(Encoding.UTF8.GetString(basicInfo.sign)))
			{
				playerSign = Encoding.UTF8.GetString(basicInfo.sign);
			}
			if (basicInfo.ShouldSerializeRegtm() && basicInfo.regtm != 0)
			{
				registrationTime = basicInfo.regtm;
			}
			if (basicInfo.ShouldSerializeExp())
			{
				exp = basicInfo.exp;
			}
			if (basicInfo.info != null)
			{
				displayInfo.Populate(basicInfo.info);
			}
			if (basicInfo.ShouldSerializePreffixTitle() && basicInfo.preffixTitle != 0)
			{
				preffixTitle = basicInfo.preffixTitle;
			}
			if (basicInfo.ShouldSerializeSuffixTitle() && basicInfo.suffixTitle != 0)
			{
				suffixTitle = basicInfo.suffixTitle;
			}
			if (basicInfo.ShouldSerializeLittleAvatar() && !string.IsNullOrEmpty(Encoding.UTF8.GetString(basicInfo.littleAvatar)))
			{
				head = Encoding.UTF8.GetString(basicInfo.littleAvatar);
			}
			if (basicInfo.ShouldSerializeLastChangeNameTime() && basicInfo.lastChangeNameTime != 0)
			{
				lastChangeNameTime = basicInfo.lastChangeNameTime;
			}
			if (basicInfo.birthday != null)
			{
				birthday.Populate(basicInfo.birthday);
			}
			if (basicInfo.ShouldSerializeWorldTime() && basicInfo.worldTime != 0)
			{
				worldTime = basicInfo.worldTime;
			}
			if (basicInfo.ShouldSerializeIsCreated())
			{
				isNewPlayer = !basicInfo.isCreated;
			}
			List<DungeonUnlock> dungeonUnlockLists = basicInfo.dungeonUnlockLists;
			if (dungeonUnlockLists != null && dungeonUnlockLists.Count > 0)
			{
				dungeonUnlocks = basicInfo.dungeonUnlockLists;
			}
		}
	}

	public void PopulatePlayerId(uint playerId)
	{
		id = playerId;
	}

	public void PopulatePlayerName(string name)
	{
		playerName = name;
	}

	public void PopulatePlayerSign(string sign)
	{
		playerSign = sign;
	}

	public void Clear()
	{
		id = 0u;
		zoneId = 0;
		playerName = string.Empty;
		sex = (EPlayerSexType)0;
		level = 0;
		offlineTime = 0;
		onlineTime = 0;
		isBusy = false;
		modData.Clear();
		decoData.Clear();
		playerSign = string.Empty;
		registrationTime = 0;
		exp = 0;
		displayInfo.Clear();
		preffixTitle = 0u;
		suffixTitle = 0u;
		head = string.Empty;
		lastChangeNameTime = 0u;
		birthday.Clear();
		worldTime = 0u;
	}
}
