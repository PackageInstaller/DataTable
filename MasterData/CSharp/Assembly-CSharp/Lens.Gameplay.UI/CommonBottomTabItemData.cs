using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CommonBottomTabItemData : IClass
{
	public int tabId;

	public string title;

	public string icon;

	public string reddot;

	public string luaReddot;

	public Vector2? pos_redotOn;

	public Vector2? pos_redotOff;

	public bool activeTrace;

	public object userData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		tabId = 0;
		title = string.Empty;
		icon = string.Empty;
		reddot = string.Empty;
		activeTrace = false;
		userData = null;
	}
}
