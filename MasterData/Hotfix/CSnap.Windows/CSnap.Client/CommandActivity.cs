using Model;

namespace CSnap.Client;

public class CommandActivity : CommandBase
{
	private int _actId;

	public CommandActivity Init(int actId)
	{
		_actId = actId;
		return this;
	}

	public override void OnStart()
	{
		PlayerPrefsManager.SetInt("TaskGroupNewLook1", 1);
		ModelFacade4Lobby.GetModel<ModelActivity>()?.CheckNavigateUI(_actId);
		DoFinish();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandActivity;
	}
}
