using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public abstract class PlayingMangerData : IClass
{
	public enum EPlayingManagerStage
	{
		ENone,
		ESyncData,
		EStart,
		ERunning,
		ESwitch,
		EReset,
		EPause,
		EEnd,
		EQuit,
		EWin,
		ELose
	}

	private EPlayingManagerStage m_Stage;

	protected Dictionary<int, PlayingData> m_PlayingDataDict;

	public EPlayingManagerStage GetStage => m_Stage;

	public PlayingData GetCurrentPlayingData => OnGetCurrentPlayingData();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SwitchStage(EPlayingManagerStage stage)
	{
		m_Stage = stage;
	}

	public abstract void ConvertServerData(object data);

	protected abstract PlayingData OnGetCurrentPlayingData();

	public void OnReset()
	{
		if (m_PlayingDataDict != null)
		{
			foreach (KeyValuePair<int, PlayingData> item in m_PlayingDataDict)
			{
				ClassManager.Free(item.Value);
			}
			m_PlayingDataDict.Clear();
			AzurCollectionPool<Dictionary<int, PlayingData>, KeyValuePair<int, PlayingData>>.Release(m_PlayingDataDict);
			m_PlayingDataDict = null;
		}
		m_Stage = EPlayingManagerStage.ENone;
		OnDispose();
	}

	protected abstract void OnDispose();
}
