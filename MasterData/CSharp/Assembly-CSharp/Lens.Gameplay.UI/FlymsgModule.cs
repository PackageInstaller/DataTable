using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public abstract class FlymsgModule : UIModuleAsyncImageBase
{
	protected int uuid;

	private float time;

	private Action<string> CloseModule;

	protected string name;

	public int FlymsgUuid => uuid;

	protected abstract void SetData(object data);

	protected void CloseFlymsg()
	{
		CloseModule?.Invoke(name);
		AzurWorld.FlymsgManager.CloseFlymsg(uuid);
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ApplyFlymsgOptions();
	}

	private void ApplyFlymsgOptions()
	{
		time = Time.time;
		if (options is FlymsgOptions flymsgOptions)
		{
			uuid = flymsgOptions.uuid;
			name = flymsgOptions.name;
			CloseModule = flymsgOptions.closeModule;
			SetData(flymsgOptions.data);
		}
	}

	public virtual bool ShouldEnqueueOnPause()
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var uiView))
		{
			if (uiView.replay == 1)
			{
				return true;
			}
			if (Time.time - time < 1f)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool OnPause()
	{
		if (ShouldEnqueueOnPause())
		{
			AzurWorld.FlymsgManager.ReturnToQueue(uuid, name, (options as FlymsgOptions)?.data);
			return true;
		}
		return false;
	}

	public virtual void Replay()
	{
	}
}
