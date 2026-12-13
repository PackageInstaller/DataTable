using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelfByStoreValueBuffPercent : ActorBufHealBySelf
{
	public ActorBufHealBySelfByStoreValueBuffPercent(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (_0024ihC() > 0)
		{
			return _0024nFC().Count > 0;
		}
		return false;
	}

	protected override int _0024ihC()
	{
		if (!(m_owner._0024QBC(_0024jp()) is IActorBufStoreValue actorBufStoreValue))
		{
			return 0;
		}
		ActorBufStoreValue actorBufStoreValue2 = actorBufStoreValue._0024rHC();
		int num = 0;
		switch (_0024kp())
		{
		case 1:
			num = actorBufStoreValue2.m_storeValue1;
			break;
		case 2:
			num = actorBufStoreValue2.m_storeValue2;
			break;
		case 3:
			num = actorBufStoreValue2.m_storeValue3;
			break;
		case 4:
			num = actorBufStoreValue2.m_storeValue4;
			break;
		case 5:
			num = (int)actorBufStoreValue2.m_storeValue5;
			break;
		}
		return (int)(long)(new Fix64(num) * (new Fix64(_0024Jp()) / Formula.Fix64_10000));
	}

	protected override int _0024LhC()
	{
		return 0;
	}

	protected override bool _0024MhC()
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
