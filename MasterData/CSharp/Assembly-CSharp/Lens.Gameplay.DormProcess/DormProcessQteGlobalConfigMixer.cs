using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteGlobalConfigMixer : PlayableBehaviour
{
	public DormProcessQteControl control;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			if ((object)control == null)
			{
				control = playerData as DormProcessQteControl;
			}
			if (!control.isStart)
			{
				DormProcessQteBehaviour behaviour = ((ScriptPlayable<DormProcessQteBehaviour>)playable.GetInput(0)).GetBehaviour();
				control.StartQte(behaviour.config);
			}
		}
	}
}
