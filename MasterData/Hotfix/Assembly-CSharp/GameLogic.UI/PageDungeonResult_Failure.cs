using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class PageDungeonResult_Failure : MonoBehaviour
{
	public static readonly int CHARACTER_INTENSITY_COUNT = 3;

	[Header("Animator")]
	public Animator anim;

	[Header("失败特效")]
	public GameObject uiObj_effect;

	[Header("推荐等级")]
	public UILabel label_level;

	[Header("按钮组")]
	public UIGrid grid_btns;

	public Transform trans_quit;

	public Transform trans_team;

	public Transform trans_retry;

	public UI2DSprite sprite_quit;

	public UIGrid WeakGrid;

	public GameObject uiObj_noWeak;

	public UILayoutTable TipLayout;

	public GameObject uiObj_intens;

	public GameObject uiObj_inst;

	[Header("强度")]
	public UIGrid uiGrid_intens;

	public GameObject[] arrObj_intens = new GameObject[CHARACTER_INTENSITY_COUNT];

	public UI2DSprite[] arrSprite_ring = new UI2DSprite[CHARACTER_INTENSITY_COUNT];

	public UI2DSprite[] arrSprite_icon = new UI2DSprite[CHARACTER_INTENSITY_COUNT];

	public UILabel[] arrLabel_key = new UILabel[CHARACTER_INTENSITY_COUNT];

	public UILabel[] arrLabel_value = new UILabel[CHARACTER_INTENSITY_COUNT];

	private List<DungeonFailResult> _listTips = new List<DungeonFailResult>();

	private Ctrl_DungeonResult _ctrl_result;

	public void Init()
	{
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		_listTips.Clear();
		GLMisc.SetActive(uiObj_effect, in_enable: false);
		GLMisc.SetActive(gameObject, in_enable: true);
		RefreshRecommendLevel();
		RefreshWeak();
		RefreshEnv();
		RefreshIntensity();
		RefreshTip();
		RefreshBtns();
		anim.SetBool("Show", value: true);
	}

	private void RefreshRecommendLevel()
	{
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		if (dungeonInfo == null)
		{
			return;
		}
		int num = 0;
		if (dungeonInfo.subType == 14)
		{
			GameData_Rogue rougeGameData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().GetRougeGameData();
			if (rougeGameData != null)
			{
				num = rougeGameData.SuggestLevel;
			}
		}
		else if (dungeonInfo.subType == 16)
		{
			ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
			if (currentBountyEvent != null)
			{
				GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(currentBountyEvent.wantedId);
				if (data != null)
				{
					int level = Singleton<PlayerManager>.Get().Master.Level;
					GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data.OutputType, level);
					if (wantedDifficultyReward != null)
					{
						num = DataMisc.GetWantedDifficultyGradeLevel(wantedDifficultyReward, currentBountyEvent.grade);
					}
				}
			}
		}
		else
		{
			num = dungeonInfo.GetRecommendPlayerLevel;
		}
		TeamModel model = Singleton<DataModelManager>.Get().GetModel<TeamModel>();
		CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
		if (model.DungeonType == EnumDungeonType.Rogue)
		{
			for (int i = 0; i < model.Standings.Length; i++)
			{
				array[i] = new CompTeammateData(model.Standings[i], i == 0, TeammateState.Common);
			}
		}
		else
		{
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(model.DungeonId);
			if (team?.Standings != null)
			{
				for (int j = 0; j < array.Length; j++)
				{
					TeammateState teammateState = team.GetTeammateState(j);
					array[j] = new CompTeammateData(model.Standings[j], j == 0, teammateState);
				}
			}
		}
		float teamLevel = GLMisc.GetTeamLevel(array);
		label_level.text = num.ToString();
		label_level.color = ((teamLevel >= (float)num) ? CommonColor.C_FFFFFF : CommonColor.C_FF0000);
	}

	private void RefreshWeak()
	{
		GLMisc.HideAllChild(WeakGrid.transform);
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		if (dungeonInfo == null)
		{
			return;
		}
		List<int> list = null;
		if (dungeonInfo.subType == 14)
		{
			GameData_Rogue gameData_Rogue = Singleton<RogueManager>.Get().GetGameData_Rogue();
			if (gameData_Rogue != null)
			{
				list = gameData_Rogue.DungeonWeak;
			}
		}
		else
		{
			list = dungeonInfo.DungeonWeak;
		}
		Transform child = GLMisc.GetChild(WeakGrid.transform, "item");
		if (list != null && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(WeakGrid.transform, i.ToString(), child);
				GLMisc.SetActive(childWithClone, in_enable: true);
				UI2DSprite uiSprite = GLMisc.GetChild(childWithClone, "sprite_icon").gameObject.SafeAddComponent<UI2DSprite>();
				Color elementColor = CommonColor.GetElementColor(list.get_Item(i));
				GLMisc.SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + list.get_Item(i)));
				GLMisc.SetColor(uiSprite, elementColor);
			}
			GLMisc.SetActive(uiObj_noWeak, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_noWeak, in_enable: true);
		}
	}

	private void RefreshEnv()
	{
	}

	private void RefreshIntensity()
	{
		bool flag = true;
		float[] recommendIntensity = _ctrl_result.GetRecommendIntensity();
		float[] array = new float[CHARACTER_INTENSITY_COUNT];
		array[0] = ((recommendIntensity[0] > 0f) ? (_ctrl_result.GetBuddyIntensity() / recommendIntensity[0]) : 1f);
		if (array[0] < 1f)
		{
			flag = false;
		}
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_Core))
		{
			array[1] = ((recommendIntensity[1] > 0f) ? (_ctrl_result.GetCoreIntensity() / recommendIntensity[1]) : 1f);
			if (array[1] < 1f)
			{
				flag = false;
			}
		}
		else
		{
			array[1] = -1f;
		}
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Suit))
		{
			array[2] = ((recommendIntensity[2] > 0f) ? (_ctrl_result.GetSuitIntensity() / recommendIntensity[2]) : 1f);
			if (array[2] < 1f)
			{
				flag = false;
			}
		}
		else
		{
			array[2] = -1f;
		}
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		if (dungeonInfo != null && dungeonInfo.subType == 16)
		{
			flag = true;
		}
		if (flag)
		{
			GLMisc.SetActive(uiObj_intens, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_intens, in_enable: true);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] >= 0f)
			{
				GLMisc.SetActive(arrObj_intens[i], in_enable: true);
				if (array[i] >= GlobalConfig.DungeonFailResultIntensity.get_Item(1))
				{
					arrSprite_ring[i].color = CommonColor.C_D0FF95;
					arrSprite_icon[i].color = CommonColor.C_D0FF95;
					arrLabel_key[i].color = CommonColor.C_D0FF95;
					arrLabel_value[i].color = CommonColor.C_D0FF95;
				}
				else if (array[i] >= GlobalConfig.DungeonFailResultIntensity.get_Item(0))
				{
					arrSprite_ring[i].color = CommonColor.C_FFFFFF;
					arrSprite_icon[i].color = CommonColor.C_FFFFFF;
					arrLabel_key[i].color = CommonColor.C_FFFFFF;
					arrLabel_value[i].color = CommonColor.C_FFFFFF;
				}
				else
				{
					arrSprite_ring[i].color = CommonColor.C_EB0000;
					arrSprite_icon[i].color = CommonColor.C_EB0000;
					arrLabel_key[i].color = CommonColor.C_EB0000;
					arrLabel_value[i].color = CommonColor.C_EB0000;
				}
				int num = Mathf.Clamp((int)(array[i] * 100f), 0, 100);
				arrLabel_value[i].text = num + "%";
			}
			else
			{
				GLMisc.SetActive(arrObj_intens[i], in_enable: false);
			}
		}
		uiGrid_intens.Reposition();
		_listTips.Add(DungeonFailResult.Intensity);
	}

	private void RefreshTip()
	{
		_listTips.AddRange(_ctrl_result.GetFailureTips());
		if (_listTips.Contains(DungeonFailResult.Intensity))
		{
			_listTips.Add(DungeonFailResult.Growup);
		}
		int num = 0;
		int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_FAIL_TIP_COUNT);
		for (int i = 0; i < GlobalConfig.DungeonFailResultSort.Count; i++)
		{
			if (num >= num2)
			{
				break;
			}
			if (!_listTips.Contains((DungeonFailResult)GlobalConfig.DungeonFailResultSort.get_Item(i)))
			{
				continue;
			}
			num++;
			int num3 = GlobalConfig.DungeonFailResultSort.get_Item(i);
			if (num3 == 0)
			{
				uiObj_intens.transform.SetParent(TipLayout.transform);
				continue;
			}
			Transform child = uiObj_inst.transform;
			UILabel uILabel = GLMisc.GetChild(GLMisc.GetChildWithClone(TipLayout.transform, i.ToString(), child), "label_text").gameObject.SafeAddComponent<UILabel>();
			switch (num3)
			{
			case 0:
				uILabel.text = Localization.Get("UI_Dungeon_FailtipsIntensity");
				break;
			case 3:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips0");
				break;
			case 1:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips2");
				break;
			case 4:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips3");
				break;
			case 7:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips4");
				break;
			case 2:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips5");
				break;
			case 5:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips6");
				break;
			case 6:
				uILabel.text = Localization.Get("UI_Dungeon_Failtips7");
				break;
			}
		}
		TipLayout.Reposition();
	}

	private void RefreshBtns()
	{
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		if (dungeonInfo != null)
		{
			if (dungeonInfo.subType == 14)
			{
				GLMisc.SetActive(trans_quit, in_enable: true);
				GLMisc.SetActive(trans_retry, in_enable: false);
				GLMisc.SetActive(trans_team, in_enable: false);
				GLMisc.SetColor(sprite_quit, CommonColor.C_FF8560);
				grid_btns.Reposition();
			}
			else
			{
				GLMisc.SetActive(trans_quit, in_enable: true);
				GLMisc.SetActive(trans_retry, in_enable: true);
				GLMisc.SetActive(trans_team, in_enable: true);
				GLMisc.SetColor(sprite_quit, Color.white);
				grid_btns.Reposition();
			}
		}
	}

	public void Anim_ShowTitle()
	{
		anim.SetBool("ShowTitle", value: true);
		GLMisc.SetActive(uiObj_effect, in_enable: true);
	}

	public void CB_Retry()
	{
		_ctrl_result.RP_Retry();
	}

	public void CB_Quit()
	{
		_ctrl_result.RP_QuitLevel();
	}

	public void CB_Detail()
	{
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(dungeonInfo);
	}

	public void CB_Team()
	{
		GameData_Dungeon dungeonInfo = _ctrl_result.GetDungeonInfo();
		TeamModel model = Singleton<DataModelManager>.Get().GetModel<TeamModel>();
		if (dungeonInfo.subType == 1 || dungeonInfo.subType == 2 || dungeonInfo.subType == 3)
		{
			model.InitData(dungeonInfo.ID, EnumDungeonType.Main);
		}
		else if (dungeonInfo.subType == 11)
		{
			model.InitData(dungeonInfo.ID, EnumDungeonType.Tower);
		}
		else if (dungeonInfo.subType == 16)
		{
			model.InitData(dungeonInfo.ID, EnumDungeonType.BountyEvent);
		}
		else
		{
			model.InitData(dungeonInfo.ID, EnumDungeonType.Daily);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
		Singleton<SignalManager>.Get().Find<Signal_UI__AdjustTeam>()?.Invoke(direct: true);
	}

	public void CB_CheckStatistics()
	{
		List<DCombater> list = new List<DCombater>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			for (int i = 0; i < manualCombatTeam.Members.Count; i++)
			{
				list.Add(manualCombatTeam.Members.get_Item(i).combater);
			}
		}
		CommonUI.ShowStatistics(list);
	}
}
