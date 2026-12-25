using System;
using BlackJack.ConfigData;

public interface IFestivalSubEntryParam : IEquatable<IFestivalSubEntryParam>
{
	GameFunctionType FuncType { get; }

	OperationalActivityType ActivityType { get; }

	int Version { get; }
}
