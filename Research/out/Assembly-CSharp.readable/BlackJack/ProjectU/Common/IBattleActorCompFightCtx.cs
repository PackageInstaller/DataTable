using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompFightCtx : IBattleActorComp, ICommonActorComp, IBattleActorFightCtx
{
	bool IsHpMaxRefreshPaused { get; set; }

	int _0024AqC();

	void _0024bqC(int p1);

	void _0024BqC(Fix64 p1);

	void _0024cqC();
}
