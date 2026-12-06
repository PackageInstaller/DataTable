using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_DungeonEntrancePop : UIBase
{
	private static readonly string DRAMA_TEXTURE_PATH = "Catalog/Chapter";

	private static readonly string SCENE_TEXTURE_PATH = "ScenePic";

	private static readonly string DUNGEON_TYPE_SIGN = "UI_DungeonEntancePop_Sign";

	private static readonly string DUNGEON_PLAY_ICON = "DungeonPlay";

	private static readonly int BTN_TEAM_POS_X_ORI = 147;

	private static readonly int MAX_GOALS_NUM = 3;

	[Header("关卡节点")]
	public GameObject uiObj_storyDetail;

	public GameObject uiObj_fightDetail;

	public GameObject uiObj_common;

	public UICtrl_rewardItemList uiCtrl_firstReward;

	[Header("关卡类型")]
	public UI2DSprite uiSprite_type;

	public UILabel uiLabel_type;

	[Header("剧情关卡")]
	public UILabel uiLabel_storyDesc;

	public UITexture uiTexture_story;

	[Header("剧情消耗")]
	public GameObject uiObj_storyCost;

	public UILabel uiLabel_storyCostText;

	public UI2DSprite uiSprite_storyCost;

	public UILabel uiLabel_storyCostNum;

	[Header("关卡消耗")]
	public GameObject uiObj_fightCost;

	public UILabel uiLabel_costText;

	public UI2DSprite uiSprite_cost;

	public UILabel uiLabel_costNum;

	[Header("怪物详情")]
	public GameObject uiObj_enemy;

	[Header("推荐等级")]
	public UILabel uiLabel_recommnedLevel;

	[Header("关卡目标")]
	public GameObject uiObj_goal;

	public GameObject[] arrObj_dungeonGoal = new GameObject[MAX_GOALS_NUM];

	public GameObject[] arrObj_reach = new GameObject[MAX_GOALS_NUM];

	public GameObject[] arrObj_unreach = new GameObject[MAX_GOALS_NUM];

	public UILabel[] arrLabel_goalContent = new UILabel[MAX_GOALS_NUM];

	public UIComponent_RewardItem[] arrCom_reward = new UIComponent_RewardItem[MAX_GOALS_NUM];

	[Header("主线部分")]
	public UILabel uiLabel_title;

	[Header("关卡预览")]
	public GameObject uiObj_scene;

	public UITexture uiTexture_scene;

	[Header("关卡环境")]
	public GameObject uiObj_env;

	public UILabel label_envTitle;

	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable uiLayout_env;

	public UIPanel uiPanel_env;

	public UI2DSprite uiSprite_envMore;

	[Header("扫荡按钮")]
	public GameObject uiObj_btnSweep;

	public GameObject uiObj_btnSweepActive;

	public GameObject uiObj_btnSweepInactive;

	public GameObject uiObj_btnTeam;

	[Header("HoldUp")]
	public GameObject uiObj_holdUp;

	public UILabel uiLabel_holdUpTitle;

	public GameObject uiObj_holdUpSpecial;

	[Header("悬赏事件")]
	public GameObject uiObj_bountyEvent;

	public UILabel uiLabel_bountyEventTitle;

	public UILabel uiLabel_bountyGrade;

	public UI2DSprite[] sprite_bountyEventPages = new UI2DSprite[2];

	[Header("多倍掉落")]
	public GameObject uiObj_dungeonDrop;

	public UILabel label_dungeonDrop;

	public UILabel label_dungeonDropNum;

	public GameObject uiObj_extraDrop;

	private GameData_Dungeon _gameDataDungeon;

	private GameData_DungeonGeneral _dungeonGeneral;

	private ProtoData_BountyEvent _protoData_BountyEvent;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	private float _lastPressTime;

	private float _envHeight;

	private int _bountyEventPage;

	public int DungeonId
	{
		get
		{
			if (_gameDataDungeon != null)
			{
				return _gameDataDungeon.ID;
			}
			return 0;
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_InitPop>(CallBack_InitPop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_RefreshDaily>(CallBack_RefreshDaily);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_RefreshTower>(CallBack_RefreshTower);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_RefreshBountyEvent>(CallBack_RefreshBountyEvent);
		SSReport.ssReportDungeon.ResetBegin();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (uiPanel_env.height - uiPanel_env.clipOffset.y < _envHeight)
		{
			uiSprite_envMore.alpha = 1f;
		}
		else
		{
			uiSprite_envMore.alpha = 0f;
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_InitPop>(CallBack_InitPop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_RefreshDaily>(CallBack_RefreshDaily);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_RefreshTower>(CallBack_RefreshTower);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_RefreshBountyEvent>(CallBack_RefreshBountyEvent);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			UnityEngine.Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	public void CB_EnterStar()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeonStar });
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_gameDataDungeon.ID);
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_StarTip>()?.Invoke(_gameDataDungeon, data);
	}

	public void CB_QuickStart()
	{
		if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonGeneral.ID))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_CatalogStoryList_LockTip"),
				string.Empty
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop__SetContent>(new object[2] { _gameDataDungeon, _dungeonGeneral });
		}
	}

	public void CB_Prepare()
	{
		TeamModel model = Singleton<DataModelManager>.Get().GetModel<TeamModel>();
		if (_gameDataDungeon.subType == 1 || _gameDataDungeon.subType == 2 || _gameDataDungeon.subType == 3)
		{
			model.InitData(_gameDataDungeon.ID, EnumDungeonType.Main);
		}
		else if (_gameDataDungeon.subType == 11)
		{
			model.InitData(_gameDataDungeon.ID, EnumDungeonType.Tower);
		}
		else if (_gameDataDungeon.subType == 16)
		{
			model.InitData(_gameDataDungeon.ID, EnumDungeonType.BountyEvent);
		}
		else
		{
			model.InitData(_gameDataDungeon.ID, EnumDungeonType.Daily);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
	}

	public void CB_EnterDungeon()
	{
		if (_gameDataDungeon.subType == 3)
		{
			if (Time.realtimeSinceStartup - _lastPressTime > 1f)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(_gameDataDungeon.ID, EnumDungeonType.Main);
			}
			_lastPressTime = Time.realtimeSinceStartup;
		}
		else if (_gameDataDungeon.subType == 8)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(_gameDataDungeon.ID, EnumDungeonType.Main);
		}
		else if (_gameDataDungeon.subType == 11)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(_gameDataDungeon.ID, EnumDungeonType.Tower);
		}
		else if (_gameDataDungeon.subType == 4 || _gameDataDungeon.subType == 5 || _gameDataDungeon.subType == 6 || _gameDataDungeon.subType == 7 || _gameDataDungeon.subType == 12 || _gameDataDungeon.subType == 13)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(_gameDataDungeon.ID, EnumDungeonType.Daily, null, () =>
			{
				if (_gameDataDungeon.subType == 7)
				{
					CB_BottomBack();
				}
			});
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(_gameDataDungeon.ID, EnumDungeonType.Main);
		}
	}

	public void CB_EnemyInfo()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(_gameDataDungeon);
	}

	private void CallBack_InitPop(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			_gameDataDungeon = dungeonData;
			if (dungeonData.subType == 3)
			{
				RefreshStory(dungeonData);
			}
			else if (Singleton<HoldUpManager>.Get().IsDungeonIsHoldUp(dungeonData.ID))
			{
				RefreshHoldUp(dungeonData);
			}
			else
			{
				RefreshFight(dungeonData);
			}
			RefreshDungeonName(dungeonData);
			RefreshDungeonLevel(dungeonData);
			RefreshDungeonType(dungeonData);
			RefreshBountyEvent(null);
		}
	}

	private void RefreshDungeonName(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			string text = dungeonData.name.Replace('|', ':');
			GLMisc.SetText(uiLabel_title, text);
			GLMisc.SetText(uiLabel_holdUpTitle, text);
		}
	}

	private void RefreshDungeonLevel(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiLabel_recommnedLevel.text = dungeonData.GetRecommendPlayerLevel.ToString();
		}
	}

	private void RefreshDungeonType(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiSprite_type.sprite2D = MonoSingleton<UIAtlasMgr>.Get().DungeonEntrancePop.GetSprite($"{DUNGEON_PLAY_ICON}{dungeonData.typeTitle}");
			uiLabel_type.text = Localization.Get($"{DUNGEON_TYPE_SIGN}{dungeonData.typeTitle}");
		}
	}

	private void RefreshDungeonStar(GameData_DungeonGeneral generalData)
	{
		if (generalData != null && !string.IsNullOrEmpty(generalData.starCondition))
		{
			GLMisc.SetActive(uiObj_goal, in_enable: true);
			string[] array = generalData.starCondition.Split('|');
			List<int> dungeonChallengeStar = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(generalData.ID);
			for (int i = 0; i < arrObj_dungeonGoal.Length; i++)
			{
				if (i >= array.Length || !(array[i] != string.Empty))
				{
					continue;
				}
				GameData_DungeonStar data = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(Convert.ToInt32(array[i]));
				if (data == null)
				{
					continue;
				}
				arrLabel_goalContent[i].text = GLMisc.GetLevelStarDesc(data);
				string[] array2 = data.rewardItem.Split(';');
				if (array2.Length < 2)
				{
					continue;
				}
				GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(Convert.ToInt32(array2[0]));
				if (itemData != null)
				{
					int.TryParse(array2[1], out var result);
					arrCom_reward[i].RefreshData(itemData, result, () =>
					{
						CommonUI.ShowCommonItemTips(itemData);
					});
				}
			}
			for (int num = 0; num < MAX_GOALS_NUM; num++)
			{
				GLMisc.SetActive(arrObj_unreach[num], dungeonChallengeStar.Count < num + 1);
				GLMisc.SetActive(arrObj_reach[num], dungeonChallengeStar.Count >= num + 1);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_goal, in_enable: false);
		}
	}

	private void RefreshDungeonEnemy(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			if (!string.IsNullOrEmpty(dungeonData.monstGroup))
			{
				GLMisc.SetActive(uiObj_enemy, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_enemy, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_enemy, in_enable: false);
		}
	}

	private void RefreshDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			if (string.IsNullOrEmpty(dungeonData.startBuffGroupPlayer) && string.IsNullOrEmpty(dungeonData.startBuffGroupMonster))
			{
				GLMisc.SetActive(uiObj_scene, in_enable: true);
				GLMisc.SetActive(uiObj_env, in_enable: false);
				GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(dungeonData.worldId);
				if (data != null)
				{
					uiTexture_scene.mainTexture = GLMisc.LoadUITexture(data.scenePic, SCENE_TEXTURE_PATH);
				}
				else
				{
					uiTexture_scene.mainTexture = null;
				}
				return;
			}
			GLMisc.SetActive(uiObj_scene, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetText(label_envTitle, GLMisc.StringText("UI_DungeonResultText3"));
			string[] array = dungeonData.startBuffGroupPlayer.Split('|');
			string[] array2 = dungeonData.startBuffGroupMonster.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					int.TryParse(array[i], out var result);
					list.Add(result);
				}
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]))
				{
					int.TryParse(array2[j], out var result2);
					list.Add(result2);
				}
			}
			if (_listEnv.Count < list.Count)
			{
				for (int k = 0; k < list.Count; k++)
				{
					GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(k));
					if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
					{
						if (k < _listEnv.Count)
						{
							UINode_envDesc uINode_envDesc = _listEnv.get_Item(k);
							uINode_envDesc.RefreshData(data2.icon, data2.groupEffect);
							GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
						}
						else
						{
							UINode_envDesc uINode_envDesc2 = UnityEngine.Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
							uINode_envDesc2.RefreshData(data2.icon, data2.groupEffect);
							GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
							_listEnv.Add(uINode_envDesc2);
						}
					}
				}
			}
			else
			{
				for (int l = 0; l < _listEnv.Count; l++)
				{
					UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(l);
					if (l < list.Count)
					{
						GameData_BuffGroupEx data3 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
						if (data3 != null && !string.IsNullOrEmpty(data3.groupEffect))
						{
							uINode_envDesc3.RefreshData(data3.icon, data3.groupEffect);
							GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: true);
						}
						else
						{
							GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
						}
					}
					else
					{
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
					}
				}
			}
			uiLayout_env.Reposition();
			GLMisc.ResetDraggablePanelPosition_vert(uiPanel_env);
			_envHeight = NGUIMath.CalculateRelativeWidgetBounds(uiLayout_env.transform).size.y;
		}
		else
		{
			GLMisc.SetActive(uiObj_scene, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
		}
	}

	private void RefreshFight(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		RefreshDungeonStar(null);
		RefreshDungeonEnemy(dungeonData);
		RefreshDungeonEnv(dungeonData);
		RefreshSweepButton(canSweep: false);
		RefreshDungeonDrop(dungeonData);
		RefreshDungeonExtraDrop(dungeonData);
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonData.ID);
		if (data != null)
		{
			GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
			GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_holdUp, in_enable: false);
			bool flag = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID);
			List<List<int>> in_listItem = GLMisc.ParseMultiIntFromStr_noCache(data.firstRewardType);
			uiCtrl_firstReward.RefreshData(in_listItem, 1, flag);
			uiLabel_costText.text = Localization.Get("Prefab_AutoExportText332");
			string[] array = data.firstUseItem.Split(';');
			if (array.Length > 1)
			{
				int.TryParse(array[0], out var result);
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data2 != null)
				{
					uiSprite_cost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
				}
				else
				{
					uiSprite_cost.sprite2D = null;
				}
				uiLabel_costNum.text = (flag ? "0" : array[1]);
				GLMisc.SetActive(uiObj_fightCost, in_enable: true);
			}
			else
			{
				uiSprite_cost.sprite2D = null;
				uiLabel_costNum.text = string.Empty;
				GLMisc.SetActive(uiObj_fightCost, in_enable: false);
			}
			return;
		}
		GameData_DungeonDramaActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(dungeonData.ID);
		if (data3 == null)
		{
			return;
		}
		GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
		GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
		GLMisc.SetActive(uiObj_common, in_enable: true);
		GLMisc.SetActive(uiObj_holdUp, in_enable: false);
		bool flag2 = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID);
		List<List<int>> in_listItem2 = GLMisc.ParseMultiIntFromStr_noCache(data3.firstRewardType);
		uiCtrl_firstReward.RefreshData(in_listItem2, 1, flag2);
		GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(data3.activityId).Item1;
		if (item != null && data3.firstUsePoint > 0)
		{
			uiLabel_costText.text = Localization.Get("UI_Activity_Consume");
			uiSprite_cost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon);
			uiLabel_costNum.text = (flag2 ? "0" : data3.firstUsePoint.ToString());
			GLMisc.SetActive(uiObj_fightCost, in_enable: true);
		}
		else if (!string.IsNullOrEmpty(data3.firstUseItem))
		{
			uiLabel_costText.text = Localization.Get("Prefab_AutoExportText332");
			string[] array2 = data3.firstUseItem.Split(';');
			if (array2.Length >= 2)
			{
				GLMisc.SetActive(uiObj_fightCost, in_enable: true);
				int.TryParse(array2[0], out var result2);
				int.TryParse(array2[1], out var result3);
				item = Singleton<DataHub>.Get().GetData<GameData_Item>(result2);
				if (item != null)
				{
					uiSprite_storyCost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon);
				}
				else
				{
					uiSprite_storyCost.sprite2D = null;
				}
				uiLabel_costNum.text = (flag2 ? "0" : result3.ToString());
			}
			else
			{
				uiSprite_cost.sprite2D = null;
				uiLabel_costNum.text = string.Empty;
				GLMisc.SetActive(uiObj_fightCost, in_enable: false);
			}
		}
		else
		{
			uiSprite_cost.sprite2D = null;
			uiLabel_costNum.text = string.Empty;
			GLMisc.SetActive(uiObj_fightCost, in_enable: false);
		}
	}

	private void RefreshStory(GameData_Dungeon in_data)
	{
		_gameDataDungeon = in_data;
		if (in_data == null)
		{
			return;
		}
		bool flag = Singleton<DungeonDataManager>.Get().IsDungeonPassed(in_data.ID);
		uiLabel_storyDesc.text = in_data.desc;
		GLMisc.SetActive(uiObj_storyDetail, in_enable: true);
		GLMisc.SetActive(uiObj_fightDetail, in_enable: false);
		GLMisc.SetActive(uiObj_common, in_enable: true);
		GLMisc.SetActive(uiObj_holdUp, in_enable: false);
		GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		GLMisc.SetActive(uiObj_extraDrop, in_enable: false);
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(in_data.ID);
		if (data != null)
		{
			GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId);
			if (data2 != null)
			{
				uiTexture_story.mainTexture = GLMisc.LoadUITexture(data2.chapterId.ToString(), DRAMA_TEXTURE_PATH);
			}
			else
			{
				uiTexture_story.mainTexture = null;
			}
			List<List<int>> in_listItem = GLMisc.ParseMultiIntFromStr_noCache(data.firstRewardType);
			uiCtrl_firstReward.RefreshData(in_listItem, 1, flag);
			uiLabel_storyCostText.text = Localization.Get("Prefab_AutoExportText332");
			string[] array = data.firstUseItem.Split(';');
			if (array.Length > 1)
			{
				GLMisc.SetActive(uiObj_storyCost, in_enable: true);
				int.TryParse(array[0], out var result);
				GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data3 != null)
				{
					uiSprite_storyCost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data3.icon);
				}
				else
				{
					uiSprite_storyCost.sprite2D = null;
				}
				uiLabel_storyCostNum.text = (flag ? "0" : array[1]);
			}
			else
			{
				GLMisc.SetActive(uiObj_storyCost, in_enable: false);
			}
			return;
		}
		GameData_DungeonDramaActivity data4 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(in_data.ID);
		if (data4 == null)
		{
			return;
		}
		GameData_DungeonChapterActivity data5 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(data4.chapterId);
		if (data5 != null)
		{
			uiTexture_story.mainTexture = GLMisc.LoadUITexture(data5.activityId + "_" + data5.chapterId, DRAMA_TEXTURE_PATH);
		}
		else
		{
			uiTexture_story.mainTexture = null;
		}
		List<List<int>> in_listItem2 = GLMisc.ParseMultiIntFromStr_noCache(data4.firstRewardType);
		uiCtrl_firstReward.RefreshData(in_listItem2, 1, flag);
		if (data4.firstUsePoint > 0)
		{
			GLMisc.SetActive(uiObj_storyCost, in_enable: true);
			uiLabel_storyCostText.text = Localization.Get("UI_Activity_Consume");
			GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(data4.activityId).Item1;
			if (item != null)
			{
				uiSprite_storyCost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon);
			}
			else
			{
				uiSprite_storyCost.sprite2D = null;
			}
			uiLabel_storyCostNum.text = (flag ? "0" : data4.firstUsePoint.ToString());
		}
		else
		{
			GLMisc.SetActive(uiObj_storyCost, in_enable: false);
		}
	}

	private void RefreshHoldUp(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		RefreshDungeonStar(null);
		RefreshDungeonEnemy(dungeonData);
		RefreshDungeonEnv(dungeonData);
		RefreshSweepButton(canSweep: false);
		RefreshDungeonDrop(dungeonData);
		RefreshDungeonExtraDrop(dungeonData);
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonData.ID);
		if (data == null)
		{
			return;
		}
		GLMisc.SetActive(uiObj_holdUp, in_enable: true);
		GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
		GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
		GLMisc.SetActive(uiObj_common, in_enable: false);
		GLMisc.SetActive(uiObj_btnTeam, in_enable: false);
		GLMisc.SetActive(uiObj_holdUpSpecial, in_enable: true);
		bool flag = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID);
		uiLabel_costText.text = Localization.Get("Prefab_AutoExportText332");
		string[] array = data.firstUseItem.Split(';');
		if (array.Length > 1)
		{
			int.TryParse(array[0], out var result);
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
			if (data2 != null)
			{
				uiSprite_cost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
			}
			else
			{
				uiSprite_cost.sprite2D = null;
			}
			uiLabel_costNum.text = (flag ? "0" : array[1]);
		}
		else
		{
			uiSprite_cost.sprite2D = null;
			uiLabel_costNum.text = string.Empty;
		}
	}

	private void RefreshDungeonDrop(GameData_Dungeon dungeonData)
	{
		GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		if (dungeonData == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonData.ID, checkLegal: false);
		if (data != null)
		{
			Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
			GameData_ActivityDungeonDrop dungeonDropGamedata = controller.GetDungeonDropGamedata(data.type);
			if (dungeonDropGamedata != null)
			{
				GLMisc.SetActive(uiObj_dungeonDrop, in_enable: true);
				GLMisc.SetText(label_dungeonDrop, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropGamedata.Times));
				int dungeonDropRewardCount = controller.GetDungeonDropRewardCount(dungeonDropGamedata.ID);
				int limitNum = dungeonDropGamedata.LimitNum;
				string current = ((dungeonDropRewardCount >= limitNum) ? "[ff0000]0[-]" : (limitNum - dungeonDropRewardCount).ToString());
				string dungeonDropRewardCountDesc = controller.GetDungeonDropRewardCountDesc(dungeonDropGamedata, current, limitNum);
				GLMisc.SetText(label_dungeonDropNum, dungeonDropRewardCountDesc);
			}
		}
	}

	private void RefreshDungeonExtraDrop(GameData_Dungeon dungeonData)
	{
		GLMisc.SetActive(uiObj_extraDrop, in_enable: false);
		if (dungeonData == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonData.ID);
		if (data != null && !data.extraItems.IsNullOrEmpty() && Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop)
		{
			GLMisc.SetActive(uiObj_extraDrop, in_enable: true);
			if (uiObj_dungeonDrop.activeSelf)
			{
				uiObj_extraDrop.transform.localPosition = new Vector3(-190f, -646f, 0f);
			}
			else
			{
				uiObj_extraDrop.transform.localPosition = new Vector3(-298f, -646f, 0f);
			}
		}
	}

	private void RefreshSweepButton(bool canSweep)
	{
		if (canSweep)
		{
			GLMisc.SetActive(uiObj_btnSweep, in_enable: true);
			Vector3 localPosition = uiObj_btnTeam.transform.localPosition;
			localPosition.x = BTN_TEAM_POS_X_ORI;
			uiObj_btnTeam.transform.localPosition = localPosition;
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonGeneral.ID))
			{
				GLMisc.SetActive(uiObj_btnSweepActive, in_enable: true);
				GLMisc.SetActive(uiObj_btnSweepInactive, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_btnSweepActive, in_enable: false);
				GLMisc.SetActive(uiObj_btnSweepInactive, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_btnSweep, in_enable: false);
			Vector3 localPosition2 = uiObj_btnTeam.transform.localPosition;
			localPosition2.x = 0f;
			uiObj_btnTeam.transform.localPosition = localPosition2;
		}
	}

	private void RefreshBountyEvent(ProtoData_BountyEvent bountyEvent)
	{
		if (bountyEvent != null)
		{
			GLMisc.SetActive(uiObj_bountyEvent, in_enable: true);
			switch (bountyEvent.grade)
			{
			case 2:
				GLMisc.SetText(uiLabel_bountyGrade, "S");
				GLMisc.SetColor(uiLabel_bountyGrade, CommonColor.C_Card_SSR);
				break;
			case 1:
				GLMisc.SetText(uiLabel_bountyGrade, "A");
				GLMisc.SetColor(uiLabel_bountyGrade, CommonColor.C_Card_SR);
				break;
			default:
				GLMisc.SetText(uiLabel_bountyGrade, "B");
				GLMisc.SetColor(uiLabel_bountyGrade, CommonColor.C_Card_R);
				break;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_bountyEvent, in_enable: false);
		}
	}

	private void CallBack_RefreshTower(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			_gameDataDungeon = dungeonData;
			RefreshDungeonStar(null);
			RefreshDungeonEnemy(dungeonData);
			RefreshDungeonEnv(dungeonData);
			RefreshDungeonName(dungeonData);
			RefreshDungeonType(dungeonData);
			RefreshDungeonLevel(dungeonData);
			RefreshSweepButton(canSweep: false);
			RefreshDungeonDrop(dungeonData);
			RefreshDungeonExtraDrop(dungeonData);
			RefreshBountyEvent(null);
			GameData_TowerFloor data = Singleton<DataHub>.Get().GetData<GameData_TowerFloor>(dungeonData.ID);
			if (data != null)
			{
				GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
				GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
				GLMisc.SetActive(uiObj_holdUp, in_enable: false);
				GLMisc.SetActive(uiObj_common, in_enable: true);
				GLMisc.SetActive(uiObj_fightCost, in_enable: false);
				bool gained = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID);
				List<List<int>> in_listItem = GLMisc.ParseMultiIntFromStr_noCache(data.FirstRewardShow);
				uiCtrl_firstReward.RefreshData(in_listItem, 1, gained);
				uiLabel_costNum.text = 0.ToString();
			}
		}
	}

	private void CallBack_RefreshDaily(GameData_Dungeon dungeonData, GameData_DungeonGeneral generalData)
	{
		if (dungeonData == null || generalData == null)
		{
			return;
		}
		_gameDataDungeon = dungeonData;
		_dungeonGeneral = generalData;
		RefreshDungeonName(dungeonData);
		RefreshDungeonLevel(dungeonData);
		RefreshDungeonType(dungeonData);
		RefreshDungeonStar(generalData);
		RefreshDungeonEnemy(dungeonData);
		RefreshDungeonEnv(null);
		RefreshSweepButton(generalData.canSweep == 1);
		RefreshDungeonDrop(dungeonData);
		RefreshDungeonExtraDrop(dungeonData);
		RefreshBountyEvent(null);
		GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
		GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
		GLMisc.SetActive(uiObj_holdUp, in_enable: false);
		GLMisc.SetActive(uiObj_common, in_enable: true);
		bool flag = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID);
		List<List<int>> list = new List<List<int>>();
		if (!flag)
		{
			List<List<int>> list2 = GLMisc.ParseMultiIntFromStr_noCache(generalData.firstRewardType);
			for (int i = 0; i < list2.Count; i++)
			{
				List<int> item = new List<int>(list2.get_Item(i));
				list.Add(item);
			}
			foreach (List<int> item3 in list)
			{
				item3.Add(1);
			}
		}
		List<List<int>> extraRewards = GetExtraRewards(generalData);
		if (extraRewards != null)
		{
			list.AddRange(extraRewards);
		}
		List<List<int>> list3 = GLMisc.ParseMultiIntFromStr_noCache(generalData.rewardType);
		List<List<int>> list4 = new List<List<int>>();
		for (int j = 0; j < list3.Count; j++)
		{
			List<int> item2 = new List<int>(list3.get_Item(j));
			list4.Add(item2);
		}
		foreach (List<int> item4 in list4)
		{
			item4.Add(0);
		}
		list.AddRange(list4);
		uiCtrl_firstReward.RefreshData(list, 1, flag);
		uiLabel_costText.text = Localization.Get("Prefab_AutoExportText332");
		string[] array = generalData.succUseItems.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
			if (data != null)
			{
				uiSprite_cost.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			}
			else
			{
				uiSprite_cost.sprite2D = null;
			}
			uiLabel_costNum.text = array[1];
		}
		else
		{
			uiSprite_cost.sprite2D = null;
			uiLabel_costNum.text = "0";
		}
	}

	private void CallBack_RefreshBountyEvent(ProtoData_BountyEvent bountyEvent)
	{
		if (bountyEvent == null)
		{
			return;
		}
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(bountyEvent.wantedId);
		if (data == null)
		{
			return;
		}
		GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(data.Dungeon);
		if (data2 != null)
		{
			_protoData_BountyEvent = bountyEvent;
			_gameDataDungeon = data2;
			RefreshDungeonEnemy(data2);
			GLMisc.SetText(uiLabel_bountyEventTitle, data.Name);
			RefreshDungeonType(data2);
			RefreshDungeonLevel(data2);
			RefreshSweepButton(canSweep: false);
			RefreshDungeonDrop(data2);
			RefreshDungeonExtraDrop(data2);
			RefreshBountyEvent(bountyEvent);
			RefreshBountyEventPage();
			GLMisc.SetActive(uiObj_storyDetail, in_enable: false);
			GLMisc.SetActive(uiObj_fightDetail, in_enable: true);
			GLMisc.SetActive(uiObj_holdUp, in_enable: false);
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_fightCost, in_enable: true);
			GLMisc.SetActive(uiLabel_title, in_enable: false);
			List<List<int>> list = new List<List<int>>();
			int level = Singleton<PlayerManager>.Get().Master.Level;
			GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data.OutputType, level);
			if (wantedDifficultyReward != null)
			{
				list = GLMisc.ParseMultiIntFromStr_noCache(DataMisc.GetWantedDifficultyGradeReward(wantedDifficultyReward, bountyEvent.grade));
				int wantedDifficultyGradeLevel = DataMisc.GetWantedDifficultyGradeLevel(wantedDifficultyReward, bountyEvent.grade);
				GLMisc.SetText(uiLabel_recommnedLevel, wantedDifficultyGradeLevel.ToString());
			}
			List<List<int>> collection = GLMisc.ParseMultiIntFromStr_noCache(data.StarRewardItemShow);
			list.AddRange(collection);
			uiCtrl_firstReward.RefreshData(list, 0, gained: false);
			bool in_enable = false;
			GLMisc.SetText(uiLabel_costText, GLMisc.StringText("Prefab_AutoExportText332"));
			List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(data.CostItems);
			if (list2.Count > 0)
			{
				GLMisc.SetText(uiLabel_costNum, list2.get_Item(0).y.ToString());
				in_enable = list2.get_Item(0).y > 0;
			}
			GLMisc.SetActive(uiObj_fightCost, in_enable);
		}
	}

	public void CB_ClickArrowRightBtn()
	{
		_bountyEventPage = ((_bountyEventPage == 0) ? 1 : 0);
		RefreshBountyEventPage();
	}

	private void RefreshBountyEventPage()
	{
		if (_protoData_BountyEvent == null)
		{
			return;
		}
		GLMisc.SetActive(uiObj_env, in_enable: true);
		GLMisc.SetActive(uiObj_scene, in_enable: false);
		if (_bountyEventPage == 0)
		{
			GLMisc.SetText(label_envTitle, GLMisc.StringText("UI_DungeonResultText3"));
			int[] traits = _protoData_BountyEvent.traits;
			if (_listEnv.Count < traits.Length)
			{
				for (int i = 0; i < traits.Length; i++)
				{
					GameData_WantedTraits data = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(traits[i]);
					if (data == null)
					{
						continue;
					}
					string[] array = data.StartBuffGroup.Split('|');
					for (int j = 0; j < array.Length; j++)
					{
						int.TryParse(array[j], out var result);
						GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(result);
						if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
						{
							if (i < _listEnv.Count)
							{
								UINode_envDesc uINode_envDesc = _listEnv.get_Item(i);
								uINode_envDesc.RefreshData(data2.icon, data2.groupEffect);
								GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
							}
							else
							{
								UINode_envDesc uINode_envDesc2 = UnityEngine.Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
								uINode_envDesc2.RefreshData(data2.icon, data2.groupEffect);
								GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
								_listEnv.Add(uINode_envDesc2);
							}
						}
					}
				}
			}
			else
			{
				for (int k = 0; k < _listEnv.Count; k++)
				{
					UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(k);
					if (k < traits.Length)
					{
						GameData_WantedTraits data3 = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(traits[k]);
						if (data3 != null)
						{
							string[] array2 = data3.StartBuffGroup.Split('|');
							for (int l = 0; l < array2.Length; l++)
							{
								int.TryParse(array2[l], out var result2);
								GameData_BuffGroupEx data4 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(result2);
								if (data4 != null && !string.IsNullOrEmpty(data4.groupEffect))
								{
									uINode_envDesc3.RefreshData(data4.icon, data4.groupEffect);
									GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: true);
								}
							}
						}
						else
						{
							GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
						}
					}
					else
					{
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
					}
				}
			}
		}
		else
		{
			GameData_WantedDungeon data5 = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(_protoData_BountyEvent.wantedId);
			if (data5 != null)
			{
				if (data5.TalkId != 0)
				{
					GLMisc.SetText(label_envTitle, GLMisc.StringText("UI_BountyEventText10"));
					if (_listEnv.Count < 3)
					{
						for (int m = 0; m < 3; m++)
						{
							if (m < _listEnv.Count)
							{
								UINode_envDesc uINode_envDesc4 = _listEnv.get_Item(m);
								uINode_envDesc4.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText" + (11 + m)));
								GLMisc.SetActive(uINode_envDesc4.gameObject, in_enable: true);
							}
							else
							{
								UINode_envDesc uINode_envDesc5 = UnityEngine.Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
								uINode_envDesc5.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText" + (11 + m)));
								GLMisc.SetActive(uINode_envDesc5.gameObject, in_enable: true);
								_listEnv.Add(uINode_envDesc5);
							}
						}
					}
					else
					{
						for (int n = 0; n < _listEnv.Count; n++)
						{
							UINode_envDesc uINode_envDesc6 = _listEnv.get_Item(n);
							if (n < 3)
							{
								uINode_envDesc6.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText" + (11 + n)));
								GLMisc.SetActive(uINode_envDesc6.gameObject, in_enable: true);
							}
							else
							{
								GLMisc.SetActive(uINode_envDesc6.gameObject, in_enable: false);
							}
						}
					}
				}
				else
				{
					GLMisc.SetText(label_envTitle, GLMisc.StringText("UI_BountyEventText9"));
					int level = Singleton<PlayerManager>.Get().Master.Level;
					GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data5.OutputType, level);
					if (wantedDifficultyReward != null)
					{
						List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(DataMisc.GetWantedDifficultyStarReward(wantedDifficultyReward, _protoData_BountyEvent.grade));
						if (_listEnv.Count < list.Count)
						{
							for (int num = 0; num < list.Count; num++)
							{
								if (num < _listEnv.Count)
								{
									UINode_envDesc uINode_envDesc7 = _listEnv.get_Item(num);
									uINode_envDesc7.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText6_" + num, list.get_Item(num).x.ToString()));
									GLMisc.SetActive(uINode_envDesc7.gameObject, in_enable: true);
								}
								else
								{
									UINode_envDesc uINode_envDesc8 = UnityEngine.Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
									uINode_envDesc8.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText6_" + num, list.get_Item(num).x.ToString()));
									GLMisc.SetActive(uINode_envDesc8.gameObject, in_enable: true);
									_listEnv.Add(uINode_envDesc8);
								}
							}
						}
						else
						{
							for (int num2 = 0; num2 < _listEnv.Count; num2++)
							{
								UINode_envDesc uINode_envDesc9 = _listEnv.get_Item(num2);
								if (num2 < list.Count)
								{
									uINode_envDesc9.RefreshData(string.Empty, GLMisc.StringText("UI_BountyEventText6_" + num2, list.get_Item(num2).x.ToString()));
									GLMisc.SetActive(uINode_envDesc9.gameObject, in_enable: true);
								}
								else
								{
									GLMisc.SetActive(uINode_envDesc9.gameObject, in_enable: false);
								}
							}
						}
					}
				}
			}
		}
		uiLayout_env.Reposition();
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_env);
		_envHeight = NGUIMath.CalculateRelativeWidgetBounds(uiLayout_env.transform).size.y;
		for (int num3 = 0; num3 < sprite_bountyEventPages.Length; num3++)
		{
			if (_bountyEventPage == num3)
			{
				GLMisc.SetColor(sprite_bountyEventPages[num3], CommonColor.C_FF8560);
			}
			else
			{
				GLMisc.SetColor(sprite_bountyEventPages[num3], CommonColor.C_929292);
			}
		}
	}

	private List<List<int>> GetExtraRewards(GameData_DungeonGeneral generalData)
	{
		if (Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop && generalData != null)
		{
			List<List<int>> list = GLMisc.ParseMultiIntFromStr_noCache(generalData.extraItems);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).Add(2);
			}
			return list;
		}
		return null;
	}
}
