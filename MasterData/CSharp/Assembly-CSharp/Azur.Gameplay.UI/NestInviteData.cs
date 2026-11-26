using System;

namespace Azur.Gameplay.UI;

public class NestInviteData : UIOptions
{
	public string Icon;

	public ulong PlayerId;

	public string Name;

	public string Desc;

	public Action OnCancel;

	public Action OnAccept;

	public int Time = 30;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
	}
}
