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
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueTreasure : UIBase
{
	public UIScrollView uIScrollView;

	public UIGrid grid_reward;

	public UILabel label_content;

	public UILabel label_stamina;

	public UILabel label_leftBtn;

	[Header("多倍掉落")]
	public GameObject uiObj_dungeonDrop;

	public UILabel label_dungeonDropNum;

	private Ctrl_Rogue _ctrl_rogue;

	private int _currStamina;

	private int _needStamina;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueTreasure_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueTreasure_RefreshTitle>(CallBack_RefreshTitle);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueTreasure_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueTreasure_RefreshTitle>(CallBack_RefreshTitle);
	}

	public void CallBack_RefreshTitle(bool isAgain)
	{
		if (isAgain)
		{
			GLMisc.SetText(label_content, GLMisc.StringText("UI_RogueTreasureText8", _needStamina.ToString()));
		}
	}

	public void CallBack_RefreshPanel(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (baseData == null)
		{
			return;
		}
		GameData_Rogue rogueData = DataMisc.GetRogueData(baseData.area, baseData.difficulty);
		if (rogueData == null)
		{
			return;
		}
		_needStamina = rogueData.Expend;
		GLMisc.SetText(label_content, GLMisc.StringText("UI_RogueTreasureText1", _needStamina.ToString()));
		RefreshStaminaText(Singleton<PlayerManager>.Get().Master.Stamina, Singleton<PlayerManager>.Get().Master.MaxStaminia);
		GLMisc.HideAllChild(grid_reward.transform);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(rogueData.ExtrItems);
		if (Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int x = list.get_Item(i).x;
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				if (data != null)
				{
					UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.gameObject.transform);
					uIComponent.RefreshData(data, -1, () =>
					{
						CommonUI.ShowCommonItemTips(data);
					});
					uIComponent.RefreshExtra(isExtra: true);
				}
			}
		}
		List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(rogueData.BadgeDrop);
		for (int num = 0; num < list2.Count; num++)
		{
			int x2 = list2.get_Item(num).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x2);
			if (data2 != null)
			{
				UIComponent_RewardItem uIComponent2 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform);
				uIComponent2.RefreshData(data2, list2.get_Item(num).y, () =>
				{
					CommonUI.ShowCommonItemTips(data2);
				});
				uIComponent2.RefreshFirst(isFirstType: false);
			}
		}
		grid_reward.Reposition();
		if (grid_reward.transform.childCount > 5)
		{
			uIScrollView.ResetPosition();
		}
		int num2 = DataMisc.GetRogueTemplates(baseData.templateType).Count - 1;
		int floor = baseData.floor;
		if (num2 == floor)
		{
			GLMisc.SetText(label_leftBtn, GLMisc.StringText("UI_RogueTreasureText7"));
		}
		else
		{
			GLMisc.SetText(label_leftBtn, GLMisc.StringText("UI_RogueTreasureText5"));
		}
		RefreshDungeonDrop();
	}

	public void CallBack_RefreshStamina(int stamina, int staminaMax)
	{
		RefreshStaminaText(stamina, staminaMax);
	}

	private void RefreshStaminaText(int stamina, int staminaMax)
	{
		_currStamina = stamina;
		int num = staminaMax;
		if (_currStamina < _needStamina)
		{
			GLMisc.SetText(label_stamina, CommonColor.WRed(_currStamina.ToString()) + "/" + num);
		}
		else
		{
			GLMisc.SetText(label_stamina, CommonColor.WColor(_currStamina.ToString(), "d0ff95") + "/" + num);
		}
	}

	private void RefreshDungeonDrop()
	{
		GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		GameData_ActivityDungeonDrop dungeonDropGamedata = controller.GetDungeonDropGamedata(10);
		if (dungeonDropGamedata != null)
		{
			GLMisc.SetActive(uiObj_dungeonDrop, in_enable: true);
			int dungeonDropRewardCount = controller.GetDungeonDropRewardCount(dungeonDropGamedata.ID);
			int limitNum = dungeonDropGamedata.LimitNum;
			string current = ((dungeonDropRewardCount >= limitNum) ? "[ff0000]0[-]" : (limitNum - dungeonDropRewardCount).ToString());
			string dungeonDropRewardCountDesc = controller.GetDungeonDropRewardCountDesc(dungeonDropGamedata, current, limitNum);
			GLMisc.SetText(label_dungeonDropNum, dungeonDropRewardCountDesc);
		}
	}

	public void CB_ClickGiveUpBtn()
	{
		CB_BottomBack();
		_ctrl_rogue.RP_ChooseTreasure(isOpen: false);
	}

	public void CB_ClickSureBtn()
	{
		if (_currStamina < _needStamina)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeStamina });
		}
		else
		{
			CB_BottomBack();
			_ctrl_rogue.RP_ChooseTreasure(isOpen: true);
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
