using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CharacterCompPassiveSkillPropertiesProvider(ICommonActorCompOwner p1) : ActorCompPropertiesProvider(p1)
{
	public IBattleActorCompBufContainer m_compBufContainer;

	public IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	public Action<int> EventOnPropertiesGroupDirty;

	private readonly Dictionary<int, CharacterPassiveSkillPropertiesProvider> _0024sn = new Dictionary<int, CharacterPassiveSkillPropertiesProvider>();

	public void _0024AY(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(item);
			_0024QV(characterPassiveSkillPropertiesProvider);
			_0024sn.Add(item, characterPassiveSkillPropertiesProvider);
		}
		_0024pV();
		_0024PV();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024qV());
		}
	}

	public void _0024bY(int p1)
	{
		if (!_0024sn.ContainsKey(p1))
		{
			CharacterPassiveSkillPropertiesProvider characterPassiveSkillPropertiesProvider = new CharacterPassiveSkillPropertiesProvider(p1);
			_0024QV(characterPassiveSkillPropertiesProvider);
			_0024sn.Add(p1, characterPassiveSkillPropertiesProvider);
			_0024pV();
			_0024PV();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024qV());
			}
		}
	}

	public void _0024BY(int p1)
	{
		if (_0024sn.TryGetValue(p1, out var _))
		{
			CharacterPassiveSkillPropertiesProvider p2 = _0024sn.get_Item(p1);
			_0024rV(p2);
			_0024sn.Remove(p1);
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(_0024qV());
			}
		}
	}

	public void _0024cY()
	{
		foreach (KeyValuePair<int, CharacterPassiveSkillPropertiesProvider> item in _0024sn)
		{
			CharacterPassiveSkillPropertiesProvider p = _0024sn.get_Item(item.Key);
			_0024rV(p);
		}
		_0024sn.Clear();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(_0024qV());
		}
	}

	public override void _0024GoC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, p1);
	}

	public override void _0024hoC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, p1);
	}
}
