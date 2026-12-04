using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class GameBattleAudioComponent : BaseComponent
{
	public VersionList<SceneAudioData> BattleSceneAudioDatas = new VersionList<SceneAudioData>();

	public string bgmName;

	public string ambName;

	public override void OnReset()
	{
		BattleSceneAudioDatas.Clear();
	}

	public void SetBattleSceneAudioData(string targetEventName, string currentPlayName, string playAudioName, string stopAudioName)
	{
		SceneAudioData sceneAudioData = new SceneAudioData(targetEventName, currentPlayName, playAudioName, stopAudioName);
		for (int i = 0; i < BattleSceneAudioDatas.Count; i++)
		{
			if (BattleSceneAudioDatas.get_Item(i).EventName == targetEventName)
			{
				BattleSceneAudioDatas.set_Item(i, sceneAudioData);
				return;
			}
		}
		BattleSceneAudioDatas.Add(sceneAudioData);
	}

	public void SetBGMName(string _bgmName)
	{
		bgmName = _bgmName;
	}

	public void SetAMBName(string _ambName)
	{
		ambName = _ambName;
	}
}
