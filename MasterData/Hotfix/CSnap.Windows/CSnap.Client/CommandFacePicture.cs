using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandFacePicture : CommandBase
{
	private FacePictureInfo _data;

	public CommandFacePicture Init(FacePictureInfo data)
	{
		_data = data;
		return this;
	}

	public override void OnStart()
	{
		ModelFacePicture model = ModelFacade4Lobby.GetModel<ModelFacePicture>();
		if (model == null || !model.CheckPopShow(_data))
		{
			DoFinish();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PopFacePicturePanelController", new FacePictureUIParamData(_data));
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("PopFacePicturePanelController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionFinished, new Action<IUIScreenController>(CloseFacePicturePanel));
		}
	}

	private void CloseFacePicturePanel(IUIScreenController screen)
	{
		DoFinish();
		screen.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionFinished, new Action<IUIScreenController>(CloseFacePicturePanel));
	}

	public override void OnRecycle()
	{
		base.OnRecycle();
		_data = null;
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandFacePicture;
	}
}
