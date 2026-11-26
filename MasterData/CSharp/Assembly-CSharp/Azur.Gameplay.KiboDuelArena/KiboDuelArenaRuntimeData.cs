using Protocal.Cs;

namespace Azur.Gameplay.KiboDuelArena;

public class KiboDuelArenaRuntimeData
{
	public int mapId;

	public int currentLevel;

	public EKiboDuelStageType currentStage;

	public KiboDuelArenaSummonAreaCtrl summonAreaCtrl = new KiboDuelArenaSummonAreaCtrl();

	public KiboDuelArenaStingerStage storyStageType;

	public void Clear()
	{
	}

	public void PopulateAllInfo()
	{
	}
}
