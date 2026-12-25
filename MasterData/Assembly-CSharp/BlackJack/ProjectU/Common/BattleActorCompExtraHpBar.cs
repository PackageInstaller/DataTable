using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompExtraHpBar : BattleActorCompBase, IBattleActorCompExtraHpBar, IBattleActorComp, ICommonActorComp, IBattleActorExtraHpBar, IBufProvider
{
	private IBattleActorCompBufContainer _0024Co;

	public BattleActorCompExtraHpBar(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.ExtraHpBar;
	}

	public IEnumerable<int> _0024JoC()
	{
		int p = m_owner._0024UHd()._0024IJC();
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(p);
		if (configDataExtraHpBarCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataExtraHpBarCharacterInfo.ExtraHpBufId;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Co = m_owner._0024stC();
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public int _0024zKC()
	{
		List<ActorBufExtraHpBar> list = _0024Co._0024NhC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar);
		int num = 0;
		foreach (ActorBufExtraHpBar item in list)
		{
			num += item._0024UO();
		}
		return num;
	}

	public int _0024ZKC()
	{
		foreach (ActorBufExtraHpBar item in _0024Co._0024NhC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar))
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
