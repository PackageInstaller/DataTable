using CSnap.UIFramework;

namespace CSnap.Client;

public class SelectAiParam : IParameterData
{
	public int posId;

	public int aiId;

	public SelectAiParam(int pos, int aiId)
	{
		posId = pos;
		this.aiId = aiId;
	}
}
