using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPowerDataContainer : ICommonActorInnerPowerDataContainer
{
	int _0024Cnd(InnerPowerBranch _1);

	ConfigDataInnerPowerUnitInfo _0024dnd(InnerPowerBranch _1);

	void _0024Dnd(InnerPowerBranch _1, int _1);

	int _0024end();

	void _0024End(int _1);

	CharacterInnerForceInfo _0024fnd();

	bool _0024Fnd(int _1);

	void _0024gnd(PropertiesId _1, int _1);

	void _0024Gnd(InnerForceRefinedInfo _1);

	void _0024hnd(int _1);

	void _0024Hnd(int _1, bool _1);

	void _0024ind(int _1, int _1);

	void _0024Ind(int _1, bool _1);

	void _0024jnd(int _1, bool _1);
}
