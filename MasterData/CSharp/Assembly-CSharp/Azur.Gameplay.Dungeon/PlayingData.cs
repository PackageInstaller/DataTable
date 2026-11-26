using Azur.Gameplay.Table;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public abstract class PlayingData : IClass
{
	public enum EPlayingStage
	{
		ENone,
		ESyncData,
		EStart,
		ERunning,
		EAllDie,
		EEnd
	}

	public int dungeonId;

	public int teamMemberCount;

	private TDDungeonScene m_DungeonScene;

	private EPlayingStage m_Stage;

	public EPlayingStage GetStage => m_Stage;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected void SetDungeonScene(int dungeonSceneId)
	{
		m_DungeonScene = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(dungeonSceneId);
	}

	public TDDungeonScene GetDungeonScene()
	{
		return m_DungeonScene;
	}

	public void SwitchStage(EPlayingStage stage)
	{
		m_Stage = stage;
	}

	public abstract void ConvertServerData(object data);

	public abstract bool CheckCurrentData();

	public void OnReset()
	{
		dungeonId = 0;
		teamMemberCount = 0;
		m_Stage = EPlayingStage.ENone;
		OnDispose();
	}

	protected abstract void OnDispose();
}
