using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class AudioControlManager : MonoSingleton<AudioControlManager>
{
	private IAudioService _audioService;

	private World mWorld;

	protected override void Dispose()
	{
		_audioService = null;
	}

	public void InitByWorld(World world)
	{
		mWorld = world;
		_audioService = mWorld.GetService<IAudioService>(EServiceType.AudioService);
		_audioService.InitAudioCfg(mWorld);
		GameBattleAudioComponent singletonComponent = world.GetSingletonComponent<GameBattleAudioComponent>();
		foreach (SceneAudioData battleSceneAudioData in singletonComponent.BattleSceneAudioDatas)
		{
			_audioService.PostEventByData(battleSceneAudioData.EventName, battleSceneAudioData.CurrentStateName, battleSceneAudioData.PlayAudioName, battleSceneAudioData.StopAudioName, force: false);
		}
		BgmManager.Instance.PlayBGM(singletonComponent.bgmName, clearStack: true);
		BgmManager.Instance.PlayAmb(singletonComponent.ambName);
	}

	public void SetSceneAudioNewStates(string eventName, string currentPlayName, string playAudioName, string stopAudioName, bool force)
	{
		if (eventName != null)
		{
			_audioService.PostEventByData(eventName, currentPlayName, playAudioName, stopAudioName, force);
		}
	}

	public void SetSceneBGMNewStates(string bgmName)
	{
		BgmManager.Instance.PlayBGM(bgmName, clearStack: true);
	}

	public void SetSceneAMBNewStates(string ambName)
	{
		BgmManager.Instance.PlayAmb(ambName);
	}
}
