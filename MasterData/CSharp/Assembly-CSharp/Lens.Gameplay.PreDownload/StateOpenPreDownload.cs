using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.PreDownload;

public class StateOpenPreDownload : StatePreDownloadBase
{
	private StatePreDownloadMachine m_preDownloadMachine;

	public override void OnCreate(StatePreDownloadMachine preDownloadMachine)
	{
		m_preDownloadMachine = preDownloadMachine;
	}

	public override void OnEnter()
	{
		UIManager.Open<PagePreDownload>();
		m_preDownloadMachine.ChangeState(EStateType.PreDownloadStart);
	}

	public override void OnUpdate()
	{
	}

	public override void OnExit()
	{
	}
}
