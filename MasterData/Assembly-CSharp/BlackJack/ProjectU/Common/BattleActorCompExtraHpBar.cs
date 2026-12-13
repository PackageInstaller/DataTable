using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompExtraHpBar : BattleActorCompBase, IBattleActorCompExtraHpBar, IBattleActorComp, ICommonActorComp, IBattleActorExtraHpBar, IBufProvider
{
	private IBattleActorCompBufContainer _0024xN;

	public BattleActorCompExtraHpBar(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.ExtraHpBar;
	}

	public IEnumerable<int> _0024lnC()
	{
		int num = m_owner._0024SGd()._0024MIC();
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(num);
		if (configDataExtraHpBarCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataExtraHpBarCharacterInfo.ExtraHpBufId;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024xN = m_owner._0024TsC();
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public int _0024BkC()
	{
		List<ActorBufExtraHpBar> list = _0024xN._0024RgC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar);
		int num = 0;
		foreach (ActorBufExtraHpBar item in list)
		{
			num += item._0024UO();
		}
		return num;
	}

	public int _0024ckC()
	{
		foreach (ActorBufExtraHpBar item in _0024xN._0024RgC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar))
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
