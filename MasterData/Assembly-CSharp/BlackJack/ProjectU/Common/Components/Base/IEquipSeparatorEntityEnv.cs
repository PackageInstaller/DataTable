using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorEntityEnv
{
	ICustomizedProviderForEquipSeparator _0024UmD(GameFunctionType _1);

	int _0024vmD();

	IStaticActor _0024VmD(int _1);

	IEnumerable<IStaticActor> _0024wmD();

	IFaBaoActor _0024WmD(int _1);

	T _0024xmD<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024XmD<T>(ItemType _1, int _1) where T : BagItem;

	SoulPlanInfo _0024ymD(int _1);

	JewelryPlanInfo _0024YmD(int _1, int _1);

	void _0024zmD(GameEventIdDefine _1, EquipSeparatorType _1, int _1, int _1);
}
