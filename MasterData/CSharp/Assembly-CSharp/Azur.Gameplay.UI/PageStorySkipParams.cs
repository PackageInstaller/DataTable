using System;

namespace Azur.Gameplay.UI;

public class PageStorySkipParams : UIOptions
{
	public int id;

	public Action openCb;

	public Action cancelCb;

	public override void OnReset()
	{
		id = 0;
		openCb = null;
		cancelCb = null;
	}
}
