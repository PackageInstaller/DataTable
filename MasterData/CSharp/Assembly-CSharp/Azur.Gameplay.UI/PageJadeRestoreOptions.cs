using System;

namespace Azur.Gameplay.UI;

public class PageJadeRestoreOptions : UIOptions
{
	public Action<IJadeRestoreScreenPosCheck> onLoaded;

	public Action<EJadeRestorePageState> onRotateState;

	public Action onQuit;
}
