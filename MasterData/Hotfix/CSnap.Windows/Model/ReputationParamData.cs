using CSnap.UIFramework;
using ProtoObject;

namespace Model;

public class ReputationParamData : IParameterData
{
	public ReputationBase data;

	public ReputationParamData(ReputationBase reputation)
	{
		data = reputation;
	}
}
