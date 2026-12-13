using System;

namespace BlackJack.LibClient.Protocol;

public interface IProtoProvider
{
	Type GetTypeById(int _1);

	int GetIdByType(Type _1);
}
