using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class MultiDungeonStore : BaseStore
{
	private List<BattleStatPlayerData> m_GlobalStatData = new List<BattleStatPlayerData>();

	private List<BattleStatPlayerData> m_BossStatData = new List<BattleStatPlayerData>();

	private Action m_DetailedStatsCallback;

	public void req_DetailedStats(Action onReceived = null)
	{
		m_DetailedStatsCallback = onReceived;
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignDetailedStats, null, null, isMask: false);
	}

	private void OnSyncDetailedStats(int errorCode, SCPlayerDetailedStatsSync rsp)
	{
		if (rsp != null)
		{
			rsp_SCPlayerDetailedStatsSync(rsp);
		}
	}

	public void rsp_SCPlayerDetailedStatsSync(SCPlayerDetailedStatsSync sync)
	{
		if (sync == null || sync.infoes.Count == 0)
		{
			return;
		}
		ClearDetailedStatsData();
		int num = 1;
		foreach (PlayerDetailedStatsInfo info in sync.infoes)
		{
			BattleStatPlayerData item = ConvertToBattleStatPlayerData(info, isBoss: false, sync.mvpPlayerId, num);
			m_GlobalStatData.Add(item);
			BattleStatPlayerData item2 = ConvertToBattleStatPlayerData(info, isBoss: true, sync.mvpPlayerId, num);
			m_BossStatData.Add(item2);
			num++;
		}
		m_DetailedStatsCallback?.Invoke();
		m_DetailedStatsCallback = null;
	}

	private BattleStatPlayerData ConvertToBattleStatPlayerData(PlayerDetailedStatsInfo info, bool isBoss, uint mvpPlayerId, int playerIndex)
	{
		BattleStatPlayerData battleStatPlayerData = ClassManager.Get<BattleStatPlayerData>();
		battleStatPlayerData.playerId = info.playerId;
		battleStatPlayerData.playerName = info.playerName;
		battleStatPlayerData.isMvp = info.playerId == mvpPlayerId;
		battleStatPlayerData.playerIndex = playerIndex;
		PetStore store = StoreManager.GetStore<PetStore>();
		foreach (HeroDetailedStatsInfo hero in info.heros)
		{
			BattleStatHeroData battleStatHeroData = ClassManager.Get<BattleStatHeroData>();
			if (hero.heroInfo != null)
			{
				battleStatHeroData.HeroGuid = hero.heroInfo.guid;
				battleStatHeroData.HeroId = (int)hero.heroInfo.configId;
				battleStatHeroData.HeroLevel = (int)hero.heroInfo.level;
				TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(battleStatHeroData.HeroId);
				bool flag = GameUtil.IsMainHero(battleStatHeroData.HeroId);
				if (data == null)
				{
					TDHeroInterim data2 = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(battleStatHeroData.HeroId);
					if (data2 != null)
					{
						flag = flag || data2.IsMainRoleType();
						data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data2.GetHeroId());
					}
				}
				battleStatHeroData.HeroName = ((data != null) ? data.name.ToString() : string.Empty);
				if (flag && !string.IsNullOrEmpty(info.playerName))
				{
					battleStatHeroData.HeroName = info.playerName;
				}
				if (isBoss)
				{
					battleStatHeroData.HeroDamage = hero.heroInfo.bossDmg;
					battleStatHeroData.HeroShield = hero.heroInfo.bossTakeDmg;
					battleStatHeroData.HeroHeal = hero.heroInfo.bossHeal;
				}
				else
				{
					battleStatHeroData.HeroDamage = hero.heroInfo.dmg;
					battleStatHeroData.HeroShield = hero.heroInfo.takeDmg;
					battleStatHeroData.HeroHeal = hero.heroInfo.heal;
				}
			}
			if (hero.kiboInfo != null)
			{
				battleStatHeroData.HasKibo = hero.kiboInfo.guid != 0;
				battleStatHeroData.KiboId = (int)hero.kiboInfo.configId;
				battleStatHeroData.KiboLevel = (int)hero.kiboInfo.level;
				TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(battleStatHeroData.KiboId);
				if (hero.kiboInfo.petName == null || hero.kiboInfo.petName.Length == 0)
				{
					battleStatHeroData.KiboName = ((data3 != null) ? data3.name.value : string.Empty);
					if (battleStatHeroData.HasKibo)
					{
						PetData petData = store?.GetPet(hero.kiboInfo.guid);
						if (petData != null && petData.configId == battleStatHeroData.KiboId)
						{
							string petName = petData.GetPetName();
							if (!string.IsNullOrEmpty(petName))
							{
								battleStatHeroData.KiboName = petName;
							}
						}
					}
				}
				else
				{
					battleStatHeroData.KiboName = Encoding.UTF8.GetString(hero.kiboInfo.petName);
				}
				battleStatHeroData.KiboIcon = ((data3 != null && data3.petIcon != null && data3.petIcon.Length != 0) ? data3.petIcon[0] : string.Empty);
				if (isBoss)
				{
					battleStatHeroData.KiboDamage = hero.kiboInfo.bossDmg;
					battleStatHeroData.KiboShield = hero.kiboInfo.bossTakeDmg;
					battleStatHeroData.KiboHeal = hero.kiboInfo.bossHeal;
				}
				else
				{
					battleStatHeroData.KiboDamage = hero.kiboInfo.dmg;
					battleStatHeroData.KiboShield = hero.kiboInfo.takeDmg;
					battleStatHeroData.KiboHeal = hero.kiboInfo.heal;
				}
			}
			battleStatPlayerData.Heroes.Add(battleStatHeroData);
		}
		return battleStatPlayerData;
	}

	public List<BattleStatPlayerData> GetGlobalStatData()
	{
		return m_GlobalStatData;
	}

	public List<BattleStatPlayerData> GetBossStatData()
	{
		return m_BossStatData;
	}

	public override void Initialize()
	{
		NetManager.AddListener<SCPlayerDetailedStatsSync>(CSProtoIDType.CSProtoMultiCampaignDetailedStats, OnSyncDetailedStats);
	}

	public override void Clear()
	{
		NetManager.RemoveListener<SCPlayerDetailedStatsSync>(CSProtoIDType.CSProtoMultiCampaignDetailedStats, OnSyncDetailedStats);
		ClearDetailedStatsData();
		m_DetailedStatsCallback = null;
	}

	public void ClearDetailedStatsData()
	{
		for (int i = 0; i < m_GlobalStatData.Count; i++)
		{
			ClassManager.Free(m_GlobalStatData.get_Item(i));
		}
		m_GlobalStatData.Clear();
		for (int j = 0; j < m_BossStatData.Count; j++)
		{
			ClassManager.Free(m_BossStatData.get_Item(j));
		}
		m_BossStatData.Clear();
	}

	public void ClearDetailedStatsCallback()
	{
		m_DetailedStatsCallback = null;
	}
}
