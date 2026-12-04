using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientAdditiveMovementSystem : AdditiveMovementSystem
{
	public ClientAdditiveMovementSystem()
	{
		m_Matcher = Matcher.AnyOfTags(5);
	}
}
