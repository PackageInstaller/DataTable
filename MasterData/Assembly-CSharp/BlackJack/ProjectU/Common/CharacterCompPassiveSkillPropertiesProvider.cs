using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CharacterCompPassiveSkillPropertiesProvider(ICommonActorCompOwner _1) : ActorCompPropertiesProvider(_1)
{
	public IBattleActorCompBufContainer m_compBufContainer;

	public IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	public Action<int> EventOnPropertiesGroupDirty;

	private readonly Dictionary<int, CharacterPassiveSkillPropertiesProvider> _0024nn = new Dictionary<int, CharacterPassiveSkillPropertiesProvider>();

	public void _0024xy(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(item);
			_0024pV(characterPassiveSkillPropertiesProvider);
			_0024nn.Add(item, characterPassiveSkillPropertiesProvider);
		}
		_0024NV();
		_0024oV();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024OV());
		}
	}

	public void _0024Xy(int _1)
	{
		if (!_0024nn.ContainsKey(_1))
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(_1);
			_0024pV(characterPassiveSkillPropertiesProvider);
			_0024nn.Add(_1, characterPassiveSkillPropertiesProvider);
			_0024NV();
			_0024oV();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024OV());
			}
		}
	}

	public void _0024yy(int _1)
	{
		if (_0024nn.TryGetValue(_1, out var _))
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = _0024nn.get_Item(_1);
			_0024PV(characterPassiveSkillPropertiesProvider);
			_0024nn.Remove(_1);
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024OV());
			}
		}
	}

	public void _0024Yy()
	{
		foreach (KeyValuePair<int, CharacterPassiveSkillPropertiesProvider> item in _0024nn)
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = _0024nn.get_Item(item.Key);
			_0024PV(characterPassiveSkillPropertiesProvider);
		}
		_0024nn.Clear();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024OV());
		}
	}

	public override void _0024inC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	public override void _0024InC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}
}
