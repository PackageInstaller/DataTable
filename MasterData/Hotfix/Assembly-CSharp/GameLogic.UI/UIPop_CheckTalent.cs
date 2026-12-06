using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_CheckTalent : UIBase
{
	[Header("\ufffd\ufffd\ufffd\ufffd״\u032c")]
	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	[Header("\ufffd츳\ufffd\ufffd\ufffd\ufffd")]
	public UILabel uiLabel_nameActive;

	public UILabel uiLabel_nameInactive;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	public UILabel uiLabel_descActive;

	public UILabel uiLabel_descInactive;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffdб\ufffd")]
	public UICtrl_ConsumeList uiCtrl_consume;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	public UILabel uiLabel_coin;

	[Header("\ufffd\ufffdϢ")]
	public UILabel uiLabel_tip;

	[Header("״\u032c")]
	public GameObject uiObj_learnable;

	public GameObject uiObj_unLearnable;

	[Header("启用/升级")]
	public UILabel uiLabel_btnActivate;

	[Header("满级提示")]
	public UILabel uiLabel_max;

	private Ctrl_Talent _ctrl;

	private TalentNode _talent;

	private int _stage;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TalentPop_RefreshTalent>(CallBack_RefreshTalent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TalentPop_RefreshState>(CallBack_RefreshState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Talent>();
		_stage = 0;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestPopCheck();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TalentPop_RefreshTalent>(CallBack_RefreshTalent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TalentPop_RefreshState>(CallBack_RefreshState);
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		CallBack_RefreshTalent(_stage, _talent);
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		Singleton<SignalManager>.Get().Find<Signal_Flush_TalentPop_ClosePop>()?.Invoke();
	}

	public void CB_Learn()
	{
		_ctrl.RP_LearnTalent();
	}

	public void CB_UnLearn()
	{
		CommonUI.ShowFloatText(Localization.Get("Prefab_Talent576"));
	}

	public void CB_Undo()
	{
		_ctrl.RP_UndoTalent(() =>
		{
			CB_BottomBack();
		}, null);
	}

	public void CB_Coin()
	{
		_ctrl.RP_CheckCoin();
	}

	private void CallBack_RefreshTalent(int stage, TalentNode talent)
	{
		if (talent == null || talent.Owner == null)
		{
			return;
		}
		_stage = stage;
		_talent = talent;
		if (_stage == 0)
		{
			uiLabel_btnActivate.text = Localization.Get("Prefab_AutoExportText127");
			uiLabel_max.text = Localization.Get("UI_Active");
		}
		else
		{
			uiLabel_btnActivate.text = Localization.Get("UI_FunctionNameText31");
			uiLabel_max.text = Localization.Get("CS_AutoExportText120");
		}
		RefreshDesc();
		uiLabel_tip.text = string.Empty;
		if (!talent.Active)
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
			bool flag = true;
			if (flag && talent.Data.level > 0 && talent.Data.level > talent.Owner.Level)
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_BuddyLevelLimit"), talent.Owner.BindChar.Name, talent.Data.level);
				flag = false;
			}
			if (flag && talent.Data.breakLevel > 0 && talent.Data.breakLevel > talent.Owner.LevelBreak)
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_BuddyLevelBreakLimit"), talent.Data.breakLevel);
				flag = false;
			}
			if (flag)
			{
				bool flag2 = true;
				for (int i = 0; i < talent.Parents.Count; i++)
				{
					if (!talent.Parents.get_Item(i).Active)
					{
						flag2 = false;
						break;
					}
				}
				if (!flag2)
				{
					uiLabel_tip.text = Localization.Get("UI_UnlockTalentPre");
				}
			}
			List<VecInt2> list = new List<VecInt2>();
			for (int j = 0; j < talent.Cost.Count; j++)
			{
				if (talent.Cost.get_Item(j).x == GlobalConfig.ITEM_CSV_ID_GOLD)
				{
					if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(talent.Cost.get_Item(j).x) >= talent.Cost.get_Item(j).y)
					{
						uiLabel_coin.text = talent.Cost.get_Item(j).y.ToString();
					}
					else
					{
						uiLabel_coin.text = "[FF0000]" + talent.Cost.get_Item(j).y + "[-]";
					}
				}
				else
				{
					list.Add(talent.Cost.get_Item(j));
				}
			}
			uiCtrl_consume.RefreshData(list);
		}
		else
		{
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
		}
	}

	private void RefreshDesc()
	{
		if (_talent != null)
		{
			uiLabel_nameActive.text = string.Format("{0} {1}{2}", _talent.Data.name, Localization.Get("UI__LV"), _stage + 1);
			uiLabel_descActive.text = _talent.Data.desc;
			uiLabel_nameInactive.text = string.Format("{0} {1}{2}", _talent.Data.name, Localization.Get("UI__LV"), _stage + 1);
			uiLabel_descInactive.text = _talent.Data.desc;
		}
	}

	private void CallBack_RefreshState(TalentNode talent)
	{
		if (talent == null)
		{
			return;
		}
		if (talent.Learnable)
		{
			GLMisc.SetActive(uiObj_learnable, in_enable: true);
			GLMisc.SetActive(uiObj_unLearnable, in_enable: false);
			return;
		}
		if (talent.Active)
		{
			GLMisc.SetActive(uiObj_learnable, in_enable: false);
			GLMisc.SetActive(uiObj_unLearnable, in_enable: true);
			return;
		}
		bool flag = false;
		if (talent.Data.level > talent.Owner.Level)
		{
			flag = true;
		}
		if (talent.Data.breakLevel > talent.Owner.LevelBreak)
		{
			flag = true;
		}
		bool flag2 = true;
		for (int i = 0; i < talent.Parents.Count; i++)
		{
			if (!talent.Parents.get_Item(i).Active)
			{
				flag2 = false;
				break;
			}
		}
		flag |= !flag2;
		GLMisc.SetActive(uiObj_learnable, !flag);
		GLMisc.SetActive(uiObj_unLearnable, flag);
	}
}
