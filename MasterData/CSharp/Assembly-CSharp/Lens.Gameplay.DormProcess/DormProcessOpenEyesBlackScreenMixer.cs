using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessOpenEyesBlackScreenMixer : PlayableBehaviour
{
	public GameObject bindGo;

	public AnimationClip openEyesAnim;

	public AnimationClip closeEyesAnim;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if ((object)bindGo == null)
		{
			bindGo = playerData as GameObject;
		}
		if (bindGo == null)
		{
			MJLog.LogError("DormProcessOpenEyesBlackScreenMixer 睁眼闭眼特效go绑定丢失", ELogModule.Home);
			return;
		}
		if (openEyesAnim == null)
		{
			MJLog.LogError("DormProcessOpenEyesBlackScreenMixer openEyes动画丢失", ELogModule.Home);
			return;
		}
		if (closeEyesAnim == null)
		{
			MJLog.LogError("DormProcessOpenEyesBlackScreenMixer closeEyes动画丢失", ELogModule.Home);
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
		if (num == -1)
		{
			bindGo.ActiveTrans(isActive: false);
			return;
		}
		bindGo.ActiveTrans(isActive: true);
		ScriptPlayable<DormProcessOpenEyesBlackScreenBehaviour> playable2 = (ScriptPlayable<DormProcessOpenEyesBlackScreenBehaviour>)playable.GetInput(num);
		double time = playable2.GetTime();
		double duration = playable2.GetDuration();
		float num2 = ((duration > 0.0) ? Mathf.Clamp01((float)(time / duration)) : 0f);
		if (playable2.GetBehaviour().isOpenEyes)
		{
			float time2 = num2 * openEyesAnim.length;
			openEyesAnim.SampleAnimation(bindGo.transform.GetChild(0).gameObject, time2);
		}
		else
		{
			float time3 = num2 * closeEyesAnim.length;
			closeEyesAnim.SampleAnimation(bindGo.transform.GetChild(0).gameObject, time3);
		}
	}
}
