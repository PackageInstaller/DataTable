using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorEntityEnv
{
	ICustomizedProviderForEquipSeparator _0024KRD(GameFunctionType _1);

	int _0024lRD();

	IStaticActor _0024LRD(int _1);

	IEnumerable<IStaticActor> _0024mRD();

	IFaBaoActor _0024MRD(int _1);

	T _0024nRD<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024NRD<T>(ItemType _1, int _1) where T : BagItem;

	SoulPlanInfo _0024oRD(int _1);

	JewelryPlanInfo _0024ORD(int _1, int _1);

	void _0024pRD(GameEventIdDefine _1, EquipSeparatorType _1, int _1, int _1);
}
