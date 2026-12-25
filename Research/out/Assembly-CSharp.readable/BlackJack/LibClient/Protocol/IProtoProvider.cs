using System;

namespace BlackJack.LibClient.Protocol;

public interface IProtoProvider
{
	Type GetTypeById(int p1);

	int GetIdByType(Type p1);
}
