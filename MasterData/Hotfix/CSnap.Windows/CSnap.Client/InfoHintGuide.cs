using CSnap.UIFramework;

namespace CSnap.Client;

public class InfoHintGuide : IParameterData
{
	public int infoHintId;

	public InfoHintGuide Init(int id)
	{
		infoHintId = id;
		return this;
	}
}
