using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ESEntityDataContainer : IESEntityDataContainer
{
	[CompilerGenerated]
	private Action<EquipSeparatorEntityInfo> _0024Hkb;

	private EquipSeparatorEntityInfo _0024ikb;

	public event Action<EquipSeparatorEntityInfo> EventOnUpdateESEntity
	{
		[CompilerGenerated]
		add
		{
			Action<EquipSeparatorEntityInfo> action = _0024Hkb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EquipSeparatorEntityInfo> action = _0024Hkb;
			Action<EquipSeparatorEntityInfo> action2;
			do
			{
				action2 = action;
				Action<EquipSeparatorEntityInfo> value2 = (Action<EquipSeparatorEntityInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ESEntityDataContainer(EquipSeparatorEntityInfo p1)
	{
		_0024ikb = p1;
	}

	protected void _0024YsB()
	{
		if (_0024Hkb != null)
		{
			_0024Hkb(_0024ikb);
		}
	}

	public EquipSeparatorType _0024VRD()
	{
		return _0024ikb.ESType;
	}

	public ConfigDataEquipSeparatorTypeInfo _0024wRD()
	{
		return _0024ikb.ESConf;
	}

	public bool _0024WRD()
	{
		return _0024ikb._0024cHb();
	}

	public int _0024xRD()
	{
		return _0024ikb.ESConf.CustomizedParam;
	}

	public void _0024XRD(int p1, long p2, int p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null && p3 >= 0 && p3 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[p3] = p2;
			_0024YsB();
		}
	}

	public void _0024yRD(int p1, CharacterEquipType p2, long p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(p2, p3);
			_0024YsB();
		}
	}

	public void _0024YRD(int p1, int p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024YsB();
		}
	}

	public void _0024zRD(int p1, int p2, int p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = p2;
			equipSeparatorCharacterInfo.EnhanceSlot = p3;
			_0024YsB();
		}
	}

	public void _0024ZRD(IEnumerable<EquipSeparatorCharacterInfo> p1)
	{
		_0024ikb.AllCharacters.Clear();
		_0024ikb.NewCharacterIds.Clear();
		foreach (EquipSeparatorCharacterInfo item in p1)
		{
			_0024ikb.AllCharacters.set_Item(item.CharId, item);
		}
		_0024YsB();
	}

	public void _0024asD(int p1)
	{
		if (!_0024dsD(p1) && !_0024ikb.NewCharacterIds.Contains(p1))
		{
			_0024ikb.NewCharacterIds.Add(p1);
			_0024YsB();
		}
	}

	public int _0024AsD()
	{
		return _0024ikb.AllCharacters.Count;
	}

	public IEnumerable<EquipSeparatorCharacterInfo> _0024bsD()
	{
		return _0024ikb.AllCharacters.Values;
	}

	public IEnumerable<int> _0024BsD()
	{
		return _0024ikb.NewCharacterIds;
	}

	public bool _0024csD(int p1)
	{
		return _0024ikb.NewCharacterIds.Contains(p1);
	}

	public void _0024CsD()
	{
		if (_0024ikb.NewCharacterIds.Count != 0)
		{
			_0024ikb.NewCharacterIds.Clear();
			_0024YsB();
		}
	}

	public bool _0024dsD(int p1)
	{
		return _0024ikb.AllCharacters.ContainsKey(p1);
	}

	public void _0024DsD(EquipSeparatorCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024ikb.AllCharacters.set_Item(p1.CharId, p1);
			_0024YsB();
		}
	}

	public EquipSeparatorCharacterInfo _0024esD(int p1)
	{
		if (!_0024ikb.AllCharacters.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024EsD(int p1, int p2, bool p3, bool p4)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		if (p4)
		{
			if (p3)
			{
				if (!equipSeparatorCharacterInfo.ActiveSkillIds.Contains(p2))
				{
					equipSeparatorCharacterInfo.ActiveSkillIds.Add(p2);
				}
			}
			else if (!equipSeparatorCharacterInfo.PassiveSkillIds.Contains(p2))
			{
				equipSeparatorCharacterInfo.PassiveSkillIds.Add(p2);
			}
		}
		else if (p3)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.Remove(p2);
		}
		else
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.Remove(p2);
		}
		_0024YsB();
	}

	public long _0024fsD(int p1, CharacterEquipType p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return 0L;
		}
		if (!equipSeparatorCharacterInfo.EquipInfos.TryGetValue(p2, out var value))
		{
			return 0L;
		}
		return value;
	}

	public void _0024FsD(int p1, CharacterEquipType p2, long p3, bool p4)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			if (p4)
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(p2, p3);
			}
			else
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(p2, 0L);
			}
			_0024YsB();
		}
	}

	public long _0024gsD(int p1, int p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return 0L;
		}
		if (p2 < 0 || p2 >= equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			return 0L;
		}
		return equipSeparatorCharacterInfo.SoulInstanceIds[p2];
	}

	public void _0024GsD(int p1, long p2, int p3, bool p4)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		if (p4)
		{
			if (p3 < 0 || p3 >= equipSeparatorCharacterInfo.SoulInstanceIds.Length)
			{
				return;
			}
			equipSeparatorCharacterInfo.SoulInstanceIds[p3] = p2;
		}
		else
		{
			for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
			{
				if (equipSeparatorCharacterInfo.SoulInstanceIds[i] == p2)
				{
					equipSeparatorCharacterInfo.SoulInstanceIds[i] = 0L;
					break;
				}
			}
		}
		_0024YsB();
	}

	public void _0024hsD(int p1, List<int> p2, List<int> p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null && p2 != null && p3 != null)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.Clear();
			equipSeparatorCharacterInfo.PassiveSkillIds.Clear();
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(p2);
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(p3);
			_0024YsB();
		}
	}

	public void _0024HsD(int p1, long p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			if (equipSeparatorCharacterInfo.SoulInstanceIds[i] == p2)
			{
				equipSeparatorCharacterInfo.SoulInstanceIds[i] = 0L;
				break;
			}
		}
		_0024YsB();
	}

	public void _0024isD(int p1, int p2, long p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null && p2 >= 0 && p2 < equipSeparatorCharacterInfo.SoulInstanceIds.Length)
		{
			equipSeparatorCharacterInfo.SoulInstanceIds[p2] = p3;
			_0024YsB();
		}
	}

	public void _0024IsD(int p1, long p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == p2)
			{
				equipSeparatorCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024YsB();
	}

	public void _0024jsD(int p1, CharacterEquipType p2, long p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(p2, p3);
			_0024YsB();
		}
	}

	public void _0024JsD(int p1, int p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = 0;
			equipSeparatorCharacterInfo.EnhanceSlot = 0;
			_0024YsB();
		}
	}

	public void _0024ksD(int p1, int p2, int p3)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.EnhanceFabaoId = p2;
			equipSeparatorCharacterInfo.EnhanceSlot = p3;
			_0024YsB();
		}
	}

	public void _0024KsD(int p1, int p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null)
		{
			equipSeparatorCharacterInfo.BigStarStepId = p2;
			_0024YsB();
		}
	}

	public void _0024lsD(int p1, int p2, int p3, bool p4)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return;
		}
		bool flag = false;
		if (p4)
		{
			if (equipSeparatorCharacterInfo.ActiveSkillIds.Remove(p2))
			{
				equipSeparatorCharacterInfo.ActiveSkillIds.Add(p3);
				flag = true;
			}
		}
		else if (equipSeparatorCharacterInfo.PassiveSkillIds.Remove(p2))
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.Add(p3);
			flag = true;
		}
		if (flag)
		{
			_0024YsB();
		}
	}

	public void _0024LsD(int p1, int p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null || equipSeparatorCharacterInfo.GodDemonInfo == null || p2 <= 0)
		{
			return;
		}
		CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
		if (godDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in godDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p2)
				{
					int displayOrder = value.DisplayOrder;
					godDemonInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024ZsB(godDemonInfo.GodDemonAttackLinks, displayOrder);
					_0024YsB();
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
			if (value2.JoinCharId == p2)
			{
				int displayOrder2 = value2.DisplayOrder;
				godDemonInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024ZsB(godDemonInfo.GodDemonDefendLinks, displayOrder2);
				_0024YsB();
				break;
			}
		}
	}

	public int _0024msD(int p1, bool p2, int p3, int p4, int p5)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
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
		if (p2)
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
		int p6 = int.MaxValue;
		if (dictionary.TryGetValue(p3, out var value))
		{
			num = value.JoinCharId;
			p6 = value.DisplayOrder;
		}
		if (p4 > 0)
		{
			if (value == null)
			{
				value = new CharacterGodDemonSlotInfo(p3);
				value.DisplayOrder = _0024zsB(dictionary);
				dictionary.set_Item(p3, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024zsB(dictionary);
			}
			value.JoinCharId = p4;
			value.SlotRatioId = p5;
		}
		else if (value != null)
		{
			dictionary.Remove(p3);
			_0024ZsB(dictionary, p6);
		}
		_0024YsB();
		return num;
	}

	private int _0024zsB(Dictionary<int, CharacterGodDemonSlotInfo> p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in p1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024ZsB(Dictionary<int, CharacterGodDemonSlotInfo> p1, int p2)
	{
		if (p1 == null || p2 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in p1)
		{
			CharacterGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > p2 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public bool _0024MsD(int p1, int p2, out bool p3, out int p4, out int p5)
	{
		p3 = false;
		p4 = 0;
		p5 = 0;
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo == null || equipSeparatorCharacterInfo.GodDemonInfo == null)
		{
			return false;
		}
		CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
		if (godDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in godDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p2)
				{
					p3 = true;
					p4 = value.SlotId;
					p5 = value.SlotRatioId;
					return true;
				}
			}
		}
		if (godDemonInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in godDemonInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == p2)
				{
					p3 = false;
					p4 = value2.SlotId;
					p5 = value2.SlotRatioId;
					return true;
				}
			}
		}
		return false;
	}

	public void _0024nsD(int p1, bool p2, int p3, int p4)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024esD(p1);
		if (equipSeparatorCharacterInfo != null && equipSeparatorCharacterInfo.GodDemonInfo != null)
		{
			CharacterGodDemonRefInfo godDemonInfo = equipSeparatorCharacterInfo.GodDemonInfo;
			Dictionary<int, CharacterGodDemonSlotInfo> dictionary = godDemonInfo.GodDemonDefendLinks;
			if (p2)
			{
				dictionary = godDemonInfo.GodDemonAttackLinks;
			}
			if (dictionary != null && dictionary.TryGetValue(p3, out var value))
			{
				value.SlotRatioId = p4;
				_0024YsB();
			}
		}
	}
}
