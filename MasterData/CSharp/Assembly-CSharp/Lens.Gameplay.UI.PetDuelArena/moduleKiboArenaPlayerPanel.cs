using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class moduleKiboArenaPlayerPanel : UIModule
{
	private const string INFO1 = "info1";

	private const string INFO2 = "info2";

	private RectTransform m_info1;

	private RectTransform m_info2;

	private ModuleKiboArenaPlayerInfo moduleP1;

	private ModuleKiboArenaPlayerInfo moduleP2;

	private int DuelId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_info1 = bind.GetComponent<RectTransform>("info1");
		m_info2 = bind.GetComponent<RectTransform>("info2");
	}

	public override void Created()
	{
		moduleP1 = AddModuleMulti<ModuleKiboArenaPlayerInfo, GameObject>(this, m_info1.gameObject);
		moduleP2 = AddModuleMulti<ModuleKiboArenaPlayerInfo, GameObject>(this, m_info2.gameObject);
		DuelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		InitPlayerList();
	}

	public void InitPlayerList()
	{
		List<KiboDuelPVPPlayerInfo> playerInfos = AzurWorld.KiboDuelArenaMgr.playerInfos;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		for (int i = 0; i < playerInfos.Count; i++)
		{
			KiboDuelPVPPlayerInfo kiboDuelPVPPlayerInfo = playerInfos.get_Item(i);
			if (kiboDuelPVPPlayerInfo == null)
			{
				continue;
			}
			ulong num = kiboDuelPVPPlayerInfo.playerId;
			bool isRobot = kiboDuelPVPPlayerInfo.isRobot;
			bool flag = store.npcNestPetDict.ContainsKey(num);
			string text = string.Empty;
			string npcIcon = string.Empty;
			if (flag)
			{
				text = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(DuelId).worldSpawnerId).name.value;
				string[] npcIcon2 = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(DuelId).npcIcon;
				if (npcIcon2 != null && npcIcon2.Length != 0)
				{
					npcIcon = npcIcon2[0];
				}
			}
			if (isRobot)
			{
				string[] npcIcon3 = TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetData((int)kiboDuelPVPPlayerInfo.robotId).npcIcon;
				if (npcIcon3 != null && npcIcon3.Length != 0)
				{
					npcIcon = npcIcon3[0];
				}
			}
			ModuleKiboArenaPlayerInfo.KiboArenaPlayerInfo data = new ModuleKiboArenaPlayerInfo.KiboArenaPlayerInfo
			{
				playerId = num,
				heroId = (int)kiboDuelPVPPlayerInfo.attr.heroInfo.heroConfId,
				playerName = ((flag && !isRobot) ? text : kiboDuelPVPPlayerInfo.name),
				isNpc = store.npcNestPetDict.ContainsKey(num),
				isRobot = kiboDuelPVPPlayerInfo.isRobot,
				NpcIcon = npcIcon,
				index = i
			};
			if (num == AzurWorld.playerMgr.myPlayerId)
			{
				moduleP1.InitData(data, isSelf: true);
			}
			else
			{
				moduleP2.InitData(data, isSelf: false);
			}
		}
		List<(string, string)> list = new List<(string, string)>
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
				moduleP1.InitView(list.get_Item(j).Item1, list.get_Item(j).Item2);
				break;
			case 1:
				moduleP2.InitView(list.get_Item(j).Item1, list.get_Item(j).Item2);
				break;
			}
		}
	}
}
