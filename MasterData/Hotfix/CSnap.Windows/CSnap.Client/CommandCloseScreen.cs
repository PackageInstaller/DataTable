using CSnap.Core;
using Cysharp.Threading.Tasks;

namespace CSnap.Client;

public class CommandCloseScreen : CommandBase
{
	private string _screenId;

	public CommandCloseScreen Init(string screenId)
	{
		_screenId = screenId;
		return this;
	}

	public override void OnStart()
	{
		RunAsync().Forget();
	}

	private async UniTask RunAsync()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen(_screenId);
		if (_screenId == "RoomWindowController")
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoomListWindowController");
		}
		await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(_screenId));
		DoFinish();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandCloseScreen;
	}
}
