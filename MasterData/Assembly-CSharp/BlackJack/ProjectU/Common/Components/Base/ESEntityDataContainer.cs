using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ESEntityDataContainer : IESEntityDataContainer
{
	[CompilerGenerated]
	private Action<EquipSeparatorEntityInfo> _0024kJb;

	private EquipSeparatorEntityInfo _0024KJb;

	public event Action<EquipSeparatorEntityInfo> EventOnUpdateESEntity
	{
		[CompilerGenerated]
		add
		{
			Action<EquipSeparatorEntityInfo> action = _0024kJb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kJb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EquipSeparatorEntityInfo> action = _0024kJb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kJb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ESEntityDataContainer(EquipSeparatorEntityInfo _1)
	{
		_0024KJb = _1;
	}

	protected void _0024qRB()
	{
		if (_0024kJb != null)
		{
			_0024kJb(_0024KJb);
		}
	}

	public EquipSeparatorType _0024TQD()
	{
		return _0024KJb.ESType;
	}

	public ConfigDataEquipSeparatorTypeInfo _0024uQD()
	{
		return _0024KJb.ESConf;
	}

	public bool _0024UQD()
	{
		return _0024KJb._0024wGb();
	}

	public int _0024vQD()
	{
		return _0024KJb.ESConf.CustomizedParam;
	}

	public void _0024VQD(int _1, long _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null && _1 >= 0 && _1 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[_1] = _1;
			_0024qRB();
		}
	}

	public void _0024wQD(int _1, CharacterEquipType _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024qRB();
		}
	}

	public void _0024WQD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024qRB();
		}
	}

	public void _0024xQD(int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = _1;
			equipSeparatorCharacterInfo.EnhanceSlot = _1;
			_0024qRB();
		}
	}

	public void _0024XQD(IEnumerable<EquipSeparatorCharacterInfo> _1)
	{
		_0024KJb.AllCharacters.Clear();
		_0024KJb.NewCharacterIds.Clear();
		foreach (EquipSeparatorCharacterInfo item in _1)
		{
			_0024KJb.AllCharacters.set_Item(item.CharId, item);
		}
		_0024qRB();
	}

	public void _0024yQD(int _1)
	{
		if (!_0024brD(_1) && !_0024KJb.NewCharacterIds.Contains(_1))
		{
			_0024KJb.NewCharacterIds.Add(_1);
			_0024qRB();
		}
	}

	public int _0024YQD()
	{
		return _0024KJb.AllCharacters.Count;
	}

	public IEnumerable<EquipSeparatorCharacterInfo> _0024zQD()
	{
		return _0024KJb.AllCharacters.Values;
	}

	public IEnumerable<int> _0024ZQD()
	{
		return _0024KJb.NewCharacterIds;
	}

	public bool _0024arD(int _1)
	{
		return _0024KJb.NewCharacterIds.Contains(_1);
	}

	public void _0024ArD()
	{
		if (_0024KJb.NewCharacterIds.Count != 0)
		{
			_0024KJb.NewCharacterIds.Clear();
			_0024qRB();
		}
	}

	public bool _0024brD(int _1)
	{
		return _0024KJb.AllCharacters.ContainsKey(_1);
	}

	public void _0024BrD(EquipSeparatorCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024KJb.AllCharacters.set_Item(_1.CharId, _1);
			_0024qRB();
		}
	}

	public EquipSeparatorCharacterInfo _0024crD(int _1)
	{
		if (!_0024KJb.AllCharacters.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024CrD(int _1, int _1, bool _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
		_0024qRB();
	}

	public long _0024drD(int _1, CharacterEquipType _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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

	public void _0024DrD(int _1, CharacterEquipType _1, long _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
			_0024qRB();
		}
	}

	public long _0024erD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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

	public void _0024ErD(int _1, long _1, int _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
		_0024qRB();
	}

	public void _0024frD(int _1, List<int> _1, List<int> _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null && _1 != null && _1 != null)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.Clear();
			equipSeparatorCharacterInfo.PassiveSkillIds.Clear();
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(_1);
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(_1);
			_0024qRB();
		}
	}

	public void _0024FrD(int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
		_0024qRB();
	}

	public void _0024grD(int _1, int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null && _1 >= 0 && _1 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[_1] = _1;
			_0024qRB();
		}
	}

	public void _0024GrD(int _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
		_0024qRB();
	}

	public void _0024hrD(int _1, CharacterEquipType _1, long _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024qRB();
		}
	}

	public void _0024HrD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024qRB();
		}
	}

	public void _0024irD(int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = _1;
			equipSeparatorCharacterInfo.EnhanceSlot = _1;
			_0024qRB();
		}
	}

	public void _0024IrD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.BigStarStepId = _1;
			_0024qRB();
		}
	}

	public void _0024jrD(int _1, int _1, int _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
			_0024qRB();
		}
	}

	public void _0024JrD(int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
					_0024rRB(godDemonInfo.GodDemonAttackLinks, displayOrder);
					_0024qRB();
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
				_0024rRB(godDemonInfo.GodDemonDefendLinks, displayOrder2);
				_0024qRB();
				break;
			}
		}
	}

	public int _0024krD(int _1, bool _1, int _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
				value.DisplayOrder = _0024QRB(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024QRB(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024rRB(dictionary, num2);
		}
		_0024qRB();
		return num;
	}

	private int _0024QRB(Dictionary<int, CharacterGodDemonSlotInfo> _1)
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

	private void _0024rRB(Dictionary<int, CharacterGodDemonSlotInfo> _1, int _1)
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

	public bool _0024KrD(int _1, int _1, out bool _1, out int _1, out int _1)
	{
		_1 = false;
		_1 = 0;
		_1 = 0;
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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

	public void _0024lrD(int _1, bool _1, int _1, int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024crD(_1);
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
				_0024qRB();
			}
		}
	}
}
