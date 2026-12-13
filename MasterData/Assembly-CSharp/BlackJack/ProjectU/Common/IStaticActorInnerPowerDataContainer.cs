using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPowerDataContainer : ICommonActorInnerPowerDataContainer
{
	int _0024Zid(InnerPowerBranch _1);

	ConfigDataInnerPowerUnitInfo _0024aId(InnerPowerBranch _1);

	void _0024AId(InnerPowerBranch _1, int _1);

	int _0024bId();

	void _0024BId(int _1);

	CharacterInnerForceInfo _0024cId();

	bool _0024CId(int _1);

	void _0024dId(PropertiesId _1, int _1);

	void _0024DId(InnerForceRefinedInfo _1);

	void _0024eId(int _1);

	void _0024EId(int _1, bool _1);

	void _0024fId(int _1, int _1);

	void _0024FId(int _1, bool _1);

	void _0024gId(int _1, bool _1);
}
