using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_DailyDungeonEntrance : UIComponentBase
{
	private static readonly int MAX_STARS = 3;

	[Header("Normal状态")]
	public GameObject uiObj_normal;

	[Header("Lock状态")]
	public GameObject uiObj_lock;

	[Header("Select状态")]
	public GameObject uiObj_select;

	public GameObject uiObj_normalSelect;

	public GameObject uiObj_specialSelect;

	[Header("解锁星级")]
	public GameObject[] arrObj_stars = new GameObject[MAX_STARS];

	[Header("详细信息")]
	public UILabel uiLabel_name;

	[Header("最新状态")]
	public GameObject uiObj_new;

	[Header("关卡类型")]
	public UI2DSprite sprite_icon;

	[Header("奔跑标志")]
	public GameObject uiObj_runIcon;

	public Animation _animation;

	private int _index;

	private GameData_DungeonGeneral _dataDungeon;

	private GameData_Dungeon _dataBase;

	private bool _isPass;

	private string _preLevel = "";

	public bool IsPass => _isPass;

	public GameData_Dungeon DataBase => _dataBase;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		UI_DungeonEntrancePop uI = MonoSingleton<UIMgr>.Get().GetUI<UI_DungeonEntrancePop>(Name_UI.UI_DungeonEntrancePop);
		if (uI != null)
		{
			uI.CB_BottomBack();
			Invoke("OpenDetail", 0.5f);
		}
		else
		{
			OpenDetail();
		}
	}

	private void OpenDetail()
	{
		if (!_isPass)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				_preLevel + Localization.Get("CS_AutoExportText80"),
				string.Empty
			});
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_ShowDetail>()?.Invoke(_dataBase, _dataDungeon);
		}
	}

	public void InitData(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData, int index, int career)
	{
		if (baseData == null || dungeonData == null)
		{
			return;
		}
		_index = index;
		_dataBase = baseData;
		_dataDungeon = dungeonData;
		_isPass = dungeonData.preDungeon == "" || Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.preDungeon);
		if (!_isPass)
		{
			int id = Convert.ToInt32(dungeonData.preDungeon.Split('|')[0]);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(id);
			_preLevel = Localization.Get("CS_AutoExportText81") + data.name;
		}
		if (Singleton<PlayerManager>.Get().Master.Level < dungeonData.playerLevel)
		{
			if (_preLevel != "")
			{
				_preLevel += ",";
			}
			_isPass = false;
			_preLevel = _preLevel + Localization.Get("CS_AutoExportText82") + dungeonData.playerLevel;
		}
		GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().DailyDungeonEntrance.GetSprite(GetIconName(dungeonData.type, career)));
		if (!_isPass)
		{
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetActive(uiObj_normal, in_enable: true);
			GLMisc.SetColor(sprite_icon, GLMisc.Color(160, 160, 160));
		}
		else
		{
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_normal, in_enable: true);
			GLMisc.SetColor(sprite_icon, Color.white);
		}
		if (!_isPass)
		{
			GLMisc.SetActive(uiObj_new, in_enable: false);
		}
		int count = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(_dataBase.ID).Count;
		for (int i = 0; i < MAX_STARS; i++)
		{
			GLMisc.SetActive(arrObj_stars[i], i < count);
		}
		uiLabel_name.text = _dataBase.name;
		bool flag = Singleton<RedManager>.Get().CheckDailyDungeonIsNew(_dataBase.ID);
		if (flag)
		{
			Singleton<RedManager>.Get().RemoveDailyDungeonNewRed(_dataBase.ID);
			if (dungeonData.type == 4)
			{
				Singleton<SignalManager>.Get().Find<RedUpdate_CareerDungeon_New>()?.Invoke();
			}
			else
			{
				Singleton<SignalManager>.Get().Find<RedUpdate_DailyDungeon_New>()?.Invoke();
			}
		}
		GLMisc.SetActive(uiObj_new, flag);
	}

	public void PlayOpenAnim()
	{
		_animation?.Play("UIComponent_DailyDungeonEntrance_Open");
	}

	private string GetIconName(int type, int career)
	{
		return type switch
		{
			4 => career switch
			{
				2 => "Icon-干涉", 
				3 => "Icon-奇袭", 
				4 => "Icon-诡秘", 
				5 => "Icon-毁灭", 
				6 => "Icon-超能", 
				_ => "Icon-援护", 
			}, 
			2 => "Icon-记忆本", 
			3 => "Icon-金币本", 
			5 => "Icon-技能本", 
			_ => "Icon-经验本", 
		};
	}
}
