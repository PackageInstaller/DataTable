using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class AbyssParser : IServerParser
{
	private AbbysStore mStore => StoreManager.GetStore<AbbysStore>();

	public void OnLevelInfoUpdate(int errorCode, SCAbyssLevelInfoUpdate msgData)
	{
		mStore.OnLevelInfoUpdate(errorCode, msgData);
	}

	public void OnRotateInfoUpdate(int errorCode, SCAbyssGlobalView msgData)
	{
		mStore.OnRotateInfoUpdate(errorCode, msgData);
	}

	public void OnAbyssDungeonEnd(int errorCode, SCAbyssDungeonEndSync msgData)
	{
		mStore.OnAbyssDungeonEnd(errorCode, msgData);
	}

	public void OnAbyssData(int errorCode, SCAbyssData msgData)
	{
		mStore.OnAbyssData(errorCode, msgData);
	}

	public void Dispose()
	{
	}
}
