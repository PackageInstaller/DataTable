using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerChasmBase
{
	bool _0024WOD(int p1, int p2, out int p3);

	void _0024xOD(int p1, int p2);

	bool _0024XOD(int p1, int p2, out int p3, out int p4);

	void _0024yOD(int p1, int p2);

	IEnumerable<int> _0024Zvd();

	void _0024aVd(int p1, int p2, bool p3, DateTime p4);

	void _0024AVd(ProChasmInfo p1);

	void _0024YOD(int p1);

	void _0024zOD();

	bool _0024bVd();
}
