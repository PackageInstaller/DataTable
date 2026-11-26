using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CommonTimeParser : IServerParser
{
	public void OnSocket_5200(int errorCode, CommonTimeConf sync)
	{
		AzurWorld.CommonTimeManager.UpdateTime(sync);
	}

	public void Dispose()
	{
	}
}
