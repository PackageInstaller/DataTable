using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public abstract class ActivityWindowBase : AWindowController
{
	protected ModelActivity _modelActivity;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		Signals.Get<UpdateUIActivityIdSignal>().AddListener(__RefreshId);
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_modelActivity.Req_LookActivityRedPoint(activityParamData.actId);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateUIActivityIdSignal>().RemoveListener(__RefreshId);
	}

	protected abstract void __RefreshId(int id, int param);
}
