using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompAction : IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	void _0024ArC();

	void _0024ErC(int _1);

	void _0024frC();

	void _0024BrC();

	void _0024DrC(bool _1);

	void _0024yQC(int _1);

	void _0024YQC(int _1);

	void _0024ZQC(bool _1);

	void _0024arC();

	void _0024UQC(bool _1 = false, BattleActorBase _1 = null);

	void _0024vQC(bool _1 = false, BattleActorBase _1 = null);

	void _0024VQC(int _1, bool _1 = false);

	void _0024XQC(int _1, IEnumerable<int> _1);

	void _0024WQC(int _1, IEnumerable<int> _1, ActorBufBase _1);

	void _0024xQC(int _1);

	void _0024wQC(int _1);

	void _0024brC();

	void _0024erC(string _1 = "");

	void _0024drC();

	void _0024zQC(int _1);

	void _0024crC();

	void _0024CrC();
}
