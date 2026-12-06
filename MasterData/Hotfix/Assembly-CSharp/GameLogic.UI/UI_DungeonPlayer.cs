using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonPlayer : UIBase
{
	private static readonly string SKILL_BEAN_BUFF = "UI_Bean";

	public UINode_PlayerComponent uINode_PlayerComponent_rihgt;

	public UINode_PlayerComponent uINode_PlayerComponent_left;

	private Ctrl_Combat _ctrl_Combat;

	private StringBuilder _hpText = new StringBuilder(20);

	private List<DCombatBuff> _listBuffs = new List<DCombatBuff>();

	private List<DCombatBuff> _listDebuffs = new List<DCombatBuff>();

	private long _curHpVal = -1L;

	private float _currentCharge;

	private DCombater _master;

	private HandMode _handMode = HandMode.Right;

	private ControlMode _controlMode;

	private bool _beansGenerated;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetBaseInfo>(CallBack_RefreshBase);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_BuffChange>(CallBack_RefreshBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_HpChange>(CallBack_RefreshHp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SwitchHpChange>(CallBack_SwitchHpChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateChargeStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateMasterSlp>(CallBack_RefreshSlp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial__nodeChange>(CallBack_EnableNode);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		base.Init();
		_ctrl_Combat = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Combat>();
		_currentCharge = 0f;
		uINode_PlayerComponent_rihgt.Init();
		uINode_PlayerComponent_left.Init();
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		_controlMode = ControlMode.Combat;
		Callback_SwitchHandMode((HandMode)handMode);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetBaseInfo>(CallBack_RefreshBase);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_BuffChange>(CallBack_RefreshBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_HpChange>(CallBack_RefreshHp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SwitchHpChange>(CallBack_SwitchHpChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateChargeStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateMasterSlp>(CallBack_RefreshSlp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial__nodeChange>(CallBack_EnableNode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		_currentCharge = 0f;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_Combat.FlushData_SetPlayerInfo();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		UIWidget uIWidget = uiObj_UIContent.SafeAddComponent<UIWidget>();
		if (uIWidget != null)
		{
			uIWidget.alpha = 0f;
			CallBack_ShowUI(enabled: true);
		}
	}

	public void CB_OneKeyPass()
	{
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_handMode == HandMode.Left)
		{
			uINode_PlayerComponent_left.UIUpdate(_listBuffs);
		}
		else
		{
			uINode_PlayerComponent_rihgt.UIUpdate(_listBuffs);
		}
		UpdateBeanCount();
	}

	public void CB_DungeonWin()
	{
		bool flag = false;
		if (Debug.isDebugBuild)
		{
			flag = true;
		}
		if (flag)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Stop();
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: true, null);
		}
	}

	private void CallBack_ShowUI(bool enabled)
	{
		if (enabled)
		{
			if (!_controlMode.Equals(ControlMode.Dialog))
			{
				TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f).SetOnFinished(() =>
				{
					if (uINode_PlayerComponent_left != null)
					{
						uINode_PlayerComponent_left.ShowEffect(enabled: true);
					}
					if (uINode_PlayerComponent_rihgt != null)
					{
						uINode_PlayerComponent_rihgt.ShowEffect(enabled: true);
					}
				});
			}
			else
			{
				TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
				if (uINode_PlayerComponent_left != null)
				{
					uINode_PlayerComponent_left.ShowEffect(enabled: false);
				}
				if (uINode_PlayerComponent_rihgt != null)
				{
					uINode_PlayerComponent_rihgt.ShowEffect(enabled: false);
				}
			}
			return;
		}
		TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f).SetOnFinished(() =>
		{
			if (uINode_PlayerComponent_left != null)
			{
				uINode_PlayerComponent_left.ShowEffect(enabled: false);
			}
			if (uINode_PlayerComponent_rihgt != null)
			{
				uINode_PlayerComponent_rihgt.ShowEffect(enabled: false);
			}
		});
	}

	private void Callback_SetControlMode(ControlMode mode)
	{
		_controlMode = mode;
		if (_controlMode.Equals(ControlMode.Dialog))
		{
			CallBack_ShowUI(enabled: false);
		}
		else if (_controlMode.Equals(ControlMode.Explore) || _controlMode.Equals(ControlMode.Combat))
		{
			CallBack_ShowUI(enabled: true);
		}
		else
		{
			CallBack_ShowUI(enabled: true);
		}
	}

	private void CallBack_RefreshBase(DCombater master)
	{
		if (master != null && master.InManual)
		{
			if (_master != master)
			{
				_beansGenerated = false;
			}
			_master = master;
			uINode_PlayerComponent_left.RefreshHeadIcon(master);
			uINode_PlayerComponent_rihgt.RefreshHeadIcon(master);
			CallBack_RefreshSlp(master);
		}
	}

	private void CallBack_RefreshBuff(DCombater owner)
	{
		if (owner != null && owner.InManual)
		{
			_listBuffs.Clear();
			owner.GetAllBuffs(_listBuffs);
			SetBuff(_listBuffs);
		}
	}

	private void CallBack_SwitchHpChanged(DCombater hitter)
	{
		float ratio = (float)hitter.Hp / (float)hitter.MaxHp;
		uINode_PlayerComponent_left.RefreshHp(ratio);
		uINode_PlayerComponent_rihgt.RefreshHp(ratio);
		_curHpVal = hitter.Hp;
		SetHpText(hitter);
	}

	private void CallBack_RefreshHp(DCombater hitter)
	{
		if (hitter.InManual && _curHpVal != hitter.Hp)
		{
			if (_curHpVal > hitter.Hp)
			{
				HpChange(add: false, hitter.Hp, hitter.MaxHp);
			}
			else
			{
				HpChange(add: true, hitter.Hp, hitter.MaxHp);
			}
			_curHpVal = hitter.Hp;
		}
	}

	private void CallBack_RefreshStamina(DCombater dc)
	{
		if (dc != null && dc.Alive && dc.InManual)
		{
			uINode_PlayerComponent_left.RefreshStamina(dc.Stamina, _currentCharge, dc.StaminaMax);
			uINode_PlayerComponent_rihgt.RefreshStamina(dc.Stamina, _currentCharge, dc.StaminaMax);
			_currentCharge = dc.Stamina;
		}
	}

	private void Callback_SwitchHandMode(HandMode hand)
	{
		CSV_keyPos cSV_keyPos = null;
		Vector2 vector = Vector2.zero;
		if (hand == HandMode.Custom)
		{
			List<CSV_keyPos> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_keyPos>();
			if (list != null && list.Count > 0)
			{
				cSV_keyPos = list.get_Item(0);
				string[] array = cSV_keyPos.config.Split(';');
				if (array.Length >= 14)
				{
					float.TryParse(array[8], out vector.x);
					float.TryParse(array[9], out vector.y);
				}
			}
		}
		if (cSV_keyPos != null)
		{
			_handMode = (HandMode)cSV_keyPos.model;
		}
		else
		{
			_handMode = hand;
		}
		if (vector == Vector2.zero)
		{
			vector = ((_handMode != HandMode.Left) ? GameSettingManager.RIGHTHAND_KEYPOS_PLAYER : ((Vector2)new Vector3(0f - GameSettingManager.RIGHTHAND_KEYPOS_PLAYER.x, GameSettingManager.RIGHTHAND_KEYPOS_PLAYER.y)));
		}
		if (_handMode == HandMode.Left)
		{
			GLMisc.SetActive(uINode_PlayerComponent_left, in_enable: true);
			GLMisc.SetActive(uINode_PlayerComponent_rihgt, in_enable: false);
			uINode_PlayerComponent_left.transform.localPosition = vector;
		}
		else
		{
			GLMisc.SetActive(uINode_PlayerComponent_left, in_enable: false);
			GLMisc.SetActive(uINode_PlayerComponent_rihgt, in_enable: true);
			uINode_PlayerComponent_rihgt.transform.localPosition = vector;
		}
	}

	private void CallBack_RefreshSlp(DCombater dc)
	{
		if (dc != null && dc.InManual)
		{
			uINode_PlayerComponent_left.RefreshSlp(dc);
			uINode_PlayerComponent_rihgt.RefreshSlp(dc);
		}
	}

	private void CallBack_EnableNode(UIChildNode node, bool enabled)
	{
		uINode_PlayerComponent_left.EnableNode(node, enabled);
		uINode_PlayerComponent_rihgt.EnableNode(node, enabled);
	}

	private void HpChange(bool add, long hp, long maxHp)
	{
		SetHpText(hp, maxHp);
		uINode_PlayerComponent_left.UpdateHpChange(add, hp, maxHp);
		uINode_PlayerComponent_rihgt.UpdateHpChange(add, hp, maxHp);
	}

	private void SetBuff(List<DCombatBuff> buffs)
	{
		if (_handMode == HandMode.Left)
		{
			uINode_PlayerComponent_left.UpdateBuff(buffs);
			if (!_beansGenerated && _master != null)
			{
				List<DCombatBuff> buffOfAlias = _master.GetBuffOfAlias(SKILL_BEAN_BUFF);
				uINode_PlayerComponent_left.RefreshBean(_master, buffOfAlias);
				if (buffOfAlias != null)
				{
					_beansGenerated = true;
				}
			}
			return;
		}
		uINode_PlayerComponent_rihgt.UpdateBuff(buffs);
		if (!_beansGenerated && _master != null)
		{
			List<DCombatBuff> buffOfAlias2 = _master.GetBuffOfAlias(SKILL_BEAN_BUFF);
			uINode_PlayerComponent_rihgt.RefreshBean(_master, buffOfAlias2);
			if (buffOfAlias2 != null)
			{
				_beansGenerated = true;
			}
		}
	}

	private void SetHpText(DCombater dc)
	{
		_hpText.Clear();
		_hpText.Append(dc.Hp);
		_hpText.Append('/');
		_hpText.Append(dc.MaxHp);
		uINode_PlayerComponent_rihgt.SetHpText(_hpText.ToString());
		uINode_PlayerComponent_left.SetHpText(_hpText.ToString());
	}

	private void SetHpText(long hp, long maxHp)
	{
		_hpText.Clear();
		_hpText.Append(hp);
		_hpText.Append('/');
		_hpText.Append(maxHp);
		uINode_PlayerComponent_rihgt.SetHpText(_hpText.ToString());
		uINode_PlayerComponent_left.SetHpText(_hpText.ToString());
	}

	private void UpdateBeanCount()
	{
		if (_master != null)
		{
			List<DCombatBuff> buffOfAlias = _master.GetBuffOfAlias(SKILL_BEAN_BUFF);
			uINode_PlayerComponent_rihgt.UpdateBeanCount(buffOfAlias);
			uINode_PlayerComponent_left.UpdateBeanCount(buffOfAlias);
		}
	}
}
