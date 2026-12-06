using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ActivityDungeonStageRewardSup : UIBase
{
	private static readonly int _FULL_PROG_LENGTH = 646;

	public UILabel uiLabel_num;

	public UILabel uiLabel_name;

	public UILabel uiLabel_prog;

	public UI2DSprite uiSprite_prog;

	public GameObject uiObj_count;

	public UILabel uiLabel_count;

	public GameObject uiObj_got;

	public UI2DSprite uiSprite_item;

	public UI2DSprite uiSprite_core;

	[Header("一键领取")]
	public BoxCollider boxCollider;

	public UI2DSprite sprite_btn;

	public UICtrl_StageRewardList uiCtrl_stageRewardList;

	private Ctrl_ActivityCharacterSup _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshRewardInfo>(CallBack_RefreshChapterInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshFinishRewardState>(CallBack_RefreshFinishProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStageRewardState>(CallBack_RefreshStageProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshQuickBtnState>(CallBack_RefreshQuickGetBtn);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestRewardData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshRewardInfo>(CallBack_RefreshChapterInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshFinishRewardState>(CallBack_RefreshFinishProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStageRewardState>(CallBack_RefreshStageProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshQuickBtnState>(CallBack_RefreshQuickGetBtn);
	}

	public void CB_GetFinishReward()
	{
		_ctrl.RP_ShowFinishReward();
	}

	public void CB_QuickGet()
	{
		_ctrl.RP_GetAllReward();
	}

	private void CallBack_RefreshChapterInfo(GameData_DungeonChapterActivity chapterData)
	{
		if (chapterData == null || string.IsNullOrEmpty(chapterData.finishRewardShow))
		{
			return;
		}
		uiLabel_num.text = chapterData.num;
		uiLabel_name.text = chapterData.name;
		string[] array = chapterData.finishRewardShow.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
			if (data != null)
			{
				if (data.itemType == 102)
				{
					GLMisc.SetUI2DSprite(uiSprite_core, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon));
					GLMisc.SetUI2DSprite(uiSprite_item, null);
					GLMisc.SetActive(uiObj_count, in_enable: false);
				}
				else if (data.itemType == 103)
				{
					GLMisc.SetUI2DSprite(uiSprite_item, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon));
					GLMisc.SetUI2DSprite(uiSprite_core, null);
					GLMisc.SetActive(uiObj_count, in_enable: false);
				}
				else
				{
					GLMisc.SetUI2DSprite(uiSprite_item, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon));
					GLMisc.SetUI2DSprite(uiSprite_core, null);
					GLMisc.SetActive(uiObj_count, in_enable: true);
					uiLabel_count.text = GLMisc.DealItemNum(result2);
				}
			}
		}
		uiCtrl_stageRewardList.RefreshData(chapterData);
	}

	private void CallBack_RefreshFinishProg(VecInt3 prog)
	{
		uiLabel_prog.text = prog.x + "/" + prog.y;
		if (prog.x == 0)
		{
			uiSprite_prog.alpha = 0f;
		}
		else
		{
			uiSprite_prog.alpha = 1f;
			uiSprite_prog.width = (int)((float)prog.x / (float)prog.y * (float)_FULL_PROG_LENGTH);
		}
		if (prog.z == 1)
		{
			GLMisc.SetColor(uiSprite_item, CommonColor.C_666666);
			GLMisc.SetColor(uiSprite_core, CommonColor.C_666666);
			GLMisc.SetActive(uiObj_got, in_enable: true);
		}
		else
		{
			GLMisc.SetColor(uiSprite_item, CommonColor.C_FFFFFF);
			GLMisc.SetColor(uiSprite_core, CommonColor.C_FFFFFF);
			GLMisc.SetActive(uiObj_got, in_enable: false);
		}
	}

	private void CallBack_RefreshStageProg(int current, List<int> listReward)
	{
		uiCtrl_stageRewardList.RefreshProg(current, listReward);
	}

	private void CallBack_RefreshQuickGetBtn(bool canGet)
	{
		if (canGet)
		{
			GLMisc.SetSpriteGray(sprite_btn, in_gray: false);
		}
		else
		{
			GLMisc.SetSpriteGray(sprite_btn, in_gray: true);
		}
	}
}
