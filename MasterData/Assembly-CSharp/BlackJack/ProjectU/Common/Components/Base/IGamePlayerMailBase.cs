using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMailBase
{
	bool _0024nRD(Mail _1, out int _1);

	List<Mail> _0024NRD();

	Mail _0024oRD(ulong _1);

	bool _0024ORD(ulong _1, out int _1);

	bool _0024pRD(ulong _1, out int _1, bool _1 = true);

	void _0024PRD(ulong _1);

	bool _0024qRD(out int _1);
}
