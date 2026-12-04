using CustomGamePlay;

namespace CSnap.Client;

public interface IKillAction
{
	void OnKilled(BattleKillNotifyKeyMsg msg);
}
