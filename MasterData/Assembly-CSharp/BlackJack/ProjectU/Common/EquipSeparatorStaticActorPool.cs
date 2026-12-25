using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024lab;

	private readonly IGamePlayerCharacterBase _0024Lab;

	private readonly EquipSeparatorType _0024mab;

	private readonly List<int> _0024Mab;

	private bool _0024nab;

	public EquipSeparatorStaticActorPool(IGamePlayerCompEquipSeparatorBase p1, IGamePlayerCharacterBase p2, EquipSeparatorType p3, IEnumerable<int> p4)
	{
		_0024lab = p1;
		_0024Lab = p2;
		_0024mab = p3;
		_0024Mab = new List<int>();
		if (p4 != null)
		{
			_0024Mab.AddRange(p4);
		}
	}

	public override bool _0024sQd(out EquipSeparatorType p1)
	{
		p1 = _0024mab;
		return true;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_EquipSeparator;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (!_0024nab)
		{
			IEnumerable<IStaticActor> enumerable;
			if (_0024lab._0024ktD(_0024mab))
			{
				enumerable = _0024lab._0024KtD(_0024mab);
			}
			else if (_0024mab != EquipSeparatorType.EquipSeparatorType_PeakArenaPVP)
			{
				DebugUtility._0024wDb("[ES] staticpool esEntity:{0} not initilized.", _0024mab);
				enumerable = new List<IStaticActor>();
			}
			else
			{
				enumerable = _0024Lab._0024SnD();
			}
			foreach (IStaticActor item in enumerable)
			{
				if (_0024Mab.Contains(item._0024IJC()))
				{
					m_staticActors.Add(item);
				}
			}
			_0024nab = true;
		}
		return m_staticActors;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		IStaticActor staticActor = null;
		staticActor = ((!_0024lab._0024ktD(_0024mab)) ? _0024Lab._0024snD(p1) : _0024lab._0024ItD(_0024mab, p1));
		if (staticActor != null && _0024nab)
		{
			IStaticActor staticActor2 = m_staticActors.Find((IStaticActor staticActor3) => staticActor3.GetCharacterId() == p1);
			if (staticActor2 != null)
			{
				m_staticActors.Remove(staticActor2);
			}
			if (_0024Mab.Contains(staticActor._0024IJC()))
			{
				m_staticActors.Add(staticActor);
			}
		}
		return staticActor;
	}
}
