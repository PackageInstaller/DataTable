using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class ClientCommonRoundPrepareSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem
{
	private bool _isWaitOpenTimeLine;

	public void EnterState()
	{
		int modeId = LevelUtils.GetModeId(MonoSingleton<UIViewManager>.Instance.GetWorld());
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeId);
		if (modeSceneConfig != null && MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>().CurrentRound <= 1 && modeSceneConfig.OpenVoice > 0)
		{
			Signals.Get<InGameAudioSignal>().Dispatch(modeSceneConfig.OpenVoice);
		}
	}
}
