using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IPropertiesProvider
{
	bool _0024HIC(int _1);

	bool _0024iIC(PropertiesId _1);

	int _0024IIC();

	bool _0024jIC(PropertiesId _1, out Fix64 _1);

	bool _0024JIC(PropertiesId _1, out Fix64 _1);

	bool _0024kIC(PropertiesId _1, out Fix64 _1);

	bool _0024KIC(PropertiesId _1, out Fix64 _1);

	bool _0024lIC(PropertiesId _1, out Fix64 _1);

	void _0024LIC(Action<int> _1);

	void _0024mIC(Action<int> _1);
}
