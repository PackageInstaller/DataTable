using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CommonInfoTipParams : UIOptions
{
	public string Title { get; set; }

	public string Content { get; set; }

	public Action CloseCallback { get; set; }

	public override void OnReset()
	{
		Title = null;
		Content = null;
		CloseCallback = null;
	}
}
