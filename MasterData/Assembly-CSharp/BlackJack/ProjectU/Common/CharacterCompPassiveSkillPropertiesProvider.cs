using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CharacterCompPassiveSkillPropertiesProvider(ICommonActorCompOwner _1) : ActorCompPropertiesProvider(_1)
{
	public IBattleActorCompBufContainer m_compBufContainer;

	public IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	public Action<int> EventOnPropertiesGroupDirty;

	private readonly Dictionary<int, CharacterPassiveSkillPropertiesProvider> _0024Rn = new Dictionary<int, CharacterPassiveSkillPropertiesProvider>();

	public void _0024Yy(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(item);
			_0024PV(characterPassiveSkillPropertiesProvider);
			_0024Rn.Add(item, characterPassiveSkillPropertiesProvider);
		}
		_0024oV();
		_0024OV();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024pV());
		}
	}

	public void _0024zy(int _1)
	{
		if (!_0024Rn.ContainsKey(_1))
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(_1);
			_0024PV(characterPassiveSkillPropertiesProvider);
			_0024Rn.Add(_1, characterPassiveSkillPropertiesProvider);
			_0024oV();
			_0024OV();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024pV());
			}
		}
	}

	public void _0024Zy(int _1)
	{
		if (_0024Rn.TryGetValue(_1, out var _))
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = _0024Rn.get_Item(_1);
			_0024qV(characterPassiveSkillPropertiesProvider);
			_0024Rn.Remove(_1);
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024pV());
			}
		}
	}

	public void _0024aY()
	{
		foreach (KeyValuePair<int, CharacterPassiveSkillPropertiesProvider> item in _0024Rn)
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = _0024Rn.get_Item(item.Key);
			_0024qV(characterPassiveSkillPropertiesProvider);
		}
		_0024Rn.Clear();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024pV());
		}
	}

	public override void _0024LIC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	public override void _0024mIC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}
}
