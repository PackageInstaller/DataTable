using System;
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

public class UIComponent_DailyBossEntrance : UIComponentBase
{
	private static readonly int _MAX_LEVEL_STARS = 3;

	private static readonly int _BOSS_COMP_DIS = 310;

	[Header("关卡序号")]
	public UILabel uiLabel_levelIndex;

	public UILabel uiLabel_levelIndex2;

	public UILabel uiLabel_levelIndex3;

	[Header("关卡星级")]
	public GameObject[] arrObj_stars = new GameObject[_MAX_LEVEL_STARS];

	[Header("已通关状态")]
	public GameObject uiObj_passed;

	[Header("正在进行状态")]
	public GameObject uiObj_gaming;

	[Header("未解锁节点")]
	public GameObject uiObj_locked;

	private GameData_DungeonGeneral _dungeonGeneral;

	private GameData_Dungeon _dungeon;

	private int _index;

	private bool _isSelect;

	private bool _isLock;

	private string _preLevel = "";

	public int RememberIndex;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_isLock)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				_preLevel + Localization.Get("CS_AutoExportText71"),
				string.Empty
			});
		}
	}

	public void CB_ClickStar()
	{
		if (_isSelect)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeonStar });
			Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_StarTip>()?.Invoke(_dungeon, _dungeonGeneral);
		}
	}

	public void InitData(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData, int index)
	{
		_dungeonGeneral = dungeonData;
		_dungeon = baseData;
		_index = index;
		bool flag = DataMisc.IsDungeonUnlock(baseData, isDrama: false);
		flag = dungeonData.preDungeon == "" || Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.preDungeon);
		if (!flag)
		{
			int id = Convert.ToInt32(dungeonData.preDungeon.Split('|')[0]);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(id);
			_preLevel = Localization.Get("CS_AutoExportText72") + data.name;
		}
		if (Singleton<PlayerManager>.Get().Master.Level < dungeonData.playerLevel)
		{
			if (_preLevel != "")
			{
				_preLevel += ",";
			}
			flag = false;
			_preLevel = _preLevel + Localization.Get("CS_AutoExportText73") + dungeonData.playerLevel;
		}
		transform.localPosition = new Vector3(index * _BOSS_COMP_DIS, 0f);
		if (!flag)
		{
			GLMisc.SetActive(uiObj_locked, in_enable: true);
			_isLock = true;
		}
		else
		{
			GLMisc.SetActive(uiObj_locked, in_enable: false);
			RefreshRecommendLevel();
		}
		int count = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(dungeonData.ID).Count;
		for (int i = 0; i < _MAX_LEVEL_STARS; i++)
		{
			GLMisc.SetActive(arrObj_stars[i], i < count);
		}
		UILabel uILabel = uiLabel_levelIndex3;
		UILabel uILabel2 = uiLabel_levelIndex2;
		string text = (uiLabel_levelIndex.text = (index + 1).ToString());
		string text3 = (uILabel2.text = text);
		uILabel.text = text3;
		if (index == RememberIndex)
		{
			DoClick();
		}
	}

	public void RefreshRecommendLevel()
	{
		if (!DataMisc.IsDungeonUnlock(_dungeon, isDrama: false))
		{
			return;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(_dungeon.ID);
		CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
		if (team != null)
		{
			for (int i = 0; i < team.Standings.Length; i++)
			{
				if (i < array.Length)
				{
					TeammateState teammateState = team.GetTeammateState(i);
					array[i] = new CompTeammateData(team.Standings[i], i == 0, teammateState);
				}
			}
		}
		int dungeonCurrentRecommendLevel = GLMisc.GetDungeonCurrentRecommendLevel(array, _dungeon, out var _);
		string text = dungeonCurrentRecommendLevel.ToString();
		if (Singleton<PlayerManager>.Get().Master != null)
		{
			int level = Singleton<PlayerManager>.Get().Master.Level;
			if (level < dungeonCurrentRecommendLevel)
			{
				text = "[FF5863]" + text + "[-]";
			}
			else if (level > dungeonCurrentRecommendLevel)
			{
				text = "[76C477]" + text + "[-]";
			}
		}
	}

	public void SetSelect(bool isSelect)
	{
		_isSelect = isSelect;
		if (isSelect)
		{
			GLMisc.SetActive(uiObj_gaming, in_enable: true);
			GLMisc.SetActive(uiObj_passed, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_passed, in_enable: true);
			GLMisc.SetActive(uiObj_gaming, in_enable: false);
		}
	}
}
