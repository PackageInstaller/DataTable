using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024WXA;

	private readonly IGamePlayerCharacterBase _0024xXA;

	private readonly EquipSeparatorType _0024XXA;

	private readonly List<int> _0024yXA;

	private bool _0024YXA;

	public EquipSeparatorStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, EquipSeparatorType _1, IEnumerable<int> _1)
	{
		_0024WXA = _1;
		_0024xXA = _1;
		_0024XXA = _1;
		_0024yXA = new List<int>();
		if (_1 != null)
		{
			_0024yXA.AddRange(_1);
		}
	}

	public override bool _0024nld(out EquipSeparatorType _1)
	{
		_1 = _0024XXA;
		return true;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_EquipSeparator;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (!_0024YXA)
		{
			IEnumerable<IStaticActor> enumerable;
			if (_0024WXA._0024sMD(_0024XXA))
			{
				enumerable = _0024WXA._0024SMD(_0024XXA);
			}
			else if (_0024XXA != EquipSeparatorType.EquipSeparatorType_PeakArenaPVP)
			{
				DebugUtility._0024pdb("[ES] staticpool esEntity:{0} not initilized.", _0024XXA);
				enumerable = new List<IStaticActor>();
			}
			else
			{
				enumerable = _0024xXA._0024AhD();
			}
			foreach (IStaticActor item in enumerable)
			{
				if (_0024yXA.Contains(item._0024QeC()))
				{
					m_staticActors.Add(item);
				}
			}
			_0024YXA = true;
		}
		return m_staticActors;
	}

	public override IStaticActor _0024Mld(int _1)
	{
		IStaticActor staticActor = null;
		staticActor = ((!_0024WXA._0024sMD(_0024XXA)) ? _0024xXA._0024ahD(_1) : _0024WXA._0024QMD(_0024XXA, _1));
		if (staticActor != null && _0024YXA)
		{
			IStaticActor staticActor2 = m_staticActors.Find((IStaticActor staticActor3) => staticActor3.GetCharacterId() == _1);
			if (staticActor2 != null)
			{
				m_staticActors.Remove(staticActor2);
			}
			if (_0024yXA.Contains(staticActor._0024QeC()))
			{
				m_staticActors.Add(staticActor);
			}
		}
		return staticActor;
	}
}
