using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_AbyssArea : UIController<AbyssAreaModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestMapData()
	{
	}

	public void RequestAreaData()
	{
	}

	public void ResumeAbyssArea()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssArea });
		FlushData_RefreshAbyssArea();
	}

	public void RequestPre()
	{
		Model.SetRank(Model.Rank - 1);
		FlushData_RefreshAbyssArea();
	}

	public void RequestNext()
	{
		Model.SetRank(Model.Rank + 1);
		FlushData_RefreshAbyssArea();
	}

	public void RP_EnterAbyssArea(int chapterId)
	{
		int seasonId = Singleton<AbyssManager>.Get().GetSeasonId();
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			int rank = abyssSeasonInfo.rank + 1;
			if (Singleton<AbyssManager>.Get().GetAbyssChapterState(seasonId, chapterId, rank, abyssSeasonInfo.level) == AbyssAreaState.Lock)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_Activity_NotOpen"));
				return;
			}
			Model.SetRank(rank);
			ResumeAbyssArea();
		}
	}

	public void RP_OpenEntrancePop(GameData_AbyssStage data)
	{
		if (data != null)
		{
			int pre_stage = data.pre_stage;
			GameData_AbyssStage data2 = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(pre_stage);
			if (data2 != null && !Singleton<AbyssManager>.Get().CheckAbyssAreaPass(pre_stage))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UINode_Collection_LockText2", "[FF8560]" + Localization.Get("UI_AbyssAreaText" + data2.Area) + "[-]"));
				return;
			}
			Model.SetGamedata_AbyssStage(data);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssAreaEntrancePop });
			FlushData_RefreshEntrancePop();
		}
	}

	public void RP_BossInfo()
	{
		if (Model.GameData_AbyssStage == null)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.GameData_AbyssStage.DungeonId);
		if (data == null)
		{
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
		string[] array = data.monstGroup.Split('|');
		List<GameData_DungeonEnemy> list = new List<GameData_DungeonEnemy>();
		GameData_DungeonEnemy enemyData = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var result))
			{
				continue;
			}
			GameData_DungeonEnemy data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
			if (data2 != null)
			{
				list.Add(data2);
				if (data2.type == 4)
				{
					enemyData = data2;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_EnemyInfo>()?.Invoke(list);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(enemyData);
	}

	public void RP_ShowClearScorePanel()
	{
		if (Singleton<AbyssManager>.Get().GetAbyssDungeonInfo(Model.GameData_AbyssStage.ID).score != 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssClearScore });
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssClearScore_RefreshPanel>()?.Invoke(Model.GameData_AbyssStage);
		}
		else
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_AbyssAreaEntrancePopText5"));
		}
	}

	public void RP_ClearScore()
	{
		Singleton<AbyssManager>.Get().protoData_Abyss_chapterReset(new List<int> { Model.GameData_AbyssStage.ID }, () =>
		{
			FlushData_RefreshAbyssArea();
			FlushData_RefreshEntrancePop();
		});
	}

	public void RP_Prepare()
	{
		if (Model.GameData_AbyssStage != null)
		{
			bool flag = false;
			int in_csvId = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId) > 0)
			{
				flag = true;
			}
			if (flag | (Singleton<AbyssManager>.Get().Times > 0))
			{
				Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.GameData_AbyssStage);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_Abyss_CantEnter"));
			}
		}
	}

	public void RP_ShowDungeonTeamInfo()
	{
		if (Model.GameData_AbyssStage != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssAreaRank });
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaRank_RefreshData>()?.Invoke(EnumRankType.Abyss);
		}
	}

	public void RP_ShowEnemyInfo()
	{
		if (Model.GameData_AbyssStage != null)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.GameData_AbyssStage.DungeonId);
			if (data != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(data);
			}
		}
	}

	public void RP_ShowEffectView()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssEffect });
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(abyssSeasonData.EffectName, abyssSeasonData.EffectDesc);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(string.Empty, string.Empty);
		}
	}

	private void FlushData_RefreshEntrancePop()
	{
		ProtoData_NewAbyss_StageRecord abyssDungeonInfo = Singleton<AbyssManager>.Get().GetAbyssDungeonInfo(Model.GameData_AbyssStage.ID);
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaEntrancePop_InitPop>()?.Invoke(Model.GameData_AbyssStage, abyssDungeonInfo);
	}

	private void FlushData_RefreshAbyssArea()
	{
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			List<GameData_AbyssStage> abyssStages = DataMisc.GetAbyssStages(Model.SeasonId, Model.Rank);
			List<ProtoData_NewAbyss_StageRecord> list = new List<ProtoData_NewAbyss_StageRecord>();
			for (int i = 0; i < abyssStages.Count; i++)
			{
				ProtoData_NewAbyss_StageRecord abyssDungeonInfo = Singleton<AbyssManager>.Get().GetAbyssDungeonInfo(abyssStages.get_Item(i).ID);
				list.Add(abyssDungeonInfo);
			}
			GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(Model.Rank);
			Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssRank> _);
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssArea_RefreshArea>()?.Invoke(Mathf.Min(abyssSeasonInfo.rank + 1, GlobalConfig.ABYSS_RANK_MAX), data, abyssStages, list, Model.Rank);
		}
	}
}
