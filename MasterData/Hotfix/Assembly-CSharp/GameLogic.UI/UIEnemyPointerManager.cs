using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIEnemyPointerManager : IDisposable
{
	private Transform uiTrans_2D;

	private Dictionary<uint, UIComponent_enemyPointer> _dictEnemyPointer = new Dictionary<uint, UIComponent_enemyPointer>();

	private List<uint> _removeIds = new List<uint>();

	private bool _inited;

	private List<uint> checkedIds = new List<uint>();

	public void Init()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			uiTrans_2D = MonoSingleton<UIMgr>.Get().uiObj_2dUIBack.transform;
		}
	}

	public void Dispose()
	{
		Clear();
		_inited = false;
		uiTrans_2D = null;
	}

	public void Update()
	{
		if (_inited)
		{
			updateEnemyPointer();
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<uint, UIComponent_enemyPointer> item in _dictEnemyPointer)
		{
			GLMisc.ReleaseUIComponent(item.Value);
		}
		_dictEnemyPointer.Clear();
	}

	private void updateEnemyPointer()
	{
		if (GLMisc.InCity())
		{
			return;
		}
		bool flag = false;
		if (MonoSingleton<BehaviacMgr>.Valid() && MonoSingleton<BehaviacMgr>.Get().GetNowBTAgentCount() > 0)
		{
			flag = true;
		}
		if (!MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped || flag)
		{
			if (_dictEnemyPointer.Count <= 0)
			{
				return;
			}
			_removeIds.Clear();
			foreach (KeyValuePair<uint, UIComponent_enemyPointer> item in _dictEnemyPointer)
			{
				_removeIds.Add(item.Key);
			}
			for (int i = 0; i < _removeIds.Count; i++)
			{
				uint key = _removeIds.get_Item(i);
				UIComponent_enemyPointer in_component = _dictEnemyPointer.get_Item(key);
				_dictEnemyPointer.Remove(key);
				GLMisc.ReleaseUIComponent(in_component);
			}
			return;
		}
		List<Character> characters = Singleton<CharacterManager>.Get().Characters;
		if (characters == null)
		{
			return;
		}
		checkedIds.Clear();
		for (int j = 0; j < characters.Count; j++)
		{
			Character character = characters.get_Item(j);
			if (character == null || character.Trait.Check(TagEnum.Master, TagEnum.Star, TagEnum.Buddy, TagEnum.Object))
			{
				continue;
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			if (validCombater != null && validCombater.Hp > 0 && validCombater.Camp == Camp.Blue)
			{
				if (!_dictEnemyPointer.ContainsKey(character.RemoteSerial) && (validCombater.InFighting || validCombater.InChasing) && uiTrans_2D != null)
				{
					UIComponent_enemyPointer uIComponent = GLMisc.GetUIComponent<UIComponent_enemyPointer>(Name_UIComponent.UIComponent_enemyPointer, uiTrans_2D);
					_dictEnemyPointer.Add(character.RemoteSerial, uIComponent);
				}
				if (_dictEnemyPointer.ContainsKey(character.RemoteSerial))
				{
					Vector3 in_headWorldPos = character.Position + new Vector3(0f, 2f, 0f);
					_dictEnemyPointer.get_Item(character.RemoteSerial).SetPointTo(character.Position, in_headWorldPos);
					checkedIds.Add(character.RemoteSerial);
				}
			}
		}
		_removeIds.Clear();
		foreach (KeyValuePair<uint, UIComponent_enemyPointer> item2 in _dictEnemyPointer)
		{
			if (!checkedIds.Contains(item2.Key))
			{
				_removeIds.Add(item2.Key);
			}
		}
		for (int k = 0; k < _removeIds.Count; k++)
		{
			uint key2 = _removeIds.get_Item(k);
			UIComponent_enemyPointer in_component2 = _dictEnemyPointer.get_Item(key2);
			_dictEnemyPointer.Remove(key2);
			GLMisc.ReleaseUIComponent(in_component2);
		}
	}
}
