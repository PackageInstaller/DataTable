using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPowerDataContainer : ICommonActorInnerPowerDataContainer
{
	int _0024Eod(InnerPowerBranch p1);

	ConfigDataInnerPowerUnitInfo _0024fod(InnerPowerBranch p1);

	void _0024Fod(InnerPowerBranch p1, int p2);

	int _0024god();

	void _0024God(int p1);

	CharacterInnerForceInfo _0024hod();

	bool _0024Hod(int p1);

	void _0024iod(PropertiesId p1, int p2);

	void _0024Iod(InnerForceRefinedInfo p1);

	void _0024jod(int p1);

	void _0024Jod(int p1, bool p2);

	void _0024kod(int p1, int p2);

	void _0024Kod(int p1, bool p2);

	void _0024lod(int p1, bool p2);
}
