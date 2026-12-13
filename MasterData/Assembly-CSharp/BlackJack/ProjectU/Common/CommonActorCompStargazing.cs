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
		m_compStargazingPropertiesProvider = new ActorCompStargazingPropertiesProvider(_1, m_dc._0024wRC(), _0024FNC(), _0024GNC());
	}

	public override bool _0024dnC()
	{
		base._0024dnC();
		if (m_compStargazingPropertiesProvider != null)
		{
			m_compStargazingPropertiesProvider._0024dnC();
			m_owner._0024QGd()._0024VoC(m_compStargazingPropertiesProvider);
			m_owner._0024hfC()._0024VoC(m_compStargazingPropertiesProvider);
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024DNC()
	{
		return m_dc._0024wRC();
	}

	public CharacterStargazingStepInfo _0024eNC(int _1)
	{
		return m_dc._0024wRC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ENC()
	{
		return m_dc._0024WRC();
	}

	public CharacterStargazingStepInfo _0024fNC(int _1)
	{
		return _0024ENC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _1);
	}

	public CharacterStargazingStepInfo _0024FNC()
	{
		return _0024ENC().FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == _0024gNC());
	}

	public int _0024gNC()
	{
		return m_dc._0024xRC();
	}

	public int _0024GNC()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in _0024ENC())
		{
			if (item.Level > 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public void _0024hNC(int _1)
	{
		m_compStargazingPropertiesProvider._0024XV();
		if (_0024dJ != null)
		{
			_0024dJ(_1);
		}
	}

	public void _0024HNC(int _1, int _1)
	{
		int num = _0024GNC();
		m_compStargazingPropertiesProvider._0024yV(num);
		if (_0024DJ != null)
		{
			_0024DJ(_1);
		}
	}

	public void _0024iNC(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024FNC();
		m_compStargazingPropertiesProvider._0024YV(characterStargazingStepInfo);
		if (_0024eJ != null)
		{
			_0024eJ(_1);
		}
	}

	public void _0024INC(Action<int> _1)
	{
		EventOnStargazingStepLevel += _1;
	}

	public void _0024jNC(Action<int> _1)
	{
		EventOnBigStarStepLevelChange += _1;
	}

	public void _0024JNC(Action<int> _1)
	{
		EventOnSelectBigStarStepIdChange += _1;
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		m_compStargazingPropertiesProvider._0024LnC();
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.Stargazing;
	}

	public IEnumerable<int> _0024lnC()
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024FNC();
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
