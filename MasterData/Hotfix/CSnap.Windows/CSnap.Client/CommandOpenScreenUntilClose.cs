using System;
using CSnap.Core;
using CSnap.UIFramework;
using Cysharp.Threading.Tasks;

namespace CSnap.Client;

public class CommandOpenScreenUntilClose : CommandBase
{
	private string _screenId;

	private string _parentId;

	private IParameterData _data;

	private bool _finishOnOutTransitionBegin;

	public CommandOpenScreenUntilClose Init(string screenId, string parentId, IParameterData data, bool finishOnOutTransitionBegin = false)
	{
		_screenId = screenId;
		_parentId = parentId;
		_data = data;
		_finishOnOutTransitionBegin = finishOnOutTransitionBegin;
		return this;
	}

	public override void OnStart()
	{
		RunAsync().Forget();
	}

	private async UniTask RunAsync()
	{
		await UniTask.NextFrame();
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen(_screenId, _data, _parentId);
		await UniTask.WaitUntil(() => MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(_screenId));
		if (_finishOnOutTransitionBegin && MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen(_screenId, out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
			return;
		}
		await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(_screenId));
		DoFinish();
	}

	public override void OnRecycle()
	{
		base.OnRecycle();
		_screenId = null;
		_parentId = null;
		_data = null;
	}

	private void OnOutTransitionBegin(IUIScreenController screen)
	{
		if (_finishOnOutTransitionBegin)
		{
			DoFinish();
		}
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandOpenScreenUntilClose;
	}
}
