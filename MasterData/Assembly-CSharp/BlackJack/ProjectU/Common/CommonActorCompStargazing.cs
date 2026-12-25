using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStargazing : CommonActorCompBase, ICommonActorCompStargazing, ICommonActorComp, ICommonActorStargazing, IBufProvider
{
	protected ICommonActorStargazingDataContainer m_dc;

	protected ActorCompStargazingPropertiesProvider m_compStargazingPropertiesProvider;

	[CompilerGenerated]
	private Action<int> _0024DJ;

	[CompilerGenerated]
	private Action<int> _0024eJ;

	[CompilerGenerated]
	private Action<int> _0024EJ;

	public event Action<int> EventOnStargazingStepLevel
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024DJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024DJ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024DJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024DJ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnBigStarStepLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024eJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eJ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024eJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eJ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSelectBigStarStepIdChange
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024EJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024EJ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024EJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024EJ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompStargazing(ICommonActorCompOwner p1, ICommonActorStargazingDataContainer p2)
		: base(p1)
	{
		m_dc = p2;
		m_compStargazingPropertiesProvider = new ActorCompStargazingPropertiesProvider(p1, m_dc._0024USC(), _0024eOC(), _0024fOC());
	}

	public override bool _0024BoC()
	{
		base._0024BoC();
		if (m_compStargazingPropertiesProvider != null)
		{
			m_compStargazingPropertiesProvider._0024BoC();
			m_owner._0024SHd()._0024upC(m_compStargazingPropertiesProvider);
			m_owner._0024CgC()._0024upC(m_compStargazingPropertiesProvider);
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024cOC()
	{
		return m_dc._0024USC();
	}

	public CharacterStargazingStepInfo _0024COC(int p1)
	{
		return m_dc._0024USC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == p1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024dOC()
	{
		return m_dc._0024vSC();
	}

	public CharacterStargazingStepInfo _0024DOC(int p1)
	{
		return _0024dOC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == p1);
	}

	public CharacterStargazingStepInfo _0024eOC()
	{
		return _0024dOC().FirstOrDefault((CharacterStargazingStepInfo p1) => p1.StepId == _0024EOC());
	}

	public int _0024EOC()
	{
		return m_dc._0024VSC();
	}

	public int _0024fOC()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in _0024dOC())
		{
			if (item.Level > 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public void _0024FOC(int p1)
	{
		m_compStargazingPropertiesProvider._0024zV();
		if (_0024DJ != null)
		{
			_0024DJ(p1);
		}
	}

	public void _0024gOC(int p1, int p2)
	{
		int p3 = _0024fOC();
		m_compStargazingPropertiesProvider._0024ZV(p3);
		if (_0024eJ != null)
		{
			_0024eJ(p1);
		}
	}

	public void _0024GOC(int p1)
	{
		CharacterStargazingStepInfo p2 = _0024eOC();
		m_compStargazingPropertiesProvider._0024aw(p2);
		if (_0024EJ != null)
		{
			_0024EJ(p1);
		}
	}

	public void _0024hOC(Action<int> p1)
	{
		EventOnStargazingStepLevel += p1;
	}

	public void _0024HOC(Action<int> p1)
	{
		EventOnBigStarStepLevelChange += p1;
	}

	public void _0024iOC(Action<int> p1)
	{
		EventOnSelectBigStarStepIdChange += p1;
	}

	public override void _0024koC()
	{
		base._0024koC();
		m_compStargazingPropertiesProvider._0024koC();
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.Stargazing;
	}

	public IEnumerable<int> _0024JoC()
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024eOC();
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level <= 0)
		{
			yield break;
		}
		ConfigDataCharacterStargazingLevelInfo characterStargazingLevelInfo = ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(characterStargazingStepInfo.StepId, characterStargazingStepInfo.Level);
		if (characterStargazingLevelInfo == null)
		{
			yield break;
		}
		foreach (int buff in characterStargazingLevelInfo.Buffs)
		{
			yield return buff;
		}
	}
}
