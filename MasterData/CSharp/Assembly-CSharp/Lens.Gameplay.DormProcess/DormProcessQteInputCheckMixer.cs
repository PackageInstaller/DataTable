using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteInputCheckMixer : PlayableBehaviour
{
	public DormProcessQteControl control { get; private set; }

	public int lastInputIndex { get; private set; } = -1;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			if ((object)control == null)
			{
				DormProcessQteControl dormProcessQteControl = (control = playerData as DormProcessQteControl);
			}
			if (control.isStart && control.isInit && DormProcessRuntimeHelper.TryGetNoMixInputBehaviour<DormProcessQteInputCheckBehaviour>(playable, out var behaviour))
			{
				control.OnQteInputCheckMixerProcessFrame(behaviour, playable.GetTime());
			}
		}
	}
}
