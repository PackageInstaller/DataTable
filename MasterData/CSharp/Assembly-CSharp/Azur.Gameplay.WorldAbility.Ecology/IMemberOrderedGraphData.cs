using System.Collections.Generic;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IMemberOrderedGraphData : IEcologyGraphData, IEcologyData
{
	IReadOnlyList<int> GetOrderedMemberIndices();

	void SetOrderedMemberIndices(List<int> memberOrder);
}
