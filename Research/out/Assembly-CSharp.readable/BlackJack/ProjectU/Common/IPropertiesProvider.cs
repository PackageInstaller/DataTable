using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IPropertiesProvider
{
	bool _0024CoC(int p1);

	bool _0024doC(PropertiesId p1);

	int _0024DoC();

	bool _0024eoC(PropertiesId p1, out Fix64 p2);

	bool _0024EoC(PropertiesId p1, out Fix64 p2);

	bool _0024foC(PropertiesId p1, out Fix64 p2);

	bool _0024FoC(PropertiesId p1, out Fix64 p2);

	bool _0024goC(PropertiesId p1, out Fix64 p2);

	void _0024GoC(Action<int> p1);

	void _0024hoC(Action<int> p1);
}
