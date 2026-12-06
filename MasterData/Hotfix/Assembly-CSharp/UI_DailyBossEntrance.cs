using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyBossEntrance : UIBase
{
	private static readonly string _DAILY_BOSS_FOLD = "DailyBossEntrance/";

	[Header("背景")]
	public UITexture texture_bg;

	public UITexture texture_boss;

	public UITexture texture_bottomRight;

	public UITexture texture_bottomLeft;

	public UITexture texture_topRight;

	public UITexture texture_topLeft;

	public UITexture texture_diffBg;

	public UI2DSprite sprite_diffBg2;

	public UI2DSprite sprite_diffBg3;

	[Header("弱点")]
	public Transform trans_weakNode;

	public UI2DSprite sprite_weakBg;

	public UI2DSprite[] sprites_weakList = new UI2DSprite[5];

	public UIGrid grid_weak;

	[Header("关卡列表")]
	public NewCommonLoopScrollList loopScrollList;

	[Header("关卡奖励")]
	public UIGrid grid_reward;

	[Header("快速作战")]
	public GameObject uiObj_btnFight;

	public GameObject uiObj_btnSweepActive;

	public GameObject uiObj_btnSweepInactive;

	[Header("未解锁")]
	public Transform trans_lockNode;

	public UILabel label_lockStr;

	[Header("消耗")]
	public Transform trans_coinNode;

	public UI2DSprite sprite_coin;

	public UILabel label_costCoin;

	[Header("困难挑战")]
	public GameObject uiObj_btnDiff;

	public UILabel uiLabel_diff;

	[Header("关卡目标")]
	public GameObject uiObj_goal;

	public GameObject uiObj_goalTitle;

	public Transform trans_goalNode;

	public UILayoutTable layoutTable_goal;

	public UIScrollView scrollView_goal;

	[Header("关卡环境")]
	public GameObject uiObj_env;

	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable layoutTable_env;

	public UILayoutTable layoutTable_chapterInfo;

	[Header("推荐等级")]
	public UILabel uiLabel_recommnedLevel;

	[Header("模式切换")]
	public GameObject uiObj_btnMode;

	public GameObject uiObj_modeLocked;

	public GameObject uiObj_modeUnlocked;

	public UILabel uiLabel_mode;

	public UI2DSprite sprite_mode;

	public GameObject uiObj_modeHard;

	public GameObject uiObj_modeHardEffect;

	public GameObject uiObj_modeHardSprite;

	public GameObject uiObj_modeNormal;

	[Header("箭头")]
	public GameObject uiObj_arrowLeft;

	public GameObject uiObj_arrowRight;

	public GameObject uiObj_actCoin;

	public GameObject uiObj_extraDrop;

	public Component_Coin compCoin;

	public UIInst_TRStamia uIInst_TRStamia;

	private int _nowIndex;

	private Ctrl_DailyDungeonEntrance _ctrlDailyDungeon;

	private List<GameData_DungeonGeneral> _bossDungeonGeneralList = new List<GameData_DungeonGeneral>();

	private UIComponent_DailyBossItem _currSelectItem;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	public override void Init()
	{
		base.Init();
		uIInst_TRStamia.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshChildData>(RefreshDungeonList);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_BossClickDungeon>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_RefreshModelChangeBtn>(CallBack_RefreshModelChangeBtn);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_RefreshArrow>(CallBack_RefreshArrow);
		loopScrollList.refreshFunc = RefreshBossItem;
		_ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeonEntrance>();
		(bool drop, int actId) tuple = Singleton<ActivityCharacterManager>.Get().IsExtraDrop();
		bool item = tuple.drop;
		int item2 = tuple.actId;
		GameData_Item actCoin = Singleton<ActivityCharacterManager>.Get().GetActCoin(item2);
		if ((actCoin != null) & item)
		{
			compCoin.SetItemId(actCoin.ID);
			GLMisc.SetActive(uiObj_actCoin, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_actCoin, in_enable: false);
		}
	}

	public override void Term()
	{
		base.Term();
		uIInst_TRStamia.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshChildData>(RefreshDungeonList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_BossClickDungeon>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_RefreshModelChangeBtn>(CallBack_RefreshModelChangeBtn);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_RefreshArrow>(CallBack_RefreshArrow);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			UnityEngine.Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		ShowOverlayTitle();
	}

	private void ShowOverlayTitle()
	{
		int dungeonType = _ctrlDailyDungeon.GetDungeonType();
		if (GLMisc.IsDailyBossDifficulty(dungeonType))
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_DailyBossTitle" + dungeonType, PrefabName);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_DailyBossTitle" + (dungeonType - 5), PrefabName);
		}
	}

	private void CallBack_OpenAnimEnd()
	{
		PlayAnim("UI_DailyBossEntrance_Loop", 1);
	}

	private void RefreshDungeonList(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData)
	{
		if (listBaseData == null || listDungeonData == null)
		{
			return;
		}
		_bossDungeonGeneralList = listDungeonData;
		loopScrollList.RefreshList(_bossDungeonGeneralList.Count);
		int num = 0;
		for (int i = 0; i < listBaseData.Count; i++)
		{
			if (DataMisc.IsDungeonUnlock(listBaseData.get_Item(i), isDrama: false))
			{
				num = i;
			}
		}
		loopScrollList.AutoMove(Math.Max(0, num - 3));
	}

	private void RefreshBossItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _bossDungeonGeneralList.Count)
		{
			return;
		}
		UIComponent_DailyBossItem compBossItem = trans.GetComponent<UIComponent_DailyBossItem>();
		if (compBossItem == null)
		{
			return;
		}
		GameData_DungeonGeneral dungeonGeneralData = _bossDungeonGeneralList.get_Item(dataIndex);
		if (dungeonGeneralData == null)
		{
			return;
		}
		GameData_Dungeon baseData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonGeneralData.ID);
		if (baseData != null)
		{
			bool flag = DataMisc.IsDungeonUnlock(baseData, isDrama: false);
			bool flag2 = dataIndex == _ctrlDailyDungeon.GetCurrSelectBossIndex();
			compBossItem.RefreshData(!flag, dataIndex, flag2, () =>
			{
				_currSelectItem?.RefreshSelect(isSelect: false);
				_currSelectItem = compBossItem;
				_currSelectItem.RefreshSelect(isSelect: true);
				_currSelectItem.RefreshNewRed(isNew: false);
				_ctrlDailyDungeon.RP_SelectBossItem(dataIndex, dungeonGeneralData, baseData);
			});
			bool flag3 = Singleton<RedManager>.Get().CheckDailyDungeonIsNew(dungeonGeneralData.ID);
			if (flag3)
			{
				Singleton<RedManager>.Get().RemoveDailyDungeonNewRed(dungeonGeneralData.ID);
				Singleton<SignalManager>.Get().Find<RedUpdate_DailyBoss_New>()?.Invoke();
			}
			compBossItem.RefreshNewRed(flag3);
			if (flag2)
			{
				_currSelectItem = compBossItem;
				compBossItem.RefreshNewRed(isNew: false);
			}
		}
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon dungeonBase, GameData_DungeonGeneral dataDungeon)
	{
		if (dungeonBase != null && dataDungeon != null)
		{
			RefreshBg(dataDungeon.type);
			RefreshReward(dataDungeon);
			RefreshLockState(dungeonBase, dataDungeon);
			RefreshBossWeak(dungeonBase);
			RefreshExtraDrop();
			RefreshDungeonEnv(dungeonBase);
			RefreshDungeonStar(dataDungeon);
			RefreshDungeonLevel(dungeonBase);
			ShowOverlayTitle();
		}
	}

	private void RefreshBg(int type)
	{
		if (type == 601 || type == 701 || type == 801 || type == 901)
		{
			type = (type - 1) / 100;
			GLMisc.SetColor(texture_diffBg, "310303");
			GLMisc.SetColor(sprite_diffBg2, "591c1c");
			GLMisc.SetColor(sprite_diffBg3, "200505", 200);
		}
		else
		{
			GLMisc.SetColor(texture_diffBg, "000000");
			GLMisc.SetColor(sprite_diffBg2, "061826");
			GLMisc.SetColor(sprite_diffBg3, "000000", 200);
		}
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("BossBg", _DAILY_BOSS_FOLD + type));
		GLMisc.SetUITexture(texture_boss, GLMisc.LoadUITexture("BossColor", _DAILY_BOSS_FOLD + type));
		GLMisc.SetUITexture(texture_bottomLeft, GLMisc.LoadUITexture("BottomLeft", _DAILY_BOSS_FOLD + type));
		GLMisc.SetUITexture(texture_bottomRight, GLMisc.LoadUITexture("BottomRight", _DAILY_BOSS_FOLD + type));
		GLMisc.SetUITexture(texture_topLeft, GLMisc.LoadUITexture("TopLeft", _DAILY_BOSS_FOLD + type));
		GLMisc.SetUITexture(texture_topRight, GLMisc.LoadUITexture("TopRight", _DAILY_BOSS_FOLD + type));
	}

	private void RefreshReward(GameData_DungeonGeneral dataDungeon)
	{
		Transform transform = grid_reward.transform;
		GLMisc.HideAllChild(transform);
		GLMisc.ReleaseChildItems(transform);
		bool gained = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataDungeon.ID);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.firstRewardType);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshFirst(isFirstType: true);
				uIComponent.RefreshGained(gained);
			}
		}
		if (Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop)
		{
			List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.extraItems);
			for (int num = 0; num < list2.Count; num++)
			{
				int x2 = list2.get_Item(num).x;
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x2);
				if (data2 != null)
				{
					UIComponent_RewardItem uIComponent2 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
					uIComponent2.RefreshData(data2, list2.get_Item(num).y, () =>
					{
						CommonUI.ShowCommonItemTips(data2);
					});
					uIComponent2.RefreshExtra(isExtra: true);
				}
			}
		}
		List<VecInt2> list3 = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.rewardType);
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			int x3 = list3.get_Item(num2).x;
			GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(x3);
			if (data3 != null)
			{
				UIComponent_RewardItem uIComponent3 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent3.RefreshData(data3, list3.get_Item(num2).y, () =>
				{
					CommonUI.ShowCommonItemTips(data3);
				});
				uIComponent3.RefreshFirst(isFirstType: false);
			}
		}
		grid_reward.Reposition();
	}

	private void RefreshLockState(GameData_Dungeon dungeonBase, GameData_DungeonGeneral dataDungeon)
	{
		if (!DataMisc.IsDungeonUnlock(dungeonBase, isDrama: false))
		{
			GLMisc.SetActive(uiObj_btnFight, in_enable: false);
			GLMisc.SetActive(trans_lockNode, in_enable: true);
			GLMisc.SetActive(trans_coinNode, in_enable: false);
			GLMisc.SetActive(uiObj_btnDiff, in_enable: false);
			bool flag = Singleton<PlayerManager>.Get().Master.Level < dataDungeon.playerLevel;
			bool flag2 = !string.IsNullOrEmpty(dataDungeon.preDungeon) && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataDungeon.preDungeon);
			if (flag & flag2)
			{
				GLMisc.SetText(label_lockStr, GLMisc.StringText("UI_DailyBossText6", dataDungeon.playerLevel.ToString()));
			}
			else if (flag && !flag2)
			{
				GLMisc.SetText(label_lockStr, GLMisc.StringText("UI_DailyBossText4", dataDungeon.playerLevel.ToString()));
			}
			else
			{
				GLMisc.SetText(label_lockStr, GLMisc.StringText("UI_DailyBossText7"));
			}
		}
		else
		{
			GLMisc.SetActive(trans_lockNode, in_enable: false);
			if (GLMisc.IsDailyBossDifficulty(dataDungeon.type))
			{
				GLMisc.SetActive(uiObj_btnFight, in_enable: false);
				GLMisc.SetActive(trans_coinNode, in_enable: false);
				GLMisc.SetActive(uiObj_btnDiff, in_enable: true);
				RefreshDifficultyInfo();
			}
			else
			{
				GLMisc.SetActive(uiObj_btnFight, in_enable: true);
				GLMisc.SetActive(trans_coinNode, in_enable: true);
				GLMisc.SetActive(uiObj_btnDiff, in_enable: false);
				RefreshEnterCost(dataDungeon);
				RefreshSweepButton(dataDungeon);
			}
		}
	}

	private void RefreshBossWeak(GameData_Dungeon dungeonBase)
	{
		List<int> dungeonWeak = dungeonBase.DungeonWeak;
		int num = 0;
		GLMisc.HideAllChild(grid_weak.transform);
		for (int i = 0; i < sprites_weakList.Length; i++)
		{
			if (dungeonWeak.Contains(i + 1))
			{
				GLMisc.SetActive(sprites_weakList[i], in_enable: true);
				num++;
			}
			else
			{
				GLMisc.SetActive(sprites_weakList[i], in_enable: false);
			}
		}
		grid_weak.Reposition();
		sprite_weakBg.width = 211 + num * 75;
		GLMisc.SetActive(trans_weakNode, num != 0);
	}

	private void RefreshEnterCost(GameData_DungeonGeneral dataDungeon)
	{
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.succUseItems);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.SetUI2DSprite(sprite_coin, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
				GLMisc.SetText(label_costCoin, list.get_Item(i).y.ToString());
			}
		}
	}

	private void RefreshExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		GLMisc.SetActive(uiObj_extraDrop, item);
	}

	private void RefreshSweepButton(GameData_DungeonGeneral generalData)
	{
		if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(generalData.ID))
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

	private void RefreshDifficultyInfo()
	{
		int dailyBossLimit = Singleton<DungeonDataManager>.Get().DailyBossLimit;
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_DAILY_LIMIT_I);
		GLMisc.SetText(uiLabel_diff, GLMisc.StringText("UI_DailyBossDifficultText4", Math.Max(0, num - dailyBossLimit).ToString(), num.ToString()));
	}

	private void CallBack_RefreshModelChangeBtn(bool active, bool isUnlock, int model)
	{
		if (!active)
		{
			GLMisc.SetActive(uiObj_btnMode, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_btnMode, in_enable: true);
		if (isUnlock)
		{
			GLMisc.SetActive(uiObj_modeLocked, in_enable: false);
			GLMisc.SetActive(uiObj_modeUnlocked, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_modeLocked, in_enable: true);
			GLMisc.SetActive(uiObj_modeUnlocked, in_enable: false);
		}
		if (model == 1)
		{
			GLMisc.SetText(uiLabel_mode, GLMisc.StringText("UI_DailyBossDifficultText2"));
			GLMisc.SetActive(uiObj_modeHard, in_enable: false);
			GLMisc.SetActive(uiObj_modeNormal, in_enable: true);
			return;
		}
		GLMisc.SetText(uiLabel_mode, GLMisc.StringText("UI_DailyBossDifficultText3"));
		GLMisc.SetActive(uiObj_modeHard, in_enable: true);
		GLMisc.SetActive(uiObj_modeNormal, in_enable: false);
		int dailyBossLimit = Singleton<DungeonDataManager>.Get().DailyBossLimit;
		if (GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_DAILY_LIMIT_I) - dailyBossLimit > 0)
		{
			GLMisc.SetActive(uiObj_modeHardEffect, in_enable: true);
			GLMisc.SetActive(uiObj_modeHardSprite, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_modeHardEffect, in_enable: false);
			GLMisc.SetActive(uiObj_modeHardSprite, in_enable: true);
		}
	}

	private void CallBack_RefreshArrow(bool left, bool right)
	{
		GLMisc.SetActive(uiObj_arrowLeft, left);
		GLMisc.SetActive(uiObj_arrowRight, right);
	}

	public void Callback_ClickBossDetails()
	{
		_ctrlDailyDungeon.RP_OpenBossDetails();
	}

	public void CallBack_ClickEnterBtn()
	{
		_ctrlDailyDungeon.RP_TryEnterBoss();
	}

	public void CallBack_ClickSweepBtn()
	{
		_ctrlDailyDungeon.RP_SweepOverBoss();
	}

	public void CallBack_ClickMenu()
	{
	}

	public void CallBack_ClickStamia()
	{
	}

	public void CB_ClickModeChangeBtn()
	{
		if (_ctrlDailyDungeon.RP_ChangeDailyBossMode())
		{
			PlayAnim("UI_DailyBossEntrance_Open", 2);
		}
	}

	public void CB_ClickLeftBtn()
	{
		_ctrlDailyDungeon.RP_SwitchLeftBoss();
		PlayAnim("UI_DailyBossEntrance_Open", 2);
	}

	public void CB_ClickRightBtn()
	{
		_ctrlDailyDungeon.RP_SwitchRightBoss();
		PlayAnim("UI_DailyBossEntrance_Open", 2);
	}

	private void RefreshDungeonStar(GameData_DungeonGeneral generalData)
	{
		if (generalData != null && !string.IsNullOrEmpty(generalData.starCondition))
		{
			GLMisc.SetActive(uiObj_goal, in_enable: true);
			GLMisc.HideAllChild(uiObj_goal.transform);
			GLMisc.SetActive(uiObj_goalTitle, in_enable: true);
			List<int> dungeonChallengeStar = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(generalData.ID);
			List<int> list = generalData.starCondition.ParseIntFromStr_noCache();
			for (int i = 0; i < list.Count; i++)
			{
				UINode_DailyBossGoal component = GLMisc.GetChildWithClone(uiObj_goal.transform, i.ToString(), trans_goalNode).GetComponent<UINode_DailyBossGoal>();
				if (component != null)
				{
					component.RefreshData(list.get_Item(i));
					component.RefreshState(dungeonChallengeStar.Count >= i + 1);
				}
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_goal, in_enable: false);
		}
		layoutTable_goal.Reposition();
		scrollView_goal.DisableSpring();
		scrollView_goal.MoveTo(Vector3.zero);
	}

	private void RefreshDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null || (string.IsNullOrEmpty(dungeonData.startBuffGroupPlayer) && string.IsNullOrEmpty(dungeonData.startBuffGroupMonster)))
		{
			GLMisc.SetActive(uiObj_env, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_env, in_enable: true);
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
					GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(k));
					if (data != null && !string.IsNullOrEmpty(data.groupEffect))
					{
						if (k < _listEnv.Count)
						{
							UINode_envDesc uINode_envDesc = _listEnv.get_Item(k);
							uINode_envDesc.RefreshData(data.icon, data.groupEffect);
							GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
						}
						else
						{
							UINode_envDesc uINode_envDesc2 = UnityEngine.Object.Instantiate(uiNode_instEnv, layoutTable_env.transform);
							uINode_envDesc2.RefreshData(data.icon, data.groupEffect);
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
						GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
						if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
						{
							uINode_envDesc3.RefreshData(data2.icon, data2.groupEffect);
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
			layoutTable_env.Reposition();
		}
		layoutTable_chapterInfo.Reposition();
	}

	private void RefreshDungeonLevel(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiLabel_recommnedLevel.text = dungeonData.GetRecommendPlayerLevel.ToString();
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
}
