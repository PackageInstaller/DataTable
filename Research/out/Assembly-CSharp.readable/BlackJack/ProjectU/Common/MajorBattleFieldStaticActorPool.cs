using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompMajorBattleFieldBase _0024oab;

	private readonly int _0024Oab;

	private readonly int _0024pab;

	private bool _0024Pab;

	public MajorBattleFieldStaticActorPool(IGamePlayerCompMajorBattleFieldBase p1, int p2, int p3)
	{
		_0024oab = p1;
		_0024Oab = p2;
		_0024pab = p3;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (!_0024Pab)
		{
			foreach (IStaticActor item in _0024oab._0024Rie(_0024Oab, _0024pab))
			{
				m_staticActors.Add(item);
			}
			_0024Pab = true;
		}
		return m_staticActors;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_MajorBattleField;
	}

	public override bool _0024sQd(out EquipSeparatorType p1)
	{
		p1 = EquipSeparatorType.EquipSeparatorType_Unknow;
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(_0024Oab);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			return false;
		}
		p1 = configDataMajorBattleFieldEntryInfo.EquipSeparatorType;
		return true;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		IStaticActor staticActor = _0024oab._0024sie(_0024Oab, _0024pab, p1);
		if (_0024Pab)
		{
			m_staticActors.RemoveAll((IStaticActor staticActor2) => staticActor2.GetCharacterId() == p1);
			if (staticActor != null)
			{
				m_staticActors.Add(staticActor);
			}
		}
		return staticActor;
	}
}
