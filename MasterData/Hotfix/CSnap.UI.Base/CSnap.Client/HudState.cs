using System;

namespace CSnap.Client;

[Flags]
public enum HudState
{
	ShowMiniMap = 1,
	PlayerDead = 2,
	GameResultHideUI = 4,
	PlotHideUI = 8,
	TimelineHideUI = 0x10,
	FullScreenHideUI = 0x20,
	Observing = 0x40,
	ShowBag = 0x80,
	ScanHideUI = 0x100,
	InteractHideUI = 0x200,
	Count = PlayerDead | PlotHideUI
}
