using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonEnemy : UIBase
{
	private static readonly int BUFF_COUNT_MAX = 14;

	private static readonly int NAME_OFFSET_NORMAL = -132;

	private static readonly int NAME_OFFSET_ELITE = -116;

	private static readonly int NAME_OFFSET_BOSS = -86;

	public UIWidget uIWidget_content;

	public GameObject[] arrObj_buff = new GameObject[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffIcon = new UI2DSprite[BUFF_COUNT_MAX];

	public UILabel[] arrLabel_buffValue = new UILabel[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffType = new UI2DSprite[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffBar = new UI2DSprite[BUFF_COUNT_MAX];

	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_typeBoss;

	public UI2DSprite uiSprite_typeElite;

	[Header("血条")]
	public UI2DSprite uiSprite_hp;

	public UI2DSprite uiSprite_hpFade;

	public UIGrid grid_hpLine;

	public GameObject[] uiObjs_hpLine = new GameObject[4];

	public UI2DSprite uiSprite_shield;

	public UI2DSprite uiSprite_shieldBg;

	public GameObject[] arrObj_endure = new GameObject[4];

	public UI2DSprite[] arrSprite_endure = new UI2DSprite[4];

	public UIWidget uiWidget_bar;

	public UI2DSprite[] arrSprite_element = new UI2DSprite[2];

	public UI2DSprite[] arrSprite_elementBg = new UI2DSprite[2];

	public GameObject uiObj_weak;

	public GameObject uiObj_resist;

	public Animation anim;

	public Animation animShield;

	private Ctrl_Combat _ctrl_Combat;

	private List<DCombatBuff> _listBuffs = new List<DCombatBuff>();

	private DCombater _enemy;

	private bool _inited;

	private bool _merging;

	private List<Action> _finish = new List<Action>();

	private int[] _elementBuffs = new int[2];

	private List<int> _listEndure = new List<int>();

	private GameObject _glow;

	private bool _inShield;

	private bool _inEnhance;

	private bool _weakCheck;

	private bool _show;

	private bool _enable;

	private List<DCombatBuff> _tempList = new List<DCombatBuff>();

	private ControlMode _controlMode;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetBossInfo>(CallBack_RefreshBase);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_BuffChange>(CallBack_RefreshBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_BossHpChange>(CallBack_RefreshHp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetBonus>(CallBack_SetBonus);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__BOSSFail>(CallBack_bossFail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(CallBack_ElementStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FinishBuff>(CallBack_ElementFinish);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCombater);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		base.Init();
		_ctrl_Combat = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Combat>();
		_controlMode = ControlMode.Combat;
		_enemy = null;
		for (int i = 0; i < arrSprite_element.Length; i++)
		{
			if (arrSprite_element[i] != null)
			{
				arrSprite_element[i].sprite2D = null;
				arrSprite_elementBg[i].sprite2D = null;
			}
		}
		_inited = false;
		_merging = false;
		_inEnhance = false;
		for (int j = 0; j < _elementBuffs.Length; j++)
		{
			_elementBuffs[j] = 0;
		}
		_finish.Clear();
		_listEndure.Clear();
		for (int k = 0; k < arrObj_endure.Length; k++)
		{
			GLMisc.SetActive(arrObj_endure[k], in_enable: false);
		}
		for (int l = 0; l < BUFF_COUNT_MAX; l++)
		{
			GLMisc.SetActive(arrObj_buff[l], in_enable: false);
		}
		uIWidget_content.alpha = 0f;
		_show = false;
		_enable = true;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_Combat.RP_RequestBossData();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		CallBack_ShowUI(enabled: true);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetBossInfo>(CallBack_RefreshBase);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_BuffChange>(CallBack_RefreshBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_BossHpChange>(CallBack_RefreshHp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetBonus>(CallBack_SetBonus);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__BOSSFail>(CallBack_bossFail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(CallBack_ElementStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FinishBuff>(CallBack_ElementFinish);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCombater);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		_enemy = null;
		_ctrl_Combat.RP_CloseUIBossHp();
		_listEndure.Clear();
		if (_glow != null)
		{
			UnityEngine.Object.Destroy(_glow);
			_glow = null;
		}
	}

	public void ElementStart(string element)
	{
		_finish.Add(() =>
		{
			if (uiWidget_bar != null)
			{
				uiWidget_bar.alpha = 1f;
			}
			arrSprite_element[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + element);
			arrSprite_elementBg[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + element);
			if (anim != null)
			{
				anim.Play(UIComponent_elementBar.ANIM_GENERATE);
			}
		});
	}

	public void ElementMerge(string elementOri, string elementAft)
	{
		_inEnhance = elementOri == elementAft;
		uiWidget_bar.alpha = 1f;
		arrSprite_element[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + elementOri);
		arrSprite_elementBg[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + elementOri);
		arrSprite_element[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + elementAft);
		arrSprite_elementBg[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + elementAft);
		_merging = true;
		if (!(anim != null))
		{
			return;
		}
		anim.Play(UIComponent_elementBar.ANIM_MERGE);
		GameTimer.Create(anim.GetAnimationDuration(UIComponent_elementBar.ANIM_MERGE), null, () =>
		{
			if (_inEnhance)
			{
				ElementStart(elementAft);
			}
			else
			{
				arrSprite_element[0].sprite2D = null;
				arrSprite_elementBg[0].sprite2D = null;
				arrSprite_element[1].sprite2D = null;
				arrSprite_elementBg[1].sprite2D = null;
			}
			_merging = false;
		});
	}

	public void ElementFinish(int id)
	{
		_finish.Add(() =>
		{
			for (int i = 0; i < _elementBuffs.Length; i++)
			{
				if (_elementBuffs[i] == id)
				{
					_elementBuffs[i] = 0;
					if (i < arrSprite_element.Length)
					{
						arrSprite_element[i].sprite2D = null;
						arrSprite_elementBg[i].sprite2D = null;
					}
				}
			}
		});
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_listBuffs != null)
		{
			for (int i = 0; i < _listBuffs.Count && i < arrLabel_buffValue.Length && i < arrSprite_buffBar.Length; i++)
			{
				DCombatBuff dCombatBuff = _listBuffs.get_Item(i);
				arrLabel_buffValue[i].text = ((dCombatBuff.Count > 1) ? dCombatBuff.Count.ToString() : string.Empty);
				if (float.IsInfinity(dCombatBuff.Life))
				{
					arrSprite_buffBar[i].fillAmount = 0f;
				}
				else
				{
					arrSprite_buffBar[i].fillAmount = 1f - dCombatBuff.Life / dCombatBuff.Data.life;
				}
			}
		}
		UpdateElementEndure();
		UpdateHpShield();
		UpdateElementShield();
		UpdateWeak();
		if (!_inited)
		{
			if (!_inited)
			{
				uiWidget_bar.alpha = 0f;
			}
			for (int j = 0; j < arrSprite_element.Length; j++)
			{
				arrSprite_element[j].sprite2D = null;
				arrSprite_elementBg[j].sprite2D = null;
			}
			for (int k = 0; k < _elementBuffs.Length; k++)
			{
				_elementBuffs[k] = 0;
			}
			_inited = true;
		}
		if (!_merging)
		{
			for (int l = 0; l < _finish.Count; l++)
			{
				_finish.get_Item(l)?.Invoke();
			}
			_finish.Clear();
		}
	}

	private void CallBack_RefreshBase(DCombater enemy)
	{
		if (enemy != null)
		{
			if (_enemy != enemy)
			{
				_enemy = enemy;
			}
			SetName();
			SetHpLine();
			_inShield = false;
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_resist, in_enable: false);
			_weakCheck = false;
			CheckElement();
			_show = true;
		}
		else
		{
			_show = false;
		}
		if (_enable && _show)
		{
			uIWidget_content.alpha = 1f;
		}
		else
		{
			uIWidget_content.alpha = 0f;
		}
	}

	private void CallBack_RefreshBuff(DCombater owner)
	{
		if (owner == null || owner != _enemy)
		{
			return;
		}
		_listBuffs.Clear();
		_tempList.Clear();
		owner.GetAllBuffs(_tempList);
		foreach (DCombatBuff temp in _tempList)
		{
			if (!string.IsNullOrEmpty(temp.Data.icon))
			{
				_listBuffs.Add(temp);
			}
		}
		_tempList.Clear();
		for (int i = 0; i < BUFF_COUNT_MAX; i++)
		{
			if (i < _listBuffs.Count)
			{
				GLMisc.SetActive(arrObj_buff[i], in_enable: true);
				arrSprite_buffIcon[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Buff.GetSprite(_listBuffs.get_Item(i).Data.icon);
				arrLabel_buffValue[i].text = ((_listBuffs.get_Item(i).Count > 1) ? _listBuffs.get_Item(i).Count.ToString() : string.Empty);
				arrSprite_buffType[i].color = ((_listBuffs.get_Item(i).Data.show == 1) ? CommonColor.C_BuffPositive : CommonColor.C_BuffNegative);
			}
			else
			{
				GLMisc.SetActive(arrObj_buff[i], in_enable: false);
			}
		}
	}

	private void CallBack_RefreshHp(DCombater hitter, GameData_Bullet bulletData)
	{
		if (hitter != null && hitter == _enemy)
		{
			if (bulletData != null)
			{
				TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(uiSprite_hpFade.gameObject, 0.5f);
				tweenFillAmount.from = uiSprite_hp.fillAmount;
				uiSprite_hp.fillAmount = ((hitter.MaxHp > 0) ? ((float)hitter.Hp / (float)hitter.MaxHp) : 0f);
				tweenFillAmount.to = uiSprite_hp.fillAmount;
				tweenFillAmount.PlayForward();
			}
			else
			{
				uiSprite_hp.fillAmount = ((hitter.MaxHp > 0) ? ((float)hitter.Hp / (float)hitter.MaxHp) : 0f);
				uiSprite_hpFade.fillAmount = uiSprite_hp.fillAmount;
			}
		}
	}

	private void UpdateHpShield()
	{
	}

	private void UpdateElementShield()
	{
		if (_enemy == null || _enemy.Core == null)
		{
			return;
		}
		if (_enemy.IsInShieldPoint)
		{
			float num = ((_enemy.MaxShieldPoint > 0) ? ((float)_enemy.ShieldPoint / (float)_enemy.MaxShieldPoint) : 0f);
			if (uiSprite_shield.fillAmount > num)
			{
				_inShield = true;
				if (num > 0f)
				{
					uiSprite_shield.fillAmount = num;
					uiSprite_shieldBg.alpha = 1f;
					animShield.Play("UI_DungeonEnemy_Hit");
				}
				else
				{
					uiSprite_shield.fillAmount = 0f;
					animShield.Play("UI_DungeonEnemy_Disappear");
				}
			}
			else
			{
				_inShield = true;
				uiSprite_shield.fillAmount = num;
				uiSprite_shieldBg.alpha = 1f;
			}
		}
		else if (_inShield)
		{
			_inShield = false;
			uiSprite_shield.fillAmount = 0f;
			animShield.Play("UI_DungeonEnemy_Disappear");
		}
		else
		{
			uiSprite_shield.fillAmount = 0f;
			uiSprite_shieldBg.alpha = 0f;
		}
	}

	private void UpdateElementEndure()
	{
		if (_enemy == null || _enemy.Core == null)
		{
			return;
		}
		VecInt2 currentElementEndure = _enemy.Core.CurrentElementEndure;
		int maxEndure = _enemy.Core.ElementEndure.GetMaxEndure(currentElementEndure.x);
		bool flag = false;
		for (int i = 0; i < _listEndure.Count; i++)
		{
			if (currentElementEndure.x == _listEndure.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		if (!flag && maxEndure > 0)
		{
			_listEndure.Add(currentElementEndure.x);
			int num = _listEndure.Count - 1;
			if (num < arrSprite_endure.Length)
			{
				GLMisc.SetActive(arrObj_endure[num], in_enable: true);
				switch (currentElementEndure.x)
				{
				case 1:
					arrSprite_endure[num].color = CommonColor.C_FireTop;
					break;
				case 3:
					arrSprite_endure[num].color = CommonColor.C_IceTop;
					break;
				case 2:
					arrSprite_endure[num].color = CommonColor.C_ThunderTop;
					break;
				case 4:
					arrSprite_endure[num].color = CommonColor.C_WaveTop;
					break;
				default:
					arrSprite_endure[num].color = Color.white;
					break;
				}
			}
		}
		for (int j = 0; j < _listEndure.Count; j++)
		{
			if (j < arrSprite_endure.Length)
			{
				int value = _enemy.Core.ElementEndure.GetValue(_listEndure.get_Item(j));
				int maxEndure2 = _enemy.Core.ElementEndure.GetMaxEndure(_listEndure.get_Item(j));
				arrSprite_endure[j].fillAmount = Mathf.Clamp01((maxEndure2 > 0) ? ((float)value / (float)maxEndure2) : 0f);
			}
		}
	}

	private void CallBack_SetBonus(int bonus)
	{
	}

	private void CallBack_ElementStart(DCombater combater, int id, GameData_Buff buffData)
	{
		if (combater == null || combater != _enemy || buffData == null || combater.GetBuff(buffData.ID) == null || combater.InManual || !combater.Alive || !combater.InFighting)
		{
			return;
		}
		string[] array = buffData.buffAlias.Split('|');
		if (!array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
		{
			return;
		}
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < UIComponent_elementBar.ELEMENT_BUFFS_TYPE.Length; j++)
			{
				if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE[j] == array[i])
				{
					text = array[i];
					break;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			_elementBuffs[0] = id;
			ElementStart(text);
		}
	}

	private void CallBack_ElementCountChange(DCombater combater, int cid)
	{
		if (combater == null || combater != _enemy)
		{
			return;
		}
		DCombatBuff buff = combater.GetBuff(cid);
		if (buff == null || combater.InManual || !combater.Alive || !combater.InFighting)
		{
			return;
		}
		string[] array = buff.Data.buffAlias.Split('|');
		if (!array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
		{
			return;
		}
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < UIComponent_elementBar.ELEMENT_BUFFS_TYPE.Length; j++)
			{
				if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE[j] == array[i])
				{
					text = array[i];
					break;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ElementStart(text);
		}
	}

	private void CallBack_ElementMerge(DCombater combater, int oldElementId, int newElementId, int elementReactionId)
	{
		if (combater == null || combater != _enemy)
		{
			return;
		}
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(oldElementId);
		GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>(newElementId);
		if (data == null || data2 == null)
		{
			return;
		}
		string[] array = data.buffAlias.Split('|');
		if (!array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
		{
			return;
		}
		string elementOri = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE.ArrayContains(array[i]))
			{
				elementOri = array[i];
				break;
			}
		}
		array = data2.buffAlias.Split('|');
		if (!array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
		{
			return;
		}
		string elementAft = string.Empty;
		for (int j = 0; j < array.Length; j++)
		{
			if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE.ArrayContains(array[j]))
			{
				elementAft = array[j];
				break;
			}
		}
		_elementBuffs[0] = oldElementId;
		_elementBuffs[1] = newElementId;
		ElementMerge(elementOri, elementAft);
	}

	private void CallBack_ElementFinish(DCombater combater, int id, GameData_Buff buffData)
	{
		if (combater == null || combater.BindChar == null || buffData == null)
		{
			return;
		}
		string[] array = buffData.buffAlias.Split('|');
		if (!array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
		{
			return;
		}
		string value = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE.ArrayContains(array[i]))
			{
				value = array[i];
				break;
			}
		}
		if (!string.IsNullOrEmpty(value))
		{
			ElementFinish(id);
		}
	}

	private void CallBack_SwitchCombater()
	{
		_weakCheck = false;
	}

	private void CallBack_bossFail(uint bossId)
	{
		uIWidget_content.alpha = 0f;
		_show = false;
		if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null)
		{
			return;
		}
		bool flag = false;
		GameData_Dungeon dungeonGameData = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData;
		if (dungeonGameData != null && !string.IsNullOrEmpty(dungeonGameData.endCondition))
		{
			string[] array = dungeonGameData.endCondition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (GLMisc.ParseVecIISFromStr_cache(array[i]).x == 1)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.BossDead);
		}
	}

	private void CallBack_ShowUI(bool enabled)
	{
		_enable = enabled;
		if (_enable && _show)
		{
			if (!_controlMode.Equals(ControlMode.Explore) && !_controlMode.Equals(ControlMode.Dialog))
			{
				TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
			}
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
		}
	}

	private void Callback_SetControlMode(ControlMode mode)
	{
		_controlMode = mode;
		if (_controlMode.Equals(ControlMode.Explore) || _controlMode.Equals(ControlMode.Dialog))
		{
			CallBack_ShowUI(enabled: false);
		}
		else if (_controlMode.Equals(ControlMode.Combat))
		{
			CallBack_ShowUI(enabled: true);
		}
		else
		{
			CallBack_ShowUI(enabled: true);
		}
	}

	private void SetName()
	{
		if (_enemy != null || !(_enemy.BindChar == null))
		{
			Vector3 localPosition = uiLabel_name.transform.localPosition;
			if (_enemy.BindChar.Trait.Check(TagEnum.BOSS))
			{
				uiSprite_typeBoss.alpha = 1f;
				uiSprite_typeElite.alpha = 0f;
				localPosition.x = NAME_OFFSET_BOSS;
			}
			else if (_enemy.BindChar.Trait.Check(TagEnum.MonsterElite))
			{
				uiSprite_typeBoss.alpha = 0f;
				uiSprite_typeElite.alpha = 1f;
				localPosition.x = NAME_OFFSET_ELITE;
			}
			else
			{
				uiSprite_typeBoss.alpha = 0f;
				uiSprite_typeElite.alpha = 0f;
				localPosition.x = NAME_OFFSET_NORMAL;
			}
			uiLabel_name.transform.localPosition = localPosition;
			uiLabel_name.text = _enemy.BindChar.Name;
		}
	}

	private void UpdateWeak()
	{
		if (_enemy != null && _enemy.InFighting && !_weakCheck)
		{
			_weakCheck = true;
			if (Singleton<DCombatManager>.Get().GetManualCombater() != null)
			{
				GLMisc.SetActive(uiObj_weak, in_enable: false);
				GLMisc.SetActive(uiObj_resist, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_weak, in_enable: false);
				GLMisc.SetActive(uiObj_resist, in_enable: false);
			}
		}
	}

	private void CheckElement()
	{
		if (_enemy == null || !_enemy.InFighting)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		string[] array = null;
		_tempList.Clear();
		_enemy.GetAllBuffs(_tempList);
		foreach (DCombatBuff temp in _tempList)
		{
			array = temp.Data.buffAlias.Split('|');
			if (array.ArrayContains(UIComponent_elementBar.ELEMENT_STATE))
			{
				num = temp.ID;
				num2 = temp.Count;
				break;
			}
		}
		_tempList.Clear();
		if (num > 0)
		{
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				for (int j = 0; j < UIComponent_elementBar.ELEMENT_BUFFS_TYPE.Length; j++)
				{
					if (UIComponent_elementBar.ELEMENT_BUFFS_TYPE[j] == array[i])
					{
						text = array[i];
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					break;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				for (int k = 0; k < _elementBuffs.Length; k++)
				{
					_elementBuffs[0] = 0;
				}
				arrSprite_element[0].sprite2D = null;
				arrSprite_elementBg[0].sprite2D = null;
				arrSprite_element[1].sprite2D = null;
				arrSprite_elementBg[1].sprite2D = null;
				return;
			}
			_elementBuffs[0] = num;
			_elementBuffs[1] = 0;
			if (num2 > 1)
			{
				arrSprite_element[0].sprite2D = null;
				arrSprite_elementBg[0].sprite2D = null;
				arrSprite_element[1].sprite2D = null;
				arrSprite_elementBg[1].sprite2D = null;
			}
			else
			{
				arrSprite_element[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + text);
				arrSprite_elementBg[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(UIComponent_elementBar.ELEMENT_BUFFS_ICON + text);
				arrSprite_element[1].sprite2D = null;
				arrSprite_elementBg[1].sprite2D = null;
			}
		}
		else
		{
			for (int l = 0; l < _elementBuffs.Length; l++)
			{
				_elementBuffs[0] = 0;
			}
			arrSprite_element[0].sprite2D = null;
			arrSprite_elementBg[0].sprite2D = null;
			arrSprite_element[1].sprite2D = null;
			arrSprite_elementBg[1].sprite2D = null;
		}
	}

	private void SetHpLine()
	{
		if (_enemy == null && _enemy.BindChar == null)
		{
			return;
		}
		if (_enemy.BindChar.Trait.Check(TagEnum.BOSS))
		{
			GLMisc.SetActive(uiObjs_hpLine, in_enable: true);
		}
		else if (_enemy.BindChar.Trait.Check(TagEnum.MonsterElite))
		{
			for (int i = 0; i < uiObjs_hpLine.Length; i++)
			{
				GLMisc.SetActive(uiObjs_hpLine[i], i < 2);
			}
		}
		else
		{
			GLMisc.SetActive(uiObjs_hpLine, in_enable: false);
		}
		grid_hpLine.Reposition();
	}
}
