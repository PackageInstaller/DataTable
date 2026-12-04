namespace CSnap.Client;

public interface IHudStateMonitor
{
	void HudStateChangeCallBack(HudState hudChangeMask);
}
