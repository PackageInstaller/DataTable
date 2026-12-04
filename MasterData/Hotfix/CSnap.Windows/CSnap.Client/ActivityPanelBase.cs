using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public abstract class ActivityPanelBase : APanelController
{
	protected ModelActivity _modelActivity;

	protected int _actId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		Signals.Get<UpdateUIActivityIdSignal>().AddListener(RefreshId);
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_modelActivity.Req_LookActivityRedPoint(activityParamData.actId);
			_actId = activityParamData.actId;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateUIActivityIdSignal>().RemoveListener(RefreshId);
	}

	private void RefreshId(int id, int param)
	{
		_modelActivity.Req_LookActivityRedPoint(id);
		__RefreshId(id);
	}

	protected abstract void __RefreshId(int id);
}
