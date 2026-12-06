using UnityEngine;

public abstract class SkillCutinBase : HotBehaviour
{
	private float _duration;

	protected virtual void Init()
	{
		Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
		_duration = componentInChildren.GetCurrentAnimatorClipInfo(0)[0].clip.length;
	}

	protected abstract void RefreshUI(SkillBase skillBase, BaseUnitCtrl caster);

	protected abstract void Hide();

	public void Play(SkillBase skillBase, BaseUnitCtrl caster, CallbackVoid cb = null)
	{
		RefreshUI(skillBase, caster);
		WMTimer.Delay(_duration, () =>
		{
			cb?.Invoke();
			Hide();
		});
	}
}
