using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class WildBuffBuildData : IStoreData<WorldBuffBuild>
{
	public int Guid { get; private set; }

	public int BuildId { get; private set; }

	public void Populate(WorldBuffBuild sData)
	{
		Guid = (int)sData.guid;
		BuildId = (int)sData.buildId;
	}
}
