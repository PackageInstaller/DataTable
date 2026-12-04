using System;

namespace IQIGame.Onigao.GamePlay;

public class EventAnimator : AnimatorAgent
{
	public delegate void DeleCrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime);

	public override uint MaxStore => 100u;

	public event DeleCrossFade onCrossFade;

	public event Action<int> onSetTrigger;

	public event Action<int, bool> onSetBool;

	public event Action<int, float> onSetFloat;

	public override void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime)
	{
		base.CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
		onCrossFade?.Invoke(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
	}

	public override void SetTrigger(int id)
	{
		base.SetTrigger(id);
		onSetTrigger?.Invoke(id);
	}

	public override void SetBool(int id, bool value)
	{
		base.SetBool(id, value);
		onSetBool?.Invoke(id, value);
	}

	public override void SetFloat(int id, float value)
	{
		base.SetFloat(id, value);
		onSetFloat?.Invoke(id, value);
	}

	public override void OnReset()
	{
		base.OnReset();
		onCrossFade = null;
		onSetTrigger = null;
		onSetBool = null;
		onSetFloat = null;
	}
}
