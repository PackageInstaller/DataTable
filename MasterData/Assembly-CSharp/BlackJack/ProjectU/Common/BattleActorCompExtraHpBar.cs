using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompExtraHpBar : BattleActorCompBase, IBattleActorCompExtraHpBar, IBattleActorComp, ICommonActorComp, IBattleActorExtraHpBar, IBufProvider
{
	private IBattleActorCompBufContainer _0024Bo;

	public BattleActorCompExtraHpBar(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.ExtraHpBar;
	}

	public IEnumerable<int> _0024OIC()
	{
		int num = m_owner._0024Qcd()._0024QeC();
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(num);
		if (configDataExtraHpBarCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataExtraHpBarCharacterInfo.ExtraHpBufId;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024Bo = m_owner._0024WNC();
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public int _0024fFC()
	{
		List<ActorBufExtraHpBar> list = _0024Bo._0024wBC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar);
		int num = 0;
		foreach (ActorBufExtraHpBar item in list)
		{
			num += item._0024UO();
		}
		return num;
	}

	public int _0024FFC()
	{
		foreach (ActorBufExtraHpBar item in _0024Bo._0024wBC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar))
		{
			int num = item._0024uO();
			if (num >= 0)
			{
				return item._0024UO() - num;
			}
		}
		return -1;
	}
}
