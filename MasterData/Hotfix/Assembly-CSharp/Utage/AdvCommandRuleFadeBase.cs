using UnityEngine;

namespace Utage;

internal abstract class AdvCommandRuleFadeBase : AdvCommandEffectBase, IAdvCommandEffect
{
	protected IAdvFadeSkippable Fade { get; set; }

	protected AdvTransitionArgs TransitionArgs { get; set; }

	protected AdvCommandRuleFadeBase(StringGridRow row)
		: base(row)
	{
		string textureName = ParseCellOptional(AdvColumnName.Arg2, "");
		float vague = ParseCellOptional(AdvColumnName.Arg3, 0.2f);
		bool clear = ParseCellOptional(AdvColumnName.Arg4, defaultVal: true);
		string targetVar = ParseCellOptional(AdvColumnName.Arg5, "");
		float time = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		float delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		float multi = ParseCellOptional(AdvColumnName.Arg8, 1f);
		TransitionArgs = new AdvTransitionArgs(textureName, vague, clear, time, delay, multi, targetVar);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		Fade = target.GetComponentInChildren<IAdvFadeSkippable>(includeInactive: true);
		if (Fade == null)
		{
			Debug.LogError("Can't find [ " + TargetName + " ]");
			OnComplete(thread);
		}
		else
		{
			OnStartFade(target, engine, thread);
		}
	}

	protected abstract void OnStartFade(GameObject target, AdvEngine engine, AdvScenarioThread thread);

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (Fade != null)
		{
			OnSkipFade();
		}
	}

	protected virtual void OnSkipFade()
	{
		Fade.SkipRuleFade();
	}

	public void OnEffectFinalize()
	{
		Fade = null;
	}
}
