#define LOG_PUBLISH
using CSnap.Core;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class CommandController : MonoSingleton<CommandController>
{
	private ModelCommand _modelCommand;

	public void Refresh()
	{
		CSnapLogInstance.Publish("[Command] CommandController Refresh");
		_modelCommand = ModelFacade4All.GetModel<ModelCommand>();
		_modelCommand?.ResetAvailability();
	}

	protected override void Init()
	{
	}

	protected override void Dispose()
	{
	}

	private void Update()
	{
		_modelCommand?.Update(Time.deltaTime);
	}
}
