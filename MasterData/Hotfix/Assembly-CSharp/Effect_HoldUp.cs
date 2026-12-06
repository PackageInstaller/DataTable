using Framework.Helper;
using UnityEngine;

public class Effect_HoldUp : MonoBehaviour
{
	public static readonly string HoldUpEffect1 = ActionEvent_effect.SRC_PATH + "Effect_Scene_Holdup";

	public static readonly string HoldUpEffect2 = ActionEvent_effect.SRC_PATH + "Effect_Holdup_vCam";

	public AnimationCurve PauseCurve;

	private float _timeSum;

	private void Start()
	{
		_timeSum = 0f;
	}

	private void Update()
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid() && PauseCurve != null && PauseCurve.keys != null && PauseCurve.keys.Length != 0)
		{
			float time = PauseCurve.keys[PauseCurve.keys.Length - 1].time;
			if (!(time <= 0f) && !(_timeSum >= time))
			{
				_timeSum += Time.deltaTime;
				float num = 1f;
				num = ((!(_timeSum < time)) ? PauseCurve.Evaluate(time) : PauseCurve.Evaluate(_timeSum));
				MonoSingleton<DCombatFramePlayer>.Get().ScaleTime(num);
			}
		}
	}
}
