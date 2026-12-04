using IQIGame.Onigao.Framework;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class BattleVolumeBehaviour : PlayableBehaviour
{
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Singleton<BattleManager>.Instance.ctrl?.sceneCtrl.SwitchGlobalVolumeVisible(visible: false);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		Singleton<BattleManager>.Instance.ctrl?.sceneCtrl.SwitchGlobalVolumeVisible(visible: true);
	}
}
