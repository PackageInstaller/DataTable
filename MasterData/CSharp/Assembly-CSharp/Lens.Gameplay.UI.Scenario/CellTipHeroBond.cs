using System;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellTipHeroBond : UIModule
{
	protected const string GO_MAX = "go_max";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string MODULE_BOND_BAR = "module_bondBar";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string GO_UP = "go_up";

	protected const string GO_BOND = "go_bond";

	protected const string TXT_UNLOCK = "txt_unlock";

	protected const string GO_BOND_BAR = "go_bond_bar";

	protected const string GO_LOCK_ICON = "go_lock_icon";

	protected const string GO_BG_BLUE = "go_bg_blue";

	protected const string GO_BG_PINK = "go_bg_pink";

	protected const string GO_HERO = "go_hero";

	protected const string GO_NPC = "go_npc";

	protected const string GO_KIBO = "go_kibo";

	protected const string IMG_HERO = "img_hero";

	protected const string IMG_NPC = "img_npc";

	protected const string IMG_KIBO = "img_kibo";

	protected GameObjectBinderWrapBool m_goMax;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected UIBindingBinderWrap<ModuleBondBar> m_moduleBondBar;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected GameObjectBinderWrapBool m_goUp;

	protected GameObjectBinderWrapBool m_goBond;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlock;

	protected GameObjectBinderWrapBool m_goBondBar;

	protected GameObjectBinderWrapBool m_goLockIcon;

	protected GameObjectBinderWrapBool m_goBgBlue;

	protected GameObjectBinderWrapBool m_goBgPink;

	protected GameObjectBinderWrapBool m_goHero;

	protected GameObjectBinderWrapBool m_goNpc;

	protected GameObjectBinderWrapBool m_goKibo;

	protected LPhotoImageBinderWrap<string> m_imgHero;

	protected LImageBinderWrap<string> m_imgNpc;

	protected LImageBinderWrap<string> m_imgKibo;

	protected const string ANIM = "anim";

	protected const string ANIM_BOND_BAR = "anim_bond_bar";

	protected const string STATUS_CTRL = "statusCtrl";

	protected Animation m_anim;

	protected Animation m_animBondBar;

	protected LStatusCtrl m_statusCtrl;

	public Action<CellTipHeroBond> onCloseCallback;

	private string animOut;

	private TimerComponent timer;

	public float time = 2f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_animBondBar = bind.GetComponent<Animation>("anim_bond_bar");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("statusCtrl");
		m_goMax = new GameObjectBinderWrapBool("go_max", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_moduleBondBar = new UIBindingBinderWrap<ModuleBondBar>("module_bondBar", bind, this);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goUp = new GameObjectBinderWrapBool("go_up", bind);
		m_goBond = new GameObjectBinderWrapBool("go_bond", bind);
		m_txtUnlock = new LTextMeshProUGUIBinderWrap<string>("txt_unlock", bind);
		m_goBondBar = new GameObjectBinderWrapBool("go_bond_bar", bind);
		m_goLockIcon = new GameObjectBinderWrapBool("go_lock_icon", bind);
		m_goBgBlue = new GameObjectBinderWrapBool("go_bg_blue", bind);
		m_goBgPink = new GameObjectBinderWrapBool("go_bg_pink", bind);
		m_goHero = new GameObjectBinderWrapBool("go_hero", bind);
		m_goNpc = new GameObjectBinderWrapBool("go_npc", bind);
		m_goKibo = new GameObjectBinderWrapBool("go_kibo", bind);
		m_imgHero = new LPhotoImageBinderWrap<string>("img_hero", bind);
		m_imgNpc = new LImageBinderWrap<string>("img_npc", bind);
		m_imgKibo = new LImageBinderWrap<string>("img_kibo", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBondBar.Dispose();
	}

	public override void Created()
	{
		m_statusCtrl.Bind(bind);
		timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		timer.AddTimerOnce(OnTimerOut, time);
	}

	private void OnTimerOut(float t)
	{
		AnimationClip clip = m_anim.GetClip(animOut);
		if (clip != null)
		{
			m_anim.Play(animOut);
			timer.AddTimerOnce(OnTimerClose, clip.length);
		}
		else
		{
			OnTimerClose(0f);
		}
	}

	private void OnTimerClose(float t)
	{
		onCloseCallback?.Invoke(this);
	}

	private void SetHeadIcon(int assistID)
	{
		if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			MJLog.LogError("assisID：{0}数据找不到", assistID.ToString());
			return;
		}
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistID);
		if (data == null)
		{
			MJLog.LogError("assisID：{0}配置找不到", assistID.ToString());
			return;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
		if (data2 == null)
		{
			MJLog.LogError("assisID：{0}配置找不到", assistID.ToString());
		}
		else if (data.assisttype == 1)
		{
			if (data2.assistoriginid > 0)
			{
				m_goKibo.Value = false;
				m_goNpc.Value = false;
				m_goHero.Value = true;
				AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LPhotoImage>("img_hero"), value);
			}
			else
			{
				m_goKibo.Value = false;
				m_goNpc.Value = true;
				m_goHero.Value = false;
				AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LImage>("img_npc"), value);
			}
		}
		else
		{
			m_goKibo.Value = true;
			m_goNpc.Value = false;
			m_goHero.Value = false;
			AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LImage>("img_kibo"), value);
		}
	}

	public void AssistBondTrain(int assistID)
	{
		m_anim.Play("anim_ScenarioTips_TipHerobond_UpgradeFetter_in_s");
		animOut = "anim_ScenarioTips_TipHerobond_UpgradeFetter_out_s";
		if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			MJLog.LogError("assisID：{0}数据找不到", assistID.ToString());
			return;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
		if (data == null)
		{
			MJLog.LogError("assisID：{0}配置找不到", assistID.ToString());
			return;
		}
		SetHeadIcon(assistID);
		m_txtName.Value = data.name.value;
		m_txtDesc.Value = data.traindesc.value;
		m_moduleBondBar.Value.SetAssistID(assistID);
		m_goMax.Value = false;
		m_statusCtrl.ChangeStatus(3);
	}

	public void AssistLevelup(int assistID)
	{
		if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			MJLog.LogError("assisID：{0}数据找不到", assistID.ToString());
			return;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
		if (data == null)
		{
			MJLog.LogError("assisID：{0}配置找不到", assistID.ToString());
			return;
		}
		SetHeadIcon(assistID);
		m_txtName.Value = data.name.value;
		m_txtDesc.Value = data.unlockdesc.value;
		m_moduleBondBar.Value.PrepareLevelUpAnimation(assistID);
		m_goMax.Value = m_moduleBondBar.Value.GetIsBondMax();
		m_statusCtrl.ChangeStatus(0);
		if (m_moduleBondBar.Value.GetIsBondMax())
		{
			m_anim.Play("anim_ScenarioTips_TipHerobond_UpgradeMax_in");
			animOut = "anim_ScenarioTips_TipHerobond_UpgradeMax_out";
		}
		else
		{
			m_anim.Play("anim_ScenarioTips_TipHerobond_Upgrade_in");
			animOut = "anim_ScenarioTips_TipHerobond_Upgrade_out";
		}
		if (m_moduleBondBar.Value.GetBondMax() == 2)
		{
			m_animBondBar.Play("anim_moduleScenarioProgress_schedule_2_" + value.level);
		}
		else
		{
			m_animBondBar.Play("anim_moduleScenarioProgress_schedule_" + value.level);
		}
	}

	public void NewAssist(int assistID)
	{
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Bond_Success");
		m_anim.Play("anim_ScenarioTips_TipHerobond_UnlockCharacter_in");
		animOut = "anim_ScenarioTips_TipHerobond_UnlockCharacter_out";
		if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			MJLog.LogError("assisID：{0}数据找不到", assistID.ToString());
			return;
		}
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistID);
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
		if (data == null || data == null)
		{
			MJLog.LogError("assisID：{0}配置找不到", assistID.ToString());
			return;
		}
		SetHeadIcon(assistID);
		m_txtName.Value = data2.name.value;
		m_txtDesc.Value = data2.unlockdesc.value;
		m_goMax.Value = false;
		m_moduleBondBar.Value.SetAssistID(assistID);
		m_statusCtrl.ChangeStatus(data.assisttype);
	}
}
