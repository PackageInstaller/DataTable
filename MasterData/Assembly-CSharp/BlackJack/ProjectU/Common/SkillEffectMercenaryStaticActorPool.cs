using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SkillEffectMercenaryStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompOwner _0024eyA;

	public SkillEffectMercenaryStaticActorPool(IGamePlayerCompOwner _1, int _1, IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			IStaticActor staticActor = StaticActor.Builder._0024VnB(item, _1, configDataCharacterInfo.RelationalBasicCharacterId);
			if (staticActor != null)
			{
				_0024bRb(staticActor);
				continue;
			}
			DebugUtility._0024Pdb("MercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", item);
		}
		_0024eyA = _1;
		_0024cRb();
	}

	protected void _0024cRb()
	{
		IGamePlayerCompBattleBase gamePlayerCompBattleBase = _0024eyA._0024ikD<IGamePlayerCompBattleBase>("Battle");
		int charId = gamePlayerCompBattleBase._0024Gfd(1);
		int num = m_staticActors.FindIndex((IStaticActor staticActor) => staticActor._0024QeC() == charId);
		if (num > 0)
		{
			IStaticActor value = m_staticActors.get_Item(num);
			m_staticActors.set_Item(num, m_staticActors.get_Item(0));
			m_staticActors.set_Item(0, value);
		}
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_SkillEffectMercenary;
	}
}
