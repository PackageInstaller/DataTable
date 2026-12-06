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

public class UIComponent_DailyBossDungeon : UIComponentBase
{
	[Header("活动详细信息")]
	public UILabel uiLabel_activityName;

	public UILabel uiLabel_activityDay;

	[Header("掉落")]
	public Transform[] trans_dropItems = new Transform[3];

	public UI2DSprite[] sprite_dropItems = new UI2DSprite[3];

	[Header("锁定状态")]
	public GameObject uiObj_open;

	public GameObject uiObj_lock;

	public UILabel uiLabel_lock;

	[Header("多倍掉落")]
	public GameObject[] uiObj_dungeonDrops = new GameObject[3];

	public UILabel[] uiLabel_dungeonDrops = new UILabel[3];

	public GameObject uiObj_dungeonDropLock;

	public UILabel label_dungeonDropLock;

	[Header("额外掉落")]
	public GameObject uiObj_dungeonExtraDrops;

	public UILayoutTable uILayoutTable;

	public GameObject uiObj_dungeonExtraDropLock;

	public UILayoutTable uILayoutTable_lock;

	[Header("背景图")]
	public UITexture uiTexture_bg;

	public UIGrid uiGrid_drop;

	public Transform trans_newRed;

	private int _type;

	private string _lockStr = string.Empty;

	private List<int> _dropItemList;

	public int Type => _type;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (!string.IsNullOrEmpty(_lockStr))
		{
			CommonUI.ShowFloatText(_lockStr);
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBossEntrance });
		Singleton<SignalManager>.Get().Find<Signal_DialyBoss_Enter>()?.Invoke(_type, -1);
	}

	public void Init(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData, int extraCount, int type, bool typeDungeonHasNew)
	{
		_type = type;
		if (baseData == null || dungeonData == null)
		{
			return;
		}
		_lockStr = DataMisc.GetDungeonLockStr(dungeonData, checkChapter: true);
		_dropItemList = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_DAILY_BOSS_PREVIEW_REWARD + type).ParseIntFromStr_noCache();
		GLMisc.SetActive(trans_dropItems, in_enable: false);
		for (int i = 0; i < _dropItemList.Count; i++)
		{
			int id = _dropItemList.get_Item(i);
			GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(id);
			if (data != null && i <= sprite_dropItems.Length)
			{
				GLMisc.SetActive(trans_dropItems[i], in_enable: true);
				GLMisc.SetUI2DSprite(sprite_dropItems[i], MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data.icon));
			}
		}
		uiGrid_drop.Reposition();
		if (string.IsNullOrEmpty(_lockStr))
		{
			GLMisc.SetActive(uiObj_open, in_enable: true);
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			RefreshNewRed();
			GLMisc.SetTextureGray(uiTexture_bg, in_gray: false);
			for (int j = 0; j < sprite_dropItems.Length; j++)
			{
				GLMisc.SetSpriteGray(sprite_dropItems[j], in_gray: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_open, in_enable: false);
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			uiLabel_lock.text = _lockStr;
			GLMisc.SetTextureGray(uiTexture_bg, in_gray: true);
			for (int k = 0; k < sprite_dropItems.Length; k++)
			{
				GLMisc.SetSpriteGray(sprite_dropItems[k], in_gray: true);
			}
		}
	}

	public void RefreshDungeonDrop(int times)
	{
		if (times > 0)
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: true);
			GLMisc.SetActive(uiObj_dungeonDropLock, in_enable: true);
			for (int i = 0; i < uiLabel_dungeonDrops.Length; i++)
			{
				GLMisc.SetText(uiLabel_dungeonDrops[i], GLMisc.StringText("UI_AcitityDungeonDropTimes_" + times));
			}
			GLMisc.SetText(label_dungeonDropLock, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + times));
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: false);
			GLMisc.SetActive(uiObj_dungeonDropLock, in_enable: false);
		}
	}

	public void RefreshExtraDrop(bool isExtra)
	{
		GLMisc.SetActive(uiObj_dungeonExtraDrops, isExtra);
		GLMisc.SetActive(uiObj_dungeonExtraDropLock, isExtra);
		uILayoutTable.Reposition();
		uILayoutTable_lock.Reposition();
	}

	public void CallBack_ClickItem1()
	{
		if (_dropItemList.Count >= 1)
		{
			CommonUI.ShowSuitGroupTips(_dropItemList.get_Item(0));
		}
	}

	public void CallBack_ClickItem2()
	{
		if (_dropItemList.Count >= 2)
		{
			CommonUI.ShowSuitGroupTips(_dropItemList.get_Item(1));
		}
	}

	public void CallBack_ClickItem3()
	{
		if (_dropItemList.Count >= 3)
		{
			CommonUI.ShowSuitGroupTips(_dropItemList.get_Item(2));
		}
	}

	public void RefreshNewRed()
	{
		bool active = Singleton<RedManager>.Get().CheckDailyDungeonHasNewRed(_type);
		GLMisc.SetNewRedPoint(trans_newRed, active);
	}
}
