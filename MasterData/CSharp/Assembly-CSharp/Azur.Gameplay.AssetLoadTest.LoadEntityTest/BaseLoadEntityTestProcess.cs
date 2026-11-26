using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class BaseLoadEntityTestProcess : BaseProcess
{
	protected string m_ProcessInfo;

	public void SetProcessInfo(string processInfo)
	{
		m_ProcessInfo = processInfo;
	}
}
