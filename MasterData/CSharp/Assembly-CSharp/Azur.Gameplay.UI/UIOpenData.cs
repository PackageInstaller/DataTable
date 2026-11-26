using System;

namespace Azur.Gameplay.UI;

public struct UIOpenData
{
	public PageConfig config;

	public UIOptions options;

	public Action<bool> callback;
}
