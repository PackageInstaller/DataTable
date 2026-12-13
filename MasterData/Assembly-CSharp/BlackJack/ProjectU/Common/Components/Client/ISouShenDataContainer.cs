using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ISouShenDataContainer : ISouShenDataContainerBase
{
	void _0024efD(int _1);

	void _0024EfD(SouShenCardGroupInfo _1);

	bool _0024ffD(int _1, out SouShenExploreClientData _1);

	void _0024FfD(SouShenCardPoolInfo _1);
}
