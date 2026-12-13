using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerChasmBase
{
	bool _0024EID(int _1, int _1, out int _1);

	void _0024fID(int _1, int _1);

	bool _0024FID(int _1, int _1, out int _1, out int _1);

	void _0024gID(int _1, int _1);

	IEnumerable<int> _0024TPd();

	void _0024uPd(int _1, int _1, bool _1, DateTime _1);

	void _0024UPd(ProChasmInfo _1);

	void _0024GID(int _1);

	void _0024hID();

	bool _0024vPd();
}
