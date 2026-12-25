using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SkillEffectMercenaryStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompOwner _0024Uab;

	public SkillEffectMercenaryStaticActorPool(IGamePlayerCompOwner p1, int p2, IEnumerable<int> p3)
	{
		foreach (int item in p3)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			IStaticActor staticActor = StaticActor.Builder._0024zOB(item, p2, configDataCharacterInfo.RelationalBasicCharacterId);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
				continue;
			}
			DebugUtility._0024WDb("MercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", item);
		}
		_0024Uab = p1;
		_0024nsb();
	}

	protected void _0024nsb()
	{
		IGamePlayerCompBattleBase gamePlayerCompBattleBase = _0024Uab._0024aQD<IGamePlayerCompBattleBase>("Battle");
		int charId = gamePlayerCompBattleBase._0024KKd(1);
		int num = m_staticActors.FindIndex((IStaticActor p1) => p1._0024IJC() == charId);
		if (num > 0)
		{
			IStaticActor value = m_staticActors.get_Item(num);
			m_staticActors.set_Item(num, m_staticActors.get_Item(0));
			m_staticActors.set_Item(0, value);
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_SkillEffectMercenary;
	}
}
