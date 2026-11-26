using Lens.Gameplay.KiboDuel;

namespace Lens.Gameplay.UI.PetDuel;

public class PetDuelResultNotifyData
{
	public bool isWin;

	public KiboKillEntityInfo player;

	public KiboKillEntityInfo enemy;

	public bool isShutDown;

	public int continuousKillCount;

	public int killCount;

	public float killTime;

	public KiboDuelMultiNotifyEnum multiNotifyState;
}
