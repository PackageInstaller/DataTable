using System;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class FlashScreenModel : IDataModel
{
	public bool NeedDownload { get; set; }

	public bool CanFixed { get; set; }

	public float Size { get; set; }

	public Action Confirm { get; set; }

	public Action Cancel { get; set; }

	public void Reset()
	{
		NeedDownload = false;
		CanFixed = true;
		Size = 0f;
		Confirm = null;
		Cancel = null;
	}

	public void Dispose()
	{
		NeedDownload = false;
		CanFixed = true;
		Size = 0f;
		Confirm = null;
		Cancel = null;
	}
}
