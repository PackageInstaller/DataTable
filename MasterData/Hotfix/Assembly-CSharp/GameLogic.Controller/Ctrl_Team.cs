using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Team : UIController<TeamModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__AdjustTeam>(CallBack_AdjustTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RemmoveTeammate>(CallBack_RemoveTeammate);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SwipeTeam>(CallBack_SwipeTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Pop_CharacterFilter_UseSetting>(CallBack_UseSetting);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_ClickBuddySelect>(CallBack_ClickBuddySelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_ClickBuddyStanding>(CallBack_ClickBuddyStanding);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_SetState>(CallBack_SetTeamState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_SetSortType>(CallBack_SetTeamOrder);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_ClickBuddyLongPress>(CallBack_LongPress);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__AdjustTeam>(CallBack_AdjustTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RemmoveTeammate>(CallBack_RemoveTeammate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SwipeTeam>(CallBack_SwipeTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Pop_CharacterFilter_UseSetting>(CallBack_UseSetting);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_ClickBuddySelect>(CallBack_ClickBuddySelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_ClickBuddyStanding>(CallBack_ClickBuddyStanding);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_SetState>(CallBack_SetTeamState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_SetSortType>(CallBack_SetTeamOrder);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_ClickBuddyLongPress>(CallBack_LongPress);
	}

	public void RP_RequestBaseData()
	{
		Singleton<TipsManager>.Get().InitCharacterFilter();
		FlushData_RefreshDungeonInfo();
		FlushData_RefreshCurrentTeam(auto: false);
		FlushData_RefreshDungeonGain();
		FlushData_RefreshSwitch();
	}

	public void RP_RequestFilter(Action<List<SortType>, List<string>> initAction)
	{
		List<string> list = new List<string>();
		List<SortType> list2 = new List<SortType>();
		if (Model.FilterData.Types != null)
		{
			foreach (SortType type in Model.FilterData.Types)
			{
				list2.Add(type);
				string item = string.Empty;
				switch (type)
				{
				case SortType.Level:
					item = GLMisc.GetSortTypeText(SortType.Level);
					break;
				case SortType.Star:
					item = Localization.Get("CS_AutoExportText139");
					break;
				}
				list.Add(item);
			}
		}
		initAction?.Invoke(list2, list);
	}

	public bool RP_isTeamChanged()
	{
		return Model.CheckAdjusted();
	}

	public void RP_RefreshTitle()
	{
		if (Model.DungeonData != null && (Model.DungeonType == EnumDungeonType.Main || Model.DungeonType == EnumDungeonType.Daily || Model.DungeonType == EnumDungeonType.Tower))
		{
			string text = string.Empty;
			if (Model.DungeonData.IsEclipseDungeon)
			{
				int currentEclipseLevel = Singleton<DungeonDataManager>.Get().GetCurrentEclipseLevel();
				int num = (Math.Max(0, currentEclipseLevel) + 1) * 10;
				text = string.Format(Localization.Get("UI_Eclipse_DepthCurrentFmt"), num);
			}
			else
			{
				string[] array = Model.DungeonData.name.Split('|');
				if (array.Length >= 1)
				{
					text = string.Format(array[0]);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
				Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitleContent>()?.Invoke(text, Name_UI.UI_Team);
			}
		}
		else if (Model.RogueData != null && Model.DungeonType == EnumDungeonType.Rogue)
		{
			string context = string.Format(Model.RogueData.Name);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitleContent>()?.Invoke(context, Name_UI.UI_Team);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_SetTeam", Name_UI.UI_Team);
		}
	}

	public void RP_BackRefreshUI()
	{
		FlushData_RefreshCurrentTeam(auto: false);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSelectList>()?.Invoke(Model.ListFilted, Model.ListLocked, Model.ListUsed, show: true);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
	}

	public void RP_SwitchTeam(int slot)
	{
		if (Model.CheckTeamEmpty())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_CantEmpty",
				string.Empty
			});
		}
		else if (Model.CheckAdjusted())
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_Team_NotSave"), Localization.Get("UI_Common_Notice"), () =>
			{
				Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
				if (team != null)
				{
					Buddy[] array = new Buddy[TeamSystem.TEAM_COUNT_MAX];
					int num = 0;
					for (int i = 0; i < Model.Standings.Length; i++)
					{
						if (Model.Standings[i] != null && num < array.Length)
						{
							array[num] = Model.Standings[i];
							num++;
						}
					}
					team.Refresh(array);
					int dungeonId = (team.IsLimited ? Model.DungeonId : 0);
					Singleton<TeamManager>.Get().Proto_SetTeam(team.ID, team.GetTeamName(), dungeonId, team.Standings, () =>
					{
						FlushData_SwitchTeam(slot);
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							"UI_Team_SetSuccess",
							string.Empty
						});
					}, () =>
					{
						FlushData_SwitchTeam(slot);
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							"UI_Team_SetFail",
							string.Empty
						});
					});
				}
			}, () =>
			{
				FlushData_SwitchTeam(slot);
			});
		}
		else
		{
			FlushData_SwitchTeam(slot);
		}
	}

	public void RP_SwitchPre()
	{
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		Model.OriIndex = team.ID;
		int num = Model.OriIndex - 1;
		if (num < 1)
		{
			num = TeamSystem.TEAMPOOL_COUNT_MAX;
		}
		else if (num > TeamSystem.TEAMPOOL_COUNT_MAX)
		{
			num = 1;
		}
		ESwipeDir dir = ESwipeDir.None;
		if (Model.OriIndex < num)
		{
			dir = ESwipeDir.Left;
		}
		else if (Model.OriIndex > num)
		{
			dir = ESwipeDir.Right;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SwipeTeammateList>()?.Invoke(dir, num);
	}

	public void RP_SwitchNext()
	{
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		Model.OriIndex = team.ID;
		int num = Model.OriIndex + 1;
		if (num < 1)
		{
			num = TeamSystem.TEAMPOOL_COUNT_MAX;
		}
		else if (num > TeamSystem.TEAMPOOL_COUNT_MAX)
		{
			num = 1;
		}
		ESwipeDir dir = ESwipeDir.None;
		if (Model.OriIndex < num)
		{
			dir = ESwipeDir.Left;
		}
		else if (Model.OriIndex > num)
		{
			dir = ESwipeDir.Right;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SwipeTeammateList>()?.Invoke(dir, num);
	}

	public void RP_SetTeamName(string teamName)
	{
		teamName = MonoSingleton<VGMain>.Get().CheckAndReplaceBlackWords(teamName);
		if (teamName.IndexOf('*') > -1 || teamName.IndexOf("\n") > -1 || teamName.IndexOf("<") > -1 || teamName.IndexOf("</") > -1 || teamName.IndexOf("[") > -1 || teamName.IndexOf("[-]") > -1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.TeamNameIllegal,
				string.Empty
			});
		}
		else if (teamName.Length > 12)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.TeamNameTooLong,
				string.Empty
			});
		}
		else if (teamName == string.Empty)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.TeamNameEmpty,
				string.Empty
			});
		}
		else
		{
			int current = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetCurrent();
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetTeam(current);
			Singleton<TeamManager>.Get().Proto_SetTeam(current, teamName, 0, team?.Standings, () =>
			{
			}, () =>
			{
			});
		}
	}

	public void RP_EnterTestDungeon(int dungeonId)
	{
		if (Model.CheckTeamEmpty())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_CantEmpty",
				string.Empty
			});
		}
		else if (Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId) == null)
		{
			CommonUI.ShowFloatText("未找到对应关卡配置ID: " + dungeonId);
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(dungeonId, EnumDungeonType.Test);
		}
	}

	public void RP_CheckElement()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDetails });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDetails_InitPanel>()?.Invoke(1, null);
	}

	public void RP_CheckEnv()
	{
		if (Model.DungeonType == EnumDungeonType.BountyEvent)
		{
			BountyEventModel model = Singleton<DataModelManager>.Get().GetModel<BountyEventModel>();
			if (model.ProtoData_BountyEvent == null || model.ProtoData_BountyEvent.traits == null || model.ProtoData_BountyEvent.traits.Length == 0)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Tips_DungeonEnvEmpty"));
				return;
			}
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_DungeonEnv });
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonEnv_RefreshBountyEnv>()?.Invoke(model.ProtoData_BountyEvent);
		}
		else if (Model.DungeonData == null || (string.IsNullOrEmpty(Model.DungeonData.startBuffGroupPlayer) && string.IsNullOrEmpty(Model.DungeonData.startBuffGroupMonster)))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Tips_DungeonEnvEmpty"));
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_DungeonEnv });
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonEnv_RefreshEnv>()?.Invoke(Model.DungeonData);
		}
	}

	public void RP_EnterDungeon()
	{
		if (Model.DungeonType == EnumDungeonType.Rogue)
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().RP_EnterRogue();
		}
		else if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			if (Singleton<AbyssManager>.Get().CheckExistUsedCharacter(Model.Standings, Model.AbyssStageData))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1004"));
				return;
			}
			bool flag = true;
			for (int i = 0; i < Model.Standings.Length; i++)
			{
				if (Model.Standings[i] != null)
				{
					flag = false;
				}
			}
			if (flag)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1005"));
				return;
			}
			Singleton<AbyssManager>.Get().SetCurrentStageData(Model.AbyssStageData);
			Singleton<AbyssManager>.Get().CreateAbyssTeam(Model.AbyssStageData.DungeonId, Model.Standings);
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(Model.DungeonId, Model.DungeonType);
		}
		else if (Model.CheckTeamEmpty())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_CantEmpty",
				string.Empty
			});
		}
		else
		{
			EclipseRuntime.CommitPrepareBattle(Model.DungeonId, Model.DungeonType);
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(Model.DungeonId, Model.DungeonType);
		}
	}

	public void RP_SaveAdjust(Action finish = null, bool auto = false)
	{
		if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			finish?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchTeam>()?.Invoke();
			return;
		}
		if (Model.DungeonType == EnumDungeonType.Rotation)
		{
			finish?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateChallengeDetail_AdjustTeam>()?.Invoke(Model.Standings);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Team });
			return;
		}
		if (Model.CheckTeamEmpty())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_CantEmpty",
				string.Empty
			});
			return;
		}
		if (Model.DungeonType == EnumDungeonType.Rogue)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueTeamSetting_ResetTeam>()?.Invoke(Model.Standings);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Team });
			return;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		if (team == null)
		{
			return;
		}
		Buddy[] array = new Buddy[TeamSystem.TEAM_COUNT_MAX];
		int num = 0;
		for (int i = 0; i < Model.Standings.Length; i++)
		{
			if (Model.Standings[i] != null && num < array.Length)
			{
				array[num] = Model.Standings[i];
				num++;
			}
		}
		team.Refresh(array);
		int dungeonId = (team.IsLimited ? Model.DungeonId : 0);
		Singleton<TeamManager>.Get().Proto_SetTeam(team.ID, team.GetTeamName(), dungeonId, team.Standings, () =>
		{
			Model.InitStandings();
			FlushData_RefreshDungeonGain();
			FlushData_RefreshCurrentTeam(auto);
			finish?.Invoke();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_SetSuccess",
				string.Empty
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchTeam>()?.Invoke();
		}, () =>
		{
			finish?.Invoke();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Team_SetFail",
				string.Empty
			});
		});
	}

	public void RP_CancelAdjust()
	{
		if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			RP_SaveAdjust(() =>
			{
				FlushData_BackPage();
			});
		}
		else if (Model.DungeonType == EnumDungeonType.Rotation)
		{
			RP_SaveAdjust();
		}
		else if (Model.CheckAdjusted())
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_Team_NotSave"), Localization.Get("UI_Common_Notice"), () =>
			{
				RP_SaveAdjust(() =>
				{
					FlushData_BackPage();
				});
			}, () =>
			{
				Model.InitStandings();
				if (Model.DungeonType == EnumDungeonType.Rogue)
				{
					CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
					if (Model.Standings != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = new CompTeammateData(Model.Standings[i], i == 0, TeammateState.Common);
						}
					}
					float teamLevel = GLMisc.GetTeamLevel(array);
					bool reach = true;
					bool weak = true;
					List<int> listWeak = new List<int>();
					if (Model.RogueData != null)
					{
						listWeak = Model.RogueData.DungeonWeak;
						if ((float)Model.RogueData.SuggestLevel > teamLevel)
						{
							reach = false;
						}
						weak = GLMisc.GetTeamWeakAdapted(array, Model.RogueData);
					}
					Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array, listWeak, reach, weak, auto: false);
				}
				else
				{
					FlushData_RefreshSelectList();
					CompTeammateData[] array2 = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
					Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
					if (team?.Standings != null)
					{
						for (int j = 0; j < array2.Length; j++)
						{
							TeammateState teammateState = team.GetTeammateState(j);
							array2[j] = new CompTeammateData(team.Standings[j], j == 0, teammateState);
						}
					}
					float teamLevel2 = GLMisc.GetTeamLevel(array2);
					bool reach2 = true;
					bool weak2 = true;
					List<int> listWeak2 = new List<int>();
					if (Model.DungeonData != null)
					{
						listWeak2 = Model.DungeonData.DungeonWeak;
						if ((float)Model.DungeonData.GetRecommendPlayerLevel > teamLevel2)
						{
							reach2 = false;
						}
						weak2 = GLMisc.GetTeamWeakAdapted(array2, Model.DungeonData);
					}
					Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array2, listWeak2, reach2, weak2, auto: false);
				}
				FlushData_BackPage();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_Team_SetFail",
					string.Empty
				});
			});
		}
		else
		{
			FlushData_BackPage();
		}
	}

	public void RP_OpenFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(Model.FilterData);
	}

	public void RP_Order()
	{
		Model.FilterData.OuterSetOrder();
	}

	public void RP_AutoAdjust()
	{
		Model.AutoAdjustStandings();
		RP_SaveAdjust(null, auto: true);
	}

	public void RP_ClearCache()
	{
		Model.Reset();
	}

	private void CallBack_AdjustTeam(bool direct)
	{
		Model.Select = null;
		Model.FilterData.Reset();
		FlushData_RefreshSelectList();
		Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.DungeonId);
		if (Model.DungeonType == EnumDungeonType.Rogue)
		{
			CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
			if (Model.Standings != null)
			{
				for (int i = 0; i < Model.Standings.Length; i++)
				{
					array[i] = new CompTeammateData(Model.Standings[i], i == 0, TeammateState.Common);
				}
			}
			List<int> listWeak = new List<int>();
			if (Model.RogueData != null)
			{
				listWeak = Model.RogueData.DungeonWeak;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateAdjustTeam>()?.Invoke(array, listWeak);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_OpenAdjustPage>()?.Invoke(direct, limited: true);
			return;
		}
		if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			CompTeammateData[] array2 = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
			if (Model.Standings != null)
			{
				for (int j = 0; j < Model.Standings.Length; j++)
				{
					array2[j] = new CompTeammateData(Model.Standings[j], j == 0, TeammateState.Common);
				}
			}
			List<int> listWeak2 = new List<int>();
			if (Model.DungeonData != null)
			{
				listWeak2 = Model.DungeonData.DungeonWeak;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateAdjustTeam>()?.Invoke(array2, listWeak2);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_OpenAdjustPage>()?.Invoke(direct, limited: true);
			return;
		}
		if (Model.DungeonType == EnumDungeonType.Rotation)
		{
			CompTeammateData[] array3 = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
			if (Model.Standings != null)
			{
				for (int k = 0; k < Model.Standings.Length; k++)
				{
					array3[k] = new CompTeammateData(Model.Standings[k], k == 0, TeammateState.Common);
				}
			}
			List<int> listWeak3 = new List<int>();
			if (Model.DungeonData != null)
			{
				listWeak3 = Model.DungeonData.DungeonWeak;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateAdjustTeam>()?.Invoke(array3, listWeak3);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_OpenAdjustPage>()?.Invoke(direct, limited: true);
			return;
		}
		CompTeammateData[] array4 = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		if (team?.Standings != null)
		{
			for (int l = 0; l < array4.Length; l++)
			{
				TeammateState teammateState = team.GetTeammateState(l);
				array4[l] = new CompTeammateData(team.Standings[l], l == 0, teammateState);
			}
		}
		List<int> listWeak4 = new List<int>();
		if (Model.DungeonData != null)
		{
			listWeak4 = Model.DungeonData.DungeonWeak;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateAdjustTeam>()?.Invoke(array4, listWeak4);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_OpenAdjustPage>()?.Invoke(direct, team.IsLimited);
	}

	private void CallBack_RemoveTeammate(int buddyId)
	{
		Model.RemoveStandings(buddyId);
	}

	public void RP_ChangeTeam(int index)
	{
		GetBindModel();
		int num = index;
		if (num < 1)
		{
			num = TeamSystem.TEAMPOOL_COUNT_MAX;
		}
		else if (num > TeamSystem.TEAMPOOL_COUNT_MAX)
		{
			num = 1;
		}
		Singleton<TeamManager>.Get().Proto_TeamSelect(num, () =>
		{
			Model.InitStandings();
			FlushData_RefreshSwitch();
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current();
			CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
			if (team?.Standings != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					TeammateState teammateState = team.GetTeammateState(i);
					array[i] = new CompTeammateData(team.Standings[i], i == 0, teammateState);
				}
			}
			float teamLevel = GLMisc.GetTeamLevel(array);
			bool reach = true;
			bool weak = true;
			List<int> listWeak = new List<int>();
			if (Model.DungeonData != null)
			{
				if ((float)Model.DungeonData.GetRecommendPlayerLevel > teamLevel)
				{
					reach = false;
				}
				weak = GLMisc.GetTeamWeakAdapted(array, Model.DungeonData);
				if (Model.DungeonData != null)
				{
					listWeak = Model.DungeonData.DungeonWeak;
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array, listWeak, reach, weak, auto: false);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchTeam>()?.Invoke();
			FlushData_RefreshDungeonGain();
		}, () =>
		{
		});
	}

	private void CallBack_RefreshTeam()
	{
		FlushData_RefreshSwitch();
		FlushData_RefreshCurrentTeam(auto: false);
		FlushData_RefreshDungeonGain();
	}

	private void CallBack_SwipeTeam(ESwipeDir dir)
	{
		GetBindModel();
		int num = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetCurrent();
		switch (dir)
		{
		case ESwipeDir.Left:
			num++;
			break;
		case ESwipeDir.Right:
			num--;
			break;
		}
		if (num < 1)
		{
			num = TeamSystem.TEAMPOOL_COUNT_MAX;
		}
		else if (num > TeamSystem.TEAMPOOL_COUNT_MAX)
		{
			num = 1;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SwipeTeammateList>()?.Invoke(dir, num);
	}

	private void CallBack_UseSetting()
	{
		FlushData_RefreshSelectList();
	}

	private void CallBack_ClickBuddySelect(int buddyId)
	{
		if (buddyId == 0)
		{
			return;
		}
		if (Model.Select != null)
		{
			if (Model.Select.ID == buddyId)
			{
				Model.Select = null;
				FlushData_RefreshStandingsState();
				FlushData_RefreshSelectState();
			}
			return;
		}
		if (Model.CheckInTeam(buddyId) != -1)
		{
			Model.RemoveStandings(buddyId);
			FlushData_RefreshCurrentTeam(auto: false);
		}
		else
		{
			Buddy buddy = Model.GetBuddy(buddyId);
			if (Model.GetTeamEmpty() == -1)
			{
				if (Model.CheckCanAdjust())
				{
					Model.Select = buddy;
				}
				else
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
					{
						"UI_Team_CantAdjust",
						string.Empty
					});
				}
			}
			else
			{
				Model.AddStandings(buddy);
				FlushData_RefreshCurrentTeam(auto: false);
			}
		}
		FlushData_RefreshStandingsState();
		FlushData_RefreshSelectState();
	}

	private void CallBack_ClickBuddyStanding(int buddyId)
	{
		if (buddyId != 0)
		{
			if (Model.Select != null)
			{
				int index = Model.CheckInTeam(buddyId);
				Model.ReplaceStandings(index, Model.Select);
				Model.Select = null;
				FlushData_RefreshCurrentTeam(auto: false);
				FlushData_RefreshStandingsState();
				FlushData_RefreshSelectState();
			}
			else
			{
				Model.RemoveStandings(buddyId);
				FlushData_RefreshCurrentTeam(auto: false);
				FlushData_RefreshStandingsState();
				FlushData_RefreshSelectState();
			}
		}
	}

	private void CallBack_SetTeamState()
	{
		FlushData_RefreshSelectState();
	}

	private void CallBack_SetTeamOrder(SortType sortType, SortOrder order)
	{
		Model.FilterData.SetSortAndOrder(sortType, order);
	}

	private void CallBack_LongPress(int buddyId)
	{
		if (!Singleton<TutorialManager>.Get().IsAnyShowing() && Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId) != null)
		{
			GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
			if (model != null)
			{
				List<Buddy> list = new List<Buddy>();
				model.ResetOptionBuddy(list);
				list.Clear();
				model.Current = buddyId;
				HelperGotoUI.Go(2 + ";" + 0);
			}
		}
	}

	private void FlushData_RefreshDungeonInfo()
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.DungeonId);
		bool limited = Singleton<DungeonDataManager>.Get().IsLimitedDungeon(data);
		if (Model.DungeonType == EnumDungeonType.Main)
		{
			GameData_DungeonDrama data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(Model.DungeonId);
			if (data2 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateMainLineInfo>()?.Invoke(data, data2, limited);
				return;
			}
			GameData_DungeonDramaActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(Model.DungeonId);
			if (data3 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDramaActivityInfo>()?.Invoke(data, data3, limited);
			}
			else if (data != null && data.IsEclipseDungeon)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDailyActivityInfo>()?.Invoke(data, limited);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDramaActivityInfo>()?.Invoke(null, null, limited);
			}
		}
		else if (Model.DungeonType == EnumDungeonType.Daily)
		{
			Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(Model.DungeonId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDailyActivityInfo>()?.Invoke(data, limited);
		}
		else if (Model.DungeonType == EnumDungeonType.Tower)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDailyActivityInfo>()?.Invoke(data, limited);
		}
		else if (Model.DungeonType == EnumDungeonType.Rogue)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateRogueInfo>()?.Invoke(Model.RogueData);
		}
		else if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateAbyssInfo>()?.Invoke(Model.AbyssStageData);
		}
		else if (Model.DungeonType == EnumDungeonType.BountyEvent)
		{
			BountyEventModel model = Singleton<DataModelManager>.Get().GetModel<BountyEventModel>();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateBountyEventInfo>()?.Invoke(data, model.ProtoData_BountyEvent, limited);
		}
		else if (Model.DungeonType == EnumDungeonType.Rotation)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateRotationInfo>()?.Invoke(Model.RotationDungeonData);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateDailyActivityInfo>()?.Invoke(data, limited);
		}
	}

	private void FlushData_RefreshCurrentTeam(bool auto)
	{
		CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
		if (Model.DungeonType == EnumDungeonType.Rogue)
		{
			for (int i = 0; i < Model.Standings.Length; i++)
			{
				array[i] = new CompTeammateData(Model.Standings[i], i == 0, TeammateState.Common);
			}
			float teamLevel = GLMisc.GetTeamLevel(array);
			bool reach = true;
			bool weak = true;
			List<int> listWeak = new List<int>();
			if (Model.RogueData != null)
			{
				if ((float)Model.RogueData.SuggestLevel > teamLevel)
				{
					reach = false;
				}
				listWeak = Model.RogueData.DungeonWeak;
				weak = GLMisc.GetTeamWeakAdapted(array, Model.RogueData);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array, listWeak, reach, weak, auto);
			return;
		}
		if (Model.DungeonType == EnumDungeonType.Abyss)
		{
			for (int j = 0; j < Model.Standings.Length; j++)
			{
				array[j] = new CompTeammateData(Model.Standings[j], j == 0, TeammateState.Common);
			}
			float teamLevel2 = GLMisc.GetTeamLevel(array);
			bool reach2 = true;
			bool weak2 = true;
			List<int> listWeak2 = new List<int>();
			if (Model.DungeonData != null)
			{
				if ((float)Model.DungeonData.GetRecommendPlayerLevel > teamLevel2)
				{
					reach2 = false;
				}
				listWeak2 = Model.DungeonData.DungeonWeak;
				weak2 = GLMisc.GetTeamWeakAdapted(array, Model.DungeonData);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array, listWeak2, reach2, weak2, auto);
			return;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		if (team?.Standings != null)
		{
			for (int k = 0; k < array.Length; k++)
			{
				TeammateState teammateState = team.GetTeammateState(k);
				array[k] = new CompTeammateData(Model.Standings[k], k == 0, teammateState);
			}
		}
		float teamLevel3 = GLMisc.GetTeamLevel(array);
		bool reach3 = true;
		bool weak3 = true;
		List<int> listWeak3 = new List<int>();
		if (Model.DungeonData != null)
		{
			if ((float)Model.DungeonData.GetRecommendPlayerLevel > teamLevel3)
			{
				reach3 = false;
			}
			listWeak3 = Model.DungeonData.DungeonWeak;
			weak3 = GLMisc.GetTeamWeakAdapted(array, Model.DungeonData);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateTeam>()?.Invoke(array, listWeak3, reach3, weak3, auto);
	}

	private void FlushData_RefreshDungeonGain()
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.DungeonId);
		if (data == null)
		{
			return;
		}
		Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(data.ID);
		_ = string.Empty;
		GameData_BuffGroup data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(data.recommendAttributeBuffGroup);
		if (data2 == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(100);
		int[] buffID = data2.buffID;
		if (buffID != null)
		{
			for (int i = 0; i < buffID.Length; i++)
			{
				if (buffID[i] > 0)
				{
					GameData_Buff data3 = Singleton<DataHub>.Get().GetData<GameData_Buff>(buffID[i]);
					if (data3 != null)
					{
						stringBuilder.Append(GLMisc.GetDungeonGainDesc(data3));
					}
				}
			}
		}
		stringBuilder.ToString();
	}

	private void FlushData_RefreshSwitch()
	{
		int current = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetCurrent();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSwitch>()?.Invoke(current);
	}

	public void FlushData_RefreshSelectList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSelectList>()?.Invoke(Model.ListFilted, Model.ListLocked, Model.ListUsed, show: false);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
	}

	private void FlushData_RefreshStandingsState()
	{
		if (Model.Select != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateStandingsState>()?.Invoke(select: true);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateStandingsState>()?.Invoke(select: false);
		}
	}

	private void FlushData_RefreshSelectState()
	{
		if (Model.Select != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSelect>()?.Invoke(Model.Select);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateInTeam>()?.Invoke(Model.Standings);
		}
	}

	private void FlushData_SwitchTeam(int slot)
	{
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.DungeonId);
		Model.OriIndex = team.ID;
		ESwipeDir dir = ESwipeDir.None;
		if (Model.OriIndex < slot)
		{
			dir = ESwipeDir.Left;
		}
		else if (Model.OriIndex > slot)
		{
			dir = ESwipeDir.Right;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SwipeTeammateList>()?.Invoke(dir, slot);
	}

	private void FlushData_BackPage()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Team_BackPage>()?.Invoke();
	}
}
