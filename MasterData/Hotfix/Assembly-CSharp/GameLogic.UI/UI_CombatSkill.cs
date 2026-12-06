using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CombatSkill : UIBase
{
	public static readonly int SWITCH_COUNT = 2;

	public static readonly int LIGHT_WIDTH_BASE = 196;

	public static readonly int LIGHT_Y_BASE = -82;

	public static readonly int LIGHT_Y_INCRE = 188;

	public static readonly int MAX_SKILL_USAGE_COUNT = 4;

	public static readonly float hpStart = 0.457f;

	public static readonly float hpEnd = 0.895f;

	public static readonly float rageStart = 0.666f;

	public static readonly float rageEnd = 0.896f;

	public UI2DSprite uiSprite_commonSkillIcon;

	public UI2DSprite uiSprite_commonSkillCd;

	public UILabel uiLabel_commonSkillCd;

	public UI2DSprite[] arrSprite_commonSkillUsageCountRing = new UI2DSprite[MAX_SKILL_USAGE_COUNT];

	public UI2DSprite[] arrSprite_commonSkillUsageCountRingBG = new UI2DSprite[MAX_SKILL_USAGE_COUNT];

	[HideInInspector]
	public UI2DSprite uiSprite_commonSkillUsageCountRing;

	public GameObject uiObj_ougiEffect;

	public UI2DSprite uiSprite_ougiSkillIcon;

	public UI2DSprite uiSprite_ougiSkillRechargeCd;

	public UI2DSprite uiSprite_ougiSkillRechargeLine;

	public UI2DSprite uiSprite_ougiRechargeRing;

	public UI2DSprite uiSprite_ougiRechargeBG3;

	public UI2DSprite uiSprite_ougiSkillTimeCd;

	public UILabel uiLabel_ougiSkillCd;

	public GameObject[] arrObj_btnSwitch = new GameObject[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchIcon = new UI2DSprite[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchSoul = new UI2DSprite[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchSoulBG = new UI2DSprite[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchHp = new UI2DSprite[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchRage = new UI2DSprite[SWITCH_COUNT];

	public UI2DSprite[] arrSprite_switchCd = new UI2DSprite[SWITCH_COUNT];

	public GameObject[] arrObj_switchEffect = new GameObject[SWITCH_COUNT];

	public GameObject[] arrObj_appearEffect = new GameObject[SWITCH_COUNT];

	private Ctrl_Combat _ctrl_Combat;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateSkillState>(CallBack_RefreshSkillState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetTeammate>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetSkillButton>(CallBack_SetSkillButton);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateSoulSkill>(CallBack_UpdateSoulSkill);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateQTESkill>(CallBack_UpdateQTESkill);
		base.Init();
		_ctrl_Combat = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Combat>();
		DelayInvoke(0.1f, () =>
		{
			_ctrl_Combat.RP_InitQTEEffect();
		});
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateSkillState>(CallBack_RefreshSkillState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetTeammate>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetSkillButton>(CallBack_SetSkillButton);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateSoulSkill>(CallBack_UpdateSoulSkill);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateQTESkill>(CallBack_UpdateQTESkill);
	}

	public void CB_Atttack()
	{
	}

	public void CB_CommonSkill()
	{
	}

	public void CB_Ougi()
	{
	}

	public void CB_Switch1()
	{
		_ctrl_Combat.RP_SwitchTeamMate(1);
	}

	public void CB_Switch2()
	{
	}

	private void CallBack_UpdateQTESkill(DCombater dc, int seat)
	{
	}

	private void CallBack_UpdateSwitchCd(float cd, int seat)
	{
	}

	private void CallBack_UpdateSoulSkill(DCombater dc, int seat)
	{
	}

	private void CallBack_SetSkillButton(string icon, int skillType, int slotType, int usageCount)
	{
	}

	private void CallBack_RefreshSkillState(bool isOugi, float CurCD = 0f, float MaxCD = 0f, float recharge = 0f, int usageCount = 0)
	{
	}

	private void CallBack_RefreshSwitch(Character character, int seat)
	{
	}
}
