using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ESEntityDataContainer : IESEntityDataContainer
{
	[CompilerGenerated]
	private Action<EquipSeparatorEntityInfo> _0024kHb;

	private EquipSeparatorEntityInfo _0024KHb;

	public event Action<EquipSeparatorEntityInfo> EventOnUpdateESEntity
	{
		[CompilerGenerated]
		add
		{
			Action<EquipSeparatorEntityInfo> action = _0024kHb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EquipSeparatorEntityInfo> action = _0024kHb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kHb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ESEntityDataContainer(EquipSeparatorEntityInfo _1)
	{
		_0024KHb = _1;
	}

	protected void _0024vQB()
	{
		if (_0024kHb != null)
		{
			_0024kHb(_0024KHb);
		}
	}

	public EquipSeparatorType _0024DLD()
	{
		return _0024KHb.ESType;
	}

	public ConfigDataEquipSeparatorTypeInfo _0024eLD()
	{
		return _0024KHb.ESConf;
	}

	public bool _0024ELD()
	{
		return _0024KHb._0024TGb();
	}

	public int _0024fLD()
	{
		return _0024KHb.ESConf.CustomizedParam;
	}

	public void _0024FLD(int _1, long _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null && _1 >= 0 && _1 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[_1] = _1;
			_0024vQB();
		}
	}

	public void _0024gLD(int _1, CharacterEquipType _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024vQB();
		}
	}

	public void _0024GLD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024vQB();
		}
	}

	public void _0024hLD(int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = _1;
			equipSeparatorCharacterInfo.EnhanceSlot = _1;
			_0024vQB();
		}
	}

	public void _0024HLD(IEnumerable<EquipSeparatorCharacterInfo> _1)
	{
		_0024KHb.AllCharacters.Clear();
		_0024KHb.NewCharacterIds.Clear();
		foreach (EquipSeparatorCharacterInfo item in _1)
		{
			_0024KHb.AllCharacters.set_Item(item.CharId, item);
		}
		_0024vQB();
	}

	public void _0024iLD(int _1)
	{
		if (!_0024lLD(_1) && !_0024KHb.NewCharacterIds.Contains(_1))
		{
			_0024KHb.NewCharacterIds.Add(_1);
			_0024vQB();
		}
	}

	public int _0024ILD()
	{
		return _0024KHb.AllCharacters.Count;
	}

	public IEnumerable<EquipSeparatorCharacterInfo> _0024jLD()
	{
		return _0024KHb.AllCharacters.Values;
	}

	public IEnumerable<int> _0024JLD()
	{
		return _0024KHb.NewCharacterIds;
	}

	public bool _0024kLD(int _1)
	{
		return _0024KHb.NewCharacterIds.Contains(_1);
	}

	public void _0024KLD()
	{
		if (_0024KHb.NewCharacterIds.Count != 0)
		{
			_0024KHb.NewCharacterIds.Clear();
			_0024vQB();
		}
	}

	public bool _0024lLD(int _1)
	{
		return _0024KHb.AllCharacters.ContainsKey(_1);
	}

	public void _0024LLD(EquipSeparatorCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024KHb.AllCharacters.set_Item(_1.CharId, _1);
			_0024vQB();
		}
	}

	public EquipSeparatorCharacterInfo _0024mLD(int _1)
	{
		if (!_0024KHb.AllCharacters.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024MLD(int _1, int _1, bool _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		if (_1)
		{
			if (_1)
			{
				if (!equipSeparatorCharacterInfo.ActiveSkillIds.Contains(_1))
				{
					equipSeparatorCharacterInfo.ActiveSkillIds.Add(_1);
				}
			}
			else if (!equipSeparatorCharacterInfo.PassiveSkillIds.Contains(_1))
			{
				equipSeparatorCharacterInfo.PassiveSkillIds.Add(_1);
			}
		}
		else if (_1)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.Remove(_1);
		}
		else
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.Remove(_1);
		}
		_0024vQB();
	}

	public long _0024nLD(int _1, CharacterEquipType _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return 0L;
		}
		if (!equipSeparatorCharacterInfo.EquipInfos.TryGetValue(_1, out var value))
		{
			return 0L;
		}
		return value;
	}

	public void _0024NLD(int _1, CharacterEquipType _1, long _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			if (_1)
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, _1);
			}
			else
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, 0L);
			}
			_0024vQB();
		}
	}

	public long _0024oLD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return 0L;
		}
		if (_1 < 0 || _1 >= equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			return 0L;
		}
		return equipSeparatorCharacterInfo.SoulInstanceIds[_1];
	}

	public void _0024OLD(int _1, long _1, int _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		if (_1)
		{
			if (_1 < 0 || _1 >= equipSeparatorCharacterInfo.SoulInstanceIds.Length)
			{
				return;
			}
			equipSeparatorCharacterInfo.SoulInstanceIds[_1] = _1;
		}
		else
		{
			for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
			{
				if (equipSeparatorCharacterInfo.SoulInstanceIds[i] == _1)
				{
					equipSeparatorCharacterInfo.SoulInstanceIds[i] = 0L;
					break;
				}
			}
		}
		_0024vQB();
	}

	public void _0024pLD(int _1, List<int> _1, List<int> _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null && _1 != null && _1 != null)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.Clear();
			equipSeparatorCharacterInfo.PassiveSkillIds.Clear();
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(_1);
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(_1);
			_0024vQB();
		}
	}

	public void _0024PLD(int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			if (equipSeparatorCharacterInfo.SoulInstanceIds[i] == _1)
			{
				equipSeparatorCharacterInfo.SoulInstanceIds[i] = 0L;
				break;
			}
		}
		_0024vQB();
	}

	public void _0024qLD(int _1, int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null && _1 >= 0 && _1 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[_1] = _1;
			_0024vQB();
		}
	}

	public void _0024QLD(int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == _1)
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024vQB();
	}

	public void _0024rLD(int _1, CharacterEquipType _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024vQB();
		}
	}

	public void _0024RLD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024vQB();
		}
	}

	public void _0024sLD(int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = _1;
			equipSeparatorCharacterInfo.EnhanceSlot = _1;
			_0024vQB();
		}
	}

	public void _0024SLD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.BigStarStepId = _1;
			_0024vQB();
		}
	}

	public void _0024tLD(int _1, int _1, int _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		bool flag = false;
		if (_1)
		{
			if (equipSeparatorCharacterInfo.ActiveSkillIds.Remove(_1))
			{
				equipSeparatorCharacterInfo.ActiveSkillIds.Add(_1);
				flag = true;
			}
		}
		else if (equipSeparatorCharacterInfo.PassiveSkillIds.Remove(_1))
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.Add(_1);
			flag = true;
		}
		if (flag)
		{
			_0024vQB();
		}
	}

	public void _0024TLD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null || equipSeparatorCharacterInfo.GodDemonInfo == null || _1 <= 0)
		{
			return;
		}
		CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
		if (godDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in godDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					int displayOrder = value.DisplayOrder;
					godDemonInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024wQB(godDemonInfo.GodDemonAttackLinks, displayOrder);
					_0024vQB();
					return;
				}
			}
		}
		if (godDemonInfo.GodDemonDefendLinks == null)
		{
			return;
		}
		foreach (CharacterGodDemonSlotInfo value2 in godDemonInfo.GodDemonDefendLinks.Values)
		{
			if (value2.JoinCharId == _1)
			{
				int displayOrder2 = value2.DisplayOrder;
				godDemonInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024wQB(godDemonInfo.GodDemonDefendLinks, displayOrder2);
				_0024vQB();
				break;
			}
		}
	}

	public int _0024uLD(int _1, bool _1, int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return 0;
		}
		if (equipSeparatorCharacterInfo.GodDemonInfo == null)
		{
			equipSeparatorCharacterInfo.GodDemonInfo = new CharacterGodDemonRefInfo();
		}
		CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary;
		if (_1)
		{
			if (godDemonInfo.GodDemonAttackLinks == null)
			{
				godDemonInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			dictionary = godDemonInfo.GodDemonAttackLinks;
		}
		else
		{
			if (godDemonInfo.GodDemonDefendLinks == null)
			{
				godDemonInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			dictionary = godDemonInfo.GodDemonDefendLinks;
		}
		int num = 0;
		int num2 = int.MaxValue;
		if (dictionary.TryGetValue(_1, out var value))
		{
			num = value.JoinCharId;
			num2 = value.DisplayOrder;
		}
		if (_1 > 0)
		{
			if (value == null)
			{
				value = new CharacterGodDemonSlotInfo(_1);
				value.DisplayOrder = _0024VQB(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024VQB(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024wQB(dictionary, num2);
		}
		_0024vQB();
		return num;
	}

	private int _0024VQB(Dictionary<int, CharacterGodDemonSlotInfo> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in _1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024wQB(Dictionary<int, CharacterGodDemonSlotInfo> _1, int _1)
	{
		if (_1 == null || _1 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in _1)
		{
			CharacterGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > _1 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public bool _0024ULD(int _1, int _1, out bool _1, out int _1, out int _1)
	{
		_1 = false;
		_1 = 0;
		_1 = 0;
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo == null || equipSeparatorCharacterInfo.GodDemonInfo == null)
		{
			return false;
		}
		CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
		if (godDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in godDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					_1 = true;
					_1 = value.SlotId;
					_1 = value.SlotRatioId;
					return true;
				}
			}
		}
		if (godDemonInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in godDemonInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == _1)
				{
					_1 = false;
					_1 = value2.SlotId;
					_1 = value2.SlotRatioId;
					return true;
				}
			}
		}
		return false;
	}

	public void _0024vLD(int _1, bool _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mLD(_1);
		if (equipSeparatorCharacterInfo != null && equipSeparatorCharacterInfo.GodDemonInfo != null)
		{
			CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
			Dictionary<int, CharacterGodDemonSlotInfo> dictionary = godDemonInfo.GodDemonDefendLinks;
			if (_1)
			{
				dictionary = godDemonInfo.GodDemonAttackLinks;
			}
			if (dictionary != null && dictionary.TryGetValue(_1, out var value))
			{
				value.SlotRatioId = _1;
				_0024vQB();
			}
		}
	}
}
