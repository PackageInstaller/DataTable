using CSnap.Core;
using Cysharp.Threading.Tasks;
using Model;

namespace CSnap.Client;

public class CommandFaceFirstRecharge : CommandBase
{
	private ActivityParamData _data;

	private bool _isJump;

	public CommandFaceFirstRecharge Init(ActivityParamData data)
	{
		_data = data;
		return this;
	}

	public void SetAsJump()
	{
		_isJump = true;
	}

	public override void OnStart()
	{
		if (_data == null || _data.actId == 0)
		{
			DoFinish();
			return;
		}
		_isJump = false;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FirstRechargePanelController", _data);
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("FirstRechargePanelController", out var ctl))
		{
			(ctl as FirstRechargePanelController).SetCommand(this);
		}
		WaitForUIClosed().Forget();
	}

	private async UniTask WaitForUIClosed()
	{
		await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("FirstRechargePanelController"));
		await UniTask.NextFrame();
		if (!_isJump)
		{
			DoFinish();
		}
		else
		{
			_commandStatus = CommandStatus.Ready;
		}
	}

	public override void OnRecycle()
	{
		base.OnRecycle();
		_data = null;
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandFaceFirstRecharge;
	}
}
