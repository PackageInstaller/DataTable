using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSingleQteMixer : PlayableBehaviour
{
	public DormProcessQteControl control;

	public int lastInputIndex = -1;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if ((object)control == null)
		{
			control = playerData as DormProcessQteControl;
		}
		if (!control.isStart || !control.isInit)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < playable.GetInputCount(); i++)
		{
			if (!Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				num = i;
			}
		}
		if (lastInputIndex == -1 && num >= 0)
		{
			DormProcessQteUIBehaviour behaviour = ((ScriptPlayable<DormProcessQteUIBehaviour>)playable.GetInput(num)).GetBehaviour();
			control.OnSingleQteMixerStartInput(behaviour.singleQteConfig);
		}
		else if (lastInputIndex == num && num >= 0)
		{
			ScriptPlayable<DormProcessQteUIBehaviour> playable2 = (ScriptPlayable<DormProcessQteUIBehaviour>)playable.GetInput(num);
			double num2 = playable.GetTime() - playable2.GetBehaviour().startTime;
			double duration = playable2.GetDuration();
			float normalizedTime = (float)(num2 / duration);
			control.OnSingleQteMixerFrameInput(normalizedTime);
		}
		else if (lastInputIndex >= 0 && num == -1)
		{
			control.OnSingleQteMixerEndInput();
		}
		lastInputIndex = num;
	}
}
