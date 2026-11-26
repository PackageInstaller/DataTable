namespace Lens.Gameplay.PreDownload;

public class StateDonePreDownload : StatePreDownloadBase
{
	private StatePreDownloadMachine m_preDownloadMachine;

	public override void OnCreate(StatePreDownloadMachine preDownloadMachine)
	{
		m_preDownloadMachine = preDownloadMachine;
	}

	public override void OnEnter()
	{
	}

	public override void OnUpdate()
	{
	}

	public override void OnExit()
	{
	}
}
