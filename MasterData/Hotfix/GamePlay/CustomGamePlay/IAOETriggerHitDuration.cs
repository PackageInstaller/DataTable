using CSnap.Core;

namespace CustomGamePlay;

public interface IAOETriggerHitDuration
{
	bool isInited { get; set; }

	bool isWillRemove { get; set; }

	void OnInit(AOEFromParams @params, World world);

	void OnCreate();

	void OnPlay();

	void OnStop();
}
