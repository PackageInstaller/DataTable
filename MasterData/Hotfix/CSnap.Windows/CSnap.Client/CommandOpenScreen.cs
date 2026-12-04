using CSnap.Core;
using CSnap.UIFramework;
using Cysharp.Threading.Tasks;

namespace CSnap.Client;

public class CommandOpenScreen : CommandBase
{
	private string _screenId;

	private string _parentId;

	private IParameterData _data;

	public CommandOpenScreen Init(string screenId, string parentId, IParameterData data)
	{
		_screenId = screenId;
		_parentId = parentId;
		_data = data;
		return this;
	}

	public override void OnStart()
	{
		RunAsync().Forget();
	}

	private async UniTask RunAsync()
	{
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen(_screenId, _data, _parentId);
		await UniTask.WaitUntil(() => MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(_screenId));
		DoFinish();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandOpenScreen;
	}
}
