using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_DailyDungeon : UIComponentBase
{
	[Header("背景")]
	public UITexture texture_bg;

	public UITexture texture_name;

	[Header("锁定")]
	public Transform trans_locked;

	public UILabel label_locked;

	public GameObject uiObj_dungeonDrops;

	public UILabel uiLabel_dungeonDrop;

	public GameObject uiObj_extraDrop;

	public Transform trans_newRed;

	private int _type;

	private int _unlockLevel;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_EnterActivity>()?.Invoke(_type);
	}

	public void CB_CheckReward()
	{
		List<int> list = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_DAILY_DUNGEON_PREVIEW_REWARD + _type).ParseIntFromStr_noCache();
		if (list != null && list.Count > 0)
		{
			int id = list.get_Item(0);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			if (data != null)
			{
				CommonUI.ShowCommonItemTips(data);
			}
		}
	}

	public void Init(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData, int type)
	{
		_type = type;
		if (baseData != null && dungeonData != null)
		{
			EnumSystemOpen enumSystemOpen = EnumSystemOpen.DailyDungeon_Exp;
			enumSystemOpen = _type switch
			{
				3 => EnumSystemOpen.DailyDungeon_Gold, 
				2 => EnumSystemOpen.DailyDungeon_Equip, 
				5 => EnumSystemOpen.DailyDungeon_Talent, 
				_ => EnumSystemOpen.DailyDungeon_Exp, 
			};
			int level = Singleton<PlayerManager>.Get().Master.Level;
			if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(enumSystemOpen))
			{
				GLMisc.SetTextureGray(texture_bg, in_gray: true);
				GLMisc.SetTextureGray(texture_name, in_gray: true);
				GLMisc.SetActive(trans_locked, in_enable: true);
				GLMisc.SetText(label_locked, GLMisc.StringText(Singleton<SystemOpenManager>.Get().GetCloseNotifyText(enumSystemOpen)));
			}
			else if (dungeonData.playerLevel > level)
			{
				_unlockLevel = dungeonData.playerLevel;
				GLMisc.SetTextureGray(texture_bg, in_gray: true);
				GLMisc.SetTextureGray(texture_name, in_gray: true);
				GLMisc.SetActive(trans_locked, in_enable: true);
				GLMisc.SetText(label_locked, GLMisc.StringText("DailyDungeonLevelLock", _unlockLevel.ToString()));
			}
			else
			{
				GLMisc.SetTextureGray(texture_bg, in_gray: false);
				GLMisc.SetTextureGray(texture_name, in_gray: false);
				GLMisc.SetActive(trans_locked, in_enable: false);
			}
			RefreshNewRed();
		}
	}

	public void RefreshNewRed()
	{
		bool active = Singleton<RedManager>.Get().CheckDailyDungeonHasNewRed(_type);
		GLMisc.SetNewRedPoint(trans_newRed, active, 540, 225);
	}

	public void RefreshDungeonDrop(int times)
	{
		if (times > 0)
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: true);
			GLMisc.SetText(uiLabel_dungeonDrop, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + times));
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: false);
		}
	}

	public void RefreshDungeonExtraDrop(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extraDrop, isExtra);
	}
}
