using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIDamageTextManager : IDisposable
{
	private static readonly int TEXT_PER_COLUME_MAX = 6;

	private Transform uiTrans_font;

	private Transform uiTrans_canvas;

	private static Dictionary<uint, List<UIComponent_damageText>> _dictDamageText = new Dictionary<uint, List<UIComponent_damageText>>();

	private static Dictionary<uint, int> _dictTextCount = new Dictionary<uint, int>();

	private bool _inited;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DamageInfo>(CallBack_damageInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(CallBack_GainBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CheckInitBuff>(CallBack_GainBuff);
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			uiTrans_canvas = MonoSingleton<UIMgr>.Get().uiObj_font.transform;
			uiTrans_font = MonoSingleton<UIMgr>.Get().uiObj_fontBreak.transform;
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DamageInfo>(CallBack_damageInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(CallBack_GainBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CheckInitBuff>(CallBack_GainBuff);
		Clear();
		_inited = false;
		uiTrans_canvas = null;
		uiTrans_font = null;
	}

	public void Update()
	{
		if (_inited)
		{
			UpdateDamageText();
		}
	}

	public void Clear()
	{
		foreach (List<UIComponent_damageText> value in _dictDamageText.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				GLMisc.ReleaseUIComponent(value.get_Item(i));
			}
			value.Clear();
		}
		_dictDamageText.Clear();
		_dictTextCount.Clear();
	}

	private void NewDamageText(DCombater attacker, DCombater hitter, Vector3 hitPoint, HarmValue harm, bool continuous, bool fromBuff)
	{
		if (!MonoSingleton<WorldTargetInput>.Valid() || hitter == null || hitter.BindChar.Trait.Check(TagEnum.Object) || (harm.Harm < 0 && hitter.Hp >= hitter.MaxHp) || Singleton<GameSettingManager>.Get().DamageTextModel == 2)
		{
			return;
		}
		Character bindChar = hitter.BindChar;
		bool inManual = hitter.InManual;
		if (!(uiTrans_canvas != null))
		{
			return;
		}
		UIComponent_damageText uIComponent = GLMisc.GetUIComponent<UIComponent_damageText>(Name_UIComponent.UIComponent_damageText, uiTrans_canvas);
		if (hitPoint == Vector3.zero)
		{
			if (bindChar.ActiveModel[EnumEffectBindPoint.v_body.ToString()] != null)
			{
				hitPoint = bindChar.ActiveModel[EnumEffectBindPoint.v_body.ToString()].position;
			}
			else if (bindChar.ActiveModel[EnumEffectBindPoint.v_hud.ToString()] != null)
			{
				hitPoint = bindChar.ActiveModel[EnumEffectBindPoint.v_hud.ToString()].position;
			}
		}
		if (harm.SpecialHarmType == 2 || harm.SpecialHarmType == 1)
		{
			uIComponent.Init(attacker, hitter, hitPoint, harm.Harm, harm.SpecialHarmType);
		}
		else
		{
			uIComponent.Init(attacker, hitter, hitPoint, inManual, harm, continuous, fromBuff);
		}
		if (!_dictDamageText.ContainsKey(bindChar.RemoteSerial))
		{
			_dictDamageText.Add(bindChar.RemoteSerial, new List<UIComponent_damageText>());
		}
		if (!_dictTextCount.ContainsKey(bindChar.RemoteSerial))
		{
			_dictTextCount.Add(bindChar.RemoteSerial, 0);
		}
		List<UIComponent_damageText> list = _dictDamageText.get_Item(bindChar.RemoteSerial);
		if (list != null && list.Count > 0)
		{
			if (list.get_Item(list.Count - 1).SpeedUp())
			{
				uIComponent.ResetPlayMode(list.get_Item(list.Count - 1), uIComponent.FromBuff != list.get_Item(list.Count - 1).FromBuff || _dictTextCount.get_Item(bindChar.RemoteSerial) % TEXT_PER_COLUME_MAX == 0);
				_dictTextCount.set_Item(bindChar.RemoteSerial, _dictTextCount.get_Item(bindChar.RemoteSerial) + 1);
			}
			else
			{
				_dictTextCount.set_Item(bindChar.RemoteSerial, 1);
			}
		}
		else
		{
			_dictTextCount.set_Item(bindChar.RemoteSerial, 1);
		}
		list.Add(uIComponent);
		if (harm.BuffThunder > 0)
		{
			UIComponent_damageText uIComponent2 = GLMisc.GetUIComponent<UIComponent_damageText>(Name_UIComponent.UIComponent_damageText, uiTrans_canvas);
			uIComponent2.Init(attacker, hitter, hitPoint, harm.BuffThunder, 3);
			_dictDamageText.get_Item(bindChar.RemoteSerial).Add(uIComponent2);
		}
	}

	private void NewBuffText(DCombater dc, GameData_Buff buff)
	{
		if (dc == null || dc.BindChar.ActiveModel == null || dc.BindChar.ActiveModel[EnumEffectBindPoint.v_hud.ToString()] == null || buff == null || (GLMisc.IsBuffIdElement(buff.ID) && dc != null && dc.HasBuffOfAlias("ElementState_Clear")))
		{
			return;
		}
		if (buff.ID == 6)
		{
			if (uiTrans_font != null)
			{
				UIComponent_damageText uIComponent = GLMisc.GetUIComponent<UIComponent_damageText>(Name_UIComponent.UIComponent_damageText, uiTrans_font);
				Vector3 position = dc.BindChar.ActiveModel[EnumEffectBindPoint.v_body.ToString()].position;
				uIComponent.Init(dc, position, buff);
				if (!_dictDamageText.ContainsKey(dc.BindChar.RemoteSerial))
				{
					_dictDamageText.Add(dc.BindChar.RemoteSerial, new List<UIComponent_damageText>());
				}
				_dictDamageText.get_Item(dc.BindChar.RemoteSerial).Add(uIComponent);
			}
		}
		else
		{
			if (!(uiTrans_canvas != null))
			{
				return;
			}
			UIComponent_damageText uIComponent2 = GLMisc.GetUIComponent<UIComponent_damageText>(Name_UIComponent.UIComponent_damageText, uiTrans_canvas);
			Vector3 position2 = dc.BindChar.ActiveModel[EnumEffectBindPoint.v_body.ToString()].position;
			uIComponent2.Init(dc, position2, buff);
			if (!_dictDamageText.ContainsKey(dc.BindChar.RemoteSerial))
			{
				_dictDamageText.Add(dc.BindChar.RemoteSerial, new List<UIComponent_damageText>());
			}
			List<UIComponent_damageText> list = _dictDamageText.get_Item(dc.BindChar.RemoteSerial);
			if (list != null && list.Count > 0)
			{
				int num = list.Count - 1;
				while (num >= 0 && !list.get_Item(num).IsOver())
				{
					if (list.get_Item(num).IsBuffText)
					{
						uIComponent2.SetBuffTextOffset(list.get_Item(num));
						break;
					}
					num--;
				}
			}
			list.Add(uIComponent2);
		}
	}

	private void UpdateDamageText()
	{
		foreach (KeyValuePair<uint, List<UIComponent_damageText>> item in _dictDamageText)
		{
			List<UIComponent_damageText> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num).IsOver())
				{
					GLMisc.ReleaseUIComponent(value.get_Item(num));
					value.RemoveAt(num);
				}
			}
		}
	}

	private void CallBack_damageInfo(DCombater foot, DCombater ass, Vector3 hitPoint, HarmValue harmValue, bool fromBuff, bool continusBuff)
	{
		if (ass != null && ass.InFighting && !(ass.BindChar == null) && !(ass.BindChar.ActiveModel == null) && ass.BindChar.ActiveModel.gameObject.activeInHierarchy && (foot == null || foot.Camp != Camp.Red || !foot.IsSupporter || harmValue.Harm < 0) && harmValue.Show && (harmValue.ElementReactionType > 0 || !ass.IsInShieldPoint))
		{
			NewDamageText(foot, ass, hitPoint, harmValue, continusBuff, fromBuff);
		}
	}

	private void CallBack_GainBuff(DCombater ass, int id, GameData_Buff buff)
	{
		if (ass != null && ass.InFighting && !(ass.BindChar == null) && !(ass.BindChar.ActiveModel == null) && ass.BindChar.ActiveModel.gameObject.activeInHierarchy && buff != null && !string.IsNullOrEmpty(buff.font))
		{
			NewBuffText(ass, buff);
		}
	}
}
