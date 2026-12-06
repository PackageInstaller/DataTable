using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.UI;

public class UIHpBarManager : IDisposable
{
	private UIWidget _addto;

	private Dictionary<uint, UIComponent_hPBar> _dictHPBar = new Dictionary<uint, UIComponent_hPBar>();

	private uint _bossId;

	private bool _inited;

	private bool _isSpecialHoldUp;

	public bool DisableAfterWin;

	private List<uint> checkedIds = new List<uint>();

	private List<uint> removeIds = new List<uint>();

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			_addto = MonoSingleton<UIMgr>.Get().uiWidget_2dUIBackMost;
		}
		DisableAfterWin = false;
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Clear();
		_inited = false;
		_addto = null;
	}

	public void Update()
	{
		if (_inited)
		{
			UpdateHpBar();
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<uint, UIComponent_hPBar> item in _dictHPBar)
		{
			GLMisc.ReleaseUIComponent(item.Value);
		}
		_dictHPBar.Clear();
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_isSpecialHoldUp = false;
		Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		if (currentDungeon != null && currentDungeon.Data != null)
		{
			ProtoData_HoldUp_task holdUpTaskInfo = Singleton<HoldUpManager>.Get().GetHoldUpTaskInfo(currentDungeon.ID);
			if (holdUpTaskInfo != null)
			{
				_isSpecialHoldUp = holdUpTaskInfo.isSpecial;
			}
		}
	}

	public void UpdateHpBar()
	{
		if (!MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			return;
		}
		List<Character> characters = Singleton<CharacterManager>.Get().Characters;
		if (characters == null)
		{
			return;
		}
		checkedIds.Clear();
		if (!DisableAfterWin)
		{
			for (int i = 0; i < characters.Count; i++)
			{
				Character character = characters.get_Item(i);
				if (character == null || character.Data == null || character.Data.noShowHp == 1)
				{
					continue;
				}
				DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
				if (validCombater == null || validCombater.BindChar == null || !validCombater.Valid || !validCombater.Alive)
				{
					continue;
				}
				if (character.Trait.Check(TagEnum.BOSS) && _bossId == 0)
				{
					_bossId = validCombater.BindChar.RemoteSerial;
				}
				if (!_dictHPBar.ContainsKey(character.RemoteSerial) && validCombater.InFighting && _addto != null)
				{
					UIComponent_hPBar uIComponent = GLMisc.GetUIComponent<UIComponent_hPBar>(Name_UIComponent.UIComponent_hPBar, _addto.transform);
					_dictHPBar.Add(character.RemoteSerial, uIComponent);
					if (_dictHPBar.get_Item(character.RemoteSerial) != null)
					{
						_dictHPBar.get_Item(character.RemoteSerial).Init(validCombater, character.Trait, _isSpecialHoldUp);
					}
				}
				checkedIds.Add(character.RemoteSerial);
			}
		}
		foreach (UIComponent_hPBar value in _dictHPBar.Values)
		{
			if (value != null)
			{
				value.UpdateInfo(_addto.alpha == 0f || !GLMisc.GetActive(_addto.gameObject));
			}
		}
		if (_bossId != 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__BOSSAlive>()?.Invoke(_bossId);
		}
		removeIds.Clear();
		foreach (KeyValuePair<uint, UIComponent_hPBar> item in _dictHPBar)
		{
			if (!checkedIds.Contains(item.Key) || item.Value.DCombater == null || !item.Value.DCombater.Alive)
			{
				removeIds.Add(item.Key);
			}
		}
		for (int j = 0; j < removeIds.Count; j++)
		{
			uint key = removeIds.get_Item(j);
			if (!_dictHPBar.ContainsKey(key))
			{
				continue;
			}
			UIComponent_hPBar uIComponent_hPBar = _dictHPBar.get_Item(key);
			_dictHPBar.Remove(key);
			float recycleTime = UIComponent_hPBar.HPBAR_RECYCLE_DURATION;
			if (uIComponent_hPBar != null)
			{
				if (uIComponent_hPBar.DCombater != null && uIComponent_hPBar.DCombater.Alive)
				{
					recycleTime = 0f;
				}
				uIComponent_hPBar.RecycleHpBar(recycleTime);
			}
		}
	}
}
