using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompFaBao : ICommonActorComp, ICommonActorFaBao, ICommonActorFaBaoBasic, ICommonActorFaBaoForge, ICommonActorFaBaoSoul
{
	ConfigDataFaBaoInfo _0024LOC();

	void _0024mOC();

	void _0024MOC(int p1);

	void _0024nOC(int p1);

	void _0024NOC(int p1);

	void _0024oOC(int p1, int p2);

	void _0024OOC(int p1, int p2, int p3);

	void _0024pOC(int p1, int p2, int p3);

	void _0024POC();
}
