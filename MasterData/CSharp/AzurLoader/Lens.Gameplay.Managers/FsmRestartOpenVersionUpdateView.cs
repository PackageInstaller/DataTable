using Azur.VersionCheck;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Managers;

public class FsmRestartOpenVersionUpdateView : FsmOpenVersionUpdateView
{
	public override void OnEnter()
	{
		OpenVersionUpdatePage();
	}

	protected override void ProxyToAgain()
	{
		_machine.ChangeState<FsmRestartOpenVersionUpdateView>();
	}

	protected override void ProxyToNext()
	{
		if (_hdl != null)
		{
			_hdl.Result.GetComponent<VersionUpdateUI>().OnSdkLoginOk();
		}
		_machine.ChangeState<FsmRestartUpdatePackageManifest>();
	}

	protected override void NeedPlayLoginMovie()
	{
		if (InfoManager.IsNeedPlayMovie)
		{
			LoginMovieHelper.PlayLoginMovie();
			if (InfoManager.DownloadType == EInGameUpdateType.InGamePrologueUpdate)
			{
				LoginMovieHelper.SetMovieLayer(15);
			}
		}
	}
}
