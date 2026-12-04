using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class SyncAnimator : AnimatorAgent
{
	public EventAnimator source { get; private set; }

	public override uint MaxStore => 20u;

	public bool enabledSync { get; set; }

	public virtual void Subscribe(EventAnimator source)
	{
		if (source == null)
		{
			LogGame.LogError("订阅同步动画失败，source == null。");
			return;
		}
		this.source = source;
		this.source.onCrossFade += OnCrossFade;
		this.source.onSetTrigger += OnSetTrigger;
		this.source.onSetBool += OnSetBool;
		this.source.onSetFloat += OnSetFloat;
		enabledSync = true;
	}

	public virtual void Unsubscribe()
	{
		if (source != null)
		{
			source.onCrossFade -= OnCrossFade;
			source.onSetTrigger -= OnSetTrigger;
			source.onSetBool -= OnSetBool;
			source.onSetFloat -= OnSetFloat;
			source = null;
			enabledSync = false;
		}
	}

	public virtual void OnCrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime)
	{
		if (enabledSync)
		{
			CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
		}
	}

	public virtual void OnSetTrigger(int id)
	{
		if (enabledSync)
		{
			SetTrigger(id);
		}
	}

	public virtual void OnSetBool(int id, bool value)
	{
		if (enabledSync)
		{
			SetBool(id, value);
		}
	}

	public virtual void OnSetFloat(int id, float value)
	{
		if (enabledSync)
		{
			SetFloat(id, value);
		}
	}

	public override void OnReset()
	{
		Unsubscribe();
		base.OnReset();
	}
}
