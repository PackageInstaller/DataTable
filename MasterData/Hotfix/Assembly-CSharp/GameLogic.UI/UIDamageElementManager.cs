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

public class UIDamageElementManager : IDisposable
{
	private Transform _addTo;

	private Dictionary<uint, UIComponent_elementBar> _dictElementBar = new Dictionary<uint, UIComponent_elementBar>();

	private bool _inited;

	private List<uint> checkedIds = new List<uint>();

	private List<uint> removeIds = new List<uint>();

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(CallBack_ElementStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FinishBuff>(CallBack_ElementFinish);
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			_addTo = MonoSingleton<UIMgr>.Get().uiWidget_2dUIBackMost.transform;
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(CallBack_ElementStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FinishBuff>(CallBack_ElementFinish);
		_inited = false;
		Clear();
		_addTo = null;
	}

	public void Update()
	{
		if (_inited)
		{
			updateElementBar();
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<uint, UIComponent_elementBar> item in _dictElementBar)
		{
			GLMisc.ReleaseUIComponent(item.Value);
		}
		_dictElementBar.Clear();
	}

	private void CallBack_ElementStart(DCombater combater, int id, GameData_Buff buffData)
	{
		if (combater == null || buffData == null)
		{
			return;
		}
		DCombatBuff buff = combater.GetBuff(buffData.ID);
		if (buff != null && !combater.InManual && combater.Alive && !(combater.BindChar.ActiveModel["v_ElementUI"] == combater.BindChar.ActiveModel.appearance))
		{
			if (!_dictElementBar.ContainsKey(combater.BindChar.RemoteSerial))
			{
				UIComponent_elementBar uIComponent = GLMisc.GetUIComponent<UIComponent_elementBar>(Name_UIComponent.UIComponent_elementBar, _addTo);
				_dictElementBar.Add(combater.BindChar.RemoteSerial, uIComponent);
			}
			if (_dictElementBar.ContainsKey(combater.BindChar.RemoteSerial))
			{
				_dictElementBar.get_Item(combater.BindChar.RemoteSerial).ElementStart(combater, buff);
			}
		}
	}

	private void CallBack_ElementMerge(DCombater combater, int oldElementId, int newElementId, int elementReactionId)
	{
		if (combater != null && !(combater.BindChar.ActiveModel["v_ElementUI"] == combater.BindChar.ActiveModel.appearance))
		{
			if (!_dictElementBar.ContainsKey(combater.BindChar.RemoteSerial) && combater.InFighting && _addTo != null)
			{
				UIComponent_elementBar uIComponent = GLMisc.GetUIComponent<UIComponent_elementBar>(Name_UIComponent.UIComponent_elementBar, _addTo);
				_dictElementBar.Add(combater.BindChar.RemoteSerial, uIComponent);
			}
			if (_dictElementBar.ContainsKey(combater.BindChar.RemoteSerial))
			{
				_dictElementBar.get_Item(combater.BindChar.RemoteSerial).ElementMerge(oldElementId, newElementId);
			}
		}
	}

	private void CallBack_ElementFinish(DCombater combater, int id, GameData_Buff buffData)
	{
		if (combater != null && !(combater.BindChar == null) && buffData != null && _dictElementBar.ContainsKey(combater.BindChar.RemoteSerial))
		{
			_dictElementBar.get_Item(combater.BindChar.RemoteSerial).ElementFinish(buffData);
		}
	}

	private void updateElementBar()
	{
		List<Character> characters = Singleton<CharacterManager>.Get().Characters;
		if (characters == null)
		{
			return;
		}
		checkedIds.Clear();
		for (int i = 0; i < characters.Count; i++)
		{
			Character character = characters.get_Item(i);
			if (character == null || character.Data == null || character.Data.noShowHp == 1)
			{
				continue;
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			if (validCombater != null && validCombater.Alive && validCombater.InFighting && !character.Trait.Check(TagEnum.Master))
			{
				if (_dictElementBar.ContainsKey(character.RemoteSerial))
				{
					_dictElementBar.get_Item(character.RemoteSerial).UpdateInfo(validCombater);
					checkedIds.Add(character.RemoteSerial);
				}
				else
				{
					_dictElementBar.Add(character.RemoteSerial, GLMisc.GetUIComponent<UIComponent_elementBar>(Name_UIComponent.UIComponent_elementBar, _addTo));
					checkedIds.Add(character.RemoteSerial);
					_dictElementBar.get_Item(character.RemoteSerial).Init(validCombater);
				}
			}
		}
		removeIds.Clear();
		foreach (KeyValuePair<uint, UIComponent_elementBar> item in _dictElementBar)
		{
			if (!checkedIds.Contains(item.Key))
			{
				removeIds.Add(item.Key);
			}
		}
		for (int j = 0; j < removeIds.Count; j++)
		{
			uint key = removeIds.get_Item(j);
			UIComponent_elementBar in_component = _dictElementBar.get_Item(key);
			_dictElementBar.Remove(key);
			GLMisc.ReleaseUIComponent(in_component);
		}
	}
}
