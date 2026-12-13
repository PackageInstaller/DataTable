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
	private Action<int> _0024dJ;

	[CompilerGenerated]
	private Action<int> _0024DJ;

	[CompilerGenerated]
	private Action<int> _0024eJ;

	public event Action<int> EventOnStargazingStepLevel
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024dJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dJ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024dJ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dJ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnBigStarStepLevelChange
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

	public event Action<int> EventOnSelectBigStarStepIdChange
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

	public CommonActorCompStargazing(ICommonActorCompOwner _1, ICommonActorStargazingDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
		m_compStargazingPropertiesProvider = new ActorCompStargazingPropertiesProvider(_1, m_dc._0024znC(), _0024jjC(), _0024kjC());
	}

	public override bool _0024GIC()
	{
		base._0024GIC();
		if (m_compStargazingPropertiesProvider != null)
		{
			m_compStargazingPropertiesProvider._0024GIC();
			m_owner._0024Ocd()._0024zJC(m_compStargazingPropertiesProvider);
			m_owner._0024lAC()._0024zJC(m_compStargazingPropertiesProvider);
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024hjC()
	{
		return m_dc._0024znC();
	}

	public CharacterStargazingStepInfo _0024HjC(int _1)
	{
		return m_dc._0024znC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ijC()
	{
		return m_dc._0024ZnC();
	}

	public CharacterStargazingStepInfo _0024IjC(int _1)
	{
		return _0024ijC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _1);
	}

	public CharacterStargazingStepInfo _0024jjC()
	{
		return _0024ijC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _0024JjC());
	}

	public int _0024JjC()
	{
		return m_dc._0024aNC();
	}

	public int _0024kjC()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in _0024ijC())
		{
			if (item.Level > 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public void _0024KjC(int _1)
	{
		m_compStargazingPropertiesProvider._0024yV();
		if (_0024dJ != null)
		{
			_0024dJ(_1);
		}
	}

	public void _0024ljC(int _1, int _1)
	{
		int num = _0024kjC();
		m_compStargazingPropertiesProvider._0024YV(num);
		if (_0024DJ != null)
		{
			_0024DJ(_1);
		}
	}

	public void _0024LjC(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024jjC();
		m_compStargazingPropertiesProvider._0024zV(characterStargazingStepInfo);
		if (_0024eJ != null)
		{
			_0024eJ(_1);
		}
	}

	public void _0024mjC(Action<int> _1)
	{
		EventOnStargazingStepLevel += _1;
	}

	public void _0024MjC(Action<int> _1)
	{
		EventOnBigStarStepLevelChange += _1;
	}

	public void _0024njC(Action<int> _1)
	{
		EventOnSelectBigStarStepIdChange += _1;
	}

	public override void _0024pIC()
	{
		base._0024pIC();
		m_compStargazingPropertiesProvider._0024pIC();
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.Stargazing;
	}

	public IEnumerable<int> _0024OIC()
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024jjC();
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
