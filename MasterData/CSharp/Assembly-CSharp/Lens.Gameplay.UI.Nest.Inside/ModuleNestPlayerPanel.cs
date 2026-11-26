using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestPlayerPanel : UIModule
{
	private const string M1 = "m1";

	private const string M2 = "m2";

	private const string M3 = "m3";

	private RectTransform m_m1;

	private RectTransform m_m2;

	private RectTransform m_m3;

	private ModuleNestPlayerInfo moduleP1;

	private ModuleNestPlayerInfo moduleP2;

	private ModuleNestPlayerInfo moduleP3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_m1 = bind.GetComponent<RectTransform>("m1");
		m_m2 = bind.GetComponent<RectTransform>("m2");
		m_m3 = bind.GetComponent<RectTransform>("m3");
	}

	public override void Created()
	{
		moduleP1 = AddModuleMulti<ModuleNestPlayerInfo, GameObject>(this, m_m1.gameObject);
		moduleP2 = AddModuleMulti<ModuleNestPlayerInfo, GameObject>(this, m_m2.gameObject);
		moduleP3 = AddModuleMulti<ModuleNestPlayerInfo, GameObject>(this, m_m3.gameObject);
		InitPlayerList();
	}

	public void InitPlayerList()
	{
		if (!AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 0, out var data);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 1, out var data2);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 2, out var data3);
			List<MultTeamNumData> list = new List<MultTeamNumData> { data, data2, data3 };
			for (int i = 0; i < list.Count; i++)
			{
				MultTeamNumData multTeamNumData = list.get_Item(i);
				if (multTeamNumData != null)
				{
					int playerId = multTeamNumData.PlayerId;
					int heroIdByPlayerId = AzurWorld.KiboDuelSystemMgr.GetHeroIdByPlayerId((ulong)playerId);
					ModuleNestPlayerInfo.NestPlayerInfo data4 = new ModuleNestPlayerInfo.NestPlayerInfo
					{
						playerId = (ulong)playerId,
						heroId = heroIdByPlayerId,
						playerName = multTeamNumData.PlayerName,
						index = i
					};
					switch (i)
					{
					case 0:
						moduleP1.InitData(data4);
						break;
					case 1:
						moduleP2.InitData(data4);
						break;
					case 2:
						moduleP3.InitData(data4);
						break;
					}
				}
			}
		}
		else
		{
			int heroIdByPlayerId2 = AzurWorld.KiboDuelSystemMgr.GetHeroIdByPlayerId(AzurWorld.playerMgr.myPlayerId);
			ModuleNestPlayerInfo.NestPlayerInfo data5 = new ModuleNestPlayerInfo.NestPlayerInfo
			{
				playerId = AzurWorld.playerMgr.myPlayerId,
				playerName = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName,
				heroId = heroIdByPlayerId2,
				index = 1
			};
			moduleP1.InitData(data5);
			foreach (KeyValuePair<ulong, CNestCoopNpcInfo> item in AzurWorld.KiboDuelSystemMgr.GetAllNestNpcInfo())
			{
				uint npc_id = item.Value.npc_id;
				ulong npc_guid = item.Value.npc_guid;
				int nestNpcPos = AzurWorld.KiboDuelSystemMgr.GetNestNpcPos(npc_id);
				int heroId = TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetData((int)npc_id).heroId;
				if (nestNpcPos != -1)
				{
					ModuleNestPlayerInfo.NestPlayerInfo data6 = new ModuleNestPlayerInfo.NestPlayerInfo
					{
						playerName = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId).name.value,
						heroId = heroId,
						index = nestNpcPos + 1,
						npcGuid = npc_guid
					};
					if (nestNpcPos == 1)
					{
						moduleP2.InitData(data6);
					}
					if (nestNpcPos == 2)
					{
						moduleP3.InitData(data6);
					}
				}
			}
		}
		List<(string, string)> list2 = new List<(string, string)>
		{
			("1P", "#384BA0"),
			("2P", "#9B613F"),
			("3P", "#00735A")
		};
		for (int j = 0; j < 3; j++)
		{
			switch (j)
			{
			case 0:
				moduleP1.InitView(list2.get_Item(j).Item1, list2.get_Item(j).Item2);
				break;
			case 1:
				moduleP2.InitView(list2.get_Item(j).Item1, list2.get_Item(j).Item2);
				break;
			case 2:
				moduleP3.InitView(list2.get_Item(j).Item1, list2.get_Item(j).Item2);
				break;
			}
		}
	}
}
