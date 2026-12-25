using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelfByStoreValueBuffPercent : ActorBufHealBySelf
{
	public ActorBufHealBySelfByStoreValueBuffPercent(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (_0024cMC() > 0)
		{
			return _0024hlC().Count > 0;
		}
		return false;
	}

	protected override int _0024cMC()
	{
		if (!(m_owner._0024ihC(_0024jp()) is IActorBufStoreValue actorBufStoreValue))
		{
			return 0;
		}
		ActorBufStoreValue actorBufStoreValue2 = actorBufStoreValue._0024lnC();
		int p = 0;
		switch (_0024kp())
		{
		case 1:
			p = actorBufStoreValue2.m_storeValue1;
			break;
		case 2:
			p = actorBufStoreValue2.m_storeValue2;
			break;
		case 3:
			p = actorBufStoreValue2.m_storeValue3;
			break;
		case 4:
			p = actorBufStoreValue2.m_storeValue4;
			break;
		case 5:
			p = (int)actorBufStoreValue2.m_storeValue5;
			break;
		}
		return (int)(long)(new Fix64(p) * (new Fix64(_0024Jp()) / Formula.Fix64_10000));
	}

	protected override int _0024FMC()
	{
		return 0;
	}

	protected override bool _0024GMC()
	{
		return true;
	}

	private int _0024jp()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	private int _0024Jp()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}

	private int _0024kp()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}
}
