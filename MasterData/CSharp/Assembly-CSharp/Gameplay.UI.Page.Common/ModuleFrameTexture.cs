using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Gameplay.UI.Page.Common;

public class ModuleFrameTexture : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleFrameTexture";
	}

	public void SetFrameId(int id)
	{
		scriptObject.DoAction("setFrameId", id);
	}

	public void SetImage(string path, int col = 1, int row = 1, int count = 0, int fps = 8)
	{
		if (count == 0)
		{
			count = col * row;
		}
		scriptObject.DoAction("setImage", path, col, row, count, fps);
	}

	public void Play()
	{
		scriptObject.DoAction("play");
	}

	public void Stop()
	{
		scriptObject.DoAction("stop");
	}
}
