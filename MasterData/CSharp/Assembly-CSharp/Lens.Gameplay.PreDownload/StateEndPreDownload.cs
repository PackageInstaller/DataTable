using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework.Core;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.PreDownload;

public class StateEndPreDownload : StatePreDownloadBase
{
	private StatePreDownloadMachine m_preDownloadMachine;

	public override void OnCreate(StatePreDownloadMachine preDownloadMachine)
	{
		m_preDownloadMachine = preDownloadMachine;
	}

	public override void OnEnter()
	{
		PreDownloadManager instance = Singleton<PreDownloadManager>.Instance;
		if (instance.m_stateMachine == m_preDownloadMachine)
		{
			instance.OnExitState();
			Singleton<ResCheckManager>.Instance.SetOpenUiName(string.Empty);
			if (UIManager.IsPageShowed("pagePreDownload"))
			{
				UIManager.Close<PagePreDownload>();
			}
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnExit()
	{
	}
}
