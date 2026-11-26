using System.Collections.Generic;
using Lens.Framework.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageNestCoopStatistics")]
public class PageNestCoopStatistics : Page
{
	private string BTN_CLOSE = "closeBtn";

	private string MODULE1 = "module01";

	private string MODULE2 = "module02";

	private string MODULE3 = "module03";

	private Dictionary<int, ModuleNestCoopStatistics> allStatisticsList = new Dictionary<int, ModuleNestCoopStatistics>();

	private LButton btnClose;

	public override void Created()
	{
		BindComponents();
	}

	private void BindComponents()
	{
		allStatisticsList.Clear();
		btnClose = bind.GetComponent<LButton>(BTN_CLOSE);
		ModuleNestCoopStatistics value = AddModuleMulti<ModuleNestCoopStatistics, GameObject>(this, bind.GetComponent<RectTransform>(MODULE1).gameObject);
		ModuleNestCoopStatistics value2 = AddModuleMulti<ModuleNestCoopStatistics, GameObject>(this, bind.GetComponent<RectTransform>(MODULE2).gameObject);
		ModuleNestCoopStatistics value3 = AddModuleMulti<ModuleNestCoopStatistics, GameObject>(this, bind.GetComponent<RectTransform>(MODULE3).gameObject);
		allStatisticsList.set_Item(1, value);
		allStatisticsList.set_Item(2, value2);
		allStatisticsList.set_Item(3, value3);
	}

	public override void OnPreOpen()
	{
		InitData();
		GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Results_Chart");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AddListener();
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveListener();
	}

	private void AddListener()
	{
		btnClose.onClick.AddListener(() =>
		{
			UIManager.Close(name);
		});
	}

	private void RemoveListener()
	{
		btnClose.onClick.RemoveAllListeners();
	}

	private void InitData()
	{
		_ = AzurWorld.playerMgr.myPlayerId;
		List<PetStatisticsData> nestPetStatistics = AzurWorld.KiboDuelSystemMgr.GetNestPetStatistics();
		List<PetStatisticsData> list = new List<PetStatisticsData>();
		List<PetStatisticsData> list2 = new List<PetStatisticsData>();
		List<PetStatisticsData> list3 = new List<PetStatisticsData>();
		MultTeamNumData data = null;
		MultTeamNumData data2 = null;
		MultTeamNumData data3 = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		ulong num = 0uL;
		ulong num2 = 0uL;
		ulong num3 = 0uL;
		if (!AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 0, out data);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 1, out data2);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 2, out data3);
			if (data != null)
			{
				num = (ulong)data.PlayerId;
				text = data.PlayerName;
			}
			else
			{
				MatchTeamMemberData nestTeamMemberData = store.GetNestTeamMemberData(1);
				if (nestTeamMemberData != null)
				{
					num = nestTeamMemberData.pid;
					text = nestTeamMemberData.name;
				}
			}
			if (data2 != null)
			{
				num2 = (ulong)data2.PlayerId;
				text2 = data2.PlayerName;
			}
			else
			{
				MatchTeamMemberData nestTeamMemberData2 = store.GetNestTeamMemberData(2);
				if (nestTeamMemberData2 != null)
				{
					num2 = nestTeamMemberData2.pid;
					text2 = nestTeamMemberData2.name;
				}
			}
			if (data3 != null)
			{
				num3 = (ulong)data3.PlayerId;
				text3 = data3.PlayerName;
			}
			else
			{
				MatchTeamMemberData nestTeamMemberData3 = store.GetNestTeamMemberData(3);
				if (nestTeamMemberData3 != null)
				{
					num3 = nestTeamMemberData3.pid;
					text3 = nestTeamMemberData3.name;
				}
			}
		}
		else
		{
			num = AzurWorld.playerMgr.myPlayerId;
			text = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			AzurWorld.KiboDuelSystemMgr.GetNestNpcInfoByPos(2, out var _, out var npcGuid);
			AzurWorld.KiboDuelSystemMgr.GetNestNpcInfoByPos(3, out var _, out var npcGuid2);
			num2 = npcGuid;
			num3 = npcGuid2;
		}
		for (int i = 0; i < nestPetStatistics.Count; i++)
		{
			if (list.Count < 4 && nestPetStatistics.get_Item(i).ownerGuid == num)
			{
				list.Add(nestPetStatistics.get_Item(i));
			}
			if (list2.Count < 4 && nestPetStatistics.get_Item(i).ownerGuid == num2)
			{
				list2.Add(nestPetStatistics.get_Item(i));
			}
			if (list3.Count < 4 && nestPetStatistics.get_Item(i).ownerGuid == num3)
			{
				list3.Add(nestPetStatistics.get_Item(i));
			}
			if (list.Count >= 4 && list2.Count >= 4 && list3.Count >= 4)
			{
				break;
			}
		}
		if (!AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			allStatisticsList.get_Item(1).InitPlayerData(num, text, list);
			allStatisticsList.get_Item(2).InitPlayerData(num2, text2, list2);
			allStatisticsList.get_Item(3).InitPlayerData(num3, text3, list3);
		}
		else
		{
			allStatisticsList.get_Item(1).InitPlayerData(num, text, list);
			allStatisticsList.get_Item(2).InitNpcData(num2, list2);
			allStatisticsList.get_Item(3).InitNpcData(num3, list3);
		}
	}
}
